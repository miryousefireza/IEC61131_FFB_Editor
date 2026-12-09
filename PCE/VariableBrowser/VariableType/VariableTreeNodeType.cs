using System;
using System.Windows.Forms;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public abstract class VariableTreeNodeType
    {
        protected VariableTree variableTree;
        protected VariableTreeNode node;
        

        protected VariableTreeNodeType(VariableTree variableTree, VariableTreeNode node, object extraObject)
        {
            this.variableTree = variableTree;
            this.node = node;
            if (node != null)
            {
                node.Tag = this;
            }
        }

        public virtual VariableTree VariableTree
        {
            get { return variableTree; }
        }

        public virtual VariableTreeNode Node
        {
            get { return node; }
        }

        public void DoBeforeAdd(object sender, VariableTreeCancelEventArgs args)
        {
        }

        public virtual void DoAfterAdd(object sender, VariableTreeEventArgs args)
        {
        }

        public virtual void DoBeforeRename(object sender, VariableTreeCancelEventArgs args)
        {
        }

        public virtual void DoAfterRename(object sender, VariableTreeEventArgs args)
        {
        }

        public virtual void DoBeforeDelete(object sender, VariableTreeCancelEventArgs args)
        {
        }

        public virtual void DoAfterDelete(object sender, VariableTreeEventArgs args)
        {
        }

        public virtual ContextMenuStrip GetContextMenuStrip()
        {
            var res = new ContextMenuStrip();
            if (VariableTree.SelectedNodes.Count >= 0)
            {
                if (Node != null && Node.Parent != null && Node.Parent == VariableTree.SelectedNodes[0])
                    return res;

                if (!(Node.Tag is SingleVariable))
                    return res;
                var moveFirst = new ToolStripMenuItem("Move First");
                var moveUp = new ToolStripMenuItem("Move Up");
                var moveDown = new ToolStripMenuItem("Move Down");
                var moveEnd = new ToolStripMenuItem("Move End");
                moveFirst.Visible = true;
                moveUp.Visible = true;
                moveEnd.Visible = true;
                moveDown.Visible = true;
                if (Node != null && this.Node.Parent != null && Node.Parent.FirstNode == Node)
                {
                    moveFirst.Enabled = false;
                    moveUp.Enabled = false;
                }
                if (Node != null && Node.Parent != null && Node.Parent.LastNode == Node)
                {
                    moveEnd.Enabled = false;
                    moveDown.Enabled = false;
                }

                moveUp.Click += MoveUpClick;
                moveDown.Click += MoveDownClick;
                moveFirst.Click += MoveFirstClick;
                moveEnd.Click += MoveEndClick;
                res.Items.Add(moveFirst);
                res.Items.Add(moveUp);
                res.Items.Add(moveDown);
                res.Items.Add(moveEnd);
            }
            res.Items.Add(new ToolStripSeparator());
            return res;
        }
        private void MoveFirstClick(object sender, EventArgs args)
        {
            VariableTree.ChangeChildOrederOfOneParent(Node, null);
        }

        private void MoveUpClick(object sender, EventArgs args)
        {
            var preNode = Node.PrevNode;
            if (preNode != null)
                preNode = preNode.PrevNode;
            VariableTree.ChangeChildOrederOfOneParent(Node, preNode);
        }

        private void MoveDownClick(object sender, EventArgs args)
        {
            VariableTree.ChangeChildOrederOfOneParent(Node, Node.NextNode);
        }

        private void MoveEndClick(object sender, EventArgs args)
        {
            TreeNode lastNode = Node.NextNode;
            while (lastNode.NextNode != null)
            {
                lastNode = lastNode.NextNode;
            }
            VariableTree.ChangeChildOrederOfOneParent(Node, lastNode);
        }

        public virtual object GetPropertyObject()
        {
            return null;
        }
    }
}