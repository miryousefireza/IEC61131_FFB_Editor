using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.Ladder
{
    [Serializable]
    public abstract class LDFunction_FunctionBlockBase : LadderElement, IBlockInstance
    {
        #region Constructors

        protected LDFunction_FunctionBlockBase(Ladder pParentLadder) : base(pParentLadder)
        {
            inputs = new List<LDPin>();
            inputs = new List<LDPin>();
            outputs = new List<LDPin>();
            EIIndex = -1;
            EOIndex = -1;
            Clear();
            if (pParentLadder != null)
                LocalId = pParentLadder.getNewID();
        }

        #endregion

        #region Fields

        private readonly List<LDPin> inputs = null;

        private readonly List<LDPin> outputs = null;

        private int eIIndex = 0;

        private int eOIndex = 0;

        private float inputsActualMaxWidth = 0;

        private float inputsWidth = 0;

        private float outputBindWidth = 0;

        private float outputsHeight = 0;

        private float outputsWidth = 0;

        protected float InputPinStartY
        {
            get
            {
                return
                    frameRect.Top + BlockHeadHeight + Editor.BeforeZoomTextHeight(InstanceName + ' ') +
                    Editor.currentPen.Width + Editor.SmallSpace;
                //Editor.BeforeZoomTextHeight(Variable + '-') + Editor.currentPen.Width + Editor.SmallSpace;
            }
        }

        protected PouBase pou;

        protected string pouType = "UNKNOWN";

        #endregion

        #region Properties

        [Browsable(false)]
        public List<LDPin> Inputs
        {
            get { return inputs; }
        }

        [Browsable(false)]
        public List<LDPin> Outputs
        {
            get { return outputs; }
        }

        internal int EOIndex
        {
            get { return eOIndex; }
            set { setEOIndex(value); }
        }

        internal int EIIndex
        {
            get { return eIIndex; }
            set { setEIIndex(value); }
        }

        [Browsable(false)]
        public float PinHeight
        {
            get
            {
                if (Editor != null)
                    return Editor.BeforeZoomTextHeight("SampleText") + Editor.SmallSpace/2;
                else
                    return 0; // Editor.SmallSpace / 2;
            }
        }

        [Browsable(true)]
        [Versioning.Logical]
        [Versioning.Graphical]
        [Versioning.Variable]
        public string InstanceName
        {
            get { return instanceName; }
            set { SetInstanceName(value, true); }
        }

        public void SetInstanceName(string value, bool addVarsToParent)
        {
            if (value == instanceName)
                return;

            if (this is LDFunctionBlock)
            {
                var ldFB = this as LDFunctionBlock;
                VariableBase v = ldFB.RelatedFBInstance;

                if (!NameIsValid(value) && Editor != null)
                {
                    MessageBox.Show("Invalid or duplicate name provided!");
                    return;
                }

                if (v != null)
                    v.Name = value;
                else if (PouBase != null && addVarsToParent)
                {
                    ParentLadder.BodyLD.AddFbToVariableManager(value, PouBase, this);
                }
            }
            instanceName = value;
        }

        private bool NameIsValid(string newName)
        {
            return NameValidityChecker.IsValidStructurally(newName, StructureType.Pou)
                   && !NameValidityChecker.IsDuplicate(newName, ParentLadder.FunctionBasesNames);
        }

        private RectangleF frameRect;
        private string instanceName;

        [Browsable(false)]
        public RectangleF FrameRect
        {
            get
            {
                //RectangleF r = new Rectangle();
                //r.X = FrameFrameRect.Left;
                //r.Y = FramePoints[0].Y;
                //r.Height = FramePoints[6].Y - FramePoints[0].Y;
                //r.Width = FramePoints[6].X - FrameFrameRect.Left;
                //return r;
                return frameRect;
            }
        }

        [Browsable(false)]
        public PouBase PouBase
        {
            get
            {
                if (string.IsNullOrEmpty(PouType))
                    return null;
                if (PouType.ToLower() == "UnLKnown".ToLower())
                {
                    return this is LDFunction
                               ? BlockDepository.Instance.FunctionDepository[PouType]
                               : BlockDepository.Instance.FunctionBlockDepository[PouType];
                }
                return BlockDepository.Instance[PouType];
            }
        }

        [Browsable(false)]
        public abstract string PouType { get; set; }

        /*
        public override string Variable
        {
//            get
//            {
//                if (base.Variable.Trim() == "")
//                    return InstanceName;
//                return base.variable;
//            }
//            set { SetVariable(value, value); }
        }

        public void SetVariable(string value, string instanceName)
        {
            SetVariable(value, instanceName, false);
        }

        public void SetVariable(string value, string instanceName, bool isCopied)
        {
//            if (value == "")
//            {
//                base.Variable = value;
//                return;
//            }
            SetInstanceName(instanceName, !isCopied); // ke8609014
//            base.Variable = value;
        }
        */


        [Browsable(false)]
        public override string Name
        {
            get
            {
                return base.Name; /*InstanceName*/                
            }
            set { base.Name = value; }
        }

        [Browsable(false)]
        public virtual int InputCount
        {
            get { return Inputs.Count; }
            set { }
        }

        [Browsable(false)]
        public int OutputCount
        {
            get { return Outputs.Count; }
        }

        [Browsable(false)]
        public float InputsActualMaxWidth
        {
            get { return inputsActualMaxWidth; }
            set { inputsActualMaxWidth = value; }
        }

        [Browsable(false)]
        public float OutputBindWidth
        {
            get { return outputBindWidth; }
            set { outputBindWidth = value; }
        }

        [Browsable(false)]
        public float InputsHeight { get; set; }

        [Browsable(false)]
        public float InputsFormalMaxWidth
        {
            get { return inputsWidth; }
            set { inputsWidth = value; }
        }

        [Browsable(false)]
        public float OutputsHeight
        {
            get { return outputsHeight; }
            set { outputsHeight = value; }
        }

        [Browsable(false)]
        public float OutputsWidth
        {
            get { return outputsWidth; }
            set { outputsWidth = value; }
        }

        [Browsable(false)]
        public List<LDPin> Pins
        {
            get
            {
                List<LDPin> res = new List<LDPin>();
                res.AddRange(inputs.ToArray());
                res.AddRange(outputs.ToArray());
                return res;
            }
        }

        #endregion

        #region Methods

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            List<SearchedProjectItem> result = new List<SearchedProjectItem>();
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if (devClass == null || devClass.Equals("") || SearchUtil.isEmpty(devClass))
                {
                    if (ProjectSearcher.isMatch(InstanceName, txt) && ProjectSearcher.isMatch(PouType, type))
                        result.Add(new SearchedLDElementItem(this, relatedNode));
                }
            }
            return result;
        }

        public override bool IsMatch(string tag, string type, string deviceOrClassName)
        {
            return ProjectSearcher.isMatch(InstanceName, tag) && ProjectSearcher.isMatch(PouType, type);
        }

        internal void setEIIndex(int Value)
        {
            eIIndex = Value;
        }

        internal void setEOIndex(int Value)
        {
            eOIndex = Value;
        }

        internal PointF InstanceNamePosition
        {
            get
            {
                PointF res = new PointF();
                res.X = frameRect.Left + (frameRect.Width - InstanceNameWidth)/2;
                res.Y = frameRect.Top + BlockHeadHeight;
                return res;
            }
        }

        internal float InstanceNameWidth
        {
            get { return Editor.BeforeZoomTextWidth(InstanceName + '-'); }
        }

        internal float BlockTypeNameWidth
        {
            get { return Editor.BeforeZoomTextWidth(PouType + '-'); }
        }

        internal PointF BlockNamePosition
        {
            get
            {
                PointF res = new PointF();
                res.X = frameRect.Left + ((frameRect.Width - BlockTypeNameWidth)/2);
                res.Y = frameRect.Top + BlockHeadHeight;
                return res;
            }
        }

        [Browsable(false)]
        public int BlockHeadHeight
        {
            get { return (int) (Editor.BeforeZoomTextHeight("ENI") + Editor.SmallSpace + Editor.currentPen.Width); }
        }

        public void getFramePoints()
        {
            frameRect.X = ClientRectangle.Left + inputsActualMaxWidth + 2*Editor.SmallSpace +
                          LadderBaseTypes.ShadePixels;
            frameRect.Y = Top;
//                (int)
//                (ClientRectangle.Top - Editor.BeforeZoomTextHeight("ENI") / 2 - Editor.SmallSpace / 2 -
//                 Editor.currentPen.Width + LadderBaseTypes.ShadePixels);
            frameRect.Height = Height;
            //(BlockHeadHeight + Editor.BeforeZoomTextHeight(Variable + '-') + Editor.currentPen.Width +
            //                  Editor.SmallSpace + Math.Max(inputsHeight, outputsHeight));
            frameRect.Width = Width - 4*Editor.SmallSpace - outputBindWidth - inputsActualMaxWidth;
        }

        public override Rectangle InnerRect
        {
            get
            {
                return new Rectangle((int) FrameRect.X ,
                                     (int) FrameRect.Y,
                                     (int) FrameRect.Width ,
                                     (int) FrameRect.Height);
            }
        }

        protected override void setTop(int value)
        {
            top = (Editor == null)
                      ? value
                      : (int) (value - Editor.BeforeZoomTextHeight("ENI")/2 - Editor.SmallSpace/2 -
                               Editor.currentPen.Width + LadderBaseTypes.ShadePixels - 3);
        }

        public override int VerticalMidPoint
        {
            get
            {
                if (Father != null)
                    return Father.VerticalMidPoint;

                return (int) (top + Editor.currentPen.Width - LadderBaseTypes.ShadePixels + 3);
            }
        }

        public override SFCLDElement HitTest(int x, int y)
        {
            int space = ParentLadder.SmallSpace;
            return ((x >= FrameRect.Left - space) && (x < FrameRect.Right + space) && (y >= Top) && (y < Bottom))
                       ? this
                       : null;
        }


        public override void Draw()
        {
            /*  
                           Instance Name
                       -----------------------   
   FInputBindWidth  /                          \
              ----- |ENI                    ENO |----
                    |                           |
                    |         POUName           |
                    |                           |
                ----|IN1                    OUT1|----
                    |                           |
                ----|IN2                    OUT2|----
                    |                           |
                ----|IN3                    OUT3|----
                    |                           |
                ----|IN4                    OUT4|----
                     \                         /
                       -----------------------   */
            var drawMode = DrawMode;
            if (drawMode == TDrawMode.Normal && IsCurrent)
                drawMode = TDrawMode.Active;

            // Draw shade
            getFramePoints();

            Brush BgrBrush;
            Editor.SetDrawMode(Father.DrawMode);
            if ((drawMode == TDrawMode.Outline) || (drawMode == TDrawMode.Highlight) || (drawMode == TDrawMode.Error) ||
                (drawMode == TDrawMode.HighLightError))
                BgrBrush = (SolidBrush) Editor.currentBrush.Clone();
            else
                BgrBrush = new SolidBrush(LadderEditor.LadderBackGroundColor);

            //Draw left powerline background
            var clientRectangle = new Rectangle(Left, VerticalMidPoint - ParentLadder.SmallSpace/2,
                                                (int) (FrameRect.Left - Left),
                                                Editor.SmallSpace);
            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);

            //Draw right powerline background
            clientRectangle = new Rectangle((int) (FrameRect.Right),
                                            VerticalMidPoint - ParentLadder.SmallSpace/2,
                                            (int) (Right - FrameRect.Right + 2),
                                            Editor.SmallSpace);
            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);
            Editor.SetDrawMode(drawMode);

            Editor.DrawLine(Left, VerticalMidPoint, (int) (FrameRect.Left - 1), VerticalMidPoint);

            var rect = new Rectangle((int) FrameRect.Left, (int) FrameRect.Top,
                                     (int) (FrameRect.Right - FrameRect.Left), (int) (FrameRect.Bottom - FrameRect.Top));

            Editor.DrawRoundRectangle(Editor.Roundness, true, rect);

            DrawInputOutputs(rect);

            Draw_Debugging(frameRect.Location);
            // //draw right powerline
            Editor.DrawLine(rect.Right, VerticalMidPoint, Right, VerticalMidPoint);

            // ------------------------ write texts -----------------------------
            //write variable
            if (this is LDFunctionBlock)
                Editor.DrawText(
                    (int) InstanceNamePosition.X,
                    (int) (FrameRect.Top - Editor.BeforeZoomTextHeight(InstanceName) - Editor.currentPen.Width),
                    InstanceName);

            //write name
            LadderEditor.DrawText((int) BlockNamePosition.X, (int) BlockNamePosition.Y, PouType, FontStyle.Bold);
        }

        private LDPin FindPin(string pinName, List<LDPin> from)
        {
            foreach (LDPin pin in from)
            {
                if (pin.Name.Equals(pinName))
                    return pin;
            }
            return null;
        }

        private void DrawInputOutputs(Rectangle rect)
        {
            LDPin eniPin = null;
            LDPin enoPin = null;
            LDPin enPin = null;
            bool removed = false;
            if (this is LDFunctionBlock)
            {
                eniPin = FindPin("ENI", Inputs) ?? FindPin("EI", Inputs);
                enoPin = FindPin("ENO", Outputs) ?? FindPin("EO", Outputs);
                enPin = FindPin("EN", Inputs);
                removed |= Inputs.Remove(eniPin);
                removed |= Inputs.Remove(enPin);
                removed |= Outputs.Remove(enoPin);
            }

            //draw Input lines
            DrawInputLines(rect);

            // //draw Output lines
            DrawOutputLines(rect);
            //ACanvas.Brush.Color = this.Editor.NormalTextBackColor;

            // //write 'ENI'
            DrawInputFormalText((int) (FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2.0), "ENI");

            // //write 'ENO'
            DrawOutputFormalText((int) (FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2.0), "ENO");
            // //write Inputs
            float pinNo = 0;
            foreach (LDPin inputPin in Inputs)
            {
                DrawInputPin((int) (InputPinStartY + PinHeight*pinNo), inputPin);
                pinNo++;
            }
            // //write Outputs
            DrawOutPutTexts(InputPinStartY);

            //draw left powerline
            Editor.DrawLine(Left, VerticalMidPoint, rect.Left, VerticalMidPoint);
            if (this is LDFunctionBlock && removed)
            {
                if (enPin != null)
                    Inputs.Insert(0, enPin);
                if (eniPin != null)
                    Inputs.Insert(0, eniPin);
                if (enoPin != null)
                    Outputs.Insert(0, enoPin);
            }
        }

        public string PinHint(int x, int y)
        {
            string hint = Hint;
            if (HitTest(x,y) == null)
                return null;

            float pinsTop = InputPinStartY - 5;
            int inputsRight = InnerRect.Left + InnerRect.Width/2;
            int outputsLeft = InnerRect.Right - InnerRect.Width/3;
            if(y < pinsTop)
            {
                //ENI
                if(y<InnerRect.Top + 1.5*PinHeight && x<inputsRight)
                    hint = getPinByName("ENI") != null? getPinByName("ENI").getHint():null;
                //ENO
                if(y<InnerRect.Top + 1.5*PinHeight && x>outputsLeft)
                    hint = getPinByName("ENO") != null ? getPinByName("ENO").getHint() : null;
            }
            else if (y < frameRect.Bottom - PinHeight)
            {
                //if input
                if(x<=FrameRect.Left + frameRect.Width /2)
                {
                    for (int i = 1; i < InputCount;i++ )
                    {
                        float pinTop = pinsTop + PinHeight*(i-1);
                        if (y > pinTop && y < pinTop + PinHeight)
                            hint = Inputs[i].getHint();
                    }
                }
                else//output
                {
                    for (int i = 1; i < OutputCount; i++)
                    {
                        float pinTop = pinsTop + PinHeight * (i - 1);
                        if (y > pinTop && y < pinTop + PinHeight)
                            hint = Outputs[i].getHint();
                    }
                }
            }
            return hint;
        }

        //Input
        internal LDPin getInput(int Index)
        {
            return Inputs[Index];
        }

        internal LDPin getInputByName(string PinName)
        {
            foreach (LDPin inParam in Inputs)
                if (inParam.Name.ToUpper() == PinName.ToUpper())
                    return inParam;
            return null;
        }

        internal LDPin getOutputByName(string PinName)
        {
            foreach (LDPin outParam in Outputs)
                if (outParam.Name.ToUpper() == PinName.ToUpper())
                    return outParam;
            return null;
        }

        internal LDPin getPinByName(string PinName)
        {
            LDPin pin = getInputByName(PinName);
            if (pin == null)
                pin = getOutputByName(PinName);
            return pin;
        }

        private void DrawInputLines(RectangleF rect)
        {
            float InputLineY = InputPinStartY;
            foreach (LDPin inputPin in Inputs)
            {
                Editor.DrawLine((int) (rect.Left - Editor.SmallSpace),
                                (int)
                                (InputLineY + Editor.BeforeZoomTextHeight(inputPin.Name, Editor.currentFont.Size - 2)/2),
                                (int) (rect.Left),
                                (int)
                                (InputLineY + Editor.BeforeZoomTextHeight(inputPin.Name, Editor.currentFont.Size - 2)/2));

                InputLineY += PinHeight;
            }
        }

        private void DrawInputPin(float top, LDPin inputPin)
        {
            DrawInputFormalText(top, inputPin.Name);

            // Drawing ConnectedTo Parameter Text
            DrawInputActualText(top, inputPin.ConnectedTo);
            //Drawing Input Pin Value
            if (!string.IsNullOrEmpty(inputPin.ConnectedTo) && Editor.showValues &&
                !(inputPin.IsConstant))
            {
                LadderEditor.DrawText(Editor.currentFont.Size - 2, Constants.ValueColor, Left + Editor.SmallSpace, top,
                                      "( " + inputPin.Tag + " )");
            }
        }

        private void DrawOutputFormalText(float textY, string pText)
        {
            float FontSize = Editor.currentFont.Size - 2;
            DrawPinText(FrameRect.Right - Editor.BeforeZoomTextWidth(pText, FontSize) -
                        Editor.currentPen.Width - Editor.SmallSpace/4,
                        textY,
                        pText);
        }

        private void DrawPinText(float X, float textY, string pText)
        {
            DrawPinText(X, textY, pText, Editor.currentPen.Color);
        }

        private void DrawPinText(float X, float textY, string pText, Color pColor)
        {
            float FontSize = Editor.currentFont.Size - 2;
            LadderEditor.DrawText(FontSize,
                                  pColor,
                                  X,
                                  textY, pText);
        }

        private void DrawInputFormalText(float textY, string pText)
        {
            DrawPinText(FrameRect.Left + Editor.currentPen.Width + Editor.SmallSpace/4,
                        textY, pText);
        }

        private void DrawInputActualText(float textY, string pText)
        {
            float w = Editor.BeforeZoomTextWidth(pText, Editor.currentFont.Size - 2);
            DrawPinText(Left + Editor.SmallSpace + InputsActualMaxWidth - w,
                        textY, pText);
        }

        private void DrawInputValueText(float textY, string pText)
        {
            //Editor.DrawText(Editor.currentFont.Size - 2, Constants.ValueColor, Left + Editor.SmallSpace, top,
            //                "( " + inputPin.Value + " )");
            DrawPinText(Left + Editor.SmallSpace,
                        textY, "( " + pText + " )", Constants.ValueColor);
        }

        private void DrawOutputActualText(float textY, string pText)
        {
            float FontSize = Editor.currentFont.Size - 2;
            DrawPinText(
                frameRect.Right + (int) (Editor.SmallSpace*2.2)/2
                /* Left + Width - Editor.BeforeZoomTextWidth(pText, FontSize) -
                            Editor.SmallSpace / 2*/
                ,
                textY, pText);
        }

        private void DrawOutputValueText(float textY, string pText)
        {
            float FontSize = Editor.currentFont.Size - 2;
            DrawPinText(Left + Width - Editor.BeforeZoomTextWidth(pText, FontSize) -
                        Editor.SmallSpace/2,
                        textY + Editor.BeforeZoomTextWidth(pText, FontSize), "( " + pText + " )",
                        Constants.ValueColor);
        }

        //Output
        private void DrawOutPutTexts(float tmpy)
        {
            float FontSize = Editor.currentFont.Size - 2;
            for (int i = 0; i <= Outputs.Count - 1; i++)
            {
                if (i != EOIndex)
                {
                    int textHeight = LadderEditor.BeforeZoomTextHeight(Outputs[i].Name);
                    DrawOutputFormalText(tmpy, Outputs[i].Name);
                    DrawOutputActualText(tmpy, Outputs[i].ConnectedTo);
                    if ((Outputs[i].ConnectedTo != "") && Editor.showValues)
                    {
                        DrawOutputValueText(tmpy + textHeight, "( " + Outputs[i].Tag + " )");
                    }
                    tmpy += PinHeight; //ke 851101 textHeight + Editor.SmallSpace/2;
                }
            }
            return;
        }

        private void DrawOutputLines(RectangleF drawPolygunRec)
        {
            float outputLineY = InputPinStartY;
            for (int i = 0; i <= Outputs.Count - 1; i++)
            {
                if (i != EOIndex)
                {
                    Editor.DrawLine(
                        (int) (drawPolygunRec.Right + Editor.SmallSpace),
                        (int)
                        (outputLineY + Editor.BeforeZoomTextHeight(Outputs[i].Name, Editor.currentFont.Size - 2)/2),
                        (int) (drawPolygunRec.Right),
                        (int)
                        (outputLineY + Editor.BeforeZoomTextHeight(Outputs[i].Name, Editor.currentFont.Size - 2)/2));
                    outputLineY += PinHeight;
                }
            }
        }

        internal void AddInput(LDPin Value)
        {
            inputs.Add(Value);
        }

        internal void AddOutput(LDPin Value)
        {
            outputs.Add(Value);
        }

        internal LDPin AddInput(string PinName,string PinType)
        {
            var inParam = new LDPin(ParamDirection.Input, PinName, "", PinType);
            Inputs.Add(inParam);
            return inParam;
        }

        internal LDPin AddOutput(string pinName,string pinType)
        {
            var outParam = new LDPin(ParamDirection.OutPut, pinName, "", pinType) {Name = pinName};
            outputs.Add(outParam);
            return outParam;
        }

        internal override void Clear()
        {
            Inputs.Clear();
            Outputs.Clear();
            base.Clear();
        }

        private void ComputeMaxInputWidth()
        {
            InputsFormalMaxWidth = 0;
            InputsActualMaxWidth = 0;
            InputsHeight = 0;
            foreach (LDPin param in Inputs)
            {
                InputsHeight += (int) PinHeight;
                //ke 851101 (Editor.BeforeZoomTextHeight(getInput(Index).Name , Editor.currentFont.Size - 2) + this.Editor.SmallSpace/2);
                InputsFormalMaxWidth =
                    (int)
                    Math.Max(InputsFormalMaxWidth,
                             Editor.BeforeZoomTextWidth(param.Name, Editor.currentFont.Size - 2));
                InputsActualMaxWidth =
                    (int)
                    Math.Max(InputsActualMaxWidth,
                             Editor.BeforeZoomTextWidth(param.ConnectedTo, Editor.currentFont.Size - 2));
            }
        }

        public override void ComputeSize()
        {
            OutputsHeight = 0;
            OutputsWidth = 0;
            OutputBindWidth = 0;
            Width = 0;
            Height = 0;

            if (Editor == null)
                return;
            ComputeMaxInputWidth();

            OutputsWidth =
                (int) Math.Max(OutputsWidth, Editor.BeforeZoomTextWidth(PouType, Editor.currentFont.Size - 2));
            if (outputs.Count > 0)
                OutputBindWidth =
                    (int)
                    Math.Max(OutputBindWidth,
                             Editor.BeforeZoomTextWidth(Outputs[0].ConnectedTo, Editor.currentFont.Size - 2));
            Width = (int) (InputsFormalMaxWidth + OutputsWidth + 2*Editor.SmallSpace);
            Width =
                (int)
                Math.Max(Width, Editor.BeforeZoomTextWidth(PouType) + 3*Editor.SmallSpace + 2*Editor.currentPen.Width);
            Width = (int) Math.Max(Width, Editor.BeforeZoomTextWidth(InstanceName) + Editor.SmallSpace);
            Width =
                (int)
                Math.Max(Width, Editor.BeforeZoomTextWidth("EI EO", Editor.currentFont.Size - 2) + 2*Editor.SmallSpace);
            Width =
                (int) (Width + InputsActualMaxWidth + OutputBindWidth + 4*Editor.SmallSpace + 2*Editor.currentPen.Width);
            Width -= 12;

            //Calculate height
            OutputsHeight += (int) PinHeight;
            Height = (int) (Math.Max(InputsHeight, OutputsHeight) + LadderBaseTypes.ShadePixels);
            Height =
                (int)
                (Height + Editor.BeforeZoomTextHeight(InstanceName) + Editor.BeforeZoomTextHeight(PouType) +
                 4*Editor.currentPen.Width + LadderBaseTypes.ShadePixels);
            Height = (int) (Height + Editor.BeforeZoomTextHeight("ENI") + Editor.BeforeZoomTextHeight(PouType));
        }

        internal BlockHitTestResult BlockHitTest(int x, int y)
        {
            var Res = new BlockHitTestResult();
            int space = ParentLadder.SmallSpace;
            if (y >= InputPinStartY && y <= FrameRect.Bottom)
            {
                if (x < FrameRect.Left - space  + FrameRect.Width/2)
                {
                    if ((EIIndex == -1) && (InputCount > 0))
                    {
                        Res.HTType = BlockHitTestType.Input;
                        //			Res.HTPos = (y - (this.Top + this.Height+this - Math.Max(InputsHeight, OutputsHeight) - Editor.SmallSpace * 5 / 2 - 2 - LadderBaseTypes.ShadePixels)) * Multiplicity / InputsHeight;
                        Res.HTPos = (int) ((y - InputPinStartY)/PinHeight);
                        //(int)((y - (InputPinStartY + Editor.SmallSpace / 2)) * Multiplicity / InputsHeight);
                        if (Res.HTPos >= InputCount)
                        {
                            Res.HTPos = InputCount - 1;
                        }
                    }
                    else
                    {
                        if ((EIIndex >= 0) && (InputCount > 1))
                        {
                            Res.HTType = BlockHitTestType.Input;
                            Res.HTPos = (int) ((y -
                                                (Top + Height - Math.Max(InputsHeight, OutputsHeight) -
                                                 Editor.SmallSpace*5/2 -
                                                 2 - LadderBaseTypes.ShadePixels))*(InputCount - 1)/InputsHeight);
                            if (Res.HTPos >= EIIndex)
                            {
                                Res.HTPos = Res.HTPos + 1;
                            }
                            if (Res.HTPos >= InputCount)
                            {
                                Res.HTType = BlockHitTestType.Body;
                            }
                        }
                        else
                        {
                            Res.HTType = BlockHitTestType.Body;
                        }
                    }
                }
                else
                {
                    if ((EOIndex == -1) && (OutputCount > 0))
                    {
                        Res.HTType = BlockHitTestType.Output;
                        //	Res.HTPos = (y - (this.Top + this.Height - Math.Max(InputsHeight, OutputsHeight) - Editor.SmallSpace * 5 / 2 - 2 - LadderBaseTypes.ShadePixels)) * OutputCount / OutputsHeight;
                        Res.HTPos = (int) (((y - InputPinStartY) - ((y - InputPinStartY)%PinHeight))/PinHeight);
                        //                            (int)((y - (InputPinStartY + Editor.SmallSpace / 2)) * Multiplicity / InputsHeight);
                        if (Res.HTPos >= OutputCount)
                        {
                            Res.HTPos = OutputCount - 1;
                        }
                    }
                    else
                    {
                        if ((EOIndex >= 0) && (OutputCount > 1))
                        {
                            Res.HTType = BlockHitTestType.Output;
                            Res.HTPos = (int) ((y -
                                                (Top + Height - Math.Max(InputsHeight, OutputsHeight) -
                                                 Editor.SmallSpace*5/2 -
                                                 2 - LadderBaseTypes.ShadePixels))*(OutputCount - 1)/OutputsHeight);
                            if (Res.HTPos >= EOIndex)
                            {
                                Res.HTPos = Res.HTPos + 1;
                            }
                            if (Res.HTPos >= OutputCount)
                            {
                                Res.HTType = BlockHitTestType.Body;
                            }
                        }
                        else
                        {
                            Res.HTType = BlockHitTestType.Body;
                        }
                    }
                }
            }
            else
            {
                Res.HTType = BlockHitTestType.Body;
            }
            BlockHitTestResult result = Res;
            return result;
        }

        public override void AttachTo(SFCLDElement parent, List<int> newlyAddedIDs, List<string> newlyAddedNames)
        {
            base.AttachTo(parent, newlyAddedIDs, newlyAddedNames);
            string instName = (((Ladder) parent).FunctionBasesNames.Contains(InstanceName))
                                  ? GetNewInstanceName(((Ladder) parent))
                                  : InstanceName;
            //to add related variables to parentLadder
            SetInstanceName(instName, true);
            if (newlyAddedNames != null)
                newlyAddedNames.Add(Name.ToLowerInvariant());
        }

        private string GetNewInstanceName(Ladder newParent)
        {
            string strPrefix = InstanceName;
            strPrefix = Regex.Replace(strPrefix, @"[0-9]", "");
            int w = 1;
            while (newParent.FunctionBasesNames.Contains(strPrefix + w))
                w++;
            return strPrefix + w;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            var fb = ACopy as LDFunction_FunctionBlockBase;
            if (fb != null)
            {
                if (fb.InstanceName == null)
                {
                    string instName = (ParentLadder.FunctionBasesNames.Contains(InstanceName))
                                          ? GetNewInstanceName(ParentLadder)
                                          : InstanceName;
                    fb.SetInstanceName(instName, false);
                }
                fb.PouType = PouType;
                if (ACopy is LDFunction_FunctionBlockBase)
                {
                    fb.inputs.Clear();
                    foreach (var InParameter in Inputs)
                    {
                        var input = InParameter.DoCreateCopy();
                        fb.Inputs.Add(input);
                        input.ConnectedTo = InParameter.ConnectedTo;
                    }
                    fb.Outputs.Clear();
                    foreach (var ladderBlockParameter in Outputs)
                    {
                        var output = ladderBlockParameter.DoCreateOutputCopy();
                        fb.Outputs.Add(output);
                    }
                }
            }
        }

        internal void AddInputPin(LDPin InPin)
        {
            Inputs.Add(InPin);
        }

        internal void AddOutputPin(LDPin outPin)
        {
            Outputs.Add(outPin);
        }

        public override void ApplyRenameVariable(string oldVarName, string NewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
            foreach (LDPin pin in Pins)
                if (pin.Name.ToLower().Trim() == oldVarName.ToLower().Trim())
                    pin.Name = NewVarName;
            ComputeSize();
            if (ParentLadder.Editor != null)
                ParentLadder.Editor.Refresh();
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
            LDPin pin = getPinByName(varName);
            if (pin == null)
                return;
            if (pin.ParamDirection == ParamDirection.Input)
                Inputs.Remove(pin);
            else
                Outputs.Remove(pin);
            if (ParentLadder.Editor != null)
                ((LadderEditor) ParentLadder.Editor).RefreshLadder(this, true);
            ComputeSize();
            //ApplyRemovePin(pin);
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
            VariableBase v = PouBase.VariableManager.FindVariable(varName);
            if (v == null)
                return;

            if (v.VarClass == VariableClass.Input)
                AddInput(varName, v.TypeName);
            else
                AddOutput(varName, v.TypeName);
            ComputeSize();
            if (ParentLadder.Editor != null)
                ((LadderEditor) ParentLadder.Editor).RefreshLadder(this, true);
            //            ApplyAddPin(newPin);
        }

        internal void AddInputPin(string pinName,string pinType)
        {
            var AElement = new LDPin(ParamDirection.Input,pinName,"",pinType);
            AddInput(AElement);            
        }

        #endregion

        #region IBlockInstance Members
        InstanceVariableManager IBlockInstance.InstanceVariableManager
        {
            get
            {
                if (this is LDFunctionBlock)
                {
                    var ldFB = this as LDFunctionBlock;
                    return ldFB.RelatedFBInstance != null ? ldFB.RelatedFBInstance.InstanceVariableManager : null;                    
                }
                return null;
            }
        }
 

        public string PouName
        {
            get { return pou != null ? pou.DisplayName : name; }
        }

        #endregion
    }
}
