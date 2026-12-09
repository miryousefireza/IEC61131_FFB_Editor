using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.VariableBrowser
{
    public abstract class CompositeVariableAction : CompositeUndoRedoAction, IVariableAction
    {
    }

    internal class RenameVariableCompositeAction : CompositeVariableAction
    {
        public override string Description
        {
            get { return "Variable tree rename"; }
        }
    }

    internal class GlobalRenameVariableCompositeAction : RenameVariableCompositeAction, IGlobalVariableAction
    {
    }
}