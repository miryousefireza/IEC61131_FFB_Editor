using System;
using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public class BOOLLiteral : ANY_BITLiteral
    {
        //private BOOLValue FValue;

        
        public BOOLLiteral(bool pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        
        public bool Value
        {
            get { return bool.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        
        public override DataType Type
        {
            get
            {
                DataType result = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL];
                return result;
            }
        }


        public override bool Verify()
        {
            return base.Verify();
        }

        
        public override string ToString()
        {
            return Value.ToString();
        }

        
        //public override Value toValue
        //{
        //    get { return FValue; }
        //}

        protected override string getSimpleCode()
        {
            return FValue.ToLower();
        }

        public override string DefaultCast
        {
            get { return "bool"; }
        }

        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }
    }
}