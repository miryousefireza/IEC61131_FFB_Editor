using System;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFCLD;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// LDOr visual element
    /// </summary>
    [Serializable]
    public class LDOR : LadderElement
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public LDOR(Ladder ladder, bool CreateBranchs) : base(ladder)
        {
            Name = "OR";
            ParentLadder = ladder;

            if (CreateBranchs)
            {
                var rung1 = new LDORRung(ParentLadder) {Editor = Editor};
                InsertAt(rung1, 0, true);
                var rung2 = new LDORRung(ParentLadder);
                rung2.Editor = Editor;
                InsertAt(rung2, 1, true);
            }
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.OR;
        }

        public override void ComputeSize()
        {
            width = 0;
            height = 0;
            int y = VerticalMidPoint;
            for (int i = 0; i < Count; i ++)
            {
                var cur = SubElements[i];
                cur.Left = Left + Editor.SmallSpace;
                cur.Top = y;
                cur.ComputeSize();
                width = Math.Max(width, cur.Width);
                height += cur.Height/* + ParentLadder.SmallSpace*/;
                y += cur.Height /*+ ParentLadder.SmallSpace*/;
            }
            width = width + 2*ParentLadder.SmallSpace;
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
         
            XmlElement Node;
            Node = doc.CreateElement("ORBranch");
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        
        }

        public override bool Accepts(SFCLDElement AElement)
        {
            bool result;
            if (!(AElement is LDORRung))
            {
                result = false;
            }
            else
            {
                result = true;
            }
            return result;
        } 
        
        public override bool Accepts(System.Enum elemType)
        {
            return elemType.Equals(LadderElementType.OrRung);
        }

        internal LDORRung GetORRung(int Index)
        {
            LDORRung result;
            result = ((LDORRung) (getElement(Index)));
            return result;
        }


        public override Rectangle InnerRect
        {
            get { return ClientRectangle; }
        }

        protected override void setTop(int value)
        {
            top = value - ParentLadder.SmallSpace /2;
        }

        public override int VerticalMidPoint
        {
            get
            {
                return top + ParentLadder.SmallSpace / 2;
            }
        }

        public override void Draw()
        {
            if (Editor == null)
                return;

            int y = VerticalMidPoint;
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);

            Brush BgrBrush;
            if ((drawMode == TDrawMode.Outline) || (drawMode == TDrawMode.Highlight) || (drawMode == TDrawMode.Error) ||
                (drawMode == TDrawMode.HighLightError))
                BgrBrush = (SolidBrush) Editor.currentBrush.Clone();
            else
                BgrBrush = new SolidBrush(LadderEditor.LadderBackGroundColor);
            
            int y1 = y;
            for (int i = 0; i < Count; i++)
            {
                var cur = SubElements[i];
                cur.Left = Left + ParentLadder.SmallSpace;
                cur.Top = y1;
                cur.Width = Width - 2 * ParentLadder.SmallSpace;
                y1 += cur.Height;
            }
            
            RectangleF clientRectangle;
            if (Count > 0)
            {
                GoToLast();

                // // draw left | Background
                clientRectangle = new Rectangle(Left + ParentLadder.SmallSpace - ParentLadder.SmallSpace / 2,
                                                Top, ParentLadder.SmallSpace,
                                                Current.Top + ParentLadder.SpaceBetweenRungs -
                                                (Top + ParentLadder.SpaceBetweenRungs) + ParentLadder.SmallSpace);
                if (drawMode == TDrawMode.Error ||
                    drawMode == TDrawMode.HighLightError ||
                    drawMode == TDrawMode.Highlight)
                    LadderEditor.DrawFill(BgrBrush, clientRectangle);
                // // draw right | Background

                clientRectangle = new Rectangle(Left + Width - ParentLadder.SmallSpace - ParentLadder.SmallSpace / 2,
                                                Top, ParentLadder.SmallSpace,
                                                Current.Top + ParentLadder.SpaceBetweenRungs -
                                                (Top + ParentLadder.SpaceBetweenRungs) + ParentLadder.SmallSpace);
                if (drawMode == TDrawMode.Error ||
                    drawMode == TDrawMode.HighLightError ||
                    drawMode == TDrawMode.Highlight)
                    LadderEditor.DrawFill(BgrBrush, clientRectangle);
            }
            DrawPowerlines(BgrBrush);


            GoToFirst();
            for (int i = 1; i <= Count; i++)
            {
                var currentRect =
                    new Rectangle(LadderEditor.VisibleArea.Left + Editor.SmallSpace, y, LadderEditor.VisibleArea.Left + Current.Width,
                                  LadderEditor.VisibleArea.Top + Current.Height);
                if (RectangleOverlap(LadderEditor.VisibleArea, currentRect))
                {
                    if (drawMode == TDrawMode.Outline)
                        Current.Draw(drawMode, currentRect);
                    else
                        Current.Draw();
                }
                y += Current.Height + ParentLadder.SpaceBetweenRungs;
                GoToNext();
            }
            Editor.SetDrawMode(drawMode);
            if (Count > 0)
            {
                var lastElem = SubElements[Count - 1];
                var bottom = lastElem.VerticalMidPoint;// -ParentLadder.SpaceBetweenRungs + 7;
                // // draw left |
                Editor.DrawLine(Left + Editor.SmallSpace,
                    VerticalMidPoint,
                    Left + Editor.SmallSpace,
                    bottom);

                // // draw right |
                Editor.DrawLine(
                    Left + Width - Editor.SmallSpace,
                    VerticalMidPoint,
                    Left + Width - Editor.SmallSpace,
                    bottom);
            }

        }

        public override SFCLDElement HitTest(int x, int y)
        {
            LadderElement result = null;
            if ((x >= Left) && (y >= Top) && (x < Right) && (y < Bottom))
            {
                // // x, y is in bounding rectangle of object
                LadderElement tmpLE = null;
                foreach (LadderElement elem in SubElements)
                {
                    tmpLE = (LadderElement)elem.HitTest(x, y);
                    if ((tmpLE != null))
                    {
                        result = tmpLE;
                        break;
                    }
                }
                result = (tmpLE == null &&
                    (x < Left + 2 * ParentLadder.SmallSpace || x > Right - 2 * ParentLadder.SmallSpace)) ? this : result;
            }

            return result;
        }

        private void DrawPowerlines(Brush BgrBrush)
        {
            TDrawMode drawMode = DrawMode;
            //draw left power line Background
            var clientRectangle = new RectangleF(Left , Top, ParentLadder.SmallSpace, ParentLadder.SmallSpace);

            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);


            //draw right power line Background
            clientRectangle = new RectangleF(Left + Width - ParentLadder.SmallSpace, Top,
                                             ParentLadder.SmallSpace, ParentLadder.SmallSpace);

            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);

            // //draw left power line
            Editor.DrawLine(
                Left,
                VerticalMidPoint,
                Left + Editor.SmallSpace,
                VerticalMidPoint);

            // //draw right power line
            Editor.DrawLine(
                Right - Editor.SmallSpace,
                VerticalMidPoint,
                Right,
                VerticalMidPoint);
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDOR(ParentLadder, false);
            return result;
        }
        public string Variable { get; set; }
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

        public override bool CanDelete(SFCLDElement child)
        {
            if (IndexOf(child) < 0)
                return false;
            if (Count < 3)
                return false;
            return true;
        }

        public override System.Collections.Generic.List<LadderElement> getElements()
        {
            var elements = new System.Collections.Generic.List<LadderElement>();
            elements.Add(this);
            foreach (LadderElement elem in SubElements)
                elements.AddRange(elem.getElements());
            return elements;
        }

        public override string ElemTypeName
        {
            get 
            { 
                return "OR" ; 
            }
        }
    }
}
