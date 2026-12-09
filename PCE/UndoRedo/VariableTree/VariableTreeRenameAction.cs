
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableBrowser;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif

namespace DXS.PCE.UndoRedo.VariableTree
{
    internal class VariableTreeRenameAction : VariableAction 

    {
        protected VariableTreeNode renamedNode;
        protected string previousLabel;
        protected VariableBrowser.VariableTree VariableTree;

        public VariableTreeRenameAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode renamedNode, string previousLabel)
            : base(stack, owner)
        {
            
            this.renamedNode = renamedNode;
            this.previousLabel = previousLabel;
           VariableTree = (VariableBrowser.VariableTree)owner;
        
        }

        public override string Description
        {
            get { return "Variable Tree Rename"; }
        }

        public override void Undo()
        {
            string temp = renamedNode.Text;
           VariableTree.RenameVariableTreeNode(renamedNode, previousLabel, false);
            previousLabel = temp;
            OnAfterUndo();
        }

        public override void Redo()
        {
            Undo();
        }

        public override void finalize()
        {
           
        }
#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new VariableTreeNodeScriptObject(renamedNode);
            scriptObj.OldName = previousLabel;
            scriptObj.ScriptActionType = ScriptActionType.RenameVariableNode;
            return scriptObj;
        }
#endif
    }

    class GlobalVariableTreeRenameAction : VariableTreeRenameAction, IGlobalVariableAction
    {
        public GlobalVariableTreeRenameAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode renamedNode,
                                              string previousLabel) : base(stack, owner, renamedNode, previousLabel)
        {
        }
    }
}