using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class InputVariable : SingleVariable
    {
        public InputVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "InputVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Input;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.InputVars;
        }
    }
}