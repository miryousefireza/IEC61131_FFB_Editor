using DXS.PCE.Interfaces;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.VariableBrowser;

namespace DXS.PCE.UndoRedo.VariableTree
{
    public interface IVariableAction{}
    public interface IGlobalVariableAction:IVariableAction{}
    public abstract class VariableAction:SingleUndoRedoAction, IVariableAction
    {
        protected VariableAction(IUndoable owner)
            : base(owner)
        {
        }

        protected VariableAction(IUndoRedoStack stack, IUndoable owner)
            : base(stack, owner)
        {
        }
    }

    internal class VariableTreeAddAction : VariableAction
    {
        protected VariableTreeNode addedNode;
        protected VariableTreeNode parentNode;
        protected VariableBrowser.VariableTree variableTree;

        public VariableTreeAddAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode addedNode, VariableTreeNode parent)
            : base(stack, owner)
        {
            variableTree = (VariableBrowser.VariableTree) owner;
            this.addedNode = addedNode;
         
            parentNode = parent;
        }

        public override string Description
        {
            get { return "Variable Tree Add"; }
        }

        public override void Undo()
        {
            variableTree.DeleteVariableTreeNode(addedNode, false, false);
            OnAfterUndo();
        }

        public override void Redo()
        {
            variableTree.AddVariableTreeNode(addedNode, parentNode, VariableTreeActions.AddInteractive, false, false);
            OnAfterRedo();
        }

        public override void finalize()
        {
        }
#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new VariableTreeNodeScriptObject(addedNode);
            scriptObj.ScriptActionType = ScriptActionType.AddVariableNode;
            return scriptObj;
        }
#endif

    }

    class GlobalVariableTreeAddAction:VariableTreeAddAction,IGlobalVariableAction
    {
        public GlobalVariableTreeAddAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode addedNode,
                                           VariableTreeNode parent) : base(stack, owner, addedNode, parent)
        {
        }
    }
}