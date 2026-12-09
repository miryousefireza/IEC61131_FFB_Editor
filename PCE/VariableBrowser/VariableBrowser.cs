using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableBrowser.VariableType;
using DXS.PCE.VariableManagement;
using System.Linq;
using System.Linq.Expressions;
namespace DXS.PCE.VariableBrowser
{
    public partial class VariableBrowser : UserControl
    {
        private VariableManager variableManager;

        public VariableBrowser()
        {
            InitializeComponent();
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set
            {
                if (value == null)
                {
                    return;
                }
                variableManager = value;
                variableTree.VariableManager = value;
                //variableTree.FillTree(value);
            }
        }

        public VariableTree VariableTree
        {
            get { return variableTree; }
        }

        public void FillTree(bool allow)
        {
            if (variableManager != null)
                variableTree.FillTree(variableManager, allow);
        }

        public VariableTreeNode FindVariableTreeNode(Variable variable)
        {
            foreach (VariableTreeNode treeNode in this.VariableTree.TreeView.Nodes)
            {
                var res = FindVariableTreeNode(treeNode,variable);
                if (res!=null)
                    return res;
            }
            return null;
        }
        public VariableTreeNode FindVariableTreeNode(VariableTreeNode parent, Variable variable)
        {
            foreach (VariableTreeNode treeNode in parent.Nodes)
            {
                if (string.Equals(treeNode.Text, variable.Name, StringComparison.CurrentCultureIgnoreCase))
                {
                    return treeNode;
                }
                foreach (VariableTreeNode cnode in parent.Nodes)
                {
                    var res = FindVariableTreeNode(cnode, variable);
                    if (res != null)
                        return res;
                }
            }
            return null;
        }

        private void variableTree_BeforeAddEvent(object sender, VariableTreeCancelEventArgs args)
        {
            string className = args.TypeOfNodeToBeAdded;
            ConstructorInfo constructorInfo =
                Type.GetType(className).GetConstructor(
                    new[] {typeof (VariableTree), typeof (VariableTreeNode), typeof (object)});
            var variableTreeNodeType =
                (VariableTreeNodeType) constructorInfo.Invoke(new[] {sender, null, null});
            if (variableTreeNodeType != null)
            {
                variableTreeNodeType.DoBeforeAdd(sender, args);
            }

           
        }


        private void variableTree_AfterAddEvent(object sender, VariableTreeEventArgs args,
                                                CompositeUndoRedoAction compAction)
        {
            var variableTreeNodeType = args.AddedNode.Tag as VariableTreeNodeType;
            if (variableTreeNodeType == null)
            {
                string className = args.AddedNode.ClassTypeName;
                ConstructorInfo constructorInfo =
                    Type.GetType(className).GetConstructor(
                        new [] {typeof (VariableTree), typeof (VariableTreeNode), typeof (object)});
                variableTreeNodeType =
                    (VariableTreeNodeType)
                    constructorInfo.Invoke(new [] {sender, args.AddedNode, args.AddedNode.Tag});
            }
            variableTreeNodeType.DoAfterAdd(sender, args);
            if ((args.Action == VariableTreeActions.AddInteractive)
                || (args.Action == VariableTreeActions.AddExternal)
                || (args.Action == VariableTreeActions.Copy)
                )
            {
                string newVarName = args.AddedNode.Text;
                //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER                 
                BlockDepository.PropagateAddVariableToBlocks(variableManager.POUName, newVarName, compAction);
            }
        if (args.Action == VariableTreeActions.AddInteractive)
            VariableTree.FillTree(variableManager,true);
                //DoOnChangeVariables();
        }

        private void DoOnChangeVariables()
        {
       //     variableManager.Pou.UpdateRelativeIndexes();
        }

       
        private void variableTree_BeforeDeleteEvent(object sender, VariableTreeCancelEventArgs args)
        {
            var variableTreeNodeType = (VariableTreeNodeType) args.NodeToBeDeleted.Tag;

            if ( !args.NodeToBeDeleted.Deletable)
            {
                args.Cancel = true;
                return;
            }

            if (variableTreeNodeType != null)
            {
                variableTreeNodeType.DoBeforeDelete(sender, args);
            }

        }

