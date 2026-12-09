using System;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class LiteralValue : SimpleValue
    {
//        private string _Value;

        public LiteralValue(string pValue)
        {
            FValue = pValue;
        }

        public LiteralValue(int pValue)
        {
            Value = pValue.ToString();
        }

        private string fValue;
        public string Value
        {
            get { return fValue; }
            set { fValue = value; }
        }

        public override string FValue
        {
            get { return Value; }
            set { Value = value; }
        }

        public override void Import(Value source)
        {
            if (!(source is LiteralValue))
                return;
            var sourceLV = source as LiteralValue;
            Value = sourceLV.Value;
        }

        public override Value Clone()
        {
            var res = new LiteralValue(Value);
            res.Import(this);
            return res;
        }

        public override string ToString()
        {
            return Value;
        }


        public override string GetCode()
        {
            //if (!string.IsNullOrEmpty(Cast))
            //{
            //    var dt = TypeManager.Instance.GetDataType(Cast);
            //    if (dt != null)
            //        castStr = "(" + dt.GetLeafType().getRefrenceCode() + ")";
            //}

            if (Value.ToLower() == "true" ||
                Value.ToLower() == "false")
                return FValue.ToLower();
            return fValue;
        }
    }
}