using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.SFC.Compiler;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCLoop : SFCElement
    {
        #region Costructors

        public SFCLoop(SFC pSfc)
            : base(pSfc)
        {
            Variable = "";
            ElementType = SFCElementType.Loop;
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public override string Variable
        {
            get
            {
                return base.Variable;
            }
            set
            {
                base.Variable = value;
            }
        }

        #endregion

        #region Methods

        protected override SFCElement DoCreateCopy()
        {
            return new SFCLoop(ParentSFC);
        }

        public override void ComputeSize()
        {
            width = 0;
            height = Editor.SmallSpace;
            SubElements[0].ComputeSize();
            int t0w = SubElements[0].Width;
            int t0h = SubElements[0].Height;
            SubElements[1].ComputeSize();
            int t1w = SubElements[1].Width;
            int t1h = SubElements[1].Height;
            getElement(2).ComputeSize();
            int t2w = getElement(2).Width;
            int t2h = getElement(2).Height;
            FPowerLineStartPos = Math.Max(getSFCElement(0).PowerLineStartPos, getSFCElement(1).PowerLineStartPos);
            width = FPowerLineStartPos +
                     Math.Max(t0w - getSFCElement(0).PowerLineStartPos,
                              t1w + t2w + SFCEditor.SpaceBetweenBranches - getSFCElement(1).PowerLineStartPos) +
                     SFCEditor.SpaceBetweenBranches;
            height = 2*Editor.SmallSpace + Math.Max(t1h, t2h) + t0h;
        }
        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode;

            newNode = doc.CreateElement("Loop");

            //Adding attribute
            XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
            if (Comment != "")
            {
                XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }
            return newNode;
            //endding the element
            //xml.WriteEndElement();
       
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            SolidBrush Bgrbrush;
            switch (drawMode)
            {
                case TDrawMode.Highlight:
                case TDrawMode.HighLightError:
                case TDrawMode.Outline:
                case TDrawMode.Error:
                    {
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        break;
                    }
                default:
                    {
                        Bgrbrush = new SolidBrush(SFCEditor.SFCBackGroundColor);
                        ;
                        break;
                    }
            }
            int xBase = Left + PowerLineStartPos;
            int t0h = SubElements[0].Height;
            int t1w = SubElements[1].Width;
            int t1h = SubElements[1].Height;
            int t2h = getElement(2).Height;
            int tmpy = Top + Editor.SmallSpace;

            SubElements[0].Left = xBase - getSFCElement(0).PowerLineStartPos;
            SubElements[0].Top = tmpy;

            tmpy = tmpy + t0h;
            SubElements[1].Left = xBase - getSFCElement(1).PowerLineStartPos;
            SubElements[1].Top = tmpy;

            getElement(2).Left = xBase + t1w - getSFCElement(1).PowerLineStartPos + SFCEditor.SpaceBetweenBranches;
            getElement(2).Top = tmpy;

            Rectangle clientRectangle;
            if (drawMode == TDrawMode.Highlight ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Error)
            {
                //Arrow BackGround
                clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                Top,
                                                Left + Width - (xBase) + SFCEditor.TransitionLineWidth,
                                                SFCEditor.TransitionLineWidth);
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);
                // top
                clientRectangle = new Rectangle(xBase,
                                                tmpy - SFCEditor.TransitionLineWidth / 2,
                                                getElement(2).Left + getSFCElement(2).PowerLineStartPos - xBase +
                                                SFCEditor.TransitionLineWidth / 2,
                                                SFCEditor.TransitionLineWidth);

                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);
                // med
                clientRectangle =
                    new Rectangle(getElement(2).Left + getSFCElement(2).PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                                  tmpy + t2h - SFCEditor.TransitionLineWidth / 2,
                                  Left + Width - (getSFCElement(2).Left + getSFCElement(2).PowerLineStartPos) +
                                  SFCEditor.TransitionLineWidth,
                                  SFCEditor.TransitionLineWidth);
                // bottom
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);

                // draw  | lines
                clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                Top, ///-Editor.TransitionLineWidth / 2, 
                                                SFCEditor.TransitionLineWidth,
                                                SFCEditor.TransitionLineWidth / 2);
                // top
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);

                clientRectangle = new Rectangle(Left + Width - SFCEditor.TransitionLineWidth / 2,
                                                Top + SFCEditor.TransitionLineWidth / 2,
                                                SFCEditor.TransitionLineWidth,
                                                tmpy + t2h - (Top + SFCEditor.TransitionLineWidth / 2));
                // right
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);

                clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                SubElements[1].Top + t1h,
                                                SFCEditor.TransitionLineWidth,
                                                Top + Height - (SubElements[1].Top + t1h));
                // bottom
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);
            }


            GoToFirst();
            // branch
            Rectangle currentRect =
                new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
            if (drawMode == TDrawMode.Outline) // SubElements[0].Draw(drawRect);
                Current.Draw(drawMode, currentRect);
            else
                Current.Draw();
            GoToNext();

            // first transition
            currentRect =
                new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
                // SubElements[1].Draw(drawRect);
            if (drawMode == TDrawMode.Outline)
                Current.Draw(drawMode, currentRect);
            else
                Current.Draw();

            GoToNext();
            // second transition
            currentRect =
                new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
                // SubElements[1].Draw(drawRect);
            if (drawMode == TDrawMode.Outline)
                Current.Draw(drawMode, currentRect);
            else
                Current.Draw();

            Editor.SetDrawMode(drawMode);
            // draw top line
            // draw --- lines
            Editor.DrawLine(xBase + Editor.SmallSpace, Top + Editor.SmallSpace/2, Left + Width - 1,
                            Top + Editor.SmallSpace/2);
            // top
            Editor.DrawLine(xBase, tmpy, getElement(2).Left + getSFCElement(2).PowerLineStartPos, tmpy);
            // med
            Editor.DrawLine(getElement(2).Left + getSFCElement(2).PowerLineStartPos, tmpy + t2h, Left + Width, tmpy + t2h);
            // bottom
            // draw  | lines
            Editor.DrawLine(xBase, Top, xBase, Top + Editor.SmallSpace);
            // top
            Editor.DrawLine(Left + Width, Top + Editor.SmallSpace/2, Left + Width, tmpy + t2h);
            // right
            Editor.DrawLine(xBase, SubElements[1].Top + t1h, xBase, Top + Height);
            // bottom
            // draw <
            int tmpx = xBase + 2;
            tmpy = Top + Editor.SmallSpace/2;
            //			ACanvas.Brush.Color = Editor.HighLightFillColor;
            SFCEditor.DrawRoundPolygon(true, 3,
                                    new Point[]
                                        {
                                            new Point(tmpx, tmpy),
                                            new Point(tmpx + Editor.SmallSpace - 2, tmpy + Editor.SmallSpace/2),
                                            new Point(tmpx + Editor.SmallSpace - 2, tmpy - Editor.SmallSpace/2)
                                        });
        }

        public override bool Accepts(System.Enum elemType)
        {
            return Count <= 2 && (elemType.Equals(SFCElementType.Transition)|| elemType.Equals(SFCElementType.Branch));
        }

        protected override string getHint()
        {
            return "Loop";
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            bool result;
            TTransitionStatus tmpTS = TTransitionStatus.Begin;
            //			TTransitionStatus SavedTS = TTransitionStatus.Begin;
            //			int i = 0;
            if (getSFCElement(0).CheckSequence(ref tmpTS))
            {
                if (tmpTS == TTransitionStatus.None)
                {
                    result = true;
                    TransitionStatus = TTransitionStatus.End;
                }
                else
                {
                    result = false;
                    if (SubElements[0].Count == 0)
                    {
                        SubElements[0].Error = true;
                        getSFCElement(0).AddError("Step expected!");
                    }
                    else
                    {
                        if (tmpTS == TTransitionStatus.Begin)
                        {
                            SubElements[0].SubElements[0].Error = true;
                            getSFCElement(0).getSFCElement(0).AddError("Step expected!");
                        }
                        else
                        {
                            getSFCElement(0).getSFCElement(SubElements[0].Count - 1).AddError("Step expected!");
                        }
                    }
                }
            }
            else
            {
                result = false;
            }
            return result;
        }

        public override List<SFCElement> getElements()
        {
            List<SFCElement> res = new List<SFCElement>();
            res.Add(this);
            foreach (SFCElement elem in SubElements)
                res.AddRange(elem.getElements().ToArray());

            return res;
        }

        public override string ElemTypeName
        {
            get { return "Loop"; }
        }

        #endregion
    }
}