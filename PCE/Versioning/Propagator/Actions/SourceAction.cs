using DXS.PCE.UndoRedo;

namespace DXS.PCE.Versioning.Propagator.Actions
{
    public abstract class SourceAction : CommandManagerAction
    {
        //The first undoRedoAction which causes propagation of changes
        protected readonly IUndoRedoAction referenceAction;

        protected SourceAction(IUndoRedoAction referenceAction)
        {
            this.referenceAction = referenceAction;
        }

        public IUndoRedoAction ReferenceAction
        {
            get { return referenceAction; }
        }
    }
}