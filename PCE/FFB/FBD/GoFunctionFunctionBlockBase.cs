using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public abstract class GoFunctionFunctionBlockBase : GoFbdElement
    {
        #region Constructors

        protected GoFunctionFunctionBlockBase(GoFbdEditorBase editor)
            : base(editor)
        {
        }

        #endregion

        #region Constants

        public const float MinBlockWidth = 45;

        #endregion

        #region Fields

        private GoFBPinCollection inputViews = new GoFBPinCollection();
        private GoFBPinCollection outputViews = new GoFBPinCollection();
        protected GoText txtTypeName;

        #endregion

        #region Properties

        [Browsable(false)]
        public GoFbdPin ENI
        {
            get { return InputViews["ENI"]; }
        }

        [Browsable(false)]
        public GoFbdPin ENO
        {
            get { return OutputViews["ENO"]; }
        }

        [Browsable(false)]
        internal string TypeName
        {
            get
            {
                if (FbdElement != null)
                    return FBDFunctionFunctionBlockBase.DisplayTypeName; //ke860508 TypeName;
                return "";
            }
        }

        public GoFBPinCollection InputViews
        {
            get { return inputViews; }
            set { inputViews = value; }
        }

        public GoFBPinCollection OutputViews
        {
            get { return outputViews; }
            set { outputViews = value; }
        }

        public FbdFunctionFunctionBlockBase FBDFunctionFunctionBlockBase
        {
            get
            {
                if (FbdElement == null)
                    return null;
                return (FbdFunctionFunctionBlockBase) FbdElement;
            }
        }

        public bool ContainsUnConnectedPins
        {
            get { return FBDFunctionFunctionBlockBase.ContainsUnConnectedPins; }
        }

        #endregion

        #region Methods

        public List<GoFbdPin> Pins
        {
            get
            {
                var res = new List<GoFbdPin>();
                res.AddRange(InputViews);
                res.AddRange(outputViews);
                return res;
            }
        }

        public override List<GoFbdLink> ConnectedLinks
        {
            get
            {
                var connectedLinks = new List<GoFbdLink>();
                foreach (var pin in Pins)
                {
                    foreach (GoLink link in pin.Port.Links)
                    {
                        if (link is GoFbdLink)
                            connectedLinks.Add(link as GoFbdLink);
                    }
                }
                return connectedLinks;
            }
        }

        public float PinSpacing
        {
            get { return FBDFunctionFunctionBlockBase.PinSpacing; }
            set { FBDFunctionFunctionBlockBase.PinSpacing = value; }
        }


        public virtual void RefreshInstanceName()
        {
        }

        public override void ClearTags()
        {
            foreach (var pin in FBDFunctionFunctionBlockBase.InputPins)
            {
                pin.Tag = "";
          //      pin.GoFbdPin.CalculatePosition();
            }
            foreach (var pin in FBDFunctionFunctionBlockBase.OutputPins)
            {
                pin.Tag = "";
            //    pin.GoFbdPin.CalculatePosition();
            }
        }

        public virtual void RefreshTags(VariableManager vm)
        {
            
        }
        internal void UpdatePinTexts()
        {
            foreach (var pin in inputViews)
            {
                UpdatePinText(pin);
            }
            foreach (var pin in OutputViews)
            {
                UpdatePinText(pin);
            }
            CalcPos();
        }

        private void UpdateTags(VariableManagerBase vm)
        {
            try
            {
                if (vm == null)
                    return;

                string val = "";
                foreach (var pin in FBDFunctionFunctionBlockBase.Pins)
                {
                    try
                    {
                        var var = vm.FindVariable(pin.Name) as Variable;
                        if (var == null)
                        {
                            MainManager.WriteError(this.FBDFunctionFunctionBlockBase.BlockTag+ ": Variable " + pin.Name + " does not exist");
                            continue;
                        }
                        
                        val = var.getMonitoringDisplayText(pin.Negated);
                        if (var.Type.SourceDT.BaseType is Struct)
                        {
                            var st = ((Struct)var.Type.SourceDT.BaseType);
                            if (var.MonitoringValueObj == null || !(var.MonitoringValueObj is StructValue))
                                continue;
                            foreach (Variable field in st.Fields)
                                if (field.Name.ToUpper() == "VALUE" && val != null)
                                {
                                    val = var.getFieldDisplayText(var.MonitoringValueObj, field.Name);
                                }
                        }
                        else val = var.getDisplayText(false,pin.Negated);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    if (!string.IsNullOrEmpty(val) && val.Length > 20)
                        val = val.Substring(0, 12) + "...";
                    pin.Tag = val;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void UpdatePinText(GoFbdPin goFbdPin)
        {
            goFbdPin.RefreshPinNameText();
        }

        protected virtual float CalculateTypeNamePosition(float x, float y)
        {
            if (txtTypeName == null)
                return 0;
            if (FbdElement.ShowExecOrder)
            {
                txtExecOrder.Position = new PointF(x, y);
                txtLevel.Position = new PointF(txtExecOrder.Right, y);
            }
            txtTypeName.Position = new PointF(x, y);
            return txtTypeName.Bounds.Bottom + SpaceAfterTypeName;
        }

        protected virtual float CalculateEIVarPosition(float x, float y)
        {
            foreach (var currentVariable in inputViews)
                if (currentVariable.Name.ToUpper() == "ENI")
                {
                    float pinY = y;
                    currentVariable.Position = new PointF(x, pinY);
                    y += Math.Min(currentVariable.Size.Height, PinMinHeight) + SpaceBetweenVariables;
                }
            return y;
        }


        protected float CalculateInVarPosition(float x, float y)
        {
            foreach (var currentVariable in inputViews)
                if (currentVariable.Visible)
                {
                    float pinY = y;
                    //if (currentVariable.Name.ToUpper() == "ENI")
                    //    pinY = -6;
                    currentVariable.Position = new PointF(x, pinY);
                    //if (currentVariable.Name.ToUpper() != "ENI")
                    float pinHeight = Math.Min(currentVariable.Size.Height, PinMinHeight) + SpaceBetweenVariables;
                    y += PinSpacing*pinHeight;
                }
            return y;
        }

        protected virtual float CalculateOutVarPosition(float x, float y)
        {
            foreach (GoFbdPin currentVariable in outputViews)
                if (currentVariable.Visible)
                {
                    float pinY = y;
                    //if (currentVariable.Name.ToUpper() == "ENO")
                    //    pinY = 5;
                    float width = (currentVariable).InternalWidth;
                    currentVariable.Position = new PointF(x - width, pinY);
                    float pinHeight = Math.Min(currentVariable.Size.Height, PinMinHeight) + SpaceBetweenVariables;
                    y += pinHeight*FBDFunctionFunctionBlockBase.PinSpacing;
                }
            return y;
        }

        protected virtual void CalculateFramePosition(float left, float top, float width, float height)
        {
            if (fbdFrame != null)
                fbdFrame.Bounds = new RectangleF(left, top, width, height);
        }

        protected virtual float CalculateBlockBodyWidth() //including pin len(doesnt include Tag len)
        {
            float typeNameWidth = 0;


            if (txtTypeName != null)
            {
                if (txtTypeName.Width < MinBlockWidth)
                {
                    txtTypeName.AutoResizes = false;
                    txtTypeName.Width = MinBlockWidth;
                }
                else
                    txtTypeName.AutoResizes = true;
                typeNameWidth = txtTypeName.Width;
            }

            float res = Math.Max(CalculateFuncBodyMaxInputLength() + 5 + CalculateFuncBodyMaxOutputLength(),
                                 typeNameWidth + LeftMargin + RightMargin);
            return res; // Math.Max(MinBlockWidth, res);// doesnt work
        }

        protected virtual float CalculateBlockWidth()
        {
            return CalculateBlockBodyWidth() + GoFbdPin.DefPortWidth*2;
        }

        public override void InitComponents()
        {
            InitTypeName();
            InitInputs();
            InitOutputs();
            base.InitComponents();
            CalcPos();
            UpdateAppearance();
        }

        protected override void RemoveComponents()
        {
            base.RemoveComponents();
            Remove(txtTypeName);
            foreach (GoFbdPin currentVariable in inputViews)
                Remove(currentVariable);
            foreach (GoFbdPin currentVariable in outputViews)
                Remove(currentVariable);
        }

        public override void AddComponents()
        {
            var p = new PointF(Location.X, Location.Y);
            var fp = new PointF();
            if (FbdElement != null)
                fp = new PointF(FbdElement.Location.X, FbdElement.Location.Y);
            base.AddComponents();
            txtExecOrder.Text = FBDFunctionFunctionBlockBase.ExecutionOrderId.ToString();
            txtExecOrder.Visible = FBDFunctionFunctionBlockBase.ShowExecOrder;
            
            txtLevel.Text = FBDFunctionFunctionBlockBase.Level.ToString();
            txtLevel.Visible = FBDFunctionFunctionBlockBase.ShowExecOrder;

            if (FBDFunctionFunctionBlockBase.ShowExecOrder)
            {
                Add(txtExecOrder);
         //       Add(txtLevel);
            }
            Add(txtTypeName);

            //Add(shpBreakPoint);
            foreach (GoFbdPin currentVariable in inputViews)
                Add(currentVariable);
            foreach (GoFbdPin currentVariable in outputViews)
                Add(currentVariable);
            Location = p;
            if (FbdElement != null)
                FbdElement.Location = fp;

        }

        public void CalcPos()
        {
            CalculatePositions();
        }

        public override void CalculatePositions()
        {
            if (txtTypeName == null)
                return;
            //     RemoveComponents();
            var oldPos = new PointF(Location.X, Location.Y);
            var controlOldPos = new PointF(FbdElement.Location.X, FbdElement.Location.Y);
            float currentWidth = CalculateBlockBodyWidth();
            float currentBlockBodyWidth = CalculateBlockBodyWidth();

            const float InputTagOffset = 0;

            float inPinWidth = 0;
            if (inputViews.Count > 0)
                inPinWidth = GoFbdPin.DefPortWidth;
            float outVarX = InputTagOffset + inPinWidth + currentBlockBodyWidth;


            float typeNameWidth = 0;

            float tmpY = CalculateEIVarPosition(InputTagOffset, -6);

            if (txtTypeName != null)
                typeNameWidth = txtTypeName.Width;

            tmpY =
                CalculateTypeNamePosition(InputTagOffset + inPinWidth + (currentWidth - typeNameWidth)/2, tmpY);

            tmpY = Math.Max(CalculateInVarPosition(InputTagOffset, tmpY),
                            CalculateOutVarPosition(outVarX, tmpY));


            AdjustPins();
            CalculateFramePosition(InputTagOffset + inPinWidth,
                                   -TopMargin,
                                   currentWidth,
                                   tmpY + TopMargin + BottomMargin);
            if (shpBreakPoint != null && fbdFrame != null)
                shpBreakPoint.Position = new PointF(fbdFrame.Left + 4, fbdFrame.Top + 4);
            if (poligunIsCurrent != null && fbdFrame != null)
                poligunIsCurrent.Position = new PointF(fbdFrame.Left + 14, fbdFrame.Top /*+ 4*/);
            if (txtExecOrder != null && FbdFrame != null)
                txtExecOrder.Location = new PointF(FbdFrame.Left + 3, FbdFrame.Bottom - txtExecOrder.Height - 3 );
       //     if (txtLevel != null && FbdFrame != null)
         //       txtLevel.Location = new PointF(FbdFrame.Left + 13, FbdFrame.Top + 3);
            Location = oldPos;
            FbdElement.Location = controlOldPos;
            //    AddComponents();
        }

        private void AdjustPins()
        {
            foreach (GoFbdPin currentVar in inputViews)
            {
                currentVar.CalculatePosition();
                currentVar.Left = MaxInPortTagWidth() - currentVar.PortTagWidth;
            }
        }


        internal float MaxInPortTagWidth()
        {
            float res = 0;
            foreach (GoFbdPin pin in inputViews)
                res = Math.Max(res, pin.PortTagWidth);
            return res;
        }

        public override void CreateFrame()
        {
            fbdFrame = new FunctionFrame();
        }


        protected virtual void InitTypeName()
        {
            if (txtTypeName == null)
                txtTypeName = new GoText();
            UpdateAppearance();
            txtTypeName.Text = TypeName;
            txtTypeName.Selectable = false;
            txtTypeName.Alignment = MiddleCenter;
            txtTypeName.AutoResizes = true;
            ApplyMinTypeNameWidth();
        }

        protected virtual void InitDeviceName()
        {
        }

        public void SetEIEnabled(bool EIEnabled)
        {
            ENI.Visible = EIEnabled;
        }

        public void SetEOEnabled(bool EOEnabled)
        {
            ENO.Visible = EOEnabled;
        }

        protected virtual void InitInputs()
        {
            inputViews.Clear();

            var eni = FBDFunctionFunctionBlockBase.getPinByName("ENI") as FbdInputPin;
            if (eni != null)
            {
                var currentVar = new GoFbdPin(this, eni, Direction.Left);
                currentVar.FbdPin.GoFbdPin = currentVar;
                inputViews.Add(currentVar);
            }
            foreach (FbdInputPin input in FBDFunctionFunctionBlockBase.InputPins)
                if (input.Name.ToUpper() != "ENI")
                {
                    var currentVar = new GoFbdPin(this, input, Direction.Left);
                    currentVar.FbdPin.GoFbdPin = currentVar;
                    inputViews.Add(currentVar);
                }
        }

        public virtual void UpdateInputs() // this method updates input pins when inputcount is being changed
        {
            if (inputViews.Count < FBDFunctionFunctionBlockBase.InputPins.Count) // Some pins should be added
                for (int i = inputViews.Count + 1; i <= FBDFunctionFunctionBlockBase.InputPins.Count; i++)
                {
                    var currentVar = new GoFbdPin(this, FBDFunctionFunctionBlockBase.InputPins[i - 1], Direction.Left);
                    inputViews.Add(currentVar);
                    Add(currentVar);
                }
            else if (FBDFunctionFunctionBlockBase.InputPins.Count < inputViews.Count) // Some pins should be Removed
            {
                for (int i = FBDFunctionFunctionBlockBase.InputPins.Count + 1; i <= inputViews.Count; i++)
                {
                    GoFbdPin currentVar = inputViews[i - 1];
                    inputViews.Remove(currentVar);
                    Remove(currentVar);
                }
            }
            CalculatePositions();
        }

        protected virtual void InitOutputs()
        {
            outputViews.Clear();
            var eno = FBDFunctionFunctionBlockBase.getPinByName("ENO") as FbdOutputPin;
            if (eno != null)
            {
                var currentVar = new GoFbdPin(this, eno, Direction.Right);
                currentVar.FbdPin.GoFbdPin = currentVar;
                outputViews.Add(currentVar);
            }
            foreach (FbdOutputPin output in FBDFunctionFunctionBlockBase.OutputPins)
                if (output.Name != null)
                    if (output.Name.ToUpper() != "ENO")
                    {
                        GoFbdPin currentVar;
                        if (output.Name != null && output.Name.ToUpper() == TypeName.ToUpper())
                            currentVar = new GoFbdPin(this, output, Direction.Right);
                        else
                            currentVar = new GoFbdPin(this, output, Direction.Right);
                        currentVar.FbdPin.GoFbdPin = currentVar;
                        outputViews.Add(currentVar);
                    }
        }

        protected virtual float CalculateFuncBodyMaxInputLength()
        {
            float result = 0;
            foreach (GoFbdPin currentVariable in inputViews)
            {
                //				if (currentVariable is GoFBPin)
                float width = currentVariable.InternalWidth;
                result = Math.Max(result, width);
            }

            return result;
        }

        protected virtual float CalculateFuncBodyMaxOutputLength()
        {
            float result = 0;
            foreach (GoFbdPin currentVariable in outputViews)
            {
                float width = currentVariable.InternalWidth;
                result = Math.Max(result, width);
            }

            return result;
        }

        internal void ClearPins()
        {
            FBDFunctionFunctionBlockBase.ClearInputs();
            FBDFunctionFunctionBlockBase.ClearOutputs();
        }

        public new void Clear()
        {
            ClearPins();
            base.Clear();
        }

        public GoFbdPin getPinViewByName(string pinName)
        {
            FBDPin matchedPin = null;
            foreach (FbdOutputPin pin in FBDFunctionFunctionBlockBase.OutputPins)
            {
                if (pin.Name.Equals(pinName))
                {
                    matchedPin = pin;
                    break;
                }
            }
            if (inputViews[pinName] != null)
                return inputViews[pinName];
            if (outputViews[pinName] != null)
                return outputViews[pinName];
            if (matchedPin != null)
            {
                if (FBDFunctionFunctionBlockBase.OutputPins.Contains((FbdOutputPin) matchedPin))
                    return outputViews[FBDFunctionFunctionBlockBase.OutputPins.IndexOf((FbdOutputPin) matchedPin)];
            }
            return null;
        }

        public void RePaint()
        {
            GoFbdEditor.Refresh();
        }

        public virtual FBDPin getPinByName(string pinName)
        {
            return FBDFunctionFunctionBlockBase.getPinByName(pinName);
        }

        public virtual GoFbdPin getPinByLink(GoLink link)
        {
            foreach (GoFbdPin pin in Pins)
                foreach (GoLink lnk in pin.Port.Links)
                    if (lnk == link)
                    {
                        return pin;
                    }
            return null;
        }

        public virtual void CreatePage()
        {
        }

        public override void UpdateStatus()
        {
            //UpdateAppearance();
            shpBreakPoint.Visible = FBDFunctionFunctionBlockBase.BreakPoint;
            poligunIsCurrent.Visible = FBDFunctionFunctionBlockBase.IsActive || FBDFunctionFunctionBlockBase.IsInactive;
            poligunIsCurrent.Printable = poligunIsCurrent.Visible;
            shpBreakPoint.Printable = shpBreakPoint.Visible;
            UpdatePoligunIsCurrentColor();
        }

        public virtual void PersonalUpdateAppearance()
        {
            //if (fbdFrame != null)
            //{
            //    if (FBDFunctionFunctionBlockBase.IsActive)
            //    {
            //        fbdFrame.Color1 = Color.DeepSkyBlue;
            //    }
            //    else
            //        fbdFrame.Color1 = Color1;
            //    FbdFrame.Color2 = Color2;
            //    fbdFrame.Visible = false;
            //    fbdFrame.Visible = true;
            //}

            bool shouldCalcPos = false;
            if (txtTypeName != null)
            {
                txtTypeName.AutoResizes = true;
                txtTypeName.Font = Font;
                ApplyMinTypeNameWidth();
                txtTypeName.TextColor = FontColor;
                shouldCalcPos = true;
            }
            if (shouldCalcPos)
                CalculatePositions();
        }

        public override void PersonalUpdateUI()
        {
            PersonalUpdateAppearance();
        }

        protected void ApplyMinTypeNameWidth()
        {
            if (txtTypeName.Width < MinBlockWidth)
            {
                txtTypeName.AutoResizes = false;
                txtTypeName.Width = MinBlockWidth;
            }
        }

        // TODO: Remove this todo

        public override FbdInputPin GetInputPinConnectedToLink(GoFbdLink goLink)
        {
            return (FbdInputPin) ((GoFbdPin) ((GoPort) goLink.ToPort).Parent).FbdPin;
        }

        public override FbdOutputPin GetOutputPinConnectedToLink(GoFbdLink goLink)
        {
            return (FbdOutputPin) ((GoFbdPin) ((GoPort) goLink.FromPort).Parent).FbdPin;
        }

        public override GoPort GetInputPort(string name)
        {
            foreach (FbdInputPin pin in FBDFunctionFunctionBlockBase.InputPins)
            {
                if (pin.Name == name)
                {
                    return pin.GoFbdPin.Port;
                }
            }
            return null;
        }

        public override GoPort GetOutputPort(string name)
        {
            foreach (FbdOutputPin pin in FBDFunctionFunctionBlockBase.OutputPins)
            {
                if (pin.Name == name)
                {
                    return pin.GoFbdPin.Port;
                }
            }
            return null;
        }



        //public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        //{
        //    FbdFunctionFunctionBlockBase fb = GoFbdEditor.MonitoredInstance;
        //    if (FBDFunctionFunctionBlockBase.Pou.UserDefined)
        //        DesktopManager.Instance.OpenEditor(FBDFunctionFunctionBlockBase.Pou.Body.GetPage(),
        //                                           GoFbdEditor.ClickPath, fb);

        //    return true;
        //}

        public void UpdateLinkPoints()
        {

            foreach (GoFbdPin goFbdPin in InputViews)
                foreach (GoFbdLink link in goFbdPin.Port.Links)
                    link.UpdateFbdLinkPoints();
        }
        #endregion

        public override void PreDispose()
        {
            base.PreDispose();
            foreach (GoFbdPin inputView in InputViews)
            {
                inputView.PreDispose();
            }
            foreach (GoFbdPin outputView in OutputViews)
            {
                outputView.PreDispose();
            }
        }

        protected override GoContextMenu GetContextMenu()
        {
            var res = base.GetContextMenu();
            var showScheduleItem = new MenuItem("Show Schedule Item");
            res.MenuItems.Add(showScheduleItem);
            showScheduleItem.Click += ShowScheduleItem_Click;
            //var copyToClipBoardMenuItem = new MenuItem("Copy Selection To Clipboard");
            //res.MenuItems.Add(copyToClipBoardMenuItem);
            return res;
        }

        private void ShowScheduleItem_Click(object sender, EventArgs args)
        {
            var fbdBlock = FBDFunctionFunctionBlockBase as FbdFunctionBlock;
            if(fbdBlock != null)
            {
                if(fbdBlock.DeployedOnDevice == null)
                {
                    DialogManager.ShowError("This block is not deployed.", "Find Schedule Item");
                    return;
                }
               
            }
        }
    }
}