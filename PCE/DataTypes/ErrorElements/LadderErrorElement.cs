using System;
using DXS.PCE.FFB.Ladder;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for LadderErrorElement.
    /// </summary>
    [Serializable]
    public class LadderErrorElement : GraphicalErrorElement
    {
    
        /// <summary>
        /// Initialize a new instance of LadderErrorElement class.
        /// </summary>
        /// <param name="pErrorMessage"></param>
        /// <param name="errorElement"></param>
        public LadderErrorElement(string pErrorMessage, LadderElement errorElement) : base(pErrorMessage,errorElement.ParentBody)
        {
            ErrorElement = errorElement;
        }

        /// <summary>
        /// Gets or sets element of error.
        /// </summary>
        public LadderElement ErrorElement
        {
            get
            {
                return (LadderElement)base.Element;
            }
            set
            {
                base.Element = value;
            }
        }

        public override string ErrorTypeString
        {
            get { return "Ladder Error"; }
        }
    }
}