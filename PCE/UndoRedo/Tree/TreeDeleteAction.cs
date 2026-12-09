using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Interfaces;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
namespace DXS.PCE.UndoRedo.Tree
{
    internal class TreeDeleteAction : SingleUndoRedoAction,ILogicalAction, ITreePropagatingAction
    {
        protected TreeAddAction treeAddAction;
        protected XmlTreeNode _deleteNode;

        public TreeDeleteAction(IUndoRedoStack stack, IUndoable ownerEditor, IUndoable owner, XmlTreeNode deletedNode,
                                XmlTreeNode parentBeforeDelete)
            : base(stack, ownerEditor)
        {
            _deleteNode = deletedNode;
            treeAddAction = new TreeAddAction(stack,ownerEditor, owner, deletedNode, parentBeforeDelete);
        }

        public override string Description
        {
            get { return "Tree Delete"; }
        }

        public override void Undo()
        {
            treeAddAction.Redo();
            OnAfterUndo();
        }

        public override void Redo()
        {
            treeAddAction.Undo();
            OnAfterRedo();
        }

        public override void finalize()
        {
        }

        public bool isPropagatable()
        {
            return treeAddAction.isPropagatable();
        }

        public PouBase GetContainerPou()
        {
            return treeAddAction.GetContainerPou();
        }
#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var scriptObj = new XmlTreeNodeScriptObject(_deleteNode);
            scriptObj.ScriptActionType = ScriptActionType.DeleteTreeNode;
            return scriptObj;
        }
#endif
    }
}