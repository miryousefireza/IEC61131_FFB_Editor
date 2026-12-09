using System;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class InoutVariables : VariableCollection
    {
        public InoutVariables(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override EventHandler GetMenuItemListener()
        {
            return variableTree.InoutVariableAdd;
        }
    }
}