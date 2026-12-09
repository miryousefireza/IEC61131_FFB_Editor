using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Casevalue_Subrange : CaseValue
    {
        public Casevalue_Subrange(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
           
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string result = "";
            for (int i = subrange.RangeStart; i <= subrange.RangeEnd; i++)
            {
                result += "case " + i + ":" + "\r\n"; // +label;
            }
            return result;
        }
        
       

        public Subrange subrange;

        public override bool Verify()
        {
            return true;
        }
    }
}