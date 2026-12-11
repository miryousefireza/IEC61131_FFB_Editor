using System.Drawing;
using System.Text.RegularExpressions;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Completion.Contracts;
using DXS.PCE.Language;
namespace DXS.PCE.Modern.Controls
{
    /// <summary>A native WinForms ST/IL editor surface. The lexer and editor commands are
    /// deliberately isolated from the legacy editor implementation so language services can
    /// be migrated without changing the document host.</summary>
    public sealed class CodeEditorView : UserControl, IEditorSurface
    {
        private readonly RichTextBox editor = new();
        private readonly Panel gutter = new();
        private readonly StatusStrip status = new();
        private readonly ToolStripStatusLabel caretStatus = new("Ln 1, Col 1");
        private readonly ToolStripStatusLabel selectionStatus = new("INS");
        private readonly ToolStripStatusLabel languageStatus = new("Structured Text / Instruction List");
        private readonly ToolStripStatusLabel zoomStatus = new("100%");
        private readonly ToolStripStatusLabel diagnosticStatus = new(string.Empty);
        private readonly ToolTip diagnosticToolTip = new();
        private float zoomFactor = 1.0f;
        private readonly HashSet<int> breakpoints = new();
        private readonly HashSet<int> inactiveLines = new();
        private int? currentExecutionLine;
        private IReadOnlyList<EditorDiagnostic> diagnostics = Array.Empty<EditorDiagnostic>();
        private IReadOnlyList<EditorCompletionItem>? semanticCompletionItems;
        private IEditorCompletionProvider? completionProvider;
        private bool highlighting;
        private bool settingText;
        private bool suppressUndoCapture;
        private readonly Stack<string> undoHistory = new();
        private readonly Stack<string> redoHistory = new();
        private string previousSourceText = string.Empty;

        private static readonly string[] Completions =
        {
            "IF THEN\nEND_IF;", "IF THEN\nELSE\nEND_IF;", "CASE OF\nEND_CASE;",
            "FOR TO DO\nEND_FOR;", "WHILE DO\nEND_WHILE;", "VAR\nEND_VAR",
            "VAR_INPUT\nEND_VAR", "FUNCTION_BLOCK\nEND_FUNCTION_BLOCK", "TRUE", "FALSE"
        };

        /// <summary>Gets or sets the current selection start in source-text coordinates.</summary>
        public int SelectionStart
        {
            get => editor.SelectionStart;
            set => editor.SelectionStart = Math.Max(0, Math.Min(editor.TextLength, value));
        }

        /// <summary>Gets or sets the current selection length in source-text coordinates.</summary>
        public int SelectionLength
        {
            get => editor.SelectionLength;
            set => editor.SelectionLength = Math.Max(0, Math.Min(editor.TextLength - editor.SelectionStart, value));
        }

        public string SourceText
        {
            get => editor.Text;
            set
            {
                undoHistory.Clear();
                redoHistory.Clear();
                suppressUndoCapture = false;
                diagnostics = Array.Empty<EditorDiagnostic>();
                UpdateDiagnosticStatus();
                var hadBreakpoints = breakpoints.Count > 0;
                breakpoints.Clear();
                inactiveLines.Clear();
                currentExecutionLine = null;
                if (hadBreakpoints) BreakpointsChanged?.Invoke(this, EventArgs.Empty);
                settingText = true;
                try
                {
                    editor.Text = value ?? string.Empty;
                    previousSourceText = editor.Text;
                }
                finally
                {
                    settingText = false;
                }
                HighlightDocument();
                UpdateCaret();
                // Loading/replacing a whole source snapshot is not a user edit.
                // Clear after syntax formatting so the first Undo reverses the
                // user's next edit rather than editor initialization/formatting.
                editor.ClearUndo();
            }
        }

        /// <summary>
        /// Replaces the complete document through the native edit operation so the
        /// replacement remains available to the editor's Undo stack.
        /// </summary>
        public void ReplaceSourceText(string value)
        {
            var nextText = value ?? string.Empty;
            if (!string.Equals(editor.Text, nextText, StringComparison.Ordinal))
            {
                undoHistory.Push(editor.Text);
                redoHistory.Clear();
            }
            diagnostics = Array.Empty<EditorDiagnostic>();
            UpdateDiagnosticStatus();
            var hadBreakpoints = breakpoints.Count > 0;
            breakpoints.Clear();
            inactiveLines.Clear();
            currentExecutionLine = null;
            if (hadBreakpoints) BreakpointsChanged?.Invoke(this, EventArgs.Empty);

            settingText = true;
            try
            {
                editor.SelectAll();
                editor.SelectionProtected = false;
                editor.SelectedText = nextText;
                previousSourceText = editor.Text;
            }
            finally { settingText = false; }

            HighlightDocument();
            UpdateCaret();
            editor.ClearUndo();
        }

