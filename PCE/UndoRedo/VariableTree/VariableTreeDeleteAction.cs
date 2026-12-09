using DXS.PCE.Interfaces;
using DXS.PCE.VariableBrowser;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif

namespace DXS.PCE.UndoRedo.VariableTree
{
    internal class VariableTreeDeleteAction : VariableAction 
    {
        private VariableBrowser.VariableTree variableTree;
        private VariableTreeNode deletedNode;
        private VariableTreeNode parentBeforeDelete;

        public VariableTreeDeleteAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode deletedNode,
                                        VariableTreeNode parentBeforeDelete) : base(stack, owner)
        {
            variableTree = (VariableBrowser.VariableTree) owner;
            this.deletedNode = deletedNode;
            this.parentBeforeDelete = parentBeforeDelete;
        }

        public override string Description
        {
            get { return "Variable Tree Delete"; }
        }

        public override void Undo()
        {
            //variableTree.AddVariableTreeNode(VariableTreeActions.AddInteractive, deletedNode.Type, deletedNode.Text,
            //                                 deletedNode.ImageIndex, deletedNode.Tag, parentBeforeDelete,
            //                                 deletedNode.Editable, deletedNode.Deletable, true);
            //variableTree.AddVariableTreeNode(deletedNode, parentBeforeDelete, VariableTreeActions.AddExternal, false,
            //                                 false);
            variableTree.AddVariableTreeNode(deletedNode, parentBeforeDelete, VariableTreeActions.AddExternal, false,
                                             false);
            OnAfterUndo();
        }

        public override void Redo()
        {
            variableTree.DeleteVariableTreeNode(deletedNode, false, false);
            OnAfterRedo();
        }

        public override void finalize()
        {
        }
#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new VariableTreeNodeScriptObject(deletedNode);
            scriptObj.ScriptActionType = ScriptActionType.DeleteVariableNode;
            return scriptObj;
        }
#endif

    }

    class GlobalVariableTreeDeleteAction : VariableTreeDeleteAction, IGlobalVariableAction
    {
        public GlobalVariableTreeDeleteAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode deletedNode,
                                              VariableTreeNode parentBeforeDelete)
            : base(stack, owner, deletedNode, parentBeforeDelete)
        {
        }
    }
}