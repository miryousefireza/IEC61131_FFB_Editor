using System;
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.VariableBrowser
{
    public class VariableTreeEventArgs : EventArgs
    {
        private VariableTreeActions action;
        private VariableTreeNode addedNode;
        private VariableTreeNode deletedNode;
        private VariableTreeNode renamedNode;
        private string previousLabel;
        private VariableTreeNode selectedNode;

        public VariableTreeEventArgs(VariableTreeActions action, VariableTreeNode node)
        {
            this.action = action;
            if (action == VariableTreeActions.AddInteractive || action == VariableTreeActions.AddLoad 
                || action == VariableTreeActions.AddExternal ||action==VariableTreeActions.Copy)
            {
                addedNode = node;
            }
            else if (action == VariableTreeActions.Select)
            {
                selectedNode = node;
            }
            else
            {
                deletedNode = node;
            }
        }
        
        public VariableTreeEventArgs(VariableTreeActions action, VariableTreeNode renamedNode, string previousLabel)
        {
            this.action = action;
            this.renamedNode = renamedNode;
            this.previousLabel = previousLabel;
        }

        public VariableTreeActions Action
        {
            get { return action; }
        }

        public VariableTreeNode AddedNode
        {
            get { return addedNode; }
        }

        public VariableTreeNode DeletedNode
        {
            get { return deletedNode; }
        }

        public VariableTreeNode RenamedNode
        {
            get { return renamedNode; }
        }

        public string PreviousLabel
        {
            get { return previousLabel; }
        }

        public VariableTreeNode SelectedNode
        {
            get { return selectedNode; }
        }
    }
}