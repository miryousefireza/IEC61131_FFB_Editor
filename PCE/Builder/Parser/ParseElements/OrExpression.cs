using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class OrExpression : BooleanExpression
    {
        
        public Expression Operand1;

        
        public Expression Operand2;

        
        public OrExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        public override DataType NonCastResultType
        {
            get { return Type; }
        }

        private static DataType Type
        {
            get { return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]; }
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();

            string Str;
            string result = Operand1.GetCode(out initializationCode, identation) + " || " +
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
            if (!Operand2.Verify())
                result = false;
            if (
                !TypeManager.Instance.IsSubType(Operand1.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
            {
                verifier.ShowVerificationError(Operand1.StartPosition, Operand1.EndPosition,
                                               "Boolean Expression Expected \"" + Operand1 + "\"");
                result = false;
            }

            if (
                !TypeManager.Instance.IsSubType(Operand2.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
            {
                verifier.ShowVerificationError(Operand2.StartPosition, Operand2.EndPosition,
                                               string.Format("Boolean Expression Expected\"{0}\"", Operand2));
                result = false;
            }
            return result;
        }
       
        public override string ToString()
        {
            if ((Operand1 != null) && (Operand2 != null))
                return string.Format("{0} or {1}", Operand1, Operand2);
            return "";
        }
    }
}