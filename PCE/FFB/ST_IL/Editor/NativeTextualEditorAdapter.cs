using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Completion.Contracts;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Property;
using DXS.PCE.Modern.Controls;
using DXS.PCE.Printing;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using Transition = DXS.PCE.DataTypes.Transition;

namespace DXS.PCE.FFB.ST_IL.Editor
{
    /// <summary>
    /// Hosts the vendor-neutral native editor surface behind the legacy ITextualEditor
    /// contract. The document model, parser/compiler, undo manager and debugger remain
    /// owned by the legacy PCE application.
    /// </summary>
    public sealed class NativeTextualEditorAdapter : UserControl, ITextualEditor, IPrintable
    {
        private BodyTextual body;
        private readonly CodeEditorView surface;
        private readonly HashSet<int> inactiveLines = new HashSet<int>();
        private readonly List<EditorDiagnostic> appliedDiagnostics = new List<EditorDiagnostic>();
        private readonly HashSet<int> lastBreakpoints = new HashSet<int>();
        private VariableManager variableManager;
        private FbdDeviceBlock monitoredInstance;
        private FBInstance blockInstance;
        private string clickPath = string.Empty;
        private int currentLineNo = -1;
        private bool loading;
        private bool cleanedUp;

        public NativeTextualEditorAdapter(BodyTextual body, VariableManager variableManager)
        {
            this.body = body ?? throw new ArgumentNullException(nameof(body));
            this.variableManager = variableManager ?? (body.PouBase != null ? body.PouBase.VariableManager : null);
            if (this.variableManager != null) body.VariableManager = this.variableManager;

            surface = new CodeEditorView { Dock = DockStyle.Fill };
            Controls.Add(surface);
            surface.SetDocumentLanguage(body.CompileLanguageType == CompileLanguageTypeEnum.ST ? "ST" : "IL");
            surface.SetCompletionProvider(new LegacyCompletionProvider(() => this.variableManager));
            surface.SourceTextChanged += Surface_SourceTextChanged;
            surface.BreakpointsChanged += Surface_BreakpointsChanged;
            PrintManager = new EditorPrintManager(this);
            RefreshEditorText();
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set
            {
                variableManager = value;
                if (value != null) body.VariableManager = value;
                surface.SetCompletionProvider(new LegacyCompletionProvider(() => this.variableManager));
            }
        }

        public new string Name
        {
            get { return body.BodyName; }
            set { base.Name = value; }
        }

        public PCEPropertyGrid PropertyGrid { get; set; }
        public EditorPrintManager PrintManager { get; set; }

        public Body BodyBase
        {
            get { return body; }
            set
            {
                var textualBody = value as BodyTextual;
                if (textualBody == null) return;
                body = textualBody;
                VariableManager = textualBody.VariableManager ??
                    (textualBody.PouBase != null ? textualBody.PouBase.VariableManager : null);
                RefreshEditorText();
            }
        }

        public Icon Icon
        {
            get { return IconManager.GetIcon(body is BodyST ? "POUsImage.ST.ico" : "POUsImage.IL.ico"); }
        }

        public bool ReadOnly
        {
            get { return surface.IsReadOnly; }
            set { surface.IsReadOnly = value; }
        }

        public FbdDeviceBlock MonitoredInstance
        {
            get { return monitoredInstance; }
            set { monitoredInstance = value; }
        }

        public string ClickPath
        {
            get { return clickPath; }
            set { clickPath = value ?? string.Empty; }
        }

        public FBInstance BlockInstance
        {
            get { return blockInstance; }
            set { blockInstance = value; }
        }

        public VariableManager BlockInstanceVM
        {
            get { return blockInstance != null ? blockInstance.InstanceVariableManager : variableManager; }
        }

        public int CurrentLineNo
        {
            get { return surface.CurrentLine; }
            set { currentLineNo = value; }
        }

        public IUndoRedoStack UndoManager
        {
            get { return body.UndoManager; }
            set { body.UndoManager = value as VersionedUndoManager; }
        }

