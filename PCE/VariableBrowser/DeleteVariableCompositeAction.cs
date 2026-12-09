using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.VariableBrowser
{
    public class DeleteVariableCompositeAction : CompositeVariableAction
    {
        public override string Description
        {
            get { return "Variable tree delete"; }
        }
    }

    internal class GlobalDeleteVariableCompositeAction : DeleteVariableCompositeAction, IGlobalVariableAction
    {
    }
}