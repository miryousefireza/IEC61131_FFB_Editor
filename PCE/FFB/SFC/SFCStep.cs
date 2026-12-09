using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.DataTypes;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCStep : SFCActivable
    {
        #region Constructors

        public SFCStep(SFC pSfc, TStepType pStepType)
            : base(pSfc)
        {
            StepType = pStepType;
            ElementType = SFCElementType.Step;
        }

        public SFCStep(SFC pSfc)
            : base(pSfc)
        {
            ElementType = SFCElementType.Step;
            StepType = TStepType.None;
        }

        #endregion

        private bool breakPoint;

        [Browsable(false)]
        public bool BreakPoint
        {
            get { return breakPoint; }
            set
            {
                breakPoint = value;
                FbdFunctionBlock fb = null;
                if (Editor != null && Editor.MonitoredInstance != null && Editor.MonitoredInstance is FbdFunctionBlock)
                    fb = (FbdFunctionBlock) Editor.MonitoredInstance;
                DebuggerDesignEngine.Instance.SetBreakPoint(fb, new SfcProgrammingLocation(ParentBody, this), value);
                if (Editor != null)
                    SFCEditor.RefreshSFC(null);
            }
        }

        [Browsable(false)]
        public bool IsActive
        {
            get { return Active; }
            set { Active = value; }
        }

        private bool isInActive;

        [Browsable(false)]
        public bool IsInactive
        {
            get { return isInActive; }
            set { SetIsInactive(value); }
        }

        private void SetIsInactive(bool value)
        {
//            PushAction(new PropertyChangedAction(this, "IsInactive", isInActive, value));
            isInActive = value;
            if (Editor != null)
                SFCEditor.RefreshSFC(this);
            RefreshGrid();
        }

        #region Protected Fields

        protected TStepType FStepType;

        #endregion

        #region Properties

        internal TStepType StepType
        {
            get { return FStepType; }
            set { SetStepType(value); }
        }
        
        [Browsable(true)]
        public override string Name
        {
            get
            {
                if (base.Name != null)
                    return base.Name;
                return base.Variable;
            }
            set
            {
                base.Name = value;
                RefreshGrid();
            }
        }

        [Browsable(false)]
        public override string Variable
        {
            get
            {
                if (base.Name != null)
                    return base.Name;
                return base.Variable;
            }
            set
            {
                if (ParentSFC.BodySFC.ElemNameExists(value, this))
                {
                    DialogManager.ShowInfo("Step Variable \"" + value + "\" already exists");
                    return;
                }
                VariableBase v = null;

                if (Name != null)
                    v = ParentSFC.VariableManager.FindVariable(Name);
                name = value;

                if (v != null && value != "")
                    v.Name = name;
                else if (value != "")
                {
                    v = ParentSFC.VariableManager.ImplicitLocalVars.AddVariable(value, TypeManager.SFC_VARIABLE_TYPE);
                    v.Browsable = false;
                }
                //     this.Name = ParentSFC.BodySFC.getNewSFCElemName(value );
            }
        }

        #endregion

        #region Property Methods

        protected void SetStepType(TStepType Value)
        {
            FStepType = Value;
        }

        protected override void setVariable(string Value)
        {
            if (FStepType == TStepType.StartStep)
                base.setVariable("Start");
            else if (FStepType == TStepType.EndStep)
                base.setVariable("Stop");
            else
                base.setVariable(Value);
        }

        #endregion

        #region Public Methods

        public override bool CanDelete(SFCLDElement AElement)
        {
            if ((AElement is SFCActionBlock) && (IndexOf(AElement) >= 0))
            {
                return true;
            }
            return false;
        }

        public override bool Accepts(System.Enum elemType)
        {
            return elemType.Equals(SFCElementType.ActionBlock) ;
        }
        
        public override void ComputeSize()
        {
            width = Math.Max((int) (Editor.BeforeZoomTextWidth(Variable)), SFCEditor.StepRectangleWidth) +
                     2*Editor.SmallSpace;
            height =
                Math.Max((int)(2 * Editor.SmallSpace + Editor.BeforeZoomTextHeight(Variable)), SFCEditor.StepRectangleHeight);
            FPowerLineStartPos = width/2;
            int th = 0;
            int tw = 0;
            for (int i = 0; i <= Count - 1; i ++)
            {
                SubElements[i].ComputeSize();
                th += SubElements[i].Height;
                tw = Math.Max(tw, SubElements[i].Width);
            }
            height = Math.Max(height, th);
            if (Count > 0)
            {
                width += tw + Editor.SmallSpace;
                height += Editor.SmallSpace;
            }
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            if (drawMode == TDrawMode.Normal && Active)
                drawMode = TDrawMode.Active;
            Editor.SetDrawMode(drawMode);
            int sw = Math.Max((int)(Editor.BeforeZoomTextWidth(Variable)), SFCEditor.StepRectangleWidth) +
                     2*Editor.SmallSpace;
            SolidBrush Bgrbrush;
            switch (drawMode)
            {
                case TDrawMode.Highlight:
                    //	case TDrawMode.Outline:
                case TDrawMode.Error:
                case TDrawMode.HighLightError:
                    {
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        break;
                    }
                default:
                    {
                        Bgrbrush = new SolidBrush(SFCEditor.SFCBackGroundColor);
                        break;
                    }
            }
            int sh =
                Math.Max((int)(2 * Editor.SmallSpace + Editor.BeforeZoomTextHeight(Variable)), SFCEditor.StepRectangleHeight);
            int xBase = Left + PowerLineStartPos;
            ComputeSize();
            Rectangle clientRectangle;
            if (StepType == TStepType.StartStep)
            {
                clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                Top + sh,
                                                SFCEditor.TransitionLineWidth,
                                                Height - sh); // bottom |
                if (drawMode == TDrawMode.HighLightError && Father.Selected)
                    if (!Father.Error)
                    {
                        Editor.SetDrawMode(Father.DrawMode);
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                    }
                if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                    (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                    (drawMode == TDrawMode.Error && Father.Error))
                    SFCEditor.DrawFill(Bgrbrush, clientRectangle);
                Editor.SetDrawMode(drawMode);
                SFCEditor.DrawRoundEllipse(true, Left, Top, Left + sw, Top + sh);
                // the start step consists of two rectangles
                SFCEditor.DrawRoundEllipse(false, Left + 4, Top + 4, Left + sw - 4, Top + sh - 4);

                DrawBreakPoint();

                DrawCurrent_Inactive();

                Editor.DrawLine(xBase, Top + sh, xBase, Top + Height); // bottom |
            }
            else
            {
                if (StepType == TStepType.MedianStep)
                {
                    // Draw top |
                    clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                    Top,
                                                    SFCEditor.TransitionLineWidth,
                                                    Editor.SmallSpace/2);
                    if (drawMode == TDrawMode.HighLightError && Father.Selected)
                        if (!Father.Error)
                        {
                            Editor.SetDrawMode(Father.DrawMode);
                            Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        }

                    if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                        (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                        (drawMode == TDrawMode.Error && Father.Error))
                        SFCEditor.DrawFill(Bgrbrush, clientRectangle); // top |

                    clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2,
                                                    Top + sh - Editor.SmallSpace/2 /*- Editor.SmallSpace / 2*/,
                                                    SFCEditor.TransitionLineWidth,
                                                    Height - (sh - Editor.SmallSpace/2)); // bottom |
                    if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                        (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                        (drawMode == TDrawMode.Error && Father.Error))
                        SFCEditor.DrawFill(Bgrbrush, clientRectangle); // bottom |
                    Editor.SetDrawMode(drawMode);
                    SFCEditor.DrawRoundRctangle(true, Left, Top + Editor.SmallSpace / 2, Left + sw,
                                             Top + sh - Editor.SmallSpace/2);
                    DrawBreakPoint();
                    DrawCurrent_Inactive();
                    Editor.DrawLine(xBase, Top, xBase, Top + Editor.SmallSpace/2); // top |
                    Editor.DrawLine(xBase, Top + sh - Editor.SmallSpace/2, xBase, Top + Height); // bottom |
                }
                else
                {
                    SFCEditor.DrawRoundEllipse(true, Left, Top, Left + sw, Top + sh);
                    //			Editor.DrawRoundEllipse(false,Left + 4, Top + 4, Left + sw - 4, Top + sh - 4);
                    DrawBreakPoint();
                    DrawCurrent_Inactive();
                }
            }
            if (Count > 0)
            {
                Editor.DrawLine(Left + sw, Top + Editor.SmallSpace, Left + sw + Editor.SmallSpace,
                                Top + Editor.SmallSpace); //--
            }
            if (Count > 1)
            {
                Editor.DrawLine(Left + (Width + Editor.SmallSpace + sw)/2, Top + Editor.SmallSpace,
                                Left + (Width + Editor.SmallSpace + sw)/2,
                                Top + Height - SubElements[Count - 1].Height - Editor.SmallSpace); //|
            }
            // draw step name
            //if (drawMode != TDrawMode.Outline)
            {
                Editor.DrawText((int) (Left + (sw - Editor.BeforeZoomTextWidth(Variable))/2),
                                (int) (Top + (sh - Editor.BeforeZoomTextHeight(Variable))/2), Variable);
            }
            //TODO: AGraphics.CopyMode = cmSrcCopy;
            int tmpy = Top + Editor.SmallSpace/2;
            GoToFirst();
            for (int i = 0; i <= Count - 1; i ++)
            {
                Current.Left = Left + sw + Editor.SmallSpace;
                Current.Top = tmpy;
                Current.Width = Width - sw - Editor.SmallSpace;
                var currentRect =
                    new Rectangle(Current.Left, Current.Top, Current.Left + Current.Width, Current.Top + Current.Height);
                // getElement(1).Draw(drawRect);
                if (drawMode == TDrawMode.Outline)
                    Current.Draw(drawMode, currentRect);
                else
                    Current.Draw();
                tmpy += Current.Height;
                GoToNext();
            }
        }

        private void DrawCurrent_Inactive()
        {
            if (IsActive || isInActive)
            {
                Color arrowColor = IsActive ? Color.Yellow : Color.Gray;
                SFCEditor.DrawLeftArrow(false, Left + 21, Top + 12, Left + 40, Top + 18, arrowColor);
            }
        }

        private void DrawBreakPoint()
        {
            if (BreakPoint)
                SFCEditor.DrawEllipse(Left + 15, Top + 12, Left + 21, Top + 18, Color.Red);
        }


        public void AddVariableToVariableManager()
        {
            var v = ParentSFC.VariableManager.ImplicitLocalVars.AddVariable(Variable, ElementaryTypesEnum.BOOL.ToString());
            v.Browsable = true;//false;
        }

        public override string ToString()
        {
            return Name;
        }

        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            if (!ParentSFC.VariableManager.Compiler.Test(Variable, TKind._identifier))
            {
                Error = true;
                AddError("Step name not valid!");
                result = false;
            }
            return result;
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            TransitionStatus = TTransitionStatus.None;
            return true;
        }

        public override bool IsStartOrEndStep()
        {
            return Name != null && (Name.Equals("Start") || Name.Equals("End"));
        }
        
        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode;
            {
                // Start an element
                newNode = doc.CreateElement("Step");
                //addding attribute to current element
                XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
                XmlHandler.AddAttribute(doc, newNode, "Name", Name);
                XmlHandler.AddAttribute(doc, newNode, "Type",
                                        BaseTypes.StepTypeToString(
                                            StepType));
                if (Comment != "")
                    XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }
            return newNode;
        }

        #region ProgrammingToolsElement Overrided methods

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            IsActive = true;
            if (DebuggerDesignEngine.Instance.IsAttached )
                OpenEditor(fbInstance.RelatedVariable);
        }

        public override void RemoveActive_Inacitve()
        {
            IsActive = false;
            IsInactive = false;
        }

        public override void HitInactive()
        {
            IsInactive = true;
        }

        #endregion

        #endregion

        #region Protected Methods

        protected override void CopyParams(ref SFCElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((SFCStep) (ACopy)).StepType = StepType;
        }

        protected override SFCElement DoCreateCopy()
        {
            SFCElement result = new SFCStep(ParentSFC);
            return result;
        }

        protected override string getHint()
        {
//          MonitoredInstance.InstanceVariableManager.FindVariable("step").InitialValueObj as StructValue

            return "Step[" + Variable + ']' + SFCEditor.ArrangeLines(Comment);
        }

        protected override void SetName(string Value)
        {
            if (ParentSFC != null && ParentSFC.ElementNameExists(Value, this))
                return;
            VariableBase v = null;
            if (ParentSFC != null && !string.IsNullOrEmpty(Variable))
                v = ParentSFC.VariableManager.FindVariable(Variable);
            if (v != null)
            {
                v.Name = Value;
            }
            else if(ParentSFC != null)
                ParentSFC.VariableManager.ImplicitLocalVars.AddVariable(Value, TypeManager.SFC_VARIABLE_TYPE);

            name = Value;
            if (ParentSFC != null && ParentSFC.Editor != null)
                ParentSFC.SFCEditor.RefreshSFC(ParentSFC.Editor);

            base.SetName(Value);
            base.Variable = Value; //ke 860807
            RefreshGrid();
        }

        #endregion

        #region Run

        /*
        public override void InitializeForRun(DXS.VariableManagement.ContainerVariableManager variableManager)
        {
            base.InitializeForRun(variableManager);
            if (this.StepType == TStepType.StartStep)
                Activate();
            else
                Deactivate();
        }

        public override void Activate()
        {
            base.Activate();
            GetVariable(this.Name).InitialValue = "True";
        }

        public override void Deactivate()
        {
            base.Deactivate();
            GetVariable(this.Name).InitialValue = "False";
        }
        */

        #endregion

        public override string ElemTypeName
        {
            get { return "Step"; }
        }

        public override void RemoveImplicitVariables()
        {
            ParentSFC.VariableManager.ImplicitLocalVars.Remove(name);
        }

        public override void AddImplicitVariables(VariableManager vm)
        {
            
            if (vm.FindVariable(name) == null)
            {
                var v = vm.ImplicitLocalVars.AddVariable(name, TypeManager.SFC_VARIABLE_TYPE);
                v.Browsable = true;//false;
                v.Editable = false;
            }
        }
    }

    public class StepNameEditor : UITypeEditor
    {
        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            var wfes = provider.GetService(
                                                  typeof (IWindowsFormsEditorService)) as
                                              IWindowsFormsEditorService;

            if (wfes != null)
            {
                var Step = (SFCStep) context.Instance;
                if ((value is string) &&
                    (Step.ParentSFC.BodySFC.ElemNameExists(value.ToString(), Step)))
                {
                    DialogManager.ShowInfo("Step Name \"" + value + "\" already exists");
                    return Step.Variable;
                }
            }
            return value;
        }
    }
}