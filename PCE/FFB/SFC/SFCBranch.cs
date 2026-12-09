using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCBranch : SFCElement
    {
        private int elemBeforePartialSelectionIndex = -2;

        [Browsable(false)]
        public int ElemBeforeInsertionIndex
        {
            get { return elemBeforePartialSelectionIndex; }
            set { elemBeforePartialSelectionIndex = value; }
        }

        #region Constructors

        public SFCBranch(SFC pSfc)
            : base(pSfc)
        {
            Name = ParentSFC.BodySFC.getNewElemName("Branch");
            ElementType = SFCElementType.Branch;
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public override string Variable
        {
            get { return base.Variable; }
            set { base.Variable = value; }
        }

        public override string ElemTypeName
        {
            get { return "Branch"; }
        }

        #endregion

        #region Run

        /*
        public override bool CanBeActivated()
        {
            if (!base.CanBeActivated())
                return false;
            return (FElements.Count > 0) && (FElements[0].CanBeActivated());
        }

        public override bool CanBeDeactivated()
        {
            if (!base.CanBeDeactivated())
                return false;
            return (FElements.Count > 0) && (FElements[FElements.Count - 1].CanBeDeactivated());
        }

        public override void Activate()
        {
            if (FElements.Count > 0)
                FElements[0].Activate();
        }

        public override void Deactivate()
        {
            if (FElements.Count > 0)
                FElements[FElements.Count - 1].Deactivate();
        }
        */

        #endregion

        #region Methods

        public override bool Accepts(SFCLDElement AElement)
        {
            if ((AElement is SFCStep) || (AElement is SFCMacroStep) || (AElement is SFCTransitionBlock) ||
                (AElement is SFCOR) || (AElement is SFCAND) || (AElement is SFCJump) || (AElement is SFCLoop) ||
                (AElement is SFCComment))
            {
                return true;
            }
            return false;
        }

        public override bool Accepts(System.Enum elemType)
        {
            return elemType.Equals(SFCElementType.Step) || elemType.Equals(SFCElementType.MacroStep)
                   || elemType.Equals(SFCElementType.ORBranch) || elemType.Equals(SFCElementType.ANDBranch)
                   || elemType.Equals(SFCElementType.Jump) || elemType.Equals(SFCElementType.Loop)
                   || elemType.Equals(SFCElementType.Comment) || elemType.Equals(SFCElementType.Transition);
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode = doc.CreateElement("Branch");
            return newNode;
        }

        public override bool CanDelete(SFCLDElement AElement)
        {
            if (IndexOf(AElement) >= 0)
            {
                return true;
            }
            return false;
        }

        public override void ComputeSize()
        {
            int tmpCurrentIndex = CurrentIndex;
            width = 0;
            height = Editor.SmallSpace;
            FPowerLineStartPos = 0;
            GoToFirst();
            for (int i = 1; i <= Count; i++)
            {
                Current.ComputeSize();
                FPowerLineStartPos = Math.Max(FPowerLineStartPos, CurrentSFC.PowerLineStartPos);
                GoToNext();
            }
            GoToFirst();
            for (int i = 1; i <= Count; i++)
            {
                Current.ComputeSize();
                height += Current.Height;
                width = Math.Max(width, FPowerLineStartPos + Current.Width - CurrentSFC.PowerLineStartPos);
                GoToNext();
            }
            CurrentIndex = tmpCurrentIndex;
            width = Math.Max(width, 2*SFCEditor.SpaceBetweenBranches);
            FPowerLineStartPos = Math.Max(FPowerLineStartPos, SFCEditor.SpaceBetweenBranches);
            height += Editor.SmallSpace;
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            var saveDrawMode = drawMode;
            Editor.SetDrawMode(drawMode);
            //			SolidBrush brush;
            SolidBrush Bgrbrush;
            switch (drawMode)
            {
                case TDrawMode.Highlight:
//                case TDrawMode.PartialHighlight:
                case TDrawMode.Outline:
                case TDrawMode.HighLightError:
                case TDrawMode.Error:
                    {
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        break;
                    }
                default:
                    {
                        Bgrbrush = new SolidBrush(Color.FromArgb(50, SFCEditor.SFCBackGroundColor));
                        break;
                    }
            }
            int xBase = Left + PowerLineStartPos /*+ Editor.FXOffset*/;
            //int yBase = Editor.yOffset;
            Rectangle clientRectangle; ///Draw BackGround Rect
            if (drawMode == TDrawMode.Highlight
                || drawMode == TDrawMode.HighLightError
                || drawMode == TDrawMode.Error
                )
            {
                clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth/2,
                                                Top,
                                                SFCEditor.TransitionLineWidth,
                                                Editor.SmallSpace);
                Brush drawbgrBrush = Bgrbrush;
                if(elemBeforePartialSelectionIndex == -2 ||elemBeforePartialSelectionIndex == -1)
                    SFCEditor.DrawFill(drawbgrBrush, clientRectangle);// upper selection rectangle
            }
            ///Draw branch's top | line
            Editor.DrawLine(xBase, Top, xBase, Top + Editor.SmallSpace);

            top += Editor.SmallSpace;
//            drawRect.Y += Editor.SmallSpace;
            height -= 2*Editor.SmallSpace;

            base.Draw();


            top -= Editor.SmallSpace;
            height += 2*Editor.SmallSpace;
            ///Draw bottom's top | line
            if (Count > 0)
            {
                if (drawMode == TDrawMode.Highlight
                    || drawMode == TDrawMode.HighLightError
                    || drawMode == TDrawMode.Error)
                {
                if(elemBeforePartialSelectionIndex >= 0){
                    int smalSpace = (elemBeforePartialSelectionIndex >= Count - 1) ? 0 : 5;
                    if(SubElements[elemBeforePartialSelectionIndex] != null)
                    {
                        int endOfPreElement = SubElements[elemBeforePartialSelectionIndex].Top + SubElements[elemBeforePartialSelectionIndex].Height;
                        int h = (elemBeforePartialSelectionIndex >= Count - 1)
                                    ? Top + Height -
                                      (SubElements[Count - 1].Top + SubElements[Count - 1].Height)
                                    : SubElements[elemBeforePartialSelectionIndex + 1].Top - endOfPreElement;
                        clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth/2,
                                                        endOfPreElement - smalSpace,
                                                        SFCEditor.TransitionLineWidth,
                                                        h + 2 * smalSpace);
                        SFCEditor.DrawFill(Bgrbrush, clientRectangle); //lower selection rectangle
                        Editor.DrawLine(xBase, endOfPreElement - smalSpace, xBase, endOfPreElement + h + smalSpace);
                    }
                }
                }
                Editor.DrawLine(xBase, SubElements[Count - 1].Top + SubElements[Count - 1].Height, xBase, Top + Height);
                if (drawMode == TDrawMode.Highlight)
                {
                    if (Editor.PartToSelect.Width > 0)
                    {
                        SFCEditor.DrawFill(Bgrbrush, Editor.PartToSelect);
                        Editor.SetDrawMode(saveDrawMode);
                        return;
                    }
                }
            }
            else
            {
                if (drawMode == TDrawMode.Highlight
                    || drawMode == TDrawMode.HighLightError
                    || drawMode == TDrawMode.Error)
                {
                    clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth/2,
                                                    Top + Editor.SmallSpace,
                                                    SFCEditor.TransitionLineWidth,
                                                    Height - Editor.SmallSpace);
                    SFCEditor.DrawFill(Bgrbrush, clientRectangle);
                }
                Editor.DrawLine(xBase, Top + Editor.SmallSpace, xBase, Top + Height);
            }
        }

        protected override SFCElement DoCreateCopy()
        {
            return new SFCBranch(ParentSFC);
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            bool result;
            var tmpTS = TTransitionStatus.Begin;
            if (Count == 0)
            {
                result = true;
                TransitionStatus = TTransitionStatus.Nil;
            }
            else
            {
                TTransitionStatus SavedTS = TTransitionStatus.Nil;
                result = true;
                int i;
                for (i = 0; i <= Count - 1; i++)
                {
                    if (getSFCElement(i).CheckSequence(ref tmpTS))
                    {
                        if (tmpTS != TTransitionStatus.Nil)
                        {
                            if (SavedTS == TTransitionStatus.Nil)
                            {
                                SavedTS = tmpTS;
                            }
                            else
                            {
                                if ((SavedTS == TTransitionStatus.None) && (tmpTS == TTransitionStatus.Begin))
                                {
                                    SavedTS = TTransitionStatus.None;
                                }
                                else
                                {
                                    if ((SavedTS == TTransitionStatus.None) && (tmpTS == TTransitionStatus.Both))
                                    {
                                        SavedTS = TTransitionStatus.End;
                                    }
                                    else
                                    {
                                        if ((SavedTS == TTransitionStatus.Begin) && (tmpTS == TTransitionStatus.Begin))
                                        {
                                            SavedTS = TTransitionStatus.Begin;
                                        }
                                        else
                                        {
                                            if ((SavedTS == TTransitionStatus.Begin) &&
                                                (tmpTS == TTransitionStatus.Both))
                                            {
                                                SavedTS = TTransitionStatus.Both;
                                            }
                                            else
                                            {
                                                if ((SavedTS == TTransitionStatus.Both) &&
                                                    (tmpTS == TTransitionStatus.None))
                                                {
                                                    SavedTS = TTransitionStatus.Begin;
                                                }
                                                else
                                                {
                                                    if ((SavedTS == TTransitionStatus.Both) &&
                                                        (tmpTS == TTransitionStatus.End))
                                                    {
                                                        SavedTS = TTransitionStatus.Both;
                                                    }
                                                    else
                                                    {
                                                        if ((SavedTS == TTransitionStatus.End) &&
                                                            (tmpTS == TTransitionStatus.None))
                                                        {
                                                            SavedTS = TTransitionStatus.None;
                                                        }
                                                        else
                                                        {
                                                            if ((SavedTS == TTransitionStatus.End) &&
                                                                (tmpTS == TTransitionStatus.End))
                                                            {
                                                                SavedTS = TTransitionStatus.End;
                                                            }
                                                            else
                                                            {
                                                                SFCElement subElem = getSFCElement(i);
                                                                result = false;
                                                                if (!subElem.Error)
                                                                {
                                                                    SubElements[i].Error = true;
                                                                    SubElements[i].AddError("Step and transition sequence is not correct!");
                                                                }
                                                                //break;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                        result = false;
                        //	break;
                    }
                }
                TransitionStatus = SavedTS;
            }
            return result;
        }

        public override void SelectAcceptorPart(System.Enum newChildType, int x, int y)
        {
            int preElemIndex = -1;
            for (int i = 0; i <= SubElements.Count - 1; i++, preElemIndex++ )
                if ((y / Editor.ZoomScale + Editor.yOffset) < SubElements[i].Top)
                    break;

            elemBeforePartialSelectionIndex = preElemIndex;
            Select();
        }

        public override List<SFCElement> getElements()
        {
            List<SFCElement> res = new List<SFCElement>();
            try
            {
                res.Add(this);
                foreach (SFCElement elem in SubElements)
                    res.AddRange(elem.getElements().ToArray());
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        internal override void getEndChildSteps(ref List<SFCElement> EndchildSteps)
        {
            if (SubElements.Count == 0)
                return;
            getSFCElement(Count - 1).getEndChildSteps(ref EndchildSteps);
        }

        #endregion
    }
}