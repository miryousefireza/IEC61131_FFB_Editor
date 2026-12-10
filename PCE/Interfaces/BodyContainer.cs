using System;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.Interfaces
{
    [Serializable]
    public abstract class BodyContainer
    {
        private string uId;
        public abstract Body Body { get; set; }
        public abstract string Name { get; set; }
        public abstract VariableManager VariableManager{ get; set;}
        public abstract string VersionVarName{ get; }

        [Browsable(false)]
        public string UIdString
        {
            get
            {
                // todo : check whether the # is not used for device
                return UId.Replace('-','1');

            }
        }

        [Browsable(false)]
        internal string ExistingUId
        {
            get { return uId; }
        }

        [Browsable(false)]
        public string UId
        {
            get
            {
                if (uId == null)
                    uId = Guid.NewGuid().ToString();
                return uId;
            }
            set { uId = value; }
        }

        public void RemoveVersionVariableLocalVars(string varName)
        {
            if (VariableManager.StaticLocalVars.FindVariable(varName) == null)
                return;
            VariableManager.StaticLocalVars.Remove(varName);
        }

        protected void AddVersionVariableToLocalVars(string varName)
        {
            if (VariableManager.StaticLocalVars.FindVariable(varName) != null)
                return;
            VariableBase v = VariableManager.StaticLocalVars.AddVariable(varName, ElementaryTypesEnum.STRING.ToString());
            v.Browsable = true;
            v.IsBuiltIn = true;
            v.InitialValue = new FullVersion().ToString();
        }
    }
}