using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ComparisonExpression : BooleanExpression
    {
        
        public Expression Operand1;

        
        public ComparisonOp op;

        
        public Expression Operand2;

        public ComparisonExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string Str;
            string result = Operand1.GetCode(out initializationCode, identation);
            switch (op)
            {
                case ComparisonOp.Equal:
                    result += " == ";
                    break;

                case ComparisonOp.Greater:
                    result += " > ";
                    break;

                case ComparisonOp.GreaterThanEqual:
                    result += " >= ";
                    break;

                case ComparisonOp.LessThan:
                    result += " < ";
                    break;

                case ComparisonOp.LessThanEqual:
                    result += " <= ";
                    break;

                case ComparisonOp.NotEqual:
                    result += " != ";
                    break;
            }

            result += Operand2.GetCode(out Str, identation);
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
            DataType Op1Type = Operand1.getResultType();
            DataType Op2Type = Operand2.getResultType();
            if (!TypeManager.Instance.IsSubType(Op1Type, TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY]))
            {
                verifier.ShowVerificationError(Operand1.StartPosition, Operand1.EndPosition,
                                               "Boolean Expression Expected \"" + Operand1 + "\"");
                result = false;
            }

            if (!TypeManager.Instance.IsSubType(Op2Type, TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY]))
            {
                verifier.ShowVerificationError(Operand2.StartPosition, Operand1.EndPosition,
                                               "Boolean Expression Expected \"" + Operand2 + "\"");
                result = false;
            }
            DataType CommonParent = TypeManager.Instance.getCommonParent(Op1Type, Op2Type);
            if (
                !TypeManager.Instance.IsSubType(CommonParent,
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_BIT]) &&
                !TypeManager.Instance.IsSubType(CommonParent,
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_NUM]) &&
                !TypeManager.Instance.IsSubType(CommonParent,
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_DATE]))
            {
                verifier.ShowVerificationError(Operand2.StartPosition, Operand1.EndPosition,
                                               "Type Mismatch \"" + Op1Type.Name + "\" and \"" + Op2Type.Name + "\"");
                result = false;
            }
            return result;
        }

        public override DataType NonCastResultType
        {
            get
            {
                return !string.IsNullOrEmpty(Cast) ? TypeManager.Instance.GetDataType(Cast) : TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL];
            }
        }

        
        public override string ToString()
        {
            return Operand1 + " " + op + " " + Operand2;
        }
    }
}