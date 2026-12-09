using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Interfaces
{
    public interface IPage
    {
        #region Properties

        bool IsEnabled { get; }
        bool IsSaved { get; }
        IUndoRedoStack History { get; } //for undo and redo
        Form FormView { get; } //contain  viewing part of the page that shows to user
        object Tag { get; }

        #endregion

        #region Methods

        void ShowError(EditorErrorElementBase error);

        void Refresh();

        #endregion

        #region Events

        event TNotifyEvent OnChange;

        #endregion

        #region IEditor

        //the old code move here for compatible with old code when you chagend those remove this
        bool Compile(BodyContainer bodyContainer); //this function moved here from ICompilable 
        VariableManager VariableManager { get; }
        BlockDepository BlockDepository { get; }
        string Name { get; }
        PropertyGrid PropertyGrid { get; }
        Body BodyBase { get; }

        Icon Icon { get; }
        void Undo();
        void Redo();
        void SetNormalMode();
        void SetScrollMode();
        bool Check();
        void UndoBase();
        void RedoBase();

        #endregion
    }
}