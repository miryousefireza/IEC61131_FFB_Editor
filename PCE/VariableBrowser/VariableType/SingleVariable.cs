using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming;
using DXS.PCE.Naming.Tools;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public abstract class SingleVariable : VariableTreeNodeType
    {
        protected Variable variable;
        public Variable Variable
        {
            get { return variable; }
        }

        public SingleVariable(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
            if (extraObject is VariableBase)
            {
                variable = (Variable) extraObject;
                variable.VariableTreeNodeType = this;
            }
        }

        public override void DoAfterAdd(object sender, VariableTreeEventArgs args)
        {
            if (args.Action == VariableTreeActions.AddInteractive)
            {

                string variableName = string.IsNullOrEmpty(args.AddedNode.Text)
                                          ? GetNextVariableName()
                                          : args.AddedNode.Text;
                var variableClass = GetVariableClass();
                var variableCollection = variableTree.VariableManager.GetVarCollection(variableClass);
                Variable var;
                if (variableClass == VariableClass.Extern)
                    var = new DataTypes.ExternalVariable(variableCollection, variableName);
                else if (variableClass == VariableClass.Data)
                    var = new DataTypes.DataVariable(variableCollection, variableName);
                else
                    var = new Variable(variableCollection, variableName);
                variable = var;
                var.TypeName = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL].ToString();
                variableCollection.Add(var);
                var.VariableTreeNodeType = this;
                node.Deletable = !var.ReadOnly;
                node.Editable = !var.ReadOnly;
                node.Text = variableName;
                variable = var;
            }
            else if (args.Action == VariableTreeActions.AddExternal)
            {
                variableTree.VariableManager.getVarCollection(GetVariableClass()).Add(Variable);
            }
            else if (args.Action == VariableTreeActions.Copy)
            {
                //var curVar = this.Varia
                string variableName = args.AddedNode.Text;
                VariableClass variableClass = GetVariableClass();
                VarCollection variableCollection = variableTree.VariableManager.GetVarCollection(variableClass);
                //var var1 = Variable.Clone(variableCollection);
                Variable var;
                if (args.AddedNode.Parent.Text == "Data Variables")
                {
                    var = new DataTypes.DataVariable(variableCollection, args.AddedNode.Name, ElementaryTypesEnum.BOOL.ToString());
                }
                else var = new Variable(variableCollection, variableName);
                 var.VariableTreeNodeType = this;
                variableCollection.Add(var);
                variable = var;
                node.Deletable = !var.ReadOnly;
                node.Editable = !var.ReadOnly;
            }
        }

        public override void DoBeforeRename(object sender, VariableTreeCancelEventArgs args)
        {
            string newVarName = args.NewLabel.Trim();
            var additionalInfo = "";
            var pou = variableTree.VariableManager.Pou;
            if (!NameValidityChecker.IsValidVariableName(newVarName, pou,out additionalInfo))
            {
                args.Cancel = true;
                return;                
            }
            if (variableTree.VariableManager.getVariableByName(newVarName) != null ||(variableTree.VariableManager.Pou !=null && variableTree.VariableManager.Pou.Body.IdentifierExists(newVarName)))
            {
                DialogManager.Show(string.Format("A variable with name '{0}' already exists."+ additionalInfo, args.NewLabel));
                args.Cancel = true;
            }
        }

        public override void DoAfterRename(object sender, VariableTreeEventArgs args)
        {
            var v = variableTree.VariableManager.getVariableByName(args.PreviousLabel);
            if (v != null)
            {
              v.Name = node.Text.Trim();

            }
            node.Text = node.Text.Trim();
            variableTree.VariableManager.Pou.InternalApplyRenameVariableInstance(args.PreviousLabel, node.Text, null);
            BlockDepository.PropagateRenameVariableToBlocks(variableTree.VariableManager.POUName,args.PreviousLabel,node.Text,new CompositeUndoRedoAction());
           
        }
         

        public override void DoAfterDelete(object sender, VariableTreeEventArgs args)
        {
            variableTree.VariableManager.Delete(node.Text);
  

            node.Text = node.Text.Trim();
            variableTree.VariableManager.Pou.InternalApplyDeleteVariableInstance(node.Text, null);
            BlockDepository.PropagateRemoveVariableToBlocks(variableTree.VariableManager.POUName, args.PreviousLabel, new CompositeUndoRedoAction(),MainManager.variableBrowser1.VariableTree.UpdateInternalProgress);
        }


        public override void DoBeforeDelete(object sender, VariableTreeCancelEventArgs args)
        {
            VariableBase v = variableTree.VariableManager.FindVariable(node.Text);
            if (v == null || !v.Browsable)
                args.Cancel = true;
//            base.DoBeforeDelete(sender, args);
        }
        
       
      
        protected string GetNextVariableName()
        {
            var mgr = variableTree.VariableManager.Pou.NameManager;
            string prefix = GetVariablePrefix();
            var names = MainManager.Instance.ProjectExplorerTree.XmlTreeView.NameManager.NodeNamesList;
            names.AddRange(variableTree.VariableManager.LinearVariables.NamesToLower);
            if (mgr is PouNameManager)
                names.AddRange(NameManagerBase.ConvertToArray(((PouNameManager)mgr).FunctionBlockNames));
            if (mgr is FFBNameManager)
                names.AddRange(NameManagerBase.ConvertToArray(((FFBNameManager)mgr).FunctionNames));

            var res = mgr.GetNewName(NamingElementType.Variable, prefix, names);
            /*int suffix = 0;
            while (variableTree.VariableManager.getVariableByName(prefix + suffix) != null)
            {
                suffix++;
            }
            return prefix + suffix;*/
            return res;
        }

        protected abstract string GetVariablePrefix();

        protected abstract VariableClass GetVariableClass();

        protected abstract VarCollection GetVariableCollection();

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var nodeVar = ((SingleVariable) node.Tag);
            var contextMenuStrip = base.GetContextMenuStrip();
            {
                if (node.Editable)
                {
                    var renameMenuItem = new ToolStripMenuItem("Rename");
                    renameMenuItem.Click += variableTree.VariableRename;
                    contextMenuStrip.Items.Add(renameMenuItem);
                    renameMenuItem.Visible = !nodeVar.Variable.ReadOnly;
                }
                if (Node.Deletable)
                {
                    var deleteMenuItem = new ToolStripMenuItem("Delete");
                    deleteMenuItem.Click += variableTree.VariableDelete;
                    contextMenuStrip.Items.Add(deleteMenuItem);
                    deleteMenuItem.Visible = !nodeVar.Variable.ReadOnly;
                }
                if (node.Tag != null && !(node.Tag is Variables) && !(node.Tag is VariableCollection))
                {
                    var copyMenuItem = new ToolStripMenuItem("Copy");
                    copyMenuItem.Click += variableTree.CopyVariable;
                    contextMenuStrip.Items.Add(copyMenuItem);
                }
            }
            if (node.Tag != null && !(node.Tag is Variables) && !(node.Tag is VariableCollection))
            {
                var findMenuItem = new ToolStripMenuItem("Find Usage");
                findMenuItem.Click += variableTree.VariableFindUsage;
                contextMenuStrip.Items.Add(findMenuItem);
            }

            return contextMenuStrip;
        }
     
        public override object GetPropertyObject()
        {
            return variable;
        }
    }
}
