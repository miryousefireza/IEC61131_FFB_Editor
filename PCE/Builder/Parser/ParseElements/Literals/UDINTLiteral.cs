using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class UDINTLiteral : ANY_UNSIGNED_INTLiteral
    {
        //private LiteralValue FValue;//UDINTValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public uint Value
        {
            get { return uint.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public bool CanBeSigned
        {
            get { return false; }
        }
        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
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
        public UDINTLiteral(uint pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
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
                DataType result = new DataType("", new LiteralVirtualType(this.Value.ToString()));
                //resultnew.Add(dt);
                ////DataType dt = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.UDINT];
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
