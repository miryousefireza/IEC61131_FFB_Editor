using System;

namespace DXS.PCE.Versioning
{
    [Serializable]
    public class FullVersion :IVersion
    {
        protected PartialVersion logical;
        protected PartialVersion graphical;
        protected PartialVersion variableRelated;

        public FullVersion(string str)
        {
            logical = new PartialVersion();
            graphical = new PartialVersion();
            variableRelated = new PartialVersion();
            if (str == null)
                return;

            string[] parts = str.Split(new []{"."}, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
                return;

            Graphical.setValue(parts[0]);
            Logical.setValue(parts[1]);
            VariableRelated.setValue(parts[2]);
        }

        public FullVersion(PartialVersion graphical, PartialVersion logical,PartialVersion variableRelated)
        {
            this.variableRelated = variableRelated;
            this.graphical = graphical;
            this.logical = logical;
        }

        public FullVersion()
        {
            Logical = new PartialVersion();
            Graphical = new PartialVersion();
            VariableRelated = new PartialVersion();
        }

        public PartialVersion VariableRelated
        {
            get { return variableRelated; }
            set { variableRelated = value; }
        }

        public PartialVersion Graphical
        {
            get { return graphical; }
            set { graphical = value; }
        }

        public PartialVersion Logical
        {
            get { return logical; }
            set { logical = value; }
        }

        public override string ToString()
        {
            return Graphical + "." + Logical + "." + VariableRelated;
        }

        public override bool Equals(object obj)
        {
            if(!(obj is FullVersion))
                return false;
            var o = (FullVersion) obj;
            return Graphical.Equals(o.Graphical) && Logical.Equals(o.Logical) && VariableRelated.Equals(o.VariableRelated);
        }
        
        public virtual bool NeedsRebuild(VersionData data)
        {
            return data == null || !(Logical.Equals(data.Version.Logical) && VariableRelated.Equals(data.Version.VariableRelated));
        }

        public virtual string PrintVersion()
        {
            return ToString();
        }

        public static VersionData CreateInstance(string version)
        {
            string[] versions = version.Split('|');
            string[] aaa = versions[0].Split(new[] { "VersionNumber:" }, StringSplitOptions.RemoveEmptyEntries);
            if(versions.Length==1)
            {
                return new VersionData(new FullVersion(aaa[0]));
            }
            var versionData  = new SFCVersionData(new FullVersion(aaa[0]));
            string[] bbb = versions[1].Split('^');
            string[] actions = bbb[0].Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
            string[] transitions = bbb[1].Split(new[] { "\r\n"},StringSplitOptions.RemoveEmptyEntries);
            foreach (string action in actions)
            {
                string name = action.Split(':')[0];
                var vers = new FullVersion(action.Split(':')[1]);
                versionData.addAction(name,new VersionData(vers));
            }
            foreach (string transition in transitions)
            {
                string name = transition.Split(':')[0];
                var vers = new FullVersion(transition.Split(':')[1]);
                versionData.addTransition(name, new VersionData(vers));
            }
            return versionData;
        }

        public virtual object Clone()
        {
            var plogical = new PartialVersion();
            var pgraphical = new PartialVersion();
            var pvariableRelated = new PartialVersion();
            plogical.Value = Logical.Value;
            pgraphical.Value = Graphical.Value;
            pvariableRelated.Value = VariableRelated.Value;
            var ver = new FullVersion(pgraphical, plogical, pvariableRelated);
            return ver;
        }

        public string ToHexString()
        {
            return Logical.ToHexString() + "." + VariableRelated.ToHexString();
        }

        public bool EqualsExceptGraphical(FullVersion version)
        {
            return Logical.Equals(version.Logical) && VariableRelated.Equals(version.VariableRelated);
        }

        public bool EqualsAllParts(FullVersion version)
        {
            return Logical.Equals(version.Logical) && VariableRelated.Equals(version.VariableRelated) && Graphical.Equals(version.Graphical);
        }

    }

}