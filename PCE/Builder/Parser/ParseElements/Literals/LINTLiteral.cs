using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class LINTLiteral : ANY_SIGNED_INTLiteral
    {
        //private LINTValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public long Value
        {
            get { return long.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public bool CanBeSigned
        {
            get
            {
                return (this.Value >= (long)ulong.MinValue) &&
                       (this.Value <= long.MaxValue);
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
        public LINTLiteral(long pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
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
                //DataType dt = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LINT];
                //ElementaryType elementaryType = (ElementaryType)dt.BaseType;
                //result.Add(dt);
                //if (this.CanBeSigned)
                //    result.Add(TypeManager.Instance.ElementaryBasicTypes.getDualSignedStatusType(elementaryType));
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
