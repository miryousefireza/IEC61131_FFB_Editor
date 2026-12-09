using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.Debugging;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main.Property;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.Interfaces
{
    public class ReadonlySetting
    {
        public bool AddRemoveEnabled { get; set; }
        public bool ParameterEditingEnabled { get; set; }
        public bool Enabled { get; set; }
        public bool PropertyEditEnabled { get; set; }
    }
    public interface IEditor : ICompilable, IUndoable
    {
        VariableManager VariableManager { get; set; }
        string Name { get; set; }
        PCEPropertyGrid PropertyGrid { get; set; }
        Body BodyBase { get; set; }
        Icon Icon { get; }
        bool ReadOnly { get; set; }
        void SetInsertElementMode(int elemType, string elementName,string manidDevId);
        void SetNormalMode();
        void SetScrollMode();
        bool Check(ErrorElementCollection ErrorsList);
        void SelectAll();
        void CopySelectionToClipboard();
        FbdDeviceBlock MonitoredInstance
        {
            get; 
        }//The FunctionBlock layed on cotrolstrategy
        string ClickPath { get; set; }
        FBInstance BlockInstance { get; set; }//This will be not null when editor is doubleclicked
        VariableManager BlockInstanceVM { get;}
        void Paste();
        void DeleteSelectedElements();
        void RemoveDebuggingUI();

        IVersion SaveEditorData();
        void DiscardChanges();
        bool CanDiscardChanges{ get;}

        void PrintPreview();

        void CleanUpEditor();
        void Dispose();
    }

    /// <summary>
    /// Additional operations required by textual ST/IL debugging and breakpoint navigation.
    /// Keeping this contract separate from the concrete Syncfusion control lets the document
    /// model and debugger target another editor implementation without changing their logic.
    /// </summary>
    public interface ITextualEditor : IEditor
    {
        int CurrentLineNo { get; set; }
        List<BreakPointDetail> getBreakPoints();
        void ApplyCurrentToUI(int newCurrentLineNumber);
        void ApplyInactiveToUI(int lineNumber, bool inactiveStatus);
        void RemoveCurrentFromUI();
        void updateBody();
        /// <summary>Moves the caret to a one-based line/column and gives the editor focus.</summary>
        void NavigateToPosition(int lineNumber, int columnNumber);
        /// <summary>Refreshes the textual editor from its associated Body model.</summary>
        void RefreshEditorText();
        /// <summary>Cuts the current selection using the editor's native cut behavior.</summary>
        void CutSelection();
        /// <summary>Reapplies diagnostics decorations after the error list changes.</summary>
        void RefreshDiagnostics();
        /// <summary>Applies one compiler/parser diagnostic to the textual document.</summary>
        void ApplyDiagnostic(ErrorElementBase error);
    }

}
