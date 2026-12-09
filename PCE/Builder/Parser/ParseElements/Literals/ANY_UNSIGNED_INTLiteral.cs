using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public abstract class ANY_UNSIGNED_INTLiteral : ANY_INTLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        protected ANY_UNSIGNED_INTLiteral(Verifier pVerifier)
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
        /// Overrided "Type"
        /// </summary>
        public override DataType Type
        {
            get
            {
                //DataType result = new DataType ();
                DataType result = new DataType("", new LiteralVirtualType(this.toValue));
                //result.Add(dt);
                //result.Add(TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_INT]);
                //result.Add(base.Type);
                return result;
            }
        }
    }
}
