using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class UnaryExpression : Expression
    {
        
        public UnaryOp op;

        
        public Expression Operand;

        
        public UnaryExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string Str = "";
            string result = "";
            switch (op)
            {
                case UnaryOp.Negate:
                    result = "-" + Operand.GetCode(out Str, identation);
                    break;

                case UnaryOp.Not:
                    result = "!" + Operand.GetCode(out Str, identation);
                    break;
            }
            initializationCode = Str;
            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (Operand == null)
                throw new Exception("Operand cannot be Null ");
            if (!Operand.Verify())
                result = false;
            if (
                !TypeManager.Instance.IsSubType(Operand.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
            {
                verifier.ShowVerificationError(Operand.StartPosition, Operand.EndPosition,
                                               "Numeric Expression Expected \"" + Operand + "\"");
                result = false;
            }

            return result;
        }

        

        
        public override string ToString()
        {
            return op + " " + Operand;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get { return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]; }
        }
    }
}