using System;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC;
using SFCAction=DXS.PCE.DataTypes.SFCAction;

namespace DXS.PCE.Versioning.Propagator
{
    [Serializable]
    public class SFCFullVersion : FullVersion
    {
        [NonSerialized]
        private readonly BodySFC owner;

        public SFCFullVersion(BodySFC owner)
        {
            this.owner = owner;
        }

        public override bool NeedsRebuild(VersionData data)
        {
            if(data == null) return true;
            if (!(data is SFCVersionData))
                throw new Exception("Only SFC Version Should be passed");

            //case: check for SFCBody changes
            if (base.NeedsRebuild(data))
                return true;

            SFCVersionData sfcData = (SFCVersionData) data;
            //case: check for actions/transitions changes
            if (owner.PouBase.Actions.Count != sfcData.Actions.Count)
                return true;
            if (owner.PouBase.Transitions.Count != sfcData.Transitions.Count)
                return true;

            foreach (SFCAction actualAction in owner.PouBase.Actions)
            {
                 VersionData readData = (VersionData) sfcData.Actions[actualAction.UIdString];
                 if (readData == null)
                     return true;
                 if ( actualAction.Body.FullVersion.NeedsRebuild(readData))
                     return true;
                 
            }
            
            foreach (Transition actualTrans in owner.PouBase.Transitions)
            {
                VersionData readData = (VersionData)sfcData.Transitions[actualTrans.UIdString];
                if (readData == null)
                    return true;
                if (actualTrans.Body.FullVersion.NeedsRebuild(readData))
                     return true;
            }
            return false;
        }

        public override string PrintVersion()
        {
            string result = base.ToString() + "|\r\n";
            foreach (SFCAction sfcAction in owner.PouBase.Actions)
                result += sfcAction.UIdString + ":" + sfcAction.Body.FullVersion + "\r\n";
            result += "^";
            foreach (Transition sfcTransition in owner.PouBase.Transitions)
                result += sfcTransition.UIdString + ":" + sfcTransition.Body.FullVersion + "\r\n";
            return result;
        }


        public override object Clone()
        {
            SFCFullVersion sfcFullVersion = new SFCFullVersion(owner);
            sfcFullVersion.Logical = new PartialVersion(Logical.Value);
            sfcFullVersion.VariableRelated = new PartialVersion(VariableRelated.Value);
            sfcFullVersion.Graphical = new PartialVersion(Graphical.Value);
            return sfcFullVersion;
        }
    }
}
