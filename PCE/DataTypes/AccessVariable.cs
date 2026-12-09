using System;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;

namespace DXS.Components.DataTypes
{
    [Serializable]
    public class AccessVariable : Variable
    {
        public AccessVariable(VarCollection parent, string name, string dataTypeName) : base(parent,name, dataTypeName)
        {
        }

        public AccessVariable(VarCollection parent, string name) : base(parent, name)
        {
            Name = name;
        }

        public AccessVariable(VarCollection parent) : base(parent)
        {
        }

        [Browsable(false)]
        public TAccessType AccessType // it is similar to direction
        {
            get
            {
                try
                {
                    if (Constant)
                        return TAccessType.ReadOnly;
                    else
                        return TAccessType.ReadWrite;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return TAccessType.None;
                }
            }
        }

        public override string ToString()
        {
            return "Access Variable";
        }

        public override bool IsSimilarWith(VariableBase variabeBase2, bool checkName)
        {
            if (!(variabeBase2 is AccessVariable))
                return false;
            var var2 = (AccessVariable) variabeBase2;
            if ((Name != var2.Name && checkName) ||
                (AccessType != var2.AccessType) ||
                (Address != var2.Address))
                return false;
            return true;
        }
    }
}