        public event EventHandler? SourceTextChanged;
        public event EventHandler? BreakpointsChanged;
        public IReadOnlyCollection<int> BreakpointLines => breakpoints.OrderBy(line => line).ToArray();
        public IReadOnlyList<EditorDiagnostic> Diagnostics => diagnostics;

        /// <summary>
        /// Applies debugger execution state without changing source text. All line numbers
        /// use the one-based convention used by the legacy textual editor contract.
        /// </summary>
        /// <summary>Protects selected one-based source lines from edits, preserving the legacy ST header/footer behavior.</summary>
        public void SetProtectedLines(IEnumerable<int> lines)
        {
            var protectedLines = new HashSet<int>(lines ?? Enumerable.Empty<int>());
            var selectionStart = editor.SelectionStart;
            var selectionLength = editor.SelectionLength;
            editor.SelectAll();
            editor.SelectionProtected = false;

            foreach (var line in protectedLines)
            {
                if (line < 1 || line > editor.Lines.Length) continue;
                var start = editor.GetFirstCharIndexFromLine(line - 1);
                if (start < 0) continue;
                var length = editor.Lines[line - 1].Length;
                if (length <= 0) continue;
                editor.Select(start, length);
                editor.SelectionProtected = true;
            }

            editor.Select(Math.Min(selectionStart, editor.TextLength),
                Math.Min(selectionLength, Math.Max(0, editor.TextLength - selectionStart)));
        }

        /// <summary>Replaces the one-based breakpoint line set without changing source text.</summary>
        public void SetBreakpoints(IEnumerable<int> lines)
        {
            var next = new HashSet<int>();
            if (lines != null)
            {
                foreach (var line in lines)
                    if (line > 0 && line <= editor.Lines.Length)
                        next.Add(line);
            }

            if (breakpoints.SetEquals(next)) return;
            breakpoints.Clear();
            foreach (var line in next) breakpoints.Add(line);
            BreakpointsChanged?.Invoke(this, EventArgs.Empty);
            gutter.Invalidate();
        }

        /// <summary>
        /// Applies debugger execution state without changing source text. All line numbers
        /// use the one-based convention used by the legacy textual editor contract.
        /// </summary>
        public void SetDebugState(int? executionLine, IEnumerable<int> inactiveSourceLines)
        {
            currentExecutionLine = executionLine.HasValue && executionLine.Value > 0 &&
                executionLine.Value <= editor.Lines.Length ? executionLine : null;
            inactiveLines.Clear();
            if (inactiveSourceLines != null)
            {
                foreach (var line in inactiveSourceLines)
                    if (line > 0 && line <= editor.Lines.Length)
                        inactiveLines.Add(line);
            }
            gutter.Invalidate();
        }

        /// <summary>Replaces the current diagnostic snapshot and refreshes source markers.</summary>
        public void SetDiagnostics(IEnumerable<EditorDiagnostic> items)
        {
            diagnostics = (items ?? Enumerable.Empty<EditorDiagnostic>())
                .Where(item => item != null && item.Start <= editor.TextLength)
                .Select(item => new EditorDiagnostic(item.Start,
                    Math.Min(item.Length, editor.TextLength - item.Start), item.Message, item.Severity, item.Code))
                .ToArray();
            UpdateDiagnosticStatus();
            HighlightDocument();
        }

        /// <summary>Selects and scrolls to a diagnostic by its current snapshot index.</summary>
        public bool NavigateToDiagnostic(int diagnosticIndex)
        {
            if (diagnosticIndex < 0 || diagnosticIndex >= diagnostics.Count) return false;
            var diagnostic = diagnostics[diagnosticIndex];
            var sourceLength = editor.TextLength;
            var start = Math.Min(diagnostic.Start, sourceLength);
            var length = Math.Min(diagnostic.Length, sourceLength - start);

            // Scroll to the start first. Showing the tooltip may activate another native
            // window, so restore focus and the exact source selection as the final operation.
            editor.Focus();
            editor.Select(start, 0);
            editor.ScrollToCaret();
            // Keep the diagnostic text associated with the editor without opening
            // a transient native tooltip window during programmatic navigation.
            diagnosticToolTip.SetToolTip(editor, diagnostic.Message);
            editor.Focus();
            editor.Select(start, length);
            return true;
        }

        /// <summary>Refreshes the native editor palette after an application theme change.</summary>
        public void ApplyTheme()
        {
            BackColor = Theme.Editor;
            editor.BackColor = Theme.Editor;
            editor.ForeColor = Theme.Text;
            gutter.BackColor = Theme.Surface;
            status.BackColor = Theme.Surface;
            status.ForeColor = Theme.Muted;
            HighlightDocument();
            gutter.Invalidate();
            status.Invalidate();
        }

