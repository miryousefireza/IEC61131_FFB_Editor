using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class CaseValue_Enum : CaseValue
    {
        public CaseValue_Enum(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return ConfigFile.getTabs(identation) + "case " + enumerated_Value.enumerated_value + ":";
        }

        public Enumerated_Value enumerated_Value;

        
        public override bool Verify()
        {
            return enumerated_Value.Verify();
        }
    }
}