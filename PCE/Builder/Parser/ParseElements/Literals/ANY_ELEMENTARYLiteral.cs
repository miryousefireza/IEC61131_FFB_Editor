using System;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    [Serializable]
    public abstract class ANY_ELEMENTARYLiteral : ANYLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        protected ANY_ELEMENTARYLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }

    }
}