        private void UpdateDiagnosticStatus()
        {
            var errors = diagnostics.Count(item => item.Severity == EditorDiagnosticSeverity.Error);
            var warnings = diagnostics.Count(item => item.Severity == EditorDiagnosticSeverity.Warning);
            var info = diagnostics.Count(item => item.Severity == EditorDiagnosticSeverity.Info);
            diagnosticStatus.Text = diagnostics.Count == 0 ? string.Empty :
                string.Format("{0} errors | {1} warnings | {2} info", errors, warnings, info);
        }

        /// <summary>Prevents source edits while retaining native syntax coloring and navigation.</summary>
        public bool IsReadOnly
        {
            get => editor.ReadOnly;
            set => editor.ReadOnly = value;
        }

        /// <summary>Updates the language shown in the editor status bar.</summary>
        public void SetDocumentLanguage(string language)
        {
            var normalized = (language ?? string.Empty).Trim().ToUpperInvariant();
            languageStatus.Text = normalized == "ST" ? "Structured Text (ST)"
                : normalized == "IL" ? "Instruction List (IL)"
                : string.IsNullOrEmpty(normalized) ? "IEC 61131-3"
                : normalized;
            HighlightDocument();
        }

        /// <summary>
        /// Supplies semantic suggestions from the project language services. Passing an
        /// empty collection means that no semantic suggestions are available; passing
        /// null restores the built-in template fallback.
        /// </summary>
        public void SetCompletionItems(IEnumerable<EditorCompletionItem>? items)
        {
            semanticCompletionItems = items == null ? null : items.ToArray();
        }

        /// <summary>
        /// Sets a per-document completion provider. The provider is called when the user
        /// requests completion, so it can query the current project/session model instead
        /// of relying on a stale snapshot. Passing null disables the provider.
        /// </summary>
        public void SetCompletionProvider(IEditorCompletionProvider? provider)
        {
            completionProvider = provider;
        }

        /// <summary>Current caret line using one-based coordinates.</summary>
        public int CurrentLine => editor.GetLineFromCharIndex(editor.SelectionStart) + 1;

        /// <summary>Current caret column using one-based coordinates.</summary>
        public int CurrentColumn
        {
            get
            {
                var lineStart = editor.GetFirstCharIndexOfCurrentLine();
                return Math.Max(1, editor.SelectionStart - Math.Max(0, lineStart) + 1);
            }
        }

        /// <summary>Moves the caret to a one-based line/column, scrolls it into view, and focuses the editor.</summary>
        public void NavigateToPosition(int lineNumber, int columnNumber)
        {
            var lineIndex = Math.Max(0, Math.Min(editor.Lines.Length - 1, lineNumber - 1));
            var lineStart = editor.GetFirstCharIndexFromLine(lineIndex);
            if (lineStart < 0) lineStart = 0;
            var lineEnd = editor.Text.IndexOfAny(new[] { '\r', '\n' }, lineStart);
            if (lineEnd < 0) lineEnd = editor.TextLength;
            var target = Math.Min(lineEnd, lineStart + Math.Max(0, columnNumber - 1));
            editor.Select(target, 0);
            editor.ScrollToCaret();
            editor.Focus();
            UpdateCaret();
        }

        public CodeEditorView()
        {
            Dock = DockStyle.Fill;
            BackColor = Theme.Editor;
            gutter.Dock = DockStyle.Left;
            gutter.Width = 72;
            gutter.BackColor = Theme.Surface;
            gutter.Paint += PaintGutter;
            gutter.MouseDown += GutterMouseDown;

            editor.Dock = DockStyle.Fill;
            editor.BorderStyle = BorderStyle.None;
            editor.BackColor = Theme.Editor;
            editor.ForeColor = Theme.Text;
            editor.Font = Theme.CodeFont;
            editor.AcceptsTab = true;
            editor.WordWrap = false;
            editor.DetectUrls = false;
            editor.HideSelection = false;
            editor.ScrollBars = RichTextBoxScrollBars.Both;
            editor.EnableAutoDragDrop = true;
            editor.SelectionChanged += (_, _) => UpdateCaret();
            editor.VScroll += (_, _) => gutter.Invalidate();
            editor.Resize += (_, _) => gutter.Invalidate();
            editor.TextChanged += (_, _) =>
            {
                gutter.Invalidate();
                if (!settingText && !highlighting)
                {
                    diagnostics = Array.Empty<EditorDiagnostic>();
                    UpdateDiagnosticStatus();
                    var currentText = editor.Text;
                    if (!suppressUndoCapture &&
                        !string.Equals(previousSourceText, currentText, StringComparison.Ordinal))
                    {
                        undoHistory.Push(previousSourceText);
                        redoHistory.Clear();
                    }
                    RemapDebugMarkers(previousSourceText, currentText);
                    previousSourceText = currentText;
                    SourceTextChanged?.Invoke(this, EventArgs.Empty);
                    HighlightDocument();
                }
            };
            editor.KeyDown += EditorKeyDown;
            editor.MouseWheel += EditorMouseWheel;
            editor.MouseMove += (_, e) =>
            {
                var index = editor.GetCharIndexFromPosition(e.Location);
                var diagnostic = diagnostics.FirstOrDefault(item => item.Length > 0 &&
                    index >= item.Start && index < item.Start + item.Length);
                diagnosticToolTip.SetToolTip(editor, diagnostic == null ? string.Empty :
                    (string.IsNullOrEmpty(diagnostic.Code) ? string.Empty : diagnostic.Code + ": ") + diagnostic.Message);
            };

            status.Dock = DockStyle.Bottom;
            status.BackColor = Theme.Surface;
            status.ForeColor = Theme.Muted;
            status.SizingGrip = false;
            status.Items.Add(caretStatus);
            status.Items.Add(new ToolStripStatusLabel { Spring = true });
            status.Items.Add(selectionStatus);
            status.Items.Add(zoomStatus);
            status.Items.Add(diagnosticStatus);
            status.Items.Add(languageStatus);
            Controls.Add(editor);
            Controls.Add(gutter);
            Controls.Add(status);
            SourceText = "(* IEC 61131-3 Structured Text *)\r\nVAR\r\n    Start : BOOL := FALSE;\r\n    Counter : INT := 0;\r\nEND_VAR\r\n\r\nIF Start THEN\r\n    Counter := Counter + 1;\r\nEND_IF;";
        }

