using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class PowerExpression : Expression
    {
        
        public Expression Base;

        
        public Expression Power;

        
        public PowerExpression(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            string Str;
            string result;
            const string cast = "(float)";
            string baseCast = cast;
            string powerCast = cast;
            string rsCast = "";
            DataType baseType = Base.getResultType();
            DataType powerType = Power.getResultType();

            if (TypeManager.Instance.IsSubType(baseType.Name, "ANY_REAL"))
            {
                baseCast = "";
            }
            if (TypeManager.Instance.IsSubType(powerType.Name, "ANY_REAL"))
            {
                powerCast = "";
            }
            if (TypeManager.Instance.IsSubType(powerType.Name, "ANY_INT") && TypeManager.Instance.IsSubType(baseType.Name, "ANY_INT"))
                rsCast = "(int)";



            if (StaticNums.isCSharp)
            {
                result = "Math.Pow( " + Base.GetCode(out initializationCode, identation) + " , " +
                         Power.GetCode(out Str, identation) + " );";
            }
            else
            {
                
                result = rsCast + "pow( " +  baseCast + Base.GetCode(out initializationCode, identation) + " , " +
                         powerCast + Power.GetCode(out Str, identation) + " )";
            }


            initializationCode += Str;
            return result;
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (Base == null)
                throw new Exception("Base cannot be Null ");
            if (Power == null)
                throw new Exception("Power cannot be Null ");
            if (!Base.Verify())
                return false;
            if (!Power.Verify())
                return false;
            if (
                !TypeManager.Instance.IsSubType(Base.getResultType(),
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_NUM]))
            {
                verifier.ShowVerificationError(Base.StartPosition, Base.EndPosition,
                                               "Numeric Expression Expected \"" + Base + "\"");
                result = false;
            }

            if (
                !TypeManager.Instance.IsSubType(Power.getResultType(),
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_NUM]))
            {
                verifier.ShowVerificationError(Power.StartPosition, Power.EndPosition,
                                               "Numeric Expression Expected \"" + Power + "\"");
                result = false;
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
                var c1 = Base.getResultType();
                var c2 = Power.getResultType();
                return TypeManager.Instance.getCommonParent(c1, c2);
            }
        }

        
        public override string ToString()
        {
            if (Power != null)
                return Base + " " + "**" + " " + Power;
            return base.ToString();
        }
    }
}