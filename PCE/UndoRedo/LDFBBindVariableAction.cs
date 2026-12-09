using DXS.PCE.DataTypes;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.UndoRedo
{
    public class LDFBBindVariableAction: SingleUndoRedoAction, IVariableAction
    {
        private readonly string oldValue;
        private readonly string newValue;
        private readonly bool wasConstant;
        private readonly bool isConstant;
        private readonly LDPin relatedPin;

        public LDFBBindVariableAction(IUndoable owner, LDPin relatedPin, string oldVal, string newVal, bool wasConstant, bool isConstant)
            : base(owner)
        {
            this.relatedPin = relatedPin;
            this.wasConstant = wasConstant;
            this.isConstant = isConstant;
            oldValue = oldVal;
            newValue = newVal;
        }

        public override void Undo()
        {
            relatedPin.IsConstant = wasConstant;
            relatedPin.ConnectedTo = oldValue;
        }

        public override void Redo()
        {
            relatedPin.IsConstant = isConstant;
            relatedPin.ConnectedTo = newValue;
        }

        public override void finalize()
        {
        }
    }
}
