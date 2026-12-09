using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FBDPinRemoveAction : SingleUndoRedoAction, ILogicalAction, IVariableAction
    {
        private FBDPin deletedPin;
        private Fbd parentBeforeDelete;
        private FbdFunctionFunctionBlockBase fbdFunctionFunctionBlockBase;

        public FBDPinRemoveAction(FbdFunctionFunctionBlockBase fb, FBDPin deletedPin,
                                  Fbd parentBeforeDelete)
            : base(fb!=null&&fb.ParentBody!=null?fb.ParentBody.EditorBase:null)
        {
            this.deletedPin = deletedPin;
            this.parentBeforeDelete = parentBeforeDelete;
            fbdFunctionFunctionBlockBase = fb;
        }

        public override string Description
        {
            get { return "FBDPin Delete"; }
        }

        public override void Undo()
        {
            fbdFunctionFunctionBlockBase.ApplyAddVariable(deletedPin.Name, null);
            OnAfterUndo();
        }

        public override void Redo()
        {
            fbdFunctionFunctionBlockBase.ApplyRemoveVariable(deletedPin.Name, null);
            OnAfterRedo();
        }

        public override void finalize()
        {
        }
    }
}