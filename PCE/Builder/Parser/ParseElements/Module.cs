using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Module : ParseElement
    {
        
        public BasePOU POU;

        
        public Module(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public override bool Verify()
        {
            return POU.Verify();
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";

            return POU.GetCode(out generatedCode, mapping, ref generatedCodePosition, identation);
        }
    }
}