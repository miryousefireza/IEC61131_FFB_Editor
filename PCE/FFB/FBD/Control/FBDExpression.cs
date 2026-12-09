using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Dialog;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public abstract class FBDExpression : FBDNonBlockElelemnt
    {
        private string expression;

        [NonSerialized]
        private DataType expressionReturnType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];

        protected FBDExpression(Fbd fbd, GoFbdElement pGoExpression)
            : base(fbd, pGoExpression)
        {
        }

        [Browsable(false)]
        public ExpressionDirection Direction
        {
            get
            {
                if (this is FBDInputExpression)
                    return ExpressionDirection.Input;
                return ExpressionDirection.Output;
            }
        }


        [Browsable(false)]
        public virtual Body RelatingContainerBody//The body which the Expression referring to
        {
            get
            { return ParentBody; }
        }
        [Browsable(false)]
        public GoExpression RelatedGoExpression
        {
            get
            {
                if (GoFbdElement != null)
                    return (GoExpression) GoFbdElement;
                return null;
            }
        }

        [Browsable(false)]
        public GoExpression GoExpression
        {
            get { return GoFbdElement as GoExpression; }
        }

        [Browsable(false)]
        public override string TypeName
        {
            get { return ExpressionReturnType.Name; }
        }

        [DisplayName("Return Type")]
        [Browsable(true)]
        public DataType ReturnTypeForPropertyGrid
        {
            get { return ExpressionReturnType; }
        }

        public DataType getExpressionReturnType(List<FbdFunctionFunctionBlockBase> dependentBlocks)
        {
            if (!string.IsNullOrEmpty(Expression) && expressionReturnType == TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY])
                CheckExpression();
            return expressionReturnType;
        }

        [Browsable(false)]
        public DataType ExpressionReturnType
        {
            get
            {
                if (!string.IsNullOrEmpty(Expression) && expressionReturnType == TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY])
                    CheckExpression();
                return expressionReturnType;
            }
            set { expressionReturnType = value; }
        }
            
        [Browsable(false)]
        public override string Name
        {
            get { return Expression; }
            set { Expression = value; }
        }

        [Logical]
        [DefaultValue("Represents Complex Expressions"), DynamicBrowsable("Formatable")]
        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        [DisplayName("Expression")]
        [CompositeExperssionUpdate]
        public string ExpressionInteractive
        {
            get
            {
                return Expression;
            }
            set
            {
                var oldExpr = Expression;
                var oldExprType = ExpressionReturnType;
                Expression = value;
                if (ResultExpression is Constant)
                    if ( (Expression != oldExpr || ExpressionReturnType != oldExprType))
                    {
                        foreach (var connectedRhsBlock in ConnectedRHSBlocks)
                        {
                            var deviceBlock = connectedRhsBlock as FbdDeviceBlock;
                            if (deviceBlock != null)
                                deviceBlock.ValueVersion++;
                        }
                    }

                UpdateDeployOnDeviceStatus();
                //var propChangeEventArgs = new PropertyValueChangedEventArgs(this.);
                //     Main.Migrate.MainManager.propertyGrid_PropertyValueChanged()
            }
        }

        [Browsable(false)]
        internal virtual string DisplayExpressionText
        {
            get { return Expression; }
        }

        public string ExpressionInteractiveNoUIUpdate
        {
            get
            {
                return Expression;
            }
            set
            {
                SetExpression(value, false);
            }

        }

        private void SetExpression(string val,bool updateUI=true)
        {
            try
            {
                if (expression == null)
                    expression = "";

                expression = val;

                if (updateUI)
                {
                    CheckExpression();
                    if (RelatedGoExpression != null)
                        RelatedGoExpression.RefreshText();
                    if (RelatedGoExpression != null)
                        RelatedGoExpression.CalculatePositions();
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        [Browsable(false)]      
        [Logical]
        public string Expression
        {
            get { return expression; }
            set
            {
                SetExpression(value);
            }
        }

        [NonSerialized]
        private Expression resultExpression;

        [Browsable(false)]
        public Expression ResultExpression
        {
            get
            {
                if (resultExpression == null && !string.IsNullOrEmpty(Expression))
                    CheckExpression();
                return resultExpression;
            }
            set
            {
                resultExpression = value;
            }
        }

        protected void CheckExpression()
        {
            string parseMessage;
            CheckExpression(out parseMessage);
        }

        [Browsable(false)]
        public virtual string ExpectedType
        {
            get { return GenericTypesEnum.ANY.ToString(); }
        }

        [Browsable(false)]
        public DataType DesiredDataType
        {
            get { return TypeManager.Instance.GetDataType(ExpectedType); }
        }

        [Browsable(false)]
        public virtual VariableManager ExpressionVariableManager
        {
            get
            {
                return ParentFbd.VariableManager;
            }
        }

        public static bool IsTypeOk(Expression e, DataType returnType, DataType desiredDataType)
        {
            bool typeOk;
            if (e.getResultType().BaseType is LiteralVirtualType)
            {
                typeOk = desiredDataType.BaseType.IsDataTypeOf(e.ToString());
            }
            else
                typeOk = TypeManager.Instance.IsTypeCompatible(returnType, desiredDataType);
            return typeOk;
        }

        [Browsable(false)]
        public abstract VariableClass UnAcceptableVarClass { get; }

        protected bool CheckExpression(string pExpression, out string ErrorMessage)
        {
            Expression e;
            if (ParentFbd == null)
            {
                ErrorMessage = "";
                return true;
            }
//ke910821            BlockDepository.Instance.ExpressionParser.VariableManager = ParentFbd.VariableManager; // ke 860628
            if ( /*ParentFBD.VariableManager.Compiler.Test(Expression, TKind._expression) ||*/
                BlockDepository.Instance.ExpressionParser.ParseExpression(this,ParentFbd.VariableManager, pExpression, out ErrorMessage, out e))
            {
                //if (ParentFBD.VariableManager.Compiler.Token != null)
                //    ExpressionReturnType = TypeManager.Instance.getDataType(ParentFBD.VariableManager.Compiler.Token.StorageType);
                if (e != null)
                {
                    if (e is StructureVarRefrence)
                    {
                        var strctVarRef = e as StructureVarRefrence;
                        var s = e.GetCode(0).Trim();// strctVarRef.Name +"."+ strctVarRef.FieldName;
//                        if (s != this.Expression &&
  //                          s.ToLower() == this.Expression.ToLower()) //Expression casing is not ok
                    if (!string.Equals(s, Expression, StringComparison.CurrentCulture) &&
                        string.Equals(s.Trim(), Expression, StringComparison.CurrentCultureIgnoreCase))
                  //  {
                        {
                            var err = "Expression Casing is not correct, Correct expression is: \"" + e.GetCode(0).Trim() + "\": Auto-Correct Expression?";
                            Main.Migrate.MainManager.WriteInfo(this.Expression + ": Expression \"Casing\" error, Auto correcting to \"" + s + "\"...");
//                            this.ParentBody.PouBase.HasRecentlyChanged = true;
                            this.ExpressionInteractiveNoUIUpdate =s ;
                            if (this.ParentBody.EditorBase == null)//&& !this.ParentBody.PouBase.Loading)
                            {
                                var page = this.ParentBody.GetPage();
                                Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                                var Editor = ParentBody.EditorBase;
                                Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(this.ParentBody.EditorBase));
                                this.ExpressionInteractiveNoUIUpdate = strctVarRef.recordVariableRefrence.Name + "." + strctVarRef.FieldName;
                            }
                            else RelatedGoExpression.RefreshText();   
                        }
                    }
                    var resType = e.getResultType();
                    ExpressionReturnType = resType;
                }
                ParentFbd.VariableManager.Compiler.Token = null;
                var desiredDataType = TypeManager.Instance.GetDataType(ExpectedType);
                bool typeOk;
                if (e != null)
                {
                    typeOk = IsTypeOk(e, expressionReturnType, desiredDataType);
                    ResultExpression = e;
                    ExpressionReturnType = e.getResultType();
                }
                else
                {
                    typeOk = TypeManager.Instance.IsTypeCompatible(ExpressionReturnType, DesiredDataType);
                }

                if (!typeOk)
                {
                    ErrorMessage = "Expression \"" + ExpressionReturnType + "\" is not compatible to type type \" " +
                                   ExpectedType + "\"";
                    return false;
                }
                else// expression is parsed and seems to be ok
                {//Check expression casing

                    if (e is VariableRefrence)
                    {
                        var vr = e as VariableRefrence;
                        //var expressionVM = ParentFbd.VariableManager;
                        //if (this is FBDInputExpression)
                        //{
                        //    var inpExp = this as FBDInputExpression;
                        //    if (inpExp.ControlStrategy!=null)
                        //     expressionVM = inpExp.ControlStrategy.Pou.VariableManager;
                        //}
                        //var v1 = expressionVM.FindVariable(vr.Variable)
                        try
                        {
                            var parts = this.Expression.Split('.');
                            var vName = expression;
                            if (parts.Length>0)
                                vName = parts[0];
                         
                            var variable = vr.Variable;
                            if (variable != null && parts.Length > 0 && vName != variable.Name &&
                                string.Equals(vName, variable.Name, StringComparison.InvariantCultureIgnoreCase))
                            {
                                this.Expression = expression.Replace(vName, variable.Name);
                                var s = "Expression string casing incorrect in : \"" + ParentBody.BodyName + "." +
                                        this.Expression + "\". AutoCorrecting to \""+this.Expression+"\"...";
                                Main.Migrate.MainManager.WriteInfo(s);
                                DialogManager.ShowInfo(s, "Auto Correct Expression String casing");
                                
                                Main.Docking.DesktopManager.Instance.OpenEditor(ParentBody.GetPage(), "", null);
                                var Editor = ParentBody.EditorBase;
                                Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(this.ParentBody.EditorBase));
                            }
                           
                        }
                        catch (Exception e1)
                        {
                            Main.Migrate.MainManager.WriteError(e1);
                        }
                    }
                }
            }
            else
                return false;
            ErrorMessage = "";
            return true;

        }
        public static object expLock = new object(); //add miryousefi 99/03/11
        public virtual bool CheckExpression(out string ErrorMessage)
        {
          lock (expLock)          //add miryousefi 99/03/11 
            {

                try
                {
                    if (ParentFbd == null)
                    {
                        ErrorMessage = "";
                        return true;
                    }
                    if (expression == null || expression.Trim() == "")
                    {
                        ErrorMessage = "Expression can not be empty";
                        return false;
                    }
                    return CheckExpression(Expression, out ErrorMessage);
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                    ErrorMessage = e.Message;
                }
            }
            return false;
        }

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            if(inputPin != null)
                inputPin.AttachTo(fbd, attachType);
            if(outputPin!= null)
                outputPin.AttachTo(fbd, attachType);
            //var monitorPref =PreferencesModel.Instance.GetPreferenceModel(PreferenceSet.Monitoring) as MonitoringPreferencesModel;
            //if (monitorPref == null || monitorPref.AutoCheckEnabled)
            //    CheckExpression();
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            return Expression;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            return Expression;
        }

        public override bool CheckForCopy()
        {
            //Note: Commented for JoharChi's bulk copy purposes :D
            /*BlockDepository.Instance.ExpressionParser.VariableManager = ParentFbd.VariableManager; // ke 860628
            Expression e;
            if (!string.IsNullOrEmpty(expression))
            {
                string parserMessage;
                if (BlockDepository.Instance.ExpressionParser.ParseExpression(this, Expression, out parserMessage, out e))
                {
                    if (e != null)
                        ExpressionReturnType = e.getResultType();
                    ParentFbd.VariableManager.Compiler.Token = null;
                    DataType desiredDataType = TypeManager.Instance.GetDataType(ExpectedType);
                    bool typeOk = e != null ? IsTypeOk(e, ExpressionReturnType, desiredDataType) : TypeManager.Instance.IsTypeCompatible(ExpressionReturnType, DesiredDataType);

                    if (!typeOk)
                        return false;
                }
                else
                    return false;
            }*/
            return true;
        }

        public override bool Check()
        {
            string ErrorMessage;
            if (!CheckExpression(out ErrorMessage))
            {
                AddError(new FBDErrorElement(ErrorMessage, this)
                             {
                                 ErrorWarningType = ErrorWarningTypeEnum.Error,
                                 Description = ErrorMessage
                             });

                Error = true;
                return false;
            }

            if ((this is FBDInputExpression && ((FBDInputExpression)this).OutputPin.OutputLinks.Count==0)||
                (this is FBDOutputExpression && ((FBDOutputExpression)this).InputPin.InputLink == null))
            {
                ErrorMessage = "\"" + this.ContainerFbd.ParentBody.BodyName + "." + this.Expression + "\":" + " FBD Expression Should have at least One Link";
                AddError(new FBDErrorElement(ErrorMessage, this)
                {
                    ErrorWarningType = ErrorWarningTypeEnum.Error,
                    Description = ErrorMessage
                });

                Error = true;
                
            }
            return true;
        }

        public override string ToString()
        {
            return Expression;
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            bool classNameMatched = (devClass == null ||(devClass.Equals("")||devClass.Equals("All")))
                                        ? true
                                        :
                                            ((devClass.Equals("Input") && this is FBDInputExpression) ||
                                             (devClass.Equals("Output") && this is FBDOutputExpression))
                ;
            var result = new List<SearchedProjectItem>();
            if (arg == SearchArg.Tag || arg == SearchArg.All || arg == SearchArg.Variable)
            {
                if (ProjectSearcher.isMatch(Name, txt) && ProjectSearcher.isMatch(TypeName, type) && classNameMatched)
                    result.Add(new SearchedVariableItem(this, relatedNode));
            }
            //else if (this.Expression.Contains(new ))
            return result;
        }
        public override string GetPinVariable(FBDPin pin)
        {
            try
            {
                VariableManager vm = null;
                try
                {
                    vm = ParentFbd.BodyFBD.Editor!=null?ParentFbd.BodyFBD.Editor.BlockInstanceVM:ParentFbd.VariableManager;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                var v = vm.FindVariable(Expression); 
                if (v==null && ResultExpression is StructureVarRefrence)
                {
                    var svr = (StructureVarRefrence) ResultExpression;
                    var v1 =vm.FindVariable(svr.Name);
                    if (v1 is FBInstance)
                    {
                        var fbInstance = (FBInstance) v1;
                        if (fbInstance.InstanceVariableManager != null)
                        {
                            v = fbInstance.InstanceVariableManager.FindVariable(svr.FieldName);
                        }
                    }
                    //else if (v1 != null && v1.Type != null )
                    //{
                    //    var sourceDt = v.Type.SourceDT ;
                    //    DataType dt =null;
                    //    if (sourceDt!= null )
                    //      dt = sourceDt.GetLeafType() ;
                    //    if (dt != null &&dt.BaseType is Struct && v.InitialValueObj is StructValue)
                    //    {
                    //        var strctValue = (StructValue) v.InitialValueObj;
                    //        var strctFieldVal = strctValue.StructValues[svr.FieldName];
                    //        if (strctFieldVal != null)
                    //            return strctFieldVal.StringValue;
                    //    }
                    //}
                }
                if (v != null)
                    return v.DisplayMonitoringValue;
                if (ResultExpression==null)
                    Check();
                if (ResultExpression is StructureVarRefrence)
                {
                    var strct = (StructureVarRefrence) ResultExpression;
                    VariableBase variable = vm.FindVariable(strct.Name);
                    var res = "";
                    if (variable!=null)
                        res = variable.getFieldDisplayText(false, strct.FieldName);
                    return res;
                    //     ParentFbd.BodyFBD.Editor.BlockInstanceVM.FindVariable(strct.Variable
                }
                if (ResultExpression is Constant)
                {
                    return ResultExpression.ToString();
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return null;
        }

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
        }

        #endregion

        [Browsable(false)]
        public override List<VariableBase> getMonitorVars(List<FbdElement> visitedElements)
        {
            //get
            {
                if (visitedElements.IndexOf(this) < 0)
                    visitedElements.Add(this);

                var monitorVar = ActualVariable;
                if (resultExpression is VariableRefrence)
                {
                    var varRef = (VariableRefrence) resultExpression;

                    //if (varRef.Variable != null)
                    //    monitorVar = (Variable)varRef.Variable;
                    //else 
                    if (ContainerFbd!=null && ContainerFbd.VariableManager!=null)
                        monitorVar = (Variable) ContainerFbd.ParentBody.EditorBase.BlockInstanceVM.FindVariable(varRef.Name);
                }
                var vars = new List<VariableBase> ();
                if (monitorVar!=null)
                    vars.Add(monitorVar);
                if (InputPin != null && inputPin.ConnectedLHSPin != null && !visitedElements.Contains(inputPin.ConnectedLHSPin.BlockRefrencePin.Container))
                    vars.AddRange(inputPin.ConnectedLHSPin.BlockRefrencePin.Container.getMonitorVars(visitedElements));
                return vars;
            }
        }

        public override DataType GetVariableTypicalStorage(string varName)
        {
            if (expressionReturnType == null)
                return base.GetVariableTypicalStorage(varName);
            return expressionReturnType;
        }

        public abstract void DisconnectFromAllConnectedPins();

        public override void CopyTo(FbdElement fbdElement)
        {
            try
            {
                base.CopyTo(fbdElement);
                var destExperssion = fbdElement as FBDExpression;
                if(destExperssion == null)
                    return;
                destExperssion.expression = expression;
                if (expressionReturnType==null)
                    this.CheckExpression();
                if (expressionReturnType!=null)
                    destExperssion.expressionReturnType = expressionReturnType.Clone();
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        internal virtual void UpdateDeployOnDeviceStatus(){}

    }


}
