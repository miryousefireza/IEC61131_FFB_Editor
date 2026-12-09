using DXS.PCE.FFB.SFC;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for SFCErrorElement.
    /// </summary>
    public class SFCErrorElement : GraphicalErrorElement
    {
        /// <summary>
        /// Initializes a new instance of the SFCErrorElement class
        /// </summary>
        public SFCErrorElement(string pErrordescription, SFCElement Errorelement) :
            base(pErrordescription,Errorelement.ParentBody)
        {
            ErrorElement = Errorelement;
        }

        /// <summary>
        /// Gets or sets element of error.
        /// </summary>
        public SFCElement ErrorElement
        {
            get
            {
                return (SFCElement)base.Element;
            }
            set
            {
                base.Element = value;
            }
        }

        public override string ErrorTypeString
        {
            get { return "SFC Error"; }
        }
    }
}