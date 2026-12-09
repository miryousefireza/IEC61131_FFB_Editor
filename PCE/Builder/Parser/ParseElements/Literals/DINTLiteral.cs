using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class DINTLiteral : ANY_SIGNED_INTLiteral
    {
        //private DINTValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public int Value
        {
            get { return int.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public bool CanBeUnSigned
        {
            get
            {
                return (Value >= int.MinValue) &&
                       (Value <= int.MaxValue);
            }
        }
        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pVerifier"></param>
        public DINTLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        /// <summary>
        /// Overrided "ANYINT_Value"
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


        public override string DefaultCast
        {
            get { return "short int"; }
        }

        protected override string getSimpleCode()
        {
            return Convert.ToString(Value);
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
                //result.Add(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.DINT]);
                //result.Add(base.Type);
                return result;
            }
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
