using System;
using System.Drawing;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoReturn : GoNonBlockElement
    {
        #region Prefrences

        internal static readonly Color fontColor = Color.Black;
        internal static readonly string fontName = "Arial";
        internal static readonly int fontSize = 6;
        internal static readonly FontStyle fontStyle = FontStyle.Regular;

        protected new static Color Color1 = Color.FromArgb(0xA8, 0xB8, 0xDA);
        protected new static Color Color2 = Color.White;
        protected static Color FrameColor = Color.Black;

        #endregion Prefrences

        private GoPort leftPort = null;
        private GoText txtLabel = new GoText();

        public GoReturn(Control.Fbd fbd, GoFbdEditorBase pEditor)
            : base(pEditor)
        {
            FbdElement = new FBDReturn(fbd, this);
        }
        public GoReturn(Control.Fbd fbd, GoFbdEditorBase pEditor,FBDReturn pFbdRet)
            : base(pEditor)
        {
            FbdElement = pFbdRet;
        }

        public FBDReturn FBDReturn
        {
            get { return (FBDReturn) FbdElement; }
        }

        public override string Text
        {
            get { return txtLabel.Text; }
            set { txtLabel.Text = "<" + value + ">"; }
        }

        public FBDReturn RelatedFBDReturn
        {
            get { return (FBDReturn) FbdElement; }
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
                            txtLabel.Width + /*GoFBPin.LastPortWidth*/ GoFbdPin.DefPortWidth*2 + LeftMargin + RightMargin);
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
            InitTypeName();
            InitLeftPort();
            Text = "Return";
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
            leftPort.Bounds = new RectangleF(Left, Top, PinMinHeight, Height);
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
            UpdateAppearance();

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
            GoReturn clone = new GoReturn(FbdElement.ContainerFbd, GoFbdEditor);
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