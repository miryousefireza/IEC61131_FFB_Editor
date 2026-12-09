using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCOR : SFCElement
    {
        public override XmlElement SaveElement(XmlDocument doc)
        {
         
            XmlElement newNode;
            newNode = doc.CreateElement("OR");
            XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            return newNode;
        }
        public SFCOR(SFC pSfc, bool CreateBranchs) : base(pSfc)
        {
            if (CreateBranchs)
            {
                SFCORBranch branch1 = new SFCORBranch(ParentSFC);
                branch1.Editor = Editor;
                InsertAt(branch1, 0, true);
                SFCORBranch branch2 = new SFCORBranch(ParentSFC);
                branch2.Editor = Editor;
                InsertAt(branch2, 1, true);
            }
            ElementType = SFCElementType.OR;
        }

        public SFCORBranch getORBranch(int Index)
        {
            return (SFCORBranch) getElement(Index);
        }

        /// <summary>
        /// Overrided ComputeSize
        /// </summary>
        public override void ComputeSize()
        {
            width = 0;
            height = 0;
            int tmpCurrentBranchIndex = CurrentIndex;
            GoToFirst();
            for (int i = 1; i <= Count; i ++)
            {
                Current.ComputeSize();
                height = Math.Max(height, Current.Height);
                width += Current.Width + SFCEditor.SpaceBetweenBranches;
                GoToNext();
            }
            height += 2*Editor.SmallSpace;
            if (Count > 0)
            {
                width -= SFCEditor.SpaceBetweenBranches;
                FPowerLineStartPos = (width - getSFCElement(0).PowerLineStartPos - SubElements[Count - 1].Width +
                                      getSFCElement(Count -1).PowerLineStartPos) / 2 + getSFCElement(0).PowerLineStartPos;
            }
            CurrentIndex = tmpCurrentBranchIndex;
        }

        /// <summary>
        /// Inherited "Accepts"
        /// </summary>
        /// <param name="AElement"></param>
        /// <returns></returns>
        public override bool Accepts(SFCLDElement AElement)
        {
            if (!(AElement is SFCORBranch))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public override bool Accepts(System.Enum elemType)
        {
            return elemType.Equals(SFCElementType.ORBranch);
        }
        
        /// <summary>
        /// Overrided "CanDelete"
        /// </summary>
        /// <param name="AElement"></param>
        /// <returns></returns>
        public override bool CanDelete(SFCLDElement AElement)
        {
            if ((AElement is SFCORBranch) && (Count <= 2))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /// <summary>
        /// Overrided Draw
        /// </summary>
        public override void Draw()
        {
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            SolidBrush Bgrbrush;
            switch (drawMode)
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
                        Bgrbrush = new SolidBrush(SFCEditor.SFCBackGroundColor);
                        ;
                        break;
                    }
            }
//            int xBase = Left + PowerLineStartPos;

            GoToFirst();
            int x = Left;
            for (int i = 1; i <= Count; i++)
            {
                Current.Left = x;
                Current.Top = Top + Editor.SmallSpace;
                Current.Height = Height - 2*Editor.SmallSpace;
                x += Current.Width + SFCEditor.SpaceBetweenBranches;
                GoToNext();
            }
            Editor.SetDrawMode(drawMode);
            Rectangle clientRectangle;
            // draw Top power line background
            //Draw Top Background
            Editor.SetDrawMode(Father.DrawMode);
            if (drawMode == TDrawMode.HighLightError && Father.Selected)
                Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
            clientRectangle = new Rectangle(Left + PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                                            Top,
                                            SFCEditor.TransitionLineWidth,
                                            Editor.SmallSpace);
            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);
            // draw Bottom power line BackGround
            clientRectangle = new Rectangle(Left + PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                                            Top + Height - SFCEditor.TransitionLineWidth + 4,
                                            SFCEditor.TransitionLineWidth,
                                            Editor.SmallSpace);
            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                SFCEditor.DrawFill(Bgrbrush, clientRectangle);


            Editor.SetDrawMode(drawMode);
            if (drawMode == TDrawMode.HighLightError && Father.Selected)
                Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
            if (Count > 0)
            {
                //Draw Top Background
                clientRectangle = new Rectangle(Left + getSFCElement(0).PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                                                Top + Editor.SmallSpace - 4,
                                                SubElements[Count - 1].Left + getSFCElement(Count - 1).PowerLineStartPos -
                                                (Left + getSFCElement(0).PowerLineStartPos) + SFCEditor.TransitionLineWidth,
                                                4);
                if (drawMode == TDrawMode.Highlight
                    || drawMode == TDrawMode.Error
                    || drawMode == TDrawMode.HighLightError
                    )
                    SFCEditor.DrawFill(Bgrbrush,
                                    clientRectangle);

                //Draw Bottom Background
                clientRectangle = new Rectangle(Left + getSFCElement(0).PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                                                Top + Height - Editor.SmallSpace,
                                                SubElements[Count - 1].Left + getSFCElement(Count - 1).PowerLineStartPos -
                                                (Left + getSFCElement(0).PowerLineStartPos) + SFCEditor.TransitionLineWidth,
                                                5);

                if (drawMode == TDrawMode.Highlight
                    || drawMode == TDrawMode.Error
                    || drawMode == TDrawMode.HighLightError
                    )
                    SFCEditor.DrawFill(Bgrbrush,
                                    clientRectangle);
            }
            int tmpCurrentBranchIndex = CurrentIndex;
            GoToFirst();
//            x = Left;
            for (int i = 1; i <= Count; i++)
            {
                Rectangle currentRect =
                    new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
                //if (RectangleOverlap(Editor.VisibleArea, currentRect))
                {
                    if (drawMode == TDrawMode.Outline)
                        Current.Draw(drawMode, currentRect);
                    else
                        Current.Draw();
                }
                GoToNext();
            }
            Editor.SetDrawMode(drawMode);
            if (Count > 0)
            {
                // draw Top --
                Editor.DrawLine(Left + getSFCElement(0).PowerLineStartPos, Top + Editor.SmallSpace,
                                SubElements[Count - 1].Left + getSFCElement(Count - 1).PowerLineStartPos,
                                Top + Editor.SmallSpace);
                // draw Bottom ---
                Editor.DrawLine(Left + getSFCElement(0).PowerLineStartPos, Top + Height - Editor.SmallSpace,
                                SubElements[Count - 1].Left + getSFCElement(Count -1).PowerLineStartPos,
                                Top + Height - Editor.SmallSpace);
            }
            // draw Top power line
            Editor.DrawLine(Left + PowerLineStartPos, Top, Left + PowerLineStartPos, Top + Editor.SmallSpace);
            // draw Bottom power line
            Editor.DrawLine(Left + PowerLineStartPos, Top + Height - Editor.SmallSpace, Left + PowerLineStartPos,
                            Top + Height);
            CurrentIndex = tmpCurrentBranchIndex;
        }

        //[Browsable(false)]
        //public override string Variable
        //{
        //    get { return base.Variable; }
        //    set { base.Variable = value; }
        //}

        protected override SFCElement DoCreateCopy()
        {
            return new SFCOR(ParentSFC, false);
        }

        protected override string getHint()
        {
            return "OR";
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override bool CheckSequence(ref Compiler.TTransitionStatus TransitionStatus)
        {
            bool result = true;
            for (int i = 0; i <= Count - 1; i++)
            {
                if (!getSFCElement(i).CheckSequence(ref TransitionStatus))
                {
                    result = false;
                    //	break;
                }
            }
            return result;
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
            foreach (SFCBranch branch in SubElements)
                branch.getEndChildSteps(ref EndchildSteps);
        }

        #region Run

        /*
        public override bool CanBeActivated()
        {
            if (!base.CanBeActivated())
                return false;
            foreach (TSFCElement element in this.FElements)
                if (element.CanBeActivated())
                    return true;
            return false;
        }

        public override bool CanBeDeactivated()
        {
            if (!base.CanBeDeactivated())
                return false;
            foreach (TSFCElement element in this.FElements)
                if (element.CanBeDeactivated())
                    return true;
            return false;
        }

        public override void Activate()
        {
            foreach (TSFCElement element in this.FElements)
                if (element.CanBeActivated())
                {
                    element.Activate();
                    break;
                }
        }
        */

        #endregion

        public override string ElemTypeName
        {
            get { return "Or"; }
        }
    }
}
