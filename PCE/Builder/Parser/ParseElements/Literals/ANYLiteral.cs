using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    [Serializable]
    public abstract class ANYLiteral : Constant
    {
        protected ANYLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

    }
    [Serializable]
    public abstract class ANYStringValueLiteral : ANYLiteral
    {
        protected string FValue;

        protected ANYStringValueLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }
        protected override string getSimpleCode()
        {
            return FValue;
        }


    }

}