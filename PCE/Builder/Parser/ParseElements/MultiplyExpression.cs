using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class MultiplyExpression : Expression
    {
        
        public Expression Operand1;

        
        public MultiplyOp op;

        
        public Expression Operand2;

        
        public MultiplyExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string Str;
            string result;
            if (!((Operand1 is VariableRefrence) || (Operand1 is Constant)))
                result = "(" + Operand1.GetCode(out initializationCode, identation) + ")";
            else
                result = Operand1.GetCode(out initializationCode, identation);

            switch (op)
            {
                case MultiplyOp.Divide:
                    result += " / ";
                    break;

                case MultiplyOp.Multiply:
                    result += " * ";
                    break;

                case MultiplyOp.Mod:
                    result += " % ";
                    break;
            }

            if (!((Operand2 is VariableRefrence) || (Operand2 is Constant)))
                result += "(" + Operand2.GetCode(out Str, identation) + ")";
            else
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
            if (
                !TypeManager.Instance.IsSubType(Operand1.getResultType(),
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_NUM]))
            {
                verifier.ShowVerificationError(Operand1.StartPosition, Operand1.EndPosition,
                                               "Numeric Expression Expected \"" + Operand1 + "\"");
                result = false;
            }

            if (
                !TypeManager.Instance.IsSubType(Operand2.getResultType(),
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_NUM]))
            {
                verifier.ShowVerificationError(Operand2.StartPosition, Operand1.EndPosition,
                                               "Numeric Expression Expected \"" + Operand2 + "\"");
                result = false;
            }
            return result;
        }      
        
        public override string ToString()
        {
            return Operand1 + " " + op + " " + Operand2;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get
            {
                var c1 = Operand1.getResultType();
                var c2 = Operand2.getResultType();
                if (c1.Name == c2.Name)
                    return c1;
                return op == MultiplyOp.Divide ? TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.REAL] : (TypeManager.Instance.getCommonParent(c1, c2));
            }
        }
    }
}