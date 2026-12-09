using System;
using System.ComponentModel;
using System.Drawing;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoLabel : GoNonBlockElement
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

        

        private GoText txtLabel = new GoText();

        public GoLabel(GoFbdEditorBase pEditor, string pCaption) : base(pEditor)
        {
            if (string.IsNullOrEmpty(pCaption))
                pCaption = "Label";
            FbdElement = new FBDLabel(GoFbdEditor.Fbd, this, pCaption);
        }

        [Browsable(false)]
        public override string Text
        {
            get { return txtLabel.Text; }
            set
            {
                txtLabel.Text = value + ":";
                Height = txtLabel.Height + 2;
            }
        }

        [Browsable(false)]
        public FBDLabel RelatedFBDLabel
        {
            get { return (FBDLabel) FbdElement; }
        }

        public bool ShowFrame
        {
            get { return RelatedFBDLabel.ShowFrame; }
            set { fbdFrame.Visible = value; }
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
                            txtLabel.Width + /*GoFBPin.LastPortWidth*/ GoFbdPin.PortWidth*2 + LeftMargin + RightMargin);
        }

        public override void InitComponents()
        {
            //AddPins();
            InitTypeName();
            Text = RelatedFBDLabel.Label;
            base.InitComponents();
            ShowFrame = RelatedFBDLabel.ShowFrame;
        }

        public override void AddComponents()
        {
            base.AddComponents();
            Add(txtLabel);
        }

        public override void CalculatePositions()
        {
            PointF oldPos = Position;
            this.Location = new PointF(0, 0);
            float currentWidth = CalculateWidth();
            float tmpY = TopMargin;

            tmpY = CalculateTypeNamePosition((currentWidth - txtLabel.Width)/2, tmpY);

            CalculateFramePosition(0,
                                   0,
                                   currentWidth,
                                   tmpY);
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
            GoLabel clone = new GoLabel(GoFbdEditor, Label.Text);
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