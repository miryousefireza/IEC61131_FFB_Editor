using System.Collections.Generic;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Interfaces;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
namespace DXS.PCE.UndoRedo.Tree
{
    internal class TreeAddAction : SingleUndoRedoAction, ILogicalAction, ITreePropagatingAction
    {
        protected XmlTreeNode addedNode;
        protected XmlTreeNode parentNode;
        protected XmlTreeView treeView;

        public TreeAddAction(IUndoRedoStack stack, IUndoable ownerEditor, IUndoable owner, XmlTreeNode addedNode, XmlTreeNode parent)
            : base(stack, ownerEditor)
        {
            this.addedNode = addedNode;
            parentNode = parent;
            treeView = (XmlTreeView) owner;
        }

        public override string Description
        {
            get { return "Tree Add"; }
        }

        public XmlTreeNode AddedNode
        {
            get { return addedNode; }
        }

        public override void Undo()
        {
            treeView.DeleteNonInteractive(addedNode, false);
            OnAfterUndo();
        }

        public override void Redo()
        {
            RecursiveAdd(addedNode, parentNode);
            OnAfterRedo();
        }

        protected void RecursiveAdd(XmlTreeNode node, XmlTreeNode parent)
        {
            treeView.AddTreeNode(node, parent, false, XmlTreeViewActionType.AddInteractive, false);
            List<XmlTreeNode> children = new List<XmlTreeNode>();
            foreach (XmlTreeNode treeNode in node.Nodes)
            {
                children.Add(treeNode);
            }
            node.Nodes.Clear();
            foreach (XmlTreeNode treeNode in children)
            {
                RecursiveAdd(treeNode, node);
            }
        }

        public override void finalize()
        {
        }

        public bool isPropagatable()
        {
            if(parentNode == null || parentNode.Tag == null)
                return false;
            return parentNode.Tag is ActionList || parentNode.Tag is TransitionList;
        }

        public PouBase GetContainerPou()
        {
            if (parentNode == null || parentNode.Parent == null ||
                parentNode.Parent.Tag == null || !(parentNode.Parent.Tag is Standard1131PouFarinehType))
                return null;

            return ((Standard1131PouFarinehType) parentNode.Parent.Tag).Pou;
        }

#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new XmlTreeNodeScriptObject(addedNode);
            scriptObj.ScriptActionType = ScriptActionType.AddTreeNode;
            return scriptObj;
        }
#endif
    }
}