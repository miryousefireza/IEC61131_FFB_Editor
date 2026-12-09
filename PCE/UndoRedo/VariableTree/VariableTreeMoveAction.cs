using System;
using  DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableBrowser;


namespace DXS.PCE.UndoRedo.VariableTree
{
    internal class VariableTreeMoveAction : VariableAction
    {
        protected VariableTreeNode movedNode;
        protected VariableTreeNode moveSource;
        protected VariableBrowser.VariableTree treeView;

        public VariableTreeMoveAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode movedNode, VariableTreeNode moveSource)
            : base(stack, owner)
        {
            this.movedNode = movedNode;
            this.moveSource = moveSource;
            treeView = (VariableBrowser.VariableTree) owner;
        }

        public override string Description
        {
            get { return "Variable Tree Move"; }
        }


        public override void Undo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void Redo()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override void finalize()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
 
    class GlobalVariableTreeMoveAction : VariableTreeMoveAction, IGlobalVariableAction
    {
        public GlobalVariableTreeMoveAction(IUndoRedoStack stack, IUndoable owner, VariableTreeNode movedNode,
                                            VariableTreeNode moveSource) : base(stack, owner, movedNode, moveSource)
        {
        }
    }
}
