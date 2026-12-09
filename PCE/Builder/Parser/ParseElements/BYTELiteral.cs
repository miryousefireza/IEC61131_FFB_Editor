using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class BYTELiteral : ANY_BITLiteral
    {
        //private BYTEValue FValue;

        public BYTELiteral(byte pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        
        public byte Value
        {
            get { return byte.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public override DataType Type
        {
            get
            {
                DataType result = new DataType("", new LiteralVirtualType(toValue));
                return result;
            }
        }

        public override bool Verify()
        {
            return base.Verify();
        }


        
        //public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
        //                               List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        //{
        //    initializationCode = "";
        //    generatedCode = new Dictionary<string, string>();


        //    return FValue /*.GetCode()*/;
        //}
        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }
    }

}