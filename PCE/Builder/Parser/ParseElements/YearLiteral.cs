using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class YearLiteral : ParseElement
    {
        
        public int Value;

        
        public YearLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
        }

        
        public override string ToString()
        {
            return Value.ToString();
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return (Value == null ? "" : Value.ToString());
        }
    }
}