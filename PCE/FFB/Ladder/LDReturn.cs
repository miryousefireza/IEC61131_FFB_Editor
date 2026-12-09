using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// LDReturn visual element
    /// </summary>
    [Serializable]
    public class LDReturn : LadderElement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public LDReturn(Ladder ladder) : base(ladder)
        {
            Name = "Return";
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Return;
        }

        public override void ComputeSize()
        {
            Height = (int) Math.Max(Editor.BeforeZoomTextHeight("-Return"), ParentLadder.SmallSpace);
            Width = (int) (TextHeight + Editor.BeforeZoomTextWidth("-Return"));
        }

        public override Rectangle InnerRect
        {
            get { return ClientRectangle; }
        }

        protected override void setTop(int value)
        {
            top = (int)(value - TextHeight / 2 + 1);
        }

        public override int VerticalMidPoint
        {
            get { return (Father != null)? father.VerticalMidPoint:(int)(top + TextHeight / 2); }
        }

        [Browsable(false)]
        public float TextHeight
        {
            get { return (LadderEditor != null) ? Editor.BeforeZoomTextHeight("-Return") : 0; }
        }
        
        public override void Draw()
        {
            int drawHeight = (int)TextHeight;
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            Brush BgrBrush;
            if ((drawMode == TDrawMode.Outline) || (drawMode == TDrawMode.Highlight) || (drawMode == TDrawMode.Error) ||
                (drawMode == TDrawMode.HighLightError))
                BgrBrush = (SolidBrush) Editor.currentBrush.Clone();
            else
                BgrBrush = new SolidBrush(LadderEditor.LadderBackGroundColor);
            if (drawMode == TDrawMode.Error ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Highlight)
                LadderEditor.DrawFill(BgrBrush, ClientRectangle);


            LadderEditor.DrawText((int)(Left + drawHeight / 2), Top, " Return",
                            FontStyle.Bold);
            // //draw <
            Editor.DrawLine((int) (Left + drawHeight / 2), (int)(VerticalMidPoint - drawHeight / 2), Left,
                             VerticalMidPoint);
            Editor.DrawLine( Left, VerticalMidPoint, (int)(Left + drawHeight / 2),
                            (int) (VerticalMidPoint + drawHeight/2));
            // //draw >
            Editor.DrawLine((int) (Right - drawHeight/2 - Editor.currentPen.Width),
                            (int) (VerticalMidPoint - drawHeight / 2),
                            (int)(Right - Editor.currentPen.Width), VerticalMidPoint);
            Editor.DrawLine((int)(Right - Editor.currentPen.Width), VerticalMidPoint,
                            (int)(Right - drawHeight / 2 - Editor.currentPen.Width),
                            (int)(VerticalMidPoint + drawHeight / 2));          
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
         
            XmlElement Node;
            Node = doc.CreateElement("Return");
            XmlHandler.AddAttribute(doc, Node, "Variable", Variable);
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        
        }
        //internal override int NoOfBindings(string aVar)
        //{
        //    return 0;
        //}
        public string Variable { get; set; }
        protected override LadderElement DoCreateCopy()
        {
            LadderElement result = new LDReturn(ParentLadder);
            return result;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + Variable + ']';
            if ((Comment != ""))
            {
                result = result + "\r\n" + Comment;
            }
            return result;
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override string ElemTypeName
        {
            get 
            { 
                return "RETURN" ; 
            }
        }
    }
}