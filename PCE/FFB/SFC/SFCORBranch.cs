using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.SFC.Compiler;

namespace DXS.PCE.FFB.SFC
{
    [System.Serializable]
    public class SFCORBranch : SFCBranch
    {
        //[Browsable(false)]
        //public override string Variable
        //{
        //    get { return base.Variable; }
        //    set { base.Variable = value; }
        //}

        protected override SFCElement DoCreateCopy()
        {
            return new SFCORBranch(ParentSFC);
        }

        protected override string getHint()
        {
            return "OR Branch";
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            bool result = true;
            if (!base.CheckSequence(ref TransitionStatus))
                result = false;
            if ((TransitionStatus == TTransitionStatus.Nil) || (TransitionStatus == TTransitionStatus.End) ||
                (TransitionStatus == TTransitionStatus.None))
            {
                result = false;
                if (Count == 0)
                {
                    Error = true;
                    AddError("OR Branch must start with a Transition");
                }
                else
                {
                    SubElements[0].Error = true;
                    AddError("OR Branch must start with a Transition");
                }
            }
            else
            {
                if (TransitionStatus == TTransitionStatus.Begin)
                {
                    result = false;
                    if (Count == 0)
                    {
                        Error = true;
                        AddError("OR Branch must be finished with a Transition");
                    }
                    else
                    {
                        SubElements[Count - 1].Error = true;
                        SubElements[Count - 1].AddError("OR Branch must be finished with a Transition");
                    }
                }
            }
            return result;
        }
        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode = doc.CreateElement("ORBranch");
            XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            return newNode;
        }
        public SFCORBranch(SFC pSfc) : base(pSfc)
        {
            ElementType = SFCElementType.ORBranch;
        }

    }
}