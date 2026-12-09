using System;
using DXS.PCE.Interfaces;

namespace DXS.PCE.UndoRedo
{
    public interface IEditorPropagatingActionToTree { }
    public interface IForceRefreshScheduleAction{}
    public class ForceRefreshScheduleUndoRedoAction:SingleUndoRedoAction, IForceRefreshScheduleAction
    {
        public ForceRefreshScheduleUndoRedoAction(IUndoable owner)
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
