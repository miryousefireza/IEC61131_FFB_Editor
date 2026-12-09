using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ElementaryValues;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.SFC
{
    public class ActionEditor : StringConverter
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
            var standardValues = new List<string>();
            var ab = (SFCActionBlock) context.Instance;
            if (ab.IsBooleanAction == false)
            {
                var actionBlock = (SFCActionBlock) context.Instance;
                PouBase pou = BlockDepository.Instance[actionBlock.ParentSFC.BodySFC];

                standardValues.AddRange(pou.Actions.Names.ToArray());
            }
            else
            {
                // fill list
                var actionNames = new List<string>();
                actionNames.AddRange(ab.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "BOOL"));
                standardValues.AddRange(actionNames.ToArray());
            }
            return new StandardValuesCollection(standardValues.ToArray());
        }
    }

    public class ActionTimeEditor : UITypeEditor
    {
        private IWindowsFormsEditorService wfes;

        public override UITypeEditorEditStyle GetEditStyle(
            ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            wfes = provider.GetService(
                       typeof (IWindowsFormsEditorService)) as
                   IWindowsFormsEditorService;

            if (wfes != null)
            {
                var actionBlock = (SFCActionBlock) context.Instance;
                var ExpGen = new frmExpressionGenerator();
                string expr = actionBlock.ActionTime;
                DataType returnType;
                var desiredTypes = new List<DataType>
                                       {
                                           TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.TIME_OF_DAY],
                                           TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.TIME]
                                       };
                if (ExpGen.ConfigExpression("Action Time", desiredTypes
                                            , actionBlock.ParentSFC.VariableManager, true, true, ref expr,
                                            out returnType))
                {
                    if (ExpGen.ExpressionResult is TIME_OF_DAY)
                    {
                        var tod = (TIME_OF_DAY) ExpGen.ExpressionResult;
                        actionBlock.ActionTimeExpr = tod.Value;
                    }
                    else if (ExpGen.ExpressionResult is TIME)
                    {
                        var tod = (TIME) ExpGen.ExpressionResult;
                        actionBlock.ActionTimeExpr = tod.Value;
                    }
                    else if (ExpGen.ExpressionResult is Duration)
                    {
                        var tod = (Duration) ExpGen.ExpressionResult;
                        actionBlock.ActionTimeExpr = tod.Value;
                    }
                    actionBlock.ActionTime = expr;
//                    actionBlock.ExpressionReturnType = returnType;
                }
            }
            return value;

            //wfes = provider.GetService(
            //           typeof (IWindowsFormsEditorService)) as
            //       IWindowsFormsEditorService;

            //if (wfes != null)
            //{
            //    list.DoubleClick += new EventHandler(this.listBox1_DoubleClick);
            //    list.Click += new EventHandler(this.listBox1_DoubleClick);
            //    list.Items.Clear();

            //    SFCActionBlock actionBlock = (SFCActionBlock) context.Instance;
            //    if (!actionBlock.IsvariableTime)
            //    {
            //        try
            //        {
            //            actionBlock.SetActionTime((string)value);
            //            return actionBlock.ActionTime;
            //        }
            //        catch(Exception e)
            //        {
            //            Main.MainManager.WriteError(e);
            //        }
            //        return actionBlock.ActionTime;
            //    }
            //    else
            //    {
            //        List<string> actionTimeVariables = new List<string>();
            //        actionTimeVariables.AddRange(
            //            actionBlock.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "INT"));
            //        actionTimeVariables.AddRange(
            //            actionBlock.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "FLOAT"));
            //        actionTimeVariables.AddRange(
            //            actionBlock.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "TIME"));
            //        actionTimeVariables.AddRange(
            //            actionBlock.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "TIME_OF_DAY"));
            //        list.Items.AddRange(actionTimeVariables.ToArray());
            //    }

            //    wfes.DropDownControl(list);
            //    if (list.SelectedItem != null)
            //    {
            //        value = list.SelectedItem;
            //    }
            //}

            //return value;
        }


        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (wfes != null)
                wfes.CloseDropDown();
        }
    }

    [Serializable]
    public class SFCActionBlock : SFCActivable
    {
        #region Constructors

        public SFCActionBlock(SFC pSfc)
            : base(pSfc)
        {
            Name = ParentSFC.BodySFC.getNewElemName("ActionBlock" + LocalId, this);
            IsBooleanAction = true;
            ActionQualifier = TActionQualifier.N;
            ActionTime = "";
            ElementType = SFCElementType.ActionBlock;
        }

        #endregion

        #region Methods

        //private void setIsVariableTime(bool value)
        //{
        //    isVariableTime = value;
        //    RefreshGrid();
        //}

        protected override void CopyParams(ref SFCElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((SFCActionBlock)ACopy).IsBooleanAction = IsBooleanAction;
            ((SFCActionBlock)ACopy).ActionQualifier = ActionQualifier;
            ((SFCActionBlock)ACopy).ActionTime = ActionTime;
            ((SFCActionBlock)ACopy).ActionBlock = ActionBlock;
        }

        protected override SFCElement DoCreateCopy()
        {
            base.DoCreateCopy();
            SFCElement result = new SFCActionBlock(ParentSFC);
            return result;
        }

        protected override string getHint()
        {
            string ResHint = "ActionBlock[";
            ;
            PouBase pou = ParentSFC.VariableManager.Pou;
            DataTypes.SFCAction relatedAction = pou.Actions.getActionByName(Variable);
            if (IsBooleanAction)
            {
                ResHint += Variable + ']';
            }
            else
            {
                //TAction relatedAction = Editor.ActionList.getActionByName(Variable);
                if (Editor == null)
                    return ResHint + SFCEditor.ArrangeLines(Comment);

                if (relatedAction == null)
                {
                    ResHint += ResHint + ']';
                }
                else if (relatedAction.Body.BodyType == BodyTypeEnum.FBD)
                {
                    ResHint += " FBD ]\r\n";
                }
                else if (relatedAction.Body.BodyType == BodyTypeEnum.IL)
                {
                    ResHint += " IL" + ((BodyIL)relatedAction.Body).Text + " ]\r\n";
                }
                else if (relatedAction.Body.BodyType == BodyTypeEnum.Ladder)
                {
                    ResHint += " Ladder ]\r\n";
                }
                else if (relatedAction.Body.BodyType == BodyTypeEnum.SFC)
                {
                    ResHint += " SFC ]\r\n";
                }
                else if (relatedAction.Body.BodyType == BodyTypeEnum.ST)
                {
                    ResHint += " ST:" + ((BodyST)relatedAction.Body).Text + " ]\r\n";
                }
            }
            return ResHint + SFCEditor.ArrangeLines(Comment);
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            bool classNameMatched = (devClass == null || devClass.Equals("") || devClass.Equals("All"));
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if (classNameMatched && ProjectSearcher.isMatch(Name, txt))
                    result.Add(new SearchedSFCElementItem(this, relatedNode));
            }
            if (arg == SearchArg.Variable || arg == SearchArg.All)
            {
                if (classNameMatched && Variable != null && ProjectSearcher.isMatch(Variable, txt))
                    result.Add(new SearchedSFCElementItem(this, relatedNode));
            }
            return result;
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            //Starting an Element

            XmlElement newNode = doc.CreateElement("ActionBlock");

            //adding attributes
            XmlHandler.AddAttribute(doc, newNode, "ActionName", Variable);
            XmlHandler.AddAttribute(doc, newNode, "Name", Name);
            if (IsBooleanAction)
            {
                XmlHandler.AddAttribute(doc, newNode, "Type", "Boolean");
            }
            else
            {
                XmlHandler.AddAttribute(doc, newNode, "Type", "Non-Boolean");
            }
            newNode =
                XmlHandler.AddAttribute(doc, newNode, "Qualifier",
                                        BaseTypes.ActionQualifierToString(ActionQualifier));
            newNode = XmlHandler.AddAttribute(doc, newNode, "ActionTime", ActionTime);
            if (Comment != "")
            {
                XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }

            return newNode;
            //end the element
            //xml.WriteEndElement();
        }

        public override void ComputeSize()
        {
            //int ValueLength = 0;

            width =
                Math.Max((int)Editor.BeforeZoomTextWidth("----"),
                         (int)(Editor.BeforeZoomTextWidth(ActionTime + '-'))) +
                (int)(Editor.BeforeZoomTextWidth(SecComparetmentText /*Variable*/) + 3 * Editor.SmallSpace);
            width = Math.Max(width, SFCEditor.ActionBlockRectangleWidth);
            float ValueLength = 0;
            if /*Editor.ShowValues and*/ (IsBooleanAction)
                ValueLength = Editor.BeforeZoomTextWidth(Variable);
            width += (int)ValueLength;
            height =
                Math.Max(
                    BaseTypes.PEN_WIDTH * 4 +
                    (int)
                    (Math.Max(Math.Max(Editor.BeforeZoomTextHeight(Variable), Editor.BeforeZoomTextHeight(Name)),
                              Editor.BeforeZoomTextHeight(ActionTime)
                              + Editor.BeforeZoomTextHeight(ActionQualifier.ToString()))),
                    SFCEditor.ActionBlockRectangleHeight);
            FPowerLineStartPos = 0;
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            if (drawMode == TDrawMode.Normal && Active)
                drawMode = TDrawMode.Active;
            Editor.SetDrawMode(drawMode);
            Editor.DrawRoundRectangle(new SizeF(Editor.Roundness.Width / 2, Editor.Roundness.Height / 2), true, Left, Top,
                                      Left + Width - 1, Top + Height - 1);
            int tmpx =
                Math.Max((int)Editor.BeforeZoomTextWidth("----"),
                         (int)Editor.BeforeZoomTextWidth(ActionTime + '-'));

            //Draw first | line
            Editor.DrawLine(Left + tmpx + Editor.SmallSpace, Top, Left + tmpx + Editor.SmallSpace, Top + Height - 1);

            //float CenterTextTop = Top + 2 * BaseTypes.PEN_WIDTH;
            float CenterTextTop = (int)(Top + (Height - Editor.BeforeZoomTextHeight(Variable)) / 2);
            if (string.IsNullOrEmpty(Variable))
                CenterTextTop = (Top + (Height - Editor.BeforeZoomTextHeight(SecComparetmentText)) / 2);
            if ((string.IsNullOrEmpty(Variable)) && (string.IsNullOrEmpty(SecComparetmentText)))
                CenterTextTop = (Top + (Height - Editor.BeforeZoomTextHeight(ActionQualifier.ToString())) / 2);

            float ActionQualifierTop = CenterTextTop;
            if (!string.IsNullOrEmpty(ActionTime))
                ActionQualifierTop = Top + 2;


            //if (drawMode != TDrawMode.Outline)            
            {
                Editor.DrawText(Left + Editor.SmallSpace / 2, ActionQualifierTop,
                                BaseTypes.ActionQualifierToString(ActionQualifier));
                Editor.DrawText(Left + Editor.SmallSpace / 2,
                                (int)
                                (Top + Editor.BeforeZoomTextHeight(BaseTypes.ActionQualifierToString(ActionQualifier)) +
                                 2 * BaseTypes.PEN_WIDTH), ActionTime);
                Editor.DrawText(Left + tmpx + Editor.SmallSpace * 3 / 2, CenterTextTop, SecComparetmentText /*Variable*/);
            }

            tmpx += (int)(Editor.BeforeZoomTextWidth(SecComparetmentText /*Variable*/) + Editor.SmallSpace);

            //Draw Second Separator Line
            float SecondLineSeparator = Left + tmpx + Editor.SmallSpace;
            if (IsBooleanAction)
                Editor.DrawLine(SecondLineSeparator, Top, Left + tmpx + Editor.SmallSpace, Top + Height - 1);
            if (IsBooleanAction) //Writing Boolean Variable Name in 3rd Compartment
            {
                Editor.DrawText(SecondLineSeparator + Editor.SmallSpace / 2, CenterTextTop, Variable);
            }

            //TODO: ACanvas.CopyMode = cmSrcCopy;
        }

        [NonSerialized]
        private VariableRefrence resultVariable;
        public VariableRefrence ResultVariable
        {
            get { return resultVariable; }
            set { resultVariable = value; }
        } 
        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            try
            {
                //RAZAVI
                //TAction tmpAction = null;
                if (IsBooleanAction)
                {
                    VariableRefrence varRef;
                    result =
                        ParentSFC.BodySFC.SfcCompiler.CheckBooleanAction(this,
                        /*ParentSFC.ContainerVariableManager.getVariableByName(
                            Variable)*/
                                                                         Variable,out varRef);
                    ResultVariable = varRef;
                }
                if (!result)
                {
                    AddError(new SFCErrorElement("ActionBlock Condition Not Valid", this));
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            Error = !result;
            return result;
        }

        protected override void SetName(string Value)
        {
            if (ParentSFC != null && ParentSFC.ElementNameExists(Value, this))
                return;
            VariableBase v = null;
            if (ParentSFC != null && Name != null)
                v = ParentSFC.VariableManager.FindVariable(ActivationVariableName);

            name = Value;
            if (v != null && Value != "")
                v.Name = ActivationVariableName;
            else if (ParentSFC != null && Value != "")
                ParentSFC.VariableManager.ImplicitLocalVars.AddVariable(ActivationVariableName,
                                                                        TypeManager.SFC_VARIABLE_TYPE);
            if (ParentSFC != null && ParentSFC.Editor != null)
                ParentSFC.SFCEditor.RefreshSFC(ParentSFC.Editor);
            base.SetName(Value);
            RefreshGrid();
        }
    
        public override void UpdateVariableInstance(string oldVarName, string newVarName,
                                                    CompositeUndoRedoAction compAction)
        {
            base.UpdateVariableInstance(oldVarName, newVarName, compAction);
            if (IsBooleanAction && ActionBlock == oldVarName)
            {
                ActionBlock = newVarName;
            }
        }

        public override void RemoveImplicitVariables()
        {
            ParentSFC.VariableManager.ImplicitLocalVars.Remove(name);
        }

        public override void AddImplicitVariables(VariableManager vm)
        {
            var v = vm.FindVariable(name);
            if (v == null)
            {
                v = vm.ImplicitLocalVars.AddVariable(name, TypeManager.SFC_VARIABLE_TYPE);
                v.Browsable = true;// false;
                v.RetentivityType = VariableRetentivityType.Dynamic;
                v.Editable = false;
            }
        }
        #endregion
     
        #region Properties

        private Value actionTimeExpr;

        [Browsable(false)]
        public string ActionBlock
        {
            get { return Variable; }
            set { SetActionBlock(value); }
        }

        [TypeConverter(typeof (ActionEditor))]
        [DisplayName("ActionBlock")]
        [Logical]
        public string ActionBlockForPropertyGrid
        {
            get { return Variable; }
            set { SetActionBlock(value); }
        }

        [Browsable(false)]
        public override string Variable
        {
            get { return base.Variable; }
            set
            {
                base.Variable = value;
                if (ParentSFC.Editor != null)
                    ParentSFC.SFCEditor.RefreshSFC(this);
            }
        }

        [Logical]
        public bool IsBooleanAction
        {
            get { return FIsBooleanAction; }
            set { SetIsBooleanAction(value); }
        }

        [Logical]
        public TActionQualifier ActionQualifier
        {
            get { return FActionQualifier; }
            set { SetActionQualifier(value); }
        }

        [Editor(typeof (ActionTimeEditor), typeof (UITypeEditor))]
        [Logical]
        public string ActionTime
        {
            get
            {
                if (actionTimeExpr != null)
                    return actionTimeExpr.ToString();
                return actionTime;
            }
            set { SetActionTime(value); }
        }

        [Browsable(false)]
        public Value ActionTimeExpr
        {
            get { return actionTimeExpr; }
            set { actionTimeExpr = value; }
        }

        [Browsable(false)]
        public double ActionTimeExprDouble
        {get
        {
            if (ActionTimeExpr is TIMEValue)
            {
                return ((TIMEValue) ActionTimeExpr).Ticks;
            }
            if (ActionTimeExpr is TimeOfDayValue)
            {
                return ((TimeOfDayValue)ActionTimeExpr).TotalValueInMillisec *32;
            }
            return 0;
        }
        }

        private void SetActionBlock(string value)
        {
            setVariable(value);
            if (ParentSFC.Editor != null)
                ParentSFC.SFCEditor.RefreshSFC(this);
        }

        [Browsable(false)]
        public string SecComparetmentText
        {
            get
            {
                string res = Name;
                if (!IsBooleanAction)
                    res = Variable;
                return res;
            }
        }

        [Browsable(false)]
        public string ActivationVariableName
        {
            get
            {
                return Name; // +"Actiovation";
            }
        }

        public VariableRefrence VariableRefrence
        { get; set; }

        [Browsable(false)]
        public bool IsvariableTime
        {
            get { return VariableRefrence!=null; }
        }

        public override string ElemTypeName
        {
            get { return "ActionBlock"; }
        }

        [Browsable(true)]
        [ReadOnly(true)]
        public override string Name
        {
            get { return base.Name; }
            set { base.Name = value; }
        }

        #endregion

        #region Fields

        protected string actionTime;
        protected TActionQualifier FActionQualifier = TActionQualifier.D;
        protected bool FIsBooleanAction;

        #endregion

        #region Field Methods "undoables"

        public void SetActionTime(string Value)
        {
            Expression e;
            string parserMessage;
            DataType ExpressionReturnType;
            if (Value == "")
            {
                actionTime = "";
                actionTimeExpr = null;
                return;
            }
            /*ke910821 BlockDepository.Instance.ExpressionParser.VariableManager */var vm= ParentSFC.VariableManager;
            // ke 860628
            if (
                BlockDepository.Instance.ExpressionParser.ParseExpression(this,vm, Value, out parserMessage,
                                                                          out e))
            {
                if (e != null)
                {
                    ExpressionReturnType = e.getResultType();
                    if (
                        !TypeManager.Instance.IsSubType(ExpressionReturnType,
                                                        TypeManager.Instance.ElementaryBasicTypes[
                                                            ElementaryTypesEnum.TIME_OF_DAY]) &&
                        !TypeManager.Instance.IsSubType(ExpressionReturnType,
                                                        TypeManager.Instance.ElementaryBasicTypes[
                                                            ElementaryTypesEnum.TIME]))
                    {
                        DialogManager.ShowError(Value + " is not a valid time");
                        return;
                    }
                    if (e is TIME_OF_DAY)
                        {
                            var tod = e as TIME_OF_DAY;
                            ActionTimeExpr = tod.Value;
                        }
                        else if (e is TIME)
                        {
                            var tod = e as TIME;
                            ActionTimeExpr = tod.Value;
                        }
                    else if (e is Duration)
                    {
                        var tod = e as Duration;
                        ActionTimeExpr = tod.Value;
                    }
                    else if (e is VariableRefrence)
                            VariableRefrence = e as VariableRefrence;
                    
                }
                actionTime = Value;
                if (Editor != null)
                    SFCEditor.RefreshSFC(Editor);
                RefreshGrid();
            }
        }

        public void SetActionQualifier(TActionQualifier Value)
        {
            if (FActionQualifier != Value)
            {
                FActionQualifier = Value;
                switch (FActionQualifier)
                {
                    case TActionQualifier.None:
                    case TActionQualifier.N:
                    case TActionQualifier.R:
                    case TActionQualifier.S:
                    case TActionQualifier.P:
                        ActionTime = "";
                        break;
                }
                RefreshGrid();
            }
        }

        public void SetIsBooleanAction(bool Value)
        {
            if (FIsBooleanAction != Value)
            {
//                PushAction(new PropertyChangedAction(this, "IsBooleanAction", isBooleanAction, Value));
                FIsBooleanAction = Value;
                if (ParentSFC.Editor != null)
                    ParentSFC.SFCEditor.RefreshSFC(this);
                RefreshGrid();
            }
        }

        #endregion

    }
}
