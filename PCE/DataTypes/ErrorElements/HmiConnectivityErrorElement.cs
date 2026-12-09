using System;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for FBDErrorElement.
    /// </summary>
    [Serializable]

    public class HmiConnectivityErrorElement : GraphicalErrorElement
    {
        /// <summary>
        /// Initializes a new instance of the SFCErrorElement class
        /// </summary>
        public HmiConnectivityErrorElement(string pErrordescription, FBDElementBase pErrorlement) :
            base(pErrordescription,pErrorlement.ParentBody)
        {
            ErrorElement = pErrorlement;
        }

        public HmiConnectivityErrorElement(string pErrorDescription, string nodeGuidOnDal) : base(pErrorDescription, null)
        {
            NodeGuidOnDal = nodeGuidOnDal;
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

        public string NodeGuidOnDal { get; set; }
        public override string ErrorTypeString
        {
            get { return "HMIConnectivity Error"; }
        }

    }

}