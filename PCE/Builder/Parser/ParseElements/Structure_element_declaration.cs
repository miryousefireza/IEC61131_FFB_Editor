using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Structure_element_declaration : ParseElement
    {
        public Structure_element_declaration(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string Structure_element_name;
        public Spec_init spec_init;

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            //string label = "L" + lineNumber + ": "+getCheckingBreakpointCode(lineNumber);
            //lineNumber++;
            return spec_init.GetCode(identation) + " " + Structure_element_name;
        }
    }
}