using DXS.PCE.DataTypes;
using DXS.PCE.Versioning.Propagator.Actions;

namespace DXS.PCE.Versioning.Propagator.Actions
{
    public class DestinationAction:CommandManagerAction
    {
        //When an affected ParentBody due to propagation has some affected bodies itself (i.e. the ParentBody is in the middle of chain of propagation),
        //The change should be cascaded to its affected bodies as well. This source is the source action of the mentioned cascade
        protected BodySourceAction cascadedSource;
        protected readonly Body owner;

        public DestinationAction(Body propagationDest, BodySourceAction cascadedSource)
        {
            this.cascadedSource = cascadedSource;
            owner = propagationDest;
        }

        public BodySourceAction CascadedSource
        {
            get { return cascadedSource; }
        }

        public Body Owner
        {
            get { return owner; }
        }
    }
}