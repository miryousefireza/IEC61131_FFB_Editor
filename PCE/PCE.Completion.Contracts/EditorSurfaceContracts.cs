using System;
using System.Collections.Generic;

namespace DXS.PCE.Completion.Contracts
{
    /// <summary>
    /// Vendor-neutral contract for a textual editor surface. The contract deliberately
    /// contains no WinForms, Syncfusion, compiler, or project-model types so both the
    /// legacy host and the native WinForms host can adapt to it independently.
    /// </summary>
    public interface IEditorSurface
    {
        string SourceText { get; set; }
        int SelectionStart { get; set; }
        int SelectionLength { get; set; }
        bool IsReadOnly { get; set; }

        int CurrentLine { get; }
        int CurrentColumn { get; }
        IReadOnlyCollection<int> BreakpointLines { get; }

        event EventHandler SourceTextChanged;
        event EventHandler BreakpointsChanged;

        void NavigateToPosition(int lineNumber, int columnNumber);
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
