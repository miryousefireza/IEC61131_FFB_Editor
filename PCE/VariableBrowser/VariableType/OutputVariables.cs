using System;
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableBrowser.VariableType;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class OutputVariables : VariableCollection
    {
        public OutputVariables(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override EventHandler GetMenuItemListener()
        {
            return variableTree.OutputVariableAdd;
        }
    }
}