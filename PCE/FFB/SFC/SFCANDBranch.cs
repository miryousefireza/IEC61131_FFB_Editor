using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC.Compiler;

namespace DXS.PCE.FFB.SFC
{
    [System.Serializable]
    public class SFCANDBranch : SFCBranch
    {
        //[Browsable(false)]
        //public override string Variable
        //{
        //    get { return base.Variable; }
        //    set { base.Variable = value; }
        //}

        protected override SFCElement DoCreateCopy()
        {
            return new SFCANDBranch(ParentSFC);
        }

        protected override string getHint()
        {
            return "AND Branch";
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode;
            newNode = doc.CreateElement("ANDBranch");
            XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            return newNode;
        }
        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            bool result = true;
            if (!base.CheckSequence(ref TransitionStatus))
                result = false;
            if ((TransitionStatus == TTransitionStatus.Nil) || (TransitionStatus == TTransitionStatus.Begin) ||
                (TransitionStatus == TTransitionStatus.Both))
            {
                result = false;
                if (Count == 0)
                {
                    Error = true;
                    AddError("AND Branch must start with a Step");
                }
                else if (!(SubElements[0] is SFCStep))
                {
                    SubElements[0].Error = true;
                    getSFCElement(0).AddError("AND Branch must start with a Step");
                }
            }
            else
            {
                if (TransitionStatus == TTransitionStatus.End)
                {
/*
                    result = false;
*/
                    if (SubElements[0].Count == 0)
                    {
                        Error = true;
                        AddError("AND Branch must be finished with a Step");
                        result = false;
                    }
                    else
                    {
                        SubElements[Count - 1].Error = true;
                        getSFCElement(Count - 1).AddError("AND Branch must be finished with a Step");
                        result = false;
                    }
                }
            }

            return result;
        }

        public SFCANDBranch(SFC pSfc) : base(pSfc)
        {
            ElementType = SFCElementType.ANDBranch;
        }
    }
}