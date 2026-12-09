using System.ComponentModel;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser
{
    public class VariableTreeCancelEventArgs : CancelEventArgs
    {
        private VariableTreeActions action;
        private VariableTreeNode nodeToBeRenamed;
        private string newLabel;
        private VariableTreeNode nodeToBeDeleted;

        private string nameOfNodeToBeAdded;
        private string typeOfNodeToBeAdded;
        private VariableTreeNode parent;

        private bool isUserRename;

        public VariableTreeCancelEventArgs(bool cancel, VariableTreeActions action, VariableTreeNode nodeToBeRenamed,
                                           string newLabel) : base(cancel)
        {
            this.action = action;
            this.nodeToBeRenamed = nodeToBeRenamed;
            this.newLabel = newLabel;
        }

        public VariableTreeCancelEventArgs(bool cancel, VariableTreeActions action, VariableTreeNode nodeToBeRenamed,
                                           string newLabel, bool isUserRename) : this(cancel, action, nodeToBeRenamed, newLabel)
        {
            this.isUserRename = isUserRename;
        }

        public VariableTreeCancelEventArgs(bool cancel, VariableTreeActions action, VariableTreeNode nodeToBeDeleted)
            : base(cancel)
        {
            this.action = action;
            this.nodeToBeDeleted = nodeToBeDeleted;
        }

        public VariableTreeCancelEventArgs(bool cancel, VariableTreeActions action, string nameOfNodeToBeAdded,
                                           string typeOfNodeToBeAdded, VariableTreeNode parent) : base(cancel)
        {
            this.action = action;
            this.nameOfNodeToBeAdded = nameOfNodeToBeAdded;
            this.typeOfNodeToBeAdded = typeOfNodeToBeAdded;
            this.parent = parent;
        }

        public VariableTreeActions Action
        {
            get { return action; }
        }

        public VariableTreeNode NodeToBeRenamed
        {
            get { return nodeToBeRenamed; }
        }

        public bool IsUserRename
        {
            get { return isUserRename; }
        }

        public string NewLabel
        {
            get { return newLabel; }
        }

        public VariableTreeNode NodeToBeDeleted
        {
            get { return nodeToBeDeleted; }
        }

        public string NameOfNodeToBeAdded
        {
            get { return nameOfNodeToBeAdded; }
        }

        public string TypeOfNodeToBeAdded
        {
            get { return typeOfNodeToBeAdded; }
        }

        public VariableTreeNode Parent
        {
            get { return parent; }
        }
    }
}