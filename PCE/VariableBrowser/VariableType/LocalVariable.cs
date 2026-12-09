using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class LocalVariable : SingleVariable
    {
        public LocalVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "LocalVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Local;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.LocalVars;
        }
    }
}