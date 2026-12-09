using System;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning.Propagator;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Versioning;

namespace DXS.PCE.DataTypes
{
    //public class VariableAddress
    //{
    //    private List<uint> LocalIDs;
    //}
    [Serializable]
    public class Variable : VariableBase //,ICustomTypeDescriptor
    {
        #region Constructors

        public Variable(VarCollection parent, string varname)
            : base(parent)
        {
            Name = varname;
        }

        public Variable(VarCollection parent, string varname, string vartype)
            : base(parent, vartype)
        {
            Name = varname;
        }

        public Variable(VarCollection parent)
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
        public bool IsMultipleVar
        {
            get
            {
                return MaxCount > MinCount;
            }
        }

        [Browsable(false)]
        public int MaxCount
        {
            get { return maxCount; }
            set { maxCount = value; }
        }

        public override uint RelativeIndex
        {
            get {
                if (UseRelativeIndexCache && relativeIndexCache != uint.MaxValue)
                {
                    return relativeIndexCache;
                }
                UpdateRelIndexCache();
                return relativeIndexCache;
            }
            set { base.RelativeIndex = value; }
        }

        private void UpdateRelIndexCache()
        {
            try
            {
                var fixedRelIndex = getFixedVarRelIndex();
                if (fixedRelIndex < uint.MaxValue)
                {
                    relativeIndexCache = fixedRelIndex;
                    return;
                }


                var rootFBInstance = RootFBInstance;
                if (MainManager.Loading)
                {
                    {
                        relativeIndexCache = base.RelativeIndex;
                        return;
                    }
                }
                if (rootFBInstance != null && rootFBInstance.VariableManager != null)
                {
                    var rootFBOwnnPou = rootFBInstance.POU;

                    var rootFBContainerPou = ((VariableManager)rootFBInstance.VariableManager).Pou;
                    PouBase decidePou = rootFBInstance.POU;
                        decidePou = rootFBContainerPou;

                    if (rootFBOwnnPou != null)
                    {
                        bool shouldUseFFBRelativeIndex = ((decidePou.UserDefined || FFBBaseRelativeIndex >= 0)) &&
                                                         !(!decidePou.UserDefined && FFBBaseRelativeIndex >= 0);
                        if (shouldUseFFBRelativeIndex)
                        {
                            var v = this;
                            {
                                Variable vv = null;
                                if (vv == null && !v.IsBuiltIn)
                                    vv =
                                        decidePou.VariableManager.FindRecursiveByFullFFBBaseName(v.FullFFBBaseName)
                                        as
                                        Variable;

                                if (vv != null)
                                {

                                    relativeIndexCache = (uint)vv.FFBBaseRelativeIndex;
                                    return;
                                }
                            }
                            relativeIndexCache = (uint)v.FFBBaseRelativeIndex;
                            return;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            relativeIndexCache = base.RelativeIndex;
        }

        [Browsable(false)]
        public int MinCount
        {
            get { return minCount; }
            set { minCount = value; }
        }

        [Browsable(false)]
        public int Multiplicity
        {
            get { return multiplicity; }
            set
            {
                multiplicity = value;
                if (value > 1)
                    ToBeStored = true;
            }
        }

        [Browsable(false)]
        public string Address { get; set; }

        public string Document
        {
            get
            {
                if (Documentation != null)
                    return Documentation.Document;
                return "";
            }
            set { Documentation = new Documentation(value); }
        }


        [RefreshProperties(RefreshProperties.All)]
        [Browsable(false)]
        public bool IsENIENO
        {
            get
            {
                return (Name != null &&
                  (string.Equals(Name, "eno", StringComparison.CurrentCultureIgnoreCase) ||
                   string.Equals(Name, "eni", StringComparison.CurrentCultureIgnoreCase)));
            }
        }

        [Browsable(false)]
        public override TComposition Composition
        {
            get { return Type.Composition; }
        }

        [Browsable(false)]
        public virtual ParameterModel Model
        {
            get
            {
                if (model != ParameterModel.None)
                    return model;
                else
                    switch (VarClass)
                    {
                        case VariableClass.InputEvent:
                        case VariableClass.Input:
                            return ParameterModel.Input;
                        case VariableClass.Output:
                        case VariableClass.OutputEvent:
                            return ParameterModel.Output;
                        case VariableClass.Local:
                            return ParameterModel.Contained;
                        case VariableClass.Temp:
                            return ParameterModel.Contained;
                        case VariableClass.ImplicitLocal:
                            return ParameterModel.Contained;
                        case VariableClass.FunctionBock:
                            return ParameterModel.Contained;
                        default:
                            return ParameterModel.None;
                    }
            }
            set { model = value; }
        }

        [Browsable(false)]
        [ReadOnly(true)]
        public int Size { get; set; }

        [Browsable(false)]
        public string PureMultiVarName
        {
            get
            {
                return getPureMultiVarName(Name);
            }
        }

        [Browsable(false)]
        public string getPureMultiVarName(string varName)
        {
            int w = varName.Length - 1;
            while (char.IsNumber(varName[w]))
            {
                w--;
            }
            string res = varName.Substring(0, w + 1);
            return res;
        }

        private bool isFunctionResultVariable;

        [Browsable((false))]
        public bool IsFunctionResultVariable
        {
            get {
                try
                {
                    if (VariableManager == null || VariableManager.ContainerFBInstance == null || VariableManager.ContainerFBInstance.PouBase == null)
                        return isFunctionResultVariable;
                    var v = ((Variable)VariableManager.ContainerFBInstance.PouBase.VariableManager.FindVariable(this.Name));
                    return v != null ? v.IsFunctionResultVariable : isFunctionResultVariable;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return isFunctionResultVariable;
            }

            set { isFunctionResultVariable = value; }
        }

        [Browsable(false)]
        public override DataType ActualType
        {
            get
            {
                if (!IsFunctionResultVariable)
                    return base.ActualType;
                if (VariableManager.VariableManagerContainer.PouBase != null)
                {
                    var pou = VariableManager.VariableManagerContainer.PouBase;
                    var allbodies = pou.SubBodies;
                    foreach (Body body in allbodies)
                    {
                        if (body is BodyFbd)
                        {
                            var bodyFbd = body as BodyFbd;
                            var f = bodyFbd.FBD.getFunction(Name);
                            if (f != null)
                                return f.ActualOutputDataType;
                        }
                    }
                }
                return base.ActualType;
            }
        }

        private int ffBBaseRelativeIndex = -1;
        [Browsable(false)]
        public int FFBBaseRelativeIndex
        {
            get { return ffBBaseRelativeIndex; }
            set
            {
                ffBBaseRelativeIndex = value;
            }
        }

        //public PouBase RootContainerPou 
        //{
        //    get
        //    {
        //        try
        //        {
        //            if (!(VariableManager is VariableManager))
        //                return null;
        //            var vm = (VariableManager)VariableManager;
        //            if (VariableManager.ContainerFBInstance != null)
        //            {
        //                var rfb = VariableManager.ContainerFBInstance.RootFB;
        //               // if (rfb!=null)
        //                    return rfb.VariableManager.Pou;
        //             //   return 
        //            }
        //            if (vm.Pou != null)
        //                return vm.Pou;
        //        }
        //        catch (Exception e)
        //        {
        //            MainManager.WriteError(e);
        //        }
        //        return null;
        //    }
        //}
        public FBInstance RootFBInstance
        {
            get
            {
                try
                {
                    if (!(VariableManager is VariableManager))
                        return null;
                    var vm = (VariableManager)VariableManager;
                    if (VariableManager.ContainerFBInstance != null)
                    {
                        var rfb = VariableManager.ContainerFBInstance.RootFBInstance;
                        return rfb;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return null;
            }
        }
        [Browsable(false)]
        public int FFBBaseRelativeIndexForceSave
        {
            set
            {
                FFBBaseRelativeIndex = value;
                //if (RootContainerPou != null && RootContainerPou.Body!=null)
                //    CommandManager.Instance.ForceSave(RootContainerPou.Body);
            }
        }

        [Browsable(false)]
        public bool IsExternal
        {
            get
            {
                //return isExternal;
                return this.VarClass == VariableClass.Extern;
            }
            set
            {
                //isExternal = value;
            }
        }

        [Browsable(false)]
        public string ExternalVarExpression
        { get; set; }

        private DataVariable FindRelatedDataVar()
        {
            DataVariable dv;

            if (this.VarCollection != null && VarCollection.VariableManager is VariableManager)
            {
                var vm = VarCollection.VariableManager as VariableManager;
                dv = vm.DataVars.FindVariable(Name + "Data") as DataVariable;
                if (dv == null)
                    dv = vm.DataVars.FindVariable(Name + "DataR") as DataVariable;
                if (dv == null)
                    dv = vm.DataVars.FindVariable(Name + "DataW") as DataVariable;
                return dv;
            }
            return null;

        }
        //[Browsable(true)]
        //[DisplayName("HasDataPersistency")]
        //public bool HasDataPersistencyForPropertyGrid
        //{
        //    get
        //    {
        //        return HasDataPersistency;
        //    }
        //    set
        //    {
        //        HasDataPersistency = value;
        //        //if ()
        //    }
        //}

        //private bool hasDataPersistency;
        //[Browsable(false)]
        //public bool HasDataPersistency
        //{
        //    get
        //    {
        //        return hasDataPersistency;
        //    }
        //    set
        //    {
        //        hasDataPersistency = value;
        //    }
        //}

        [Browsable(false)]
        public DataVariable RelatedDataVar
        {
            get
            {
                if (VarCollection != null && VarCollection.VariableManager is VariableManager)
                {
                    var vm = VarCollection.VariableManager as VariableManager;
                    //var dataVarName = this.Name + "Data";
                    foreach (DataVariable dv in vm.DataVars)
                        if (string.Equals(dv.RelatedVariableName, Name, StringComparison.CurrentCultureIgnoreCase))
                            return dv;
                }
                return null;
            }
        }

        public bool HasDataVar
        {
            get
            {
                    return false;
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
                if (source is Variable)
                {
                    var sourceVar = (Variable)source;
                    Address = sourceVar.Address;
                    Name = source.Name;
                    Size = sourceVar.Size;
                    StorageType = source.StorageType;
                    Unit = source.Unit;
                    Modified = source.Modified;
                    ReadOnly = source.ReadOnly;
                    ExportData = source.ExportData;
                    ExportEvent = source.ExportEvent;
                    multiplicity = sourceVar.Multiplicity;
                    RetentivityType = sourceVar.RetentivityType;
                    minCount = sourceVar.MinCount;
                    Views = sourceVar.Views;
                    maxCount = sourceVar.MaxCount;
                    if (sourceVar.paramDisplayType != null)
                        paramDisplayType = sourceVar.paramDisplayType.Clone();
                    FfbbaseDeclarationIgnore = sourceVar.FfbbaseDeclarationIgnore;
                    IsFunctionResultVariable = sourceVar.IsFunctionResultVariable;
                    Help = sourceVar.Help;
                    FFBBaseRelativeIndex = sourceVar.FFBBaseRelativeIndex;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        protected override void AddXMLSubElements(XmlDocument doc, XmlElement varNode)
        {
            base.AddXMLSubElements(doc,varNode);
        }

        public override void StoreTo(XmlDocument doc, XmlElement node ,bool storeChangedVarsOnly)
        {
            var varNode = doc.CreateElement("variable");
            AddXMLNodeAttributes(doc, varNode);

            AddXMLSubElements(doc, varNode);
            node.AppendChild(varNode);
        }

        protected override void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
        {
            base.AddXMLNodeAttributes(doc,varNode);
//            XmlHandler.AddAttribute(doc, varNode, "retain", Retain.ToString());
            XmlHandler.AddAttribute(doc, varNode, "address", Address);
            XmlHandler.AddAttribute(doc, varNode, "size", Size.ToString());
            XmlHandler.AddAttribute(doc, varNode, "maxCount", MaxCount.ToString());
            XmlHandler.AddAttribute(doc, varNode, "minCount", MinCount.ToString());
            XmlHandler.AddAttribute(doc, varNode, "multiplicity", Multiplicity.ToString());
            XmlHandler.AddAttribute(doc, varNode, "localId", LocalID.ToString());
            XmlHandler.AddAttribute(doc, varNode, "Views", Views.ToString());
            
            if (FFBBaseRelativeIndex >= 0)
                XmlHandler.AddAttribute(doc, varNode, "FFBBaseRelativeIndex", FFBBaseRelativeIndex.ToString());
        }

        public override void LoadFrom(XmlNode parent)
        {
            if (parent.Attributes.GetNamedItem("address")!=null)
                Address = parent.Attributes["address"].Value;
            try
            {
                var attr = parent.Attributes["name"];
                if (!string.IsNullOrEmpty(attr.Value))
                {
                    Name = attr.Value;
                }

                LoadXmlNodeAttributes(parent);
                LoadXmlNodeChildren(parent);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private byte views;

        [Browsable(false)]
        public byte Views
        {
            get
            {
                return views;
            }
            set
            { views = value; }
        }
        protected override void LoadXmlNodeAttributes(XmlNode parent)
        {
            try
            {
                base.LoadXmlNodeAttributes(parent);
                var xmlSize = parent.Attributes.GetNamedItem("size");
                if (parent.Attributes.GetNamedItem("paramDisplayTypeName") != null)
                {
                    paramDisplayType =
                        paramDisplayType =
                        TypeManager.Instance.getParamDisplayTypeByName(
                            parent.Attributes.GetNamedItem("paramDisplayTypeName").Value.ToString());
                }
                if (xmlSize != null)
                {
                    Size = int.Parse(xmlSize.Value);
                }
                bool Retain = false;
                //bool Non 
                var xmlRetain = parent.Attributes.GetNamedItem("retain");
                if (xmlRetain != null)
                {
                    Retain = bool.Parse(xmlRetain.Value);
                }
                if (Retain)
                    RetentivityType = VariableRetentivityType.Static;

                var Persistent = true;
                var xmlPersistant = parent.Attributes.GetNamedItem("persistant");
                if (xmlPersistant != null)
                {
                    Persistent = bool.Parse(xmlPersistant.Value);
                }
                if (Persistent)
                    RetentivityType = VariableRetentivityType.NonVolatile;

                var xmlRetentivityType = parent.Attributes.GetNamedItem("retentivityType");
                if (xmlRetentivityType != null)
                {
                    RetentivityType =
                        (VariableRetentivityType)
                        (System.Enum.Parse(typeof (VariableRetentivityType), xmlRetentivityType.Value));
                }

                var xmlMaxCount = parent.Attributes.GetNamedItem("maxCount");
                if (xmlMaxCount != null)
                {
                    MaxCount = int.Parse(xmlMaxCount.Value);
                }
                
                var xmlMinCount = parent.Attributes.GetNamedItem("minCount");
                if (xmlMinCount != null)
                {
                    MinCount = int.Parse(xmlMinCount.Value);
                }
                
                var xmlMultiplicity = parent.Attributes.GetNamedItem("multiplicity");
                if (xmlMultiplicity != null)
                {
                    Multiplicity = int.Parse(xmlMultiplicity.Value);
                }
                
                var xmlRelIndex = parent.Attributes.GetNamedItem("FFBBaseRelativeIndex");
                if (xmlRelIndex != null)
                {
                    FFBBaseRelativeIndex = int.Parse(xmlRelIndex.Value);
                }
                
                var xmlViews = parent.Attributes.GetNamedItem("Views");
                if (xmlViews != null)
                {
                    Views = byte.Parse(xmlViews.Value);
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        public override string ToString()
        {
            return Name;
        }

        public override bool IsSimilarWith(VariableBase variabe2, bool checkName)
        {
            if (!(variabe2 is Variable))
                return false;
            var var2 = (Variable) variabe2;
            return ((Address == var2.Address) && (Type == var2.Type)) && (Name == var2.Name || !checkName);
        }

        public override VariableBase Clone(VarCollection parent)
        {
            Variable result = new VariableFF(parent);
            result.Import(this);
            return result;
        }

        public override string getDeclarationCode()
        {
            try
            {
                if (Name == null || Name.Trim() == "")
                    return "";

     
                DataType tp = ActualType.GetLeafType().BaseType is GenericType ? Type.SourceDT : ActualType;
                if (tp.getRefrenceCode().ToLower()=="string")
                    return "char " + "  " + Name + "[MAX_VERSION_LEN];\r\n";
                else
                    return tp.getRefrenceCode() + "  " + Name +  ";\r\n";
            }
            catch (Exception e)
            {
                string containerstr = "";
                if (this.VariableManager!=null && this.VariableManager.VariableManagerContainer!=null && this.VariableManager.VariableManagerContainer.PouBase!=null)
                    containerstr = this.VariableManager.VariableManagerContainer.PouBase.Name + ".";
                MainManager.WriteError("GetDeclarationCode for "+ containerstr+Name, e);
            }
            return "";
        }


        public override string getVtypeCode()
        {
            string result = "";
            string resultrefrence = Type.GetRefrenceCode();
            if (resultrefrence.Equals("BOOL", StringComparison.OrdinalIgnoreCase))
            {
                result = "_TI_Boolean";
            }
            else if (resultrefrence.Equals("__int8", StringComparison.OrdinalIgnoreCase) ||
                  resultrefrence.Equals("Integer8", StringComparison.OrdinalIgnoreCase)
              )
            {
                result = "_TI_Integer8";
            }
            else if (resultrefrence.Equals("__int16", StringComparison.OrdinalIgnoreCase)  ||
                    resultrefrence.Equals("Integer16", StringComparison.OrdinalIgnoreCase)
                )
                {
                    result = "_TI_Integer16";
                }

            else if (resultrefrence.Equals("__int32", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("Integer32", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("DINT", StringComparison.OrdinalIgnoreCase)
               )
            {
                result = "_TI_Integer32";
            }
            else if (resultrefrence.Equals("__int64", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("Integer64", StringComparison.OrdinalIgnoreCase)  ||
                    resultrefrence.Equals("LINT", StringComparison.OrdinalIgnoreCase)
               )
            {
                result = "_TI_Integer64";
            }
            else if (resultrefrence.Equals("u_int8", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("Unsigned8", StringComparison.OrdinalIgnoreCase)
               )
            {
                result = "_TI_Unsigned8";
            }
            else if (resultrefrence.Equals("u_int16", StringComparison.OrdinalIgnoreCase) ||
                    resultrefrence.Equals("Unsigned16", StringComparison.OrdinalIgnoreCase) 
                )
            {
                result = "_TI_Unsigned16";
            }

            else if (resultrefrence.Equals("u_int32", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("Unsigned32", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("UDINT", StringComparison.OrdinalIgnoreCase)
               )
            {
                result = "_TI_Unsigned32";
            }
            else if (resultrefrence.Equals("u_int64", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("Unsigned64", StringComparison.OrdinalIgnoreCase) ||
                   resultrefrence.Equals("ULINT", StringComparison.OrdinalIgnoreCase)
               )
            {
                result = "_TI_Unsigned64";
            }
            else if (resultrefrence.Equals("Float", StringComparison.OrdinalIgnoreCase) )
            
            {
                result = "_TI_Float";
            }
            else if (resultrefrence.Equals("TimeValue", StringComparison.OrdinalIgnoreCase) ||
                     resultrefrence.Equals("Time", StringComparison.OrdinalIgnoreCase)
                ) 


            {
                result = "_TI_TimeValue";
            }

            else if (resultrefrence.Equals("TimeDifference", StringComparison.OrdinalIgnoreCase) )
            {
                result = "_TI_TimeDifference";
            }
            else if (resultrefrence.Equals("TIME_OF_DAY", StringComparison.OrdinalIgnoreCase) ||
                resultrefrence.Equals("TimeOfDay", StringComparison.OrdinalIgnoreCase))
            {
                result = "_TI_TimeOfDay";
            }


            return result;
        }
        public override string getVarClassCode()
        {
            string result = "";
            if (VarClass == VariableClass.Input)
                result = "_OU_Input";
            else if (VarClass == VariableClass.Output)
                result = "_OU_Output";
            else if (VarClass == VariableClass.Local)
                result = "_OU_Contained";
            return result;

        }



        public override string getVariableRetentivityType()
        {

            string result = "";
            if (RetentivityType == VariableRetentivityType.NonVolatile)
                result = "_OS_NonVolatile";
            else if (RetentivityType == VariableRetentivityType.Static)
                result = "_OS_Static";
            else /*(VarClass == VariableRetentivityType.Dynamic)*/
                result = "_OS_Dynamic";
            
            return result;

        }

        public override string getReadOnly()
        {
            string result = "false";
            return result;
        }

        public override string getZ_Param_Code()
        {
            return "";

        }


        public override string getZ_CTOR_Code()

        {

            return "";
        }

        public virtual bool Equals(Variable variable)
        {
//            if (variable.Name != null && Name.ToUpper().Replace(" ", "").Replace("_", "") != variable.Name.ToUpper().Replace(" ", "").Replace("_", ""))
//            {
//                return false;
//            }
//            if (Address != variable.Address)
//            {
//                return false;
//            }
//            if (ReadOnly != variable.ReadOnly)
//            {
//                return false;
//            }
//            if (Model != variable.Model)
//            {
//                return false;
//            }
//            if (Size != variable.Size)
//            {
//                return false;
//            }
//            if (StorageType != variable.StorageType)
//            {
//                return false;
//            }
//            if (Unit != variable.Unit)
//            {
//                return false;
            //            }

            if (RelativeIndex != variable.RelativeIndex)
            {
                return false;
            }
            if (variable.Type.ToString() == "OctetStr")
            {
                return (Size == variable.Size);
                //if (Type.Length == variable.Size)
                //    return true;
                //return false;
            }

            if (!Type.Equals(variable.Type))
            {
                return false;
            }
            return true;
        }

        private bool IsInt(string s)
        {
            if (string.IsNullOrEmpty(s))
                return false;
            foreach (char c in s)
            {
                if (!char.IsDigit(c))
                    return false;
                return true;
            }
            return false;
        }

        public bool IsMultipleOf(Variable v)
        {
            try
            {
                var purVarName = "";
                for (int w = v.Name.Length - 1; w >= 0; w--)
                {
                    if (!Char.IsNumber(v.Name[w]))
                    {
                        purVarName = v.Name.Substring(0, w);
                        break;                       
                    }

                }
                if (TypeName == v.TypeName &&
                    Name != null && v.Name != null &&
                    Name != "" && v.Name != "")
                {
                    string s;
                    //if (Name == v.Name)
                    //    return true;
                    //if (Name.StartsWith(v.Name))
                    //{
                    //    s = Name.Remove(0, v.Name.Length);
                    //}
                    //else
                    //{
                    //    s = v.Name.Remove(0, Name.Length);
                    //}
                    //return string.IsNullOrEmpty(s)|| IsInt(s);
                    var b = !string.IsNullOrEmpty(Name)&& string.Equals(purVarName, Name, StringComparison.CurrentCultureIgnoreCase)||Name.StartsWith(purVarName);
                    return b;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return false;
        }
    
        public bool IsMultipleOf(string varName)
        {
            if (string.IsNullOrEmpty(varName))
                return false;
            string s;
            if (Name == varName)
                return true;
            if (varName.Length < this.Name.Length)
                return false;
            if (Name.StartsWith(varName))
            {
                s = Name.Remove(0, varName.Length);
            }
            else
            {
                s = varName.Remove(0, Name.Length);
            }
            return string.IsNullOrEmpty(s) || IsInt(s);
        }

        public void AddMultiple(Variable variable)
        {
            AddMultiple(variable.Name);
        }
        
        public void AddMultiple(string variableName)
        {
            try
            {
                if (!IsMultipleOf(variableName))
                    return;
                string mvName = getPureMultiVarName(variableName);
                if (string.IsNullOrEmpty(mvName)|| mvName == variableName)
                    return;
                int newMultiplicity = int.Parse(variableName.Remove(0, mvName.Length));
                multiplicity = Math.Max(multiplicity, newMultiplicity);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public string GetTooltip()
        {
            var res = "";
            res += "Name=" + this.Name;
            res += "\n Type =" + TypeName;
            if (!string.IsNullOrEmpty(InitialValue))
            res += "\n InitialValue=" + InitialValue;
            return res;
        }

        public static ushort GetWordCount(Variable v)
        {
            try
            {
                var vt = v.ActualType.GetLeafType();
                if (!(vt.BaseType is ElementaryType))
                {
                    //MainManager.WriteInfo("Variable " + v.Name + ":" + vt.Name + " already exists. Aborting add DataVariable");
                    return 0;
                }
                var elementaryType = vt.BaseType as ElementaryType;

            return ElementaryType.GetWordCount(elementaryType);
            }
            catch   (Exception e)
            {
                MainManager.WriteError(e);
            }
            return 0;
        }
        #endregion

        #region Nested type: CustomProperty

        public class CustomProperty
        {
            private readonly bool bReadOnly;
            private readonly bool bVisible = true;
            private readonly string sName = string.Empty;
            private object objValue;

            public CustomProperty(string sName, object value, bool bReadOnly, bool bVisible)
            {
                this.sName = sName;
                objValue = value;
                this.bReadOnly = bReadOnly;
                this.bVisible = bVisible;
            }

            public bool ReadOnly
            {
                get { return bReadOnly; }
            }

            public string Name
            {
                get { return sName; }
            }

            public bool Visible
            {
                get { return bVisible; }
            }

            public object Value
            {
                get { return objValue; }
                set { objValue = value; }
            }
        }

        #endregion

        #region Nested type: CustomPropertyDescriptor

        /// <summary>
        /// Custom PropertyDescriptor
        /// </summary>
        public class CustomPropertyDescriptor : PropertyDescriptor
        {
            private readonly CustomProperty m_Property;

            public CustomPropertyDescriptor(ref CustomProperty myProperty, Attribute[] attrs)
                : base(myProperty.Name, attrs)
            {
                m_Property = myProperty;
            }

            #region PropertyDescriptor specific

            public override Type ComponentType
            {
                get { return null; }
            }

            public override string Description
            {
                get { return m_Property.Name; }
            }

            public override string Category
            {
                get { return string.Empty; }
            }

            public override string DisplayName
            {
                get { return m_Property.Name; }
            }


            public override bool IsReadOnly
            {
                get { return m_Property.ReadOnly; }
            }

            public override Type PropertyType
            {
                get { return m_Property.Value.GetType(); }
            }

            public override bool CanResetValue(object component)
            {
                return false;
            }

            public override object GetValue(object component)
            {
                return m_Property.Value;
            }

            public override void ResetValue(object component)
            {
                //Have to implement
            }

            public override bool ShouldSerializeValue(object component)
            {
                return false;
            }

            public override void SetValue(object component, object value)
            {
                m_Property.Value = value;
            }

            #endregion
        }

        #endregion

        #region Nested type: VariableTypeEditor


        #endregion

    }
}
