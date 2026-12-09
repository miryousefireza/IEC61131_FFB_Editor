using System;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class ExternalVariables : VariableCollection
    {
        public ExternalVariables(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override EventHandler GetMenuItemListener()
        {
            return variableTree.ExternalVariableAdd;
        }
    }
}