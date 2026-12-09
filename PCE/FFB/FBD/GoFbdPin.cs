#region Using directives

using System;
using System.ComponentModel;
using System.Drawing;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

#endregion

namespace DXS.PCE.FFB.FBD
{
    public enum Direction
    {
        Left,
        Right
    }

    [Serializable]
    public class GoFbdPin : GoGroup
    {
        #region Fields

        private static Color fontColor = Color.Black;
        private const string fontName = "Arial";
        private const int fontSize = 6;
        private const FontStyle fontStyle = FontStyle.Regular;
        private readonly GoEllipse shpNegate = new GoEllipse();
        private readonly GoRectangle shpTriger = new GoRectangle();
        private GoPort port;
        private Direction portPosition = Direction.Left;
        private FBDPin fbdPin;
        private GoText txtPinName;
        private GoText txtTag;

        #endregion

        #region Properties

        
        public static Color FontColor
        {
            get { return fontColor; }
            set { fontColor = value; }
        }

        public static Font Font
        {
            get {
                var res = Constants.TryGetFont(fontName, fontSize, fontStyle);
                return res;
            }
        }
        
        [Browsable(false)]
        public string Name
        {
            get { return fbdPin.Name; }
        }

        public Direction PortPosition
        {
            get { return portPosition; }
            set { portPosition = value; }
        }

        public GoPort Port
        {
            get { return port; }
        }

        public static float PortWidth
        {
            get
            {
                return DefPortWidth; //portwidth;
            }
        }

        public float TagHeight
        {
            get { return txtTag.Height; }
        }

        [Browsable(false)]
        public FBDPin FbdPin
        {
            get { return fbdPin; }
        }

        public float InternalWidth //this property represents the len that is located inside of the 
        {
            get
            {
                return VariableTextWidth + GoFbdElement.RightMargin;
                //return Width - ExternalWidth;
            }
        }

        public float WidthAddedByTag
        {
            get
            {
                if (txtTag != null && port != null)
                    return Math.Max((int) (txtTag.Width - PortWidth), 0);
                else
                    return 0;
            }
        }

        public float PortTagWidth
        {
            get
            {
                return
                    Math.Max((sbyte) (port.Left + PortWidth), (sbyte) txtTag.Right) -
                    Math.Min((sbyte) port.Left, (sbyte) txtTag.Left);
            }
        }

        public static float DefPortWidth
        {
            get { return 25; }
        }

        public string PinName
        {
            get { return DisplayText; }
        }