        public void UndoEdit()
        {
            if (undoHistory.Count == 0) return;
            var previousText = undoHistory.Pop();
            redoHistory.Push(editor.Text);
            RestoreTextSnapshot(previousText);
        }

        public void RedoEdit()
        {
            if (redoHistory.Count == 0) return;
            var nextText = redoHistory.Pop();
            undoHistory.Push(editor.Text);
            RestoreTextSnapshot(nextText);
        }

        private void RestoreTextSnapshot(string text)
        {
            var oldText = editor.Text;
            diagnostics = Array.Empty<EditorDiagnostic>();
            UpdateDiagnosticStatus();
            settingText = true;
            try
            {
                editor.Text = text ?? string.Empty;
                previousSourceText = editor.Text;
            }
            finally
            {
                settingText = false;
            }

            RemapDebugMarkers(oldText, editor.Text);
            previousSourceText = editor.Text;
            HighlightDocument();
            UpdateCaret();
            editor.ClearUndo();
            SourceTextChanged?.Invoke(this, EventArgs.Empty);
        }
        public void CutText() => editor.Cut();
        public void CopyText() => editor.Copy();
        public void PasteText() => editor.Paste();
        public void SelectAllText() => editor.SelectAll();
        public void FocusEditor() => editor.Focus();

        public void ZoomIn() => SetZoom(zoomFactor + 0.1f);
        public void ZoomOut() => SetZoom(zoomFactor - 0.1f);
        public void ResetZoom() => SetZoom(1.0f);

        private void SetZoom(float value)
        {
            zoomFactor = Math.Max(0.75f, Math.Min(1.75f, (float)Math.Round(value, 2)));
            editor.ZoomFactor = zoomFactor;
            zoomStatus.Text = (int)Math.Round(zoomFactor * 100) + "%";
            gutter.Invalidate();
        }

        private void EditorMouseWheel(object? sender, MouseEventArgs e)
        {
            if ((ModifierKeys & Keys.Control) == 0) return;
            if (e.Delta > 0) ZoomIn();
            else if (e.Delta < 0) ZoomOut();
        }

        public bool FindNext(string search, bool matchCase = false)
        {
            if (string.IsNullOrEmpty(search)) return false;
            var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            var start = Math.Min(editor.TextLength, editor.SelectionStart + Math.Max(1, editor.SelectionLength));
            var index = editor.Text.IndexOf(search, start, comparison);
            if (index < 0) index = editor.Text.IndexOf(search, 0, comparison);
            if (index < 0) return false;
            editor.Select(index, search.Length);
            editor.ScrollToCaret();
            editor.Focus();
            return true;
        }

        public void ReplaceSelection(string replacement)
        {
            if (editor.SelectionLength > 0) editor.SelectedText = replacement;
        }

