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
using System.Windows.Forms;

namespace DXS.PCE.DataTypes
{
    //public class VariableAddress
    //{
    //    private List<uint> LocalIDs;
    //}
    public enum IsDirectEnum
    {
        NotAssigned,
        Direct,
        InDirect
    }
    [Serializable]
    public class DataVariable : Variable //,ICustomTypeDescriptor
    {
        #region Constructors

        public DataVariable(VarCollection parent, string varname)
            : base(parent)
        {
            Name = varname;
        }

        public DataVariable(VarCollection parent, string varname, string vartype)
            : base(parent, vartype)
        {
            Name = varname;
        }

        public DataVariable(VarCollection parent)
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
        
        public bool NotIsBindVariable
        {
            get
            {
                return !IsBindVariable;
            }
        }
        public bool IsBindVariable
        {
            get
            {
                var res = true;
                res = RelatedVariable != null;
                return res;
            }
        }
        [DynamicBrowsable("NotIsBindVariable")]
        public override string InitialValue
        {
            get
            {
                return base.InitialValue;
            }
            set{
                base.InitialValue = value;
            }
        }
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
        private IsDirectEnum isDirect;
        [Browsable(false)]
        public IsDirectEnum IsDirect
        {
            get
            {
                return isDirect;
            }
            set
            {
                isDirect = value;
            }
        }
        [Browsable(true)]
        [DisplayName("IsDirect")]
        [Logical]
        public IsDirectEnum DirectForPropertyGrid
        {
            get
            {
                return IsDirect;
            }
            set
            {
                IsDirect = value;
            }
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

        private ParamReadWriteType paramReadWriteType = ParamReadWriteType.Read;

        [Logical]
        public ParamReadWriteType ReadWriteType
        {
            get { return paramReadWriteType; }
            set
            {
                paramReadWriteType = value;
            }
        }
        public bool Direct
        {
            get
            {
                if (this.IsDirect == IsDirectEnum.Direct)
                    return true;
                if (IsDirect == IsDirectEnum.NotAssigned)
                    return ContainerPou != null && ContainerPou.IsTB;
                return false;
            }
        }
        public ParamReadWriteType UnexpectedReadWriteType
        {
            get
            {
                if (RelatedVariable == null)
                    return ParamReadWriteType.None;
                var unexpectedRWType = ParamReadWriteType.Write;
                switch (RelatedVariable.VarClass)
                {
                    case VariableClass.Input:
                        if (this.Direct )
                            unexpectedRWType = ParamReadWriteType.Read | ParamReadWriteType.ReadWrite;
                        else
                            unexpectedRWType = ParamReadWriteType.Write | ParamReadWriteType.ReadWrite;
                        break;
                    case VariableClass.Output:
                        if (this.Direct)
                            unexpectedRWType = ParamReadWriteType.Write | ParamReadWriteType.ReadWrite;
                        else
                            unexpectedRWType = ParamReadWriteType.Read | ParamReadWriteType.ReadWrite;
                        break;
                    default: unexpectedRWType = ParamReadWriteType.None; ;
                        break;
                }
                return unexpectedRWType;
            }
        }

        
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

        private string controlStrategyName;

        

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

        [TypeConverter(typeof(CSNameEditor))]
        [DisplayName("ControlStrategy")]
        public string ControlStrategyName
        {
            get
            {
                

                return " ";
            }
            set
            {
                controlStrategyName = value;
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
                    if (parts.Length > 1)
                        CheckExpression();
                }
                return fieldName;
            }
            set { fieldName = value; } }

        public string RefferenceName
        {
            get
            {
            //    if (string.IsNullOrEmpty(RelatedFBInstanceName)|| IsFunctionResultVariable)
                    return Name;
            //    else
            //        return RelatedFBInstanceName + "." + Name;
            }
        }


        private List<VariableErrorElement> errors = new List<VariableErrorElement>();

        [Browsable(false)]
        public List<VariableErrorElement> Errors { get { return errors; } set { errors = value; } }
        public override VariableBase Clone(VarCollection varsCollection)

        {
            Variable result = new DataVariable(varsCollection);
            result.Import(this);
            return result;
        }
     
        protected bool CheckExpression(string pExpression, out string errorMessage)
        {
            Expression e;
            errorMessage = "";
              return true;

        }
        private string expression = "";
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

        private short dataAddress = -1;
        [Browsable(true)]
        [DisplayName("Data Address")]
        public short DataAddressForPropertyGrid
        {
            get
            {
                return DataAddress;
            }
            set
            {
                if (value >= 0)
                    DataRelativeAddress = -1;
                DataAddress = value;
                Modified = true;
            }
        }
        private string relatedVariableName;

