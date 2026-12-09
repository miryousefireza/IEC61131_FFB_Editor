using System;
using System.Collections.Generic;
using System.Text;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public abstract class ANY_DERIVEDLiteral : ANYLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public ANY_DERIVEDLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }
    }
}
