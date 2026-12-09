using System;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDLocalVariable.
    /// </summary>
    [Serializable]
    public class FBDGlobalVariable : FBDInternalVariable
    {
        public FBDGlobalVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
        }
    }
}
