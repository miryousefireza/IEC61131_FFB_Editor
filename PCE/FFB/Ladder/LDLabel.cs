using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.FFB.Ladder
{
    [Serializable]
    public class LDLabel : LadderElement
    {
        private string label;

        public LDLabel(Ladder ladder) : base(ladder)
        {
            Name = "Label";
            LabelForProperyGrid = "NoLabel";
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Label;
        }

        [Browsable(true)]
        [DisplayName("Label")]
        public string LabelForProperyGrid
        {
            get { return Label; }
            set
            {
                if(NameValidityChecker.IsValidStructurally(value, StructureType.Element) 
                    && !NameValidityChecker.IsDuplicate(value, ExistingLabelNames))
                Label = value;
            }
        }

        [Browsable(false)]
        private List<string> ExistingLabelNames
        {
            get
            {
                var result = new List<string>();
                foreach (LadderElement element in ParentLadder.AllSubElements)
                    if(element is LDLabel)
                        result.Add(((LDLabel)element).LabelForProperyGrid);
                return result;
            }
        }

        [Browsable(true)]
        public override string Comment
        {
            get { return base.Comment; }
            set { base.Comment = value; }
        }

        public override void ComputeSize()
        {
            height = (int) Math.Max(TextHeight, Editor.SmallSpace);
            width =(int)Editor.BeforeZoomTextWidth('-' + Label + ':');
        }

        public override Rectangle InnerRect
        {
            get { return new Rectangle(Left, Top + 1, Width, Height);  }
        }

        protected override void setTop(int value)
        {
            top = (int) (value - TextHeight/2);
        }

        public override int VerticalMidPoint
        {
            get { return (int) (top + TextHeight/2); }
        }

        [Browsable(false)]
        public float TextHeight
        {
            get { return (LadderEditor != null) ? Editor.BeforeZoomTextHeight('-' + Label + ':') : 0; }
        }

        public override void Draw()
        {
            var drawHeight = (int)Editor.BeforeZoomTextHeight(Label);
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

            DrawBrakets(drawHeight);
            Editor.DrawText(Left, Top, ' ' + Label + ':');
        }

        private void DrawBrakets(int drawHeight)
        {
            //draw [
            Editor.DrawLine(Left,
                            VerticalMidPoint - TextHeight/2,
                            (Left + drawHeight/4),
                            VerticalMidPoint - TextHeight/2);

            Editor.DrawLine(Left,
                            VerticalMidPoint - TextHeight/2,
                            Left,
                            VerticalMidPoint + TextHeight/2);

            Editor.DrawLine(Left,
                            VerticalMidPoint + TextHeight/2,
                            (Left + drawHeight/4),
                            VerticalMidPoint + TextHeight/2);

            //draw ]
            Editor.DrawLine(
                (int) (Right - drawHeight/4 - Editor.currentPen.Width),
                VerticalMidPoint - TextHeight/2,
                (int) (Right - Editor.currentPen.Width),
                VerticalMidPoint - TextHeight/2);
          
            Editor.DrawLine(
                (int) (Right - Editor.currentPen.Width),
                VerticalMidPoint - TextHeight/2,
                (int) (Right - Editor.currentPen.Width),
                VerticalMidPoint + TextHeight/2);

            Editor.DrawLine(
                (int) (Right - drawHeight/4 - Editor.currentPen.Width),
                VerticalMidPoint + TextHeight/2,
                (int) (Right - Editor.currentPen.Width),
                VerticalMidPoint + TextHeight/2);
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node;
            Node = doc.CreateElement("Label");
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            XmlHandler.AddAttribute(doc, Node, "Variable", Label);
            parent.AppendChild(Node);
            return Node;
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result = new LDLabel(ParentLadder);
            return result;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + Label + ']';
            if ((Comment != ""))
            {
                result = result + "\r\n" + Comment;
            }
            return result;
        }

        public override bool Check()
        {
            Error = false;
            var res = base.Check();
            if (Label == "NoLabel")
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Invalid label name.", this);
                return false;
            }
            return res;
        }

        public override string ToString()
        {
            return LabelForProperyGrid;
        }

        public override string Name
        {
            get
            {
                if (!string.IsNullOrEmpty(base.Name))
                    return base.Name;
                return LabelForProperyGrid;
            }
            set
            {
                base.Name = value;
                //base.Variable = value;
            }
        }

        [Browsable(false)]
        public string Label
        {
            get { return label; }
            set
            {
                label = value;
                RefreshLadderEditor();
            }
        }

        public override string ElemTypeName
        {
            get { return "Label"; }
        }
    }
}