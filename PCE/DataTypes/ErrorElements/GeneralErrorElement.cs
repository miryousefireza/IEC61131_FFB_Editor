using System;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for SFCErrorElement.
    /// </summary>
    [Serializable]

    public class GeneralErrorElement : EditorErrorElementBase
    {
        /// <summary>
        /// Initializes a new instance of the SFCErrorElement class
        /// </summary>
        public GeneralErrorElement(string pErrordescription ):
            base(pErrordescription,null)
        {
        }

        public override ProgrammingToolsElement Element
        {
            get { return null; }
            set {  }
        }

        public override string ErrorTypeString
        {
            get { return "General Error"; }
        }
    }
}