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
    public class FBDLocalVariable : FBDInternalVariable
    {
        public FBDLocalVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
        }
        protected override XmlElement CreateNodeElement(XmlDocument doc)
        {
            return doc.CreateElement("localVariable");
        }


    }
}
