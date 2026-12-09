using System;
using System.Collections.Generic;
using System.Text;

namespace DXS.PCE.FFB.FBD.Control
{
    class FBDTempVariable:FBDInternalVariable
    {
        public FBDTempVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
            inputPin = new FbdInputPin(fbd, (FbdElement) this, (string) null);
            outputPin = new FbdOutputPin(fbd, this, null, pVarName);
        }
    }
}