        public int ReplaceAll(string search, string replacement, bool matchCase = false)
        {
            if (string.IsNullOrEmpty(search)) return 0;
            var comparison = matchCase ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            var source = editor.Text;

            // RichEdit can normalize the document's line endings independently of
            // Environment.NewLine. Match/replace strings supplied by callers must use
            // the document's actual newline representation.
            var lineEnding = source.IndexOf("\r\n", StringComparison.Ordinal) >= 0 ? "\r\n"
                : source.IndexOf('\n') >= 0 ? "\n"
                : source.IndexOf('\r') >= 0 ? "\r"
                : Environment.NewLine;
            string NormalizeNewLines(string value)
            {
                return (value ?? string.Empty)
                    .Replace("\r\n", "\n")
                    .Replace('\r', '\n')
                    .Replace("\n", lineEnding);
            }

            search = NormalizeNewLines(search);
            replacement = NormalizeNewLines(replacement);
            var matches = new List<int>();
            var cursor = 0;
            while (cursor <= source.Length - search.Length)
            {
                var found = source.IndexOf(search, cursor, comparison);
                if (found < 0) break;
                matches.Add(found);
                cursor = found + search.Length;
            }
            if (matches.Count == 0) return 0;

            // Replace All is one logical edit even though RichTextBox raises several
            // TextChanged events while the individual ranges are replaced.
            undoHistory.Push(source);
            redoHistory.Clear();
            suppressUndoCapture = true;
            editor.SuspendLayout();
            try
            {
                for (var i = matches.Count - 1; i >= 0; i--)
                {
                    editor.Select(matches[i], search.Length);
                    editor.SelectedText = replacement;
                }
            }
            finally
            {
                suppressUndoCapture = false;
                previousSourceText = editor.Text;
                editor.ResumeLayout();
            }
            return matches.Count;
        }

