using System;
using System.Collections.Generic;
using System.Text;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public abstract class ANY_REALLiteral : ANY_NUMLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public ANY_REALLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            return true;
        }
    }
}