        private void variableTree_AfterDeleteEvent(object sender, VariableTreeEventArgs args,
                                                   CompositeUndoRedoAction compAction)
        {
            var variableTreeNodeType = (VariableTreeNodeType) args.DeletedNode.Tag;
            if (variableTreeNodeType != null)
            {
                variableTreeNodeType.DoAfterDelete(sender, args);
            }

            if (args.Action == VariableTreeActions.Delete)
            {
                string deletedVarName = args.DeletedNode.Text;
                //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                BlockDepository.PropagateRemoveVariableToBlocks(variableManager.POUName, deletedVarName, compAction,variableTree.UpdateInternalProgress);
            }
            DoOnChangeVariables();
        }

        private void variableTree_BeforeRenameEvent(object sender, VariableTreeCancelEventArgs args)
        {
            var variableTreeNodeType = (VariableTreeNodeType) args.NodeToBeRenamed.Tag;
            if ( !args.NodeToBeRenamed.Deletable)
            {
                args.Cancel = true;
                return;
            }
            if (variableTreeNodeType != null)
            {
                variableTreeNodeType.DoBeforeRename(sender, args);
            }

          
        }

        private void variableTree_AfterRenameEvent(object sender, VariableTreeEventArgs args)
        {
            var variableTreeNodeType = (VariableTreeNodeType) args.RenamedNode.Tag;
            variableTreeNodeType.DoAfterRename(sender, args);

            if (args.Action == VariableTreeActions.Rename)
            {
                BlockDepository.PropagateRenameVariableToBlocks(variableManager.POUName,args.PreviousLabel,args.RenamedNode.Text,null);
                //variableTree.VariableManager.Pou.UpdateVariableInstance(args.PreviousLabel, args.RenamedNode.Text, null);
                //foreach (PouBase ffb in BlockDepository.Instance.UserDefinedPous)
                //{
                //    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                //    ffb.PropagateRenameParameterToBlockInstances(variableTree.VariableManager.POUName, args.PreviousLabel,
                //                                              args.RenamedNode.Text, null);
                //}
                //foreach (
                //    ControlStrategy cs in
                //        MainManager.Instance.ProjectExplorerTree.ControlStrategiesRoot.SimulatedControlStrategies)
                //{
                //    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                //    cs.Pou.PropagateRenameParameterToBlockInstances(variableTree.VariableManager.POUName,
                //                                                 args.PreviousLabel, args.RenamedNode.Text, null);
                //}
            }
        }

        public void RefreshNode(VariableBase variable, VariableTreeNode node)
        {
            variableTree.RefreshNode(variable, node);
        }

        public void Clear()
        {
            if (variableTree != null)
                variableTree.Clear();
        }

        private void variableTree_Click(object sender, EventArgs e)
        {
            variableTree.ContextMenuStrip = null;
        }
        private static bool IsNull(object o)
        {
            return o == null;
        }

        public void DoVariableTreeAfterSelect(VariableTreeEventArgs args)
        {
            UpdatePropertyGrid(args);
        }
        private void variableTree_AfterSelectEvent(object sender, VariableTreeEventArgs args)
        {

            DoVariableTreeAfterSelect(args);
//            VariableTreeNode selectedNode = args.SelectedNode;
//            if (selectedNode != null)
//            {
//                MainManager.PropertyGrid.SelectedObject =
//                    (selectedNode.Tag as VariableTreeNodeType).GetPropertyObject();
//            }
        }

        private void UpdatePropertyGrid(VariableTreeEventArgs args)
        {
            var sel = new List<object>();
            foreach (XmlTreeNode nod in variableTree.SelectedNodes)
                if (nod.Tag is VariableTreeNodeType || nod.Tag is FieldTag)
                {
                    if (nod.Tag is VariableTreeNodeType )
                        sel.Add(((VariableTreeNodeType)nod.Tag).GetPropertyObject());
                    else
                        sel.Add(((FieldTag)nod.Tag).Field.GetPropertyObject());

                }
            if (args.SelectedNode.Tag is VariableTreeNodeType)
            {
                var tag = args.SelectedNode.Tag as VariableTreeNodeType;
                sel.RemoveAll(IsNull);
                MainManager.PropertyGrid.SelectedObjects = sel.ToArray();
                MainManager.PropertyGrid.ReadOnly =false;
            }
            else if (args.SelectedNode.Tag is FieldTag)
            {
                var fieldTag = args.SelectedNode.Tag as FieldTag;
                sel.RemoveAll(IsNull);
                MainManager.PropertyGrid.SelectedObjects = sel.ToArray();
                MainManager.PropertyGrid.ReadOnly =  false;
            }
            else
                MainManager.PropertyGrid.SelectedObject = null;

        }

        public void ClearOnClose()
        {
            variableManager = null;
            if (variableTree != null)
                variableTree.VariableManager = null;
            //variableTree = null;
        }
    }
}