        public bool CanDiscardChanges
        {
            get { return body.UndoManager == null || body.UndoManager.CanDiscardChanges; }
        }

        public bool Compile(BodyContainer bodyContainer, ErrorElementCollection errorsList)
        {
            var generatedCode = new Dictionary<string, string>();
            var bodyPosition = new Position(0, 0, 0);
            return body.Compile(bodyContainer, errorsList, out generatedCode, ref bodyPosition);
        }

        public bool Check(ErrorElementCollection errorsList)
        {
            return body.Check(errorsList);
        }

        public void SetInsertElementMode(int elemType, string elementName, string manidDevId) { }
        public void SetNormalMode() { }
        public void SetScrollMode() { }

        public void SelectAll() { surface.SelectAllText(); }
        public void CopySelectionToClipboard() { surface.CopyText(); }
        public void Paste() { surface.PasteText(); }
        public void DeleteSelectedElements() { surface.ReplaceSelection(string.Empty); }

        public void RemoveDebuggingUI()
        {
            currentLineNo = -1;
            inactiveLines.Clear();
            surface.SetDebugState(null, inactiveLines);
        }

        public IVersion SaveEditorData()
        {
            SyncBodyFromSurface();
            if (body.PouBase != null && body.PouBase.PouFarinehType != null)
                body.PouBase.PouFarinehType.SavePouToDisk();
            return body.FullVersion;
        }

        public void DiscardChanges()
        {
            if (body.PouBase != null && body.PouBase.PouFarinehType != null)
                body.PouBase.PouFarinehType.ReloadPou();
            RefreshEditorText();
        }

        public void PrintPreview()
        {
            if (PrintManager != null) PrintManager.ShowPrintPreview();
        }

        public void BeforePrint(bool isRefresh)
        {
            if (isRefresh) SyncBodyFromSurface();
        }

        public void DrawPartialOn(Graphics graphics, Rectangle rectangle, bool drawBgrRect,
            Point drawingPositionTopLeft, float drawScale)
        {
            if (graphics == null) return;
            var state = graphics.Save();
            try
            {
                graphics.SetClip(rectangle);
                if (drawBgrRect) graphics.FillRectangle(Brushes.White, rectangle);
                graphics.TranslateTransform(drawingPositionTopLeft.X, drawingPositionTopLeft.Y);
                graphics.ScaleTransform(drawScale, drawScale);
                using (var font = new Font("Consolas", 10F, FontStyle.Regular))
                    graphics.DrawString(surface.SourceText ?? string.Empty, font, Brushes.Black, new PointF(0, 0));
            }
            finally { graphics.Restore(state); }
        }

        public Size getWholePrintSize(float scale)
        {
            using (var bitmap = new Bitmap(1, 1))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var font = new Font("Consolas", 10F, FontStyle.Regular))
            {
                var measured = graphics.MeasureString(surface.SourceText ?? string.Empty, font,
                    new SizeF(2000F, 100000F));
                return new Size((int)Math.Ceiling(measured.Width * scale),
                    (int)Math.Ceiling(measured.Height * scale));
            }
        }

        public void CleanUpEditor()
        {
            if (cleanedUp) return;
            cleanedUp = true;
            surface.SourceTextChanged -= Surface_SourceTextChanged;
            surface.BreakpointsChanged -= Surface_BreakpointsChanged;
        }

        public void PushAction(IUndoRedoAction action)
        {
            if (body.UndoManager != null) body.UndoManager.PushAction(action);
        }

        public void Undo() { surface.UndoEdit(); }
        public void Redo() { surface.RedoEdit(); }

        public void ResetVersion(IVersion version)
        {
            if (version is FullVersion) body.FullVersion = (FullVersion)version;
        }

        public IVersion GetInitialVersion() { return body.FullVersion; }

        public List<BreakPointDetail> getBreakPoints()
        {
            return surface.BreakpointLines.Select(line => new BreakPointDetail
            {
                FbInstance = monitoredInstance as FbdFunctionBlock,
                ProgrammingLocation = new TextualProgrammingLocation(body, line)
            }).ToList();
        }

