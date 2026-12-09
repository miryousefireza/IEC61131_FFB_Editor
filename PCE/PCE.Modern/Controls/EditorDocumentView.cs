using System.Text;
using System.Security.Cryptography;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace DXS.PCE.Modern.Controls
{
    internal sealed class EditorDocumentView : UserControl
    {
        private bool isDirty;
        private bool loading;
        private Encoding fileEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
        private string newline = Environment.NewLine;
        private byte[]? lastSavedContentHash;

        public CodeEditorView Editor { get; }
        public string? FilePath { get; private set; }
        public bool IsDirty => isDirty;
        public string DocumentTitle => Path.GetFileName(FilePath ?? "Untitled.st") + (isDirty ? " *" : string.Empty);

        public event EventHandler? DocumentChanged;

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
