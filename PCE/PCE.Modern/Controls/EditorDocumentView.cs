using System.Text;
using System.Security.Cryptography;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DXS.PCE.Completion.Contracts;
namespace DXS.PCE.Modern.Controls
{
    internal sealed class EditorDocumentView : UserControl, IEditorSurface
    {
        private bool isDirty;
        private bool loading;
        private Encoding fileEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        private string newline = Environment.NewLine;
        private byte[]? lastSavedContentHash;
        private readonly Action<string>? legacyPouSave;

        public CodeEditorView Editor { get; }

        // Expose the document through the vendor-neutral editor contract. The view
        // remains responsible for persistence and dirty tracking; the child control
        // remains responsible for rendering and editing interactions.
        public string SourceText
        {
            get => Editor.SourceText;
            set => Editor.SourceText = value;
        }

        public int SelectionStart
        {
            get => Editor.SelectionStart;
            set => Editor.SelectionStart = value;
        }

        public int SelectionLength
        {
            get => Editor.SelectionLength;
            set => Editor.SelectionLength = value;
        }

        public bool IsReadOnly
        {
            get => Editor.IsReadOnly;
            set => Editor.IsReadOnly = value;
        }

        public int CurrentLine => Editor.CurrentLine;
        public int CurrentColumn => Editor.CurrentColumn;
        public IReadOnlyCollection<int> BreakpointLines => Editor.BreakpointLines;
        public IReadOnlyList<EditorDiagnostic> Diagnostics => Editor.Diagnostics;

        public void SetDebugState(int? currentExecutionLine, IEnumerable<int> inactiveLines) =>
            Editor.SetDebugState(currentExecutionLine, inactiveLines);

        public event EventHandler SourceTextChanged
        {
            add => Editor.SourceTextChanged += value;
            remove => Editor.SourceTextChanged -= value;
        }

        public event EventHandler BreakpointsChanged
        {
            add => Editor.BreakpointsChanged += value;
            remove => Editor.BreakpointsChanged -= value;
        }

        public void NavigateToPosition(int lineNumber, int columnNumber) =>
            Editor.NavigateToPosition(lineNumber, columnNumber);
        public void SetDiagnostics(IEnumerable<EditorDiagnostic> diagnostics) => Editor.SetDiagnostics(diagnostics);
        public bool NavigateToDiagnostic(int diagnosticIndex) => Editor.NavigateToDiagnostic(diagnosticIndex);
        public void UndoEdit() => Editor.UndoEdit();
        public void RedoEdit() => Editor.RedoEdit();
        public void CutText() => Editor.CutText();
        public void CopyText() => Editor.CopyText();
        public void PasteText() => Editor.PasteText();
        public void SelectAllText() => Editor.SelectAllText();
        public void FocusEditor() => Editor.FocusEditor();
        public bool FindNext(string search, bool matchCase = false) => Editor.FindNext(search, matchCase);
        public void ReplaceSelection(string replacement) => Editor.ReplaceSelection(replacement);
        public int ReplaceAll(string search, string replacement, bool matchCase = false) =>
            Editor.ReplaceAll(search, replacement, matchCase);
        public void ZoomIn() => Editor.ZoomIn();
        public void ZoomOut() => Editor.ZoomOut();
        public void ResetZoom() => Editor.ResetZoom();
        public string? FilePath { get; private set; }
        public bool IsDirty => isDirty;
        public bool IsLegacyPouDocument => legacyPouSave != null;
        public string DocumentTitle => Path.GetFileName(FilePath ?? "Untitled.st") + (isDirty ? " *" : string.Empty);

        public event EventHandler? DocumentChanged;

        public EditorDocumentView(IPouSourceDocument legacyPou)
        {
            if (legacyPou == null) throw new ArgumentNullException(nameof(legacyPou));
            if (!legacyPou.CanEdit) throw new InvalidOperationException("This compressed POU is read-only.");

            Dock = DockStyle.Fill;
            FilePath = Path.GetFullPath(legacyPou.FilePath);
            legacyPouSave = legacyPou.SaveSourceText;
            Editor = new CodeEditorView();
            Editor.SetDocumentLanguage(legacyPou.Language);
            Editor.SourceTextChanged += (_, _) =>
            {
                if (!loading) SetDirty(true);
            };
            Controls.Add(Editor);
            loading = true;
            Editor.SourceText = legacyPou.SourceText;
            loading = false;
            SetDirty(false);
        }

