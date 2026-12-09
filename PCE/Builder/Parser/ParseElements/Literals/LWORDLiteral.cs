using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public class LWORDLiteral : ANY_BITLiteral
    {
        //private LWORDValue FValue;
        /// <summary>
        /// Value
        /// </summary>
        public ulong Value
        {
            get { return ulong.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public override Value toValue
        {

            get { return new LiteralValue(Value.ToString()); }
        }
        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            return base.Verify();
        }


        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="pVerifier"></param>
        public LWORDLiteral(ulong pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            FValue = pValue.ToString();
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
                //result.Add(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LWORD]);
                //result.Add(base.Type); 
                return result;
            }
        }

        ///// <summary>
        ///// Overrided "toValue"
        ///// </summary>
        ////public override Value toValue
        ////{
        ////    get { return FValue; }
        ////}
        //public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
        //                               List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        //{
        //    initializationCode = "";
        //    generatedCode = new Dictionary<string, string>();


        //    return FValue /*.GetCode()*/;
        //}
    }
}
