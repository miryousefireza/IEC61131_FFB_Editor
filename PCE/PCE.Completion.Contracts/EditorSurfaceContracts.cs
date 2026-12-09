using System;
using System.Collections.Generic;

namespace DXS.PCE.Completion.Contracts
{
    /// <summary>
    /// Vendor-neutral contract for a textual editor surface. The contract deliberately
    /// contains no WinForms, Syncfusion, compiler, or project-model types so both the
    /// legacy host and the native WinForms host can adapt to it independently.
    /// </summary>
    /// <summary>Severity of a compiler, parser, or language-service diagnostic.</summary>
    public enum EditorDiagnosticSeverity
    {
        Info = 0,
        Warning = 1,
        Error = 2
    }

    /// <summary>A source range in UTF-16 character coordinates.</summary>
    public sealed class EditorDiagnostic
    {
        public EditorDiagnostic(int start, int length, string message,
            EditorDiagnosticSeverity severity = EditorDiagnosticSeverity.Error, string code = null)
        {
            if (start < 0) throw new ArgumentOutOfRangeException(nameof(start));
            if (length < 0) throw new ArgumentOutOfRangeException(nameof(length));
            if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("A diagnostic message is required.", nameof(message));
            if (!Enum.IsDefined(typeof(EditorDiagnosticSeverity), severity)) throw new ArgumentOutOfRangeException(nameof(severity));
            Start = start;
            Length = length;
            Message = message;
            Severity = severity;
            Code = code ?? string.Empty;
        }

        public static EditorDiagnostic FromLineColumn(string sourceText, int line, int column, int length,
            string message, EditorDiagnosticSeverity severity = EditorDiagnosticSeverity.Error, string code = null)
        {
            return new EditorDiagnostic(EditorTextCoordinates.GetOffset(sourceText, line, column),
                length, message, severity, code);
        }

        public int Start { get; private set; }
        public int Length { get; private set; }
        public string Message { get; private set; }
        public EditorDiagnosticSeverity Severity { get; private set; }
        public string Code { get; private set; }
    }

    /// <summary>Converts between one-based parser coordinates and editor text offsets.</summary>
    public static class EditorTextCoordinates
    {
        /// <summary>Converts a zero-based legacy parser/editor coordinate to a text offset.</summary>
        public static int GetOffsetFromZeroBasedLineColumn(string text, int zeroBasedLine, int zeroBasedColumn)
        {
            if (zeroBasedLine < 0) throw new ArgumentOutOfRangeException(nameof(zeroBasedLine));
            if (zeroBasedColumn < 0) throw new ArgumentOutOfRangeException(nameof(zeroBasedColumn));
            return GetOffset(text, zeroBasedLine + 1, zeroBasedColumn + 1);
        }

        public static int GetOffset(string text, int line, int column)
        {
            if (line < 1) throw new ArgumentOutOfRangeException(nameof(line));
            if (column < 1) throw new ArgumentOutOfRangeException(nameof(column));
            text = text ?? string.Empty;

            var currentLine = 1;
            var lineStart = 0;
            var index = 0;
            while (index < text.Length && currentLine < line)
            {
                if (text[index] == '\r' || text[index] == '\n')
                {
                    if (text[index] == '\r' && index + 1 < text.Length && text[index + 1] == '\n')
                        index++;
                    currentLine++;
                    lineStart = index + 1;
                }
                index++;
            }

            if (currentLine < line) return text.Length;

            var lineEnd = lineStart;
            while (lineEnd < text.Length && text[lineEnd] != '\r' && text[lineEnd] != '\n')
                lineEnd++;
            return Math.Min(lineEnd, lineStart + column - 1);
        }

        public static void GetLineColumn(string text, int offset, out int line, out int column)
        {
            text = text ?? string.Empty;
            var safeOffset = Math.Max(0, Math.Min(text.Length, offset));
            line = 1;
            var lineStart = 0;
            var index = 0;
            while (index < safeOffset)
            {
                if (text[index] == '\r' || text[index] == '\n')
                {
                    if (text[index] == '\r' && index + 1 < safeOffset && text[index + 1] == '\n')
                        index++;
                    line++;
                    lineStart = index + 1;
                }
                index++;
            }
            column = safeOffset - lineStart + 1;
        }

    }

    public interface IEditorSurface
    {
        string SourceText { get; set; }
        int SelectionStart { get; set; }
        int SelectionLength { get; set; }
        bool IsReadOnly { get; set; }

        int CurrentLine { get; }
        int CurrentColumn { get; }
        IReadOnlyCollection<int> BreakpointLines { get; }
        IReadOnlyList<EditorDiagnostic> Diagnostics { get; }

        /// <summary>Updates debugger execution and inactive-line markers using one-based source lines.</summary>
        void SetDebugState(int? currentExecutionLine, IEnumerable<int> inactiveLines);

        event EventHandler SourceTextChanged;
        event EventHandler BreakpointsChanged;

        void NavigateToPosition(int lineNumber, int columnNumber);
        void SetDiagnostics(IEnumerable<EditorDiagnostic> diagnostics);
        bool NavigateToDiagnostic(int diagnosticIndex);
        void UndoEdit();
        void RedoEdit();
        void CutText();
        void CopyText();
        void PasteText();
        void SelectAllText();
        void FocusEditor();

        bool FindNext(string search, bool matchCase = false);
        void ReplaceSelection(string replacement);
        int ReplaceAll(string search, string replacement, bool matchCase = false);

        void ZoomIn();
        void ZoomOut();
        void ResetZoom();
    }
}
