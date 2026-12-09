using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class XorExpression : BooleanExpression
    {
        
        public Expression Operand1;

        
        public Expression Operand2;

        
        public XorExpression(Verifier pVerifier)
            : base(pVerifier)
        {
        }
      
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string Str = "";
            string result = "";
            initializationCode = "";
            if ((Operand1 != null) && (Operand2 != null))
                result = Operand1.GetCode(out initializationCode, identation) + " ^ " +
                         Operand2.GetCode(out Str, identation);
            initializationCode += Str;
            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (Operand1 == null)
                throw new Exception("Operand1 cannot be Null ");
            if (Operand2 == null)
                throw new Exception("Operand2 cannot be Null ");

            if (!Operand1.Verify())
                result = false;
            if (!Operand2.Verify())
                result = false;
            if (
                !TypeManager.Instance.IsSubType(Operand1.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
            {
                verifier.ShowVerificationError(Operand1.StartPosition, Operand1.EndPosition,
                                               string.Format("Boolean Expression Expected \"{0}\"", Operand1));
                result = false;
            }

            if (
                !TypeManager.Instance.IsSubType(Operand2.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
            {
                verifier.ShowVerificationError(Operand2.StartPosition, Operand1.EndPosition,
                                               "Boolean Expression Expected \"" + Operand2 + "\"");
                result = false;
            }
            return result;
        }


        public override DataType NonCastResultType
        {
            get
            {
                if (!string.IsNullOrEmpty(Cast))
                {
                    DataType dt = TypeManager.Instance.GetDataType(Cast);
                    if (dt != null)
                        return dt;
                }
                return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL];
            }
        }
        
        public override string ToString()
        {
            return Operand1 + " xor " + Operand2;
        }
    }

}