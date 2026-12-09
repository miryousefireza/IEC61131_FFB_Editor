using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Program : BasePOU
    {
        public Program(Verifier pVerifier)
            : base(pVerifier)
        {
            pouType = PouType.Program;
        }

        public Program(Verifier pVerifier,
                       string pName,
                       Pou_body pFunction_body)
            : base(pVerifier)
        {
            Name = pName;
            //TODO: Add Declarations to EnvironmentManager
            body = pFunction_body;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";


            string result;
            //int lineNumber = 0;
            // ArrayList mapping = new ArrayList();
            result = body.GetCode(out generatedCode, mapping, ref generatedCodePosition, identation);
            return result;
        }
    }
}