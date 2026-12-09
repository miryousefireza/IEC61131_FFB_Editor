using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.DataTypes
{
    //public class VariableAddress
    //{
    //    private List<uint> LocalIDs;
    //}
    [Serializable]
    public class ExternalVariable : Variable //,ICustomTypeDescriptor
    {
        #region Constructors

        public ExternalVariable(VarCollection parent, string varname)
            : base(parent)
        {
            Name = varname;
        }

        public ExternalVariable(VarCollection parent, string varname, string vartype)
            : base(parent, vartype)
        {
            Name = varname;
        }

        public ExternalVariable(VarCollection parent)
            : base(parent)
        {
        }

        #endregion

        #region Fields

        private int maxCount = 1;
        private int minCount = 1;
        protected ParameterModel model;
        private int multiplicity = 1;
        private bool isExternal;

        #endregion

        #region Properties

        [Browsable(false)]
        public override TComposition Composition
        {
            get { return Type.Composition; }
        }
        
        protected void CheckExpression()
        {
            string parseMessage;
            CheckExpression(out parseMessage);
        }

        public Variable ResultExternVariable
        {
            get
            {
                //if (VarClass == DataTypes.VariableClass.Extern)
                //{
                //    var extrnVar = this as ExternalVariable;
                //if (extrnVar != null)
                {
                    if (this.Parameter == null)
                    {
                        var checkErr = "";
                        CheckExpression(out checkErr);
                    }
                    return Parameter;
                }

                return null;
            }
            //}
        }

        private ParamReadWriteType paramReadWriteType;

        public ParamReadWriteType ReadWriteType
        {
            get { return paramReadWriteType; }
            set
            {
                paramReadWriteType = value;
            }
        }
        //        [Browsable(false)]
        //public FbdFunctionBlock ResultFuncionBlock
        //{
        //    get
        //    {
        //        if (ControlStrategy==null|| ControlStrategy.Pou==null||ResultExpression ==null || !(ResultExpression is StructureVarRefrence))
        //            return null;
        //        var structVarRef = ResultExpression as StructureVarRefrence;
        //        var fb = ControlStrategy.BodyFBD.FBD.getBlock(structVarRef.Name);
        //        return fb as FbdFunctionBlock;
        //    }
        //}

        public virtual bool CheckExpression(out string ErrorMessage)
        {
            try
            {
                if (this.VarCollection == null)
                {
                    ErrorMessage = "";
                    return true;
                }
                if (Expression == null || Expression.Trim() == "")
                {
                    ErrorMessage = "Expression can not be empty";
                    return false;
                }
                return CheckExpression(Expression, out ErrorMessage);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                ErrorMessage = e.Message;
            }
            return false;
        }
     

      

        public FbdFunctionBlock ResultFuncionBlock
        {
            get
            {
                    return null;
              
            }
        }


        [Browsable(false)]
        public Variable ResultVariable
        {
            get
            {
                    return null;
                

            }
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
        public string FBName { get; set; }
        
        [Browsable(false)]
        public Variable Parameter { get; set; }

        private string fieldName;
        [Browsable(false)]
        public string FieldName { get
        {
            if (string.IsNullOrEmpty(fieldName))
            {
                var parts = Expression.Split('.');
                if (parts.Length >1)
                    CheckExpression();
            }
            return fieldName;
        }
            set { fieldName = value; }}


        private List<VariableErrorElement> errors = new List<VariableErrorElement>();
        
        [Browsable(false)]
        public List<VariableErrorElement> Errors { get { return errors; } set { errors = value; } }

        protected bool CheckExpression(string pExpression, out string errorMessage)
        {
            Expression e;
            errorMessage = "";
            
                return true;           

        }
        private string expression ="";
        [Browsable(false)]
        [Logical]
        public string Expression
        {
            get { return expression; }
            set
            {
                try
                {
                    if (expression == null)
                        expression = "";

                    expression = value;

                    CheckExpression();
                    //ExternalVarExpression = value;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }

        [Logical]
        [DefaultValue("Represents Complex Expressions"), DynamicBrowsable("Formatable")]
        [Editor(typeof(ExternVariableExpressionEditor), typeof(UITypeEditor))]
        [DisplayName("Expression")]
        public string ExpressionInteractive
        {
            get
            {
                return Expression;
            }
            set
            {
                Expression = value;
                //var propChangeEventArgs = new PropertyValueChangedEventArgs(this.);
                //     Main.Migrate.MainManager.propertyGrid_PropertyValueChanged()
            }
        }

        private DataType expressionReturnType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        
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
        public VariableManager ExpressionVariableManager
        {
            get
            {
                VariableManager vm = null;
                try
                {
                    //    if (IsCSBlock)
                    {
                         return VariableManager as VariableManager;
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
        
        #endregion

        #region Methods

        protected override void setType(string value)
        {
            try
            {
                base.setType(value);
                if (VariableTreeNodeType != null)
                    MainManager.variableBrowser1.RefreshNode(this, VariableTreeNodeType.Node);
                ///TODO: Remove this comment with check of Stack Overflow
                //if (type.InitialValue != null)
                //{
                //    InitialValueObj = type.InitialValue.Clone();
                //    //fInitialValueStr = InitialValueObj.ToString();
                //}
                //else
                //    InitialValue = "";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void Import(VariableBase source)
        {
            try
            {
                base.Import(source);
                if (source is ExternalVariable)
                {
                    var sourceVar = (ExternalVariable)source;
                    this.Expression = sourceVar.Expression;
                    this.ExpressionReturnType = sourceVar.ExpressionReturnType;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected override void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
        {
            try
            {
                base.AddXMLNodeAttributes(doc,varNode);
//            XmlHandler.AddAttribute(doc, varNode, "retain", Retain.ToString());
                XmlHandler.AddAttribute(doc, varNode, "expression", Expression.ToString());
                XmlHandler.AddAttribute(doc, varNode, "ReadWriteType", ReadWriteType.ToString());
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        protected override void LoadXmlNodeAttributes(XmlNode parent)
        {
            try
            {
                base.LoadXmlNodeAttributes(parent);
                if (parent==null||parent.Attributes==null)
                    return;
               
                var expressionNode = parent.Attributes.GetNamedItem("expression");
                if (expressionNode != null)
                {
                    Expression = expressionNode.Value;
                    CheckExpression();
                }
                var readWriteNode = parent.Attributes.GetNamedItem("ReadWriteType");
                if (readWriteNode != null)
                    ReadWriteType = (ParamReadWriteType)(System.Enum.Parse(typeof(ParamReadWriteType), readWriteNode.Value));
                checked
                {
                    
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        
        public override string getDeclarationCode()
        {
            try
            {
                if (Name == null || Name.Trim() == "")
                    return "";

 //               if (type.SourceDT.GetLeafType().Name.ToLower() == "string" && (Name.Equals("_Version") || Name.Equals("TAG_DESC")))
  //                  return "char " + Name + "[255];\r\n";

                DataType tp = ActualType.GetLeafType().BaseType is GenericType ? Type.SourceDT : ActualType;
                return tp.getRefrenceCode() + "  " + Name +  ";\r\n";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        
        #endregion

    }
   
    public class ExternVariableExpressionEditor : UITypeEditor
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
                var externalVar = ((ExternalVariable)(context.Instance));
                var ExpGen = new frmExpressionGenerator();
                string expr = externalVar.Expression;
                DataType returnType;
                bool isReadable = true;// externalVar.Direction == ExpressionDirection.Input || externalVar.Direction == ExpressionDirection.InOut;
                bool isWritable = true;// externalVar.Direction == ExpressionDirection.Output || externalVar.Direction == ExpressionDirection.InOut;
                if (ExpGen.ConfigExpression("Expression",
                                             externalVar.DesiredDataType, externalVar.ExpressionVariableManager, isReadable, isWritable, ref expr, out returnType))
                {
                    externalVar.Expression = expr;
                    externalVar.ExpressionReturnType = returnType;
                    externalVar.TypeName = returnType.Name;
                }
                valueClone = expr != null ? expr.Clone() : "";//To make PropertyGridValue change to fire(It doesnt fire if the value is not changed)
            }
            return valueClone;
        }

    }
}
