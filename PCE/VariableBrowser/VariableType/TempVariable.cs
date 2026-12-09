using DXS.PCE.DataTypes;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class TempVariable : SingleVariable
    {
        public TempVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "TempVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Temp;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.TempVars;
        }
    }
}