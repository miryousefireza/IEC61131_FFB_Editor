using System;
using System.Drawing;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoJump : GoNonBlockElement
    {
        #region Prefrences

        //private static int fontSize ;
        //private static string fontName ;
        //private static FontStyle fontStyle;
        //private static Color fontColor ;

        //private static Color color1 ;
        //private static Color color2 = Color.White;
        //private static Color frameColor ;

        #endregion Prefrences

        private GoPort leftPort;
        private GoText txtLabel = new GoText();

        public GoJump(Fbd fbd, GoFbdEditorBase pEditor, string pLabel)
            : base(pEditor)
        {
            FbdElement = new FBDJump(fbd, this);
            RelatedFBDJump.Label = pLabel;
        }

        public GoJump(Fbd fbd, GoFbdEditorBase pEditor,FBDJump fbdJump)
            : base(pEditor)
        {
            FbdElement = fbdJump;
//            if (fbdJump != null && fbdJump.Label != null)
//                Text = fbdJump.Label;
        }

        public FBDJump FBDJump
        {
            get { return (FBDJump) FbdElement; }
        }

        public override string Text
        {
            get { return txtLabel.Text; }
            set { txtLabel.Text = value + ">>"; }
        }

        public FBDJump RelatedFBDJump
        {
            get { return (FBDJump) FbdElement; }
        }

        public override GoPort LeftPort
        {
            get { return leftPort; }
        }

        protected virtual float CalculateTypeNamePosition(float x, float y)
        {
            txtLabel.Position = new PointF(x, y);
            return txtLabel.Bounds.Bottom + SpaceAfterTypeName;
        }


        protected virtual void CalculateFramePosition(float left, float top, float width, float height)
        {
            fbdFrame.Bounds = new RectangleF(left, top, width, height);
        }

        protected virtual float CalculateWidth()
        {
            return Math.Max(50,
                            txtLabel.Width + GoFbdPin.DefPortWidth*2 + LeftMargin + RightMargin);
        }

        private GoPort CreatePort()
        {
            GoPort port = new GoPort();
            port.UserObject = this;
            port.Brush = null;
            return port;
        }

        public override void InitComponents()
        {
            //AddPins();
            UpdateAppearance();
            InitTypeName();
            InitLeftPort();
            Text = RelatedFBDJump.Label;
            base.InitComponents();
        }

        public override void AddComponents()
        {
            base.AddComponents();
            Add(txtLabel);
            if (leftPort != null)
                Add(leftPort);
        }

        protected void InitLeftPort()
        {
            leftPort = CreatePort();
            leftPort.Style = GoPortStyle.TriangleMiddleLeft;
            leftPort.IsValidTo = true;
            leftPort.IsValidFrom = false;
            leftPort.IsValidSelfNode = false;
            leftPort.EndSegmentLength = 5;
            leftPort.Bounds = new RectangleF(Left, Top, Width, Height);
            leftPort.Pen = null;
        }


        public override void CalculatePositions()
        {
            PointF oldPos = Position;
            Location = new PointF(0, 0);

            float currentWidth = CalculateWidth();
            float tmpY = TopMargin;


            tmpY = CalculateTypeNamePosition((currentWidth - txtLabel.Width)/2, tmpY);

            CalculateFramePosition(0,
                                   0,
                                   currentWidth,
                                   tmpY);
            if (leftPort != null)
                leftPort.Bounds = new RectangleF(fbdFrame.Left, fbdFrame.Top, PinMinHeight, fbdFrame.Height);

            Position = oldPos;
        }

        public override void CreateFrame()
        {
            fbdFrame = new FrameBase();
        }


        protected virtual void InitTypeName()
        {
            if (txtLabel == null)
                txtLabel = new GoText();
            //			this.txtLabel.Text = pCaption;
            txtLabel.Selectable = false;
            txtLabel.Alignment = MiddleCenter;
            txtLabel.AutoResizes = true;
            Height = txtLabel.Height + 2;
        }

        public override GoObject CopyObject(GoCopyDictionary env)
        {
            if (GoFbdEditor == null)
            {
                GoFbdEditor = GoFbdEditorBase.pasteEditor;
                FbdElement.ContainerFbd = GoFbdEditor.Fbd;
            }
            var clone = new GoJump(FbdElement.ContainerFbd, GoFbdEditor, Label.Text);
            FbdElement.CopyTo(clone);
            env.Add(this, clone);
            return clone;
        }

        public override void PersonalUpdateUI()
        {
            if (txtLabel != null)
            {
                txtLabel.Font = Font;
                txtLabel.TextColor = FontColor;
            }
        }

        public override bool RefreshTags(bool undoRedo)
        {
            return true;
        }

        public override void ClearTags()
        {
            
        }
    }
}