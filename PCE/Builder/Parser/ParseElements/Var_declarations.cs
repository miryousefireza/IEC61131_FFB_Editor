using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_declarations : ParseElement
    {
        private VariableClass varClass;

        public VariableClass VarClass
        {
            get { return varClass; }
            set { varClass = value; }
        }

        public Var_declarations(VariableClass pVarClass, Verifier pVerifier)
            : base(pVerifier)
        {
            VarClass = pVarClass;
        }

        public bool retain = false;
        public bool constant = false;
        public Var_init_decls Declarations;

        public List<string> VarNames
        {
            get { return Declarations.VarNames; }
        }

        public void Add(Var_declarations pVarDeclarations)
        {
            for (int i = 0; i <= pVarDeclarations.Declarations.Count - 1; i++)
                Declarations.Add(pVarDeclarations.Declarations[i]);
        }

        public Var_declarations(VariableClass varClass, Verifier pVerifier, bool pRetain, bool pConstant,
                                Var_init_decls pVar_init_decls)
            : base(pVerifier)
        {
            VarClass = varClass;
            verifier = pVerifier;
            Declarations = pVar_init_decls;
            retain = pRetain;
            constant = pConstant;
        }

        public override bool Verify()
        {
            bool result = true;
            if (!verifier.VerifyAndAddVariableList(varClass, constant, retain, ref Declarations))
                result = false;
            return result;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string result = "";
            if (Declarations.Count > 0)
                result = ConfigFile.getTabs(identation) + Declarations[0].GetCode(identation) + ";\r\n";
            for (int i = 1; i <= Declarations.Count - 1; i++)
                result += ConfigFile.getTabs(identation) + Declarations[i].GetCode(identation) + ";\r\n";
            return result;
        }
    }
}