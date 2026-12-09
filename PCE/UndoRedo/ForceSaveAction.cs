
using DXS.PCE.Interfaces;

namespace DXS.PCE.UndoRedo
{
    public interface IForceSaveAction{}
    public interface IToBeSavedAction{}
    public class ForceSaveAction:SingleUndoRedoAction, IForceSaveAction
    {
        public ForceSaveAction(IUndoRedoStack stack, IUndoable owner)
            : base(stack, owner)
        {
        }

        public ForceSaveAction(IUndoable owner)
            : base(owner)
        {
        }

        public override void Undo()
        {
        }

        public override void Redo()
        {
        }

        public override void finalize()
        {
        }
    } 

    public class GraphicalForceSaveAction: SingleUndoRedoAction, IGraphicalAction
    {
        public GraphicalForceSaveAction(IUndoable owner)
            : base(owner)
        {
        }

        public override void Undo()
        {
        }

        public override void Redo()
        {
        }

        public override void finalize()
        {
        }
    }
}
