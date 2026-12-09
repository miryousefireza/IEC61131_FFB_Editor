namespace DXS.PCE.Completion.Contracts
{
    /// <summary>
    /// Vendor-neutral view of an IEC POU source document that can be hosted by an editor.
    /// The contract deliberately excludes WinForms controls, Syncfusion types, compiler
    /// objects, variable managers, and project-model implementation details.
    /// </summary>
    public interface IPouSourceDocument
    {
        string FilePath { get; }
        string PouName { get; }
        string Language { get; }
        string SourceText { get; }
        bool CanEdit { get; }

        /// <summary>Persists the edited body while retaining the document's POU identity.</summary>
        void SaveSourceText(string sourceText);
    }
}