        public float VariableTextWidth
        {
            get
            {
                if (txtPinName == null)
                    return 0;
                txtPinName.Text = PinName;
                return txtPinName.Width;
            }
        }

        
        private string PinText
        {
            get
            {
                try
                {
                    if (!(fbdPin.ContainerBlock is FbdFunctionBlock))
                        return fbdPin.Name;
                    if (pinContainer != null && pinContainer.GoFbdEditor != null)
                        switch (pinContainer.GoFbdEditor.Body.IOPinViewableText)
                        {
                            case IOPinViewableText.Default:
                                return fbdPin.Name;
                           // case IOPinViewableText.LogicalAddr:
                           //     if (((FbdFunctionBlock)fbdPin.ContainerBlock).FirstChannel != null)
                           //         return ((FbdFunctionBlock)fbdPin.ContainerBlock).FirstChannel.ChannelAddress;
                           //     break;
                           // case IOPinViewableText.TAG:
                           //     if (((FbdFunctionBlock)fbdPin.ContainerBlock).FirstChannel!=null)
                           //      return ((FbdFunctionBlock)fbdPin.ContainerBlock).FirstChannel.Tag;
                           //     break;
                        }
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return FbdPin.Name;
            }
        }
        private string DisplayText
        {
            get
            {
                string res = PinText.Trim();
                if (res.Length >= DataType.BRAND_NAME.Length && res.Substring(0, DataType.BRAND_NAME.Length) == DataType.BRAND_NAME)
                    res = res.Remove(0, DataType.BRAND_NAME.Length);
                if (res.Length > 2 && res.Substring(0, 2) == "__")
                    res = res.Remove(0, 2);
                //if (res.Length > 10)
                //    res = res.Substring(0, 7) + "...";
                return res;
            }
        }
        public override string GetToolTip(GoView view)
        {
            string res;
            string s = " (" + fbdPin.ActualStorage + ")";
            res = fbdPin.Name + s;
            
            if (!string.IsNullOrEmpty(fbdPin.MonitoringStatusStr))
            {
                res += "\r\n" + fbdPin.MonitoringStatusStr;
            }
            return res;
        }
        #endregion

        #region Constructors

        public GoFbdPin(GoFbdElement pContainer,FBDPin relatedFBDpin)
        {
            fbdPin = relatedFBDpin;
            relatedFBDpin.GoFbdPin = this;
            pinContainer = pContainer;
            if (relatedFBDpin is FbdOutputPin)
                PortPosition = Direction.Right;
            else
                PortPosition = Direction.Left;
            InitComponents();
        }

        private GoFbdElement pinContainer;
        public GoFbdElement PinContainer
        {
            get { return pinContainer; }
        }

        public GoFbdPin(GoFbdElement Container,FBDPin relatedFBDpin, Direction initializeDirection)
        {
            fbdPin = relatedFBDpin;
            pinContainer = Container;
            relatedFBDpin.GoFbdPin = this;
            portPosition = initializeDirection;
//            this.Visible = relatedFBDpin.Visible;
            InitComponents();
        }

        #endregion

        #region Methods

        internal void RefreshPinNameText()
        {
            txtPinName.Text = DisplayText;
            txtPinName.Visible = (Parent != null) && (Name != fbdPin.BlockRefrencePin.Container.TypeName);
        }

        private void InitEdgeTriangle()
        {
            shpTriger.Visible = FbdPin.EdgeStatus != EdgeStatus.None;
            shpTriger.Printable = shpTriger.Visible;
            if (FbdPin.EdgeStatus == EdgeStatus.None)
            {
                ; //				return;
            }
            shpTriger.Width = 3; //5;
            shpTriger.Height = 6; //10;
            if ((PortPosition == Direction.Left &&
                 FbdPin.EdgeStatus == EdgeStatus.Raising) ||
                (PortPosition == Direction.Right &&
                 FbdPin.EdgeStatus == EdgeStatus.Falling))
            {
                shpTriger.Bounds = new Rectangle(0, 0, 6, 3);
                //shpTriger.B = new PointF(3, 3 /*10*/);
                //shpTriger.C = new PointF(0, 6);
            }
            else
            {
                shpTriger.Bounds = new Rectangle(0, 0, 6, 3);
                //shpTriger.B = new PointF(0, 3);
                //shpTriger.C = new PointF(3, 6);
            }
            CalculateEdgeTrianlgePosition();
        }

        private void InitNegateCircle()
        {
            shpNegate.Visible = FbdPin.Negated;
            shpNegate.Printable = shpNegate.Visible;
            if (FbdPin.Negated)
            {
                port.Width += shpNegate.Width;
                //				return;
            }
            //shpNegate.Brush = new SolidBrush(Color.Black);
            shpNegate.Width = 5 /*5*/;
            shpNegate.Height = 5 /*5*/;
        }

        public void RefreshEdgeStatusVitual()
        {
            InitEdgeTriangle();
        }

        public void RefreshNegateStatusVitual()
        {
            InitNegateCircle();
            CalculatePosition();
        }

        private void InitComponents()
        {
            Selectable = true;
            Editable = true;
            Deletable = false;
            Movable = false;

            port = new GoPort();
            port.IsValidSelfNode = true;
            port.UserObject = this;
            port.Height = 2; // ke  3; ;
            port.IsValidTo = portPosition == Direction.Left;
            port.Style = GoPortStyle.Rectangle;
            port.IsValidFrom = !port.IsValidTo;
            if (port.IsValidTo)
            {
                port.EndSegmentLength = 15;
            }
            else
                port.EndSegmentLength = 7;
            txtPinName = new GoText();
            txtPinName.Font = Font;
            txtPinName.Text = DisplayText;

            InitEdgeTriangle();
            InitNegateCircle();
            //LastPortWidth = PortWidth;

            txtTag = new GoText();
            txtTag.Font = Font;
            txtTag.TextColor = FontColor;
            txtTag.AutoResizes = true;
            txtTag.Width = DefPortWidth;
            txtTag.Alignment = MiddleCenter;
            CalculatePosition();

            txtPinName.Selectable = false;
            Movable = false;
            port.Selectable = false;

            Resizable = false;

            txtTag.Font = Font;
            txtTag.TextColor = FontColor;
            txtTag.Selectable = false;
            txtTag.Movable = false;
            txtTag.Text = FbdPin.Tag;
            txtPinName.Visible = true;
            if (FbdPin is FbdOutputPin && Parent != null
                && Parent is GoFunction)
                txtPinName.Visible = Name.ToUpper() != FbdPin.BlockRefrencePin.Container.TypeName;
            shpNegate.Selectable = false;
            AddComponents();
        }

        private void AddComponents()
        {
            if (port != null && !Contains(shpTriger))
                Add(port);
            if (txtPinName != null && !Contains(txtPinName))
                Add(txtPinName);
            if (txtTag != null && !Contains(txtTag))
                Add(txtTag);
            if (shpTriger != null && !Contains(shpTriger))
                Add(shpTriger);
            if (shpNegate != null && !Contains(shpNegate))
                Add(shpNegate);
        }
        private static SolidBrush solidRedBrush = new SolidBrush(Color.Red);
        private static SolidBrush solidBlackBrush = new SolidBrush(Color.Black);

        public void RefreshTag()
        {
            if (txtTag != null)
            {
                txtTag.Text = FbdPin.Tag;
               Color portColor = (txtTag.Text.ToUpper() == "TRUE") ? Color.Red : Color.Black ;
                txtTag.TextColor = portColor;
                var goElem = FbdPin.BlockRefrencePin.Container.GoFbdElement;
                //if (goElem != null && goElem.GoFbdEditor != null)
                //    FbdPin.BlockRefrencePin.Container.GoFbdElement.GoFbdEditor.Update(); 
            }
        }

        public GoText TxtPinName
        {
            get { return txtPinName; }
            set { txtPinName = value; }
        }

        public GoText TxtTag
        {
            get { return txtTag; }
            set { txtTag = value; }
        }

        internal void CalculatePosition()
        {
            //   RemoveComponents();
            PointF oldPos = Location;
            Port.Width = DefPortWidth;
            if (portPosition == Direction.Left)
            {
                port.Position = new PointF(0, 0);

                txtPinName.Position = new PointF( /*port.Bounds.Right*/DefPortWidth + GoFbdElement.LeftMargin + 2, 0);
                txtPinName.Alignment = MiddleLeft;
            }
            else
            {
                txtPinName.Position = new PointF(0, 0);
                port.Position = new PointF( /*txtPinName.Bounds.Right + GoFBDElement.RightMargin*/InternalWidth, 0);
                //port.Position = new PointF(this.Right - GoFBPin.DefPortWidth, 0);

                txtPinName.Alignment = MiddleRight;
            }
            if (txtPinName.Height > port.Height)
                port.Top += (txtPinName.Height - port.Height)/2;
            else
                txtPinName.Top += (port.Height - txtPinName.Height)/2;
            if (portPosition == Direction.Left)
                txtTag.Left = -WidthAddedByTag;
            else
                txtTag.Left = port.Left + 1;
            txtTag.Top = port.Top - txtTag.Height;
            CalculateEdgeTrianlgePosition();
            CalculateNegateCirclePosition();

            Location = oldPos;
            AddComponents();
            HandleExceptionalOccassions();
            
        }

        private void HandleExceptionalOccassions()
        {
            if (txtTag.Width > PortWidth)
            {
                if (PortPosition == Direction.Left)
                {
                    txtPinName.Right = Right;
                    port.Right = txtPinName.Left - GoFbdElement.LeftMargin;
                    txtTag.Right = port.Right;
                    Bounds = new RectangleF(txtTag.Left, Top, txtTag.Width + InternalWidth, Height);
                }
                else
                {
                    txtTag.Left = txtPinName.Right + GoFbdElement.RightMargin;
                    Bounds = new RectangleF(txtPinName.Left, Top, txtTag.Width + InternalWidth, Height);
                }
            }
            else
            {
                txtTag.Width = DefPortWidth;
            }
        }

        private void CalculateEdgeTrianlgePosition()
        {
            if (shpTriger == null)
                return;
            if (PortPosition == Direction.Left)
            {
                shpTriger.Left = port.Right;
                shpTriger.Top = port.Top - (shpTriger.Height - port.Height)/2;
                //		port.Width = port.Width - shpTriger.Width;
            }
            else
            {
                shpTriger.Left = port.Left - shpTriger.Width;
                shpTriger.Top = port.Top - (shpTriger.Height - port.Height)/2;
                //			port.Width = port.Width - shpTriger.Width;
            }
        }

        private void CalculateNegateCirclePosition()
        {
            if (!shpNegate.Visible)
            {
                port.Width = DefPortWidth;
                shpNegate.Left = port.Left;
                shpNegate.Top = port.Top;
                return;
            }

            shpNegate.Top = port.Top - (shpNegate.Height - port.Height)/2;
            port.Width = DefPortWidth - shpNegate.Width;
            if (PortPosition == Direction.Right && shpNegate.Visible)
            {
                shpNegate.Left = port.Left;
                port.Left = shpNegate.Right;
            }
            else //if (this.PortPosition == CardDirection.Left)
            {
                shpNegate.Left = port.Right;
            }
            //			else
            //			{
            //				shpNegate.Left = port.Left ;
            //				shpNegate.Top = port.Top - (shpNegate.Height - port.Height)/2;
            //			}	
        }
        #endregion

        public override bool OnContextClick(GoInputEventArgs evt, GoView view)
        {
            return base.OnContextClick(evt, view);
        }

        public void PreDispose()
        {
            pinContainer=null;
            fbdPin = null;
        }
    }
}