        public EditorDocumentView(string? filePath = null, string? initialText = null)
        {
            Dock = DockStyle.Fill;
            Editor = new CodeEditorView();
            Editor.SourceTextChanged += (_, _) =>
            {
                if (!loading) SetDirty(true);
            };
            Controls.Add(Editor);
            if (!string.IsNullOrWhiteSpace(filePath))
            {
                FilePath = Path.GetFullPath(filePath);
                LoadFromDisk();
            }
            else
            {
                loading = true;
                Editor.SourceText = initialText ?? "(* New IEC 61131-3 program *)\r\nPROGRAM MainProgram\r\nVAR\r\nEND_VAR\r\n\r\nEND_PROGRAM";
                loading = false;
                SetDirty(false);
            }
        }

        public bool Save()
        {
            if (string.IsNullOrWhiteSpace(FilePath)) return false;

            if (legacyPouSave != null)
            {
                legacyPouSave(Editor.SourceText);
                SetDirty(false);
                return true;
            }

            // Refuse to overwrite a file that changed outside this editor since it was
            // loaded/saved. This protects engineering source from silent lost updates.
            if (lastSavedContentHash != null)
            {
                if (!File.Exists(FilePath))
                    throw new IOException("The source file was deleted or moved outside the editor. Use Save As to create a new file.");
                var currentHash = ComputeHash(File.ReadAllBytes(FilePath));
                if (!HashesEqual(lastSavedContentHash, currentHash))
                    throw new IOException("The source file was modified outside this editor. Your edits were preserved; compare the external changes and use Save As if you want to keep this version.");
            }

            // Preserve the source file's original encoding and newline convention. PLC
            // toolchains can be sensitive to legacy encodings and byte-order marks.
            var text = Editor.SourceText;
            if (newline != "\n") text = text.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", newline);
            var directory = Path.GetDirectoryName(FilePath);
            if (string.IsNullOrEmpty(directory)) throw new IOException("The document path has no parent directory.");
            var temporaryPath = Path.Combine(directory, "." + Path.GetFileName(FilePath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream, fileEncoding))
                    writer.Write(text);

                if (File.Exists(FilePath))
                {
                    var backupPath = temporaryPath + ".bak";
                    try { File.Replace(temporaryPath, FilePath, backupPath, ignoreMetadataErrors: true); }
                    finally { if (File.Exists(backupPath)) File.Delete(backupPath); }
                }
                else
                {
                    File.Move(temporaryPath, FilePath);
                }
            }
            finally
            {
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
            }
            lastSavedContentHash = ComputeHash(File.ReadAllBytes(FilePath));
            SetDirty(false);
            return true;
        }

        public void SaveAs(string path)
        {
            if (legacyPouSave != null)
                throw new InvalidOperationException("Save As is not supported for a legacy POU document because its project identity and references must be updated by the legacy project model.");
            var previousPath = FilePath;
            var previousHash = lastSavedContentHash;
            FilePath = Path.GetFullPath(path);
            if (!string.Equals(previousPath, FilePath, StringComparison.OrdinalIgnoreCase))
                lastSavedContentHash = null;
            try
            {
                if (!Save()) throw new IOException("The document could not be saved.");
                DocumentChanged?.Invoke(this, EventArgs.Empty);
            }
            catch
            {
                FilePath = previousPath;
                lastSavedContentHash = previousHash;
                throw;
            }
        }

        private void LoadFromDisk()
        {
            if (FilePath is null) return;
            loading = true;
            try
            {
                using (var reader = new StreamReader(FilePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                {
                    var text = reader.ReadToEnd();
                    fileEncoding = reader.CurrentEncoding;
                    newline = DetectNewline(text);
                    Editor.SourceText = text;
                    lastSavedContentHash = ComputeHash(File.ReadAllBytes(FilePath));
                }
            }
            finally { loading = false; }
            SetDirty(false);
        }

        private static byte[] ComputeHash(byte[] content)
        {
            using (var sha = SHA256.Create()) return sha.ComputeHash(content);
        }

        private static bool HashesEqual(byte[] left, byte[] right)
        {
            if (left.Length != right.Length) return false;
            var difference = 0;
            for (var i = 0; i < left.Length; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }

        private static string DetectNewline(string text)
        {
            var crlf = text.IndexOf("\r\n", StringComparison.Ordinal);
            var lf = text.IndexOf('\n');
            var cr = text.IndexOf('\r');
            if (crlf >= 0 && (lf == crlf + 1) && (cr < 0 || cr == crlf)) return "\r\n";
            if (lf >= 0) return "\n";
            if (cr >= 0) return "\r";
            return Environment.NewLine;
        }

        private void SetDirty(bool value)
        {
            if (isDirty == value) return;
            isDirty = value;
            DocumentChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
