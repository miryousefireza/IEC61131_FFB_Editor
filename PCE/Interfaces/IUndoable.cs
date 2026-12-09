using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;

namespace DXS.PCE.Interfaces
{
    public interface IUndoable
    {
        IUndoRedoStack UndoManager { get; set; }
        void PushAction(IUndoRedoAction action);
        void Undo();
        void Redo();
        void ResetVersion(IVersion version);
        IVersion GetInitialVersion();
    }
}
