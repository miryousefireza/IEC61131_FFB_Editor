using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class LREALLiteral : ANY_REALLiteral
    {
        //private LREALValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public double Value
        {
            get { return double.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        ///// <summary>
        ///// Overrided "GetCode"
        ///// </summary>
        ///// <returns></returns>
        //public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
        //                               List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        //{
        //    initializationCode = "";
        //    generatedCode = new Dictionary<string, string>();

        //    return Convert.ToString(Value);
        //}

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pVerifier"></param>
        public LREALLiteral(double pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            return true;
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        ///Overrided "ToString"
        public override string ToString()
        {
            return Value.ToString();
        }

        /// <summary>
        /// 
        /// </summary>
        ///Overrided "Type"
        public override DataType Type
        {
            get
            {
                //DataType result = new DataType ();
                DataType result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //result.Add(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LREAL]);
                //result.Add(base.Type);
                return result;
            }
        }
        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }

        /// <summary>
        /// Overrided "toValue"
        /// </summary>
        //public override Value toValue
        //{
        //    get { return FValue; }
        //}
    }
}
