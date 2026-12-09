using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FBDPinRenameAction : SingleUndoRedoAction, ILogicalAction, IVariableAction
    {
        protected FBDPin renamedPin;
        protected string previousLabel;
        protected FbdFunctionFunctionBlockBase fbdFunctionFunctionBlockBase;


        public FBDPinRenameAction(FbdFunctionFunctionBlockBase fb, FBDPin renamedPin, string previousLabel)
            : base(fb != null && fb.ParentBody != null ? fb.ParentBody.EditorBase : null)
        {
            this.renamedPin = renamedPin;
            this.previousLabel = previousLabel;
            this.fbdFunctionFunctionBlockBase = fb;
        }

        public override string Description
        {
            get { return "FBDPin Rename"; }
        }

        public override void Undo()
        {
            fbdFunctionFunctionBlockBase.ApplyRenameVariable(renamedPin.Name, previousLabel, null);
            OnAfterUndo();
        }

        public override void Redo()
        {
            fbdFunctionFunctionBlockBase.ApplyRenameVariable(previousLabel, renamedPin.Name, null);
            OnAfterRedo();
        }

        public override void finalize()
        {
        }
    }
}