        [Browsable(false)]
        public string RelatedVariableName
        {
            get { return relatedVariableName; }
            set
            {
                relatedVariableName = value;
            }
        }

        [Browsable(false)]
        public string RelatedFBInstanceName { get; set; }


        [Browsable(false)]
        public Variable RelatedVariable
        {
            get
            {
                if (VarCollection == null || VarCollection.VariableManager==null)
                    return null;
                Variable res;
                var vm = VarCollection.VariableManager;
                if ( !string.IsNullOrEmpty(RelatedFBInstanceName))
                {
                    vm= (((VariableManager)vm).FBInstances.FindVariable(RelatedFBInstanceName) as FBInstance).InstanceVariableManager ;
                }
                res = vm.FindVariable(relatedVariableName) as Variable;
                return res;
            }
        }

        [Browsable(true)]
        [Logical]
    //    [DefaultValue("Represents Complex Expressions"), DynamicBrowsable("Formatable")]
        [Editor(typeof(DataVariableExpressionEditor), typeof(UITypeEditor))]
        [DisplayName("Related Variable Name")]
        public string RelatedVariableNameForPropertyGrid
        {
            get
            {
                if (VarCollection.Parent is InstanceVariableManager)
                {
                    InstanceVariableManager ivm = VarCollection.Parent as InstanceVariableManager;
                    if (ivm.ContainerFBInstance.POU.VariableManager != ivm)
                    {
                        var pouVar = ivm.ContainerFBInstance.POU.VariableManager.FindVariable(Name) as DataVariable;
                        if (pouVar != null && (this.dataAddress != pouVar.DataAddress || this.dataRelativeAddress != pouVar.DataRelativeAddress))
                        {
                            dataAddress = pouVar.DataAddress;
                            DataRelativeAddress = pouVar.DataRelativeAddress;
                            RelatedVariableName = pouVar.RelatedVariableName;
                            var page = this.VariableManager.VariableManagerContainer.PouBase.Body.GetPage();
                            DXS.PCE.Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                            page.Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(null));
                        }

                    }
                }
                return RelatedVariableName;
            }
            set
            {
                RelatedVariableName = value;
            }
        }

        public short DataEffectiveAddress
        {
            get
            {
                if (DataAddress < 0 && DataRelativeAddress < 0)
                    return -1;

                //if (VarCollection.Parent is InstanceVariableManager)
                //{
                //    InstanceVariableManager ivm = VarCollection.Parent as InstanceVariableManager;
                //    var resdataAddress = -1;
                //    if (ivm.ContainerFBInstance.POU.VariableManager != ivm)
                //    {
                //        var pouVar = ivm.ContainerFBInstance.POU.VariableManager.FindVariable(Name) as DataVariable;
                //        if (pouVar != null && (this.dataAddress != pouVar.DataAddress || pouVar.DataRelativeAddress >= 0))
                //        {
                //            resdataAddress = pouVar.DataAddress;
                //            DataRelativeAddress = pouVar.DataRelativeAddress;
                //            RelatedVariableName = pouVar.RelatedVariableName;
                //            //var page = this.VariableManager.VariableManagerContainer.PouBase.Body.GetPage();
                //            //DXS.PCE.Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                //            //page.Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(null));

                //        }
                //    }
                //}
                if (this.VariableManager.ContainerFBInstance != null && this.VariableManager.ContainerFBInstance.DataAddress >= 0 && DataRelativeAddress >= 0)
                    return (short)(this.VariableManager.ContainerFBInstance.DataAddress + DataRelativeAddress);
                return DataAddress;
            }
        }

