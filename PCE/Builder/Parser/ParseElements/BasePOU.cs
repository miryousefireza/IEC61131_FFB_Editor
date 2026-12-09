using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class BasePOU : ParseElement
    {
        
        public string Name;
        

        public PouType pouType;
        public VarDeclarationsList varDeclarationsList;
        public Pou_body body;
        public Type_init_decls type_init_decls;

        
        public override bool Verify()
        {
            bool result = true;
            if (!VerifyAndAddTypes())
                result = false;
            if (!varDeclarationsList.Verify())
                result = false;
            if (!body.Verify())
                result = false;
            return result;
        }

        public virtual bool VerifyAndAddTypes()
        {
            foreach (Type_init_decl type_init_decl in type_init_decls)
                if (!verifier.VerifyAndAddType(type_init_decl))
                    return false;
            return true;
        }

        public BasePOU(Verifier pVerifier)
            : base(pVerifier)
        {
            type_init_decls = new Type_init_decls(pVerifier);
            varDeclarationsList = new VarDeclarationsList(pVerifier);
        }

        public override string GetFFBBaseVariableCode(bool IsContained, out string totalCode)
        {
            //TODO
            string result = "";
            if (IsContained)
            {
                VarCollection allVars = this.VariableManager.InputVars;
                allVars.Add(this.VariableManager.InOutVars);
                allVars.Add(this.VariableManager.OutputVars);
                allVars.Add(this.VariableManager.LocalVars);

                foreach (Variable var in allVars)
                {
                    // TODO: Generating the proper code
                    result += var.Name;
                    result += var.TypeName;
                }
                result += body.GetFFBBaseVariableCode(false, out totalCode);
            }
            else
            {
                #region Generating Input Variables Codes

                VarCollection inputVars = this.VariableManager.InputVars;

                // generating codes
                foreach (Variable input in inputVars)
                {
                    //TODO: Generating the proper code
                    result += input.Name;
                }

                #endregion

                #region Generating Output Variables Codes

                VarCollection outputVars = this.VariableManager.OutputVars;
                //generating codes
                foreach (Variable output in outputVars)
                {
                    //TODO: Generating the proper code
                    result += output.Name;
                }

                #endregion

                #region Generating Contained Variables Codes

                VarCollection localVars = this.VariableManager.LocalVars;
                foreach (Variable local in localVars)
                {
                    //TODO: Generating the proper code
                    result += local.Name;
                }

                result += body.GetFFBBaseVariableCode(false, out totalCode);

                #endregion
            }
            return result;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            return
                body.GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }
    }
}