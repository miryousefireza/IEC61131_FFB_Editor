using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_STRUCT : Var_specification
    {
        public Structure_element_declarations structure_element_declarations;

        public Var_specification_STRUCT(Verifier pVerifier)
            : base(pVerifier)
        {
            structure_element_declarations = new Structure_element_declarations(pVerifier);
        }

        
        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            if (!(var_initialization is Var_Initialization_structure))
                return false;
            Var_Initialization_structure struct_init = (Var_Initialization_structure)var_initialization;
            if (this.structure_element_declarations.Count != struct_init.structure_initialization.Count)
            {
                verifier.ShowVerificationError(struct_init.StartPosition, struct_init.EndPosition,
                                               "Wrong Number of structure field initialization: " +
                                               structure_element_declarations.Count +
                                               " field initialization expected");
                return false;
            }
            for (int i = 0; i <= this.structure_element_declarations.Count - 1; i++)
            {
                Structure_element_declaration fieldSpec = this.structure_element_declarations[i];
                //Structure_element_initialization fieldInit = struct_init.structure_initialization[i];
                //if (fieldSpec.Structure_element_name.ToUpper() != fieldInit.FieldName.ToUpper())
                //    fieldInit =
                //        struct_init.structure_initialization.getFieldInit(
                //            this.structure_element_declarations[i].Structure_element_name);
                if (
                    !fieldSpec.spec_init.var_specification.VerifyInitialization(
                         struct_init.structure_initialization[i].Value))
                    return false;
            }
            return true;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string result = "struct";
            for (int i = 0; i <= structure_element_declarations.Count - 1; i++)
            {
                result += "\r\n" + structure_element_declarations[i].GetCode(identation);
            }
            return result;
        }
    }
}