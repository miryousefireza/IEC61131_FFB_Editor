using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// LDRung visual element
    /// </summary>
    [Serializable]
    public class LDRung : LadderElement
    {
        private int elemBeforePartialSelectionIndex = -2;

        /// <summary>
        /// Constructor
        /// </summary>
        public LDRung(Ladder ladder) : base(ladder)
        {
            Name = "Rung";
            // //compute child size
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Rung;
        }

        [Browsable(false)]
        public int ElemBeforePartialSelectionIndex
        {
            get { return elemBeforePartialSelectionIndex; }
            set { elemBeforePartialSelectionIndex = value; }
        }

        [Browsable(false)]
        public override bool BreakPoint
        {
            get { return breakPoint; }
            set { base.BreakPoint = value;}
        }

        public bool HasJump
        {
            get
            {
                foreach (LadderElement elem in SubElements)
                    if (elem is LDJump)
                        return true;
                return false;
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
                    tmpLE = (LadderElement) elem.HitTest(x, y);
                    if ((tmpLE != null))
                    {
                        result = tmpLE;
                        break;
                    }
                }
                result = (tmpLE == null && y < Top + ParentLadder.SmallSpace) ? this : result;
            }

            return result;
        }

        public override void ComputeSize()
        {
            width = 0;
            height = 0;
            var x = Left;
            var y = VerticalMidPoint;
            for (int i = 0; i < Count; i++)
            {
                var curElement = SubElements[i];
                curElement.Left = x;
                curElement.Top = y;
                curElement.ComputeSize();
                width += curElement.Width;
                height = Math.Max(height, curElement.Height + ParentLadder.SmallSpace);
            }
            width += 2*Editor.SmallSpace; //for right and left lines in each rung
            height = (int) Math.Max(height, ParentLadder.SpaceBetweenRungs + Editor.currentPen.Width);
        }

        [Browsable(false)]
        public SFCLDElement TallestSubElement
        {
            get
            {
                var h = 0;
                SFCLDElement tallest = null;
                foreach (SFCLDElement child in SubElements)
                    if (child.Height > h)
                    {
                        h = child.Height;
                        tallest = child;
                    }
                return tallest;
            }
        }

        public override void SelectAcceptorPart(System.Enum newChildType, int x, int y)
        {
            double scale = (Editor.ZoomScale == 0.0) ? 1.0 : Editor.ZoomScale;
            y = (int) (y/scale + Editor.yOffset);
            if (y < Top || y > Top + ParentLadder.SmallSpace)
                return;

            int preElemIndex = -1;
            for (int i = 0; i <= SubElements.Count - 1; i++, preElemIndex++)
            {
                if ((x/scale + Editor.xOffset) < SubElements[i].Left)
                    break;
            }

            elemBeforePartialSelectionIndex = preElemIndex;
            Select(false);
        }

        protected override void setTop(int value)
        {
            top = value - ParentLadder.SmallSpace/2;
        }

        public override int VerticalMidPoint
        {
            get { return top + ParentLadder.SmallSpace/2; }
        }

        public override void Draw()
        {
            if (Editor == null)
                return;

            var rungY = VerticalMidPoint;
            var rungX = Left + Editor.SmallSpace;
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            float OutputsWidth = 0;
            int OutputsCount = 0;

            Brush BgrBrush = ((drawMode == TDrawMode.Outline) || (drawMode == TDrawMode.Highlight) ||
                              (drawMode == TDrawMode.Error) || (drawMode == TDrawMode.HighLightError))
                                 ? (SolidBrush) Editor.currentBrush.Clone()
                                 :
                                     new SolidBrush(LadderEditor.LadderBackGroundColor);

            //draw  left - Line BackGround
            RectangleF clientRectangle = new Rectangle(Left, Top, Editor.SmallSpace, Editor.SmallSpace);

            if (drawMode == TDrawMode.Error || drawMode == TDrawMode.HighLightError
                || (drawMode == TDrawMode.Highlight && Editor.State != GraphicalEditorState.Insert))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);


            int j = 0;
            CalculateOutputWidth(ref j, ref OutputsWidth, ref OutputsCount);

            //draw  left - Line
            Editor.DrawLine(Left, rungY, rungX, rungY);

            for (int i = 0; i < Count - OutputsCount; i++)
            {
                var curElem = SubElements[i];
                curElem.Left = rungX;
                curElem.Top = VerticalMidPoint;
                if (RectangleOverlap(LadderEditor.VisibleArea,
                                     new Rectangle(curElem.Left,
                                                   curElem.Top,
                                                   (curElem.Left + curElem.Width),
                                                   (curElem.Top + curElem.Height))))
                {
                    var currentRect =
                        new Rectangle(curElem.Left, curElem.Top, (curElem.Left + curElem.Width),
                                      (curElem.Top + curElem.Height));
                    if (drawMode == TDrawMode.Outline)
                        curElem.Draw(drawMode, currentRect);
                    else
                        curElem.Draw();
                }
                rungX += curElem.Width;
            }
            rungX = Left + Width - Editor.SmallSpace;
            for (int i = Count - 1; i >= Count - OutputsCount; i--)
            {
                var outElem = SubElements[i];
                outElem.Left = rungX - outElem.Width;
                outElem.Top = VerticalMidPoint;
                if (RectangleOverlap(LadderEditor.VisibleArea,
                                     new Rectangle(outElem.Left,
                                                   outElem.Top,
                                                   (outElem.Left + outElem.Width),
                                                   (outElem.Top + outElem.Height))))
                {
                    var currentRect =
                        new Rectangle(outElem.Left, outElem.Top, (outElem.Left + outElem.Width),
                                      (outElem.Top + outElem.Height));
                    if (drawMode == TDrawMode.Outline)
                        outElem.Draw(drawMode, currentRect);
                    else
                        outElem.Draw();
                }
                rungX -= outElem.Width;
            }
            Editor.SetDrawMode(drawMode);

            if ((Count > 0))
            {
                if (OutputsCount > 0)
                {
                    if (Count - OutputsCount > 0)
                    {
                        // //draw  right -
                        rungX = getElement(Count - OutputsCount - 1).Left + getElement(Count - OutputsCount - 1).Width;
                    }
                    else
                    {
                        rungX = Left + Editor.SmallSpace;
                    }
                    //draw  BackGround
                    clientRectangle = new Rectangle(rungX, Top,
                                                    (getElement(Count - OutputsCount).Left - (rungX)),
                                                    (Editor.SmallSpace));

                    if (drawMode == TDrawMode.Error ||
                        (drawMode == TDrawMode.Highlight && Editor.State != GraphicalEditorState.Insert)) //here
                        LadderEditor.DrawFill(BgrBrush, clientRectangle);

                    Editor.DrawLine(rungX, rungY,
                                    (getElement(Count - OutputsCount).Left),
                                    rungY);
                }
                var lastElem = SubElements[Count - 1];
                //draw right BackGround
                clientRectangle = new Rectangle(lastElem.Right, Top,
                                                Right - lastElem.Right,
                                                ParentLadder.SmallSpace);

                if (drawMode == TDrawMode.Error ||
                    drawMode == TDrawMode.HighLightError ||
                    (drawMode == TDrawMode.Highlight && Editor.State != GraphicalEditorState.Insert))
                    LadderEditor.DrawFill(BgrBrush, clientRectangle);

                Editor.DrawLine(lastElem.Right, rungY, Right, rungY);
            }
            else
            {
                //draw  BackGround
                clientRectangle = new RectangleF(Left,
                                                 (rungY - Editor.SmallSpace/2),
                                                 Width,
                                                 (Editor.SmallSpace));

                if (drawMode == TDrawMode.Error ||
                    drawMode == TDrawMode.HighLightError ||
                    drawMode == TDrawMode.Highlight) //here3
                    LadderEditor.DrawFill(BgrBrush, clientRectangle);

                Editor.DrawLine(Left, rungY, (Left + Width), rungY);
            }
            PartiallyHighlight(drawMode, BgrBrush, rungY);
        }

        private void PartiallyHighlight(TDrawMode drawMode, Brush BgrBrush, int rungY)
        {
            Editor.SetDrawMode(drawMode);
            //for partial highlighting
            if (drawMode == TDrawMode.Highlight && SubElements.Count > 0)
            {
                int y = (rungY - Editor.SmallSpace/2);
                int h = Editor.SmallSpace;
                int X = 0, w = 0;
                bool isSet = false;
                if (elemBeforePartialSelectionIndex == -1)
                {
                    X = Left;
                    w = SubElements[0].InnerRect.X - Left;
                    isSet = true;
                }
                else if (elemBeforePartialSelectionIndex == Count - 1)
                {
                    var lastElem = SubElements[Count - 1];
                    X = lastElem.InnerRect.Right;
                    w = Right - X;
                    isSet = true;
                }
                else if (elemBeforePartialSelectionIndex >= 0 && elemBeforePartialSelectionIndex < Count)
                {
                    X = SubElements[elemBeforePartialSelectionIndex].InnerRect.Right;
                    w = SubElements[elemBeforePartialSelectionIndex + 1].InnerRect.X - X;
                    isSet = true;
                }
                if (isSet)
                {
                    RectangleF clientRectangle = new Rectangle(X, y, w, h);
                    LadderEditor.DrawFill(BgrBrush, clientRectangle);
                    LadderEditor.DrawLine(X, VerticalMidPoint, X + w, VerticalMidPoint);
                }
            }
        }

        private void CalculateOutputWidth(ref int i, ref float OutputsWidth, ref int OutputsCount)
        {
            for (i = 0; i <= Count - 1; i++)
            {
                if (((getElement(i) is LDCoil) || (getElement(i) is LDJump) || (getElement(i) is LDReturn)))
                {
                    OutputsWidth += getElement(i).Width;
                    OutputsCount++;
                }
            }
        }

        public override bool Accepts(System.Enum elemType)
        {
            if (elemType.Equals(LadderElementType.Contact) || elemType.Equals(LadderElementType.Coil) ||
                elemType.Equals(LadderElementType.OR) || elemType.Equals(LadderElementType.Comment) ||
                elemType.Equals(LadderElementType.FunctionBlock) || elemType.Equals(LadderElementType.Function)
                || elemType.Equals(LadderElementType.Branch))
                return true;
            if (elemType.Equals(LadderElementType.Label))
            {
                for (int i = 0; i <= Count - 1; i++)
                    if (getElement(i) is LDLabel)
                        return false;
                return true;
            }
            if (elemType.Equals(LadderElementType.Jump) || elemType.Equals(LadderElementType.Return))
            {
                for (int i = 0; i <= Count - 1; i++)
                    if (getElement(i) is LDJump || (getElement(i) is LDReturn))
                        return false;
                return true;
            }
            return false;
        }

        public override bool Accepts(SFCLDElement AElement)
        {
            bool result;
            int i;
            bool exists;
            if ((AElement is LDContact) || (AElement is LDCoil) || (AElement is LDOR) || (AElement is LDComment) ||
                (AElement is LDFunctionBlock) || (AElement is LDFunction))
            {
                result = true;
            }
            else
            {
                if ((AElement is LDLabel))
                {
                    exists = false;
                    for (i = 0; i <= Count - 1; i ++)
                    {
                        if (getElement(i) is LDLabel)
                        {
                            exists = true;
                            break;
                        }
                    }
                    if (exists)
                    {
                        result = false;
                    }
                    else
                    {
                        result = true;
                    }
                }
                else
                {
                    if ((AElement is LDJump) || (AElement is LDReturn))
                    {
                        exists = false;
                        for (i = 0; i <= Count - 1; i ++)
                        {
                            if ((getElement(i) is LDJump) || (getElement(i) is LDReturn))
                            {
                                exists = true;
                                break;
                            }
                        }
                        if (exists)
                        {
                            result = false;
                        }
                        else
                        {
                            result = true;
                        }
                    }
                    else
                    {
                        result = false;
                    }
                }
            }
            return result;
        }

        public override bool Add(SFCLDElement AElement, bool pushToStack)
        {
            bool result = base.Add(AElement, pushToStack);
            int Index = IndexOf(AElement);
            {
                if ((AElement is LDLabel))
                {
                    LadderElement tmp = getLadderElement(Index);
                    SubElements[Index] = SubElements[0];
                    SubElements[0] = tmp;
                }
            }
            return result;
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDRung(ParentLadder);
            return result;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " number " + (Father.IndexOf(this) + 1);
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

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node;
            Node = doc.CreateElement("Rung");
            Node = XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        }

        public override string ElemTypeName
        {
            get { return "RUNG"; }
        }
    }
}