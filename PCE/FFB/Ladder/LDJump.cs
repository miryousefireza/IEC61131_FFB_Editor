using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.FFB.Ladder
{
    public class TLDStepConverter : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        private ArrayList GetStep(LadderElement element)
        {
            ArrayList steps = new ArrayList();
            for (int i = 0; i < element.Count; i ++)
            {
                // adding Element if it's step
                if (element.getElement(i) is LDLabel)
                    steps.Add(element.getElement(i));

                //adding child of element if exist 
                if (element.getElement(i).Count > 0)
                    steps.AddRange(GetStep((LadderElement) element.getElement(i)));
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
            return new StandardValuesCollection(GetStep((((LadderEditor) ((LDJump) context.Instance).Editor).Ladder)));
        }
    }

    /// <summary>
    /// LDJump visual element
    /// </summary>
    [Serializable]
    public class LDJump : LadderElement
    {
        private string destination;

        /// <summary>
        /// Constructor
        /// </summary>
        public LDJump(Ladder ladder) : base(ladder)
        {
            Name = "Jump";
            Destination = "NoWhere";
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Jump;
        }

        /// <summary>
        /// Destination step of the jump
        /// </summary>
        [Browsable(true)]
        [TypeConverter(typeof (TLDStepConverter))]
        public string Destination
        {
            get { return destination;} 
            set { setDestination(value); }
        }

        private void setDestination(string value)
        {
            destination = value;
            RefreshGrid();
            RefreshLadderEditor();
        }

        public override void ComputeSize()
        {
            height = (int)Math.Max(TextHeight, Editor.SmallSpace);
            Width =
                (int)
                (Editor.BeforeZoomTextWidth(Destination) + Editor.currentPen.Width +
                 Editor.BeforeZoomTextHeight('-' + Destination + '-') * 1.5);
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
         
            XmlElement Node;
            Node = doc.CreateElement("Jump");
            XmlHandler.AddAttribute(doc, Node, "Variable", Destination);
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        
        }

        public override Rectangle InnerRect
        {
            get { return new Rectangle(Left, Top + 1, Width, Height); }
        }

        protected override void setTop(int value)
        {
            top = (int)(value - TextHeight / 2);
        }

        public override int VerticalMidPoint
        {
            get { return (int)(top + TextHeight / 2); }
        }

        [Browsable(false)]
        public float TextHeight
        {
            get { return (LadderEditor != null) ? Editor.BeforeZoomTextHeight('-' + Destination + '-') : 0; }
        }
        
        public override void Draw()
        {
            if (Editor == null)
                return;

            float tmpHeight = Editor.BeforeZoomTextHeight(Destination);
            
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
                LadderEditor.DrawFill(BgrBrush, InnerRect);


            LadderEditor.DrawText((int)(Left + tmpHeight + Editor.currentPen.Width),
                            Top, ' ' + Destination, FontStyle.Bold);
            DrawArrows(tmpHeight);
        }

        private void DrawArrows(float tmpHeight)
        {
            //draw >>
            Editor.DrawRoundPolygon(3,
                                    new[]
                                        {
                                            new Point(Left + 1, (int)(VerticalMidPoint - tmpHeight/2)),
                                            new Point((int)(Left + tmpHeight/2), VerticalMidPoint),
                                            new Point(Left + 1, (int)(VerticalMidPoint + tmpHeight/2))
                                        });
            Editor.DrawRoundPolygon(3, new[]
                                           {
                                               new Point((int)(Left + tmpHeight/2 + Editor.currentPen.Width + 1),
                                                         (int)(VerticalMidPoint - tmpHeight/2)),
                                               new Point((int)(Left + tmpHeight + Editor.currentPen.Width),
                                                         VerticalMidPoint),
                                               new Point((int)(Left + tmpHeight/2 + Editor.currentPen.Width + 1),
                                                         (int)(VerticalMidPoint + tmpHeight/2))
                                           });
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDJump(ParentLadder);
            return result;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + Destination + ']';
            if ((Comment != ""))
            {
                result = result + "\r\n" + Comment;
            }
            return result;
        }

        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            int Idx;
            StringList SL;
            if (Destination == "NoWhere")
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("No label is binded to jump.", this);
                result = false;
            }
            SL = new StringList();
            ParentLadder.FillLabelStrings(SL);
            Idx = SL.IndexOf(Destination);
            if ((Idx == -1))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Unknown jump target.", this);
                result = false;
            }
            return result;
        }

        public override string ElemTypeName
        {
            get 
            { 
                return "Jump" ; 
            }
        }
    }
}