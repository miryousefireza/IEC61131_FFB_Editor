using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.HSENetwork;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using Northwoods.Go;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public abstract class FBDPin : FBDElementBase, IPinBase, ICustomTypeDescriptor //Equal to "Block=>Variable" in plcopen
    {
        #region Fields

        private string documentation = "";
        private EdgeStatus edgeStatus;

        //[NonSerialized]
        private GoFbdPin goFbdPin;

        private string name = ""; //Equal To "formalParameter" in PlcOpen 
        private bool negated;
        
        private FbdElement container;

        private string tag = "";
       
        private List<string> actualTypeDependency = new List<string>();

        #endregion

        #region Properties

        [Browsable(false)]
        public virtual List<string> ActualTypeDependency
        {
            get { return actualTypeDependency; }
            set { actualTypeDependency = value; }
        }

        [Browsable(false)]
        public FbdElement Container
        {
            get { return container; }
            set { container = value; }
        }

        [Browsable(false)]
        public FbdFunctionFunctionBlockBase ContainerBlock
        {
            get { return container is FbdFunctionFunctionBlockBase ? (FbdFunctionFunctionBlockBase)container : null; }
        }

        [Browsable(false)]
        public FbdFunctionFunctionBlockBase ReferredBlock
        {
            get
            {
                if (container is FBDInputExpression)
                    return (container as FBDInputExpression).ReferredBlock;
                else if (container is FbdFunctionFunctionBlockBase)
                    return container as FbdFunctionFunctionBlockBase;
                return null;
            }
        }

        [Browsable(true)]
        [ReadOnly(true)]
        [DisplayName("Name")]
        public override string Name
        {
            get
            {
                if (container != null && (name == null || name.Equals("")))
                    return container.ToString();
                return name;
            }
            set
            {
                name = value;
                if(MainManager.Loading)
                    return;

                if (GoFbdPin != null)
                {
                    GoFbdPin.RefreshPinNameText();
                    GoFbdPin.RefreshTag(); //TODO: remove this line
                }
                UpdateVariable();
            }
        }

        [DynamicBrowsable("IsBooleanFFBPin")]
        public bool Negated
        {
            get
            {           
                return negated;
            }
            set
            {
                negated = value;
                if (GoFbdPin != null)
                {
                    goFbdPin.RefreshNegateStatusVitual();
                }
            }
        }

        [Browsable(false)] //true
        [ReadOnly(false)] //true
        public EdgeStatus EdgeStatus
        {
            get { return edgeStatus; }
            set
            {
                edgeStatus = value;
                if (GoFbdPin != null)
                {
                    goFbdPin.RefreshEdgeStatusVitual();
                }
            }
        }

        [Browsable(false)]
        public GoFbdPin GoFbdPin
        {
            get { return goFbdPin; }
            set { goFbdPin = value; }
        }

        [NonSerialized]
        protected string actualStorage;


        protected DataType actualStorageDT
        {
            get { return TypeManager.Instance.GetDataType(actualStorage); }
        }

        public virtual DataType GetActualStorage(List<FbdFunctionFunctionBlockBase> DependentBlockList)
        {
            return TypicalStorageDatatype;
        }

        [Browsable(true)]
        [ReadOnly(true)]
        public virtual DataType ActualStorage
        {
            get
            {
                //if (container)
                return TypicalStorageDatatype;
            }
        }

        [Browsable(false)]
        public DataType TypicalStorageDatatype
        {
            get { return TypeManager.Instance.GetDataType(TypicalStorage); }
        }

        //private DataType typicalStorage //=TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        //{
        //    get
        //    {
        //        if (Variable == null)
        //            return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        //        if (container is FbdFunctionFunctionBlockBase || container is FBDVariable)
        //            return Variable.Type.SourceDT;
        //        return TypeManager.Instance.GetDataType(actualStorage);
        //    }
        //}
        
        [Browsable(true)]
        public string TypicalStorage
        {
            get
            {
                return container != null ? container.GetVariableTypicalStorage(Name).Name : GenericTypesEnum.ANY.ToString();
            }
        }

        [Browsable(false)]
        public DataType StorageDT
        {
            get { return TypeManager.Instance.GetDataType(TypicalStorage); }
        }

        [Browsable(false)]
        [ReadOnly(false)]
        public string Value
        {
            get
            {
                if (GoFbdPin == null || GoFbdPin.Parent == null)
                    return "";
                if (Container != null)
                    return ContainerBlock.Pou.VariableManager.FindVariable(Name).InitialValue;
                return "";
            }
            set
            {
                if (GoFbdPin == null || GoFbdPin.Parent == null)
                    return;
                if (Container != null)
                    ContainerBlock.Pou.VariableManager.FindVariable(Name).InitialValue = value;
                Tag = value;
            }
        }

        [Browsable(false)]
        [ReadOnly(false)]
        public bool Visible
        {
            get
            {
                if (GoFbdPin == null)
                    return true;
                return GoFbdPin.Visible;
            }
            set
            {
                if (GoFbdPin == null)
                    return;
                goFbdPin.Visible = value;
            }
        }


        [Browsable(false)]
        [ReadOnly(false)]
        public string Tag
        {
            get { return tag; }
            set
            {
                string val;
                try
                {
                    if (value == null || value.Trim() == "")
                    {
                        tag = "";
                        if (GoFbdPin != null)
                            GoFbdPin.RefreshTag();
                        return;
                    }
                    if (value.ToUpper() == "TRUE" || value.ToUpper() == "FALSE")
                        val = value;
                    else if (value.Trim() != "" && isNumber(value))
                    {
                        float fval = Convert.ToSingle(value);
                        var res = Math.Round(fval, 3);// (float)((int)((fval * 100.0) / 100.0));
                        fval = (float) res;
                        val = fval.ToString();
                    }
                    else
                        val = value;
                }
                catch (Exception)
                {
                    //    MainManager.WriteError(e);
                    val = value;
                }
                tag = val;
                if (GoFbdPin != null)
                    GoFbdPin.RefreshTag();
            }
        }
      
        [Logical]
        [DynamicBrowsable("HasDataVar")]
        public short DataRelativeAddress
        {
            get
            {
              
                    return -1;
                
            }
        }

        [Browsable(true)]
        public string Documentation
        {
            get { return documentation; }
            set { documentation = value; }
        }
        public DataVariable RelatedDataVariable
        {
            get
            {
                if (variable is Variable && variable.RelatedDataVar != null)
                {
                    var dataVar = (variable as Variable).RelatedDataVar;
                    var res = dataVar;
                    return res;
                }
                return null;
            }
        }
        [Browsable(false)]
        public virtual FbdOutputPin ConnectedLHSPin
        {
            get { return null; }
        }

        [Browsable(false)]
        public FbdElement ConnectedLHSFBDElement
        {
            get
            {
                FBDElementBase connectedPin_Element = ConnectedLHSPin;
                if (connectedPin_Element == null)
                    return null;
                if (connectedPin_Element is FBDPin)
                    return ((FBDPin)connectedPin_Element).Container;
                if (connectedPin_Element is FbdElement)
                    return connectedPin_Element as FbdElement;

                return null;
            }
        }

        [Browsable(false)]
        public FbdElement ConnectedLHSBlock
        {
            get
            {
                FBDElementBase connectedPin_Element = ConnectedLHSPin;
                if (connectedPin_Element == null)
                    return null;
                if (connectedPin_Element is FbdFunctionFunctionBlockBase)
                    return (FbdFunctionFunctionBlockBase)connectedPin_Element;
                if (connectedPin_Element is FBDPin)
                    return ((FBDPin)connectedPin_Element).Container;
                return null;
            }
        }

        [Browsable(false)]
        public virtual List<FBDElementBase> ConnectedRHSElements
        {
            get { return new List<FBDElementBase>(); }
        }

        [Browsable(false)]
        public virtual List<GraphicalEditorElement> ConnectedElements
        {
            get
            {
                var result = new List<GraphicalEditorElement>();
                foreach (FBDElementBase element in ConnectedRHSElements)
                    result.Add(element);

                if (ConnectedLHSPin != null)
                    result.Add(ConnectedLHSPin);
                return result;
            }
        }

        [Browsable(false)]
        public virtual bool OutputValid
        {
            get { return ((FbdFunctionFunctionBlockBase)Container).OutPutValid; }
        }

        [Browsable(false)]
        public bool IsEvent { get; set; }

        [NonSerialized]//TempKE871020
        private Variable variable;

        [Browsable(false)]
        public VariableBase Variable
        {
            get
            {
                //if (!(container is FbdFunctionFunctionBlockBase) && (container is FBDVariable))
                //    return null;
                if (variable == null)
                    UpdateVariable();
                return variable;
            }
        }
        [Browsable(false)]
        public string DisplayValue
        {
            get
            {
                if (container != null)
                    return container.GetPinVariable(this);
                return null;
            }
        }

        public string MonitoringStatusStr
        {
            get
            {
                if (Variable == null || Variable.MonitoringValueObj == null)
                    return "";
                if (TypicalStorage.StartsWith("DS") && (Variable.MonitoringValueObj is StructValue))
                {
                    var strctVal = (StructValue)Variable.MonitoringValueObj;
                    if (strctVal == null || strctVal.StructValues["Status"] == null)
                        return "";
                    return Variable.getFieldDisplayText(strctVal, "Status");
                }
                return "";
            }
        }

        private void UpdateVariable()
        {
            if (string.IsNullOrEmpty(Name))
            {
                variable = null;
                return;
            }
            if (container is FBDVariable && ParentFbd != null && ParentFbd.VariableManager != null)
                variable = (Variable)ParentFbd.VariableManager.FindVariable(Name);
            if (container is FbdFunctionFunctionBlockBase)
            {
                var fb = container as FbdFunctionFunctionBlockBase;
                if (fb is FbdFunctionBlock && ((FbdFunctionBlock) fb).InstanceVariableManager != null)
                {
                    var vm = ((FbdFunctionBlock) fb).InstanceVariableManager;
                    variable = (Variable) vm.FindVariable(Name);
              //      if (vm.MultipleVar != null
                }
                else if (fb != null && fb.Pou != null)
                    variable = (Variable) fb.Pou.VariableManager.FindVariable(Name);
                if (fb != null)
                    if (/*fb is FBDFunction && */variable == null && fb.Pou != null)
                    {
                        var func = fb;
                        if (func.Pou.VariableManager.MultipleVar != null && func.Pou.VariableManager.MultipleVar.IsMultipleOf(Name))
                        {
                            variable = func.Pou.VariableManager.MultipleVar;
                        }
                    }
            }
            if (container is FBDExpression)
            {
                var fbdExpression = container as FBDExpression;
                if (fbdExpression != null && fbdExpression.ParentFbd != null)
                {
                    if (fbdExpression.ResultExpression is VariableRefrence)
                    {
                        var variableRef = fbdExpression.ResultExpression as VariableRefrence;
                        variable = variableRef.Variable as Variable;// (Variable)fbdExpression.ParentFbd.VariableManager.FindVariable(Name);
                    }
                }
            }
        }
      
        public DataType ReturnType
        {
            get
            {
                return ActualStorage;
            }
        }


        #region ICustomTypeDescriptor Members

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return GetProperties();
        }

        public PropertyDescriptorCollection GetProperties()
        {
            // use new implemented class to get properties
            return DynamicTypeDescriptor.GetProperties(this);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

        #endregion

        
        public enum StatusErrorEnum
        {
          None=4,
            Bad=   0,
            Uncertain = 1,
            Good_NonCascade=2,
        Good_Cascade=3
        }
        public StatusErrorEnum StatusError
        {   get
        {
                if (Variable == null || Variable.MonitoringValueObj == null)
                    return StatusErrorEnum.None;
                if (TypicalStorage.StartsWith("DS") && Variable.MonitoringValueObj is StructValue)
                {
                    var strctVal = (StructValue)Variable.MonitoringValueObj;
                    if (strctVal == null || strctVal.StructValues["Status"] == null)
                        return StatusErrorEnum.None;
                    var statusBits = byte.Parse(strctVal.StructValues["Status"].StringValue);
                     var ba3 = new byte[] {statusBits};
                    var ba = new BitArray(ba3);
                    int Stat = ba[7]?2:0 + (ba[6]?1:0);
/*      <SimpleBitEnumElem fromBit="7" toBit="6">
        <EnumDisplay>
          <EnumElem Value="0" Title="Bad" Selectable="True" />
          <EnumElem Value="1" Title="Uncertain" Selectable="True" />
          <EnumElem Value="2" Title="Good (Non-cascade)" Selectable="True" />
          <EnumElem Value="3" Title="Good (Cascade)" Selectable="True" />*/
                    var linkColor = Color.Black;
                    var res = (StatusErrorEnum) Stat;
                    return res;


                    //return strctVal.StructValues["Status"].StringValue != "192" && strctVal.StructValues["Status"].StringValue != "64";
                }
                return StatusErrorEnum.None;
            
        }
    
    }
        public bool HasStatusError
        {
            get
            {
                return StatusError != StatusErrorEnum.Bad;
            }
        }

        #endregion

        #region Constructors

        protected FBDPin(Fbd fbd, FbdElement pParent, VariableBase pFunctionPinProperty)
            : base(fbd)
        {
            IsEvent = false;
            container = pParent;
            Name = pFunctionPinProperty != null ? pFunctionPinProperty.Name : "";
        }

        protected FBDPin(Fbd fbd, FbdElement pParent, string pPinName)
            : base(fbd)
        {
            IsEvent = false;
            Container = pParent;
            Name = pPinName;
        }

        #endregion

        #region Methods

        #region Save & Load

        public abstract void Save(XmlDocument doc, XmlElement node);

        #endregion

        public override void PreDispose()
        {
            base.PreDispose();
            //container = null;
            goFbdPin = null;
            variable = null;
            tag = null;

        }

        public override void AttachTo(Fbd fbd,AttachType attachType)
        {
            ContainerFbd = fbd;
            Name = name;
            if (variable == null)
                UpdateVariable();
        }

        public override string ToString()
        {
            var blockTag = this.container.Name;
            if (Container is FbdFunctionFunctionBlockBase)
                blockTag = (Container as FbdFunctionFunctionBlockBase).BlockTag;

            var res = blockTag + "." + this.Name;
            return res;
        }

        public void CopyTo(FBDPin dest)
        {
            dest.Documentation = Documentation;
            dest.EdgeStatus = EdgeStatus;
            dest.Name = Name;
            dest.Negated = Negated;
            dest.Tag = Tag;
            dest.IsEvent = IsEvent;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            STCodeStartLine = currentLineNo;
            STCodeStartColumn = currentColNo;

            string code = Container.GetSTName(currentLineNo, currentColNo) + "." + Name;
            if (Negated &&
                TypeManager.Instance.IsSubType(StorageDT.GetLeafType(),
                                               TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_BIT]))
            {
                code = "not (" + code + ")";
            }
            var sl = new StringList {Text = code};
            STCodeEndLine = currentLineNo + sl.Count;
            STCodeEndColumn = currentLineNo + sl[sl.Count - 1].Length;
            return code;
        }


        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            return "";
        }

        [Browsable(false)]
        public override int LocalId
        {
            get { return -1; }
            set { }
        }

        private static bool isNumber(IEnumerable<char> s)
        {
            foreach (var c in s)
            {
                if (char.IsNumber(c) || c == '.')
                    return true;
                return false;
            }
            return true;
        }

        public override bool CheckForCopy()
        {
            var lhsType = ActualStorage;
            var pinDt = TypicalStorageDatatype; //ActualStorage;
            return TypeManager.Instance.IsSubType(lhsType, pinDt);
        }

        public virtual bool Check(out string errorMessage)
        {
            if (string.IsNullOrEmpty(Name) || Name.Trim() == "")
            {
                errorMessage = "Pin Name not valid";
                return false;
            }
            var lhsType = ActualStorage;
            var pinDt = TypicalStorageDatatype; //ActualStorage;
            if (!TypeManager.Instance.IsSubType(lhsType, pinDt))
            {
                errorMessage = Name + ": Input link type \"" + lhsType.Name + "\" invalid (\"" +
                               pinDt.DisplayName + "\" expected)";
                return false;
            }
            var containerFb = this.ContainerBlock as FbdFunctionBlock;
            var isRCBlock = false;
           

            if (containerFb !=null && isRCBlock && (RelatedDataVariable == null || RelatedDataVariable.DataEffectiveAddress < 0) && this.ContainerBlock is FbdFunctionBlock && (this.ContainerBlock as FbdFunctionBlock).Deployed)
            {
                if (RelatedDataVariable == null)
                    errorMessage = "Related DataVariable was not found for \"" + this.Name + "\"";
                else errorMessage = "Invalid Data Address for \"" + this.Name + "\": " + RelatedDataVariable.DataEffectiveAddress;
                return false;
            }
            errorMessage = "";
            return true;
        }

        public override void AddError(string errrorDesc)
        {
            AddError(new FBDErrorElement(errrorDesc, Container));
        }
        #endregion
        [Browsable(false)]
        public FBDPin BlockRefrencePin
        {
            get
            {
                if (container is FBDInputExpression)
                {
                    try
                    {
                        var inputExpression = (FBDInputExpression)container;
                        if (inputExpression.ResultExpression is StructureVarRefrence)
                        {
                            var varRef = (StructureVarRefrence)inputExpression.ResultExpression;
                            var refferredBlock = inputExpression.ReferredBlock;
                        
                            if (refferredBlock!= null)
                            {
                                var outputPin = refferredBlock.getPinByName(varRef.FieldName) as FbdOutputPin;
                                return outputPin ?? this;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                return this;
            }
        }

        [Browsable(false)]
        public override GoObject GoObject
        {
            get 
            {
                return GoFbdPin;
            }
        }
    }
}
