using System;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for FBDErrorElement.
    /// </summary>
    [Serializable]

    public class FBDErrorElement : GraphicalErrorElement
    {
        /// <summary>
        /// Initializes a new instance of the SFCErrorElement class
        /// </summary>
        public FBDErrorElement(string pErrordescription, FBDElementBase pErrorlement) :
            base(pErrordescription,  pErrorlement.ParentBody)
        {
            ErrorElement = pErrorlement;
        }
        public FBDErrorElement(string pErrordescription, Body bodyFbd) :
            base(pErrordescription, bodyFbd)
        {
            ErrorElement = null ;
        }

        /// <summary>
        /// Gets or sets element of error.
        /// </summary>
        
        public FBDElementBase ErrorElement { get
        {
            return (FBDElementBase) base.Element;
        }
            set
            {
                base.Element = value;
            } 
        }

        public override string ErrorTypeString
        {
            get { return "FBD Error"; }
        }

        public override string Device
        {
            get
            {
             
                return base.Device;
            }
        }
    }

    public class FBDExecutionErrorElement : FBDErrorElement
    {
        public FBDExecutionErrorElement(string pErrordescription, FBDElementBase pErrorlement) : base(pErrordescription, pErrorlement)
        {
        }
    }
}