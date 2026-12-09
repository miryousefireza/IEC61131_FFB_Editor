using DXS.PCE.DataTypes;

namespace DXS.PCE.Versioning.Propagator
{
    public class BodyMetaActionList : MetaActionList
    {
        private readonly Body owner;

        public BodyMetaActionList(Body owner)
        {
            this.owner = owner;
        }

        public Body Owner
        {
            get { return owner; }
        }
    }
}