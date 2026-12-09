using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Return_statement : Subprogram_control_statement
    {
        public Return_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public override bool Verify()
        {
            return true;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return "return";
        }
    }
}