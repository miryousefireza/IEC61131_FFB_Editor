using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Function : BasePOU
    {
        private string returnType;

        public string ReturnType
        {
            get { return returnType; }
            set { returnType = value; }
        }

        public Function(Verifier pVerifier)
            : base(pVerifier)
        {
            pouType = PouType.Function;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            // return ParentBody.GetCode();
            return
                body.GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }

        public override bool VerifyAndAddTypes()
        {
            if (VariableManager.FindVariable(this.Name) != null)
                VariableManager.Delete(this.Name);
            VariableManager.OutputVars.AddVariable(this.Name, this.returnType);
            foreach (Type_init_decl type_init_decl in type_init_decls)
                if (!verifier.VerifyAndAddType(type_init_decl))
                    return false;
            return true;
        }
    }
}