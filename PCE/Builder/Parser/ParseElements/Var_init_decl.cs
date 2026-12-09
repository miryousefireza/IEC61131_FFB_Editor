using System.Collections;
using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    //<var_init_decl> ::= <var_list> ':' <var_spec_init>

    public class Var_init_decl : ParseElement
    {
        public Var_init_decl(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public VarName_List var_list;
        public Spec_init spec_init;

        public override bool Verify()
        {
            return var_list.Verify();
        }

        public bool exist(VariableRefrence variableRefrence)
        {
            return var_list.exists(variableRefrence);
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            //           mapping.Add(this.SourceCodeLocation);
            //           string result = "L" + lineNumber + ": " + getCheckingBreakpointCode(lineNumber);
            //           lineNumber++;
            string result = ConfigFile.getTabs(identation) + var_list.GetCode(identation) + " = " +
                            spec_init.GetCode(identation);
            return result;
        }

        
    }
}