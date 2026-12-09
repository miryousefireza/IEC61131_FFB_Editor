using System;
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableBrowser.VariableType;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class GlobalVariables : VariableCollection
    {
        public GlobalVariables(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override EventHandler GetMenuItemListener()
        {
            return variableTree.GlobalVariableAdd;
        }
    }
}