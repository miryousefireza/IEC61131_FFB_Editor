using DXS.PCE.DataTypes;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class AccessVariable : SingleVariable
    {
        public AccessVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        public override void DoAfterAdd(object sender, VariableTreeEventArgs args)
        {
            if ((args.Action == VariableTreeActions.AddInteractive))// || (args.Action == VariableTreeActions.AddExternalInteractive))
            {
                string variableName = GetNextVariableName();
                //string externalName = args.AddedNode.Name;
                VarCollection varCollection = GetVariableCollection();
                //if (args.Action == VariableTreeActions.AddInteractive)
                //{
                    DXS.Components.DataTypes.AccessVariable accessVariable =
                        new DXS.Components.DataTypes.AccessVariable(varCollection, variableName);
                    accessVariable.TypeName = ElementaryTypesEnum.BOOL.ToString();
                    varCollection.Add(accessVariable);
                    node.Text = variableName;

                    variable = accessVariable;
                //}
                //else
                //{
                //    DXS.Components.DataTypes.AccessVariable accessVariable =
                //        new DXS.Components.DataTypes.AccessVariable(varCollection, externalName);

                //    accessVariable.Type = new Derived(ElementaryTypesEnum.BOOL.ToString());
                //    varCollection.Add(accessVariable);

                //    node.Text = externalName;
                //    variable = accessVariable;
                //}
            }
        }

        public override void DoAfterDelete(object sender, VariableTreeEventArgs args)
        {
            variableTree.VariableManager.DeleteAccessVariable(node.Text);
        }

        protected override string GetVariablePrefix()
        {
            return "AccessVar";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.AccessVar;
        }

        protected override VarCollection GetVariableCollection()
        {
            return variableTree.VariableManager.AccessVars;
        }
    }
}