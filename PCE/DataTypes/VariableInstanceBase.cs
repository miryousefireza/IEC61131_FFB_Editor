using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.Builder;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableBrowser.VariableType;
using DXS.PCE.VariableManagement;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using DXS.PCE.Versioning;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class VariableInstanceBase //: IComparable///:IVariable
    {
    //    #region Constructors

    //    protected VariableInstanceBase(VarCollection vc, string name, string baseTypeName)
    //    {
            
    //        varCollection = vc;
    //        this.name = name;
    //        relativeIndex = 65535;
    //        TypeName = baseTypeName;
    //        Name = name;
    //    }

    //    protected VariableInstanceBase(VarCollection parent, string dataTypeName)
    //    {
           
    //        varCollection = parent;
    //        //if (varCollection != null && varCollection.ContainerVariableManager != null)
    //        //    this.relativeIndex = varCollection.VariableManager.getMaxRelativeIndex() + 1;
    //        //else
    //        relativeIndex = 65535;
    //        SetTypeVariable(dataTypeName);
    //    }

    //    protected VariableInstanceBase(VarCollection parent)
    //    {
            
    //        varCollection = parent;
    //        //if (varCollection != null && varCollection.VariableManager != null)
    //        //    this.relativeIndex = varCollection.VariableManager.getMaxRelativeIndex() + 1;
    //        //else
    //        relativeIndex = 65535;
    //        SetTypeVariable(ElementaryTypesEnum.BOOL.ToString());

    //    }

    //    public void Attach(VarCollection varCollection)
    //    {
    //        this.varCollection = varCollection;
    //    }
    //    public void Detach()
    //    {
    //        varCollection = null;
    //    }
    //    #endregion

    //    #region Fields

    //    private Value initialValue;
    //    private bool isBuiltIn;
    //    private string name;
    //    protected ParamDisplayType paramDisplayType;
    //    private bool persistent = true;
    //    protected uint relativeIndex = 0;// int.MaxValue;
    //    private int localID = -1;

    //    private Guid guid = Guid.Empty;

    //    public Guid Guid
    //    {
    //        get
    //        {
    //            if (guid == Guid.Empty)
    //                guid = Guid.NewGuid();
    //            return new Guid();
    //        }
    //    }

    //    public int ExistingLocalID
    //    {
    //        get
    //        {
    //            return localID;
    //        }
    //    }

    //    public int LocalID
    //    {
    //        get {
    //            if (localID == -1 && VariableManager!=null)
    //                localID = (int)VariableManager.getNewID();
    //            return localID;
    //            }
    //        set
    //        {
    //            localID = value;
    //        }
    //    }

    //    private string typeName;

    //    [NonSerialized]
    //    private Derived derivedType;

    //    [Browsable(false)]
    //    public Derived Type
    //    {
    //        get
    //        {
    //            if (derivedType == null)
    //                derivedType = new Derived(typeName);
    //            return derivedType;
    //        }
    //    }

    //    protected virtual void setType(string value)
    //    {
    //        typeName = value;
            
    //    }

    //    private VarCollection varCollection;
    //    private bool modified;
    //    private string help = "";

    //    [NonSerialized]
    //    private VariableTreeNodeType variableTreeNodeType;

    //    #endregion

    //    #region Properties

    //    [Browsable(false)]
    //    public bool IsBuiltIn
    //    {
    //        get
    //        {
    //            if (Name == "ENI" || Name == "ENO")
    //                return true;
    //            return isBuiltIn;
    //        }
    //        set
    //        {
    //            isBuiltIn = value;
    //        }
    //    }

    //    [Browsable(false)]
    //    public bool Editable
    //    {
    //        get
    //        {
    //            if (IsBuiltIn)
    //                return false;
    //            return editable;
    //        }
    //        set { editable = value; }
    //    }

    //    [Browsable(false)]
    //    public ParamDisplayType ParamDisplayType
    //    {
    //        get
    //        {
    //            if (paramDisplayType == null && Type.SourceDT != null && Type.SourceDT.ParamDisplayType != null)
    //                paramDisplayType = Type.SourceDT.ParamDisplayType;
    //            return paramDisplayType;
    //        }
    //        set
    //        {
    //            paramDisplayType = value;
    //        }
    //    }

    //    [Browsable(false)]
    //    public VariableTreeNodeType VariableTreeNodeType
    //    {
    //        get { return variableTreeNodeType; }
    //        set { variableTreeNodeType = value; }
    //    }

    //    [Browsable(false)]
    //    public VariableManagerBase VariableManager
    //    {
    //        get { return varCollection!=null?varCollection.VariableManager:null; }
    //    }

    //    [Browsable(true)]
    //    [Variable]
    //    [Editor(typeof(VariableTypeEditor), typeof(UITypeEditor))]
    //    [DynamicReadonly("IsENIENO")]
    //    public virtual string TypeName
    //    {
    //        get { return typeName; }
    //        set
    //        {
    //            typeName = value;
    //            if (derivedType != null)
    //                derivedType.Name = value;
    //            if (VariableTreeNodeType != null)
    //                MainManager.Instance.variableBrowser1.RefreshNode(this, VariableTreeNodeType.Node);
    //        }
    //    }

    //    [Browsable(false)]
    //    public string DisplayTypeName
    //    {
    //        get
    //        {
    //            if (Type != null)
    //                return Type.SourceDT.DisplayName;
    //            return "";
    //        }
    //    }

    //    [Browsable(false)]
    //    public Documentation Documentation { get; set; }

    //    [Browsable(false)]
    //    public string FullFFBBaseName
    //    {
    //        get
    //        {
    //            try
    //            {
    //                if (VarClass == VariableClass.StaticLocal || FfbbaseDeclarationIgnore || Name == "Attributes" || Name == "MODE_BLK")
    //                    return Name;
    //                if (VariableManager != null && VariableManager.ContainerFBInstance != null)
    //                {
    //                    string prefix;
    //                    if (VariableManager.ContainerFBInstance.RelatedBlock is FbdFunctionBlock &&
    //                        ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).Deployed)
    //                        prefix = "";
    //                    else
    //                        prefix = VariableManager.ContainerFBInstance.FullFFBBaseName;
    //                    return (prefix == "") ? name : prefix + "_" + name;
    //                }
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return Name;
    //        }
            
    //    }

    //    [Browsable(false)]
    //    public string FullFFBBaseNameForSmart
    //    {
    //        get
    //        {
    //            return getLength32(FullFFBBaseNameForSmartOld);
    //        }
    //    }
        
    //    [Browsable(false)]
    //    public string FullExportedNameForSmart
    //    {
    //        get
    //        {
    //            return getLength32(FullFFBBaseNameForSmartOld + "_Exported");
    //        }
    //    }

    //    [Browsable(false)]
    //    public string FullFFBBaseNameForSmartOld
    //    {
    //        get
    //        {
    //            try
    //            {
    //                if (VarClass == VariableClass.StaticLocal || FfbbaseDeclarationIgnore || Name == "Attributes" || Name == "MODE_BLK")
    //                    return Name;
    //                if (VariableManager != null && VariableManager.ContainerFBInstance != null)
    //                {
    //                    string prefix;
    //                    if (VariableManager.ContainerFBInstance.RelatedBlock is FbdFunctionBlock &&
    //                        ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).Deployed)
    //                        prefix = ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).BlockTag;
    //                    else
    //                        prefix = VariableManager.ContainerFBInstance.FullFFBBaseNameForSmartOld;
    //                    return (prefix == "") ? name : prefix + "_" + name;
    //                }
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return Name;
    //        }
            
    //    }

    //    [Browsable(false)]
    //    public string LongNameForDalUniqueness
    //    {
    //        get
    //        {
    //            string longName = "";
    //            try
    //            {

    //                if (VariableManager.ContainerFBInstance.RootFB != null)
    //                    longName = VariableManager.ContainerFBInstance.RootFB.BlockTag + " : " + FullFFBBaseName;
    //                else
    //                    longName = FullFFBBaseName;
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return longName;
    //        }

    //    }

    //    public static string getLength32(string s)
    //    {
    //     if (string.IsNullOrEmpty(s)|| s.Length>=32)
    //         return s;

    //        string res = s;
    //        res = res + "                                ".Substring(0, 32 - res.Length);
    //        return res;
         
    //    }
    //    public string FFBDisplayNameLength32
    //    {
    //        get
    //        {
    //            string res = FullFFBBaseName;
    //          //  return res;
    //            res = res+ "                                ".Substring(0, 32 - res.Length) ;
    //            return res;
    //        }
    //    }

    //    public string FFBDisplayName
    //        {
    //            get
    //            {
    //                string ffbDisplayName = FullFFBBaseName;
    //                try
    //                {
    //                    if(ffbDisplayName.Length > 32)
    //                        ffbDisplayName = ffbDisplayName.Substring(0, 28) +RelativeIndex;//+ getId(true);
    //                }
    //                catch (Exception e)
    //                {
    //                    MainManager.WriteError(e);
    //                }
    //                return ffbDisplayName;
    //            }
    //        }
    //    public int getId(bool ffb)
    //    {
    //        try
    //        {
    //            if(!ffb)
    //                return localID;
    //            if (localID < 0)
    //            {
    //                if(VariableManager == null)
    //                    return localID;
    //                string rootPou = getRootPou();
                
    //                InstanceVariablesId instanceVariablesId = InstanceVariablesId.getAndCreateInstance(rootPou);
    //                if (instanceVariablesId == null)
    //                    return localID;
    //                var v = instanceVariablesId.get(
    //                    FullFFBBaseName);
    //                if (v!=null)
    //                    localID = v.Id;
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            MainManager.WriteError(e);
    //        }
    //        return localID;

    //    }

    //    private uint getRelativeIndex()
    //    {
    //        if (relativeIndex == uint.MaxValue)
    //        {
    //            if (VariableManager == null)
    //                return relativeIndex;
    //            string rootPou = getRootPou();

    //            InstanceVariablesId instanceVariablesId = InstanceVariablesId.getAndCreateInstance(rootPou);
    //            if (instanceVariablesId == null)
    //                return relativeIndex;
    //            relativeIndex =
    //                instanceVariablesId.get(
    //                    FullFFBBaseName).RelativeIndex;
    //        }
    //        return relativeIndex;
    //    }

    //    private string getRootPou()
    //    {
    //        string rootPou = (VariableManager.ContainerFBInstance != null && this.VariableManager.ContainerFBInstance.RootFB != null)
    //                           ? VariableManager.ContainerFBInstance.RootFB.PouName
    //                           : "";
    //        return rootPou;
    //    }

    //    public void setId(int ID)
    //    {
    //        localID = ID;
    //    }
        
    //    [ReadOnly(true)]
    //    [Browsable(true)]
    //    [Editor(typeof(VariableNameEditor), typeof(UITypeEditor))]
    //    public virtual string Name
    //    {
    //        get { return name; }
    //        set
    //        {
    //            CheckAndSetName(value, true);
    //        }
    //    }

    //    [Browsable(false)]
    //    public string DisplayName
    //    {
    //        get
    //        {
    //            string res = Name;

        //            if (res.Length > 8 && res.Substring(0, 9) == DataType.BRAND_NAME)
    //                res = res.Remove(0, 9);
    //            return res;
    //        }
    //    }

    //    [Browsable(false)]
    //    public virtual DataType ActualType
    //    {
    //        get
    //        {
    //            if (varCollection.VariableManager != null &&
    //                varCollection.VariableManager.VariableManagerContainer is FBInstance)
    //            {
    //                var fbi = (FBInstance) varCollection.VariableManager.VariableManagerContainer;
    //                if (fbi.RelatedBlock != null && fbi.RelatedBlock.getPinByName("Name") != null && (fbi.RelatedBlock.getPinByName("Name") is FbdOutputPin || fbi.RelatedBlock.getPinByName("Name").ConnectedLHSPin!=null))
    //                    return ((FBInstance)varCollection.VariableManager.VariableManagerContainer).getFieldActualType(name);
    //            }
    //            return Type.SourceDT;
    //        }
    //    }

    //    [Browsable(false)]
    //    public Value InitialValueObj
    //    {
    //        get
    //        {
    //            if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
    //                VariableManager.ContainerFBInstance.RelatedBlock != null &&
    //                VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
    //                VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
    //            {
    //                return new LiteralValue("True");
    //            }
    //            if (initialValue != null)
    //                return initialValue;
    //            if (Type.InitialValue == null)
    //                return null;
    //            initialValue = Type.InitialValue.Clone();
    //            return initialValue;
    //            //		return Type.InitialValue; // ke841221
    //        }
    //        set
    //        {
    //            initialValue = value;
    //            if (value is StructValue)
    //            {
                 
    //                var sv = value as StructValue;
    //                BaseType sourceBT = Type.SourceDT.GetLeafType().BaseType;
    //                if (sourceBT is Struct)
    //                {
    //                    var sdt = sourceBT as Struct;
    //                    foreach (StructValueItem svi in sv.StructValues)
    //                    {
    //                        try
    //                        {
    //                            if (sdt.Fields[svi.FieldName] == null)
    //                                continue;
    //                            if (svi.Value != null)
    //                                sdt.Fields[svi.FieldName].InitialValueObj = svi.Value;
    //                            else
    //                                sdt.Fields[svi.FieldName].InitialValue = svi.StringValue;
    //                        }
    //                        catch (Exception e)
    //                        {
    //                            MainManager.WriteError(e);
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    internal string getDisplayValue(Value initialVal)
    //    {
    //        string val = getDisplayText(initialVal);
    //        if (Type.SourceDT.BaseType is Struct)
    //        {
    //            var st = ((Struct)Type.SourceDT.BaseType);
    //            if (initialVal == null || !(initialVal is StructValue))
    //                return val;
    //            foreach (Variable field in st.Fields)
    //                if (field.Name.ToUpper() == "VALUE" && val != null)
    //                {
    //                    val = getFieldDisplayText(field.Name);
    //                }
    //        }
    //        return val;

    //    }
    //    public string DisplayValue
    //    {
    //        get
    //        {
    //            return getDisplayValue(InitialValueObj);
    //        }
    //    }
    //    public string InitialValue
    //    {
    //        get
    //        {
    //            try
    //            {
    //                if (Name == "ENI" && VariableManager!=null && VariableManager.ContainerFBInstance != null &&
    //                    VariableManager.ContainerFBInstance.RelatedBlock != null &&
    //                    VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
    //                    VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
    //                {
    //                    return "True";
    //                }
    //                string res = "";
    //                if (initialValue == null && Type != null && Type.InitialValue != null)
    //                    res = Type.InitialValue.ToString();
    //                else if (initialValue != null)
    //                {
    //                    res = initialValue.ToString();
    //                }
    //                return res;
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return "";
    //        }
    //        set
    //        {
    //            //              modified = true;

    //            if (value == "")
    //            {
    //                //    fInitialValueStr = value;
    //                InitialValueObj = null;
    //                return;
    //            }
    //            Var_initialization v = getInitialValueObj(value);
    //            if (v != null)
    //                if (CheckInitialValue(value, v))
    //                {
    //                    //  fInitialValueStr = value;
    //                    InitialValueObj = v.toValue;
    //                }
    //        }
    //    }

    //    [Browsable(false)]
    //    public VarCollection VarCollection
    //    {
    //        get { return varCollection; }
    //        set { varCollection = value; }
    //    }

    //    [Browsable(false)]
    //    public bool Constant { get; set; }


    //    [Browsable(false)]
    //    public bool Retain { get; set; }

    //    [Browsable(false)]
    //    public bool NonRetain { get; set; }

    //    [Browsable(false)]
    //    public bool ToBeStored
    //    {
    //        get
    //        {
    //            //if (VarCollection != null && VarCollection.VarList != null)
    //            //    return VarCollection.VarList.ToBeStored;
    //            return persistent;
    //        }
    //        set { persistent = value; }
    //    }

    //    [Browsable(false)]
    //    public bool ReadOnly { get; set; }

    //    [Browsable(false)]
    //    public bool NonPersistent { get; set; }

    //    [Browsable(false)]
    //    public virtual TComposition Composition
    //    {
    //        get { return TComposition.None; }
    //    }

    //    [Browsable(false)]
    //    public VariableClass VarClass
    //    {
    //        get { return getVariableClass(); }
    //    }

    //    [Browsable(false)]
    //    public ExpressionParser varInitializationParser
    //    {
    //        get
    //        {
    //            if (VariableManager == null)
    //                return null;
    //            return BlockDepository.Instance.ExpressionParser;
    //        }
    //        //			set
    //        //			{fvarInitializationParser = value;}
    //    }
        
    //    [Browsable(false)]
    //    public uint RelativeIndexLocal
    //    {
    //        get { return relativeIndex; }
    //        set { relativeIndex = value; }
    //    }


    //    [Browsable(false)]
    //    public virtual uint RelativeIndex
    //    {
    //        get
    //        {
    //            //if (this.VarCollection != null &&
    //            //    this.VarCollection.Parent != null &&
    //            //    this.VarCollection.Parent is Struct)
    //            //    return (uint)this.VarCollection.IndexOf(this) + 1;
    //            //                return relativeIndex;
    //            //if (VariableManager.ContainerFBInstance!=null && VariableManager.ContainerFBInstance.)
    //            if (ContainerPou != null && ContainerPou.UserDefined)
    //            {
    //                if (this is Variable)
    //                {
    //                    var v = (Variable)this;
    //                    if (v.FFBBaseRelativeIndex >= 0)
    //                    {
    //                        return (uint)v.FFBBaseRelativeIndex;
    //                    }
    //                }
    //                return VariableManager.getRelativeIndex(this);
    //            }
    //         //   var vv = getRelativeIndex();
    //         //   relativeIndex = if (vv>0 && vv<int.MaxValue);
    //            return relativeIndex;
    //        }
    //        set
    //        {
    //          //  if (ContainerPou != null && (ContainerPou.UserDefined || ContainerPou.BlockPouType == BlockPouTypeEnum.Standard1131Pou))
    //            relativeIndex = value;
    //        }
    //    }

       


    //    [Browsable(false)]
    //    public string ContainerPouName
    //    {
    //        get
    //        {
    //            if (ContainerPou != null)
    //                return ContainerPou.Name;
    //            return "not specified";
    //        }
    //    }

    //    [Browsable(false)]
    //    public PouBase ContainerPou
    //    {
    //        get
    //        {
    //            PouBase containerPou = null;
    //            try
    //            {
    //                if (VariableManager != null && VariableManager is VariableManager)
    //                {
    //                    var vm = (VariableManager)VariableManager;
    //                    if (vm.Pou != null)
    //                        containerPou = vm.Pou;
    //                    else if (vm.ContainerFBInstance != null)
    //                        containerPou = vm.ContainerFBInstance.POU;
    //                }
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return containerPou;
    //        }
    //    }

    //    [Browsable(false)]
    //    [ReadOnly(true)]
    //    public ParameterStorageType StorageType { get; set; }

    //    [Browsable(false)]
    //    public ParameterUnitsModifierType Unit { get; set; }

    //    [Browsable(false)]
    //    public bool IsTextualAddedDateType { get; set; }

    //    [Browsable(false)]
    //    public bool HasPendingOffLineChanges
    //    {
    //        get;
    //        set;
    //    }

    //    [Browsable(false)]
    //    public bool Modified
    //    {
    //        get
    //        {
    //            //if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
    //            //     VariableManager.ContainerFBInstance.RelatedBlock != null &&
    //            //     VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
    //            //     VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
    //            //{
    //            //    return true;
    //            //}
    //            return modified;
    //        }
    //        set
    //        {
    //            modified = value;
    //            if (!(this is FBInstance))
    //               HasPendingOffLineChanges = value;
    //        }
    //    }

    //    private bool browsable = true;
    //    [Browsable(false)]
    //    public bool Browsable { get { return browsable; } set { browsable = value; } }


    //    [Browsable(false)]
    //    public string FFBBaseName
    //    {
    //        get
    //        {
    //            //if (this is FBInstance)
    //            //{
    //            //    FBInstance fbi = this as FBInstance;
    //            //    if (fbi.POU== null || fbi.POU.IsControlStrategy ||fbi.POU.Body==null || fbi.POU.Body.EditorBase==null)
    //            //        return name;
    //            //    return fbi.POU.Body.EditorBase.BlockInstance.Name;
    //            //}
    //            //if ((VariableManager != null && VariableManager.VariableManagerContainer is FBInstance) && (((FBInstance)VariableManager.VariableManagerContainer).VariableManager != null) && (((FBInstance)VariableManager.VariableManagerContainer).VariableManager.VariableManagerContainer is FBInstance))//To avoid adding ContainerControlStrategy Blcok Name //TODO: Remove
    //            //{
    //            //    return ((FBInstance) varCollection.Parent).FFBBaseName + "_" + name;
    //            //}
    //            return Name;
    //        }
    //    }
    //    public string Help
    //    {
    //        get
    //        {
    //            if (help == null)
    //                return "";
    //            return help;
    //        }
    //        set
    //        {
    //            help = value;
    //        }
    //    }

    //    private bool useInHMI;
    //    public bool UseInHMI{ get
    //    {
    //        return useInHMI;
    //    }
    //        set
    //        {
    //            useInHMI = value;
    //            //if (VariableManager != null && VariableManager.ContainerFBInstance != null &&
    //            //    VariableManager.ContainerFBInstance.RootFBInstance != null && VariableManager.ContainerFBInstance.RootFBInstance.VariableManager!=null)
    //            //{
    //            //    var v =
    //            //        VariableManager.ContainerFBInstance.RootFBInstance.VariableManager.
    //            //            FindRecursiveByFullFFBBaseName(FullFFBBaseName);
    //            //    if (v!=null)
    //            //        v.useInHMI = value;
    //            //}
    //        }
    //    }

    //    private bool exportData;

    //    [ToBeSaved]
    //    [Browsable(false)]
    //    public bool ExportData
    //    {
    //        get { return exportData; }
    //        set
    //        {
    //    //        Modified = true;
    //            exportData = value;   
    //            if (value)
    //                UseInHMI = true;

    //        }
    //    }

    //    private bool exportEvent;

    //    [ToBeSaved]
    //    [Browsable(false)]
    //    public bool ExportEvent
    //    {
    //        get { return exportEvent; }
    //        set
    //        {
    //         //   Modified = true;
    //            exportEvent = value;
    //            if (value)
    //                UseInHMI = true;
    //        }
    //    }

    //    [Browsable(false)]
    //    public bool FfbbaseDeclarationIgnore
    //    {
    //        get;
    //        set;
    //    }

    //    [Browsable(false)]
    //    public string FullName
    //    {
    //        get
    //        {
    //            //if (varCollection.Parent is Struct)
                
    //                return Name;
    //        }
    //    }
    //    [Browsable(false)]
    //    public VariableBase LeafVar
    //    {
    //        get { return this; }
    //    }

    //    [Browsable(false)]
    //    public virtual int RecursiveVarCount
    //    {
    //        get { return 1; }
    //    }
    //    [Browsable(false)]
    //    public virtual int FFBBaseVarCount
    //    {
    //        get { return !FfbbaseDeclarationIgnore? 1:0; }
    //    }

    //    private bool isGenericParameter = true;
    //    private bool editable = true;

    //    [Browsable(false)]
    //    public bool IsGenericParameter
    //    {
    //        get
    //        {
    //            if (Type != null && Type.SourceDT!=null && Type.SourceDT.GetLeafType().BaseType is GenericType)
    //            {
    //                return isGenericParameter;
    //            }
    //            return false;
    //        }
    //        set
    //        {
    //            isGenericParameter = value;
    //        }
    //    }

    //    [Browsable(false)]
    //    public bool IsInstanceVariable
    //    {
    //        get
    //        {
    //            if (varCollection == null || varCollection.VariableManager == null || VariableManager.ContainerFBInstance==null)
    //                return false;
    //            return true;
    //        }
    //    }

    //    public List<int> VariableAddressIDs
    //    {
    //        get
    //        {
    //            var res = new List<int>();
    //            try
    //            {
    //                if (VariableManager!=null&&VariableManager.ContainerFBInstance != null)
    //                {
    //                    res.AddRange(VariableManager.ContainerFBInstance.VariableAddressIDs.ToArray());
    //                }
    //                res.Add(LocalID);
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //            return res;
    //        }
    //    }
        
    //    public string FullFFBBaseNameId
    //    {
    //        get
    //        {
    //            var fullFFBBaseNameId = FullFFBBaseName;
    //            if (fullFFBBaseNameId.Length > 32)
    //                fullFFBBaseNameId = fullFFBBaseNameId.Substring(0, 28) + LocalID;
    //            return fullFFBBaseNameId;
    //        }
    //    }
        
    //    #endregion

    //    #region Methods

    //    public void SetTypeVariable(string DataTypeName)
    //    {
    //        TypeName = DataTypeName;
    //    }

    //    internal string getFieldValue(string fieldName)
    //    {
    //        if (InitialValueObj == null || !(Type.SourceDT.BaseType is Struct))
    //            return "";

    //        if ((InitialValueObj is StructValue) &&
    //            ((StructValue)InitialValueObj).StructValues[fieldName] != null)
    //        {
    //            if (((StructValue)InitialValueObj).StructValues[fieldName].Value != null)
    //                return ((StructValue)InitialValueObj).StructValues[fieldName].Value.ToString();
    //            return ((StructValue)InitialValueObj).StructValues[fieldName].StringValue;
    //        }
    //        return "";
    //    }

    //    public string getFieldType(string pFieldName)
    //    {
    //        var dt = TypeManager.Instance.GetDataType(TypeName);
    //        if (dt == null)
    //            return "";
    //        dt = dt.GetLeafType();

    //        if (!(dt.BaseType is Struct))
    //            return "";
    //        var strct = dt.BaseType as Struct;
    //        if (strct != null)
    //            if (strct.Fields[pFieldName] != null)
    //                return strct.Fields[pFieldName].TypeName;
    //        return "";
    //    }

    //    public TVariableKind getVariableKind()
    //    {
    //        //		Simple,
    //        //		Array,
    //        //		Structure,
    //        //		FunctionBlock,
    //        if (Composition == TComposition.Array)
    //            return TVariableKind.Array;
    //        if (this is FBInstance)
    //            return TVariableKind.FunctionBlock;
    //        if (Composition == TComposition.Structure)
    //            return TVariableKind.Structure;
    //        return TVariableKind.Simple;
    //    }

    //    internal void SetName(string pName)
    //    {
    //        if (pName == name)
    //            return;
    //        VariableBase v = null;
    //        //ke870813if (VariableManager != null)
    //        //    v = VariableManager.FindVariable(pName);
    //        if (VarCollection != null)
    //            v = VarCollection.FindVariable(pName);
    //        if (v == null || v.CompareTo(this) == 0)
    //            name = pName;
    //        else 
    //            MainManager.WriteError("Variable Name " + pName + " is duplicate");
    //        //           MessageBox.Show("Could not set variable Name to \"" + pName + "\" same name exists");
    //    }

    //    /// <returns></returns>
    //    internal bool CheckInitialValue(string valueString, Var_initialization varInit)
    //    {
    //        DataType dataType = TypeManager.Instance.GetDataType(TypeName).GetLeafType();
    //        if (dataType.getComposition() != varInit.Composition)
    //        {
    //            MainManager.WriteError("Initial value type mismatch (" + Type.Composition + " expected)");
    //            //	MessageBox.Show("Initial value type mismatch ("+this.Type.Composition.ToString()+" expected)");
    //            return false;
    //        }
    //        switch (dataType.getComposition())
    //        {
    //            case TComposition.Array:
    //                {
    //                    //ke					if(arrayType.Dimension.Count != arrayinitval.array_Initialization.CellCount)
    //                    //ke						MainManager.WriteError(e);
    //                    return false;
    //                }
    //            case TComposition.Structure:
    //                {
    //                    /*					Struct structType = (Struct)type.BaseType;
    //                                        Var_Initialization_array arrayinitval = (Var_Initialization_array)varInit;
    //                                        if(arrayType.Dimension.Count != arrayinitval.array_Initialization.CellCount)
    //                                            MessageBox.Show("Initial value type mismatch ("+this.Type.Composition.ToString()+" expected)");*/
    //                    return false;
    //                }
    //            case TComposition.Basic:
    //                {
    //                    if (dataType.BaseType is Enum)
    //                    {
    //                    }
    //                    else if (dataType.BaseType is SubrangeSigned)
    //                    {
    //                    }
    //                    else if (dataType.BaseType is SubrangeUnsigned)
    //                    {
    //                    }
    //                    else if (dataType.BaseType is GenericType)
    //                    {
    //                    }
    //                    else if (dataType.BaseType is ElementaryType)
    //                    {
    //                        if (!Type.IsDataTypeOf(valueString))
    //                        {
    //                            MainManager.WriteError("Initial value type mismatch (" + Type.Composition + " expected)");
    //                            return false;
    //                        }
    //                        return true;
    //                    }
    //                    //	arrayType = (ARRAY)type.getLeafType(TypeManager.Instance).BaseType;
    //                    //						Var_Initialization_array arrayinitval = (Var_Initialization_array)varInit;
    //                    return true;
    //                }
    //            default:
    //                {
    //                    break;
    //                }
    //        }
    //        return true;
    //    }

    //    internal Var_initialization getInitialValueObj(string InitValStr)
    //    {
    //        string Message;
    //        Var_initialization tmpinitialValue = null;
    //        if (varInitializationParser != null &&
    //            (Type.SourceDT.Name == ElementaryTypesEnum.STRING.ToString() ||
    //             Type.SourceDT.Name == ElementaryTypesEnum.WSTRING.ToString()))
    //        {
    //            string InitVar = InitValStr;
    //            if (!InitVar.StartsWith("\""))
    //                InitVar = "\"" + InitVar;
    //            if (!InitVar.EndsWith("\""))
    //                InitVar = InitVar + "\"";
    //            varInitializationParser.ParseInitialValue(null, InitVar, out Message, out tmpinitialValue);
    //        }
    //        else if (varInitializationParser != null)
    //            varInitializationParser.ParseInitialValue(null, InitValStr, out Message, out tmpinitialValue);
    //        return tmpinitialValue;
    //    }

    //    public virtual void Import(VariableBase source)
    //    {
    //        try
    //        {
    //            name = source.Name;
    //            TypeName = source.TypeName;
    //            ToBeStored = source.ToBeStored;
    //            Constant = source.Constant;
    //            Documentation = source.Documentation;
    //            initialValue = source.initialValue != null ? source.initialValue.Clone() : null;
    //            // fInitialValueStr = source.fInitialValueStr;
    //            Retain = source.Retain;
    //            NonRetain = source.NonRetain;
    //            Browsable = source.Browsable;
    //            IsBuiltIn = source.IsBuiltIn;
    //            ExportData = source.ExportData;
    //            ExportEvent = source.ExportEvent;
    //            Editable = source.Editable; 
    //            FfbbaseDeclarationIgnore = source.FfbbaseDeclarationIgnore;
    //            IsGenericParameter = source.IsGenericParameter;
    //            RelativeIndexLocal = source.RelativeIndexLocal;
    //            LocalID = source.localID;
    //            UseInHMI = source.UseInHMI;
    //        }
    //        catch (Exception e)
    //        {
    //            MainManager.WriteError(e);
    //        }
    //    }

    //    public abstract VariableBase Clone(VarCollection varsCollection);

    //    public abstract void StoreTo(XmlDocument Doc, XmlElement Node);

    //    public abstract void LoadFrom(XmlNode Node);

    //    public DataType VariableType()
    //    {
    //        return TypeManager.Instance.GetDataType(Type.ToString());
    //    }

    //    private VariableClass getVariableClass()
    //    {
    //        if (VarCollection != null)
    //            return VarCollection.VariableClass;
    //        return VariableClass.None;
    //    }

    //    public virtual bool IsSimilarWith(VariableBase variabeBase2, bool checkName)
    //    {
    //        return false;
    //    }

    //    public abstract string getDeclarationCode();

    //    public string getDisplayText()
    //    {
    //        return getDisplayText(InitialValueObj);
    //    }
    //    public string getDisplayText(Value initialVal )
    //    {
    //        string title = "";
    //        try
    //        {
    //            if (initialVal == null)
    //                return "";
    //            if (!(initialVal is SimpleValue) || (ParamDisplayType == null))
    //            {
    //                if (TypeName.ToLower() == "bool" && (initialVal.ToString() == "0" || initialVal.ToString() == "1"))
    //                    return initialVal.ToString() == "0" ? "False" : "True";
    //                var str = initialVal.ToString().Trim()??"";
    //                return str;//.Length>9? str.Substring(0,7)+"...":str;
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            MainManager.WriteError(e);
    //        }
    //        float fvalue;
    //        try
    //        {
    //            fvalue = float.Parse(((SimpleValue)initialVal).FValue);
    //        }
    //        catch //(FormatException e)
    //        {
    //            fvalue = 0;
    //        }
    //        if (paramDisplayType is ParamDisplayType_Enum)
    //        {
    //            title = ((ParamDisplayType_Enum)paramDisplayType).EnumElemDescriptors[(int)fvalue];
    //            if (string.IsNullOrEmpty(title))
    //                title = fvalue.ToString();
    //        }
    //        else if (paramDisplayType is ParamDisplayType_Set)
    //        {
    //            var paramDisplayType_Set = (ParamDisplayType_Set)paramDisplayType;
    //            title = paramDisplayType_Set.getDisplayValue((uint)fvalue);
    //        }
    //        else if (ParamDisplayType is ParamDisplayType_BitEnum)
    //        {
    //            var paramDisplayType_BitEnum = (ParamDisplayType_BitEnum)paramDisplayType;
    //            if (paramDisplayType_BitEnum!=null)
    //                title = paramDisplayType_BitEnum.getDisplayValue((byte)fvalue);
    //        }
    //        else if (ParamDisplayType is ParamDisplayType_FFTime)
    //        {
    //            var paramDisplayType_FFTime = (ParamDisplayType_FFTime)paramDisplayType;
    //            if (paramDisplayType_FFTime != null)
    //                title = paramDisplayType_FFTime.getDisplayValue(fvalue);
    //        }

    //        if (TypeName.ToUpper() == "BOOL")
    //            if (title != null && (title == "1" || title.ToUpper() == "TRUE"))
    //                title = "True";
    //            else
    //                title = "False";

    //        //if (title.Length > 9)
    //        //    title = title.Substring(0, 7) + "...";
    //        return title;
    //    }

    //    public string getFieldDisplayText(string fieldName)
    //    {
    //        try
    //        {
    //            string title = "";
    //            if (InitialValueObj == null || !(Type.SourceDT.GetLeafType().BaseType is Struct))
    //                return "";
    //            var StructType = (Struct)Type.SourceDT.BaseType;
    //            var field = (VariableFF)StructType.Fields[fieldName];

    //            if (!(InitialValueObj is StructValue))
    //                return "";
    //            var structValue = (StructValue)InitialValueObj;
    //            if (structValue.StructValues[fieldName] == null)
    //                return "";

    //            if (field.paramDisplayType == null)
    //                if (structValue.StructValues[fieldName] != null && structValue.StructValues[fieldName].Value != null)
    //                    return structValue.StructValues[fieldName].Value.ToString();

    //            int FieldValue = 0;
    //            if (structValue.StructValues[fieldName] != null &&
    //                structValue.StructValues[fieldName].Value is SimpleValue)
    //                FieldValue = int.Parse(((SimpleValue)structValue.StructValues[fieldName].Value).FValue);
    //            else if (!string.IsNullOrEmpty(structValue.StructValues[fieldName].StringValue))
    //                try
    //                {
    //                    FieldValue = int.Parse(structValue.StructValues[fieldName].StringValue);
    //                }
    //                catch (Exception)
    //                {
    //                    return structValue.StructValues[fieldName].StringValue;
    //                }
    //            if (field.paramDisplayType is ParamDisplayType_Enum)
    //            {
    //                title = ((ParamDisplayType_Enum)field.paramDisplayType).EnumElemDescriptors[FieldValue];
    //            }
    //            else if (field.ParamDisplayType is ParamDisplayType_Set)
    //            {
    //                var paramDisplayType_Set = (ParamDisplayType_Set)field.paramDisplayType;
    //                if (paramDisplayType_Set != null)
    //                    title = paramDisplayType_Set.getDisplayValue((uint)FieldValue);
    //            }
    //            else if (field.ParamDisplayType is ParamDisplayType_BitEnum)
    //            {
    //                var paramDisplayType_bitEnum = (ParamDisplayType_BitEnum)field.paramDisplayType;
    //                if (paramDisplayType_bitEnum != null)
    //                    title = paramDisplayType_bitEnum.getDisplayValue((byte)FieldValue);
    //            }
    //            return title;
    //        }
    //        catch
    //        {
    //            return "";
    //        }
    //    }

    //    public virtual void ImportValue(VariableBase variableBase)
    //    {
    //        try
    //        {
    //            if (variableBase == null)
    //                return;
    //            if (variableBase.InitialValueObj != null)
    //                InitialValueObj = variableBase.InitialValueObj.Clone();
    //            else
    //                InitialValue = InitialValue;
    //        }
    //        catch (Exception e)
    //        {
    //            MainManager.WriteError(e);
    //        }
    //    }

    //    public void CheckAndSetName(string value, bool isUserRename)
    //    {
    //        if (VariableTreeNodeType != null)
    //        {
    //            //var cancelArgs =
    //            //    new VariableTreeCancelEventArgs(false, VariableTreeActions.Rename, VariableTreeNodeType.Node,
    //            //                                    value, isUserRename);
    //            //if (value != name)
    //            //    VariableTreeNodeType.VariableTree.OnBeforeRename(cancelArgs);
    //            //if (cancelArgs.Cancel)
    //            //{
    //            //    VariableTreeNodeType.Node.Text = value;
    //            //    return;
    //            //}
    //            //VariableTreeNodeType.Node.Text = value;
    //        }
    //        SetName(value);
    //    }

    //    protected virtual void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
    //    {
    //        XmlHandler.AddAttribute(doc, varNode, "name", Name);
    //        XmlHandler.AddAttribute(doc, varNode, "model", ParameterModel.None.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "storageType", StorageType.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "unitType", Unit.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "modified", Modified.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "readOnly", ReadOnly.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "isBuiltIn", IsBuiltIn.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "isEditable", Editable.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "exportToDal", ExportData.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "exportToAE", ExportEvent.ToString());
    //        XmlHandler.AddAttribute(doc, varNode, "useInHMI", UseInHMI.ToString());
    //    }
    //    #endregion

    //    public int CompareTo(object obj)
    //    {
    //        if (!(obj is VariableBase))
    //            return -1;
    //        var variableBase = (VariableBase)obj;
    //        return RelativeIndex.CompareTo(variableBase.RelativeIndex);
    //    }
    //    protected virtual void LoadXmlNodeChild(XmlNode node)
    //    {
    //        try
    //        {
    //            if (node.Name == "type")
    //            {
    //                //DataType dt;
    //                if (node.FirstChild.Name == "derived")
    //                {
    //                    string derivedTypeName = node.FirstChild.Attributes["name"].Value;
    //                    TypeName = derivedTypeName;
    //                }
    //                else
    //                {
    //                    MainManager.WriteError(" load error");
    //                    return;
    //                }
    //            }
    //            else  if (node.Name == "Help")
    //            {
    //                string helpString = node.Attributes["Help"].Value;
    //                Help = helpString;
    //            }

    //            else if (node.Name == "initialValue")
    //            {
    //                if (string.IsNullOrEmpty(TypeName) || TypeName.ToUpper() == "ANY")
    //                {
    //                    foreach (var parentChild in node.ChildNodes) //FindDialog Type Node
    //                    {
    //                        if (parentChild is XmlNode &&
    //                            string.Equals(((XmlNode)parentChild).Name, "type",
    //                                          StringComparison.CurrentCultureIgnoreCase))
    //                        {
    //                            var typeNode = (XmlNode)parentChild;
    //                            LoadXmlNodeChild(typeNode);
    //                        }

    //                    }
    //                }
    //                Value val = Value.CreatedValue(TypeName, node, null);
    //                if (val == null)
    //                {
    //                    //    MainManager.WriteError(this.Name + ": Variable.LoadXMLNodeChildern: Value is null");
    //                    return;
    //                }

    //                InitialValueObj = val;
    //                try
    //                {
    //                    //if (this.InitialValueObj != null)
    //                    //    this.InitialValue = this.InitialValueObj.ToString();
    //                }
    //                catch (Exception e)
    //                {
    //                    MainManager.WriteError(e);
    //                }
    //            }
    //            else if (node.Name == "documentation")
    //            {
    //                Documentation = new Documentation(node.InnerText);
    //            }
    //            if (node.Name == "documentation")
    //                Documentation = new Documentation(node.InnerText);
                
    //            if((node.Name == "EnumDisplay")||(node.Name == "SetDisplay")||
    //                (node.Name == "RangeDisplay")||(node.Name == "BitEnumDisplay"))
    //            {
    //                ParamDisplayType = ParamDisplayType.LoadParamDisplayType(node);
    //            }
    //        }
    //        catch (Exception e)
    //        {
    //            MainManager.WriteError(e);
    //        }
    //    }
    //    protected virtual void AddXMLSubElements(XmlDocument doc, XmlElement varNode)
    //    {
    //        var typeNode = doc.CreateElement("type");
    //        Type.StoreTo(doc, typeNode);

    //        varNode.AppendChild(typeNode);
    //        if (InitialValueObj != null)
    //            InitialValueObj.StoreTo(doc, varNode);
            
    //        if (Documentation != null)
    //            Documentation.StoreTo(doc, varNode);

    //        //if (ParamDisplayType != null)
    //        //    ParamDisplayType.StoreTo(doc, varNode);
    //        if (Help != null || Help !="")
    //        {
    //            XmlElement HelpNode = doc.CreateElement("Help");
    //            XmlHandler.AddAttribute(doc, HelpNode, "Help", Help);
    //            varNode.AppendChild(HelpNode);
    //        }
    //    }

    //    protected void LoadXmlNodeChildren(XmlNode parent)
    //    {
    //        foreach (XmlNode node in parent.ChildNodes)
    //        {
    //            try
    //            {
    //                LoadXmlNodeChild(node);
    //            }
    //            catch (Exception e)
    //            {
    //                MainManager.WriteError(e);
    //            }
    //        }
    //    }

    //    protected virtual void LoadXmlNodeAttributes(XmlNode parent)
    //    {

    //        var xmlIsBuiltIn = parent.Attributes.GetNamedItem("isBuiltIn");
    //        if (xmlIsBuiltIn != null)
    //        {
    //            IsBuiltIn = bool.Parse(xmlIsBuiltIn.Value);
    //        }
    //        var xmlIsEditable = parent.Attributes.GetNamedItem("isEditable");
    //        if (xmlIsEditable != null)
    //        {
    //            Editable = bool.Parse(xmlIsEditable.Value);
    //        } 
    //        var xmlUnit = parent.Attributes.GetNamedItem("unitType");
    //        if (xmlUnit != null)
    //        {
    //            Unit =
    //                (ParameterUnitsModifierType)
    //                System.Enum.Parse(typeof(ParameterUnitsModifierType), xmlUnit.Value);
    //        }
    //        var xmlStorageType = parent.Attributes.GetNamedItem("storageType");
    //        if (xmlStorageType != null)
    //        {
    //            StorageType =
    //                (ParameterStorageType)
    //                System.Enum.Parse(typeof(ParameterStorageType), xmlStorageType.Value);
    //        }
    //        var xmlModified = parent.Attributes.GetNamedItem("modified");
    //        if (xmlModified != null)
    //        {
    //            Modified = bool.Parse(xmlModified.Value);
    //        }
    //        var xmlReadOnly = parent.Attributes.GetNamedItem("readOnly");
    //        if (xmlReadOnly != null)
    //        {
    //            ReadOnly = bool.Parse(xmlReadOnly.Value);
    //        }
    //        var xmlExportToDal = parent.Attributes.GetNamedItem("exportToDal");
    //        if (xmlExportToDal != null)
    //        {
    //            ExportData = bool.Parse(xmlExportToDal.Value);
    //        }
    //        var xmlExportToAE = parent.Attributes.GetNamedItem("exportToAE");
    //        if (xmlExportToAE != null)
    //        {
    //            ExportEvent = bool.Parse(xmlExportToAE.Value);
    //        }
    //        var xmluseInHMI = parent.Attributes.GetNamedItem("useInHMI");
    //        if (xmluseInHMI != null)
    //        {
    //            UseInHMI = bool.Parse(xmluseInHMI.Value);
    //        }
    //        else UseInHMI = ExportData||ExportEvent;

         
    //    }   
    }
}
