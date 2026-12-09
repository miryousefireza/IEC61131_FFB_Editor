using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableBrowser.VariableType;
using DXS.PCE.Versioning;
using DXS.PCE.VariableManagement;
using ExternalVariable = DXS.PCE.DataTypes.ExternalVariable;
using DXS.PCE.DataTypes.ErrorElements;
using System.Windows.Forms;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDExternalVariable.
    /// </summary>
    [Serializable]
    //public enum ParamReadWriteType
    //{
    //    Read,
    //    Write,
    //}
   // [Serializable]
    public class FBDHybridModbusVariable : FBDInternalVariable
    {
        public FBDHybridModbusVariable(Fbd fbd, GoVariable pGoVar, string pVarName) : base(fbd, pGoVar, pVarName)
        {
            //
            // TODO: Add constructor logic here
            //
        }

        //private ParamReadWriteType paramReadWriteType;

        public ParamReadWriteType ReadWriteType
        {
            get
            {
                if (this.Variable is DataTypes.DataVariable)
                {
                    var dataVar = Variable as DataTypes.DataVariable;
                    if (dataVar != null)
                        return dataVar.ReadWriteType;
                }
                return ParamReadWriteType.Read;//paramReadWriteType;
            }
            set
            {
                if (this.Variable is DataTypes.DataVariable)
                {
                    var dataVar = Variable as DataTypes.DataVariable;
                    if (dataVar != null)
                        dataVar.ReadWriteType = value;
                }
            }
        }

        private string expression;
      
        private DataType expressionReturnType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];

        protected override XmlElement CreateNodeElement(XmlDocument doc)
        {
            return doc.CreateElement("externalVariable");
        }
        [Browsable(false)]
        public ExternalVariable ExternalVariable
        {
            get { return Variable as ExternalVariable; }
        }

        [Logical]
        [DefaultValue("Represents Complex Expressions"), DynamicBrowsable("Formatable")]
        [Editor(typeof(ExternalVariableExpressionEditor), typeof(UITypeEditor))]
        [DisplayName("Expression")]
        public string ExpressionInteractive
        {
            get
            {
                if (ExternalVariable == null)
                    return "";
                return ExternalVariable.ExpressionInteractive;
//                return Expression;
            }
            set
            {
                if (ExternalVariable == null)
                    return;
                ExternalVariable.ExpressionInteractive = value;
                if (value != null && inputPin != null && inputPin.GoFbdPin != null && inputPin.GoFbdPin.Port!=null)
                {
                    this.inputPin.GoFbdPin.Port.Editable = ReadWriteType == ParamReadWriteType.Write;
                    this.inputPin.GoFbdPin.Port.Editable = !this.inputPin.GoFbdPin.Port.Editable;
                }
                //var propChangeEventArgs = new PropertyValueChangedEventArgs(this.);
                //     Main.Migrate.MainManager.propertyGrid_PropertyValueChanged()
            }
        }

        protected override void LoadVariableSpecificParameters(Fbd fbd, XmlNode node)
        {
            base.LoadVariableSpecificParameters(fbd, node);

            XmlNode expNode;
            //expNode = node.Attributes.GetNamedItem("ExternalVarExpression");
            //if (expNode != null)
            //    this.Expression = expNode.Value;
            //var csNameNode = node.Attributes.GetNamedItem("ControlStrategyName");
            //if (csNameNode != null)
            //    this.ControlStrategyName = csNameNode.Value;
            //var readWriteNode = node.Attributes.GetNamedItem("ReadWriteType");
            //if (readWriteNode != null)
            //    ReadWriteType = (ParamReadWriteType)(System.Enum.Parse(typeof(ParamReadWriteType), readWriteNode.Value));
        }

        [Browsable(false)]
        public Variable ResultVariable
        {
            get
            {
                if (ExternalVariable == null)
                    return null;
                return ExternalVariable.ResultVariable;
            }
        }   

        [Browsable(false)]
                public  FbdFunctionBlock ResultFuncionBlock
        {
            get
            {
               
                    return null;                
            }
        }


        //[NonSerialized]
        //public Variable field;
        //[Browsable(false)]
        //public Variable Field
        //{
        //    get { return field; }
        //    set { field = value; }
        //}

         [Browsable(false)]
        public string FieldName
        {
            get
            {
                if (ExternalVariable == null)
                    return "";
                return ExternalVariable.FieldName;
            }
            set
            {
                if (ExternalVariable == null)
                    return ;
                ExternalVariable.FieldName = value;
            }
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            var res = base.GetSTCode(0, 0);
            return res ;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            var v = ResultFuncionBlock;
            var res = base.GetSTName(currentLineNo, currentColNo);
            return res;
        }

        protected override void SaveVariableSpecificParameters(XmlDocument doc, XmlElement nodeElement)
        {
            base.SaveVariableSpecificParameters(doc, nodeElement);
            //XmlHandler.AddAttribute(doc, nodeElement, "ExternalVarExpression", Expression);
            //XmlHandler.AddAttribute(doc, nodeElement, "ControlStrategyName", ControlStrategyName);
//            XmlHandler.AddAttribute(doc, nodeElement, "ReadWriteType", ReadWriteType.ToString());
        }

        //[Browsable(false)]
        //public DataType ExpressionReturnType
        //{
        //    get
        //    {
        //        if (!string.IsNullOrEmpty(Expression) && expressionReturnType == TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY])
        //            CheckExpression();
        //        return expressionReturnType;
        //    }
        //    set { expressionReturnType = value; }
        //}


        [Browsable(false)]
        public Expression ResultExpression
        {
            get
            {
                if (ExternalVariable == null)
                    return null;
                return ExternalVariable.ResultExpression;
            }
        }

        [Browsable(false)]
        [Logical]
        public string Expression
        {
            get
            {
                var extrnVar = Variable as ExternalVariable;
                if (extrnVar==null)
                    return "";
                return extrnVar.Expression;
            }
            set
            {
                
            }
        }

        //protected void CheckExpression()
        //{
        //    string parseMessage;
        //    CheckExpression(out parseMessage);
        //}
     
        //public virtual bool CheckExpression(out string ErrorMessage)
        //{
        //    try
        //    {
        //        if (this.ParentFbd == null)
        //        {
        //            ErrorMessage = "";
        //            return true;
        //        }
        //        if (expression == null || expression.Trim() == "")
        //        {
        //            ErrorMessage = "Expression can not be empty";
        //            return false;
        //        }
        //        return CheckExpression(Expression, out ErrorMessage);
        //    }
        //    catch (Exception e)
        //    {
        //        Main.Migrate.MainManager.WriteError(e);
        //        ErrorMessage = e.Message;
        //    }
        //    return false;
        //}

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
        public override DataType ResultType
        {
            get
            {
                if (Variable==null||Variable.Type==null)
                    return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                if (string.IsNullOrEmpty(FieldName))
                    return Variable.Type.SourceDT;
                else
                {
                    var structDT = Variable.Type.SourceDT.GetLeafType().BaseType as Struct;
                    if (structDT != null && structDT.Fields[FieldName] != null)
                        return structDT.Fields[FieldName].Type.SourceDT;
                }
                return Variable.Type.SourceDT;
            }
        }

        //protected bool CheckExpression(string pExpression, out string ErrorMessage)
        //{
        //    Expression e;
        //    if (ParentFbd == null)
        //    {
        //        ErrorMessage = "";
        //        return true;
        //    }
        //    BlockDepository.Instance.ExpressionParser.VariableManager = this.ControlStrategy.Pou.VariableManager; //ParentFbd.VariableManager; // ke 860628
        //    if ( /*ParentFBD.VariableManager.Compiler.Test(Expression, TKind._expression) ||*/
        //        BlockDepository.Instance.ExpressionParser.ParseExpression(/*this*/ControlStrategy.BodyFbd, pExpression, out ErrorMessage, out e))
        //    {
        //        //if (ParentFBD.VariableManager.Compiler.Token != null)
        //        //    ExpressionReturnType = TypeManager.Instance.getDataType(ParentFBD.VariableManager.Compiler.Token.StorageType);
        //        if (e != null)
        //            ExpressionReturnType = e.getResultType();
        //        ParentFbd.VariableManager.Compiler.Token = null;
        //        var desiredDataType = TypeManager.Instance.GetDataType(ExpectedType);
        //        bool typeOk;
        //        if (e != null)
        //        {
        //            typeOk = IsTypeOk(e, expressionReturnType, desiredDataType);
        //            ResultExpression = e;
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

        [Browsable(false)]
        public VariableManager ExpressionVariableManager
        {
            get
            {
                VariableManager vm = null;
                try
                {
                //    if (IsCSBlock)
                    {
                        return ParentBody.VariableManager;
                    }
                    //else
                    //    vm = ParentFbd.VariableManager;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return vm;
            }

        }
        //private string controlStrategyName;

        

       

        public Variable ResultExternVariable
        {
            get
            {
                if (Variable!=null&&Variable.VarClass == DataTypes.VariableClass.Extern)
                {
                    var extrnVar = Variable as ExternalVariable;
                    if (extrnVar != null)
                    {
                        if (extrnVar.Parameter == null)
                        {
                            var checkErr = "";
                            extrnVar.CheckExpression(out checkErr);
                        }
                        return extrnVar.Parameter;
                    }
                }
                return null;
            }
        }

        public override bool Check()
        {
            var res = base.Check();
            if (this.InputPin.InputLink!=null && this.ReadWriteType == ParamReadWriteType.Read)
            {
                string origMessage = "Read/Write type for Variable \"" + Name + "\" is invalid("+ReadWriteType.ToString()+")";


                string errorMessage = origMessage + ", do you want to correct Read/Write type of \"" + inputPin.RelatedDataVariable + "\" to \"Write\" automatically?";
                var confirm = Builder.CodeGenerator.CodeGenerator.ShowMessageBox(errorMessage, "Correct Read/Write Confirmation", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    this.InputPin.RelatedDataVariable.ReadWriteType = ParamReadWriteType.Write;
                    if (this.ParentBody.EditorBase == null)
                        MainManager.DesktopManager.OpenEditor(this.ParentBody.GetPage(), "", null);
                    this.GoFbdEditorBase.UndoManager.PushAction(new UndoRedo.ForceSaveAction(GoFbdEditorBase));
                }
                else
                {
                    var err =
                        new FBDErrorElement(origMessage, this)
                        {
                            ErrorWarningType = ErrorWarningTypeEnum.Error,
                            Description = origMessage
                        };
                    Error = true;
                    Errors.Add(err);
                    return false;
                }

                
                //var err1 = new FBDErrorElement(errorMessage, this)
                //{
                //    ErrorWarningType = ErrorWarningTypeEnum.Error,
                //    Description = errorMessage
                //};
                //Errors.Add(err);
                //Error = true;
                return false;
            }
            if (this.OutputPin.OutputLinks.Count>0 && this.ReadWriteType == ParamReadWriteType.Write)
            {
                string errorMessage = "Read/Write type for Variable \"" + Name + "\" is invalid(" + ReadWriteType.ToString() + ")";
                var err = new FBDErrorElement(errorMessage, this)
                {
                    ErrorWarningType = ErrorWarningTypeEnum.Error,
                    Description = errorMessage
                };
                Errors.Add(err);
                Error = true;
                return false;
            }
            return res;
        }
    }
    public class FbdHybridModbusRegisterEditor : UITypeEditor
    {
        private IWindowsFormsEditorService wfes;

        public override UITypeEditorEditStyle GetEditStyle(
            ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }

        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            wfes = provider.GetService(
                       typeof(IWindowsFormsEditorService)) as
                   IWindowsFormsEditorService;
            Object valueClone = null;
            if (wfes != null)
            {
                var externalVar = ((FBDExternalVariable)(context.Instance));
                var ExpGen = new frmExpressionGenerator();
                string expr = externalVar.Expression;
                DataType returnType;
                bool isReadable = true;// externalVar.Direction == ExpressionDirection.Input || externalVar.Direction == ExpressionDirection.InOut;
                bool isWritable = true;// externalVar.Direction == ExpressionDirection.Output || externalVar.Direction == ExpressionDirection.InOut;
                if (ExpGen.ConfigExpression("Expression",
                                             externalVar.DesiredDataType, externalVar.ExpressionVariableManager, isReadable, isWritable, ref expr, out returnType))
                {
                    externalVar.Expression = expr;
//                    externalVar.ExpressionReturnType = returnType;
                    externalVar.Type = returnType.Name;
                }
                valueClone = expr != null ? expr.Clone() : "";//To make PropertyGridValue change to fire(It doesnt fire if the value is not changed)
            }
            return valueClone;
        }
        
    }

}