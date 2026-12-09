using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;
// ReSharper disable RedundantUsingDirective
using DXS.PCE.ProjectExplorer;

// ReSharper restore RedundantUsingDirective

namespace DXS.PCE.FFB.Ladder
{
    public class FunctionBlockTypeConverter : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {

            var fun = (LDFunction_FunctionBlockBase) ((context.Instance is Object[])
                                                                                   ? ((Object[]) context.Instance)[0]
                                                                                   : context.Instance);
            var temp = new ArrayList();
            foreach (PouBase functionblock in BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks)
                if (((functionblock.BlockPouType | BlockPouTypeEnum.Standard1131Pou) == functionblock.BlockPouType) ||
                    (functionblock.BlockPouType | BlockPouTypeEnum.FlexibeFunctionBlock) == functionblock.BlockPouType)
                {
                    if (fun is LDFunctionBlock && functionblock.DisplayName.Equals(fun.ParentBody.BodyName))
                        continue;
                    temp.Add(functionblock.DisplayName);
                }
            return new StandardValuesCollection
                (temp.ToArray());
        }
    }

    [Serializable]
    public class LDFunctionBlock : LDFunction_FunctionBlockBase
    {
        #region Constructors

        public LDFunctionBlock(Ladder ladder, string instanceName) : this(ladder, instanceName, false)
        {
        }

        public LDFunctionBlock(Ladder ladder, string instanceName, bool isCopied)
            : base(ladder)
        {
            Name = ladder.BodyLD.GetNewBlockInstanceName("FunctionBlock");
            SetInstanceName(instanceName, !isCopied);
            Clear();
            ElementType = LadderElementType.FunctionBlock;
        }

        #endregion

        #region Fields

        internal static readonly int NeckAfterSpace = 6;
        internal static readonly int NeckBeforeSpace = 6;
        internal static readonly int NeckBottomMargin = 3;
        internal static readonly int NeckDepth = 20;
        internal static readonly int NeckLeftMargin = 6;
        internal static readonly int NeckRightMargin = 6;
        internal static readonly int NeckTopMargin = 3;
        internal static int NeckHeight = 20;
        //private PointF[] framePoints = new PointF[24];
        private readonly PointF[] SourroundingPoints = new PointF[12];
        //private bool breakPoint = false;
        //private int FEIIndex = 0;
        //private int FEOIndex = 0;
        //private int InputBindWidth = 0;
        //private int InputsHeight = 0;
        //private int InputsWidth = 0;
        //private int OutputBindWidth = 0;
        //private int OutputsHeight = 0;
        //private int OutputsWidth = 0;
        private float headHeight = 20;
        private SizeF neckSize = new SizeF(50, 20);
        private RectangleF polygunRect;

        #endregion

        #region Properties

        [Browsable(true)]
        [TypeConverter(typeof (FunctionBlockTypeConverter))]
        [Versioning.Variable, Versioning.Graphical, Versioning.Logical]
        public override string PouType
        {
            get
            {
                if (pou == null && pouType != "UNKNOWN")
                {
                    pou = BlockDepository.Instance.FunctionBlockDepository[pouType];
                }
                if (pou != null)
                    pouType = pou.DisplayName;
                return pou != null ? pou.DisplayName : pouType;
            }
            set
            {
                if (string.Equals(value, PouType))
                    return;
                SetFBType(value);
                if (Editor != null)
                {
                    Editor.Refresh();
                }
            }
        }

        //public void AddFbToVariableManager(string pInstanceName)
        //{
        //    if (ParentLadder.VariableManager.FBInstances[pInstanceName] != null)
        //        return;
        //    FBInstance fbi;

        //    PouBase POU = BlockDepository.Instance[Variable];

        //    if (this.Variable != null && this.Variable != "")
        //        fbi = new FBInstance(ParentLadder.VariableManager.FBInstances, Variable);
        //    else
        //        return;
        //    fbi.PouName = pInstanceName;
        //    ParentLadder.VariableManager.FBInstances.Add(fbi);
        //    fbi.VarCollection = ParentLadder.VariableManager.FBInstances;
        //}

        [Browsable(false)]
        public SizeF NeckSize
        {
            get { return neckSize; }

            set { neckSize = value; }
        }

        [Browsable(false)]
        public SizeF ZoomedNeckSize
        {
            get
            {
                return
                    new SizeF(neckSize.Width*Editor.MulScale/Editor.DivScale,
                              neckSize.Height*Editor.MulScale/Editor.DivScale);
            }
        }

        [Browsable(false)]
        public float HeadHeight
        {
            get { return headHeight; }

            set { headHeight = value; }
        }

        [Browsable(false)]
        public float ZoomedHeadHeight
        {
            get { return headHeight*Editor.MulScale/Editor.DivScale; }
        }

        [Browsable(false)]
        public PouBase FBType
        {
            get { return BlockDepository.Instance.FunctionBlockDepository[PouType]; }
        }

        [Browsable(false)]
        public float FrameWidth
        {
            get
            {
                return Width - 4*Editor.SmallSpace - OutputBindWidth -
                       InputsActualMaxWidth;
            }
        }

        internal void SetFBType(string AType)
        {
            pouType = AType;
            PouBase pouBase = BlockDepository.Instance.FunctionBlockDepository[AType];
            if (pouBase == null)
            {
                return;
            }
            pou = pouBase;

            SetInstanceName(ParentLadder.BodyLD.GetNewBlockInstanceName(AType), false);
            if (Editor != null)
            {
                ParentLadder.BodyLD.ToBeModified();
            }
            Clear();
            foreach (VariableBase inputVar in pou.InputPins)
            {
                var AElement = new LDPin(ParamDirection.Input,inputVar.Name,"",inputVar.TypeName) ;
                Add(AElement);
            }
            foreach (VariableBase variableBase in pou.OutputPins)
            {
                var AElement = new LDPin(ParamDirection.OutPut, variableBase.Name, "", variableBase.TypeName);
                Add(AElement);
            }
            InstanceName = ((BodyLD)ParentBody).GetNewBlockInstanceName(pou.DisplayName);

            EIIndex = pou.EnableInputIndex;
            EOIndex = pou.EnableOutputIndex;
            if (Editor != null)
            {
                Editor.Modified = true;
                LadderEditor.RefreshLadder(this);
                RefreshGrid();
            }
            if (RelatedFBInstance != null)
            {
                RelatedFBInstance.TypeName = AType;
            }
            if (AType == "UNKNOWN")
            {
                pou = null;
            }
        }
        [Browsable(false)]
        public FBInstance RelatedFBInstance
        {
            get
            {
                FBInstance instance;
                if (string.IsNullOrEmpty(InstanceName))
                    return null;
                instance = (FBInstance) ParentLadder.VariableManager.FBInstances[InstanceName];
                return instance;
            }
        }

        #endregion

        #region Methods

        public override void ComputeSize()
        {
            if (Editor == null)
                return;
            InputsHeight = 0;
            InputsFormalMaxWidth = 0;
            OutputsHeight = 0;
            OutputsWidth = 0;
            InputsActualMaxWidth = 0;
            OutputBindWidth = 0;
            CalculateInputPinPositions();
            InputsActualMaxWidth = (Editor != null)?
                (int) (Math.Max(InputsActualMaxWidth, Editor.BeforeZoomTextWidth("(99)", Editor.currentFont.Size - 2))): InputsFormalMaxWidth;
            CalculateOutputPinPositions();
            OutputBindWidth = (Editor != null) ?
                (int) Math.Max(OutputBindWidth, Editor.BeforeZoomTextWidth("(99)", Editor.currentFont.Size - 2)): InputsActualMaxWidth;

            InputsHeight -= PinHeight;
            OutputsHeight -= PinHeight;
            Height = (int) (Math.Max(InputsHeight, OutputsHeight) + LadderBaseTypes.ShadePixels);
            if (EIIndex >= 0)
            {
                float ExtraEIeight = Editor.BeforeZoomTextHeight("ENI", Editor.currentFont.Size - 2)
                      /* +
                                     ParentLadder.SmallSpace/2*/;
                if (InputsHeight > ExtraEIeight)
                    InputsHeight =
                        (int)
                        (InputsHeight - ExtraEIeight);
            }
            if (EOIndex >= 0)
            {
                float ExtraEOHeight = Editor.BeforeZoomTextHeight("EO", Editor.currentFont.Size - 2)
                      /*+
                                      ParentLadder.SmallSpace/2*/;
                if (OutputsHeight > ExtraEOHeight)
                    OutputsHeight =
                        (int)
                        (OutputsHeight - ExtraEOHeight);
            }
            CalculateWidth();
            Height =
                (int)
                (Height + Editor.BeforeZoomTextHeight(InstanceName + ' ') + Editor.BeforeZoomTextHeight(PouType)
                 + 4*Editor.currentPen.Width + LadderBaseTypes.ShadePixels);
            if ((EIIndex < 0) || (EOIndex < 0))
            {
                Height = (int) (Height + Editor.BeforeZoomTextHeight("ENI") + Editor.BeforeZoomTextHeight(PouType));
            }
            /*
                   Instance Name
			   -1-------------------8-
			 /                         \
			|                           |
			2                           7
			|     FunctionBlockType     |
			3                           6
			|                           |
			 \                         /
			   -4-------------------5-

             * //         /*    Instance Name
   //                 0  --A-----------------Z--  1
   //InputBindWidth  /                         \
   //           ----- |                           |
   //                 B                           W
   //                 |                           |
   //           ----- C                           V
   //                 |                           |
   //                  \SmallSpace      SmallSpace/
   //                 11 -D--E- 10     3  -T--U-  2
   //                           \       /
   //                            |     |
   //                            F     S
   //                            |     |
   //                            G     R
   //                            |     |
   //                           /       \
   //                 8  -I--H-  9     4  -Q--P-  5
   //                  /                         \
   //                 |                           |
   //                 J                           O
   //                 |                           |
   //                 K                           N
   //                 |                           |
   //                  \                         /
   //                 7  --L-----------------M--  6*/


            getFramePoints();
            polygunRect =
                new RectangleF(FrameRect.Left, FrameRect.Top,
                               FrameRect.Right - FrameRect.Left, Height);
            HeadHeight = +Editor.BeforeZoomTextHeight("ENI") /* + ParentLadder.SmallSpace/2*/+ Editor.currentPen.Width;
            /*this.txtTypeName.Position.Y*/
            NeckSize = new SizeF(polygunRect.Width - NeckDepth*2, NeckHeight);
            Height =
                (int)
                ((FrameRect.Bottom - FrameRect.Top + Editor.BeforeZoomTextHeight(InstanceName))
                /* +
                       ParentLadder.SmallSpace/2*/);
        }

        private void CalculateWidth()
        {
            if (Editor != null)
            {
                width = (int)(InputsFormalMaxWidth + OutputsWidth + (int)(3.5 /*2*/* Editor.SmallSpace));
                width =
                    (int)
                    Math.Max(width, Editor.BeforeZoomTextWidth(PouType) + 3 * Editor.SmallSpace + 2 * Editor.currentPen.Width);
                width = (int)Math.Max(width, Editor.BeforeZoomTextWidth(InstanceName) + Editor.SmallSpace);
                if (InputCount > 0 && (EIIndex >= 0) && (EOIndex >= 0))
                {
                    width =
                        (int)
                        Math.Max(width,
                                 Editor.BeforeZoomTextWidth(getInput(EIIndex).Name + ' ' + Outputs[EOIndex].Name +
                                                            2 * Editor.SmallSpace));
                }
                if (InputCount > 0 && (EIIndex >= 0) && (EOIndex < 0))
                {
                    width =
                        (int)
                        Math.Max(width, Editor.BeforeZoomTextWidth(getInput(EIIndex).Name + " EO") + 2 * Editor.SmallSpace);
                }
                if (OutputCount > 0 && (EOIndex >= 0) && (EIIndex < 0))
                {
                    width =
                        (int)
                        Math.Max(width, Editor.BeforeZoomTextWidth("EI " + Outputs[EOIndex].Name + 2 * Editor.SmallSpace));
                }
                if ((EIIndex < 0) && (EOIndex < 0))
                {
                    width = (int)Math.Max(width, Editor.BeforeZoomTextWidth("EI EO") + 2 * Editor.SmallSpace);
                }
                width =
                    (int)(width + InputsActualMaxWidth + OutputBindWidth + 4 * Editor.SmallSpace + 2 * Editor.currentPen.Width);
            }
        }

        private void CalculateOutputPinPositions()
        {
            foreach (LDPin outputPin in Outputs)
            {
                OutputsHeight += (int) PinHeight;
                OutputsWidth = (Editor != null)?
                    (int)
                    (Math.Max(OutputsWidth, Editor.BeforeZoomTextWidth(outputPin.Name, Editor.currentFont.Size - 2))) : OutputsWidth;
                OutputBindWidth =(Editor != null)?
                    (int)
                    (Math.Max(OutputBindWidth,
                    Editor.BeforeZoomTextWidth(outputPin.ConnectedTo, Editor.currentFont.Size - 2))) : OutputBindWidth;
            }
            return;
        }

        private void CalculateInputPinPositions()
        {
            foreach (LDPin fbinput in Inputs)
            {
                InputsHeight += (int) PinHeight;
                //ke851101 (int)(Editor.BeforeZoomTextHeight(fbinput.Name, Editor.currentFont.Size - 2) + ParentLadder.SmallSpace/2);
                InputsFormalMaxWidth = (Editor != null)?
                    (int)
                    (Math.Max(InputsFormalMaxWidth,
                    Editor.BeforeZoomTextWidth(fbinput.Name, Editor.currentFont.Size - 2))) : InputsFormalMaxWidth;
                InputsActualMaxWidth = (Editor != null)?
                    (int)
                    (Math.Max(InputsActualMaxWidth,
                              Editor.BeforeZoomTextWidth(fbinput.ConnectedTo, Editor.currentFont.Size - 2))) : InputsActualMaxWidth;
            }
        }

        public GraphicsPath MakePath()
        {
            var path = new GraphicsPath(FillMode.Winding);
            var r = new RectangleF(Left, Top, Width, Height);
            /*
			   -1-------------------8-
			 /                         \
			|                           |
			2                           7
			|                           |
			3                           6
			|                           |
			 \                         /
			   -4-------------------5-
			*/

            float y1 = r.Y;
            float y2 = y1 + Editor.Roundness.Height;
            float y4 = r.Bottom;
            float y3 = y4 - Editor.Roundness.Height;

            float x2 = r.X;
            float x1 = x2 + Editor.Roundness.Width;
            float x6 = r.Right;
            float x5 = x6 - Editor.Roundness.Width;

            path.AddLine(x1, y1, x5, y1);
            path.AddArc(x5 - Editor.Roundness.Width, y1, Editor.Roundness.Width*2, Editor.Roundness.Height*2, -90, 90);
            path.AddLine(x6, y2, x6, y3);
            path.AddArc(x5 - Editor.Roundness.Width, y3 - Editor.Roundness.Height, Editor.Roundness.Width*2,
                        Editor.Roundness.Height*2, 0, 90);
            path.AddLine(x5, y4, x1, y4);
            path.AddArc(x2, y3 - Editor.Roundness.Height, Editor.Roundness.Width*2, Editor.Roundness.Height*2, 90, 90);
            path.AddLine(x2, y3, x2, y2);
            path.AddArc(x2, y1, Editor.Roundness.Width*2, Editor.Roundness.Height*2, 180, 90);
            path.CloseAllFigures();
            return path;
        }

        /*

        private Brush getBrush(TDrawMode drawMode)
        {
            Brush BgrBrush;
            if ((drawMode == TDrawMode.Outline) || (drawMode == TDrawMode.Highlight) || (drawMode == TDrawMode.Error) ||
                (drawMode == TDrawMode.HighLightError))
                BgrBrush = (SolidBrush) Editor.currentBrush.Clone();
            else
                BgrBrush = new SolidBrush(LadderEditor.LadderBackGroundColor);


            Editor.SetDrawMode(Father.DrawMode);
            if (drawMode == TDrawMode.HighLightError && Father.Selected)
                BgrBrush = (SolidBrush) (Editor.currentBrush.Clone());
            return BgrBrush;
        }

        private void DrawOutputLines(float tmpy)
        {
            for (int i = 0; i <= Outputs.Count - 1; i++)
            {
                if (i != EOIndex)
                {
                    Editor.DrawLine(
                        (int) (polygunRect.Right + Editor.SmallSpace),
                        (int) (tmpy + Editor.BeforeZoomTextHeight(Outputs[i].Name)/2),
                        (int) (polygunRect.Right),
                        (int) (tmpy + Editor.BeforeZoomTextHeight(Outputs[i].Name)/2));
                    tmpy += PinHeight;
                }
            }
            return;
        }

        private void DrawInputLines(float tmpy)
        {
            for (int i = 0; i <= Inputs.Count - 1; i++)
            {
                if (i != EIIndex)
                {
                    Editor.DrawLine((int) (polygunRect.Left - Editor.SmallSpace),
                                    (int) (tmpy + Editor.BeforeZoomTextHeight(getInput(i).Name)/2),
                                    (int) (polygunRect.Left),
                                    (int) (tmpy + Editor.BeforeZoomTextHeight(getInput(i).Name)/2));
                    tmpy += PinHeight;
                    //ke 851101 Editor.BeforeZoomTextHeight(getInput(i).Name) + Editor.SmallSpace / 2;
                }
            }
            return;
        }
        private void DrawENI_ENOText()
        {
            if ((EIIndex >= 0))
            {
                //write 'ENI'
                Editor.DrawText((int) FrameRect.Left + Editor.currentPen.Width + ParentLadder.SmallSpace/2,
                                (int) FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2,
                                getInput(EIIndex).Name);
            }
            else
            {
                Editor.DrawText(FrameRect.Left + Editor.currentPen.Width + ParentLadder.SmallSpace/2,
                                FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2, "ENI");
            }
            if ((EOIndex >= 0))
            {
                //write 'ENO'
                Editor.DrawText(
                    (int) (FrameRect.Right - Editor.BeforeZoomTextWidth(Outputs[EOIndex].Name) -
                           Editor.currentPen.Width - ParentLadder.SmallSpace/2),
                    (int) (FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2),
                    Outputs[EOIndex].Name);
            }
            else
            {
                Editor.DrawText(
                    (int) (FrameRect.Right - Editor.BeforeZoomTextWidth("EO") - Editor.currentPen.Width -
                           ParentLadder.SmallSpace/2),
                    (int) (FrameRect.Top + Editor.currentPen.Width + ParentLadder.SmallSpace/2), "EO");
            }
        }

        private void DrawInputTexts(float tmpy)
        {
            for (int i = 0; i <= Inputs.Count - 1; i++)
            {
                if (i != EIIndex)
                {
                    float th = Editor.BeforeZoomTextHeight(getInput(i).Name);
                    Editor.DrawText((int) (FrameRect.Left + Editor.currentPen.Width + ParentLadder.SmallSpace/2), (int) (tmpy),
                                    getInput(i).Name);
                    Editor.DrawText((int) (Left + ParentLadder.SmallSpace/2), (int) tmpy, getInput(i).ConnectedTo);
                    if ((getInput(i).ConnectedTo != "") && Editor.showValues && !(getInput(i).IsConstant))
                    {
                        LadderEditor.DrawText(Editor.currentFont.Size - 2, Constants.ValueColor,
                                        (int) (Left + Editor.SmallSpace), (int) (tmpy + th),
                                        "( " + getInput(i).Value + " )");
                    }
                    tmpy += PinHeight; //ke851101 th + ParentLadder.SmallSpace/2;
                }
            }
            return;
        }

        private void DrawOutPutTexts(float tmpy)
        {
            for (int i = 0; i <= Outputs.Count - 1; i++)
            {
                if (i != EOIndex)
                {
                    float th = Editor.BeforeZoomTextHeight(Outputs[i].Name);
                    Editor.DrawText((int) (FrameRect.Right - Editor.BeforeZoomTextWidth(Outputs[i].Name) -
                                           Editor.currentPen.Width - ParentLadder.SmallSpace/2),
                                    (int) tmpy, Outputs[i].Name);
                    Editor.DrawText((int) (Left + Width - Editor.BeforeZoomTextWidth(Outputs[i].ConnectedTo) -
                                           Editor.currentPen.Width - ParentLadder.SmallSpace/2),
                                    (int) tmpy, Outputs[i].ConnectedTo);
                    if ((Outputs[i].ConnectedTo != "") && Editor.showValues)
                    {
                        LadderEditor.DrawText(Editor.currentFont.Size - 2,
                                        Constants.ValueColor,
                                        (int) (Left + Width - Editor.BeforeZoomTextWidth(Outputs[i].Value) -
                                               2*Editor.SmallSpace),
                                        (int) (tmpy + th), "( " + Outputs[i].Value + " )");
                    }
                    tmpy += PinHeight; //ke 851101 th + ParentLadder.SmallSpace/2;
                }
            }
            return;
        }
        */

        internal LDPin getInputs(int Index)
        {
            LDPin result = Inputs[Index];
            return result;
        }

        internal bool Add(LDPin Value)
        {
            if (Value.ParamDirection == ParamDirection.Input)
                AddInput(Value);

            else
                AddOutput(Value);

            return true;
        }

        internal void setInputsHeight(int Value)
        {
            InputsHeight = Value;
        }

        // ---------------- TLadder.IDraw -----------------
        internal void setInputsWidth(int Value)
        {
            InputsFormalMaxWidth = Value;
        }

        internal void setOutputsHeight(int Value)
        {
            OutputsHeight = Value;
        }

        internal void setOutputsWidth(int Value)
        {
            OutputsWidth = Value;
        }

        internal void setInputBindWidth(int Value)
        {
            InputsActualMaxWidth = Value;
        }

        internal void setOutputBindWidth(int Value)
        {
            OutputBindWidth = Value;
        }

        protected override LadderElement DoCreateCopy()
        {
            string NewInstanceName = ParentLadder.BodyLD.GetNewBlockInstanceName(PouType);
            var result = new LDFunctionBlock(ParentLadder, NewInstanceName, true);

            return result;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            if (!(ACopy is LDFunctionBlock))
                return;
            var copy = ACopy as LDFunctionBlock;
            copy.InputsHeight = InputsHeight;
            copy.OutputsWidth = OutputsWidth;
            copy.OutputsHeight = OutputsHeight;
            copy.InputsFormalMaxWidth = InputsFormalMaxWidth;
            copy.EOIndex = EOIndex;
            copy.EIIndex = EIIndex;
            copy.SetInstanceName(ParentLadder.BodyLD.GetNewBlockInstanceName(PouType), false);
        }

        //internal override int NoOfBindings(string aVar)
        //{
        //    int result;
        //    int Index;
        //    result = 0;
        //    for (Index = 0; Index <= Multiplicity - 1; Index++)
        //    {
        //        if (getInput(Index).ConnectedTo == aVar)
        //        {
        //            result = result + 1;
        //        }
        //    }
        //    for (Index = 0; Index <= OutputCount - 1; Index++)
        //    {
        //        if (Outputs[Index].ConnectedTo == aVar)
        //        {
        //            result = result + 1;
        //        }
        //    }
        //    return result;
        //}

        internal bool RemoveInput(int Index)
        {
            Inputs.RemoveAt(Index);
            return true;
        }

        internal bool RemoveOutput(int Index)
        {
            Outputs.RemoveAt(Index);
            return true;
        }

        internal int InputIndexByName(string AName)
        {
            int I;
            int result = -1;
            for (I = 0; I <= InputCount - 1; I++)
            {
                if ((getInput(I).Name == AName))
                {
                    result = I;
                    return result;
                }
            }
            return result;
        }

        internal int OutputIndexByName(string AName)
        {
            int I;
            int result = -1;
            for (I = 0; I <= OutputCount - 1; I++)
            {
                if ((Outputs[I].Name == AName))
                {
                    result = I;
                    return result;
                }
            }
            return result;
        }
        
        protected override string getHint()
        {
            string result = base.getHint() + " [" + InstanceName + ':' + PouType + ']';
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
            string S;
            int Idx;
            string ActualName;
            string FormalName;
            string FormalType;
            string ActualType;
            PouBase FB;
            if ((ParentLadder.BodyLD.POUType == DataTypes.PouType.Function))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Function blocks are not allowed in functions.", this);
                result = false;
            }
            PouBase fbprop = BlockDepository.Instance.FunctionBlockDepository[PouType];
            if (fbprop == null || fbprop.DisplayName.ToUpper() == "UNKNOWN")
            {
                Error = true;
                AddError("Unknown FunctionBlock [" + PouType + ']');
                result = false;
            }
            if (InstanceName == "")
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Function block has no name.", this);
                result = false;
            }
            //				aliteralEdit.Text = AnElement.Variable;
            //				aliteralEdit.ExpectedType = "Identifier";
            if (!ParentLadder.LadderCompiler.LiteralIsValid(InstanceName, "Identifier", TKind._identifier))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Invalid name[" + InstanceName + ']', this);
                result = false;
            }
            VariableBase V = RelatedFBInstance;
            if (((V != null) &&
                 (V.getVariableKind() !=
                  TVariableKind.FunctionBlock)))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("Duplicate name binded to function block.", this);
                result = false;
            }
            for (int J = 0; J <= (this).InputCount - 1; J++)
            {
                ActualName = (this).getInput(J).ConnectedTo;
                FormalName = (this).getInput(J).Name;
                FormalType = ParentLadder.LadderCompiler.FunctionBlockDepository[PouType].InputPins[J].TypeName;
                if ((ActualName != ""))
                {
                    if (!((this).getInput(J).IsConstant))
                    {
                        if ((ActualName.IndexOf('.') != -1))
                        {
                            S = ActualName.Substring(0, ActualName.IndexOf('.'));
                            V = RelatedFBInstance;
                            if ((V == null))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Function block instance not found[" + S + "].", this);
                                result = false;
                            }
                            FB = ParentLadder.LadderCompiler.FunctionBlockDepository[PouName];
                            if (FB == null)
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Function block not found[" + PouName + "].", this);
                                result = false;
                            }
                            S =
                                ActualName.Substring(ActualName.IndexOf('.') + 1,
                                                     ActualName.Length - ActualName.IndexOf('.') - 1);
                            if (FB != null)
                            {
                                Idx = FB.OutputIndexByName(S);
                                if ((Idx == -1))
                                {
                                    ParentLadder.LadderCompiler.ErrorAndRaise(
                                        "Function block output not found[" + S + "].", this);
                                    result = false;
                                }
                                ActualType = FB.getOutputPinType(Idx);
                                if (
                                    !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                                           ActualType))
                                {
                                    ParentLadder.LadderCompiler.ErrorAndRaise(
                                        "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                        FormalType + ']', this);
                                    result = false;
                                }
                            }
                        }
                        else
                        {
                            V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(ActualName);
                            if ((V == null))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise("Unknown variable [" + ActualName + ']', this);
                                result = false;
                            }
                            ActualType = V.TypeName;
                            if (
                                !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                                       ActualType))
                            {
                                ParentLadder.LadderCompiler.ErrorAndRaise(
                                    "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                    FormalType + ']', this);
                                result = false;
                            }
                        }
                    }
                    else
                    {
                        //							aliteralEdit.Text = ActualName;
                        //							aliteralEdit.ExpectedType = FormalType;
                        if (!ParentLadder.LadderCompiler.LiteralIsValid(ActualName, FormalType, TKind._expression))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise(
                                "Invalid constant type[" + ActualName + " and " + FormalType + ']', this);
                            result = false;
                        }
                    }
                }
            }
            for (int J = 0; J <= (this).OutputCount - 1; J++)
            {
                ActualName = (this).Outputs[J].ConnectedTo;
                FormalName = (this).Outputs[J].Name;
                FormalType = ParentLadder.LadderCompiler.FunctionBlockDepository[PouType].OutputPins[J].TypeName;
                if ((ActualName != ""))
                {
                    if ((ActualName.IndexOf('.') != -1))
                    {
                        S = ActualName.Substring(0, ActualName.IndexOf('.'));
                        V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(S);
                        if ((V == null))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise("Function block instance not found[" + S + "].",
                                                                      this);
                            result = false;
                        }
                        FB = ParentLadder.LadderCompiler.FunctionBlockDepository[V.TypeName];
                        if (FB == null)
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise("Function block not found[" + V.TypeName + "].",
                                                                      this);
                            result = false;
                        }
                        S =
                            ActualName.Substring(ActualName.IndexOf('.') + 1,
                                                 ActualName.Length - ActualName.IndexOf('.') - 1);
                        Idx = FB.InputIndexByName(S);
                        if ((Idx == -1))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise("Function block output not found[" + S + "].",
                                                                      this);
                            result = false;
                        }
                        ActualType = FB.getInputPinType(Idx);
                        if (
                            !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                                   ActualType))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise(
                                "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                FormalType + ']', this);
                            result = false;
                        }
                    }
                    else
                    {
                        V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(ActualName);
                        if ((V == null))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise("Unknown variable [" + ActualName + ']', this);
                        }
                        ActualType = V.TypeName;
                        FormalType = ParentLadder.LadderCompiler.FunctionBlockDepository[PouType].OutputPins[J].TypeName;
                        if (
                            !TypeManager.Instance.IsTypeCompatible(FormalType,
                                                                   ActualType))
                        {
                            ParentLadder.LadderCompiler.ErrorAndRaise(
                                "Type mismatch [" + ActualName + ": " + ActualType + " and " + FormalName + ": " +
                                FormalType + ']', this);
                        }
                    }
                }
            }
            return result;
        }

        public void SaveFBInOut(XmlDocument doc, XmlElement Father, LDPin pin)
        {
            XmlElement Node = null;

            if ((pin.ParamDirection == ParamDirection.OutPut))
                Node = doc.CreateElement("Output");

            else if ((pin.ParamDirection == ParamDirection.Input))
                Node = doc.CreateElement("Input");

            Node = XmlHandler.AddAttribute(doc, Node, "Name", pin.Name);
            Node = XmlHandler.AddAttribute(doc, Node, "Bind", pin.ConnectedTo);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", pin.TypeName);

            if ((pin.ParamDirection == ParamDirection.Input))
            {
                Node = pin.IsConstant ? XmlHandler.AddAttribute(doc, Node, "IsConstant", "True") : XmlHandler.AddAttribute(doc, Node, "IsConstant", "False");
            }

            Father.AppendChild(Node);
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node;

            Node = doc.CreateElement("FunctionBlock");

            Node = XmlHandler.AddAttribute(doc, Node, "Variable", InstanceName);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", PouType /*element.SubElements[I].Name*/);
            Node = XmlHandler.AddAttribute(doc, Node, "Name", Name);
//                    Node = XmlHandler.AddAttribute(doc, Node, "pouName", fb.PouName);

            Node =
                XmlHandler.AddAttribute(doc, Node, "EnableInputIndex",
                                        EIIndex.ToString());
            Node =
                XmlHandler.AddAttribute(doc, Node, "EnableOutputIndex",
                                        EOIndex.ToString());
            Node = XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            for (int J = 0; J <= InputCount - 1; J++)
            {
                SaveFBInOut(doc, Node, Inputs[J]);
            }
            for (int J = 0; J <= OutputCount - 1; J++)
            {
                SaveFBInOut(doc, Node, Outputs[J]);
            }
            parent.AppendChild(Node);
            return Node;
        }

        public override void CreateInstance(ArrayList HeaderList, ref string code, ref string Header)
        {
            PouBase func =
                BlockDepository.Instance.FunctionBlockDepository[(PouType)];
            //this.VariableManager.FBInstances.Add();
            //if (NetworkTreeView.StaticNums.isCSharp)
            //{
            //    string typeName = PouName;
            //    if (func.UserDefined) typeName += "Class";
            //    result += typeName + " " + (InstanceName + " = new " + typeName + "();\r\n";
            //}
            //else

            //    result += (PouName) + " " + (InstanceName + ";\r\n";

            if (!(HeaderList.Contains(PouType)) && func.UserDefined)
            {
                if (!StaticNums.isCSharp)
                    Header += "#include \"" + PouType + ".h\"\r\n";
                HeaderList.Add(PouType);
            }
        }
        #endregion

        public override string ElemTypeName
        {
            get { return "LDFunctionBlock"; }
        }
    }
}