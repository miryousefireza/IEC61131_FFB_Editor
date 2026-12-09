using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_WSTRING_integer : Var_specification
    {
        public Var_specification_WSTRING_integer(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string Value;
        public int Length;

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();

            return ConfigFile.getTabs(identation) + "char[" + Length + "]";
        }

        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            if (var_initialization == null)
                return true;
            if (!(var_initialization is Var_Initialization_Constant))
                return false;
            Var_Initialization_Constant constInit = (Var_Initialization_Constant)var_initialization;
            if (!(constInit.Value is ANY_STRING))
                return false;
            if (((ANY_STRING)constInit.Value).Value.Length > this.Length)
                return false;
            return true;
        }
    }

}