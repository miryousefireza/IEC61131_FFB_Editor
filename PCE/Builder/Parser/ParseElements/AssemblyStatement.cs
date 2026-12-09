using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class AssemblyStatement : Statement
    {
        
        public string AssemblyCode
        { get; set;}
        public AssemblyStatement(Verifier pVerifier)
            : base(pVerifier)
        {
        }
        public AssemblyStatement(Verifier pVerifier,string assemblyStatement)
            : base(pVerifier)
        {
            AssemblyCode = assemblyStatement;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode, List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            var res = "//Assembly Code\r\n" + AssemblyCode + "\r\n // Assembly Code End \r\n";
            generatedCode =new Dictionary<string, string>();
            generatedCode.Add("AssemblyCode",res.Replace("@nl","\r\n"));
            initializationCode = "";
            return res;
        }

        public override bool Verify()
        {
            return true;
        }
    }
}