using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;

namespace DXS.PCE.FFB.SFC
{
    public class SFCStepConverter : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }


        private ArrayList GetStep(SFCElement element)
        {
            ArrayList steps = new ArrayList();
            for (int i = 0; i < element.Count; i ++)
            {
                // adding Element if it's step
                if (element.getElement(i) is SFCStep)
                    steps.Add(element.getElement(i));

                //adding child of element if exist 
                if (element.getElement(i).Count > 0)
                    steps.AddRange(GetStep((SFCElement) element.getElement(i)));
            }

            return steps;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            //true will limit to list. false will show the list, but allow free-form entry
            return true;
        }

        public override
            StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            return new StandardValuesCollection(GetStep(((SFCJump) context.Instance).SFCEditor.SFC));
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class SFCJump : SFCElement
    {
        protected bool FReverse;

        public SFCJump(SFC pSfc)
            : base(pSfc)
        {
            Variable = pSfc.BodySFC.getNewElemName(ElemTypeName); //"< Destination >";
            ElementType = SFCElementType.Jump;
        }

        [Browsable(true)]
        [TypeConverter(typeof (SFCStepConverter))]
        public string Destination
        {
            get { return Variable; }
            set
            {
                Variable = value;
                if (ParentSFC.Editor != null)
                    ParentSFC.SFCEditor.RefreshSFC(this);
            }
        }

        //[DisplayName("Destination")]
        [Browsable(false)]
        public override string Variable
        {
            get { return base.Variable; }
            set
            {
                base.Variable = value;
                if (ParentSFC.Editor != null)
                    ParentSFC.SFCEditor.RefreshSFC(this);
            }
        }


//		public  IEnumerator Destination
//		{
//			get
//			{
//				return base.Variable;
//	
//			}
//			set
//			{
//				base.Variable = value;
//			}
//		}
        public bool Reverse
        {
            get { return FReverse; }
            set { SetReverse(value); }
        }

        public SFCTransitionBlock ContinueTransitionBlock
        {
            get { return SubElements[0] as SFCTransitionBlock; }
        }

        public SFCTransitionBlock JumpTransitionBlock
        {
            get { return SubElements[1] as SFCTransitionBlock; }
        }

        public override string ElemTypeName
        {
            get { return "Jump"; }
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode = null;

            newNode = doc.CreateElement("Jump");

            //Adding Attribute
            XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
            if (Reverse)
            {
                XmlHandler.AddAttribute(doc, newNode, "JumpPosition", "Left");
            }
            else
            {
                XmlHandler.AddAttribute(doc, newNode, "JumpPosition", "Right");
            }
            if (Comment != "")
            {
                XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }

            return newNode;
            //endding the element
            //xml.WriteEndElement();
        }

        private void SetReverse(bool value)
        {
            if (FReverse != value)
            {
//                PushAction(new PropertyChangedAction(this, "Reverse", FReverse, value));
                FReverse = value;
                RefreshGrid();
            }
        }

        protected override SFCElement DoCreateCopy()
        {
            return new SFCJump(ParentSFC);
        }

        protected override void CopyParams(ref SFCElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((SFCJump) ACopy).Reverse = Reverse;
        }

        public override void ComputeSize()
        {
            float th = Editor.BeforeZoomTextHeight(Variable);
            width = 0;
            height = Editor.SmallSpace;
            SubElements[0].ComputeSize();
            int t0w = SubElements[0].Width;
            int t0h = SubElements[0].Height;
            width += t0w + SFCEditor.SpaceBetweenBranches;
            SubElements[1].ComputeSize();
            int t1w = SubElements[1].Width;
            int t1h = SubElements[1].Height;
            int tmp =
                Math.Max((int) (Editor.BeforeZoomTextWidth('-' + Variable + '-')/2), getSFCElement(1).PowerLineStartPos) +
                Math.Max((int) (Editor.BeforeZoomTextWidth('-' + Variable + '-')/2),
                         t1w - getSFCElement(1).PowerLineStartPos);
            SubElements[1].Width = tmp;
            width += tmp;
            height += Math.Max(t0h, (int) (t1h + 2*Editor.SmallSpace + th));
            if (Reverse)
            {
                if ((Editor.BeforeZoomTextWidth(Variable) / 2) > (SubElements[1].Width - getSFCElement(1).PowerLineStartPos))
                {
                    width +=
                        (int)
                        ((Editor.BeforeZoomTextWidth(Variable)/2) -
                         (SubElements[1].Width - getSFCElement(1).PowerLineStartPos));
                    FPowerLineStartPos = SubElements[1].Width + SFCEditor.SpaceBetweenBranches +
                                         getSFCElement(0).PowerLineStartPos;
                }
                else
                {
                    FPowerLineStartPos = SubElements[1].Width + SFCEditor.SpaceBetweenBranches +
                                         getSFCElement(0).PowerLineStartPos;
                }
            }
            else
            {
                if ((Editor.BeforeZoomTextWidth(Variable) / 2) > getSFCElement(1).PowerLineStartPos)
                {
                    width += (int)((Editor.BeforeZoomTextWidth(Variable) / 2) - getSFCElement(1).PowerLineStartPos);
                }
                FPowerLineStartPos = getSFCElement(0).PowerLineStartPos;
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
                        break;
                    }
            }
            int xBase = Left + PowerLineStartPos;
            int t0w = SubElements[0].Width;
            int t0h = SubElements[0].Height;
            int t1h = SubElements[1].Height;
            int tmpy = Top + Editor.SmallSpace;
            // first transition
            SubElements[0].Left = xBase - getSFCElement(0).PowerLineStartPos;
            SubElements[0].Top = tmpy;
            if (Reverse)
            {
                // second transition
                SubElements[1].Left = Left;
            }
            else
            {
                if ((Editor.BeforeZoomTextWidth(Variable) / 2) > getSFCElement(1).PowerLineStartPos)
                {
                    SubElements[1].Left =
                        (int)
                        (Left + t0w + SFCEditor.SpaceBetweenBranches + (Editor.BeforeZoomTextWidth(Variable) / 2) -
                        getSFCElement(1).PowerLineStartPos);
                }
                else
                {
                    SubElements[1].Left = Left + t0w + SFCEditor.SpaceBetweenBranches;
                }
            }
            SubElements[1].Top = tmpy;

            if (drawMode == TDrawMode.Highlight ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Error)
            {
                // draw Top background
                Rectangle clientRectangle;
                clientRectangle =
                    new Rectangle(xBase - SFCEditor.TransitionLineWidth/2, Top, SFCEditor.TransitionLineWidth, tmpy - Top);
                SFCEditor.DrawFill(Bgrbrush, clientRectangle);

                // draw Bottom background
                clientRectangle =
                    new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2, tmpy + t0h, SFCEditor.TransitionLineWidth,
                                  Top + Height - (tmpy + t0h));
                SFCEditor.DrawFill(Bgrbrush, clientRectangle);

                // draw -- background
                clientRectangle = new Rectangle(xBase - (SFCEditor.TransitionLineWidth / 2), tmpy - Editor.SmallSpace / 4,
                                                SubElements[1].Left + getSFCElement(1).PowerLineStartPos -
                                                (xBase - SFCEditor.TransitionLineWidth), Editor.SmallSpace / 2);
                if (Reverse)
                {
                    clientRectangle =
                        new Rectangle(
                            SubElements[1].Left + getSFCElement(1).PowerLineStartPos - SFCEditor.TransitionLineWidth / 2,
                            tmpy - SFCEditor.TransitionLineWidth / 4,
                            xBase - (SubElements[1].Left + getSFCElement(1).PowerLineStartPos) +
                            SFCEditor.TransitionLineWidth / 2, SFCEditor.TransitionLineWidth / 2);
                }
                SFCEditor.DrawFill(Bgrbrush, clientRectangle);
            }

            GoToFirst();
            Rectangle currentRect =
                new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
            if (drawMode == TDrawMode.Outline) // SubElements[0].Draw(drawRect);
                Current.Draw(drawMode, currentRect);
            else
                Current.Draw();
            GoToNext();

            currentRect =
                new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
            // SubElements[1].Draw(drawRect);
            if (drawMode == TDrawMode.Outline)
                Current.Draw(drawMode, currentRect);
            else
                Current.Draw();

            // draw top line
            Editor.SetDrawMode(drawMode);
            Editor.DrawLine(xBase, Top, xBase, tmpy);
            // draw ---
            Editor.DrawLine(xBase, tmpy, SubElements[1].Left + getSFCElement(1).PowerLineStartPos, tmpy);
            // draw bottom line(at the bottom of first transition
            Editor.DrawLine(xBase, tmpy + t0h, xBase, Top + Height);
            // draw V
            int tmpx = SubElements[1].Left + getSFCElement(1).PowerLineStartPos;
            tmpy = tmpy + t1h;
            SFCEditor.DrawRoundPolygon(true, 3,
                                    new Point[]
                                        {
                                            new Point(tmpx - Editor.SmallSpace/2, tmpy),
                                            new Point(tmpx + Editor.SmallSpace/2, tmpy),
                                            new Point(tmpx, tmpy + Editor.SmallSpace - 4)
                                        });
            // draw V
            tmpy = tmpy + Editor.SmallSpace - 2;
            SFCEditor.DrawRoundPolygon(true, 3,
                                    new Point[]
                                        {
                                            new Point(tmpx - Editor.SmallSpace/2, tmpy),
                                            new Point(tmpx + Editor.SmallSpace/2, tmpy),
                                            new Point(tmpx, tmpy + Editor.SmallSpace - 4)
                                        });
            // draw target step text
            tmpy = tmpy + Editor.SmallSpace;
            //if (drawMode != TDrawMode.Outline)
            {
                int tw = (int) (Editor.BeforeZoomTextWidth('-' + Variable + '-'));
                Editor.DrawText(tmpx - tw/2, tmpy + 1, ' ' + Variable + ' ');
            }
        }

        public override bool Accepts(System.Enum elemType)
        {
            return Count < 2 && elemType.Equals(SFCElementType.Transition);
        }

        protected override string getHint()
        {
            return "Jump[" + Variable + ']' + SFCEditor.ArrangeLines(Comment);
        }

        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            if (!ParentSFC.BodySFC.SfcCompiler.StepFound(Variable, ParentSFC))
            {
                result = false;
                Error = true;
                AddError("Step Not Found \"" + Variable + "\"");
            }
            if (!ContinueTransitionBlock.Check())
            {
                Error = true;
                result = false;
            }
            if (!JumpTransitionBlock.Check())
            {
                Error = true;
                result = false;
            }
            return result;
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            TransitionStatus = TTransitionStatus.Both;
            return true;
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

        //private string name;

        //public override string Name
        //{
        //    get { return name; }
        //    set
        //    {
        //        if (!ParentSFC.BodySFC.ElemNameExists(value, this.LocalID))
        //        {
        //            name = value;
        //            if (ParentSFC.Editor != null)
        //                ParentSFC.Editor.RefreshSFC(this);
        //        }
        //        else
        //            System.Windows.Forms.MessageBox.Show("Element Name " + value + " already exists");
        //    }
        //}
    }
}