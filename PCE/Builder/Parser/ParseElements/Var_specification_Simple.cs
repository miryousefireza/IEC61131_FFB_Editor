using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_Simple : Var_specification
    {
        public Var_specification_Simple(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string Type_name;

        
        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            if (!(var_initialization is Var_Initialization_Constant))
                return false;
            Var_Initialization_Constant var_init_const = (Var_Initialization_Constant)var_initialization;
            Value var_init_val = var_init_const.toValue;
            DataType expectedType = TypeManager.Instance.GetDataType(this.Type_name);
            if (!expectedType.IsDataTypeOf(var_init_val))
            {
                verifier.ShowVerificationError(var_initialization.StartPosition, var_initialization.EndPosition,
                                               "Initialization Error:\"" + var_init_val +
                                               "\" is not assignable to \"" + this.Type_name + "\"");
                return false;
            }
            return true;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Type_name;
        }
    }
}