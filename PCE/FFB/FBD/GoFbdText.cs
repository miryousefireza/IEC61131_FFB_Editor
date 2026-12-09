using System;
using System.ComponentModel;
using System.Drawing;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoCustomizedText : GoText
    {
        private readonly FBDText fbdText;

        public FBDText FbdText
        {
            get { return fbdText; }
        }

        public GoCustomizedText(FBDText fbdText)
        {
            this.fbdText = fbdText;
        }
     
        public override void DoEndEdit(GoView view)
        {
            fbdText.Text = Text;
        //    Editable = false;
        }
    }
    [Serializable]
    public class GoFbdText : GoNonBlockElement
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

        private GoCustomizedText goText ;

        public GoFbdText(GoFbdEditorBase pEditor, string pCaption) : base(pEditor)
        {
            if (string.IsNullOrEmpty(pCaption))
                pCaption = "Text";
            FbdElement = new FBDText(GoFbdEditor.Fbd, this, pCaption);
            goText = new GoCustomizedText(RelatedFBDText) {Multiline = true};
        }

        [Browsable(false)]
        public override string Text
        {
            get { return goText.Text; }
            set
            {
          //      goText.Selectable = true;
                goText.BackgroundColor = Color.LightGray;
                goText.Text = value + ":";
                Height = goText.Height + 2;
            }
        }

        private void OnLostSelection(GoSelection selection)
        {
            RelatedFBDText.Text = goText.Text;
        }
        public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        {
            goText.Editable = true;
            goText.DoBeginEdit(view);
         //   RelatedFBDText.Text = Text;
            
            //goText.OnLostSelection = OnLostSelection;
            //            return base.OnDoubleClick(evt, view);
            return true;
        }

        [Browsable(false)]
        public FBDText RelatedFBDText
        {
            get { return (FBDText)FbdElement; }
        }

        public bool ShowFrame
        {
            get { return RelatedFBDText.ShowFrame; }
            set { fbdFrame.Visible = value; }
        }

        protected virtual float CalculateTypeNamePosition(float x, float y)
        {
            goText.Position = new PointF(x, y);
            return goText.Bounds.Bottom + SpaceAfterTypeName;
        }

        protected virtual void CalculateFramePosition(float left, float top, float width, float height)
        {
            fbdFrame.Bounds = new RectangleF(left, top, width, height);
        }

        protected virtual float CalculateWidth()
        {
            return Math.Max(50,
                            goText.Width + /*GoFBPin.LastPortWidth*/ GoFbdPin.PortWidth*2 + LeftMargin + RightMargin);
        }

        public override void InitComponents()
        {
            //AddPins();
            InitTypeName();
            Text = RelatedFBDText.Text;
            base.InitComponents();
            ShowFrame = RelatedFBDText.ShowFrame;
        }

        public override void AddComponents()
        {
            base.AddComponents();
            Add(goText);
        }

        public override void CalculatePositions()
        {
            var oldPos = Position;
            this.Location = new PointF(0, 0);
            float currentWidth = CalculateWidth();
            float tmpY = TopMargin;

            tmpY = CalculateTypeNamePosition((currentWidth - goText.Width)/2, tmpY);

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
            if (goText == null)
                goText = new GoCustomizedText(RelatedFBDText);
            UpdateAppearance();
            goText.Selectable = false;
            goText.Alignment = MiddleCenter;
            goText.AutoResizes = true;
            Height = goText.Height + 2;
        }

        public override GoObject CopyObject(GoCopyDictionary env)
        {
            if (GoFbdEditor == null)
            {
                GoFbdEditor = GoFbdEditorBase.pasteEditor;
                FbdElement.ContainerFbd = GoFbdEditor.Fbd;
            }
            var clone = new GoFbdText(GoFbdEditor, Label.Text);
            FbdElement.CopyTo(clone);
            env.Add(this, clone);
            return clone;
        }

        public override void PersonalUpdateUI()
        {
            if (goText != null)
            {
                goText.Font = Font;
                goText.TextColor = FontColor;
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