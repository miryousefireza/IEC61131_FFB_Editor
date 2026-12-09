using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FBDPinAddAction : SingleUndoRedoAction, ILogicalAction, IVariableAction
    {
        protected FBDPin addedPin;
        protected Fbd parentNode;
        protected FbdFunctionFunctionBlockBase fbdFunctionFunctionBlockBase;

        public FBDPinAddAction(FbdFunctionFunctionBlockBase fb, FBDPin addedPin, Fbd parent)
            : base((fb != null && fb.ParentBody!=null) ? fb.ParentBody.EditorBase : null)
        {
            this.addedPin = addedPin;
            fbdFunctionFunctionBlockBase = fb;
            parentNode = parent;
        }

        public override string Description
        {
            get { return "FBDPin Add"; }
        }

        public override void Undo()
        {
            fbdFunctionFunctionBlockBase.ApplyRemoveVariable(addedPin.Name, null);
            OnAfterUndo();
        }

        public override void Redo()
        {
            fbdFunctionFunctionBlockBase.ApplyAddVariable(addedPin.Name, null);
            OnAfterRedo();
        }

        public override void finalize()
        {
        }
    }
}