using System;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Components
{
    public class TFBVisualizer : Control
    {
        public bool FAutoSize = false;
        public PouBase FB;
        public Point[] FBPoints = new Point[13];
        public int FDivScale = 1;
        public string FFBName = null;
        public int FMulScale = 1;
        public bool FShowTypes = false;
        public int InterSpace = 0;
        public int NeckDepth = 0;
        public int NeckHeight = 0;
        public int PinLength = 0;
        public int PinTitleHeight = 0;
        public int StartSpace = 0;
        private VariableManager variableManager;

        public TFBVisualizer(VariableManager manager)
        {
            VariableManager = manager;
            FB = BlockDepository.Instance["UnKnown"] ;//new PouBase("UnKnown", PouType.FunctionBlock,);
            AutoSize = true;
//            FunctionBlockDepository = null;
            FBName = "";
            InitColors();
            ComputeSize();
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public BlockDepository BlockDepository
        {
            get
            {
                if (VariableManager == null)
                    return null;
                return BlockDepository;
            }
        }

        public new bool AutoSize
        {
            get { return FAutoSize; }
            set { SetAutoSize(value); }
        }

        public FunctionBlockDepository FunctionBlockDepository
        {
            get { return BlockDepository.FunctionBlockDepository; }
            set { SetFunctionBlockDepository(value); }
        }

        public string FBName
        {
            get { return FFBName; }
            set { SetFBName(value); }
        }

        public bool ShowTypes
        {
            get { return FShowTypes; }
            set { FShowTypes = value; }
        }

        public int MulScale
        {
            get { return FMulScale; }
        }

        public int DivScale
        {
            get { return FDivScale; }
        }

        private Color CurrentPenColor
        {
            set
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        normalPen = new Pen(value);
                        break;

                    case TDrawMode.Highlight:
                        highlightPen = new Pen(value);
                        break;

                    case TDrawMode.Outline:
                        outlinePen = new Pen(value);
                        break;

                    case TDrawMode.Active:
                        activePen = new Pen(value);
                        break;
                }
            }
        }

        #region New Fields

        private Brush activeBrush = SystemBrushes.ActiveCaptionText;
        private Font activeFont = new Font("test", 8);
        private Pen activePen = SystemPens.ActiveCaptionText;
//		private string hint =  null;
//		private bool ShouldComputeSize = true;

        private TDrawMode currentDrawMode = TDrawMode.Normal;
        private int FCurrentIndex;

        public int FXOffset = 0;
        public int FYOffset = 0;
        private Brush highlightBrush = SystemBrushes.HighlightText;
        private Font highlightFont = new Font("test", 8);
        private Pen highlightPen = SystemPens.HighlightText;
        private Graphics localGraphics = null;
        private Brush normalBrush = SystemBrushes.WindowText;
        private Font normalFont = new Font("test", 8);
        private Pen normalPen = SystemPens.WindowText;
        private Brush outlineBrush = SystemBrushes.HighlightText;
        private Font outlineFont = new Font("test", 8);
        private Pen outlinePen = SystemPens.HighlightText;

        #endregion

        #region New Properties

        public int XOffset
        {
            get { return FXOffset; }
        }

        public int YOffset
        {
            get { return FYOffset; }
        }

        public Pen currentPen
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalPen;
                    case TDrawMode.Highlight:
                        return highlightPen;
                    case TDrawMode.Outline:
                        return outlinePen;
                    case TDrawMode.Active:
                        return activePen;
                    default:
                        return null;
                }
            }
        }

        public Font currentFont
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalFont;
                    case TDrawMode.Highlight:
                        return highlightFont;
                    case TDrawMode.Outline:
                        return outlineFont;
                    case TDrawMode.Active:
                        return activeFont;
                    default:
                        return null;
                }
            }
        }

        public Brush currentBrush
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalBrush;
                    case TDrawMode.Highlight:
                        return highlightBrush;
                    case TDrawMode.Outline:
                        return outlineBrush;
                    case TDrawMode.Active:
                        return activeBrush;
                    default:
                        return null;
                }
            }
        }

        public int CurrentIndex
        {
            get { return FCurrentIndex; }
            set { FCurrentIndex = value; }
        }

        public Graphics graphics
        {
            get
            {
                if (localGraphics == null)
                    localGraphics = CreateGraphics();
                return localGraphics;
            }
            set { localGraphics = value; }
        }

        #endregion

        private void InitColors()
        {
            normalFont = new Font(Font.Name, 10, Font.Style);
            highlightFont = normalFont;
            outlineFont = highlightFont;
            activeFont = highlightFont;
        }

        public void ComputeSize()
        {
            if (graphics == null)
                return;
            int i;
            int FBInputCount;
            int FBOutputCount;
            int MaxInputWidth;
            int MaxOutputWidth;
            if (FB.EnableInputIndex == -1)
            {
                FBInputCount = FB.InputCount + 1;
            }
            else
            {
                FBInputCount = FB.InputCount;
            }
            if (FB.EnableOutputIndex == -1)
            {
                FBOutputCount = FB.OutputCount + 1;
            }
            else
            {
                FBOutputCount = FB.OutputCount;
            }
            NeckHeight = (int) (TextHeight("A", new Font(currentFont.Name, 10, FontStyle.Bold))*5/4);
            NeckDepth = NeckHeight*2/3;
            PinLength = NeckDepth;
            PinTitleHeight = (int) TextHeight("A", new Font(currentFont.Name, 8, FontStyle.Regular));
            StartSpace = PinTitleHeight*3/4;
            MaxInputWidth = 0;
            for (i = 0; i <= FB.InputCount - 1; i ++)
            {
                if (FShowTypes)
                {
                    if (MaxInputWidth < TextWidth(FB.getInputPinName(i) + ": " + FB.getInputPinType(i)
                                                  , new Font(currentFont.Name, 8, FontStyle.Regular)))
                    {
                        MaxInputWidth = (int) TextWidth(FB.getInputPinName(i) + ": " + FB.getInputPinType(i),
                                                        new Font(currentFont.Name, 8, FontStyle.Regular));
                    }
                    else
                    {
                    }
                }
                else
                {
                    if (MaxInputWidth <
                        TextWidth(FB.getInputPinName(i), new Font(currentFont.Name, 8, FontStyle.Regular)))
                    {
                        MaxInputWidth =
                            (int) TextWidth(FB.getInputPinName(i), new Font(currentFont.Name, 8, FontStyle.Regular));
                    }
                }
            }
            MaxInputWidth += (int) TextWidth("   ", new Font(currentFont.Name, 8, FontStyle.Regular));
            MaxOutputWidth = 0;
            for (i = 0; i <= FB.OutputCount - 1; i ++)
            {
                if (FShowTypes)
                {
                    if (MaxOutputWidth <
                        TextWidth(FB.getOutputPinName(i) + ": " + FB.getOutputPinType(i),
                                  new Font(currentFont.Name, 8, FontStyle.Regular)))
                    {
                        MaxOutputWidth = (int) TextWidth(FB.getOutputPinName(i) + ": " + FB.getOutputPinType(i),
                                                         new Font(currentFont.Name, 8, FontStyle.Regular));
                    }
                    else
                    {
                    }
                }
                else
                {
                    if (MaxOutputWidth <
                        TextWidth(FB.getOutputPinName(i), new Font(currentFont.Name, 8, FontStyle.Regular)))
                    {
                        MaxOutputWidth =
                            (int) TextWidth(FB.getOutputPinName(i), new Font(currentFont.Name, 8, FontStyle.Regular));
                    }
                }
            }
            MaxOutputWidth += (int) TextWidth("   ", new Font(currentFont.Name, 8, FontStyle.Regular));
            if (AutoSize)
            {
                InterSpace = PinTitleHeight;
                int ClientSizeHeight = StartSpace*4 + NeckHeight + PinTitleHeight +
                                       (PinTitleHeight + InterSpace)*(Math.Max(FBInputCount, FBOutputCount) - 1);
                int ClientSizeWidth =
                    (int)
                    (Math.Max(MaxInputWidth + MaxOutputWidth,
                              NeckDepth*2 +
                              TextWidth(FB.Name + "      ", new Font(currentFont.Name, 10, FontStyle.Bold))) +
                     PinLength*2);

                ClientSize = new Size(ClientSizeWidth, ClientSizeHeight);
            }
            else
            {
                if (ClientSize.Height < StartSpace*4 + NeckHeight + PinTitleHeight*Math.Max(FBInputCount, FBOutputCount))
                {
                    int ClientSizeHeight = StartSpace*4 + NeckHeight +
                                           PinTitleHeight*Math.Max(FBInputCount, FBOutputCount);
                    ClientSize = new Size(ClientSize.Width, ClientSizeHeight);
                }
                if (Math.Max(FBInputCount, FBOutputCount) == 1)
                {
                    InterSpace = ClientSize.Height - (StartSpace*4 + NeckHeight + PinTitleHeight);
                }
                else
                {
                    InterSpace = (ClientSize.Height - (StartSpace*4 + NeckHeight + PinTitleHeight))/
                                 (Math.Max(FBInputCount, FBOutputCount) - 1) - PinTitleHeight;
                }
                if (ClientSize.Width < Math.Max(MaxInputWidth + MaxOutputWidth, NeckDepth*2 +
                                                                                TextWidth(FB.Name + "  ",
                                                                                          new Font(currentFont.Name, 10,
                                                                                                   FontStyle.Bold))) +
                                       PinLength*2)
                {
//                    int ClientSizeWidth  =	(int) (Math.Max(MaxInputWidth + MaxOutputWidth, NeckDepth * 2 + 
//											TextWidth(FB.Name + "  " , new Font(currentFont.Name , 10 ,FontStyle.Bold))) + PinLength * 2);
                    ClientSize = new Size(ClientSize.Width, ClientSize.Height);
                }
            }

            FBPoints[0].X = PinLength;
            FBPoints[0].Y = 0;

            FBPoints[1].X = PinLength;
            FBPoints[1].Y = 0;

            FBPoints[2].X = FBPoints[1].X + ClientSize.Width - PinLength*2;
            FBPoints[2].Y = FBPoints[1].Y;
            FBPoints[3].X = FBPoints[2].X;
            FBPoints[3].Y = FBPoints[2].Y + StartSpace*2 + PinTitleHeight;
            FBPoints[4].X = FBPoints[3].X - NeckDepth;
            FBPoints[4].Y = FBPoints[3].Y;
            FBPoints[5].X = FBPoints[4].X;
            FBPoints[5].Y = FBPoints[4].Y + NeckHeight;
            FBPoints[6].X = FBPoints[3].X;
            FBPoints[6].Y = FBPoints[5].Y;
            FBPoints[7].X = FBPoints[2].X;
            FBPoints[7].Y = FBPoints[1].Y + ClientSize.Height - 1;
            FBPoints[8].X = FBPoints[1].X;
            FBPoints[8].Y = FBPoints[7].Y;
            FBPoints[9].X = FBPoints[1].X;
            FBPoints[9].Y = FBPoints[5].Y;
            FBPoints[10].X = FBPoints[1].X + NeckDepth;
            FBPoints[10].Y = FBPoints[5].Y;
            FBPoints[11].X = FBPoints[10].X;
            FBPoints[11].Y = FBPoints[3].Y;
            FBPoints[12].X = FBPoints[1].X;
            FBPoints[12].Y = FBPoints[3].Y;
        }

        public int getPinPosition(int Index)
        {
            int result;
            if (Index == 0)
            {
                result = (FBPoints[1].Y + FBPoints[12].Y)/2;
            }
            else
            {
                result = FBPoints[6].Y + StartSpace + (PinTitleHeight + InterSpace)*Index -
                         (PinTitleHeight + InterSpace)/2;
            }
            return result;
        }

        public void Draw()
        {
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            graphics = e.Graphics;

            ComputeSize();
            int i;
            int tmpY;
            graphics.FillPolygon(new SolidBrush(Color.White), FBPoints);
            graphics.DrawPolygon(new Pen(ForeColor, 1), FBPoints);

            CurrentPenColor = Color.Purple;

            DrawText(new Font(currentFont.Name, 10, FontStyle.Bold),
                     (int)
                     ((FBPoints[1].X + FBPoints[2].X -
                       TextWidth(FB.Name, new Font(currentFont.Name, 10, FontStyle.Bold)))/2),
                     (int)
                     (FBPoints[11].Y +
                      (NeckHeight - TextHeight(FB.Name, new Font(currentFont.Name, 10, FontStyle.Bold)))/2),
                     FB.Name);
            CurrentPenColor = Color.Black;
            tmpY = FBPoints[1].Y + StartSpace;
            if (FB.EnableInputIndex == -1)
            {
                DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                         (int) (FBPoints[1].X + TextWidth("  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                         tmpY, "EI");
            }
            else
            {
                if (FShowTypes)
                {
                    DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                             (int) (FBPoints[1].X + TextWidth("  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                             tmpY,
                             FB.getInputPinName(FB.EnableInputIndex) + ": " + FB.getInputPinType(FB.EnableInputIndex));
                }
                else
                {
                    DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                             (int) (FBPoints[1].X + TextWidth("  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                             tmpY,
                             FB.getInputPinName(FB.EnableInputIndex));
                }
            }
            if (FB.EnableOutputIndex == -1)
            {
                DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                         (int) (FBPoints[2].X - TextWidth("EO  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                         tmpY,
                         "EO");
            }
            else
            {
                if (FShowTypes)
                {
                    DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                             (int)
                             (FBPoints[2].X -
                              TextWidth(FB.getOutputPinName(FB.EnableOutputIndex) + "  ",
                                        new Font(currentFont.Name, 8, FontStyle.Regular))),
                             tmpY,
                             FB.getOutputPinName(FB.EnableOutputIndex) + ": " +
                             FB.getOutputPinType(FB.EnableOutputIndex));
                }
                else
                {
                    DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                             (int)
                             (FBPoints[2].X -
                              TextWidth(FB.getOutputPinName(FB.EnableOutputIndex) + "  ",
                                        new Font(currentFont.Name, 8, FontStyle.Regular))),
                             tmpY,
                             FB.getOutputPinName(FB.EnableOutputIndex));
                }
            }
            graphics.DrawLine(currentPen, FBPoints[1].X, getPinPosition(0), 0, getPinPosition(0));
            graphics.DrawLine(currentPen, FBPoints[2].X, getPinPosition(0), FBPoints[2].X + PinLength, getPinPosition(0));

            tmpY = getPinPosition(1);
            for (i = 0; i <= FB.InputCount - 1; i ++)
            {
                if (i != FB.EnableInputIndex)
                {
                    CurrentPenColor = Color.Green;
                    graphics.DrawLine(currentPen, FBPoints[9].X, tmpY, FBPoints[9].X - PinLength, tmpY);
                    if (FShowTypes)
                    {
                        DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                                 (int)
                                 (FBPoints[9].X + TextWidth("  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                                 tmpY - PinTitleHeight/2,
                                 FB.getInputPinName(i) + ": " + FB.getInputPinType(i));
                    }
                    else
                    {
                        DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                                 (int)
                                 (FBPoints[9].X + TextWidth("  ", new Font(currentFont.Name, 8, FontStyle.Regular))),
                                 tmpY - PinTitleHeight/2, FB.getInputPinName(i));
                    }
                    tmpY += PinTitleHeight + InterSpace;
                }
            }
            tmpY = getPinPosition(1);
            for (i = 0; i <= FB.OutputCount - 1; i ++)
            {
                if (i != FB.EnableOutputIndex)
                {
                    // Font.Color := clBlue;
                    CurrentPenColor = Color.Blue;

                    //                    MoveTo(FBPoints[6].X, tmpY);
                    //                    LineTo(FBPoints[6].X + PinLength, tmpY);
                    graphics.DrawLine(currentPen, FBPoints[6].X, tmpY, FBPoints[6].X + PinLength, tmpY);

                    if (FShowTypes)
                    {
                        DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                                 (int)
                                 (FBPoints[6].X -
                                  TextWidth(FB.getOutputPinName(i) + ": " + FB.getOutputPinType(i) + "  ",
                                            new Font(currentFont.Name, 8, FontStyle.Regular))),
                                 (int) (tmpY - TextHeight("A", new Font(currentFont.Name, 8, FontStyle.Regular))/2),
                                 FB.getOutputPinName(i) + ": " + FB.getOutputPinType(i));
                    }
                    else
                    {
                        DrawText(new Font(currentFont.Name, 8, FontStyle.Regular),
                                 (int)
                                 (FBPoints[6].X -
                                  TextWidth(FB.getOutputPinName(i) + "  ",
                                            new Font(currentFont.Name, 8, FontStyle.Regular))),
                                 (int) (tmpY - TextHeight("A", new Font(currentFont.Name, 8, FontStyle.Regular))/2),
                                 FB.getOutputPinName(i));
                    }
                    tmpY += PinTitleHeight + InterSpace;
                }
            }
        }

        public void SetFunctionBlockDepository(FunctionBlockDepository Value)
        {
            if (Value == null)
                return;

            if ((FunctionBlockDepository == null) || (FunctionBlockDepository[FBName] == null))
            {
                FBName = "";
            }
            else
            {
                FB = FunctionBlockDepository[FBName];
            }
        }

        public void SetFBName(string Value)
        {
            if (FunctionBlockDepository != null)
            {
                if ((Value != "") && (FunctionBlockDepository[Value] != null))
                {
                    FFBName = Value;
                    if ((FB.FileName == "") && (FB.Name == ""))
                    {
                        FB = null;
                    }
                    FB = FunctionBlockDepository[FBName];
                }
                else
                {
                    FB = BlockDepository.Instance["UnKnown"]; //new PouBase("UnKnown", PouType.FunctionBlock);
                    //FB.Name = "Unknown";
                }
                ComputeSize();
                Refresh();
            }
        }

        public void SetAutoSize(bool Value)
        {
            FAutoSize = Value;
            Refresh();
        }


        public float TextWidth(string str, Font font)
        {
            return TextSize(str, font).Width;
        }

        public float TextWidth(string str)
        {
            return TextWidth(str, currentFont);
        }


        public float TextHeight(string str, Font font)
        {
            return TextSize(str, font).Height;
        }

        public float TextHeight(string str)
        {
            return TextHeight(str, currentFont);
        }

        public SizeF TextSize(string str, Font font)
        {
            Font newFont = new Font(font.Name, (font.Size*MulScale)/DivScale, font.Style);
            try
            {
                return graphics.MeasureString(str, newFont);
            }

            catch
            {
                localGraphics = null;
                return graphics.MeasureString(str, newFont);
            }
        }

        public SizeF TextSize(string str)
        {
            return TextSize(str, currentFont);
        }


        public void DrawText(int x, int y, string str)
        {
            float tmpFontSize = currentFont.Size;
            DrawText(tmpFontSize, x, y, str);
        }

        public void DrawText(float fontSize, int x, int y, string str)
        {
            DrawText(fontSize, currentPen.Color, x, y, str);
        }

        public void DrawText(Color aFontColor, int x, int y, string str)
        {
            DrawText(currentFont.Size, aFontColor, x, y, str);
        }

        public void DrawText(float FontSize, Color aFontColor, int x, int y, string str)
        {
            x -= XOffset;
            y -= YOffset;
            Font tmpFont = new Font(currentFont.Name, (FontSize*MulScale)/DivScale, currentFont.Style);
            graphics.DrawString(str, tmpFont, currentPen.Brush, (x*MulScale)/DivScale, (y*MulScale)/DivScale);
        }

        public void DrawText(Font font, int x, int y, string str)
        {
            x -= XOffset;
            y -= YOffset;
            Font tmpFont = new Font(font.Name, (font.Size*MulScale)/DivScale, font.Style);
            //			Pen tmpPen   = new Pen(aFontColor);
            graphics.DrawString(str, tmpFont, currentPen.Brush, (x*MulScale)/DivScale, (y*MulScale)/DivScale);
        }
    }
}