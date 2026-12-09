namespace DXS.PCE.UndoRedo
{
    //NOTE: Any implementing class must implement some of IVariableAction, ILogicalAction or IGraphicalAction interfaces as well,
    //NOTE: according to its functionality and influence on build process

    public interface IUndoRedoAction
    {
        string Description { get; }
        bool IsSingleAction { get; }
        bool CanUndoRedoAction { get; }
        bool CanDiscardChanges { get; }
        bool IsDependent { get; }

        void SetOwnerToNull();

        void Undo();

        void Redo();

        void finalize();

        bool ContainsActionOfType(ActionType type);
    }

    public interface ILogicalAction
    {
    }

    public interface IGraphicalAction
    {
    }
}