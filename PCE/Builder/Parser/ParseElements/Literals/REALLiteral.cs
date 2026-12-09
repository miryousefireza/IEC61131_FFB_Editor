using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class REALLiteral : ANY_REALLiteral
    {
        //private REALValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public float Value
        {
            get { return float.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public REALLiteral(float pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        public override string DefaultCast
        {
            get { return "float"; }
        }

        protected override string getSimpleCode()
        {
            return  Convert.ToString(Value);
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
        /// Overrided "Type"
        /// </summary>
        public override DataType Type
        {
            get
            {
                //DataType result = new DataType ();
                DataType result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //result.Add(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.REAL]);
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
