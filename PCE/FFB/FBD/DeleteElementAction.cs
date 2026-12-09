using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.FFB.FBD
{
    public class DeleteElementAction : Action, ILogicalAction, IVariableAction
    {
        private GoFbdElement deletedElement;

        public DeleteElementAction(GoFbdEditorBase editorBase, GoFbdElement deletedElement)
            : base(editorBase)
        {
            this.deletedElement = deletedElement;
        }

        public override string Description
        {
            get { return "Element " + deletedElement.FbdElement.TypeName + " Deleted"; }
        }

        public override void Undo()
        {
            ((GoFbdEditorBase) owner).AddElement(deletedElement);
        }

        public override void Redo()
        {
            (deletedElement).Remove();
        }
    }
}