        [Browsable(false)]
        public short DataAddress
        {
            get
            {
                if (VarCollection.Parent is InstanceVariableManager)

                {
                    InstanceVariableManager ivm = VarCollection.Parent as InstanceVariableManager;
                    var resdataAddress = -1;
                    if (ivm.ContainerFBInstance.POU.VariableManager != ivm)
                    {
                        if (!ivm.ContainerFBInstance.POU.UndoManager.IsEmpty() || ivm.ContainerFBInstance.POU.HasRecentlyChanged || (ivm.ContainerFBInstance.RelatedBlock!=null && ivm.ContainerFBInstance.RelatedBlock.IsNewBlock))
                        {

                            var pouVar = ivm.ContainerFBInstance.POU.VariableManager.FindVariable(Name) as DataVariable;
                            if (pouVar != null && (this.dataAddress != pouVar.DataAddress || pouVar.DataRelativeAddress >= 0))
                            {
                                resdataAddress = pouVar.DataAddress;
                                DataRelativeAddress = pouVar.DataRelativeAddress;
                                RelatedVariableName = pouVar.RelatedVariableName;
                                //var page = this.VariableManager.VariableManagerContainer.PouBase.Body.GetPage();
                                //DXS.PCE.Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                                //page.Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(null));

                            }
                        }
                      }
                }
                if (dataAddress == -1 && DataRelativeAddress >= 0)
                {
                    if (this.VariableManager.ContainerFBInstance != null && this.VariableManager.ContainerFBInstance.DataAddress >= 0)
                        return (short)(this.VariableManager.ContainerFBInstance.DataAddress + DataRelativeAddress);
                }
                return dataAddress;
            }
            set
            {
                dataAddress = value;
            }
        }
        public override uint RelativeIndex
        {
            get
            {
                if (DataRelativeAddress >= 0)
                    relativeIndex= (uint)DataRelativeAddress;
                else if (DataAddress >= 0)
                    relativeIndex = (uint)DataRelativeAddress;
                return base.RelativeIndex;
            }

            set
            {
                base.RelativeIndex = value;
            }
        }
        private int dataRelativeAddress = -1;

        [Browsable(true)]
        [DisplayName("Relative Data Address")]
        [Logical]
        public int RelativeDataAddressForPropertyGrid
        {
            get
            {
                return DataRelativeAddress;
            }
            set
            {
                if (value >= 0)
                    DataAddress = -1;
                DataRelativeAddress = value;
            }
        }
        [Browsable(false)]
        public int DataRelativeAddress
        {
            get
            {
                return dataRelativeAddress;
            }
            set
            {
                dataRelativeAddress = value;
            }
        }
        private bool isPersistData = false;

