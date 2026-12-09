using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// LDComment visual element
    /// </summary>
    [Serializable]
    public class LDComment : LadderElement
    {
        private string comment;
        /// <summary>
        /// Constructor
        /// </summary>
        public LDComment(Ladder ladder) : base(ladder)
        {
            Name = "Comment";
            Comment = "";
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Comment;
        }


        [Browsable(true)]
        public override string Comment
        {
            get { return comment; }
            set
            {
                comment = value;
                RefreshLadderEditor();
            }
        }

        public override void ComputeSize()
        {
            width = (int) Editor.BeforeZoomTextWidth("( * " + Comment + " * )");
            height =
                (int)
                Math.Max(Editor.BeforeZoomTextHeight("( * " + Comment + " * )"), Editor.SmallSpace);
        }

        public override Rectangle InnerRect
        {
            get
            {
                return ClientRectangle;
            }
        }

        protected override void setTop(int value)
        {
            top = (int) (value - TextHeight / 2);
        }

        public override int VerticalMidPoint
        {
            get { return (int) (top + TextHeight / 2); }
        }

        [Browsable(false)]
        public float TextHeight
        {
            get
            {
                return (LadderEditor !=null)?LadderEditor.TextHeight("( * " + Comment + " * )"):0;
            }
        }

        public override void Draw()
        {
            if(Editor == null)
                return;

            SolidBrush Bgrbrush;
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            switch (DrawMode)
            {
                case TDrawMode.Highlight:
                case TDrawMode.Outline:
                case TDrawMode.HighLightError:
                case TDrawMode.Error:
                    {
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        break;
                    }
                default:
                    {
                        Bgrbrush = new SolidBrush(LadderEditor.LadderBackGroundColor);
                        break;
                    }
            }
            Bgrbrush = (SolidBrush) Bgrbrush.Clone();
            if (drawMode == TDrawMode.Error ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Highlight)
                LadderEditor.DrawFill(Bgrbrush, InnerRect);

            Editor.DrawText((int)(Left + Editor.BeforeZoomTextWidth(" ")), Top, "( * " + Comment + " * )");
       
        }

        //internal override int NoOfBindings(string aVar)
        //{
        //    int result;
        //    result = 0;
        //    return result;
        //}

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node;
            Node = doc.CreateElement("Comment");
            Node = XmlHandler.AddAttribute(doc, Node, "Variable", Comment);
            parent.AppendChild(Node);
            return Node;
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDComment(ParentLadder);

            return result;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + Comment + ']';
            return result;
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override string ElemTypeName
        {
            get { return "COMMENT"; }
        }
    }
}