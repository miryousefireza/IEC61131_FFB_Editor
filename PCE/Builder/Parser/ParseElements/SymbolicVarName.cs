using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class SymbolicVarName : VariableName
    {
        private string FName;

        public override string Name
        {
            get { return FName; }
            set { FName = value; }
        }

        public SymbolicVarName(string pName, Verifier pVerifier)
            : base(pVerifier)
        {
            Name = pName;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Name;
        }
    }
}