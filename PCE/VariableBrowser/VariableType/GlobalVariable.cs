using DXS.PCE.DataTypes;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class GlobalVariable : SingleVariable
    {
        public GlobalVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "GlobalVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Global;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.GlobalVars;
        }
    }
}