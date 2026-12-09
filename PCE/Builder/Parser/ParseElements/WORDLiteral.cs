using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class WORDLiteral : ANY_BITLiteral
    {
        //private WORDValue FValue;

        
        public WORDLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        
        public int Value
        {
            get { return int.Parse(FValue); }
            set { FValue = value.ToString(); }
        }
        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }

        public override DataType Type
        {
            get
            {
                var result = new DataType("", new LiteralVirtualType(toValue));
                return result;
            }
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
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
    }

}