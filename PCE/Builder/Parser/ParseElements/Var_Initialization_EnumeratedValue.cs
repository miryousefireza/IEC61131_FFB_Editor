using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_Initialization_EnumeratedValue : Var_initialization
    {
        public Var_Initialization_EnumeratedValue(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Enumerated_Value Value;

        public override bool VerifyDataType(TypeManager pTypeManager, DataType dt)
        {
            if (dt.getComposition() != TComposition.Basic)
                return false;
            else return pTypeManager.IsSubType(Value.DataType, dt);
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Value.GetCode(identation);
        }
    }
}