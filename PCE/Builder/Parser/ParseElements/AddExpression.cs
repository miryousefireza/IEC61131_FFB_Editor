using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class AddExpression : Expression
    {
        
        public Expression Operand1;

        
        public AddOp op;

        
        public Expression Operand2;

        
        public AddExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string result = "";
            string Str;
            if (op == AddOp.Add)
            {
                result += Operand1.GetCode(out initializationCode, identation) + " + " +
                          Operand2.GetCode(out Str, identation);
            }
            else
            {
                result += Operand1.GetCode(out initializationCode, identation) + " - " +
                          Operand2.GetCode(out Str, identation);
            }
            initializationCode += Str;
            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            try
            {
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
                    verifier.ShowVerificationError(Operand2.StartPosition, Operand2.EndPosition,
                                                   "Numeric Expression Expected \"" + Operand2 + "\"");
                    result = false;
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return result;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get
            {
                if (!string.IsNullOrEmpty(Cast))
                {
                    var dt = TypeManager.Instance.GetDataType(Cast);
                    if (dt != null)
                        return dt;
                }
                var c1 = (Operand1.getResultType());
                var c2 = (Operand2.getResultType());
                return TypeManager.Instance.getCommonParent(c1, c2);
            }
        }


            public override string ToString()
        {
            return Operand1 + " " + op + " " + Operand2;
        }
    }
}