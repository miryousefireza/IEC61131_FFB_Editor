using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_Initialization_Constant : Var_initialization
    {
        public Var_Initialization_Constant(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Constant Value;

        
        //public override Value toValue
        //{
        //    get { return Value.toValue; }
        //}
        public override bool VerifyDataType(TypeManager pTypeManager, DataType dt)
        {
            if (dt.getComposition() != TComposition.Basic)
                return false;
            return pTypeManager.IsSubType(Value.Type, dt);
        }

        public override bool Verify()
        {
            return true;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Value.GetCode(identation);
        }

        public override Value toValue
        {
            get { return Value.toValue; }
        }
    }
}