        private void EditorKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add))
            {
                ZoomIn();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract))
            {
                ZoomOut();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.D0)
            {
                ResetZoom();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.Space)
            {
                ShowCompletions();
                e.SuppressKeyPress = true;
            }
            else if (e.Control && e.KeyCode == Keys.OemQuestion)
            {
                ToggleLineComment();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F9)
            {
                ToggleBreakpointAtCaret();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                InsertIndentedNewLine();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Tab && e.Shift)
            {
                IndentSelectedLines(false);
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Tab)
            {
                if (editor.SelectionLength > 0) IndentSelectedLines(true);
                else editor.SelectedText = "    ";
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Home)
            {
                MoveToSmartLineStart(e.Shift);
                e.SuppressKeyPress = true;
            }
        }

        // Indent/unindent all lines touched by the current selection. Edits are applied
        // from bottom to top, then the selection is remapped so multi-line operations do
        // not collapse the user's selection or move the caret to an unrelated line.
        private void IndentSelectedLines(bool indent)
        {
            var originalStart = editor.SelectionStart;
            var originalEnd = originalStart + editor.SelectionLength;
            var firstLine = editor.GetLineFromCharIndex(originalStart);
            var lastOffset = editor.SelectionLength > 0 ? Math.Max(originalStart, originalEnd - 1) : originalStart;
            var lastLine = editor.GetLineFromCharIndex(lastOffset);
            var edits = new List<(int Position, int Removed, int Inserted)>();

            for (var line = firstLine; line <= lastLine; line++)
            {
                var lineStart = editor.GetFirstCharIndexFromLine(line);
                if (lineStart < 0) continue;
                if (indent)
                {
                    edits.Add((lineStart, 0, 4));
                }
                else
                {
                    var remove = 0;
                    while (remove < 4 && lineStart + remove < editor.TextLength &&
                           editor.Text[lineStart + remove] == ' ')
                        remove++;
                    if (remove == 0 && lineStart < editor.TextLength && editor.Text[lineStart] == '\t')
                        remove = 1;
                    if (remove > 0) edits.Add((lineStart, remove, 0));
                }
            }

            if (edits.Count == 0) return;
            foreach (var edit in edits.OrderByDescending(item => item.Position))
            {
                editor.Select(edit.Position, edit.Removed);
                editor.SelectedText = indent ? new string(' ', edit.Inserted) : string.Empty;
            }

            int RemapOffset(int offset)
            {
                var delta = 0;
                foreach (var edit in edits.OrderBy(item => item.Position))
                {
                    if (offset < edit.Position) break;
                    if (offset <= edit.Position + edit.Removed)
                        return Math.Max(0, Math.Min(editor.TextLength, edit.Position + delta + edit.Inserted));
                    delta += edit.Inserted - edit.Removed;
                }
                return Math.Max(0, Math.Min(editor.TextLength, offset + delta));
            }

            var newStart = RemapOffset(originalStart);
            var newEnd = RemapOffset(originalEnd);
            editor.Select(Math.Min(newStart, newEnd), Math.Abs(newEnd - newStart));
        }

        // Home toggles between the first non-whitespace character and column zero,
        // matching the navigation behavior expected in code editors.
        private void MoveToSmartLineStart(bool extendSelection)
        {
            var lineIndex = editor.GetLineFromCharIndex(editor.SelectionStart);
            var lineStart = editor.GetFirstCharIndexFromLine(lineIndex);
            if (lineStart < 0) lineStart = 0;
            var lineEnd = editor.Text.IndexOfAny(new[] { '\r', '\n' }, lineStart);
            if (lineEnd < 0) lineEnd = editor.TextLength;

            var firstContent = lineStart;
            while (firstContent < lineEnd && (editor.Text[firstContent] == ' ' || editor.Text[firstContent] == '\t'))
                firstContent++;
            var target = editor.SelectionStart == firstContent ? lineStart : firstContent;
            if (extendSelection)
                editor.Select(editor.SelectionStart, target - editor.SelectionStart);
            else
                editor.Select(target, 0);
            editor.ScrollToCaret();
        }

        private void InsertIndentedNewLine()
        {
            var lineIndex = editor.GetLineFromCharIndex(editor.SelectionStart);
            var lineStart = editor.GetFirstCharIndexFromLine(lineIndex);
            if (lineStart < 0) lineStart = 0;
            var lineEnd = editor.Text.IndexOfAny(new[] { '\r', '\n' }, lineStart);
            if (lineEnd < 0) lineEnd = editor.TextLength;
            var currentLine = editor.Text.Substring(lineStart, Math.Max(0, lineEnd - lineStart));
            var indentLength = currentLine.TakeWhile(ch => ch == ' ' || ch == '\t').Count();
            var indent = currentLine.Substring(0, indentLength);
            var trimmed = currentLine.TrimEnd();
            if (Regex.IsMatch(trimmed, @"\b(THEN|DO|OF|ELSE|ELSIF|REPEAT)\s*$", RegexOptions.IgnoreCase) ||
                Regex.IsMatch(trimmed, @"^\s*(VAR(_INPUT|_OUTPUT|_IN_OUT|_TEMP|_GLOBAL)?|PROGRAM|FUNCTION|FUNCTION_BLOCK)\b.*$", RegexOptions.IgnoreCase))
                indent += "    ";

            // Align the next line with the block level when the user has already
            // typed a closing IEC token (or the REPEAT terminator).
            var beforeCaret = editor.Text.Substring(lineStart, Math.Max(0, editor.SelectionStart - lineStart)).TrimStart();
            if (Regex.IsMatch(beforeCaret, @"^(END_[A-Z_]+|ELSE|ELSIF|UNTIL)\b", RegexOptions.IgnoreCase) &&
                indent.EndsWith("    ", StringComparison.Ordinal))
                indent = indent.Substring(0, indent.Length - 4);

            editor.SelectedText = Environment.NewLine + indent;
        }

        private void ToggleLineComment()
        {
            var selectionStart = editor.SelectionStart;
            var selectionLength = editor.SelectionLength;
            var selectionEnd = selectionStart + selectionLength;
            var firstLine = editor.GetLineFromCharIndex(selectionStart);
            var lastLine = editor.GetLineFromCharIndex(selectionEnd);
            var starts = new List<int>();
            var allCommented = true;
            for (var line = firstLine; line <= lastLine; line++)
            {
                var start = editor.GetFirstCharIndexFromLine(line);
                if (start < 0) continue;
                var end = editor.Text.IndexOfAny(new[] { '\r', '\n' }, start);
                if (end < 0) end = editor.TextLength;
                var text = editor.Text.Substring(start, end - start);
                if (text.Trim().Length == 0) continue;
                var first = text.TakeWhile(ch => ch == ' ' || ch == '\t').Count();
                starts.Add(start + first);
                if (!text.Substring(first).StartsWith("//", StringComparison.Ordinal)) allCommented = false;
            }
            if (starts.Count == 0) return;
            editor.SuspendLayout();
            try
            {
                for (var i = starts.Count - 1; i >= 0; i--)
                {
                    editor.Select(starts[i], allCommented ? 2 : 0);
                    editor.SelectedText = allCommented ? string.Empty : "//";
                }
                editor.Select(Math.Min(selectionStart, editor.TextLength), Math.Min(selectionLength, Math.Max(0, editor.TextLength - selectionStart)));
            }
            finally { editor.ResumeLayout(); }
        }

        // Keep all debugger markers attached to their source lines when users insert
        // or remove lines. The unchanged prefix keeps its line numbers; the unchanged
        // suffix moves by the line-count delta. Markers inside a resized edited block
        // are discarded because their new source-line identity is ambiguous.
        private void RemapDebugMarkers(string previousText, string currentText)
        {
            if (string.Equals(previousText, currentText, StringComparison.Ordinal)) return;

            var oldLines = DebugMarkerLineMapper.SplitLines(previousText);
            var newLines = DebugMarkerLineMapper.SplitLines(currentText);
            int? RemapLine(int oneBasedLine) =>
                DebugMarkerLineMapper.RemapLine(oldLines, newLines, oneBasedLine);

            var oldBreakpoints = breakpoints.ToArray();
            var remappedBreakpoints = new HashSet<int>(
                oldBreakpoints.Select(RemapLine).Where(line => line.HasValue).Select(line => line.Value));
            var remappedInactive = new HashSet<int>(
                inactiveLines.Select(RemapLine).Where(line => line.HasValue).Select(line => line.Value));
            var remappedExecutionLine = currentExecutionLine.HasValue
                ? RemapLine(currentExecutionLine.Value)
                : null;

            var breakpointsChanged = !remappedBreakpoints.SetEquals(breakpoints);
            breakpoints.Clear();
            foreach (var line in remappedBreakpoints) breakpoints.Add(line);

            inactiveLines.Clear();
            foreach (var line in remappedInactive) inactiveLines.Add(line);

            currentExecutionLine = remappedExecutionLine;

            if (breakpointsChanged)
                BreakpointsChanged?.Invoke(this, EventArgs.Empty);
            gutter.Invalidate();
        }

        private void ToggleBreakpointAtCaret()
        {
            var line = editor.GetLineFromCharIndex(editor.SelectionStart) + 1;
            if (!breakpoints.Add(line)) breakpoints.Remove(line);
            BreakpointsChanged?.Invoke(this, EventArgs.Empty);
            gutter.Invalidate();
        }

        private void ShowCompletions()
        {
            var caret = editor.SelectionStart;
            var prefix = Iec61131LexicalScanner.GetIdentifierPrefix(editor.Text, caret);
            var wordStart = caret - prefix.Length;
            var wordLength = prefix.Length;
            if (prefix.Length > 0 && Iec61131LexicalScanner.TryGetIdentifierRange(
                editor.Text, caret - 1, out var identifierStart, out var identifierLength))
            {
                wordStart = identifierStart;
                wordLength = identifierLength;
            }
            var lineIndex = editor.GetLineFromCharIndex(caret);
            var lineStart = editor.GetFirstCharIndexFromLine(lineIndex);
            if (lineStart < 0) lineStart = 0;
            var lineEnd = editor.Text.IndexOfAny(new[] { '\r', '\n' }, lineStart);
            if (lineEnd < 0) lineEnd = editor.TextLength;
            var request = new EditorCompletionRequest(
                editor.Text, prefix, lineIndex + 1, caret - lineStart + 1,
                editor.Text.Substring(lineStart, lineEnd - lineStart));

            EditorCompletionItem[] candidates;
            string? providerError = null;
            try
            {
                IEnumerable<EditorCompletionItem>? supplied = completionProvider != null
                    ? completionProvider.GetCompletions(request)
                    : semanticCompletionItems;
                candidates = supplied != null
                    ? supplied.Where(item => item != null &&
                        (prefix.Length == 0 || item.DisplayText.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
                        .GroupBy(item => item.InsertText, StringComparer.OrdinalIgnoreCase)
                        .Select(group => group.First()).ToArray()
                    : completionProvider != null
                        ? Array.Empty<EditorCompletionItem>()
                        : Completions
                            .Where(item => prefix.Length == 0 ||
                                item.TrimStart().StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                            .Select(item => new EditorCompletionItem(item.Replace("\n", "  ↵  "), item))
                            .ToArray();
            }
            catch (Exception ex)
            {
                candidates = Array.Empty<EditorCompletionItem>();
                providerError = "Completion provider error: " + ex.Message;
            }

            var menu = new ContextMenuStrip();
            if (candidates.Length == 0)
            {
                var message = providerError ?? (completionProvider != null || semanticCompletionItems != null
                    ? "No matching ST/IL suggestions"
                    : "No matching ST/IL templates");
                menu.Items.Add(new ToolStripMenuItem(message) { Enabled = false });
            }
            else
            {
                foreach (var candidate in candidates)
                {
                    var value = candidate;
                    var item = new ToolStripMenuItem(value.DisplayText)
                    {
                        ToolTipText = value.Description,
                        Tag = value.ImageKey
                    };
                    item.Click += (_, _) =>
                    {
                        editor.Select(wordStart, wordLength);
                        editor.SelectedText = value.InsertText;
                        editor.Focus();
                    };
                    menu.Items.Add(item);
                }
            }

            menu.Closed += (_, _) => menu.Dispose();
            var position = editor.GetPositionFromCharIndex(caret);
            menu.Show(editor, new Point(Math.Max(0, position.X), Math.Max(0, position.Y + editor.Font.Height)));
        }

        private void UpdateCaret()
        {
            var index = editor.SelectionStart;
            var line = editor.GetLineFromCharIndex(index);
            var first = editor.GetFirstCharIndexOfCurrentLine();
            caretStatus.Text = $"Ln {line + 1}, Col {Math.Max(1, index - first + 1)}";
            selectionStatus.Text = editor.SelectionLength > 0 ? $"{editor.SelectionLength} selected" : "INS";
            gutter.Invalidate();
        }

        private void GutterMouseDown(object? sender, MouseEventArgs e)
        {
            var charIndex = editor.GetCharIndexFromPosition(new Point(0, e.Y));
            var line = editor.GetLineFromCharIndex(charIndex) + 1;
            if (line < 1) return;
            if (!breakpoints.Add(line)) breakpoints.Remove(line);
            BreakpointsChanged?.Invoke(this, EventArgs.Empty);
            gutter.Invalidate();
        }

        private void PaintGutter(object? sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Theme.Surface);
            var firstLine = Math.Max(0, editor.GetLineFromCharIndex(editor.GetCharIndexFromPosition(new Point(1, 1))));
            var lastLine = Math.Max(firstLine, editor.GetLineFromCharIndex(editor.GetCharIndexFromPosition(new Point(1, editor.ClientSize.Height))));
            var activeLine = editor.GetLineFromCharIndex(editor.SelectionStart);
            for (var line = firstLine; line <= lastLine + 1; line++)
            {
                var charIndex = editor.GetFirstCharIndexFromLine(line);
                if (charIndex < 0) continue;
                var point = editor.GetPositionFromCharIndex(charIndex);
                var sourceLine = line + 1;
                if (breakpoints.Contains(sourceLine))
                {
                    using var brush = new SolidBrush(Color.FromArgb(226, 82, 82));
                    e.Graphics.FillEllipse(brush, 6, point.Y + 4, 9, 9);
                }
                if (currentExecutionLine == sourceLine)
                {
                    using var executionBrush = new SolidBrush(Color.FromArgb(72, 170, 245));
                    var arrow = new[]
                    {
                        new Point(20, point.Y + 3),
                        new Point(28, point.Y + Font.Height / 2 + 1),
                        new Point(20, point.Y + Font.Height)
                    };
                    e.Graphics.FillPolygon(executionBrush, arrow);
                }
                else if (inactiveLines.Contains(sourceLine))
                {
                    using var inactiveBrush = new SolidBrush(Color.FromArgb(125, Theme.Muted));
                    e.Graphics.FillRectangle(inactiveBrush, 21, point.Y + 6, 6, 6);
                }
                var lineDiagnostics = diagnostics.Where(item => item.Length > 0 &&
                    editor.GetLineFromCharIndex(item.Start) == line).ToArray();
                if (lineDiagnostics.Length > 0)
                {
                    var severity = lineDiagnostics.Max(item => (int)item.Severity);
                    var markerColor = severity == (int)EditorDiagnosticSeverity.Error
                        ? Color.FromArgb(220, 76, 76)
                        : severity == (int)EditorDiagnosticSeverity.Warning
                            ? Color.FromArgb(218, 164, 64)
                            : Color.FromArgb(82, 145, 210);
                    using var marker = new SolidBrush(markerColor);
                    e.Graphics.FillRectangle(marker, 1, point.Y + 3, 3, Math.Max(5, Font.Height - 2));
                }
                TextRenderer.DrawText(e.Graphics, (line + 1).ToString(), Font,
                    new Rectangle(31, point.Y, gutter.Width - 37, Font.Height + 3),
                    line == activeLine ? Theme.Text : Theme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.NoPadding);
            }
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, gutter.Width - 1, 0, gutter.Width - 1, gutter.Height);
        }


        private void HighlightDocument()
        {
            if (highlighting || editor.IsDisposed) return;
            highlighting = true;
            var selectionStart = editor.SelectionStart;
            var selectionLength = editor.SelectionLength;
            try
            {
                editor.SuspendLayout();
                editor.SelectAll();
                editor.SelectionColor = Theme.Text;
                editor.SelectionBackColor = editor.BackColor;
                foreach (var span in Iec61131LexicalScanner.Scan(editor.Text))
                {
                    editor.Select(span.Start, span.Length);
                    switch (span.Kind)
                    {
                        case Iec61131TokenKind.Comment: editor.SelectionColor = Theme.Muted; break;
                        case Iec61131TokenKind.String: editor.SelectionColor = Color.FromArgb(206, 160, 110); break;
                        case Iec61131TokenKind.Keyword: editor.SelectionColor = Theme.Accent; break;
                        case Iec61131TokenKind.Number: editor.SelectionColor = Color.FromArgb(181, 210, 145); break;
                    }
                }
                foreach (var diagnostic in diagnostics)
                {
                    if (diagnostic.Length == 0) continue;
                    editor.Select(diagnostic.Start, diagnostic.Length);
                    editor.SelectionBackColor = diagnostic.Severity == EditorDiagnosticSeverity.Error
                        ? Color.FromArgb(92, 190, 65, 65)
                        : diagnostic.Severity == EditorDiagnosticSeverity.Warning
                            ? Color.FromArgb(92, 190, 145, 45)
                            : Color.FromArgb(72, 65, 125, 190);
                }
                editor.Select(Math.Min(selectionStart, editor.TextLength), Math.Min(selectionLength, Math.Max(0, editor.TextLength - selectionStart)));
            }
            finally
            {
                editor.ResumeLayout();
                highlighting = false;
            }
        }

    }
}
