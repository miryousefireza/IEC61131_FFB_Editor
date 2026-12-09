using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class SINTLiteral : ANY_SIGNED_INTLiteral
    {
        //private SINTValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public sbyte Value
        {
            get { return sbyte.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public bool CanBeUnSigned
        {
            get
            {
                return (ANYINT_Value >= byte.MinValue) &&
                       (ANYINT_Value <= byte.MaxValue);
            }
        }

        public override string DefaultCast
        {
            get { return "byte"; }
        }

        protected override string getSimpleCode()
        {
            return Convert.ToString(Value);
        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pVerifier"></param>
        public SINTLiteral(sbyte pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        /// <summary>
        /// Overrided ANYINT_Value
        /// </summary>
        //public override long ANYINT_Value
        //{
        //    get
        //    {
        //        return Value;
        //    }
        //}
        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            return base.Verify();
        }


        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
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
                //DataType result = new DataTypeCollection();
                var result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //result.Add(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.SINT]);
                //result.Add(base.Type);
                return result;
            }
        }

        public override Value toValue
        {
            get { return new LiteralValue(Value); }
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
