using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Exit_statement : Iteration_statement
    {
        public Exit_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return ConfigFile.getTabs(identation) + "break;\r\n";
        }
    }
}