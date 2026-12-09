using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Properties;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public abstract class ShadedNode : FarinehType
    {
        private string nodetype;
        protected ProjectExplorer projectExplorer;

        public string Nodetype
        {
            get { return nodetype; }
            set { nodetype = value; }
        }


        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType>();
                return res;
            }
        }

        public ShadedNode(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            projectExplorer = MainManager.Instance.ProjectExplorerTree;
        }

        protected LinkedList<XmlTreeNode> GetRootPathFromNode(out XmlTreeNode deleteSubtreeRoot, out XmlTreeNode tempNode)
        {
            string cslabel = Resources.PCE_ProjectExplorer_NodeLabels_ControlStrategies;
            string fblabel = Resources.PCE_ProjectExplorer_NodeLabels_FlexibleFunctionBlocks;
            var stack = new LinkedList<XmlTreeNode>();
            deleteSubtreeRoot = node;
            tempNode = (XmlTreeNode)node.Parent;
            while (!tempNode.Text.Equals(cslabel) && !tempNode.Text.Equals(fblabel))
            {
                stack.AddFirst(tempNode);
                tempNode = (XmlTreeNode)tempNode.Parent;
                if (tempNode.Nodes.Count <= 1 && !tempNode.Text.Equals(fblabel) && !tempNode.Text.Equals(cslabel))
                    deleteSubtreeRoot = tempNode;
            }
            return stack;
        }

        public DiskFarinehType IncludeInProject(bool undoRedoOption)
        {
            ShadedFile.ClearDeviceList();
            var res = IncludeInProject(node.Parent, undoRedoOption);
            ShadedFile.ClearDeviceList();
            return res;
        }

        public DiskFarinehType IncludeInProject(TreeNode parentNode, bool undoRedoOption)
        {
            var action = new CompositeUndoRedoAction();
            var result = IncludeInProject(parentNode, action);
            if (undoRedoOption)
                TreeView.UndoManager.PushAction(action);
            return result;
        }

        public abstract DiskFarinehType IncludeInProject(CompositeUndoRedoAction composite);
        public abstract DiskFarinehType IncludeInProject(TreeNode parentNode, CompositeUndoRedoAction composite);
      
        public override void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeAdd(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
                if (args.Action == XmlTreeViewActionType.AddDragDropCopy || args.Action == XmlTreeViewActionType.AddDragDropMove)
                {
                    DialogManager.ShowError(string.Format("Excluded node '{0}' cannot be dragged.", args.NameOfNodeToBeAdded));
                    args.Cancel = true;
                    return;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
       
    }
}
