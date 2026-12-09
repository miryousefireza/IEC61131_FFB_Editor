using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public abstract class ANY_INTLiteral : ANY_NUMLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        protected ANY_INTLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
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
        /// overrided "ANYINT_Value"
        /// </summary>
        public long ANYINT_Value
        {
            get { return long.Parse(FValue); }
        }

        /// <summary>
        /// Overrided "Type"
        /// </summary>
        public override DataType Type
        {
            get
            {
                //DataType result = new DataType ();
                var result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //result.Add(TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_INT]);
                //foreach (DataType dataType in TypeManager.Instance.ElementaryBasicTypes.IECbaseTypes)
                //{
                //    if (dataType.IsDataTypeOf(this.toValue))
                //        result.Add(dataType);
                //}
                //result.Add(base.Type);
                return result;
            }
        }

        public override DataType NonCastResultType
        {
            get { return Type; }
        }
    }
}
