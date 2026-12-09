using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.Versioning.Propagator.Actions
{
    public class TreeSourceAction : SourceAction
    {
        //The first sourceAction that is pushed to the list of parentSFC.ParentBody and initiates the propagation between bodies
        private readonly BodySourceAction initialSrc;
        private readonly PouBase parentSFC;

        public TreeSourceAction(IUndoRedoAction referenceAction, BodySourceAction initialSrc, PouBase parentSFC)
            : base(referenceAction)
        {
            this.initialSrc = initialSrc;
            this.parentSFC = parentSFC;
        }

        public PouBase Parentsfc
        {
            get { return parentSFC; }
        }

        public BodySourceAction InitialSource
        {
            get { return initialSrc; }
        }
    }
}