        public void ApplyCurrentToUI(int newCurrentLineNumber)
        {
            currentLineNo = newCurrentLineNumber;
            surface.SetDebugState(newCurrentLineNumber, inactiveLines);
        }

        public void ApplyInactiveToUI(int lineNumber, bool inactiveStatus)
        {
            if (inactiveStatus) inactiveLines.Add(lineNumber);
            else inactiveLines.Remove(lineNumber);
            surface.SetDebugState(currentLineNo > 0 ? (int?)currentLineNo : null, inactiveLines);
        }

        public void RemoveCurrentFromUI()
        {
            currentLineNo = -1;
            surface.SetDebugState(null, inactiveLines);
        }

        public void updateBody() { SyncBodyFromSurface(); }
        public void NavigateToPosition(int lineNumber, int columnNumber)
        {
            surface.NavigateToPosition(lineNumber, columnNumber);
        }

        public void RefreshEditorText()
        {
            var breakpoints = surface.BreakpointLines.ToArray();
            var selectionStart = surface.SelectionStart;
            var selectionLength = surface.SelectionLength;
            loading = true;
            try
            {
                surface.SourceText = body.Text ?? string.Empty;
                surface.SetDocumentLanguage(body.CompileLanguageType == CompileLanguageTypeEnum.ST ? "ST" : "IL");
                if (body is BodyST && !(body.Parent is SFCAction || body.Parent is Transition))
                    surface.SetProtectedLines(new[] { 1, surface.SourceText.Split('\n').Length });
                else
                    surface.SetProtectedLines(new int[0]);
                surface.SetBreakpoints(breakpoints);
                lastBreakpoints.Clear();
                foreach (var line in surface.BreakpointLines) lastBreakpoints.Add(line);
                appliedDiagnostics.Clear();
                if (body.Errors != null)
                    foreach (var error in body.Errors)
                        AddDiagnostic(error);
                surface.SetDiagnostics(appliedDiagnostics);
                surface.SetDebugState(currentLineNo > 0 ? (int?)currentLineNo : null, inactiveLines);
                surface.SelectionStart = Math.Min(selectionStart, surface.SourceText.Length);
                surface.SelectionLength = Math.Min(selectionLength,
                    Math.Max(0, surface.SourceText.Length - surface.SelectionStart));
            }
            finally { loading = false; }
        }

        public void CutSelection() { surface.CutText(); }

        public void RefreshDiagnostics()
        {
            appliedDiagnostics.Clear();
            if (body.Errors != null)
                foreach (var error in body.Errors)
                    AddDiagnostic(error);
            surface.SetDiagnostics(appliedDiagnostics);
        }

        public void ApplyDiagnostic(ErrorElementBase error)
        {
            AddDiagnostic(error);
            surface.SetDiagnostics(appliedDiagnostics);
        }

        private void AddDiagnostic(ErrorElementBase error)
        {
            var textual = error as TextualErrorElement;
            if (textual == null || textual.TextualEditorElement == null ||
                string.IsNullOrWhiteSpace(error.Description)) return;
            var element = textual.TextualEditorElement;
            var start = EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(surface.SourceText,
                Math.Max(0, element.StartLineNumber), Math.Max(0, element.StartColumnNumber));
            var end = EditorTextCoordinates.GetOffsetFromZeroBasedLineColumn(surface.SourceText,
                Math.Max(0, element.EndLineNumber), Math.Max(0, element.EndColumnNumber));
            var length = Math.Max(1, end - start);
            if (appliedDiagnostics.Any(item => item.Start == start && item.Length == length &&
                item.Message == error.Description)) return;
            appliedDiagnostics.Add(new EditorDiagnostic(start, length, error.Description,
                EditorDiagnosticSeverity.Error, textual.TextualerrorType));
        }

        private void Surface_SourceTextChanged(object sender, EventArgs e)
        {
            if (loading) return;
            if (body.UndoManager != null &&
                !body.UndoManager.ContainsActionOfType(ActionType.logicalAction))
                body.UndoManager.PushAction(new TextualEditorAction(body, body.UndoManager, this));
            SyncBodyFromSurface();
        }

