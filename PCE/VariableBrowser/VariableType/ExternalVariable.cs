using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class ExternalVariable : SingleVariable
    {
        public ExternalVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        protected override string GetVariablePrefix()
        {
            return "ExternalVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Extern;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.ExternalVars;
        }
    }

}