using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning.Propagator.Actions;

namespace DXS.PCE.Versioning.Propagator.Actions
{
    public class BodySourceAction : SourceAction
    {
        private List<DestinationAction> dependents = new List<DestinationAction>();
        private readonly Body owner;

        public BodySourceAction(IUndoRedoAction referenceAction, List<DestinationAction> dependents, Body owner)
            : base(referenceAction)
        {
            this.dependents = dependents;
            this.owner = owner;
        }

        public List<DestinationAction> Dependents
        {
            get { return dependents; }
            set { dependents = value; }
        }

        public Body Owner
        {
            get { return owner; }
        }
    }
}