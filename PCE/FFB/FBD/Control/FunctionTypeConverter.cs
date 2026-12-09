using System.Collections;
using System.ComponentModel;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FunctionTypeConverter : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            ArrayList temp = new ArrayList();
            foreach (PouBase function in BlockDepository.Instance.FunctionDepository.Functions)
            {
                temp.Add(function.DisplayName /* Name*/);
            }
            return new StandardValuesCollection
                (temp.ToArray());
        }
    }
}