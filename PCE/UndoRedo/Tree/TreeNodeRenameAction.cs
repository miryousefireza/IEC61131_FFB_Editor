using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.UndoRedo.Tree
{
    public class TreeNodeRenameAction : SingleUndoRedoAction, ILogicalAction, IVariableAction, ITreePropagatingAction
    {
        protected XmlTreeNode renamedNode;
        protected string previousLabel;
        protected XmlTreeView treeView;
        protected PouBase renamedPou;

        public string PreviousLabel
        {
            get { return previousLabel; }
        }

        public TreeNodeRenameAction(IUndoRedoStack stack, IUndoable owner, XmlTreeNode renamedNode, string previousLabel)
            : base(stack, owner)
        {
            this.renamedNode = renamedNode;
            this.previousLabel = previousLabel;
            treeView = (XmlTreeView) owner;

            if (renamedNode != null && renamedNode.Tag is PouFarinehType)
            {
                var pouft = (PouFarinehType)renamedNode.Tag;
                renamedPou =  pouft.Pou;
            }
        }

        public PouBase Pou
        {
            get { return renamedPou; }
        }

        public XmlTreeNode RenamedNode
        {
            get { return renamedNode; }
        }

        public override string Description
        {
            get { return "Tree Node Rename"; }
        }

        public override void Undo()
        {
            string temp = renamedNode.Text;
            treeView.ExternalRenameTreeNode(renamedNode, previousLabel, false);
            previousLabel = temp;
            OnAfterUndo();
            if (renamedNode.Tag is PouFarinehType) 
            {
                var fullPath = ((PouFarinehType) renamedNode.Tag).ParentPathAfterLatestSave;
                var actionQ = MainManager.Instance.ProjectExplorerTree.SaveActionQueue;
                actionQ.UpdatePathsInActionQueue
                    (fullPath + "//" + Pou.PouFileName, fullPath + "//" + RenamedNode.Text);
            }
           
        }

        public override void Redo()
        {
            Undo();
        }

        public override void finalize()
        {
        }

        public bool isPropagatable()
        {
            return true;
        }

        public PouBase GetContainerPou()
        {
            if (renamedNode.Tag is PouFarinehType)
              return ((PouFarinehType) renamedNode.Tag).Pou;
            return null;
        }

#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new XmlTreeNodeScriptObject(renamedNode);
            scriptObj.ScriptActionType = ScriptActionType.RenameTreeNode;
            scriptObj.OldName = previousLabel;            
            return scriptObj;
        }
#endif
    }
}