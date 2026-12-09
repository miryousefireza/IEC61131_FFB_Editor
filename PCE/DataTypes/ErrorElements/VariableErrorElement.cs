using System;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for SFCErrorElement.
    /// </summary>
    [Serializable]

    public class VariableErrorElement : GraphicalErrorElement
    {
        /// <summary>
        /// Initializes a new instance of the VariableErrorElement class
        /// </summary>
        public VariableErrorElement(string pErrordescription, Variable pErrorlement,PouBase pouBase) :
            base(pErrordescription,pouBase.Body)
        {
            ErrorElement = pErrorlement;
        }

        /// <summary>
        /// Gets or sets element of error.
        /// </summary>
        
        public Variable ErrorElement { get; set; }

        public override string ErrorTypeString
        {
            get { return "Variable Error"; }
        }
    }

}