        [Browsable(true)]
        [DisplayName("Is Persistent Data")]
        [Logical]
        public bool IsPersistData
        {
            get {
                if (Name.ToLower().Contains("persist"))
                    isPersistData = true;
                if (this.VariableManager is InstanceVariableManager)
                {
                    var vm = this.VariableManager as InstanceVariableManager;
                    var pouVar = vm.ContainerFBInstance.POU.VariableManager.FindVariable(this.Name) as DataVariable;
                    if (pouVar!=null)
                        isPersistData |= pouVar.IsPersistData; 
                }

                return isPersistData; }
            set { isPersistData = value; }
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
                var srcDV = (DataVariable)source;
                if (srcDV == null)
                    return;
                this.DataAddress = srcDV.DataAddress;
                this.DataRelativeAddress = srcDV.DataRelativeAddress;
                this.RelatedVariableName= srcDV.RelatedVariableName;
                this.IsPersistData = srcDV.IsPersistData;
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
                XmlHandler.AddAttribute(doc, varNode, "controlStrategyName", ControlStrategyName);
                XmlHandler.AddAttribute(doc, varNode, "expression", Expression.ToString());
                XmlHandler.AddAttribute(doc, varNode, "ReadWriteType", ReadWriteType.ToString());
                XmlHandler.AddAttribute(doc, varNode, "DataAddress", DataAddress.ToString());
                XmlHandler.AddAttribute(doc, varNode, "DataRelativeAddress", DataRelativeAddress.ToString());
//                XmlHandler.AddAttribute(doc, varNode, "RelativeVariable", RelatedVariableName.ToString());
                XmlHandler.AddAttribute(doc, varNode, "RelatedVariableName", RelatedVariableName!=null? RelatedVariableName.ToString():"");
                XmlHandler.AddAttribute(doc, varNode, "isDirect", IsDirect.ToString());
                XmlHandler.AddAttribute(doc, varNode, "isPersistData", IsPersistData.ToString());
                XmlHandler.AddAttribute(doc, varNode, "relatedFBInstanceName", RelatedFBInstanceName==null?"": RelatedFBInstanceName.ToString());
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
                var csNameNode = parent.Attributes.GetNamedItem("controlStrategyName");
                if (csNameNode!=null)
                    ControlStrategyName = csNameNode.Value;
                var expressionNode = parent.Attributes.GetNamedItem("expression");
                if (expressionNode != null)
                {
                    Expression = expressionNode.Value;
                    CheckExpression();
                }
                var readWriteNode = parent.Attributes.GetNamedItem("ReadWriteType");
                if (readWriteNode != null)
                    ReadWriteType = (ParamReadWriteType)(System.Enum.Parse(typeof(ParamReadWriteType), readWriteNode.Value));

                var dataAddressAttr = parent.Attributes.GetNamedItem("DataAddress");
                if (dataAddressAttr==null)
                dataAddressAttr = parent.Attributes.GetNamedItem("ModbusAddress");
                if (dataAddressAttr != null)
                {
                    short w = -1;
                    if (short.TryParse(dataAddressAttr.Value.ToString(), out w))
                        dataAddress = w;
                }
                var dataRelativeAddressAttr = parent.Attributes.GetNamedItem("DataRelativeAddress");
                if (dataRelativeAddressAttr != null)
                {
                    this.DataRelativeAddress = int.Parse(dataRelativeAddressAttr.Value);
                }
                checked
                {
                    
                }
                var relatedVariableNameAttr = parent.Attributes.GetNamedItem("RelatedVariableName");
                if (relatedVariableNameAttr != null)
                {
                    RelatedVariableName = relatedVariableNameAttr.Value;
                }

                var isDirectAttr = parent.Attributes.GetNamedItem("isDirect");
                if (isDirectAttr != null)
                {
                    IsDirect = (IsDirectEnum)System.Enum.Parse(typeof(IsDirectEnum), isDirectAttr.Value.ToString());
                }

                var isPersistDataAttr = parent.Attributes.GetNamedItem("isPersistData");
                if (isPersistDataAttr != null)
                {
                    IsPersistData    = bool.Parse( isPersistDataAttr.Value.ToString());
                }
                
                var relatedFBInstanceNameAttr = parent.Attributes.GetNamedItem("relatedFBInstanceName");
                if (relatedFBInstanceNameAttr != null)
                {
                    RelatedFBInstanceName = relatedFBInstanceNameAttr.Value.ToString();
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
                if (tp.BaseType is GenericType && RelatedVariable!=null)
                {
                    tp = this.RelatedVariable.ActualType;
                }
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
    public class DataVariableExpressionEditor : UITypeEditor
    {
        private readonly ListBox list = new ListBox();
        private IWindowsFormsEditorService wfes;

        public override UITypeEditorEditStyle GetEditStyle(
            ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.DropDown;
        }

        private static void cbVariableTypeChange(Object Sender, EventArgs _e1)
        {
            var v = ((Control)Sender).Tag as Variable;
            if (v != null)
#if !HISTT//2
                if (v.Type != null && v.Type.InitialValue != null)
                {
                    v.InitialValueObj = v.Type.InitialValue.Clone();
                    //fInitialValueStr = InitialValueObj.ToString();
                }
                else
#endif
                    v.InitialValue = "";
        }

        private void EditVariable(Variable variable, ref object vaiableNewTypeName)
        {
            if (variable == null || !variable.Editable || !(variable is DataVariable))
                return;

            if (list.SelectedItem != null)
            {
                DataVariable dvariable = variable as DataVariable;
                if (list.SelectedItem.ToString().ToLower() == "None".ToLower())
                {
                    
                    dvariable.RelatedVariableName = "";
                    return;
                }
                var selectedVar = (Variable)list.SelectedItem;


                dvariable.RelatedVariableName = selectedVar.Name;
            }
        }

        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            wfes = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
            if (wfes != null)
            {
                Variable variable = null;
                if (context.Instance is Variable)
                    variable = context.Instance as DataVariable;
                else return list;

                list.DoubleClick += listBox1_DoubleClick;
                list.Click += listBox1_DoubleClick;
                list.Items.Clear();
                list.Tag = variable;
          
                var vm = variable.VariableManager as VariableManager;
                list.Items.Add("None");
                if (vm == null)
                    return list;
                foreach (Variable variable1 in vm.AllVars)
                {
                        list.Items.Add(variable1);
                }

                if (variable != null)
                    list.SelectedIndex = list.Items.IndexOf(variable.Type.SourceDT.Name);
                //list.
                list.Sorted = true;

                wfes.DropDownControl(list);

                if (context.Instance is Variable)
                    EditVariable(context.Instance as Variable, ref value);
     
                //                    if (list.SelectedItem != null)
                //                    {
                //                        string dtName = (string) list.SelectedItem;
                //                        DataType dt = TypeManager.Instance.GetDataType(dtName.Trim());
                //                        value = new Derived(dt.Name);
                //                        v.TypeName = dt.Name;
                //                        v.InitialValue = dt.InitialValue.ToString();
                //
                //                        BlockDepository.PropagateRetypeVariableToBlockInstance(v, dtName);
                //                    }
            }

            return value;
        }


        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            if (wfes != null)
                wfes.CloseDropDown();
        }
    }
}
