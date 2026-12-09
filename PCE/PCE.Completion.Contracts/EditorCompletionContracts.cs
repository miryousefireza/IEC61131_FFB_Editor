using System.Collections.Generic;

namespace DXS.PCE.Completion.Contracts
{
    /// <summary>Immutable request snapshot shared by the legacy and native ST/IL editors.</summary>
    public sealed class EditorCompletionRequest
    {
        public EditorCompletionRequest(string sourceText, string prefix, int line, int column, string currentLineText)
        {
            SourceText = sourceText ?? string.Empty;
            Prefix = prefix ?? string.Empty;
            Line = line;
            Column = column;
            CurrentLineText = currentLineText ?? string.Empty;
        }

        public string SourceText { get; private set; }
        public string Prefix { get; private set; }
        public int Line { get; private set; }
        public int Column { get; private set; }
        public string CurrentLineText { get; private set; }
    }

    /// <summary>Vendor-neutral completion item; no WinForms or Syncfusion types are exposed.</summary>
    public sealed class EditorCompletionItem
    {
        public EditorCompletionItem(string displayText, string insertText, string description = null, string imageKey = null)
        {
            DisplayText = displayText ?? string.Empty;
            InsertText = insertText ?? string.Empty;
            Description = description ?? string.Empty;
            ImageKey = imageKey ?? string.Empty;
        }

        public string DisplayText { get; private set; }
        public string InsertText { get; private set; }
        public string Description { get; private set; }
        public string ImageKey { get; private set; }
    }

    /// <summary>Per-document provider. Implementations are called synchronously on the editor UI thread.</summary>
    public interface IEditorCompletionProvider
    {
        IEnumerable<EditorCompletionItem> GetCompletions(EditorCompletionRequest request);
    }
}
