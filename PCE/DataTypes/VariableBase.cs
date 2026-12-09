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
using DXS.PCE.Main.Preferences;

namespace DXS.PCE.DataTypes
{
    public enum TComposition
    {
        Basic, // Generic or Elementary
        Array,
        Structure,
        Enumerated,
        Subrange,
        None
    }

    public enum VariableRetentivityType
    {
        Dynamic,
        Static,
        NonVolatile
    }

    [Flags]
    public enum ModeBlockType
    {
        ROut = 1,		// Remote Output
        RCas = 2,		// Remote Cascade
        Cas = 4,		// Cascade
        Auto = 8,		// Automatic
        Man = 16,		// Manual
        LO = 32,		// Local Override
        IMan = 64,		// Initialization Manual
        OS = 128		// Out of Service
    }

    /// <summary>
    /// Base class for all 3 kinds of variable
    /// </summary>  
    [Serializable]
    public abstract class VariableBase : IComparable
    {
        #region Constructors

        protected VariableBase(VarCollection vc, string name, string baseTypeName)
        {
            varCollection = vc;
            this.name = name;
            relativeIndex = 65535;
            TypeName = baseTypeName;
            Name = name;
        }

        protected VariableBase(VarCollection parent, string dataTypeName)
        {
            varCollection = parent;
            //if (varCollection != null && varCollection.ContainerVariableManager != null)
            //    this.relativeIndex = varCollection.VariableManager.getMaxRelativeIndex() + 1;
            //else
            relativeIndex = 65535;
            SetTypeVariable(dataTypeName);
        }

        protected VariableBase(VarCollection parent)
        {
            varCollection = parent;
            //if (varCollection != null && varCollection.VariableManager != null)
            //    this.relativeIndex = varCollection.VariableManager.getMaxRelativeIndex() + 1;
            //else
            relativeIndex = 65535;
            SetTypeVariable(ElementaryTypesEnum.BOOL.ToString());
        }

        public void Attach(VarCollection varCollection)
        {
            this.varCollection = varCollection;
            if (varCollection.FindVariable(this.Name) == null)
                varCollection.Add(this);
        }

        public void Detach()
        {
            varCollection = null;
        }

        #endregion

        #region Fields
#if HISTT//2	
        private string initialValue;
        private string monitorValue;
#else
        private Value initialValue;
        private Value monitorValue;
#endif
        private bool isBuiltIn;
        private string name;
        protected ParamDisplayType paramDisplayType;
        //        private bool persistent = true;
        private VariableRetentivityType retentivityType = VariableRetentivityType.Dynamic;
        protected uint relativeIndex = 0;// int.MaxValue;
        private int localID = -1;

        private Guid guid = Guid.Empty;

        [Browsable(false)]
        public Guid Guid
        {
            get
            {
                if (guid == Guid.Empty)
                    guid = Guid.NewGuid();
                return new Guid();
            }
        }

        [Browsable(false)]
        public int ExistingLocalID
        {
            get { return localID; }
        }

        [Browsable(true)]
        [ReadOnly(true)]
        public int LocalID
        {
            get
            {
                if (localID <= 0 && VariableManager != null)
                    localID = (int)VariableManager.getNewID();
                return localID;
            }
            set { localID = value; }
        }

        private string typeName;

        [NonSerialized]
        private Derived derivedType;

        [Browsable(false)]
        public Derived Type
        {
            get
            {
                if (derivedType == null)
                    derivedType = new Derived(TypeName);
                return derivedType;
            }
        }

        protected virtual void setType(string value)
        {
            typeName = value;
        }

        private VarCollection varCollection;
        private bool modified;
        private string help = "";

        [NonSerialized]
        private VariableTreeNodeType variableTreeNodeType;

        #endregion

        #region Properties

        [Browsable(false)]
        public bool IsBuiltIn
        {
            get
            {
                if (Name == "ENI" || Name == "ENO")
                    return true;
                return isBuiltIn;
            }
            set { isBuiltIn = value; }
        }

        [Browsable(false)]
        public bool Editable
        {
            get
            {
                if (IsBuiltIn)
                    return false;
                return editable;
            }
            set { editable = value; }
        }

        [Browsable(false)]
        public ParamDisplayType ParamDisplayType
        {
            get
            {
                if (paramDisplayType == null && Type.SourceDT != null && Type.SourceDT.ParamDisplayType != null)
                    paramDisplayType = Type.SourceDT.ParamDisplayType;
                return paramDisplayType;
            }
            set { paramDisplayType = value; }
        }

        [Browsable(false)]
        public VariableTreeNodeType VariableTreeNodeType
        {
            get { return variableTreeNodeType; }
            set { variableTreeNodeType = value; }
        }

        [Browsable(false)]
        public VariableManagerBase VariableManager
        {
            get { return varCollection != null ? varCollection.VariableManager : null; }
        }

        private string prevTypeName = "";

        [Browsable(true)]
        [Variable]
        [Editor(typeof(VariableTypeEditor), typeof(UITypeEditor))]
        [DynamicReadonly("IsENIENO")]
        public virtual string TypeName
        {
            get
            { 
                var retVal = typeName;

                if (PreferenceAppSettings.AutomaticConvertDS66toDS66_Flexible && VariableManager is VariableManager && ((VariableManager)VariableManager).Pou != null && ((VariableManager)VariableManager).Pou.UserDefined && typeName == "DS66")
                {
                    retVal = "DS66_Flexible";
                    derivedType = null;
                    typeName = retVal;
                }
                return retVal;
            }
            set
            {
                prevTypeName = typeName;
                if (PreferenceAppSettings.AutomaticConvertDS66toDS66_Flexible && VariableManager is VariableManager && ((VariableManager)VariableManager).Pou != null && ((VariableManager)VariableManager).Pou.UserDefined && value == "DS66")
                {
                    value = "DS66_Flexible";
                }
                typeName = value;
                if (derivedType != null)
                    derivedType.Name = value;
                if (VariableTreeNodeType != null)
                    MainManager.variableBrowser1.RefreshNode(this, VariableTreeNodeType.Node);
            }
        }

        [Browsable(false)]
        public string DisplayTypeName
        {
            get
            {
                if (Type != null)
                    return Type.SourceDT.DisplayName;
                return "";
            }
        }

        [Browsable(false)]
        public Documentation Documentation { get; set; }

