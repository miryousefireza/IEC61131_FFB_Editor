using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.UndoRedo.Tree
{
    internal class TreeMoveAction : SingleUndoRedoAction,IGraphicalAction
    {
        protected XmlTreeNode movedNode;
        protected XmlTreeNode moveSource;
        protected XmlTreeView treeView;

        public TreeMoveAction(IUndoRedoStack stack, IUndoable owner, XmlTreeNode movedNode, XmlTreeNode moveSource)
            : base(stack, owner)
        {
            this.movedNode = movedNode;
            this.moveSource = moveSource;
            treeView = (XmlTreeView) owner;
        }

        public override string Description
        {
            get { return "Move Tree Node"; }
        }

        public override void Undo()
        {
            XmlTreeNode temp = (XmlTreeNode) movedNode.Parent;
            treeView.AddTreeNode(movedNode, moveSource, false, XmlTreeViewActionType.AddDragDropMove, false);
            moveSource = temp;
            OnAfterUndo();
        }

        public override void Redo()
        {
            Undo();
        }

        public override void finalize()
        {
        }
    }
}