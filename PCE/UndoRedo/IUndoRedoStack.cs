using System.Collections.Generic;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.UndoRedo
{
    public enum ActionType
    {
        variableAction,
        globalVariableAction,
        logicalAction,
        graphicalAction,
        forceSaveAction,
        treepropagatingAction, //like renaming action/transitions
        forceRefreshScheduleAction,
        propagateEditorActionToTree,
        blockInstanceEditorRelatedAction //like when you set smartObj for a block of an editor opened by double clicking on another block 
    }

    public interface IUndoRedoStack
    {
        bool Active { get; set; }
        bool Enable { get; set; }
        string OwnerName { get; set; }
        bool CanUndoRedo { get; }
        bool CanDiscardChanges { get; }
        bool ContainsDependentAction { get; }
        string LastDependentActionEditorName { get; }
    
        IUndoRedoAction Peek();
        void PushAction(IUndoRedoAction undoRedoAction);
        void Undo();
        void Redo();
        void ClearStack();

        void SetOwnerToNull();

        void MarkAsSaved(IVersion version);
        //void MarkAsLastAppliedChangePoint(ChangePointType type);
        bool IsSaved();
        bool IsEmpty();
        void ResetSaveIndex();

        bool ContainsActionOfType(ActionType type);

        List<IUndoRedoAction> GetUndoElements();
        List<IUndoRedoAction> GetRedoElements();
        IUndoRedoAction GetCurrentAction();
        List<IUndoRedoAction> GetNotAppliedChanges(ChangePointType type);
        bool HasUnappliedChanges(out List<IUndoRedoAction> changes, ChangePointType type);
        void OnUndoStackChanged();
    }
}