        [Browsable(false)]
        public string FullFFBBaseName
        {
            get
            {
                try
                {
                    if (VarClass == VariableClass.StaticLocal || FfbbaseDeclarationIgnore || Name == "Attributes" ||
                        Name == "MODE_BLK")
                        return Name;
                    if (VariableManager != null && VariableManager.ContainerFBInstance != null)
                    {
                        string prefix;
                        if (VariableManager.ContainerFBInstance.RelatedBlock is FbdFunctionBlock &&
                            ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).Deployed)
                            prefix = "";
                        else
                            prefix = VariableManager.ContainerFBInstance.FullFFBBaseName;
                        return (prefix == "") ? name : prefix + "_" + name;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return Name;
            }
        }

        [Browsable(false)]
        public string FullFFBBaseNameForSmart
        {
            get { return getLength32(FullFFBBaseNameForSmartOld); }
        }

        [Browsable(false)]
        public string FullExportedNameForSmart
        {
            get { return getLength32(FullFFBBaseNameForSmartOld + "_Exported"); }
        }

        [Browsable(false)]
        public string FullFFBBaseNameForSmartOld
        {
            get
            {
                try
                {
                    if (VarClass == VariableClass.StaticLocal || FfbbaseDeclarationIgnore || Name == "Attributes" ||
                        Name == "MODE_BLK")
                        return Name;
                    if (VariableManager != null && VariableManager.ContainerFBInstance != null)
                    {
                        string prefix;
                        if (VariableManager.ContainerFBInstance.RelatedBlock is FbdFunctionBlock &&
                            ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).Deployed)
                            prefix = ((FbdFunctionBlock)VariableManager.ContainerFBInstance.RelatedBlock).BlockTag;
                        else
                            prefix = VariableManager.ContainerFBInstance.FullFFBBaseNameForSmartOld;
                        return (prefix == "") ? name : prefix + "_" + name;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return Name;
            }

        }

        [Browsable(false)]
        public string LongNameForDalUniqueness
        {
            get
            {
                string longName = "";
                try
                {

                    if (VariableManager.ContainerFBInstance.RootFB != null)
                        longName = VariableManager.ContainerFBInstance.RootFB.BlockTag + " : " + FullFFBBaseName;
                    else
                        longName = FullFFBBaseName;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return longName;
            }
        }

        public static string getLength32(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length >= 32)
                return s;

            string res = s;
            res = res + "                                ".Substring(0, 32 - res.Length);
            return res;
        }

        [Browsable(false)]
        public string FFBDisplayNameLength32
        {
            get
            {
                string res = FullFFBBaseName;
                //  return res;

                res = res.Length < 32 ? res + "                                ".Substring(0, 32 - res.Length) : res;
                return res;
            }
        }

        [Browsable(false)]
        public string FFBDisplayName
        {
            get
            {
                string ffbDisplayName = FullFFBBaseName;
                try
                {
                    if (ffbDisplayName.Length > 32)
                        ffbDisplayName = ffbDisplayName.Substring(0, 28) + RelativeIndex;//+ getId(true);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return ffbDisplayName;
            }
        }

        public int getId(bool ffb)
        {
            try
            {
                //                if(!ffb)
                return localID;
                if (localID < 0)
                {
                    if (VariableManager == null)
                        return localID;
                    string rootPou = getRootPou();

                    InstanceVariablesId instanceVariablesId = InstanceVariablesId.getAndCreateInstance(rootPou);
                    if (instanceVariablesId == null)
                        return localID;
                    var v = instanceVariablesId.get(
                        FullFFBBaseName);
                    if (v != null)
                        localID = v.Id;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return localID;
        }

        private uint getRelativeIndex()
        {
            if (relativeIndex == uint.MaxValue)
            {
                if (VariableManager == null)
                    return relativeIndex;
                string rootPou = getRootPou();

                InstanceVariablesId instanceVariablesId = InstanceVariablesId.getAndCreateInstance(rootPou);
                if (instanceVariablesId == null)
                    return relativeIndex;
                relativeIndex =
                    instanceVariablesId.get(
                        FullFFBBaseName).RelativeIndex;
            }
            return relativeIndex;
        }

        private string getRootPou()
        {
            string rootPou = (VariableManager.ContainerFBInstance != null &&
                              this.VariableManager.ContainerFBInstance.RootFB != null)
                               ? VariableManager.ContainerFBInstance.RootFB.PouName
                               : "";
            return rootPou;
        }

        public void setId(int ID)
        {
            localID = ID;
        }

        [ReadOnly(true)]
        [Browsable(true)]
        [Editor(typeof(VariableNameEditor), typeof(UITypeEditor))]
        public string Name
        {
            get { return name; }
            set { CheckAndSetName(value, true); }
        }

        [Browsable(false)]
        public string DisplayName
        {
            get
            {
                string res = Name;

                if (res.Length >= DataType.BRAND_NAME.Length &&
                    res.Substring(0, DataType.BRAND_NAME.Length) == DataType.BRAND_NAME)
                    res = res.Remove(0, 9);
                return res;
            }
        }

        [Browsable(false)]
        public virtual DataType ActualType
        {
            get
            {
                if (varCollection.VariableManager != null &&
                    varCollection.VariableManager.VariableManagerContainer is FBInstance)
                {
                    var fbi = (FBInstance)varCollection.VariableManager.VariableManagerContainer;
                    if (fbi.RelatedBlock != null && fbi.RelatedBlock.getPinByName("Name") != null &&
                        (fbi.RelatedBlock.getPinByName("Name") is FbdOutputPin ||
                         fbi.RelatedBlock.getPinByName("Name").ConnectedLHSPin != null))
                        return
                            ((FBInstance)varCollection.VariableManager.VariableManagerContainer).getFieldActualType(
                                name);
                }
                return Type.SourceDT;
            }
        }

        [Browsable(false)]
        public VarCollection VarCollection
        {
            get { return varCollection; }
            set { varCollection = value; }
        }

        [Browsable(false)]
        public bool Constant { get; set; }

        //   private bool retain = false;
        [Logical]
        public bool Retain
        {
            get
            {
                return retentivityType == VariableRetentivityType.Static; //retain;
            }
        }

        [Logical]
        public VariableRetentivityType RetentivityType
        {
            get { return retentivityType; }
            set { retentivityType = value; }
        }

        [Browsable(false)]
        public bool NonRetain { get; set; }

        private bool toBeSaved = true;

        [Browsable(false)]
        public virtual bool ToBeStored
        {
            get
            {
                //if (this.Name == "ENI"||this.Name=="ENO")
                //    toBeSaved = false;
                //if (VariableManager!=null && VariableManager.ContainerFBInstance!=null && VariableManager.ContainerFBInstance.RelatedBlock!=null)
                //{
                //    var relatedBlock = VariableManager.ContainerFBInstance.RelatedBlock;
                //    FBDPin relatedPin = null;
                //    if (relatedBlock!=null)
                //        relatedPin = relatedBlock.getPinByName(Name);
                //    if (relatedPin!=null && relatedPin.BlockRefrencePin.)


                //}
                if (UseInHMI)
                    toBeSaved = true;
                return toBeSaved;
            }
            set { toBeSaved = value; }
        }

        private bool readOnly;
        [Browsable(false)]
        public bool ReadOnly
        {
            get
            {
                if (this.Name == VariableManagement.VariableManager.ATTRIBUTES_VAR_NAME ||
                    this.Name == VariableManagement.VariableManager.ST_REV_VAR_NAME ||
                    this.Name == VariableManagement.VariableManager.BLOCK_ERR_VAR_NAME ||
                    this.Name == VariableManagement.VariableManager.TAG_DESC_VAR_NAME)
                    readOnly = true;
                return readOnly;
            }
            set { readOnly = value; }
        }

        [Browsable(false)]
        public bool NonPersistent { get; set; }

        [Browsable(false)]
        public virtual TComposition Composition
        {
            get { return TComposition.None; }
        }

        [Browsable(false)]
        public VariableClass VarClass
        {
            get { return getVariableClass(); }
        }

        [Browsable(false)]
        public ExpressionParser varInitializationParser
        {
            get
            {
                if (VariableManager == null)
                    //if (VarCollection != null && VarCollection.Parent is Struct)
                    //{
                    //    //var strct = VarCollection.Parent as Struct;
                    //    //strct.  
                    //}
                    //else
                    return null;
                return BlockDepository.Instance.ExpressionParser;
            }
            //			set
            //			{fvarInitializationParser = value;}
        }

        [Browsable(false)]
        public uint RelativeIndexLocal
        {
            get { return relativeIndex; }
            set { relativeIndex = value; }
        }

        public uint getFixedVarRelIndex()
        {
            if (this.Name == VariableManagement.VariableManager.ATTRIBUTES_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.ATTRIBUTES_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.ST_REV_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.ST_REV_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.TAG_DESC_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.TAG_DESC_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.STRATEGY_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.STRATEGY_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.ALERT_KEY_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.ALERT_KEY_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.MODE_BLK_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.MODE_BLK_VAR_INDEX;
            }

            if (this.Name == VariableManagement.VariableManager.BLOCK_ERR_VAR_NAME)
            {
                return (uint)VariableManagement.VariableManager.BLOCK_ERR_VAR_INDEX;
            }
            return uint.MaxValue;
        }

        public static bool UseRelativeIndexCache { get; set; }
        protected uint relativeIndexCache = uint.MaxValue;
        [Browsable(false)]
        public virtual uint RelativeIndex
        {
            get
            {
                if (UseRelativeIndexCache && relativeIndexCache != uint.MaxValue)
                {
                    return relativeIndexCache;
                }
                UpdateRelativeIndexCache();
                return relativeIndexCache;
            }
            set
            {
                relativeIndex = value;
            }
        }

        private void UpdateRelativeIndexCache()
        {
            var fixedRelIndex = getFixedVarRelIndex();
            if (fixedRelIndex < uint.MaxValue)
            {
                relativeIndexCache = fixedRelIndex;
                return;
            }

            if (ContainerPou != null && ContainerPou.UserDefined)
            {
                if (this is Variable)
                {
                    var v = (Variable)this;
                    if (v.FFBBaseRelativeIndex >= 0)
                    {
                        relativeIndexCache = (uint)v.FFBBaseRelativeIndex;
                        return;
                    }
                }
                relativeIndexCache = VariableManager.getRelativeIndex(this);
                return;
            }

            relativeIndexCache = relativeIndex;
        }

        [Browsable(false)]
        public string ContainerPouName
        {
            get
            {
                if (ContainerPou != null)
                    return ContainerPou.Name;
                return "not specified";
            }
        }

        [Browsable(false)]
        public PouBase ContainerPou
        {
            get
            {
                PouBase containerPou = null;
                try
                {
                    if (VariableManager != null && VariableManager is VariableManager)
                    {
                        var vm = (VariableManager)VariableManager;
                        if (vm.Pou != null)
                            containerPou = vm.Pou;
                        else if (vm.ContainerFBInstance != null)
                            containerPou = vm.ContainerFBInstance.POU;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return containerPou;
            }
        }

        [Browsable(false)]
        [ReadOnly(true)]
        public ParameterStorageType StorageType { get; set; }

        [Browsable(false)]
        public ParameterUnitsModifierType Unit { get; set; }

        [Browsable(false)]
        public bool IsTextualAddedDateType { get; set; }

        [Browsable(false)]
        public bool HasPendingOffLineChanges { get; set; }

        [Browsable(false)]
        public virtual bool Modified
        {
            get
            {
                try
                {
                    if (ReadOnly)
                        modified = false;
                    if (this is FBInstance)
                    {
                        var fbi = this as FBInstance;
                        if (fbi != null && fbi.InstanceVariableManager != null &&
                            fbi.InstanceVariableManager.ModifiedVariables.Count > 0)
                            return true;
                    }
                    if (this.VarClass != VariableClass.Input)
                        return modified;
                    if (/*this.VarClass == VariableClass.Input && */this.Name == "ENI")
                        return false;
                    if (VariableManager == null /*|| !(VariableManager.VariableManagerContainer is PouBase)*/||
                        (VariableManager.ContainerFBInstance == null) ||
                        (VariableManager.ContainerFBInstance.RelatedBlock == null)
                        /*|| (VariableManager.ContainerFBInstance.RelatedBlock.getPinByName(Name) == null)*/)
                        return modified;
                    var fbdPin = VariableManager.ContainerFBInstance.RelatedBlock.getPinByName(Name);
                    if (fbdPin != null && fbdPin.BlockRefrencePin.Container is FBDInputExpression)
                    {
                        var cont = (FBDInputExpression)fbdPin.BlockRefrencePin.Container;
                        if (cont.ResultExpression != null && cont.ResultExpression is Constant)
                        {
                            if (fbdPin.BlockRefrencePin.Container.ParentBody is FFD.BodyFFD)
                                return true;
                            else return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                //if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
                //     VariableManager.ContainerFBInstance.RelatedBlock != null &&
                //     VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
                //     VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
                //{
                //    return true;
                //}
                return modified;
            }
            set
            {
                modified = value;
                //if (!(this is FBInstance))
                //   HasPendingOffLineChanges = value;
            }
        }

        private bool browsable = true;
        [Browsable(false)]
        public bool Browsable
        {
            get { return browsable; }
            set { browsable = value; }
        }

        [Browsable(false)]
        public string FFBBaseName
        {
            get
            {
                //if (this is FBInstance)
                //{
                //    FBInstance fbi = this as FBInstance;
                //    if (fbi.POU== null || fbi.POU.IsControlStrategy ||fbi.POU.Body==null || fbi.POU.Body.EditorBase==null)
                //        return name;
                //    return fbi.POU.Body.EditorBase.BlockInstance.Name;
                //}
                //if ((VariableManager != null && VariableManager.VariableManagerContainer is FBInstance) && (((FBInstance)VariableManager.VariableManagerContainer).VariableManager != null) && (((FBInstance)VariableManager.VariableManagerContainer).VariableManager.VariableManagerContainer is FBInstance))//To avoid adding ContainerControlStrategy Blcok Name //TODO: Remove
                //{
                //    return ((FBInstance) varCollection.Parent).FFBBaseName + "_" + name;
                //}
                return Name;
            }
        }

        public string Help
        {
            get
            {
                if (help == null)
                    return "";
                return help;
            }
            set { help = value; }
        }

        private bool useInHMI;

        [Browsable(false)]
        public bool UseInHMI
        {
            get { return useInHMI; }
            set
            {
                useInHMI = value;
                //if (VariableManager != null && VariableManager.ContainerFBInstance != null &&
                //    VariableManager.ContainerFBInstance.RootFBInstance != null && VariableManager.ContainerFBInstance.RootFBInstance.VariableManager!=null)
                //{
                //    var v =
                //        VariableManager.ContainerFBInstance.RootFBInstance.VariableManager.
                //            FindRecursiveByFullFFBBaseName(FullFFBBaseName);
                //    if (v!=null)
                //        v.useInHMI = value;
                //}
            }
        }

        private bool exportData;

        [ToBeSaved]
        [Browsable(false)]
        public bool ExportData
        {
            get { return exportData; }
            set
            {
                //        Modified = true;
                exportData = value;
                if (value)
                    UseInHMI = true;

            }
        }

        private bool exportEvent;

        [ToBeSaved]
        [Browsable(false)]
        public bool ExportEvent
        {
            get { return exportEvent; }
            set
            {
                //   Modified = true;
                exportEvent = value;
                if (value)
                    UseInHMI = true;
            }
        }

        private bool ffbbaseDeclIngore;
        [Browsable(false)]
        public bool FfbbaseDeclarationIgnore
        {
            get
            {
                if (Name == VariableManagement.VariableManager.ATTRIBUTES_VAR_NAME ||
                    Name == VariableManagement.VariableManager.ALERT_KEY_VAR_NAME ||
                    Name == VariableManagement.VariableManager.BLOCK_ERR_VAR_NAME ||
                    Name == VariableManagement.VariableManager.MODE_BLK_VAR_NAME ||
                    Name == VariableManagement.VariableManager.ST_REV_VAR_NAME ||
                    Name == VariableManagement.VariableManager.STRATEGY_VAR_NAME ||
                    Name == VariableManagement.VariableManager.TAG_DESC_VAR_NAME)
                    ffbbaseDeclIngore = true;
                return ffbbaseDeclIngore;
            }
            set { ffbbaseDeclIngore = value; }
        }

        [Browsable(false)]
        public string FullName
        {
            get
            {
                //if (varCollection.Parent is Struct)

                return Name;
            }
        }

        [Browsable(false)]
        public VariableBase LeafVar
        {
            get { return this; }
        }

        [Browsable(false)]
        public virtual int RecursiveVarCount
        {
            get { return 1; }
        }

        [Browsable(false)]
        public virtual int FFBBaseVarCount
        {
            get { return !FfbbaseDeclarationIgnore ? 1 : 0; }
        }

        private bool isGenericParameter = true;

        private bool editable = true;

        [Browsable(false)]
        public bool IsGenericParameter
        {
            get
            {
                if (Type != null && Type.SourceDT != null && Type.SourceDT.GetLeafType().BaseType is GenericType)
                {
                    return isGenericParameter;
                }
                return false;
            }
            set { isGenericParameter = value; }
        }

        [Browsable(false)]
        public bool IsInstanceVariable
        {
            get
            {
                if (varCollection == null || varCollection.VariableManager == null ||
                    VariableManager.ContainerFBInstance == null)
                    return false;
                return true;
            }
        }

        [Browsable(false)]
        public List<int> VariableAddressIDs
        {
            get
            {
                var res = new List<int>();
                try
                {
                    if (VariableManager != null && VariableManager.ContainerFBInstance != null)
                    {
                        res.AddRange(VariableManager.ContainerFBInstance.VariableAddressIDs.ToArray());
                    }
                    res.Add(LocalID);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }
        }

        [Browsable(false)]
        public string FullFFBBaseNameId
        {
            get
            {
                var fullFFBBaseNameId = FullFFBBaseName;
                if (fullFFBBaseNameId.Length > 32)
                    fullFFBBaseNameId = fullFFBBaseNameId.Substring(0, 28) + RelativeIndex/*LocalID*/;
                return fullFFBBaseNameId;
            }
        }

        #endregion

        #region Methods

        public void SetTypeVariable(string DataTypeName)
        {
            TypeName = DataTypeName;
        }

        public string getFieldType(string pFieldName)
        {
            var dt = TypeManager.Instance.GetDataType(TypeName);
            if (dt == null)
                return "";
            dt = dt.GetLeafType();

            if (!(dt.BaseType is Struct))
                return "";
            var strct = dt.BaseType as Struct;
            if (strct != null)
                if (strct.Fields[pFieldName] != null)
                    return strct.Fields[pFieldName].TypeName;
            return "";
        }

        public TVariableKind getVariableKind()
        {
            //		Simple,
            //		Array,
            //		Structure,
            //		FunctionBlock,
            if (Composition == TComposition.Array)
                return TVariableKind.Array;
            if (this is FBInstance)
                return TVariableKind.FunctionBlock;
            if (Composition == TComposition.Structure)
                return TVariableKind.Structure;
            return TVariableKind.Simple;
        }

        internal void SetName(string pName)
        {
            if (pName == name)
                return;
            var mustUpdateVarCollectionDic = !string.IsNullOrEmpty(name);
            VariableBase v = null;
            //ke870813if (VariableManager != null)
            //    v = VariableManager.FindVariable(pName);
            if (VarCollection != null)
                v = VarCollection.FindVariable(pName);
            if (v == null || v.CompareTo(this) == 0)
            {
#if DictioryVarCollection
                var idx = -1;
                if(mustUpdateVarCollectionDic && VarCollection != null)
                {
                    idx = VarCollection.IndexOf(name);
                    VarCollection.Remove(name);
                }
#endif
                name = pName;
#if DictioryVarCollection
                if(mustUpdateVarCollectionDic && VarCollection != null && idx >=0)
                {
                    VarCollection.Insert(idx, this);
                }
#endif
            }
            else
                MainManager.WriteError("Variable Name " + pName + " is duplicate");
            //           MessageBox.Show("Could not set variable Name to \"" + pName + "\" same name exists");
        }

        internal bool CheckInitialValue(string valueString, Var_initialization varInit,out string errorMessage)
        {
            if (TypeManager.Instance.GetDataType(TypeName) == null)
            {
                errorMessage = "Invalid TypeName \"" + TypeName + "\"";
                return false;
            }
            DataType dataType = TypeManager.Instance.GetDataType(TypeName).GetLeafType();
            errorMessage = "";
            if (dataType.getComposition() != varInit.Composition)
            {
                errorMessage = "Initial value type mismatch (" + Type.Composition + " expected)";
                MainManager.WriteError(errorMessage);
                //	MessageBox.Show("Initial value type mismatch ("+this.Type.Composition.ToString()+" expected)");
                return false;
            }
            switch (dataType.getComposition())
            {
                case TComposition.Array:
                    {
                        //ke					if(arrayType.Dimension.Count != arrayinitval.array_Initialization.CellCount)
                        //ke						MainManager.WriteError(e);
                        return false;
                    }
                case TComposition.Structure:
                    {
                        /*					Struct structType = (Struct)type.BaseType;
                                            Var_Initialization_array arrayinitval = (Var_Initialization_array)varInit;
                                            if(arrayType.Dimension.Count != arrayinitval.array_Initialization.CellCount)
                                                MessageBox.Show("Initial value type mismatch ("+this.Type.Composition.ToString()+" expected)");*/
                        return false;
                    }
                case TComposition.Basic:
                    {
                        if (dataType.BaseType is Enum)
                        {
                        }
                        else if (dataType.BaseType is SubrangeSigned)
                        {
                        }
                        else if (dataType.BaseType is SubrangeUnsigned)
                        {
                        }
                        else if (dataType.BaseType is GenericType)
                        {
                        }
                        else if (dataType.BaseType is ElementaryType)
                        {
                            if (!Type.IsDataTypeOf(valueString))
                            {
                                errorMessage = "Initial value type mismatch (" + Type.Composition + " expected)";
                                MainManager.WriteError(errorMessage);
                                return false;
                            }
                            return true;
                        }
                        //	arrayType = (ARRAY)type.getLeafType(TypeManager.Instance).BaseType;
                        //						Var_Initialization_array arrayinitval = (Var_Initialization_array)varInit;
                        return true;
                    }
                default:
                    {
                        break;
                    }
            }
            return true;
        }

        internal Var_initialization getInitialValueObj(string InitValStr)
        {
            string Message;
            Var_initialization tmpinitialValue = null;
            if (varInitializationParser != null && Type.SourceDT!=null&&
                (Type.SourceDT.Name == ElementaryTypesEnum.STRING.ToString() ||
                 Type.SourceDT.Name == ElementaryTypesEnum.WSTRING.ToString()))
            {
                string InitVar = InitValStr;
                if (!InitVar.StartsWith("\""))
                    InitVar = "\"" + InitVar;
                if (!InitVar.EndsWith("\""))
                    InitVar = InitVar + "\"";
                varInitializationParser.ParseInitialValue(null, InitVar, out Message, out tmpinitialValue);
            }
            else if (varInitializationParser != null)
                varInitializationParser.ParseInitialValue(null, InitValStr, out Message, out tmpinitialValue);
            return tmpinitialValue;
        }

        public virtual void Import(VariableBase source)
        {
            try
            {
                name = source.Name;
                TypeName = source.TypeName;
                Constant = source.Constant;
                Documentation = source.Documentation;
#if HISTT//2
                InitialValue = source.InitialValue;
#else
                InitialValueObj = source.initialValue != null ? source.initialValue.Clone() : null;
#endif
                ToBeStored = source.ToBeStored;
                RetentivityType = source.RetentivityType;
                // fInitialValueStr = source.fInitialValueStr;
                NonRetain = source.NonRetain;
                Browsable = source.Browsable;
                IsBuiltIn = source.IsBuiltIn;
                ExportData = source.ExportData;
                ExportEvent = source.ExportEvent;
                Editable = source.Editable;
                FfbbaseDeclarationIgnore = source.FfbbaseDeclarationIgnore;
                IsGenericParameter = source.IsGenericParameter;
                RelativeIndexLocal = source.RelativeIndexLocal;
                LocalID = source.localID;
                UseInHMI = source.UseInHMI;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public abstract VariableBase Clone(VarCollection varsCollection);

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            StoreTo(doc, node, false);
        }

        public abstract void StoreTo(XmlDocument Doc, XmlElement Node, bool storeChangedVarsOnly);

        public abstract void LoadFrom(XmlNode Node);

        public DataType VariableType()
        {
            return TypeManager.Instance.GetDataType(Type.ToString());
        }

        private VariableClass getVariableClass()
        {
            if (VarCollection != null)
                return VarCollection.VariableClass;
            return VariableClass.None;
        }

        public virtual bool IsSimilarWith(VariableBase variabeBase2, bool checkName)
        {
            return false;
        }

        public abstract string getDeclarationCode();

        public abstract string getZ_CTOR_Code();

        public abstract string getZ_Param_Code();


        public abstract string getVtypeCode();


        public abstract string getVarClassCode();

        public abstract string getReadOnly();

       public abstract string getVariableRetentivityType();

        public string getMonitoringDisplayText(bool IsNegated)
        {
            return getDisplayText(false, IsNegated);
        }

        [Browsable(false)]
        public string MonitoringDisplayText
        {
            get { return getDisplayText(false, false); }
        }

        [Browsable(false)]
        public string OfflineDisplayText
        {
            get { return getDisplayText(true, false); }
        }

        public string getDisplayText(Value initialVal, bool isNegated)
        {

            try
            {
                if (initialVal == null)
                    return "";
                var dtName = "";
                if (!(initialVal is SimpleValue) || (ParamDisplayType == null) || (initialVal is LiteralValue && ((initialVal.ToString() == "0" || initialVal.ToString() == "1" || (initialVal.ToString().ToLower() == "true") || initialVal.ToString().ToLower() == "false"))))
                {
                    if (TypeName.ToLower() == "bool" && (initialVal.ToString() == "0" || initialVal.ToString() == "1") ||
                        (initialVal.ToString().ToLower() == "false" || initialVal.ToString().ToLower() == "true" ||
                         (initialVal.ToString().ToLower() == "\"false\"" ||
                          initialVal.ToString().ToLower() == "\"true\"")))
                    {
                        bool boolVal = initialVal.ToString() != "0" && initialVal.ToString().ToLower() != "false" &&
                                       initialVal.ToString().ToLower() != "\"false\"";
                        if (isNegated)
                            boolVal = !boolVal;
                        //                        var initVal = initialVal ;
                        return boolVal/*initialVal.ToString() == "0"*/ ? "True" : "False";
                    }
                    dtName = TypeName;
                    var str = initialVal.ToString().Trim() ?? "";
                    if (str.Length > 0 && str[str.Length - 1] == "\0"[0])
                        str = str.Remove(str.Length - 1, 1);
                    if (initialVal is StructValue)
                    {
                        var sv = initialVal as StructValue;

                        if (sv.StructValues["Value"] != null)
                        {
                            str = sv.StructValues["Value"].StringValue;

                            dtName = ((Struct)Type.SourceDT.GetLeafType().BaseType).Fields["Value"].TypeName;
                        }
                    }
                    if (dtName.ToUpper() == "FLOAT" || dtName.ToUpper() == "REAL" || dtName.ToUpper() == "FLOATINGPOINT")
                    {
                        float floatVal;
                        float.TryParse(str, out floatVal);
                        var val = Math.Round(floatVal, 3);
                        str = (val).ToString();
                    }
                    if (ParamDisplayType!=null)
                    {
                        int w;
                        bool parseSucceed = int.TryParse(initialVal.ToString(), out w);
                        if (parseSucceed)
                        {
                            var res = getDisplayText(w);
                            return res;
                        }
                    }
                    if (str.Length > 20)
                        str = str.Substring(0, 20) +"...";

                    return str;//.Length>9? str.Substring(0,7)+"...":str;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            float fvalue;
            try
            {
                fvalue = float.Parse(((SimpleValue)initialVal).FValue);
            }
            catch //(FormatException e)
            {
                fvalue = 0;
            }

            return getDisplayText(fvalue);
        }

        private string getDisplayText(Object fvalue)
        {
            string title = "";
            try
            {
                if (paramDisplayType is ParamDisplayType_Enum)
                {
                    int intVal;
                    int.TryParse(fvalue.ToString(), out intVal);
                    title = ((ParamDisplayType_Enum)paramDisplayType).EnumElemDescriptors[intVal];
                    if (string.IsNullOrEmpty(title))
                        title = fvalue.ToString();
                }
                else if (paramDisplayType is ParamDisplayType_Set)
                {
                    var paramDisplayType_Set = (ParamDisplayType_Set)paramDisplayType;
                    var uintVal = uint.Parse(fvalue.ToString());
                    title = paramDisplayType_Set.getDisplayValue(uintVal);
                }
                else if (ParamDisplayType is ParamDisplayType_BitEnum)
                {
                    var paramDisplayType_BitEnum = (ParamDisplayType_BitEnum)paramDisplayType;
                    if (paramDisplayType_BitEnum != null)
                    {
                        var byteVal = byte.Parse(fvalue.ToString());
                        title = paramDisplayType_BitEnum.getDisplayValue(byteVal);
                    }
                }
                else if (ParamDisplayType is ParamDisplayType_FFTime)
                {
                    var paramDisplayType_FFTime = (ParamDisplayType_FFTime)paramDisplayType;
                    if (paramDisplayType_FFTime != null)
                    {
                        float floatVal ;
                        float.TryParse(fvalue.ToString(),out floatVal);
                    title = paramDisplayType_FFTime.getDisplayValue(floatVal);
                    }
                }

                if (TypeName.ToUpper() == "BOOL")
                    if (title != null && (title == "1" || title.ToUpper() == "TRUE"))
                        title = "True";
                    else
                        title = "False";

                //if (title.Length > 9)
                //    title = title.Substring(0, 7) + "...";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return title;
        }

        public string getFieldDisplayText(Value StructValue, string fieldName)
        {
            try
            {
                var value = StructValue;
                string title = "";
                if (value == null || !(Type.SourceDT.GetLeafType().BaseType is Struct))
                    return "";
                var StructType = (Struct)Type.SourceDT.BaseType;
                var field = (VariableFF)StructType.Fields[fieldName];

                if (!(value is StructValue))
                    return "";
                var structValue = (StructValue)value;
                if (structValue.StructValues[fieldName] == null)
                    return "";

                if (field.paramDisplayType == null)
                    if (structValue.StructValues[fieldName] != null && structValue.StructValues[fieldName].Value != null)
                        return structValue.StructValues[fieldName].Value.ToString();


                int FieldValue = 0;
                if (structValue.StructValues[fieldName] != null &&
                    structValue.StructValues[fieldName].Value is SimpleValue)
                {
                    var fieldVal = structValue.StructValues[fieldName];
                    if (fieldVal.StringValue.ToLower() == "true" || fieldVal.StringValue.ToLower() == "false")
                    {
                        var val = bool.Parse(fieldVal.StringValue.ToLower());
                        FieldValue = val?1:0;
                    }
                    else
                         FieldValue = int.Parse(((SimpleValue)fieldVal.Value).FValue);
                }
                else if (!string.IsNullOrEmpty(structValue.StructValues[fieldName].StringValue))
                    try
                    {
                        FieldValue = int.Parse(structValue.StructValues[fieldName].StringValue);
                    }
                    catch (Exception)
                    {
                        return structValue.StructValues[fieldName].StringValue;
                    }
                if (field.paramDisplayType is ParamDisplayType_Enum)
                {
                    title = ((ParamDisplayType_Enum)field.paramDisplayType).EnumElemDescriptors[FieldValue];
                    if (string.IsNullOrEmpty(title) && field.TypeName == "BoolDS66Flexible")
                    {
                        title = (FieldValue != 0).ToString();
                    }
                }
                else if (field.ParamDisplayType is ParamDisplayType_Set)
                {
                    var paramDisplayType_Set = (ParamDisplayType_Set)field.paramDisplayType;
                    if (paramDisplayType_Set != null)
                        title = paramDisplayType_Set.getDisplayValue((uint)FieldValue);
                }
                else if (field.ParamDisplayType is ParamDisplayType_BitEnum)
                {
                    var paramDisplayType_bitEnum = (ParamDisplayType_BitEnum)field.paramDisplayType;
                    if (paramDisplayType_bitEnum != null)
                        title = paramDisplayType_bitEnum.getDisplayValue((byte)FieldValue);
                }
                return title;
            }
            catch
            {
                return "";
            }
        }

        public string GetOfflineValueFromDisplayText(string displayText)
        {
            if (ParamDisplayType == null)
                return displayText;
            var res = ParamDisplayType.FromString(displayText);
            return res;
        }

        public string GetFieldDisplayText(string FieldName)
        {
            return getFieldDisplayText(true, FieldName);
        }

        public string DisplayTextToFieldValue(string pFieldDisplayText, string fieldName)
        {
            try
            {
                Value fieldValue;
                if (paramDisplayType == null)
                    return pFieldDisplayText;
                if (string.IsNullOrEmpty(pFieldDisplayText) || !(Type.SourceDT.GetLeafType().BaseType is Struct))
                    return "";
                var StructType = (Struct)Type.SourceDT.BaseType;
                var field = (VariableFF)StructType.Fields[fieldName];
                try
                {
                    var s = field.GetOfflineValueFromDisplayText(pFieldDisplayText);
                    var i = int.Parse(s);
                    return i.ToString();
                }
                catch (Exception e)
                {
                    return "";
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        public virtual void ImportValue(VariableBase variableBase, bool importMultiplicity = true)
        {
            try
            {
                if (variableBase == null)
                    return;
#if HISTT//2
                InitialValue = variableBase.InitialValue;
#else
                if (variableBase.InitialValueObj != null)
                    InitialValueObj = variableBase.InitialValueObj.Clone();
                else
                    InitialValue = InitialValue;
#endif
                RetentivityType = variableBase.RetentivityType;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void CheckAndSetName(string value, bool isUserRename)
        {
            if (VariableTreeNodeType != null)
            {
                //var cancelArgs =
                //    new VariableTreeCancelEventArgs(false, VariableTreeActions.Rename, VariableTreeNodeType.Node,
                //                                    value, isUserRename);
                //if (value != name)
                //    VariableTreeNodeType.VariableTree.OnBeforeRename(cancelArgs);
                //if (cancelArgs.Cancel)
                //{
                //    VariableTreeNodeType.Node.Text = value;
                //    return;
                //}
                //VariableTreeNodeType.Node.Text = value;
            }
            SetName(value);
        }

        protected virtual void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
        {
            XmlHandler.AddAttribute(doc, varNode, "name", Name);
            XmlHandler.AddAttribute(doc, varNode, "model", ParameterModel.None.ToString());
            XmlHandler.AddAttribute(doc, varNode, "storageType", StorageType.ToString());
            XmlHandler.AddAttribute(doc, varNode, "unitType", Unit.ToString());
            XmlHandler.AddAttribute(doc, varNode, "modified", Modified.ToString());
            XmlHandler.AddAttribute(doc, varNode, "readOnly", ReadOnly.ToString());
            XmlHandler.AddAttribute(doc, varNode, "isBuiltIn", IsBuiltIn.ToString());
            XmlHandler.AddAttribute(doc, varNode, "isEditable", Editable.ToString());
            XmlHandler.AddAttribute(doc, varNode, "exportToDal", ExportData.ToString());
            XmlHandler.AddAttribute(doc, varNode, "exportToAE", ExportEvent.ToString());
            XmlHandler.AddAttribute(doc, varNode, "useInHMI", UseInHMI.ToString());
            XmlHandler.AddAttribute(doc, varNode, "useInHMI", UseInHMI.ToString());
            XmlHandler.AddAttribute(doc, varNode, "retentivityType", RetentivityType.ToString());
            XmlHandler.AddAttribute(doc, varNode, "toBeSaved", ToBeStored.ToString());
        }

        #endregion

        public int CompareTo(object obj)
        {
            if (!(obj is VariableBase))
                return -1;
            var variableBase = (VariableBase)obj;
            return RelativeIndex.CompareTo(variableBase.RelativeIndex);
        }

        protected virtual void LoadXmlNodeChild(XmlNode node)
        {
            try
            {
                if (node.Name == "type")
                {
                    //DataType dt;
                    if (node.FirstChild.Name == "derived")
                    {
                        string derivedTypeName = node.FirstChild.Attributes["name"].Value;
                        if (derivedTypeName == "DS66" &&
                            ((this.VariableManager is VariableManager) &&
                             ((VariableManager)this.VariableManager).Pou != null &&
                             ((VariableManager)this.VariableManager).Pou.UserDefined))
                            derivedTypeName = "DS66_Flexible";
                        TypeName = derivedTypeName;
                    }
                    else
                    {
                        MainManager.WriteError(" load error");
                        return;
                    }
                }
                else if (node.Name == "Help")
                {
                    string helpString = node.Attributes["Help"].Value;
                    Help = helpString;
                }

                else if (node.Name == "initialValue")
                {
                    if (string.IsNullOrEmpty(TypeName) || TypeName.ToUpper() == "ANY")
                    {
                        foreach (var parentChild in node.ChildNodes) //FindDialog Type Node
                        {
                            if (parentChild is XmlNode &&
                                string.Equals(((XmlNode)parentChild).Name, "type",
                                              StringComparison.CurrentCultureIgnoreCase))
                            {
                                var typeNode = (XmlNode)parentChild;
                                LoadXmlNodeChild(typeNode);
                            }
                        }
                    }
                    Value val = Value.CreatedValue(TypeName, node, null);
                    if (val == null)
                    {
                        //    MainManager.WriteError(this.Name + ": Variable.LoadXMLNodeChildern: Value is null");
                        return;
                    }

                    InitialValueObj = val;

                    try
                    {
                        //if (this.InitialValueObj != null)
                        //    this.InitialValue = this.InitialValueObj.ToString();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else if (node.Name == "documentation")
                {
                    Documentation = new Documentation(node.InnerText);
                }
                if (node.Name == "documentation")
                    Documentation = new Documentation(node.InnerText);

                if ((node.Name == "EnumDisplay") || (node.Name == "SetDisplay") ||
                    (node.Name == "RangeDisplay") || (node.Name == "BitEnumDisplay"))
                {
                    ParamDisplayType = ParamDisplayType.LoadParamDisplayType(node);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected virtual void AddXMLSubElements(XmlDocument doc, XmlElement varNode)
        {
            var typeNode = doc.CreateElement("type");
            Type.StoreTo(doc, typeNode);

            varNode.AppendChild(typeNode);
            if (!(this is FBInstance) && InitialValueObj != null)
                InitialValueObj.StoreTo(doc, varNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, varNode);

            //if (ParamDisplayType != null)
            //    ParamDisplayType.StoreTo(doc, varNode);
            if (Help != null || Help != "")
            {
                XmlElement HelpNode = doc.CreateElement("Help");
                XmlHandler.AddAttribute(doc, HelpNode, "Help", Help);
                varNode.AppendChild(HelpNode);
            }
        }

        protected void LoadXmlNodeChildren(XmlNode parent)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                try
                {
                    LoadXmlNodeChild(node);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        protected virtual void LoadXmlNodeAttributes(XmlNode parent)
        {
            var xmlIsBuiltIn = parent.Attributes.GetNamedItem("isBuiltIn");
            if (xmlIsBuiltIn != null)
            {
                IsBuiltIn = bool.Parse(xmlIsBuiltIn.Value);
            }
            var xmlIsEditable = parent.Attributes.GetNamedItem("isEditable");
            if (xmlIsEditable != null)
            {
                Editable = bool.Parse(xmlIsEditable.Value);
            }
            var xmlUnit = parent.Attributes.GetNamedItem("unitType");
            if (xmlUnit != null)
            {
                try
                {
                    if (!string.IsNullOrEmpty(xmlUnit.Value))
                        Unit =
                            (ParameterUnitsModifierType)
                            System.Enum.Parse(typeof(ParameterUnitsModifierType), xmlUnit.Value);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            var xmlStorageType = parent.Attributes.GetNamedItem("storageType");
            if (xmlStorageType != null)
            {
                StorageType =
                    (ParameterStorageType)
                    System.Enum.Parse(typeof(ParameterStorageType), xmlStorageType.Value);
            }
            var xmlModified = parent.Attributes.GetNamedItem("modified");
            if (xmlModified != null)
            {
                Modified = bool.Parse(xmlModified.Value);
                var v = Modified;
            }
            var xmlReadOnly = parent.Attributes.GetNamedItem("readOnly");
            if (xmlReadOnly != null)
            {
                ReadOnly = bool.Parse(xmlReadOnly.Value);
            }
            var xmlRetentivityType = parent.Attributes.GetNamedItem("retentivityType");
            if (xmlRetentivityType != null)
            {
                RetentivityType = (VariableRetentivityType)System.Enum.Parse(typeof(VariableRetentivityType), xmlRetentivityType.Value);
            }
            //var xmlRToBeSaved = parent.Attributes.GetNamedItem("toBeSaved");
            //if (xmlRetentivityType != null)
            //{
            //    RetentivityType = (VariableRetentivityType)System.Enum.Parse(typeof(VariableRetentivityType),xmlRetentivityType.Value);
            //}
            var xmlExportToDal = parent.Attributes.GetNamedItem("exportToDal");
            if (xmlExportToDal != null)
            {
                ExportData = bool.Parse(xmlExportToDal.Value);
            }
            var xmlExportToAE = parent.Attributes.GetNamedItem("exportToAE");
            if (xmlExportToAE != null)
            {
                ExportEvent = bool.Parse(xmlExportToAE.Value);
            }
            var xmluseInHMI = parent.Attributes.GetNamedItem("useInHMI");
            if (xmluseInHMI != null)
            {
                UseInHMI = bool.Parse(xmluseInHMI.Value);
            }
            else UseInHMI = ExportData || ExportEvent;
        }

        public virtual void PreDispose()
        {
            foreach (VariableBase variableBase in varCollection)
            {
                variableBase.PreDispose();
            }
            varCollection.Clear();
        }
        [Browsable(false)]
        public string DisplayMonitoringValue
        {
            get { return getDisplayValue(MonitoringValueObj, false); }
        }

        [Browsable(false)]
        public string DisplayOfflineValue
        {
            get { return getDisplayValue(InitialValueObj, false); }
        }
        internal string getDisplayValue(Value initialVal, bool isNegated)
        {
            string val = getDisplayText(initialVal, isNegated);
            if (Type.SourceDT.BaseType is Struct)
            {
                var st = ((Struct)Type.SourceDT.BaseType);
                if (initialVal == null || !(initialVal is StructValue))
                    return val;
                foreach (Variable field in st.Fields)
                    if (field.Name.ToUpper() == "VALUE" && val != null)
                    {
                        val = getFieldDisplayText(initialVal, field.Name);
                    }
            }
            return val;
        }

        private Dictionary<string, VariableBase> elements;

        public VariableBase GetElement(string namee)
        {
            if (elements == null)
                InitializeElements();
            VariableBase element = null;
            if (elements != null)
                elements.TryGetValue(namee.ToLower(), out element);
            return element;
        }

        public VariableBase GetArrayElement(int index)
        {
            return GetElement(string.Format("{0}[{1}]", Name, index));
        }

        public List<VariableBase> GetElements()
        {
            if (elements == null)
                InitializeElements();
            return elements != null ? new List<VariableBase>(elements.Values) : null;
        }

        public void AddElement(string fieldName, string val)
        {
            elements.Add(fieldName.ToLower(), new Variable(VarCollection) { Name = fieldName, InitialValue = val });
        }

        private void InitializeElements()
        {
            elements = new Dictionary<string, VariableBase>();
            if (Type.SourceDT == null)
                return;
            var array = Type.SourceDT.BaseType as Array;
            if (array != null)
                for (var di = 0; di <= array.Dimension.Count - 1; di++)
                    for (var i = 0; i <= array.Dimension[di].Upper - array.Dimension[di].Lower; i++)
                    {
                        var variable = new VariableFF(varCollection)
                        {
                            Name = string.Format("{0}[{1}]", Name, i),
                            TypeName = array.BaseType.Name,
                            RelativeIndex = (uint)i,
                            MonitoringValue = ""
                        };
                        elements.Add(variable.Name.ToLower(), variable);
                    }

            var strct = Type.SourceDT.BaseType as Struct;
            if (strct != null)
                for (var i = 0; i < strct.Fields.Count; i++)
                {
                    var field = strct.Fields[i].Clone(varCollection);
                    if (elements.ContainsKey(field.Name.ToLower()))
                        field.Name = field.Name + i;
                    field.MonitoringValue = "";
                    elements.Add(field.Name.ToLower(), field);
                }
        }

#if HISTT//24
        [Browsable(false)]
        public Value InitialValueObj
        {
            get
            {
                return Value.CreateSimpleValue(TypeName, InitialValue);
            }
            set { InitialValue = value.ToString(); }
        }

        [Browsable(false)]
        public Value MonitoringValueObj
        {
            get
            {
                return Value.CreateSimpleValue(TypeName, MonitoringValue);
            }
        }
	
        internal string getDisplayValue(string initialVal, bool isNegated)
        {
            string val = getDisplayText(true, isNegated);
            if (Type.SourceDT.BaseType is Struct)
            {
                var st = ((Struct) Type.SourceDT.BaseType);
                if (initialVal == null)
                    return val;
                foreach (Variable field in st.Fields)
                    if (field.Name.ToUpper() == "VALUE" && val != null)
                    {
                        val = getFieldDisplayText(true, field.Name);
                    }
            }
            return val;
        }

        [Browsable(false)]
        public string DisplayValue
        {
            get { return getDisplayValue(MonitoringValue, false); }
        }

        public string InitialValue
        {
            get
            {
                if (String.IsNullOrEmpty(initialValue))
                    InitialValue = Type.InitialValue != null ? Type.InitialValue.ToString() : "";
                return initialValue;
            }
            set
            {
                List<VariableBase> elems = GetElements();
                if (elems.Count > 0)
                {
                    var tokens = GetTokens(value);
                    for (int i = 0; i < tokens.Count; i++)
                        elems[i].InitialValue = tokens[i];
                }
                initialValue = value;
            }
        }


        [Browsable(false)]
        public string MonitoringValue
        {
            get { return monitorValue; }
            set
            {
                List<VariableBase> elems = GetElements();
                if (elems.Count > 0)
                {
                    var tokens = GetTokens(value);
                    for (int i = 0; i < tokens.Count; i++)
                        elems[i].MonitoringValue = tokens[i];
                }
                monitorValue = value;
            }
        }

        private static List<string> GetTokens(string value)
        {
            int x = 0;
            if (value.StartsWith("["))
                value = value.Substring(1, value.Length - 2);
            value += ",";
            var tokens = new List<string>();
            string s = "";
            foreach (var c in value)
            {
                if (x == 0 && c == ',')
                {
                    tokens.Add(s);
                    s = "";
                }
                else
                {
                    if (c == '[')
                        x++;
                    else if (c == ']')
                        x--;
                    s += c;
                }
            }
            return tokens;
        }
	
        

        public string getDisplayText(bool offlineOrMonitor, bool isNegated)
        {
            var initialVal = offlineOrMonitor ? InitialValue : MonitoringValue;
            try
            {
                if (initialVal == null)
                    return "";
                var str = initialVal.ToString().Trim();
                if ((ParamDisplayType == null) ||
                     ((str == "0" || str == "1" ||
                       (str.ToLower() == "true") || str.ToLower() == "false")))
                {
                    var dtName = TypeName.ToUpper();
                    var boolVal = false;
                    if (dtName == "BOOL" && (str == "0" || str == "1" || bool.TryParse(str.Replace("\"",""),out boolVal)))
                    {
                        boolVal = ((str == "1") || boolVal);
                        if (isNegated)
                            boolVal = !boolVal;
                        return boolVal ? "True" : "False";
                    }
                    
                    if (str.Length > 0 && str[str.Length - 1] == "\0"[0])
                        str = str.Remove(str.Length - 1, 1);
                    if (dtName == "FLOAT" || dtName == "REAL" || dtName == "FLOATINGPOINT")
                    {
                        float floatVal;
                        float.TryParse(str, out floatVal);
                        var val = Math.Round(floatVal, 3);
                        str = val.ToString();
                    }
                    return str; //.Length>9? str.Substring(0,7)+"...":str;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            float fvalue = 0;
            float.TryParse("0" + initialVal, out fvalue);
            return getDisplayText(fvalue);
        }
	
	    internal string getFieldValue(string fieldName)
        {
            if (GetElement(fieldName) == null)
                return "";
            return GetElement(fieldName).InitialValue;
        }

	    internal string getFieldMonitoringValue(string fieldName)
        {
            if (GetElement(fieldName) == null)
                return "";
            return GetElement(fieldName).MonitoringValue;
        }

        public string getFieldDisplayText(bool offlineOrMonitor, string fieldName)
        {
            var element = GetElement(fieldName);
            return element == null ? "" : element.getDisplayText(offlineOrMonitor, false);
        }
	
	    public void SetFieldValueFromDisplayValue(string fieldDisplayValue, string fieldName)
        {
            var val = DisplayTextToFieldValue(fieldDisplayValue, fieldName);

            if (GetElement(fieldName) == null)
                return;
            var svi = GetElement(fieldName);
            svi.InitialValue = val;
        }

       

        
#else
        [Browsable(false)]
        public Value InitialValueObj
        {
            get
            {
                if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
                {
                    return new LiteralValue("True");
                }
                if (initialValue != null)
                    return initialValue;
                if (Type.InitialValue == null)
                    return null;
                initialValue = Type.InitialValue.Clone();
                return initialValue; //		return Type.InitialValue; // ke841221
            }
            set
            {
                initialValue = value;
                if (value is StructValue)
                {
                    var sv = value as StructValue;
                    if (Type.SourceDT == null)
                        return;
                    BaseType sourceBT = Type.SourceDT.GetLeafType().BaseType;
                    if (sourceBT is Struct)
                    {
                        var sdt = sourceBT as Struct;
                        foreach (StructValueItem svi in sv.StructValues)
                        {
                            try
                            {
                                var field = sdt.Fields[svi.FieldName];
                                if (field == null)
                                    continue;
                                if (svi.Value != null)
                                    field.InitialValueObj = svi.Value;
                                else
                                    field.InitialValue = svi.StringValue;
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                    }
                }
            }
        }

        [Browsable(false)]
        public Value MonitoringValueObj
        {
            get
            {
                if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
                    VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
                {
                    return new LiteralValue("True");
                }
                if (monitorValue != null)
                    return monitorValue;
                return monitorValue;  //		return Type.InitialValue; // ke841221
            }
            set
            {
                monitorValue = value;
            }
        }

        //internal string getDisplayValue(Value initialVal, bool isNegated)
        //{
        //    string val = getDisplayText(initialVal, isNegated);
        //    if (Type.SourceDT.BaseType is Struct)
        //    {
        //        var st = ((Struct)Type.SourceDT.BaseType);
        //        if (initialVal == null || !(initialVal is StructValue))
        //            return val;
        //        foreach (Variable field in st.Fields)
        //            if (field.Name.ToUpper() == "VALUE" && val != null)
        //            {
        //                val = getFieldDisplayText(initialVal, field.Name);
        //            }
        //    }
        //    return val;
        //}

        public virtual string InitialValue
        {
            get 
            {
                try
                {
                    if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
                    {
                        return "True";
                    }
                    string res = "";
                    if (initialValue == null && Type != null && Type.InitialValue != null)
                        res = Type.InitialValue.ToString();
                    else if (initialValue != null)
                    {
                        res = initialValue.ToString();
                    }
                    return res;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return "";
            }
            set
            {
                var errorMsg = "";
                SetInitialValue(value,out errorMsg);
            }
        }

        internal bool SetInitialValue(string value,out string errorMessage)
        {
//              modified = true;
            errorMessage = "";
            if (value == "")
            {
                //    fInitialValueStr = value;
                InitialValueObj = null;
                return true;
            }
            Var_initialization v = getInitialValueObj(value);
            if (v != null)
                if (CheckInitialValue(value, v,out errorMessage))
                {
                    //  fInitialValueStr = value;
                    InitialValueObj = v.toValue;
                }
                else
                {
                    return false;
                }
            return true;
        }

        [Browsable(false)]
        public string MonitoringValue
        {
            get
            {
                try
                {
                    if (Name == "ENI" && VariableManager != null && VariableManager.ContainerFBInstance != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock.ENI != null &&
                        VariableManager.ContainerFBInstance.RelatedBlock.ENI.ConnectedLHSPin == null)
                    {
                        return "True";
                    }
                    string res = "";
                    if (monitorValue != null)
                    {
                        res = monitorValue.ToString();
                    }
                    return res;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return "";
            }
            set
            {
                //              modified = true;

                if (value == "")
                {
                    //    fInitialValueStr = value;
                    MonitoringValueObj = null;
                    return;
                }
                Var_initialization v = getInitialValueObj(value);
                var errorMsg = "";
                if (v != null)
                    if (CheckInitialValue(value, v,out errorMsg))
                    {
                        //  fInitialValueStr = value;
                        MonitoringValueObj = v.toValue;
                    }
            }
        }
        [Browsable(false)]
        public string PrevTypeName
        {
            get { return prevTypeName; }
            set { prevTypeName = value; }
        }

        public string getDisplayText(bool offlineOrMonitor, bool isNegated)
        {
            var mvObj = offlineOrMonitor ? InitialValueObj : MonitoringValueObj;
            var s = getDisplayText(mvObj, isNegated);
            return s;
        }

        internal string getFieldValue(string fieldName)
        {
            var valueObj = InitialValueObj;
            if (valueObj == null || !(Type.SourceDT.BaseType is Struct))
                return "";

            if ((valueObj is StructValue) &&
                ((StructValue)valueObj).StructValues[fieldName] != null)
            {
                if (((StructValue)valueObj).StructValues[fieldName].Value != null)
                    return ((StructValue)valueObj).StructValues[fieldName].Value.ToString();
                return ((StructValue)valueObj).StructValues[fieldName].StringValue;
            }
            return "";
        }

        internal string getFieldMonitoringValue(string fieldName)
        {
            var valueObj = MonitoringValueObj;
            if (valueObj == null || !(Type.SourceDT.BaseType is Struct))
                return "";

            if ((valueObj is StructValue) &&
                ((StructValue)valueObj).StructValues[fieldName] != null)
            {
                if (((StructValue)valueObj).StructValues[fieldName].Value != null)
                    return ((StructValue)valueObj).StructValues[fieldName].Value.ToString();
                return ((StructValue)valueObj).StructValues[fieldName].StringValue;
            }
            return "";
        }

        public string getFieldDisplayText(bool offlineOrMonitor, string fieldName)
        {
            if (offlineOrMonitor)
                return getFieldDisplayText(InitialValueObj, fieldName);
            return getFieldDisplayText(MonitoringValueObj, fieldName);
        }

        public void SetFieldValueFromDisplayValue(string fieldDisplayValue, string fieldName)
        {
            var val = DisplayTextToFieldValue(fieldDisplayValue, fieldName);

            var strctVal = InitialValueObj as StructValue;
            if (strctVal == null)
                return;

            var svi = strctVal.StructValues[fieldName];
            svi.StringValue = val;
            svi.Value = new LiteralValue(val);
        }
#endif
    }

    public class VariableNameEditor : UITypeEditor
    {
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var v = context.Instance as VariableBase;
            if (v != null)
                v.SetName(value as string);
            MainManager.Instance.RefreshVariableBrowser();
            return value;
        }

        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.None;
        }
    }

    public class VariableTypeEditor : UITypeEditor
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
            if (variable == null || !variable.Editable)
                return;

            if (list.SelectedItem != null)
            {
                var dtName = (string)list.SelectedItem;
                var dt = TypeManager.Instance.GetDataType(dtName.Trim());
                if (dt == null)
                {
                    vaiableNewTypeName = variable.PrevTypeName;
                    return;
                }
                
                vaiableNewTypeName = dt.Name;
                variable.TypeName = dt.Name;
                variable.InitialValue = dt.InitialValue.ToString();

                BlockDepository.PropagateRetypeVariableToBlockInstance(
                    ((VariableManager)variable.VariableManager).POUName, variable, dtName);
            }
        }

        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            wfes = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
            if (wfes != null)
            {
                Variable variable;
                if (context.Instance is Variable)
                    variable = context.Instance as Variable;
                else if (context.Instance is FBDVariable)
                    variable = ((FBDVariable)context.Instance).Variable;
                else
                {
                    var first = ((Object[])context.Instance)[0];
                    if (first is Variable)
                        variable = context.Instance as Variable;
                    else if (first is FBDVariable)
                        variable = ((FBDVariable)first).Variable;
                    else return null;
                }

                list.DoubleClick += listBox1_DoubleClick;
                list.Click += listBox1_DoubleClick;
                list.Items.Clear();
                list.Tag = variable;
                list.SelectedIndexChanged += cbVariableTypeChange;

                foreach (DataType dataType in TypeManager.Instance.DataTypes)
                {
                    var vis = dataType.IsVisible;
                    if ((dataType.IsVisible && !(dataType.BaseType is GenericType)) || dataType.Name == "__Sfc_Activation")
                    {
                        string dtName = dataType.Name;
                        list.Items.Add(dtName);
                    }
                }

                if (variable != null)
                    list.SelectedIndex = list.Items.IndexOf(variable.Type.SourceDT.Name);
                list.Sorted = true;

                wfes.DropDownControl(list);

                if (context.Instance is Variable)
                    EditVariable(context.Instance as Variable, ref value);
                else if (context.Instance is FBDVariable)
                    EditVariable(((FBDVariable)context.Instance).Variable, ref value);
                else if (context.Instance is Object[])
                    foreach (var var in ((Object[])context.Instance))
                        if (var is Variable)
                            EditVariable(var as Variable, ref value);
                        else if (var is FBDVariable)
                            EditVariable(((FBDVariable)var).Variable, ref value);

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

    public abstract class WatchChangeAction
    {
        public VariableBase Variable { get; set; }
        //       public string oldValue { get; set; }
        public string NewValue { get; set; }
        public abstract string OldValue { get; }
        public string NewText { get; set; }
        public string OldText { get; set; }
        public abstract string Description { get; }
        public abstract string SubjectTypeName { get; }
    }
    public class WatchSimpleVariableChangeValue : WatchChangeAction
    {
        public override string OldValue
        {
            get { return Variable.InitialValue; }
        }

        public override string Description
        {
            get
            {
                string str = "Variable: " + Variable.Name;
                return str + " OldValue=" + OldValue + "; NewValue=" + NewText;
            }
        }

        public override string SubjectTypeName
        {
            get { return Variable == null ? "Any" : Variable.TypeName; }
        }
    }

    public class WatchStructVariableChangeValue : WatchChangeAction
    {
        public string FieldName { get; set; }

        public override string OldValue
        {
            get
            {

                if (Variable == null)
                    return null;
#if !HISTT//2
                if ((Variable.InitialValueObj == null) || !(Variable.InitialValueObj is StructValue))
                    return null;
#endif
                return Variable.getFieldDisplayText(true, FieldName);
            }
        }

        public override string Description
        {
            get
            {
                string str = "Variable: " + Variable.Name + "." + FieldName;
                return str + " OldValue=" + OldValue + "; NewValue=" + NewValue;
            }
        }

        public override string SubjectTypeName
        {
            get
            {
                if (Variable == null || Variable.Type.SourceDT == null ||
                    !(Variable.Type.SourceDT.GetLeafType().BaseType is Struct))
                    return "Any";
                var fld = ((Struct)Variable.Type.SourceDT.GetLeafType().BaseType).Fields[FieldName];
                return fld == null ? "Any" : fld.TypeName;
            }
        }

        public Struct StructType
        {
            get
            {
                if (Variable == null || !(Variable.Type.SourceDT.BaseType is Struct))
                    return null;
                var strct = (Struct)(Variable.Type.SourceDT.BaseType);
                return strct;
            }
        }

        public Variable Field
        {
            get
            {
                if (Variable == null)
                    return null;
                return StructType.Fields[FieldName] as Variable;
            }
        }
    }

    public class WatchArrayVariableChangeValue : WatchChangeAction
    {
        public uint CellIndex { get; set; }

        public override string OldValue
        {
            get
            {
#if HISTT//2
                if (Variable == null || Variable.GetArrayElement((int) CellIndex)!=null)
                    return "";
                return Variable.GetArrayElement((int)CellIndex).InitialValue;
#else
                if (Variable == null || Variable.InitialValueObj == null || !(Variable.InitialValueObj is ArrayValue) || CellIndex < 0)
                    return "";
                var arrVal = (ArrayValue)Variable.InitialValueObj;
                if (CellIndex > arrVal.ArrayValues.Count - 1)
                    return "";
                var v = arrVal.ArrayValues[(int)CellIndex].Value;
                return v.ToString();
#endif
            }
        }

        public override string Description
        {
            get
            {
                string str = "Variable: " + Variable.Name + "[" + CellIndex + "]";
                return str + " OldValue=" + OldValue + "; NewValue=" + NewText;
            }
        }

        public override string SubjectTypeName
        {
            get
            {
                if (Variable == null || Variable.Type.SourceDT == null ||
                    !(Variable.Type.SourceDT.GetLeafType().BaseType is Array))
                    return "Any";
                var tp = ((Array)Variable.Type.SourceDT.GetLeafType().BaseType).CellType;
                return tp;
            }
        }
    }
}