        private void SyncBodyFromSurface()
        {
            if (body.Parent is SFCAction || body.Parent is Transition)
            {
                body.Text = surface.SourceText;
                body.BodyText = surface.SourceText;
                return;
            }

            if (body is BodyST)
            {
                body.Text = surface.SourceText;
                var source = (surface.SourceText ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
                var firstLineEnd = source.IndexOf('\n');
                if (firstLineEnd < 0)
                {
                    body.BodyText = string.Empty;
                    return;
                }
                var lastLineStart = source.LastIndexOf('\n');
                body.BodyText = lastLineStart <= firstLineEnd
                    ? string.Empty
                    : source.Substring(firstLineEnd + 1, lastLineStart - firstLineEnd - 1);
            }
            else
            {
                body.Text = surface.SourceText;
                body.BodyText = surface.SourceText;
            }
        }

        private void Surface_BreakpointsChanged(object sender, EventArgs e)
        {
            if (loading || body.PouBase == null) return;
            var current = new HashSet<int>(surface.BreakpointLines);
            var previous = new HashSet<int>(lastBreakpoints);
            var fb = monitoredInstance as FbdFunctionBlock;
            foreach (var line in current.Except(previous))
                DebuggerDesignEngine.Instance.SetBreakPoint(fb, new TextualProgrammingLocation(body, line - 1));
            foreach (var line in previous.Except(current))
                DebuggerDesignEngine.Instance.ClearBreakPoint(fb, new TextualProgrammingLocation(body, line - 1));
            lastBreakpoints.Clear();
            foreach (var line in current) lastBreakpoints.Add(line);
        }

        private sealed class LegacyCompletionProvider : IEditorCompletionProvider
        {
            private readonly Func<VariableManager> getManager;
            private static readonly string[] Keywords =
            {
                "IF", "THEN", "ELSE", "ELSIF", "END_IF", "CASE", "OF", "END_CASE", "FOR", "TO", "BY", "DO",
                "END_FOR", "WHILE", "END_WHILE", "REPEAT", "UNTIL", "END_REPEAT", "VAR", "VAR_INPUT", "VAR_OUTPUT",
                "VAR_IN_OUT", "VAR_TEMP", "VAR_GLOBAL", "END_VAR", "FUNCTION", "FUNCTION_BLOCK", "PROGRAM",
                "END_FUNCTION", "END_FUNCTION_BLOCK", "END_PROGRAM", "AND", "OR", "NOT", "XOR", "MOD", "TRUE", "FALSE",
                "LD", "ST", "S", "R", "ADD", "SUB", "MUL", "DIV", "GT", "GE", "EQ", "NE", "LE", "LT"
            };

            public LegacyCompletionProvider(Func<VariableManager> getManager) { this.getManager = getManager; }

            public IEnumerable<EditorCompletionItem> GetCompletions(EditorCompletionRequest request)
            {
                var results = new List<EditorCompletionItem>();
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var keyword in Keywords)
                    if (names.Add(keyword))
                        results.Add(new EditorCompletionItem(keyword, keyword, "IEC 61131-3 keyword", "keyword"));

                var manager = getManager();
                if (manager != null)
                {
                    foreach (var variable in manager.GetAllVariables())
                    {
                        if (variable == null || string.IsNullOrWhiteSpace(variable.Name) ||
                            !names.Add(variable.Name)) continue;
                        results.Add(new EditorCompletionItem(variable.Name, variable.Name,
                            variable.TypeName, "variable"));
                    }
                }

                try
                {
                    foreach (PouBase pou in FunctionBlockDepository.Instance.FarinehFunctionBlocks)
                    {
                        if (pou == null || string.IsNullOrWhiteSpace(pou.DisplayName) ||
                            !names.Add(pou.DisplayName)) continue;
                        results.Add(new EditorCompletionItem(pou.DisplayName, pou.DisplayName,
                            "Function block", "FB"));
                    }
                }
                catch { }
                return results;
            }
        }
    }
}