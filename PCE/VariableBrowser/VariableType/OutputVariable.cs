using DXS.PCE.DataTypes;
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableBrowser.VariableType;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class OutputVariable : SingleVariable
    {
        public OutputVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "OutputVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Output;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.OutputVars;
        }
    }
}