using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    [Serializable]
    public abstract class ANY_BITLiteral : ANY_MAGNITUDELiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        protected ANY_BITLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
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
                //                result.Add(TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_BIT]);
                //                result.Add(base.Type);
                return result;
            }
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get { return Type; }
        }

        protected override string getSimpleCode()
        {
            return FValue;
        }

    }
}
