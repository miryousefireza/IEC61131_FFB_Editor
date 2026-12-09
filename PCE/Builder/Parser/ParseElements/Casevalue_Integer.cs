using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Casevalue_Integer : CaseValue
    {
        public int Value;

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return ConfigFile.getTabs(identation) + "case " + Value + ":";
        }

        public Casevalue_Integer(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
        }

        public override bool Verify()
        {
            return true;
        }
    }
}