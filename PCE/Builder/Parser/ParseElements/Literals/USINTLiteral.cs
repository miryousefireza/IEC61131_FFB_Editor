using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class USINTLiteral : ANY_UNSIGNED_INTLiteral
    {
        //private USINTValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public byte Value
        {
            get { return byte.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public bool CanBeSigned
        {
            get
            {
                return Value <= sbyte.MaxValue; //&&
                //this.Value>=sbyte.MinValue;
            }
        }


        /// <summary>
        /// Overrided "GetCode"
        /// </summary>
        /// <returns></returns>
        //public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
        //                               List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        //{
        //    initializationCode = "";
        //    generatedCode = new Dictionary<string, string>();


        //    var castStr = "";
        //    var dt = Type;
        //    if (dt != null)
        //        castStr = "(" + dt.GetLeafType().getRefrenceCode() + ")";
        //    return castStr+ Convert.ToString(Value);
        //}

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pVerifier"></param>
        public USINTLiteral(byte pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
        }

        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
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
                DataType result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //DataType dt = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.USINT];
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
