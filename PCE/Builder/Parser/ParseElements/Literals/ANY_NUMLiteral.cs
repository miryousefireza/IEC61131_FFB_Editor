using System;
using System.Collections.Generic;
using System.Text;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    public abstract class ANY_NUMLiteral : ANY_MAGNITUDELiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        internal ANY_NUMLiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>

        /// <returns></returns>
        //public override bool Verify()
        //{
        //    return true;
     
        //}

    }
}
