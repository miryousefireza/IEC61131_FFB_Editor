using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class ANY_STRING : ANYStringValueLiteral
    {
        //private STRINGValue FValue;

        
        private string RemoveCoute(string s)
        {
            var res = s;
            if (string.IsNullOrEmpty(s)||s.Length<2)
            {
                if (s[s.Length - 1] == "\""[0] && s[s.Length - 2] != "\""[0])
                    res = res.Remove(s.Length - 1, 1);
                if (s[0] == "\""[0])
                    res = res.Remove(0, 1);
            }
            return res;
        }
        public ANY_STRING(string pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = RemoveCoute(pValue);
        }

        
        public string Value
        {
            get { return FValue; }
            set { FValue = value; }
        }

        
        public override DataType Type
        {
            get
            {
                //DataType result = new DataTypeCollection();
                var result = new DataType("", new LiteralVirtualType(toValue));
                //result.Add(dt);
                // DataType result = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_STRING];
                //result.Add(base.Type);
                return result;
            }
        }

        public override Value toValue
        {
            get
            {
                return new LiteralValue(/*"\"" +*/ FValue /*+ "\""*/); 
            }
        }

        public override bool Verify()
        {
            return true;
        }

        
        //public override Value toValue
        //{
        //    get { return FValue; }
        //}
        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return FValue /*.GetCode()*/;
        }
    }
}