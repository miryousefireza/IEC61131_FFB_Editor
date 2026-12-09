using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System.Xml;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCComment : SFCElement
    {
        public SFCComment(SFC pSfc)
            : base(pSfc)
        {
            Variable = " ";
            ElementType = SFCElementType.Comment;
        }


        //[Browsable(false)]
        //public override string Variable
        //{
        //    get { return base.Variable; }
        //    set { base.Variable = value; }
        //}

        [Browsable(true)]
        public override string Comment
        {
            get { return this.Variable; }
            set 
            { 
                this.Variable = value;
                if (Editor != null)
                    SFCEditor.RefreshSFC(this);
            }
        }
        public override XmlElement SaveElement(XmlDocument doc)
        {
         
            XmlElement newNode = null;
            newNode = doc.CreateElement("Comment");
            XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
            return newNode;
            //xml.WriteEndElement();
        
        }
        protected override SFCElement DoCreateCopy()
        {
            return new SFCComment(this.ParentSFC);
        }

        /// <summary>
        /// Overrided ComputeSize
        /// </summary>
        public override void ComputeSize()
        {
            width = (int) Editor.BeforeZoomTextWidth("( * " + Variable + " * )");
            height = (int) Editor.BeforeZoomTextHeight("( * " + Variable + " * )");
            FPowerLineStartPos = width/2;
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
            int xBase = Left + PowerLineStartPos;

            Rectangle clientRectangle = new Rectangle(xBase - (Width/2), this.Top,
                                                      Width, this.Height);
            if (drawMode == TDrawMode.Highlight ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Error)
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);


            //if (drawMode != TDrawMode.Outline)
            Editor.DrawText(Left + 1, Top, "( * " + Variable + " * )");
            /*else
                Editor.DrawRectangle(drawRect.Left, drawRect.Top, drawRect.Right, drawRect.Bottom);*/
            Editor.DrawLine(xBase, Top, xBase, Top + Height);
        }

        protected override string getHint()
        {
            return "Comment[" + Comment + ']';
        }

        public override bool Check()
        {
            Error = false;
            return base.Check();
        }

        public override bool CheckSequence(ref DXS.PCE.FFB.SFC.Compiler.TTransitionStatus TransitionStatus)
        {
            TransitionStatus = TTransitionStatus.Nil;
            return true;
        }

        public override string ElemTypeName
        {
            get { return "Comment"; }
        }
     

    }
}