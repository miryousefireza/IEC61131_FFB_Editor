using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.SFC
{
    public class ConditionEditor : StringConverter
    {
        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            var transitionBlock = context.Instance as SFCTransitionBlock;
            var transitions = new List<string>();
            if (transitionBlock != null)
            {
                transitions = transitionBlock.GetTransitionValidConditions();
            }
            return new StandardValuesCollection(transitions.ToArray());
        }


        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            //true will limit to list. false will show the list, but allow free-form entry
            return true;
        }
    }

    [Serializable]
    public class SFCTransitionBlock : SFCElement
    {
        #region Constructors

        public SFCTransitionBlock(SFC pSfc):this(pSfc, false)
        {
        }

        public SFCTransitionBlock(SFC pSfc, bool isCopied)
            : base(pSfc, isCopied)
        {
            //SetName(ParentSFC.BodySFC.getNewSFCElemName("Transition"), isCopied);
            Condition = "";
            ElementType = SFCElementType.Transition;
        }

        #endregion

        #region Fields

        private bool isBooleanTransition = true;

        private bool negate ;

        #endregion

        #region Properties

        [NonSerialized] private Expression expression;

        [Browsable(false)]
        public string Condition
        {
            get { return Variable; }
            set { SetCondition(value); }
        }

        [Logical]
        [TypeConverter(typeof(ConditionEditor))]
        [DisplayName("Condition")]
        public string ConditionForPropertyGrid
        {
            get { return Condition; }
            set
            {
                Condition = value;
                UpdateErrorStatus();
            }
        }

        [Browsable(false)]
        public Expression Expression
        {
            get
            {
                if (expression==null&& (Condition.ToLower()!="true"&&Condition.ToLower()!="false"))
                    UpdateCondition();
                return expression;
            }
        }

        [Browsable(false)]
        public bool IsBooleanTransition
        {
            get { return isBooleanTransition; }
            set
            {
                isBooleanTransition = value;
            }
        }

        [Browsable(true)]
        [Logical]
        [DisplayName("IsBooleanTransition")]
        public bool BooleanTransition
        {
            get { return isBooleanTransition; }
            set { SetBooleanTransitionInteractive(value); }
        }

        [Browsable(false)]
        public override string Variable
        {
            get { return base.Variable; }
            set
            {
                base.Variable = value;
                //if (value != "")
                //    this.Name = ParentSFC.BodySFC.getNewSFCElemName(value, this.LocalID);
            }
        }

        [Browsable(false)]
        public bool BreakPoint { get; set; }

        public override string ElemTypeName
        {
            get { return "TransitionBlock"; }
        }

        [Browsable(true)]
        [ReadOnly(true)]
        public override string Name
        {
            get { return base.Name; }
            set
            {
                SetName(value);
            }
        }


        [DisplayName("Name")]
        [Browsable(false)]
        public string NameForPropertyGrid
        {
            get { return base.Name; }
            set
            {
                SetName(value);
            }
        }

        public bool Negate
        {
            get { return negate; }
            set { SetNegate(value); }
        }
        private static Object UpdateConditionLock = new Object();
        private void UpdateCondition()
        {
            if (string.IsNullOrEmpty(Condition))
                return;
            lock (UpdateConditionLock)
            {
                var ep = BlockDepository.Instance.ExpressionParser;
                string message;

                /*ep.VariableManager */var vm= ParentSFC.VariableManager.Clone();
                Expression e;
                ep.ParseExpression(this,vm, Condition, out message, out e);
                expression = e;
            }
        }

        private void SetBooleanTransitionInteractive(bool value)
        {
            isBooleanTransition = value;
      //      Condition = GetTransitionValidConditions()[0];
            RefreshGrid();
            Check();
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            //starting an element

            XmlElement newNode = doc.CreateElement("Transition");

            //adding attribute
            XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
            XmlHandler.AddAttribute(doc, newNode, "Condition", Condition);
            XmlHandler.AddAttribute(doc, newNode, "Negate", Negate.ToString());
            XmlHandler.AddAttribute(doc, newNode, "Name", Name);

            XmlHandler.AddAttribute(doc, newNode, "IsBooleanTransition",
                                    IsBooleanTransition.ToString());
            //   newNode = XmlHandler.AddAttribute(doc, newNode, "TransitionType", DXS.SFC.BaseTypes.TransitionTypeToString(((TSFCTransition)elem)).TransitionType));
            if (Comment != "")
            {
                XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }
            return newNode;

            //endding the element
        }

        private void SetNegate(bool value)
        {
//            PushAction(new PropertyChangedAction(this, "Negate", negate, value));
            negate = value;
            RefreshGrid();
        }

        #endregion

        #region Methods

        internal List<SFCElement> PrecedingSteps
        {
            get
            {
                var result = new List<SFCElement>();
                Parent.getEndChildSteps(ref result);
                return result;
            }
        }

        private void SetCondition(string value)
        {
            if (base.Variable != value)
            {
                Variable = value;
                if (ParentSFC.Editor != null)
                    ParentSFC.SFCEditor.RefreshSFC(ParentSFC.Editor);
                UpdateCondition();
            }
        }

        protected override void setVariable(string Value)
        {
            if ((Value == null) || (Value.Trim() == ""))
                base.setVariable(Condition);
            else
                base.setVariable(Value);
        }

        protected override SFCElement DoCreateCopy()
        {
            return new SFCTransitionBlock(ParentSFC, true);
        }

        public override string ToString()
        {
            return Condition;
        }

        public override void ComputeSize()
        {
            width = (int)(Editor.BeforeZoomTextWidth(Variable) + SFCEditor.TransitionLineWidth + Editor.SmallSpace / 4);
            height = (int) (2*Editor.SmallSpace + Editor.BeforeZoomTextHeight(Variable));
            FPowerLineStartPos =
                (int)(SFCEditor.TransitionLineWidth / 2 + Editor.BeforeZoomTextWidth(Variable) + Editor.SmallSpace / 4);
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
//			SolidBrush brush;
            SolidBrush Bgrbrush;
            switch (drawMode)
            {
                case TDrawMode.Highlight:
                case TDrawMode.Outline:
                case TDrawMode.HighLightError:
                case TDrawMode.Error:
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
            int xBase = Left + PowerLineStartPos;

            var clientRectangle = new Rectangle(xBase - SFCEditor.TransitionLineWidth / 2, Top,
                                                      SFCEditor.TransitionLineWidth, Height);
            if (drawMode == TDrawMode.Highlight ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Error)
                SFCEditor.DrawFill(Bgrbrush,
                                clientRectangle);

            // draw  |
            Editor.DrawLine(xBase, Top, xBase, Top + Height);
            // draw  -
            Editor.DrawLine(xBase - SFCEditor.TransitionLineWidth / 2, Top + Height / 2, xBase + SFCEditor.TransitionLineWidth / 2,
                            Top + Height/2);
            if (BreakPoint)
                Editor.DrawEllipse(xBase - 9, Top + 3, xBase - 3, Top + 9);
            //if (drawMode != TDrawMode.Outline)
            {
                Editor.DrawText(Left, (int) (Top + Height/2 - Editor.BeforeZoomTextHeight(Variable)/2), Variable);
            }
        }

        protected override void CopyParams(ref SFCElement ACopy)
        {
            base.CopyParams(ref ACopy);
//            ((TSFCTransition)ACopy).TransitionType = this.TransitionType;
            ((SFCTransitionBlock) ACopy).Condition = Condition;
            ((SFCTransitionBlock) ACopy).name = name;
            ((SFCTransitionBlock) ACopy).Negate = Negate;
        }

        public override bool Check()
        {

            Error = false;
            bool result = base.Check();

            try
            {

                PouBase pou = ParentSFC.VariableManager.Pou;
                if (!IsBooleanTransition)
                {
                    if (pou != null)
                    {
                        if (pou.Transitions.getTransitionByName(Condition) != null)
                            return result;
                        else if (!IsBooleanTransition)
                        {
                            result = false;
                            AddError("Transition \"" + Condition + "\" was not found");
                            Error = true;
                        }
                    }
                }
                else
                {

                    string parseMessage;
                    Expression e;
                    /*BlockDepository.Instance.ExpressionParser.VariableManager */ var vm = ParentSFC.VariableManager.Clone();
                    if (
                        !BlockDepository.Instance.ExpressionParser.ParseExpression(this, vm, Condition, out parseMessage,
                                                                                   out e))
                    {
                        result = false;
                        Error = true;
                        AddError("Transition expression not valid!");
                    }
                    else
                    {
                        var resType = e.getResultType().GetLeafType();
                        if ( resType!=
                            TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]&&!TypeManager.Instance.IsSubType(resType,TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_INT]))
                            //if ((ParentSFC.ContainerVariableManager.Compiler.Token.StorageType != "BOOL") &&
                            //(ParentSFC.ContainerVariableManager.Compiler.Token.StorageType != "bool"))
                        {
                            result = false;
                            Error = true;
                            AddError("Transition expression cannot be structure, It should be simple boolean.");
                            //ke860821 because we have DS66 result = false;
                            //ke860821 because we have DS66 this.Error = true;
                            //ke860821 because we have DS66 this.ErrorDescriptions = "Transition expression must be boolean type!";
                        }
                        if (pou.Transitions.getTransitionByName(Condition)!=null)
                        {
                            result = false;
                            Error = true;
                            AddError("Simple \"Variable\" expected, while \"Transition\" was selected");
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            TransitionStatus = TTransitionStatus.Both;
            return true;
        }

        protected override void SetName(string Value)
        {
            SetName(Value, false);
        }

        protected override void SetName(string Value, bool checkForDuplication)
        {
             VariableBase v = null;
             VariableBase forceVar = null;
             if (Name != null && ParentSFC != null)
             {
                 v = ParentSFC.VariableManager.FindVariable(Name);
                 forceVar = ParentSFC.VariableManager.FindVariable(ForceVariableName);
             }
             base.SetName(Value, checkForDuplication);
            if (ParentSFC != null && ParentSFC.ElementNameExists(Value, this))
            {
                RefreshGrid();
                return;
            }
            name = Value;
            
            //element is just copied to clipboard, no variable must be added
            if (v != null && Value != "")
            {
                var oldVarName = v.Name;
                v.Name = Value;
                BlockDepository.PropagateRenameVariableToBlocks(ParentBody.BodyName, oldVarName, Name, new CompositeUndoRedoAction());
                if (forceVar != null)
                {
                    var oldForceVarName = forceVar.Name;
                    string newForceVarName = Value + "Force";
                    forceVar.Name = newForceVarName;
                    BlockDepository.PropagateRenameVariableToBlocks(ParentBody.BodyName, oldForceVarName, newForceVarName, new CompositeUndoRedoAction());
                }
            }
            else if (ParentSFC != null && Value != "" && !checkForDuplication)
                AddImplicitVariables(VariableManager);
            //    ParentSFC.VariableManager.ImplicitLocalVars.AddVariable(Value, "BOOL");
            if (ParentSFC != null && ParentSFC.Editor != null)
                ParentSFC.Editor.Refresh();
            RefreshGrid();
        }
        [Browsable(true)]
        [ReadOnly(true)]
        public override int LocalId
        {
            get { return base.LocalId; }
            set { base.LocalId = value; }
        }

        internal List<string> GetTransitionValidConditions()
        {
            var transitions = new List<string> {"true", "false"};
            // fill list
            PouBase pou = BlockDepository.Instance[ParentSFC.BodySFC];
            if (IsBooleanTransition || pou == null)
                transitions.AddRange(ParentSFC.VariableManager.GetVariables(
                                         Constants.vcReadable, "bool")
                    );
            else // It is not a boolean action
            {
                foreach (string TransitionName in pou.Transitions.Names)
                    if (transitions.IndexOf(TransitionName) < 0)
                        transitions.Add(TransitionName);
            }
            return transitions;
        }

        #endregion

        public DataType ExpressionReturnType { get; set; }
        //protected bool CheckExpression(string pExpression, out string ErrorMessage)
        //{
        //    Expression e;
        //    if (ParentSFC == null)
        //    {
        //        ErrorMessage = "";
        //        return true;
        //    }
        //    BlockDepository.Instance.ExpressionParser.VariableManager = ParentSFC.VariableManager; // ke 860628
        //    if ( /*ParentFBD.VariableManager.Compiler.Test(Expression, TKind._expression) ||*/
        //        BlockDepository.Instance.ExpressionParser.ParseExpression(this, pExpression, out ErrorMessage, out e))
        //    {
        //        //if (ParentFBD.VariableManager.Compiler.Token != null)
        //        //    ExpressionReturnType = TypeManager.Instance.getDataType(ParentFBD.VariableManager.Compiler.Token.StorageType);
        //        if (e != null)
        //            ExpressionReturnType = e.getResultType();
        //        ParentSFC.VariableManager.Compiler.Token = null;
        //        var desiredDataType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        //        bool typeOk;
        //        if (e != null)
        //        {
        //            typeOk = FBD.Control.FBDExpression.IsTypeOk(e, expressionReturnType, desiredDataType);
        //            Expression = e;
        //            ExpressionReturnType = e.getResultType();
        //        }
        //        else
        //        {
        //            typeOk = TypeManager.Instance.IsTypeCompatible(ExpressionReturnType, DesiredDataType);
        //        }

        //        if (!typeOk)
        //        {
        //            ErrorMessage = "Expression \"" + ExpressionReturnType + "\" is not compatible to type type \" " +
        //                           ExpectedType + "\"";
        //            return false;
        //        }
        //    }
        //    else
        //        return false;
        //    ErrorMessage = "";
        //    return true;

        //}

 
        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            bool classNameMatched = (devClass == null ||
                                     (devClass.Equals("") || devClass.Equals("All") || devClass.Equals("Input")));
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if (classNameMatched && ProjectSearcher.isMatch(Name, txt))
                    result.Add(new SearchedSFCElementItem(this, relatedNode));
            }
            if (arg == SearchArg.Variable || arg == SearchArg.All)
            {
                bool varMatched = Variable != null && !Variable.Equals("true") && !Variable.Equals("false");
                if (classNameMatched && varMatched && ProjectSearcher.isMatch(Variable, txt))
                    result.Add(new SearchedSFCElementItem(this, relatedNode));
            }
            return result;
        }


        public override void UpdateVariableInstance(string oldVarName, string newVarName,
                                                    CompositeUndoRedoAction compAction)
        {
            base.UpdateVariableInstance(oldVarName, newVarName, compAction);
            if (IsBooleanTransition && Condition == oldVarName)
            {
                Condition = newVarName;
            }
        }

        public override void RemoveImplicitVariables()
        {
            ParentSFC.VariableManager.ImplicitLocalVars.Remove(name);
//            string forceName = "TransitionBlockForce" + LocalId;
            ParentSFC.VariableManager.ImplicitLocalVars.Remove(ForceVariableName);
            var action = new CompositeUndoRedoAction();
            BlockDepository.PropagateRemoveVariableToBlocks(ParentBody.BodyName, name, action);
            BlockDepository.PropagateRemoveVariableToBlocks(ParentBody.BodyName, ForceVariableName, action);
        }

        public const string SFC_TRANSITIONBLOCK_FOCEVARNAME = "TransitionBlockForce";
        public Variable CreateForceVariable(SFCTransitionBlock AElement)
        {
            string forceVarName = /*SFC_TRANSITIONBLOCK_FOCEVARNAME + AElement.LocalId*/AElement.ForceVariableName;
            var forceTransitionBlockVar = VariableManager.FindVariable(forceVarName) as Variable;
            if (forceTransitionBlockVar == null)
            {
                forceTransitionBlockVar =
                    (Variable)VariableManager.CreateVariable(VariableManager.ImplicitLocalVars, forceVarName,
                                                   ElementaryTypesEnum.BOOL.ToString());
            //    forceTransitionBlockVar.IsBuiltIn = true;
                forceTransitionBlockVar.FfbbaseDeclarationIgnore = false;
                forceTransitionBlockVar.Browsable = true;//false;
                VariableManager.ImplicitLocalVars.Add(forceTransitionBlockVar);
                
                if(!MainManager.Loading)
                try
                {
                    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER
                    BlockDepository.PropagateAddVariableToBlocks(ParentBody.PouBase.Name, forceVarName, null);
                }
                catch (Exception ex)
                {
                    MainManager.WriteError(ex);
                }
            }
            return forceTransitionBlockVar;
        }

        [Browsable(false)]
        public string ForceVariableName
        {
            get
            {
                return Name + "Force";
            }
        }
        public override void AddImplicitVariables(VariableManager vm)
        {
            try
            {
                var v = vm.FindVariable(name);
                var action = new CompositeUndoRedoAction();
                if (v == null)
                {
                    v = vm.ImplicitLocalVars.AddVariable(Name, "BOOL");
                    v.RetentivityType = VariableRetentivityType.Dynamic;
                    v.Browsable = true;//false;
                    v.Editable = false;
                    BlockDepository.PropagateAddVariableToBlocks(ParentBody.BodyName, name, action);
                }
                var v2 = vm.FindVariable(/*SFC_TRANSITIONBLOCK_FOCEVARNAME + LocalId*/ForceVariableName);
                if (v2 == null)
                {
                    v2 = CreateForceVariable(this);
                    v2.Browsable = true;// false;
                    v2.RetentivityType = VariableRetentivityType.Dynamic;
                    v2.Editable = false;
                    BlockDepository.PropagateAddVariableToBlocks(ParentBody.BodyName, /*SFC_TRANSITIONBLOCK_FOCEVARNAME + LocalId*/ForceVariableName, action);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void AttachTo(SFCLDElement newParent, List<int> newlyAddedIDs, List<string> newlyAddedNames)
        {
            base.AttachTo(newParent,newlyAddedIDs, newlyAddedNames);
            AddImplicitVariables(newParent.VariableManager);
        }
    }
}
