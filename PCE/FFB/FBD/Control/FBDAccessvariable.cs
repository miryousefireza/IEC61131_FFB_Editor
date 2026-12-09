using System;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDAccessvariable.
    /// </summary>
    [Serializable]
    public class FBDAccessvariable : FBDInternalVariable
    {
        public FBDAccessvariable(Fbd fbd, GoVariable pGoVar, string pVarName)
            : base(fbd, pGoVar, pVarName)
        {
            //
            // TODO: Add constructor logic here
            //
        }
    }
}