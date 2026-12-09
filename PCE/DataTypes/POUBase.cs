using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using System.Xml;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Progress;
using DXS.PCE.Naming;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Versioning.Propagator;
using ZetaCompressionLibrary;
using DXS.DAL;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Preferences;

public enum IsTBEnum
{
    NotAssigned=0,
    IsTB=1,//ZigBee
    IsFB=2,
    IsUI_TB = 3,//UI_TB
}
namespace DXS.PCE.DataTypes
{
    public enum ActionSaveMode
    {
        Insert,
        Replace
    }

   

    [Flags]
    public enum BlockPouTypeEnum
    {
        //value,
        None = 1,
        Standard1131Pou = 2,
        StandardFFPou = 4,
        FlexibeFunctionBlock = 32      
    }

    public enum PouFunctionBlockType
    {
        ResourceBlock,
        TrancducerBlock,
        FunctionBlock
    }

    [Serializable]
    public class PouBase : BodyContainer, IVariableManagerContainer//, IOfflineDownloadItem
    {
        #region Constructors

        public PouBase(string pPouName, PouType pType, BlockPouTypeEnum pBlockPouType)
        {
            //this.mappingBreakpoints = new List<Mapping>();
            try
            {
                variableManager = CreateVariableManager(this);
                Name = pPouName;
                PouFileName = pPouName;
                PouType = pType;
                BlockPouType = pBlockPouType;
                actions = new ActionCollection(this);
                transitions = new TransitionCollection(this);
                structDT = new DataType();
                structDT.IsFbStructure = true;
                VariableManager.OutputVars.Clear();
                UpdateFunctionSpecificPins();
                //VarList vl = variableManager.CreateVariableList(ContainerVariableManager.OutputVars);
                //Variable v = new VariableFF(vl,pPouName,"ANY");
                //vl.Add(v) ;
                //OutputPins.Add(vl);
                nameManager = new FFBNameManager();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            Documentation = new Documentation("");
        }

        /// <summary>
        public PouBase(string name, string pouTypeName, BlockPouTypeEnum pBlockPouType)
        {
            //this.mappingBreakpoints = new List<Mapping>();
            VariableManager = CreateVariableManager(this);
            Name = name;
            PouFileName = name;
            BlockPouType = pBlockPouType;
            structDT = new DataType();
            structDT.IsFbStructure = true;
            actions = new ActionCollection(this);
            transitions = new TransitionCollection(this);
            switch (pouTypeName.ToLower())
            {
                case "program":
                    PouType = PouType.Program;
                    break;

                case "functionblock":
                    PouType = PouType.FunctionBlock;
                    break;

                case "function":
                    PouType = PouType.Function;
                    break;

                default:
                    PouType = PouType.None;
                    break;
            }
            UpdateFunctionSpecificPins();
            nameManager = new FFBNameManager();
            Documentation = new Documentation("");
        }

        public PouBase(int inputCount, string pName, PouType pPouType, BlockPouTypeEnum pBlockPouType)
        {
            VariableManager = CreateVariableManager(this);
            Name = pName;
            PouFileName = pName;
            actions = new ActionCollection(this);
            transitions = new TransitionCollection(this);
            PouType = pPouType;
            BlockPouType = pBlockPouType;
            structDT = new DataType();
            structDT.IsFbStructure = true;
            SetInputCount(inputCount);
            UpdateFunctionSpecificPins();
            nameManager = new FFBNameManager();
            Documentation = new Documentation("");
        }

        public PouBase(XmlNode xmlElement, BlockPouTypeEnum pBlockPouType)
        {
            variableManager = CreateVariableManager(this);
            structDT = new DataType();
            actions = new ActionCollection(this);
            transitions = new TransitionCollection(this);
            structDT.IsFbStructure = true;
            BlockPouType = pBlockPouType;
            LoadFrom(xmlElement);
            UpdateFunctionSpecificPins();
            nameManager = new FFBNameManager();
            Documentation = new Documentation("");
        }

        public PouBase(bool variableInput, int inputCount, string pName, PouType pouType, BlockPouTypeEnum pBlockPouType)
        {
            //this.mappingBreakpoints = new List<Mapping>();
            VariableManager = CreateVariableManager(this);
            Name = pName;
            PouType = pouType;
            actions = new ActionCollection(this);
            transitions = new TransitionCollection(this);
            BlockPouType = pBlockPouType;
            VariableInput = variableInput;
            structDT = new DataType();
            structDT.IsFbStructure = true;
            SetInputCount(inputCount);
            UpdateFunctionSpecificPins();
            //  if (UserDefined ||IsControlStrategy)
            nameManager = new FFBNameManager();
            Documentation = new Documentation("");
            isExternal = false;
        }
        #endregion

        #region Fields

        public static readonly int POU_MAX_RECURSIVE_PARAM_COUNT = 5000;

        private static bool _pageBreakVisibility = false;

        [NonSerialized]
        private PouFarinehType pouFarinehType;

        [NonSerialized]
        private Menu rootMenu;

        [NonSerialized]
        private NameManagerBase nameManager;

        private readonly DataType structDT;
        private uint _ddItemID;
        private ActionCollection actions;
        private bool isExternal;
        private BlockPouTypeEnum blockPouType;
        [NonSerialized]
        private Body body;
        private string category = "User Defined";
        private int enableInputIndex = -1;
        private int enableOutputIndex = -1;
        private string FFileName;
        private int FMaxInputCount = int.MaxValue;
        private bool FVariableInput;
        public bool isEncrypted;
        public long loadTime;
        private string name;
        private string codeName;
        private PouType pouType;
        internal int tempVarCount;
        private TransitionCollection transitions;
        private VariableManager variableManager;
        private string relatedOperator;
        private bool loading;

        #endregion

        #region Properties


        [Browsable(false)]
        public bool NeedUpdateRelativeIndexesOnBuild { get; set; }

        //for PouFF Name Manager is singletone on override property BlockDepository.Instance.NameManager;
        [Browsable(false)]
        public virtual NameManagerBase NameManager
        {
            get { return nameManager; }
        }

        private string pouFileName = "";

        private string pouKEiLReservedFileName = "";

        [Logical]
        public string PouEmbedReservedFileName
        {
            get
            {
                return pouKEiLReservedFileName;
            }
            set
            {
                pouKEiLReservedFileName = value;
            }
        }


        [Browsable(false)]
        public string PouFileName
        {
            get
            {
                return pouFileName;
            }
            set { pouFileName = value; }
        }

        [Browsable(false)]
        public Menu RootMenu
        {
            get { return rootMenu; }
        }

        [Browsable(false)]
        public PouFarinehType PouFarinehType
        {
            get { return pouFarinehType; }
            set 
            { 
                pouFarinehType = value;
                UpdateIcon();
            }
        }

        [Browsable(false)]
        [ReadOnly(true)]
        public string ManIdDevIdCache { get; set; }

        [Browsable(false)]
        public IUndoRedoStack UndoManager
        {
            get
            {
                try
                {
                    return body != null ? body.UndoManager : null;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return null;
            }
            set
            {
                try
                {
                    body.UndoManager = (VersionedUndoManager)value;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }


        [Browsable(true)]
        [ReadOnly(true)]
        //NOTE: for propertyGrid purposes. Don't remove
        public FullVersion Version
        {
            get
            {
                try
                {
                    return Body != null ? Body.FullVersion : null;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return null;
            }
            set
            {
                try
                {
                    body.FullVersion = value;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        [Browsable(false)]
        public string ToolTipText
        {
            get { return Document; }
            set { Document = value; }
        }

        [Browsable(false)]
        public bool ArrayInput { get; set; }

        [Browsable(false)]
        public bool Loading
        {
            get { return loading; }
            set { loading = value; }
        }

        [Browsable(false)]
        public PouFunctionBlockType PouFunctionBlockType
        {
            get
            {
                return pouFunctionBlockType;
            }
            set { pouFunctionBlockType = value; }
        }

        [Browsable(false)]
        public ushort Nary { get; set; }

        [Browsable(false)]
        public string RelatedOperator
        {
            get
            {
                if (relatedOperator == null)
                    return ", ";
                return relatedOperator.Equals("") ? "" : " " + relatedOperator + " ";
            }
            set { relatedOperator = value; }
        }

        [Browsable(false)]
        public bool IsOutputGenericDataType
        {
            get
            {
                if (OutputDataType == null)
                    return false;
                return OutputDataType.GetLeafType().BaseType is GenericType;
            }
        }

        //It means that Impplementation of Pou is based on Template
        [Browsable(false)]
        public bool IsTemplateStructure { get; set; }

        [Browsable(false)]
        public bool IsFunction
        {
            get { return pouType == PouType.Function; }
        }

        [Browsable(false)]
        public bool IsInline { get; set; }

        private string displayName;

        [NonSerialized]
        private ErrorElementCollection errorList;

        private string templateType;

        [Browsable(false)]
        public BlockPouTypeEnum BlockPouType
        {
            get
            {
                if (PouFarinehType == null)
                    return blockPouType;
                 if (pouFarinehType is Standard1131PouFarinehType)
                    return BlockPouTypeEnum.FlexibeFunctionBlock;
                return blockPouType;
            }
            set
            {
                try
                {
                    blockPouType = value;
                    if (blockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
                    {
                        variableManager.AddManualParameters(this);
                    }
                    else
                    {
                        variableManager.RemoveManualParameters(this);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        [DynamicBrowsable("IsFlexible")]
        [DisplayName("Show Execution Orders")]
        public bool ShowExecOrderForPropertyGrid
        {
            get{
                return ShowExecOrder;
            }
            set
            {
                if (Body == null)
                    return;
                if (Body.EditorBase == null)
                {
                    DialogManager.ShowInfo("Please open editor before setting \"Show Execution Order\"");
                    return;
                }
                ShowExecOrder = value;
                if (Body != null)
                    Body.ShowExecutionOrder = value;
           }
        }

        [Browsable(false)]
        public bool ShowExecOrder
        {
            get;
            set;
        }

        public const int MAX_FLEXIBLE_DDITEMID = 2199;
        [Browsable(true)]
        [DisplayName("DDItemID")]
        [Editor(typeof(DDItemIDEditor), typeof(UITypeEditor))]
        public uint DDItemIDForPropertyGrid
        {
            get { return DDItemID; }
            set
            {
                var oldFBID = FBID;
                if (value < 2000 || value > MAX_FLEXIBLE_DDITEMID ||
                    !BlockDepository.Instance.FunctionBlockDepository.DdItemExistsInFarinehFunctionBlocks(this, value))
                {
                    DDItemID = value;
                    UndoRedoCommandManager.Instance.ForceSave(Body);
                }
                else DialogManager.ShowError("DDItemID " + value + " already exists");
            }
        }

        //[ReadOnly(true)]
        //public string SmartGuidOnDal { get; set; }

        [Browsable(false)]
        [ReadOnly(true)]
        public uint DDItemID
        {
            get { return _ddItemID; }
            set
            {
                _ddItemID = value;
                UpdateBlockPouType();
            }
        }

        [Browsable(false)]
        public string DDItemIdHex
        {
            get
            {
                string dditemIdHex = String.Format("{0:X}", DDItemID);
                return dditemIdHex;
            }
        }

        [Browsable(false)]
        public string DisplayDDItemId
        {
            get
            {
                string res = DDItemID + " (" + DDItemIdHex + ")";

                return res;
            }
        }

        //[Browsable(false)]
        //public uint Period { get; set; }

        [Browsable(false)] //ke870813
        //  [Editor]
        [Editor(typeof(BlockPOUTypeEditor), typeof(UITypeEditor))]
        [Category("General")]
        public PouType PouType
        {
            get { return pouType; }
            set
            {
                if (OnChange != null)
                    OnChange(this);
                pouType = value;
                UpdateFunctionSpecificPins();
            }
        }

        [Browsable(false)]
        public ActionCollection Actions
        {
            get { return actions; }
            set { actions = value; }
        }

        [Browsable(false)]
        public bool IsExternal
        {
            get { return isExternal; }
            set { isExternal = value; }
        }

        [Browsable(false)]
        public override VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        [Browsable(false)]
        public List<Body> NestedBodies
        {
            get
            {
                var res = new List<Body>();
                foreach (SFCAction action in Actions)
                {
                    res.Add(action.Body);
                }
                foreach (Transition transition in Transitions)
                {
                    res.Add(transition.Body);
                }
                res.AddRange(res);
                return res;
            }
        }

        [Browsable(false)]
        public TransitionCollection Transitions
        {
            get { return transitions; }
            set { transitions = value; }
        }


        [DisplayName("Hint")]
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

        [Browsable(false)]
        public Documentation Documentation { get; set; }

        [ReadOnly(true)]
        public string Category
        {
            get { return category; }

            set { category = value; }
        }

        [Browsable(false)]
        public ErrorElementCollection ErrorsList
        {
            get { return errorList; }
            set { errorList = value; }
        }

        [Browsable(false)]
        [ReadOnly(false)]
        [Editor(typeof(POUTypeEditor), typeof(UITypeEditor))]
        public Derived ReturnType
        {
            get
            {
                if (VariableManager == null || PouType != PouType.Function)
                    return new Derived(GenericTypesEnum.ANY.ToString());
                return VariableManager.OutputVars.Count > 0
                           ? VariableManager.OutputVars[0].Type
                           : new Derived(ElementaryTypesEnum.INT.ToString());
            }
        }

        [Browsable(false)]
        public int InputCount //include ENI, Don't change that.
        {
            get { return VariableManager.InputVars.Count; }
            set
            {
                if (pouType == PouType.FunctionBlock) //hack
                    SetInputCount(value);
                else if (VariableInput)
                {
                    if (value > MaxInputCount)
                        SetInputCount(MaxInputCount);
                    else if (value < 2)
                        SetInputCount(2);
                    else
                        SetInputCount(value);
                }
            }
        }

        [Browsable(false)]
        public int InOutCount
        {
            get { return VariableManager.InOutVars.Count; }
            set { SetInOutCount(value); }
        }

        [Browsable(false)]
        [ReadOnly(true)]
        public bool VariableInput
        {
            get { return variableManager.MultipleVar != null; }
            internal set
            {
                /*setVariableInput(value); */
            }
        }

        [Browsable(false)]
        public int MaxInputCount
        {
            get { return FMaxInputCount; }
            set { FMaxInputCount = value; }
        }

        [Browsable(false)]
        public string FileName
        {
            get { return FFileName; }
            set { SetFileName(value); }
        }

        //[Browsable(false)]
        //[ReadOnly(true)]
        //public BlockStandardTypeEnum BlockStandardType { get; set; }

        [Browsable(false)]
        public VarCollection InputPins
        {
            get { return VariableManager.InputVars; }
        }

        [Browsable(false)]
        public VarCollection OutputPins
        {
            get { return VariableManager.OutputVars; }
        }

        [Browsable(false)]
        public VarCollection OutputEvents
        {
            get { return VariableManager.OutputEvents; }
        }

        [Browsable(false)]
        public VarCollection InputEvents
        {
            get { return VariableManager.InputEvents; }
        }

        [Browsable(false)]
        public VarCollection InOutPins
        {
            get { return VariableManager.InOutVars; }
        }

        [Browsable(false)]
        public int EnableInputIndex
        {
            get { return enableInputIndex; }
            set { enableInputIndex = value; }
        }

        [Browsable(false)]
        public int EnableOutputIndex
        {
            get { return enableOutputIndex; }
            set { enableOutputIndex = value; }
        }

        [Browsable(false)]
        public int OutputCount
        {
            get { return OutputPins.Count; }
            set { setOutputCount(value); }
        }

        [Browsable(false)]
        public string OutputType
        {
            get
            {
                if (pouType != PouType.Function)
                    return "bool";
                return OutputPin.TypeName;
            }
            set { setOutputType(value); }
        }

        [Browsable(false)]
        public DataType OutputDataType
        {
            get
            {
                if (pouType != PouType.Function)
                {
                    return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL];
                }
                return OutputPin.Type.SourceDT;
            }
            set { setOutputType(value.GetLeafType().Name); }
        }

        [Browsable(false)]
        public string TemplateType
        {
            get { return templateType; }
            set { templateType = value; }
        }

        [Browsable(false)]
        public DataType Structure
        {
            get { return getStructDT(); }
        }

        [Browsable(false)]
        public int ParamCount
        {
            get
            {
                int result = InOutCount + InputCount;
                if (OutputCount != 0)
                    if (OutputPins[Name] != null /* this.PouType == PouType.Function*/)
                        result += OutputCount - 1;
                    else
                        result += OutputCount;
                return result;
            }
        }



        [Browsable(false)]
        public VariableBase OutputPin
        {
            get
            {
                if (OutputPins[DisplayName] == null && PouType == PouType.Function)
                    OutputPins.AddVariable(DisplayName, "bool");
                if (OutputPins[DisplayName] != null)
                    return OutputPins[DisplayName];
                return null;
            }
        }

        [Browsable(false)]
        public int PinCount
        {
            get { return InputCount + OutputCount + InOutCount + VariableManager.LocalVars.Count; }
        }

        [Browsable(false)]
        public bool IsBasic
        {
            get { return BlockPouType == BlockPouTypeEnum.Standard1131Pou || BlockPouType == BlockPouTypeEnum.StandardFFPou; }
        }

        [Browsable(false)]
        public bool UserDefined
        {
            get { return Body != null && BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock; }
        }

        
       
        [DisplayName("Name")]
        [Browsable(false)]
        public string DisplayName
        {
            get { return displayName; }
        }

     
        [Browsable(false)]
        public static bool PageBreakVisibility
        {
            get { return _pageBreakVisibility; }
            set { _pageBreakVisibility = value; }
        }

           

        [Browsable(false)]
        public string CodeName
        {
            get
            {
                if (string.IsNullOrEmpty(codeName))
                    return Name;
                return codeName;
            }
            set { codeName = value; }
        }

        [Browsable(false)]
        public string SingleName
        {
            get
            {
                string[] tokens = Name.Split(new[] { '\\' });
                return tokens[tokens.Length - 1];
            }
        }

        [Browsable(false)]
        public List<PouBase> RecursiveDependentUserDefinedPous
        {
            get
            {
                var tempRes = new List<PouBase>();
                var res = new List<PouBase>();
                foreach (PouBase dependentUserDefinedPou in DependentUserDefinedPous)
                {
                    tempRes.Add(dependentUserDefinedPou);
                    tempRes.AddRange(dependentUserDefinedPou.RecursiveDependentUserDefinedPous);
                }
                foreach (PouBase pouBase in tempRes)
                {
                    if (!res.Contains(pouBase))
                        res.Add(pouBase);
                }
                return res;
            }
        }

        [Browsable(false)]
        public List<PouBase> DependentUserDefinedPous
        {
            get
            {
                var res = new List<PouBase>();
                foreach (SFCAction ac in actions)
                {
                    foreach (var pou in ac.Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                }
                foreach (Transition tr in transitions)
                    foreach (var pou in tr.Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                if (body != null)
                    foreach (var pou in Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                return res;
            }
        }

        [Browsable(false)]
        public List<PouBase> DependentUnloadedUserDefinedPous
        {
            get
            {
                var res = new List<PouBase>();
                foreach (SFCAction ac in actions)
                {
                    foreach (var pou in ac.Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                }
                foreach (Transition tr in transitions)
                    foreach (var pou in tr.Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                if (body != null)
                    foreach (var pou in Body.DependentUserDefinedPous.ToArray())
                    {
                        if (res.IndexOf(pou) < 0)
                            res.Add(pou);
                    }
                return res;
            }
        }

        [Browsable(false)]
        public List<Body> DependentUserDefinedBodies
        {
            get
            {
                var res = new List<Body>();
                foreach (PouBase pouBase in DependentUserDefinedPous)
                {
                    if (pouBase.body != null)
                        res.Add(pouBase.body);
                }
                return res;
            }
        }


        [Browsable(false)]
        [Category("General")]
        public override string Name
        {
            get { return name; }
            set { setName(value, true); }
        }

        private string fullDisplayName;

        [Browsable(false)]
        [ReadOnly(true)]
        [Category("General")]
        public string FullDisplayName
        {
            get { return string.IsNullOrEmpty(fullDisplayName) ? DisplayName : fullDisplayName; }
            set { fullDisplayName = value; }
        }

        public void setName(string newName, bool doPropagate)
        {
            try
            {
                var oldDisplayName = displayName;
                var oldName = name;
                name = newName;
                if (OnChange != null)
                    OnChange(this);
                displayName = getDisplayName();
#if DictioryVarCollection
                if(!string.IsNullOrEmpty(oldName) && oldName != name)
                {
                    if (this.UserDefined && BlockDepository.Instance.DefaultDevicePous.Contains(this))
                    {
                        BlockDepository.Instance.DefaultDevicePous.RenamePou(oldName, oldDisplayName, this);
                    }
                    else if (!IsControlStrategy && pouFarinehType != null)
                        MainManager.WriteError("PouCollection Dictionary Must Be Updated, report it");
                }
#endif
                //   ChangeRegistry.Instance.RenameRegisteredUndoManager(oldName, newName);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            if (this.Name.ToUpper().StartsWith("UI"))
                isTBEnum = IsTBEnum.IsUI_TB;
            UpdateIcon();
        }

        [Editor(typeof(PouNameEditor), typeof(UITypeEditor))]
        [DisplayName("Name")]
        [Browsable(true)]
        [Category("General")]
        [Logical]
        [Variable]
        public string NameForPropertyGrid
        {
            get { return name; }
            set
            {
                if (!NameValidityChecker.IsValidStructurally(value, StructureType.Pou))
                    return;
                if (BlockDepository.Instance.UserDefinedPous[value] != null &&
                    BlockDepository.Instance.UserDefinedPous[value] != this)
                    return;


                if (pouFarinehType != null && !pouFarinehType.Node.Text.Equals(value))
                {
                    pouFarinehType.TreeView.ExternalRenameTreeNode(pouFarinehType.Node, value, true);
                    name = value;
                }
                Name = value; //what's for??? must be after ExternalRenameTreeNode because make error of Reserve word
                if (Body is BodyST && Body.EditorBase is ITextualEditor textualEditor)
                {
                    textualEditor.RefreshEditorText();
                }
                if (this.Name.ToUpper().StartsWith("UI"))
                    isTBEnum = IsTBEnum.IsUI_TB;

            }
        }

        [Browsable(false)]
        [TypeConverter(typeof(ExpandableObjectConverter))]
        public override Body Body
        {
            get { return body; }
            set
            {
                body = value;
                if (body != null)
                {
                    
                        variableManager.AddManualParameters(false, this);
                        VariableManager.UpdateFixedVariables();
                    
                }
            }
        }

        private string getDisplayName()
        {
            string res = Name;
            if (res.Length >= DataType.BRAND_NAME.Length && res.Substring(0, 9) == DataType.BRAND_NAME)
            {
                res = res.Remove(0, DataType.BRAND_NAME.Length);
            }
            while (res.StartsWith("_"))
            {
                res = res.Substring(1, res.Length - 1);
            }
            return res;
        }

        [Browsable(false)]
        public int HMIVariableCount
        {
            get { return VariableManager.FlatVariables.HMIVariables.Count; }
        }

        [Browsable(false)]
        public string HMIVariableNamesStr
        {
            get
            {
                var res = "";
                foreach (var s in HMIVariableNames)
                {
                    res += string.IsNullOrEmpty(res) ? s : ", " + s;
                }
                return res;
            }
        }

        [Browsable(false)]
        public List<string> HMIVariableNames
        {
            get { return VariableManager.FlatVariables.HMIVariables.Names; }
        }

        [Browsable(false)]
        public List<string> HMIVariableRelativeIndexes
        {
            get { return VariableManager.FlatVariables.HMIVariables.RelativeIndexes; }
        }

        private int profileNo;

        public int ProfileNo
        {
            get { return profileNo; }
        }

        [Browsable(false)]
        public bool HasExternalParameter
        {
            get
            {
                return VariableManager != null && VariableManager.ExternalVars.Count > 0;
            }
        }

        private string GetPouNameAndRenameFileIfNeeded()
        {
            string pureName =PouFarinehType.Node.Text.Split('.')[0];
            try
            {

                var doc = MainManager.GetXmlDocumentWithCheckOptimization(this.PouFileName);
                if (doc.DocumentElement != null && doc.DocumentElement.Attributes.GetNamedItem("name") != null)
                {
                    pureName = doc.DocumentElement.Attributes.GetNamedItem("name").Value;
                }
                else if (doc.DocumentElement != null && doc.DocumentElement.Attributes.GetNamedItem("Name") != null)
                {
                    pureName = doc.DocumentElement.Attributes.GetNamedItem("Name").Value;
                }
                var fileName = Path.GetFileNameWithoutExtension(this.PouFileName);
                if (fileName != pureName)
                {
                    var newFileAddress = Path.Combine(Path.GetDirectoryName(this.PouFileName),
                                                      pureName + Path.GetExtension(this.PouFileName));
                    File.Move(this.PouFileName, newFileAddress);
                    this.PouFileName = newFileAddress;
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return pureName;
        }
        private readonly static Dictionary<Guid, DeviceFarinehType> _deviceFarinehTypesPerGuid = new Dictionary<Guid, DeviceFarinehType>();
        private readonly static Dictionary<Guid, List<string>> _deployedBlocksTagsPerGuid = new Dictionary<Guid, List<string>>();
        private readonly static Dictionary<Guid, List<string>> _deployedBlocksManIdDevIdPerGuid = new Dictionary<Guid, List<string>>();

        public static Dictionary<Guid, DeviceFarinehType> DeviceFarinehTypesPerGuid { get { return _deviceFarinehTypesPerGuid; } }
        public static Dictionary<Guid, List<string>> DeployedBlocksTagsPerGuid { get { return _deployedBlocksTagsPerGuid; } }
        public static Dictionary<Guid, List<string>> DeployedBlocksManIdDevIdPerGuid { get { return _deployedBlocksManIdDevIdPerGuid; } }

    

        private bool isExternalSource = false;
        [Browsable(false)]
        public bool IsExternalSource
        {
            get { return isExternalSource; }

            set {
                isExternalSource = value;
                UpdateIcon();

            }
        }
        [Logical]
        public bool IsTB
        {
            get
            {
                bool res = false;
                if (IsTBEnum == global::IsTBEnum.NotAssigned)
                {
                    res = this.Name.ToLower().Contains("tb") ||
                        this.Name.ToLower().Contains("trancducer");
                    return res;
                }
                else
                {
                    res= IsTBEnum == global::IsTBEnum.IsTB || IsTBEnum == global::IsTBEnum.IsUI_TB;
                }
                return res;
            }
        }
        private IsTBEnum isTBEnum = IsTBEnum.NotAssigned;

        [Browsable(false)]
        public IsTBEnum IsTBEnum
        {
            get
            {
                return isTBEnum;
            }
            set
            {
                isTBEnum = value;
        }
        }
       
        private void UpdateIcon()
        {
            if (this.PouFarinehType != null)
            {
                var imIndex = this.PouFarinehType.Node.ImageIndex;

                if (IsExternalSource)
                {
                    if (IsExternalFFBBase)
                        this.PouFarinehType.Node.ImageIndex = 90;
                    else
                    this.PouFarinehType.Node.ImageIndex = 89;
                }
                 else this.PouFarinehType.Node.ImageIndex = 15;

            }
        }

        [Browsable(true)]
        [DisplayName("IsExternalSource")]
        public bool IsExternalSourceForPropertyGrid
        {
            get
            { return IsExternalSource; }
            set
            {
                IsExternalSource = value;
                UndoRedoCommandManager.Instance.ForceSave(Body);
                UpdateIcon();
            }
        }
        private bool isExternalFFBBase= false;
        [Browsable(false)]
        public bool IsExternalFFBBase
        {
            get {
                if (!IsExternalSource)
                    return false;
                return isExternalFFBBase; }

            set
            {
                isExternalFFBBase = value;

            }
        }
        
        [Browsable(false)]
        public bool IsStructIO
        {
            get;
            set;
        }

        
        [Browsable(true)]
        [DynamicBrowsable("IsEmbedFlexible")]
        [DisplayName("IsStructIO")]
        public bool IsStructIOForPropertyGrid
        {
            get
            { return IsStructIO; }
            set
            {
                IsStructIO = value;
                UndoRedoCommandManager.Instance.ForceSave(Body);
                //if (this.PouFarinehType != null)
                //{
                //    var imIndex = this.PouFarinehType.Node.ImageIndex;

                //    if (value)
                //    {
                //        this.PouFarinehType.Node.ImageIndex = 89;
                //    }
                //    else
                //        this.PouFarinehType.Node.ImageIndex = 15;

                //}
            }
        }

        [Browsable(true)]
        [DisplayName("IsExternalFFBBase")]
        public bool IsExternalFFBBaseForPropertyGrid
        {
            get
            { return IsExternalFFBBase; }
            set
            {
                IsExternalFFBBase = value;
                UndoRedoCommandManager.Instance.ForceSave(Body);
                if (this.PouFarinehType != null)
                {
                    var imIndex = this.PouFarinehType.Node.ImageIndex;

                    if (value)
                    {
                        this.PouFarinehType.Node.ImageIndex = 89;
                    }
                    else
                        this.PouFarinehType.Node.ImageIndex = 15;

                }
            }
        }
        private bool hasRecentlyChanged = false;
        public bool HasRecentlyChanged
        {
            get
            {
                return hasRecentlyChanged;
            }
            set
            {
                hasRecentlyChanged = value;
            }
        }
        

        [Browsable(true)]
        [Versioning.Logical]
        public string pouClassCodeName;
        public string POUClassCodeName
        {
            get
            { if (string.IsNullOrEmpty(pouClassCodeName))
                    pouClassCodeName = Name;
                return pouClassCodeName;
            }
            set
            {
                pouClassCodeName = value;
            }
        }


        private string password = "";

        public bool PasswordEnabled
        {
            get
            {
                return !string.IsNullOrEmpty(password);
            }
        }
        [Browsable(false)]
        public string Password
        {
            get
            {
                return password;
            }
            set
            {
                password = value;
            }
        }

        public bool Locked
        {
            get
            {
                var res = PasswordEnabled && !PasswordUnlocked;
                return res;
            }

        }
        [Browsable(false)]
        public bool PasswordUnlocked { get; set; }

        public bool IsFelxible
        {
            get
            {
                return Body != null;
            }
        }

      


        #endregion

        #region Events

        [Browsable(false)]
        public event TNotifyEvent OnChange;//

        //public event InsertError AfterOccursError;
        //public event RemoveError AfterRemoveError;
        public event OccurError OccurError;

        #endregion

        #region Methods

        [Browsable(false)]
        public Variable ENI
        {
            get { return (Variable)variableManager.ENI; }
        }

        [Browsable(false)]
        public Variable ENO
        {
            get { return (Variable)variableManager.ENO; }
        }

        private int NonEIInputCount
        {
            get
            {
                if (variableManager.FindVariable("ENI") == null)
                    return VariableManager.InputCount;
                return VariableManager.InputCount > 0 ? VariableManager.InputCount - 1 : 0;
            }
        }

        internal bool Deployed
        {
            get
            {
                return               
                    false;
            }
        }

        private int VariableInputCount
        {
            get
            {
                //int nonVariableInputCount = 0;
                //foreach (VariableBase v in InputPins)
                //    if (v.Name == null || v.Name.Length < 3 || v.Name.Substring(0, 2).ToUpper() != "IN")
                //        nonVariableInputCount++;
                //return VariableManager.Multiplicity - nonVariableInputCount;
                foreach (VariableBase v in VariableManager.InputVars)
                    if (v is Variable)
                    {
                        var var = v as Variable;
                        if (var.IsMultipleVar)
                            return var.Multiplicity;
                    }
                return 0;
            }
        }

        [Browsable(false)]
        public override string VersionVarName
        {
            get { return UIdString; }
        }

        private void UpdateBlockPouType()
        {
            try
            {
                if (DDItemID >= 2000 && DDItemID <= 3000)
                    BlockPouType = BlockPouTypeEnum.FlexibeFunctionBlock;

                else
                {
                    if (DDItemID >= 5000 && DDItemID <= 6000)
                        BlockPouType = BlockPouTypeEnum.Standard1131Pou;

                    else
                        BlockPouType = BlockPouTypeEnum.StandardFFPou;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void UpdateFunctionSpecificPins()
        {
            VariableManager.UpdateFunctionSpecificPins();
        }

        private static string decryptStringFromBytes_AES(byte[] cipherText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("Key");

            // TDeclare the streams used
            // to decrypt to an in memory
            // array of bytes.
            MemoryStream msDecrypt = null;
            CryptoStream csDecrypt = null;
            StreamReader srDecrypt = null;

            // Declare the RijndaelManaged object
            // used to decrypt the data.
            RijndaelManaged aesAlg = null;

            // Declare the string used to hold
            // the decrypted text.
            string plaintext;

            try
            {
                // Create a RijndaelManaged object
                // with the specified key and IV.
                aesAlg = new RijndaelManaged { Key = Key, IV = IV };

                // Create a decrytor to perform the stream transform.
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for decryption.
                msDecrypt = new MemoryStream(cipherText);
                csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read);
                srDecrypt = new StreamReader(csDecrypt);

                // Read the decrypted bytes from the decrypting stream
                // and place them in a string.
                plaintext = srDecrypt.ReadToEnd();
            }
            finally
            {
                // Clean things up.

                // Close the streams.
                if (srDecrypt != null)
                    srDecrypt.Close();
                if (csDecrypt != null)
                    csDecrypt.Close();
                if (msDecrypt != null)
                    msDecrypt.Close();

                // Clear the RijndaelManaged object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            return plaintext;
        }

        internal void AddTransitionImplicitLocalVars()
        {
            foreach (Transition transition in Transitions)
            {
                if (variableManager.LocalVars.FindVariable(transition.Name) != null)
                {
                    continue;
                }
                variableManager.LocalVars.AddVariable(transition.Name, ElementaryTypesEnum.BOOL.ToString());
            }
        }

        [Browsable(false)]
        public virtual List<Body> SubBodies
        {
            get
            {
                var res = new List<Body>();
                if (Body != null)
                    res.Add(Body);
                foreach (SFCAction action in Actions)
                {
                    if (res.IndexOf(action.Body) < 0)
                    {
                        res.Add(action.Body);
                    }
                }
                foreach (Transition transition in Transitions)
                {
                    if (res.IndexOf(transition.Body) < 0)
                    {
                        res.Add(transition.Body);
                    }
                }
                return res;
            }
        }

        public void LoadFrom(XmlNode parent,PouFarinehType pPouFarinehType = null,DeviceFarinehType relatedDevice= null)
        {
            try
            {
                PouFarinehType = pPouFarinehType;
                // MainManager.WriteInfo("PouLoading "+this.Name+"....",false,false);
                var nameAtt = parent.Attributes.GetNamedItem("name");
                if (nameAtt == null)
                    nameAtt = parent.Attributes.GetNamedItem("Name");
                Name = nameAtt.Value.Trim();
                
                var passwordAtt = parent.Attributes.GetNamedItem("Password");
                if (passwordAtt != null)
                    Password = passwordAtt.Value;
                  
                var cycleTimeNode = parent.Attributes.GetNamedItem("CycleTime");
                //if (cycleTimeNode != null)
                //{
                //    var value = cycleTimeNode.Value;
                //    if (PouFarinehType is ControlStrategy)
                //        ((ControlStrategy) PouFarinehType).DeviceCycleReputationCount = devi uint.Parse(value);
                //}
                var cycleReptTimeNode = parent.Attributes.GetNamedItem("DeviceCycleReputationCount");
                if (cycleReptTimeNode != null)
                {
                    var value = cycleReptTimeNode.Value;
                   
                }
                if (parent.Attributes.GetNamedItem("fullDisplayName") != null)
                    FullDisplayName = parent.Attributes.GetNamedItem("fullDisplayName").Value;

               
                var isExternalSourceAttr = parent.Attributes.GetNamedItem("IsExternalSource");
                if (isExternalSourceAttr != null)
                {
                    try
                    {
                        var val = isExternalSourceAttr.Value.ToString().ToUpper() == "TRUE";
                        IsExternalSource = val;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else
                    IsExternalSource = false;


                var isExternalFFBBaseAttr = parent.Attributes.GetNamedItem("IsExternalFFBBase");
                if (IsExternalSource&& isExternalFFBBaseAttr != null)
                {
                    try
                    {
                        var val = isExternalFFBBaseAttr.Value.ToString().ToUpper() == "TRUE";
                        IsExternalFFBBase = val;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else
                    IsExternalFFBBase = false;


                var isTBEnumAttr = parent.Attributes.GetNamedItem("isTBEnum");
                if (isTBEnumAttr != null)
                {
                    try
                    {
                        var val = (IsTBEnum)(System.Enum.Parse(typeof(IsTBEnum) ,isTBEnumAttr.Value.ToString()));
                        IsTBEnum = val ;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else
                    IsTBEnum = IsTBEnum.NotAssigned;

                var PouKEiLReservedFileNameAttr = parent.Attributes.GetNamedItem("PouKEiLReservedFileName");
                if (PouKEiLReservedFileNameAttr != null)
                {
                    try
                    {
                        PouEmbedReservedFileName = PouKEiLReservedFileNameAttr.Value.ToString();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                
                var isIECLibraryAttr = parent.Attributes.GetNamedItem("IsIECLibrary");
                if (isIECLibraryAttr != null)
                {
                    try
                    {
                        var val = isIECLibraryAttr.Value.ToString().ToUpper() == "TRUE";
                        IsIECLibrary = val;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else
                    IsIECLibrary = false;

               Name = nameAtt.Value.Trim();
                if (string.IsNullOrEmpty(PouFileName))
                    PouFileName = Name;
                try
                {
                    if (parent.Attributes.GetNamedItem("DDItemId") != null)
                        DDItemID = Convert.ToUInt32(parent.Attributes.GetNamedItem("DDItemId").Value);
                    else if (parent.Attributes.GetNamedItem("DDItemID") != null)
                    {
                        var DDItemStr = parent.Attributes.GetNamedItem("DDItemID").Value;
                        if (DDItemStr.StartsWith("0x") || DDItemStr.StartsWith("0X"))
                        {
                            DDItemStr = DDItemStr.Remove(0, 2);
                            DDItemID = UInt32.Parse(DDItemStr, NumberStyles.HexNumber);
                        }
                        else
                            DDItemID = Convert.ToUInt32(DDItemStr);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                string blockPouTypeString = null;
                if (parent.Attributes.GetNamedItem("BlockPouType") != null)
                {
                    blockPouTypeString = parent.Attributes.GetNamedItem("BlockPouType").Value.Trim();
                }
                var loadableDeviceManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                if (relatedDevice != null)
                    loadableDeviceManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                if (!MainManager.LoadingByNewThread && blockPouTypeString == BlockPouTypeEnum.FlexibeFunctionBlock.ToString())
                {
                    BlockDepository.Instance.FunctionBlockDepository.AddFB(this,
                                                                           loadableDeviceManIdDevId);
                }
               
                string poutype = PouType.FunctionBlock.ToString();
                var pouTypeStrAtt = parent.Attributes.GetNamedItem("pouType");
                if (pouTypeStrAtt != null)
                {
                    poutype = pouTypeStrAtt.Value;                    
                }

                if (parent.Attributes.GetNamedItem("category") != null)
                {
                    category = parent.Attributes.GetNamedItem("category").Value;
                }
                if (parent.Attributes.GetNamedItem("uid") == null)
                {
                    if (body != null)
                        body.UpdateVersion();
                }
                else
                {
                    UId = parent.Attributes.GetNamedItem("uid").Value;
                }

                
                var structIOAttr = parent.Attributes.GetNamedItem("isStructIO");
                if (structIOAttr != null)
                {                    
                    this.IsStructIO = bool.Parse(structIOAttr.Value);
                }

                var pouClassCodeNameAttr = parent.Attributes.GetNamedItem("pouClassCodeName");
                if (pouClassCodeNameAttr != null)
                {
                    this.POUClassCodeName = pouClassCodeNameAttr.Value;
                }


                // blockStandardType = blockStandard;
                PouType = (PouType)System.Enum.Parse(typeof(PouType), poutype);
                VarCollection PouVMFBInstances = null;
                VarCollection bodyVMFBInstances = null;
                VariableManager.Clear();
                foreach (XmlNode node in parent.ChildNodes)
                {
                    try
                    {
                        switch (node.Name.ToLower())
                        {
                            case "category":
                            case "interface":
                                VariableManager = CreateVariableManager(this);
                                try
                                {
                                    VariableManager.LoadFrom(node);
                                    VariableManager.RemoveManualParameters();
                                    PouVMFBInstances = VariableManager.FBInstances.Clone(null);
                                    if (bodyVMFBInstances != null)
                                    {
                                        bodyVMFBInstances.CopyTo(VariableManager.FBInstances, VariableManager);
                                        VariableManager.FBInstances.ImportValues(PouVMFBInstances);
                                    }
                                    else
                                    {
                            //            bodyVMFBInstances = variableManager.FBInstances.Clone(null);
                                        VariableManager.FBInstances.Clear();
                                    }
                                }
                                catch (Exception e)
                                {
                                    MainManager.WriteError(e);
                                    return;
                                }
                                break;

                            case "actions":
                                foreach (XmlNode childNode in node.ChildNodes)
                                {
                                    var action = new SFCAction(childNode, this);
                                    Actions.Add(action);
                                    //      Variable var = new Variable(action.VariableManager.ImplicitLocalVars, action.Name,"__Action");
                                }
                                break;

                            case "transitions":
                                foreach (XmlNode childNode in node.ChildNodes)
                                {
                                    var transition = new Transition(childNode, VariableManager);
                                    Transitions.Add(transition);
                                    //  Variable var = new Variable(transition.VariableManager.ImplicitLocalVars, transition.Name, "BOOL");
                                }
                                break;

                            case "body":
                            case "parentbody":
                                if (variableManager != null)
                                    variableManager.DisableOnChangeHandler();
                                var implicitVars = VariableManager.ImplicitLocalVars.Clone(variableManager);
                                Body = Body.CreateBody(this, node, VariableManager, this);
                                foreach (Variable v in implicitVars)
                                    if (VariableManager.ImplicitLocalVars.FindVariable(v.Name) == null)
                                        VariableManager.ImplicitLocalVars.Add(v);
                                var lastSuccessfulCheckVersionNode = node.Attributes.GetNamedItem("LastSuccessfulCheckVersion");
                                if(lastSuccessfulCheckVersionNode != null)
                                    Body.LastSuccessfulCheckVersion = new FullVersion(lastSuccessfulCheckVersionNode.Value);
                                var fv = Body.LoadVersion(node);
                                Body.SetLoadedVersion(fv);
                                if (Body is BodySFC)
                                {
                                    AddTransitionImplicitLocalVars();
                                }
                                // ParentBody.OccurError += new OccurError(MainManager.CurrentProject.Pou_AfterOccursError);
                                if (PouVMFBInstances != null)
                                {
                                    VariableManager.FBInstances.ImportValues(PouVMFBInstances, false);
                                }
                                else
                                    bodyVMFBInstances = variableManager.FBInstances.Clone(null);
                                break;

                            case "documentation":
                                Documentation = new Documentation(node.InnerText);
                                break;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                //if (Body is BodyFFD)
                //{
                //    if (pouFarinehType is ControlStrategy && parent.Attributes.GetNamedItem("CycleTime") != null)
                //    {
                //        ((ControlStrategy) pouFarinehType).CycleTime =
                //            uint.Parse(parent.Attributes.GetNamedItem("CycleTime").Value.Trim());
                //    }
                //}
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            //KE90821            UpdateStructDTCache();
        }

        public static List<string> GetDependentPous(XmlNode pouNode)
        {
            var res = new List<string>();
            try
            {
                foreach (XmlNode node in pouNode.ChildNodes)
                {
                    var nodeDepPous = new List<string>();
                    try
                    {
                        switch (node.Name.ToLower())
                        {

                            case "actions":
                                //TODO: Complete
                                //foreach (XmlNode childNode in node.ChildNodes)
                                //{
                                //    var action = new SFCAction(childNode, this);
                                //    Actions.Add(action);
                                //    //      Variable var = new Variable(action.VariableManager.ImplicitLocalVars, action.Name,"__Action");
                                //}
                                break;

                            case "transitions":
                                //TODO: Complete
                                //foreach (XmlNode childNode in node.ChildNodes)
                                //  {
                                //      var transition = new Transition(childNode, VariableManager);
                                //      Transitions.Add(transition);
                                //      //  Variable var = new Variable(transition.VariableManager.ImplicitLocalVars, transition.Name, "BOOL");
                                //  }
                                break;

                            case "body":
                            case "parentbody":
                                nodeDepPous = Body.GetBodyDependentPous(node);
                                break;

                        }
                        foreach (string depPou in nodeDepPous)
                        {
                            if (res.IndexOf(depPou) < 0)
                                res.Add(depPou);
                        }

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        internal void StoreTo(bool SaveEncrypted = true, string destFilePath ="")
        {
#if EncryptPOUs
      isEncrypted = SaveEncrypted;
#endif
            StoreTo(ActionSaveMode.Insert,SaveEncrypted,destFilePath);
        }

        internal void StoreTo(ActionSaveMode mode,bool SaveEncrypted = true, string destFilePath = "")
        {
#if EncryptPOUs
     isEncrypted = SaveEncrypted;
#endif

            if (Body != null && Body.EditorBase != null && Body.EditorBase.UndoManager != null &&
                !Body.EditorBase.UndoManager.IsEmpty())
                HasRecentlyChanged = true;
            StoreTo(MainManager.CurrentProject.PCEPath, mode,SaveEncrypted,destFilePath);
        }

        public bool StoreTo(string fullPath, ActionSaveMode mode,bool SaveEncrypted = false, string destFilePath = "")
        {
#if EncryptPOUs
     isEncrypted = SaveEncrypted;
#endif
            try
            {
                var tempFileName = PouFileName;
                if (!string.IsNullOrEmpty(destFilePath))
                    tempFileName = destFilePath;
                if (string.IsNullOrEmpty(tempFileName))
                    tempFileName = Name;
                var pouFileNameTokens = tempFileName.Split('\\');
                var lastToken = pouFileNameTokens[pouFileNameTokens.Length - 1];
                var fullPathWithFileName = fullPath + "\\" + lastToken;
                StoreToWithAbsolutePath(fullPathWithFileName);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            return true;
        }

        public void RenamePou(string fullPath)
        {
            try
            {
                if (string.IsNullOrEmpty(PouFileName))
                {
                    PouFileName = Name;
                    StoreTo(fullPath, ActionSaveMode.Insert);
                    return;
                }
                var pouFileNameTokens = PouFileName.Split('\\');
                var lastToken = pouFileNameTokens[pouFileNameTokens.Length - 1];
                var fullPathWithFileName = fullPath + "\\" + lastToken + ".pou";
                var newFilePath = fullPath + "\\" + Name + ".pou";
                PouFileName = Name;
                if (!fullPathWithFileName.Equals(newFilePath) && File.Exists(fullPathWithFileName) &&
                    !File.Exists(newFilePath))
                {
                    File.Copy(fullPathWithFileName, newFilePath);
                    File.Delete(fullPathWithFileName);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.UpdatePathsInActionQueue(
                        fullPathWithFileName, newFilePath);
                }
                else //case: renaming a newly created unsaved pou
                {
                    StoreTo(fullPath, ActionSaveMode.Insert);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.UpdatePathsInActionQueue(
                        fullPathWithFileName, newFilePath);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public bool StoreToWithAbsolutePath(string fullPathWithFileName)
        {
            try
            {
                if (UndoManager != null && (UndoManager.ContainsActionOfType(ActionType.variableAction) || UndoManager.ContainsActionOfType(ActionType.variableAction)))
                    UpdateStructDTCache();
                string fullPath = fullPathWithFileName.Substring(0, fullPathWithFileName.LastIndexOf("\\"));
                UpdateRelativeIndexes();
                var pouDoc = GetXml();
                if (variableManager != null)
                    variableManager.RefreshVersionVariables();

                if (!string.IsNullOrEmpty(category))
                {
                    try
                    {
                        var pouFullFileName = fullPathWithFileName;
                        if (File.Exists(pouFileName))
                            File.SetAttributes(pouFullFileName, FileAttributes.Normal);
                        if (!pouFullFileName.EndsWith(".pou"))
                            pouFullFileName += ".pou";

                        #region Check Compression State and save
                        bool optimizeProjectFiles = false;
                        try
                        {
                            var projectNode = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project.Instance;
                            if (projectNode != null)
                                optimizeProjectFiles = projectNode.OptimizeProjectFiles;
                            else
                            {
                                optimizeProjectFiles = PreferenceAppSettings.OptimizeProjectFiles;
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                            optimizeProjectFiles = false;
                        }

                        if (optimizeProjectFiles)
                            CompressionHelper.CompressXmlDocument(pouFullFileName, pouDoc);
                        else
                        {
                            if (File.Exists(pouFullFileName))
                            {
                                try
                                {
                                    File.SetAttributes(pouFullFileName, FileAttributes.Normal);
                                }
                                catch(Exception e)
                                {
                                    MainManager.WriteError(e);
                                }

                            }
                            pouDoc.Save(pouFullFileName);
                        }
                        #endregion
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                        return false;
                    }
                    if (isEncrypted)
                    {
                        storeEncrypted(fullPath);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            return true;
        }

        internal void UpdateRelativeIndexes()
        {
            if (!UserDefined)
                return;
            if (!NeedUpdateRelativeIndexesOnBuild && MainManager.BuildInProgress)
                return;
            //var txt = string.Format("Enter UpdateRelativeIndexes of '{0}' UserFefined is :{1}", this.Name, UserDefined);
            //txt += Environment.NewLine + MainManager.GetStackTrace();
            //MainManager.WriteInfo(txt);            
             NeedUpdateRelativeIndexesOnBuild = false;
            //MainManager.WriteInfo(string.Format("Leave UpdateRelativeIndexes of '{0}' UserFefined is :{1}", this.Name, UserDefined));            
        }



       

        public XmlDocument GetXml()
        {
            try
            {
                var pouDoc = new XmlDocument();
                pouDoc.RemoveAll();
                var pouNode = pouDoc.CreateElement("pou");
                pouDoc.AppendChild(pouNode);

                // Saving Pou Attributes
                var pouFileNameTokens = PouFileName.Split('\\');
                var lastToken = pouFileNameTokens[pouFileNameTokens.Length - 1];

                XmlHandler.AddAttribute(pouDoc, pouNode, "name", lastToken);
                XmlHandler.AddAttribute(pouDoc, pouNode, "fullDisplayName", FullDisplayName);
                XmlHandler.AddAttribute(pouDoc, pouNode, "pouType", PouType.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "uid", UId);
                XmlHandler.AddAttribute(pouDoc, pouNode, "IsIECLibrary", IsIECLibrary.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "IsExternalSource", IsExternalSource.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "IsExternalFFBBase", IsExternalFFBBase.ToString());

                XmlHandler.AddAttribute(pouDoc, pouNode, "isTBEnum", IsTBEnum.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "PouKEiLReservedFileName", PouEmbedReservedFileName.ToString());

                XmlHandler.AddAttribute(pouDoc, pouNode, "isStructIO", IsStructIO.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "pouClassCodeName", POUClassCodeName.ToString());
                XmlHandler.AddAttribute(pouDoc, pouNode, "Password", Password.ToString());
                
                if (!string.IsNullOrEmpty(category))
                {
                    XmlHandler.AddAttribute(pouDoc, pouNode, "category", category);
                    XmlHandler.AddAttribute(pouDoc, pouNode, "BlockPouType", BlockPouType.ToString());
                    XmlHandler.AddAttribute(pouDoc, pouNode, "DDItemId", DDItemID.ToString());

                    if (Body is BodyFFD)
                    {
                        XmlHandler.AddAttribute(pouDoc, pouNode, "DeviceCycleReputationCount",
                                                "");
                    }
                    // Saving Interface (VariableManager) to Pou
                    if (VariableManager != null)
                    {
                        VariableManager.StoreTo(pouDoc, pouNode, false);
                    }
                    // Saving Actions to Pou
                    if (Actions != null)
                    {
                        var actionsNode = pouDoc.CreateElement("actions");
                        foreach (SFCAction action in Actions)
                        {
                            action.StoreTo(pouDoc, actionsNode);
                        }
                        pouNode.AppendChild(actionsNode);
                    }
                    // Saving Transitions to Pou
                    if (Transitions != null)
                    {
                        XmlElement transitionsNode = pouDoc.CreateElement("transitions");
                        foreach (Transition transition in Transitions)
                        {
                            try
                            {
                                transition.StoreTo(pouDoc, transitionsNode);
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                        pouNode.AppendChild(transitionsNode);
                    }
                    // Saving Body to Pou
                    if (Body != null)
                    {
                        Body.StoreTo(pouDoc, pouNode);
                    }
                    // Saving Documentation to Pou
                    if (Documentation != null)
                    {
                        Documentation.StoreTo(pouDoc, pouNode);
                    }
                    return pouDoc;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public PouBase Clone(string newPouName)
        {
            StoreTo(".", ActionSaveMode.Insert);
            PouBase pouBase = null;
            try
            {
                pouBase = LoadPouFrom(Name, ".\\" + Name + ".pou", pouFarinehType);
                pouBase.PouFarinehType = PouFarinehType;
                File.Delete(".\\" + Name + ".pou");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return pouBase;
        }

        public void storeEncrypted(string fullPath)
        {
            // It will make a file, containing :
            // 1)Key : 32 bytes
            // 2)IV ( Initialization Vector ): 16 bytes
            // The encrypted .pou file
            try
            {
                string original = File.ReadAllText(fullPath + "\\" + name + ".pou");

                var RM = new RijndaelManaged(); // a key and IV is created.

                byte[] encrypted = encryptStringToBytes_AES(original, RM.Key, RM.IV);
                var toBeWritten = new byte[encrypted.Length + RM.Key.Length + RM.IV.Length];

                for (int i = 0; i < RM.Key.Length; i++)
                    toBeWritten[i] = RM.Key[i];
                int KeySize = RM.Key.Length;
                for (int i = 0; i < RM.IV.Length; i++)
                    toBeWritten[i + KeySize] = RM.IV[i];

                KeySize += RM.IV.Length;
                for (int i = 0; i < encrypted.Length; i++)
                    toBeWritten[i + KeySize] = encrypted[i];

                var pouFilePath = fullPath + "\\" + name + ".pou";
                if (File.Exists(pouFileName))
                    File.SetAttributes(pouFilePath, FileAttributes.Normal);

                File.WriteAllBytes(pouFilePath, toBeWritten);

               
            }
            catch (Exception e)
            {
                DialogManager.ShowError("Error: {0}", e.Message);
            }
        }

        private static byte[] encryptStringToBytes_AES(string plainText, byte[] Key, byte[] IV)
        {
            // Check arguments.
            if (string.IsNullOrEmpty(plainText))
                throw new ArgumentNullException("plainText");
            if (Key == null || Key.Length <= 0)
                throw new ArgumentNullException("Key");
            if (IV == null || IV.Length <= 0)
                throw new ArgumentNullException("Key");

            // Declare the streams used
            // to encrypt to an in memory
            // array of bytes.
            MemoryStream msEncrypt = null;
            CryptoStream csEncrypt = null;
            StreamWriter swEncrypt = null;

            // Declare the RijndaelManaged object
            // used to encrypt the data.
            RijndaelManaged aesAlg = null;

            // Declare the bytes used to hold the
            // encrypted data.

            try
            {
                // Create a RijndaelManaged object
                // with the specified key and IV.
                aesAlg = new RijndaelManaged { Key = Key, IV = IV };

                // Create a decrytor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

                // Create the streams used for encryption.
                msEncrypt = new MemoryStream();
                csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write);
                swEncrypt = new StreamWriter(csEncrypt);

                //Write all data to the stream.
                swEncrypt.Write(plainText);
            }
            finally
            {
                // Clean things up.

                // Close the streams.
                if (swEncrypt != null)
                    swEncrypt.Close();
                if (csEncrypt != null)
                    csEncrypt.Close();
                if (msEncrypt != null)
                    msEncrypt.Close();

                // Clear the RijndaelManaged object.
                if (aesAlg != null)
                    aesAlg.Clear();
            }

            // Return the encrypted bytes from the memory stream.
            return msEncrypt.ToArray();
        }

        public VariableBase getOutputPin(int Index)
        {
            return OutputPins[Index];
        }

        public string getOutputPinType(int Index)
        {
            if (Index < 0 || Index > OutputPins.Count - 1)
                return null;
            return OutputPins[Index].TypeName;
        }

        public string getOutputPinName(int Index)
        {
            return OutputPins[Index].TypeName;
        }

        private DataType structDTCache = null;
        private PouFunctionBlockType pouFunctionBlockType = DataTypes.PouFunctionBlockType.FunctionBlock;

        public string FBID
        {
            get
            {
                try
                {
                    if (string.IsNullOrEmpty(ManIdDevIdCache) || ManIdDevIdCache.Length < 6)
                        return "";
                    string manId = ManIdDevIdCache.Substring(0, 6);
                    string deviceId = ManIdDevIdCache.Substring(6);
                    return manId.ToUpper() + "." + deviceId.ToUpper() + "." + DDItemID;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return "";
            }
        }

        private DataType getStructDT()
        {
            if (structDTCache == null ||
                (UndoManager != null &&
                 (UndoManager.ContainsActionOfType(ActionType.logicalAction) ||
                  UndoManager.ContainsActionOfType(ActionType.forceSaveAction) ||
                  UndoManager.ContainsActionOfType(ActionType.variableAction))))
                UpdateStructDTCache();
            return structDTCache;
        }

        [Browsable(false)]
        public bool LogicallyModified
        {
            get
            {
                try
                {
                    if (Body == null || Body.EditorBase == null)
                        return false;
                    return Body.EditorBase.UndoManager.ContainsActionOfType(ActionType.logicalAction) ||
                           Body.EditorBase.UndoManager.ContainsActionOfType(ActionType.variableAction) ||
                           Body.EditorBase.UndoManager.ContainsActionOfType(ActionType.forceSaveAction);
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return false;
            }
        }
        [Browsable(false)]
        public bool LogicallyModifiedAndCurrentlySaved
        {
            get;
            set;
        }
        internal void UpdateStructDTCache()
        {
            try
            {
                //if (this is PouFF)
                //    return;//KE 900921
                var structBaseType = new Struct();

                foreach (VariableBase variableBase in variableManager.LinearVariables)
                {

                    var varType = variableBase.TypeName;
                    var field = variableBase.Clone(structBaseType.Fields);
                    // new VariableFF(structBaseType.Fields, variableBase.Name, variableBase.TypeName)
                    //                     {TypeName = variableBase.TypeName};
                    structBaseType.Fields.Add(field);
                }
                structDT.BaseType = structBaseType;
                structDT.Name = Name;
                structDTCache = structDT;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void setOutputCount(int Value)
        {
            //OutputPins.Clear();
            //for (int Index = 1; Index <= Value; Index++)
            //{
            //    Variable v = new VariableFF(VariableManager.OutputVars);
            //    VariableManager.OutputVars.Add(v);
            //}
            if (Value == VariableManager.OutputCount)
                return;
            if (Value > VariableManager.OutputCount)
                for (int i = VariableManager.OutputCount + 1; i <= Value; i++)
                {
                    if (VariableManager.OutputCount > 0)
                    {
                        Variable v =
                            new VariableFF(VariableManager.OutputVars, "OUT" + i,
                                           VariableManager.OutputVars[0].TypeName);
                        VariableManager.OutputVars.Add(v);
                    }
                    else
                    {
                        VariableBase v = VariableManager.CreateVariable(VariableManager.OutputVars);
                        VariableManager.OutputVars.Add(v);
                    }
                }
            else
                for (int i = VariableManager.OutputVars.Count; i <= Value + 1; i--)
                {
                    VariableManager.OutputVars.RemoveAt(i - 1);
                }

            SetUnNamedParameters();
        }

        public void setOutputType(string Value)
        {
            if (pouType == PouType.Function)
                OutputPin.TypeName = Value;
        }

        public int OutputIndexByName(string s)
        {
            return OutputPins.IndexOf(s);
        }

        protected virtual void SetName(string Value)
        {
            //base.SetName(Value);
            if (pouType == PouType.Function)
                if (string.IsNullOrEmpty(OutputPin.Name))
                    OutputPin.Name = Value;
        }

        internal void SetInputCount(int Value)
        {
            if (Value == VariableInputCount)
                return;

            if (variableManager.InputVars.MultiVar != null)
            {
                variableManager.InputVars.UpdateMultipleVarInstaneCount(Value);
                return;
            }
            if (Value > VariableInputCount)
                for (int i = VariableInputCount + 1; i <= Value; i++)
                {
                    //                    if (VariableInput)
                    string VarName = variableManager.InputVars.PureMultiVarName + (i /*+ 1*/);
                    if (VariableInputCount > 0)
                    {
                        Variable v =
                            new VariableFF(VariableManager.InputVars, VarName /*eni*/,
                                           VariableManager.NonEIInputPins[0].TypeName);
                        VariableManager.InputVars.Add(v);
                    }
                    else if (VariableManager.FindVariable(VarName) == null)
                    {
                        VariableBase v = VariableManager.CreateVariable(VariableManager.InputVars, VarName);
                        VariableManager.InputVars.Add(v);
                    }
                }
            //else
            //    for (int i = VariableInputCount; i > Value; i--)
            //    {
            //        VariableManager.InputVars.Remove(VariableManager.NonEIInputPins[i - 1]);
            //    }
            SetUnNamedParameters();
            variableManager.AssignRelativeIndex();
        }

        private void SetInOutCount(int Value)
        {
            VariableManager.InOutVars.Clear();
            for (int i = 1; i <= Value; i++)
            {
                Variable v = new VariableFF(VariableManager.InOutVars);
                VariableManager.InOutVars.Add(v);
            }
            SetUnNamedParameters();
        }

        public string getInputPinName(int Index)
        {
            return VariableManager.InputVars[Index].Name;
        }

        public string getInOutPinName(int Index)
        {
            return VariableManager.InOutVars[Index].Name;
        }

        public void setInputPinName(int Index, string Value)
        {
            VariableManager.InputVars[Index].Name = Value;
        }

        public void setInOutPinName(int Index, string Value)
        {
            VariableManager.InOutVars[Index].Name = Value;
        }

        public string getInputPinType(int Index)
        {
            return VariableManager.NonEIInputPins[Index].TypeName;
        }

        public string getInOutPinType(int Index)
        {
            return VariableManager.InOutVars[Index].TypeName;
        }

        public void setInputPinType(int Index, string Value)
        {
            if (VariableInput)
            {
                for (int i = 0; i <= VariableManager.InputVars.Count - 1; i++)
                {
                    VariableBase inpin = VariableManager.InputVars[i];
                    inpin.TypeName = Value;
                }
                return;
            }
            VariableManager.InputVars[Index].TypeName = Value;
        }

        public void setInOutPinType(int Index, string Value)
        {
            VariableManager.InOutVars[Index].TypeName = Value;
        }

        public void setVariableInput(bool Value)
        {
            if (VariableInput == Value)
                return;
            FVariableInput = Value;
            VariableManager.InputVars.Clear();
            VariableManager.InOutVars.Clear();
            UpdateFunctionSpecificPins();
        }

        public void SetFileName(string Value)
        {
            FFileName = Value;
        }

        //private void parser_error_handler(LALRParser parser, EventArgs args)
        //{
        //    TextualErrorElement ter;
        //    int startLine ;
        //    int startCol;
        //    int endLine;
        //    int endCol ;
        //    if (args is TokenErrorEventArgs)
        //    {
        //        ter = new TextualErrorElement("Token error", ((TokenErrorEventArgs)args).Token.Location.ColumnNr, ((TokenErrorEventArgs)args).Token.Location.LineNr, "Cannot recognize token \"" + ((TokenErrorEventArgs)args).Token.Text + "\"");
        //        startLine = ((TokenErrorEventArgs)args).Token.Location.LineNr + 1;
        //        startCol = ((TokenErrorEventArgs)args).Token.Location.ColumnNr + 1;
        //        endLine = ((TokenErrorEventArgs)args).Token.Location.LineNr + 1;
        //        endCol = ((TokenErrorEventArgs)args).Token.Location.ColumnNr + ((TokenErrorEventArgs)args).Token.Text.Length + 1;
        //    }
        //    else
        //    {
        //        ter = new TextualErrorElement("Syntax Error", ((ParseErrorEventArgs)args).UnexpectedToken.Location.ColumnNr, ((ParseErrorEventArgs)args).UnexpectedToken.Location.LineNr, "Unexpected Token \"" + ((ParseErrorEventArgs)args).UnexpectedToken.Text);
        //        startLine = ((ParseErrorEventArgs)args).UnexpectedToken.Location.LineNr + 1;
        //        startCol = ((ParseErrorEventArgs)args).UnexpectedToken.Location.ColumnNr + 1;
        //        endLine = ((ParseErrorEventArgs)args).UnexpectedToken.Location.LineNr + 1;
        //        endCol = ((ParseErrorEventArgs)args).UnexpectedToken.Location.ColumnNr + ((ParseErrorEventArgs)args).UnexpectedToken.Text.Length + 1;
        //    }    

        //    this.ErrorsList.Add(ter);

        //    ISnippetFormat format = RegisterUnderlineFormat(Color.Red, UnderlineStyle.Wave, UnderlineWeight.Bold);

        //    if ((startLine == endLine) && (endCol > GetLine(endLine).LineLength))
        //    {
        //        startCol -= (endCol - startCol);
        //        endCol = GetLine(endLine).LineLength + 1;
        //    }

        //    try
        //    {
        //        this.SetUnderline(
        //           Parser.GetNearestParsePointLeft(startLine, startCol),
        //            Parser.GetNearestParsePointRight(endLine, endCol),
        //            format);
        //    }
        //    catch (Exception e)
        //    {
        //        MainManager.WriteError(e);
        //    }
        //}

        /// <summary>
        /// Getting index of name-specified Input parameter
        /// </summary>
        /// <param name="AName"></param>
        /// <returns></returns>
        public int InputIndexByName(string AName)
        {
            for (int i = 0; i <= InputCount - 1; i++)
            {
                if ((VariableManager.InputVars[i].Name.ToUpper() == AName.ToUpper()))
                {
                    return i;
                }
            }
            return -1;
        }

        public VariableBase getInputPinByName(string PinName)
        {
            return InputPins[PinName];
            //int index = InputIndexByName(ParameterName);
            //if (index == -1)
            //    return null;
            //return VariableManager.InputVars[index];
        }
        public VariableBase getPinByGUID(Guid guid)
        {
            var v = VariableManager.FindVariable(guid);
            return v;
        }

        public VariableBase getOutputPinByName(string PinName)
        {
            //int index = OutputIndexByName(ParameterName);
            //if (index == -1)
            //    return null;
            //return VariableManager.OutputVars[index];
            return OutputPins.FindVariable(PinName);
        }

        public VariableBase getInOutputPinByName(string PinName)
        {
            return InOutPins.FindVariable(PinName);
            //int index = InOutPins.IndexOf(ParameterName);
            //if (index == -1)
            //    return null;
            //return VariableManager.InOutVars[index];
        }

        public int InOutIndexByName(string AName)
        {
            for (int i = 0; i <= InOutCount - 1; i++)
            {
                if ((VariableManager.InOutVars[i].Name.ToUpper() == AName.ToUpper()))
                {
                    return i;
                }
            }
            return -1;
        }

        public void SetUnNamedParameters()
        {
            if (!VariableInput)
                return;
            int count = 0;
            for (int i = 0; i <= NonEIInputCount - 1; i++)
            {
                var fp = VariableManager.NonEIInputPins[i];
                count++;
                if ((fp.Name == "" | fp.Name == null) && variableManager.InputVars.MultiVar != null)
                    fp.Name = variableManager.InputVars.MultiVar.PureMultiVarName + count;
            }
            count = 0;
            for (int i = 0; i <= VariableManager.InOutVars.Count - 1; i++)
            {
                var fp = VariableManager.InOutVars[i];
                count++;
                if (fp.Name == "" | fp.Name == null)
                    fp.Name = "INOUT" + count;
                if ((fp.Name == "" | fp.Name == null) && variableManager.OutputVars.MultiVar != null)
                    fp.Name = variableManager.OutputVars.MultiVar.PureMultiVarName + count;
            }
        }

        public Variable GetPin(int index)
        {
            Variable pin;
            for (int i = 0; i < VariableManager.LocalVars.Count; i++)
            {
                pin = (VariableManager.LocalVars[i] as Variable);
                if (pin != null)
                    if (pin.RelativeIndex == index)
                        return pin;
            }
            for (int i = 0; i < VariableManager.InputVars.Count; i++)
            {
                pin = (VariableManager.InputVars[i] as Variable);
                if (pin != null)
                    if (pin.RelativeIndex == index)
                        return pin;
            }
            for (int i = 0; i < VariableManager.InOutVars.Count; i++)
            {
                pin = (VariableManager.InOutVars[i] as Variable);
                if (pin != null)
                    if (pin.RelativeIndex == index)
                        return pin;
            }
            for (int i = 0; i < VariableManager.OutputVars.Count; i++)
            {
                pin = (VariableManager.OutputVars[i] as Variable);
                if (pin != null)
                    if (pin.RelativeIndex == index)
                        return pin;
            }
            return null;
        }

        public string GetActionName(string prefixNamePage)
        {
            var newname = nameManager.GetNewName(NamingElementType.TreeNode, prefixNamePage, null);
            int counter = 1;
            string prefixName = prefixNamePage;

            while (Actions.IndexOf(prefixName + counter) != -1)
                counter++;

            return prefixName + counter;
        }

        public string GetTransitionName(string prefixNamePage)
        {
            int counter = 1;
            string prefixName = prefixNamePage;
            string testName = prefixName + counter;
            while (Transitions.IndexOf(testName) != -1 || Actions.IndexOf(testName) != -1 ||
                   variableManager.FindVariable(testName) != null)
            {
                counter++;
                testName = prefixName + counter;
            }

            return testName;
        }

        public void SetValue(string varName, object newvalue, int qualityenum, DateTime timestamp)
        {
            VariableBase parameter = VariableManager.FindVariable(varName);
            if (parameter == null)
            {
                MainManager.WriteError("set value error");
                return;
            }
            DataType pinType = parameter.Type.SourceDT;
            if (pinType == null)
            {
                MainManager.WriteError("set value error");
                return;
            }
            if (newvalue == null || newvalue.ToString() == "")
                return;
            if (parameter.Type.SourceDT.BaseType is Struct)
            {
            }
            else
            {
                if (Body != null &&
                    Body is BodySFC &&
                    newvalue is bool)
                {
                    var b = (bool)newvalue;
                    SFCEditor sfcEditor = ((BodySFC)Body).Editor;
                    if (sfcEditor != null)
                        sfcEditor.ElementActiveStatusChange(varName, b);
                }
                parameter.InitialValue = newvalue.ToString();
            }
        }

        internal static XmlDocument LoadPouDoc(string pouName, byte[] content, PouFarinehType pouFarinehType, out bool isEncripted)
        {
            isEncripted = false;
            try
            {
                var pouDoc = new XmlDocument();
                //checking whether or not it is encrypted.
                var sr = new StreamReader(new MemoryStream(content));
                if (!sr.ReadToEnd().StartsWith("<pou"))
                {
                    byte[] encryptedContent = content;
                    var key = new byte[32];
                    var IV = new byte[16];
                    var Message = new byte[encryptedContent.Length - 48];

                    for (int i = 0; i < 32; i++)
                        key[i] = encryptedContent[i];
                    for (int i = 0; i < 16; i++)
                        IV[i] = encryptedContent[i + 32];
                    for (int i = 0; i < encryptedContent.Length - 48; i++)
                        Message[i] = encryptedContent[i + 48];

                    string decodedMessage = decryptStringFromBytes_AES(Message, key, IV);
                    pouDoc.LoadXml(decodedMessage);
                    isEncripted = true;
                }
                else
                {   
                    var ms = new MemoryStream(content);
                    pouDoc.Load(ms);
                }
                return pouDoc;

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        internal static PouBase LoadPouFrom(string pouName, byte[] content, PouFarinehType pouFarinehType,DeviceFarinehType device = null)
        {
            return LoadPouFrom(null, pouName, content, pouFarinehType,device);
        }
        internal static PouBase LoadPouFrom(PouBase pouBase, string pouName, byte[] content, PouFarinehType pouFarinehType,DeviceFarinehType relatedDevice = null)
        {
            try
            {
                bool isEncripted;
                var pouDoc = LoadPouDoc(pouName, content, pouFarinehType, out isEncripted);
                var pouDocRouteNode = pouDoc.DocumentElement;
                if (pouDocRouteNode == null)
                    return null;
                string pouTypeName = pouDocRouteNode.Attributes["pouType"].Value;

                var pou = pouBase;

                if (pou == null)
                    pou = (pouTypeName.Equals("Program"))
                              ? new PouFF(pouName, pouTypeName, BlockPouTypeEnum.None)
                              : new PouBase(pouName, pouTypeName, BlockPouTypeEnum.None);
                else
                {
                    if (pou.NameManager != null)
                        pou.NameManager.ClearAll();
                }
                pou.isEncrypted = isEncripted;

                pou.Loading = true;
                pou.pouFarinehType = pouFarinehType;
                try
                {
                    pou.LoadFrom(pouDocRouteNode,pouFarinehType, relatedDevice);
                    pou.setName(pouName, false);
                    //BlockPouTypeEnum b = pou.BlockPouType;
                    pou.VariableManager.RemoveManualParameters();
                    //ke900821          pou.UpdateStructDTCache();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                finally
                {
                    pou.Loading = false;
                }
                //                    BlockDepository.PropagateLoadFBToBlocks(pou);
                //BlockDepository.Pro
                return pou;
            }
            catch (Exception e1)
            {
                MainManager.WriteError("\""+pouFarinehType.ParentFarinehType.Name+ "\\"+ pouName + "\": Error in loading POU \""+pouName+"\"", e1);
            }

            return null;
        }

        internal static PouBase LoadPouFrom(string pouName, string fileName, PouFarinehType owner,DeviceFarinehType relatedDevice= null)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            #region Check compression state and load
            bool optimizeProjectFiles = false;
            try
            {
                var projectNode = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project.Instance;
                if (projectNode != null)
                    optimizeProjectFiles = projectNode.OptimizeProjectFiles;
                else
                    optimizeProjectFiles = PreferenceAppSettings.OptimizeProjectFiles;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                optimizeProjectFiles = false;
            }

            if (optimizeProjectFiles)
            {
                try
                {
                    var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(fileName);
                    return LoadPouFrom(pouName, xmlDocBytes, owner, relatedDevice);
                }
                catch
                {
                    MainManager.WriteWarning(String.Format("Can not decompress {0} file . Maybe it has been decompressed before", pouName));
                    return LoadPouFrom(pouName, File.ReadAllBytes(fileName), owner,relatedDevice); 
                }

            }
            else
            {
                try
                {
                    return LoadPouFrom(pouName, File.ReadAllBytes(fileName), owner, relatedDevice);
                }
                catch
                {
                    MainManager.WriteWarning(String.Format("Please check {0} file . It might be compressed ", pouName));
                    try
                    { var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(fileName);
                        return LoadPouFrom(pouName, xmlDocBytes, owner);
                    }
                    catch (Exception e)
                    { MainManager.WriteError(e); }
                }
                return null;
            }
            #endregion

        }
        internal static PouBase LoadPouFrom(PouBase pouBase, string fileName, PouFarinehType owner)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            #region Check compression state and load

            if (MainManager.CurrentProject.ProjectNode.OptimizeProjectFiles)
            {
                try
                {
                    var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(fileName);
                    return LoadPouFrom(pouBase, pouBase.Name, xmlDocBytes, owner);
                }
                catch
                {
                    MainManager.WriteWarning(String.Format("Can not decompress {0} file . Maybe it has been decompressed before", pouBase.name));
                    return LoadPouFrom(pouBase, pouBase.Name, File.ReadAllBytes(fileName), owner);
                }

            }
            else
                try
                {
                    return LoadPouFrom(pouBase, pouBase.Name, File.ReadAllBytes(fileName), owner);
                }
                catch
                {
                    MainManager.WriteWarning(String.Format("Please check {0} file . It might be compressed ", pouBase.name));
                    var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(fileName);
                    return LoadPouFrom(pouBase, pouBase.Name, xmlDocBytes, owner);
                }

              

            #endregion
        }

        protected virtual VariableManager CreateVariableManager(IVariableManagerContainer vmContainer)
        {
            //ke860901
            var res = new VariableManager(this);
            if (blockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
            {
                res.AddManualParameters(this);
                VariableManager.UpdateFunctionSpecificPins();
            }
            return res;
        }

        public void UpdateVariableInstance(string oldVarName, string newVarName, CompositeUndoRedoAction compAction)
        {
            if (Body != null)
                Body.RenameVariableInstances(oldVarName, newVarName, compAction);
            foreach (SFCAction action in actions)
                action.Body.RenameVariableInstances(oldVarName, newVarName, compAction);
            foreach (Transition t in Transitions)
            {
                t.Body.RenameVariableInstances(oldVarName, newVarName, compAction);
            }
        }

        public void RemoveVariableInstance(string VarName, CompositeUndoRedoAction compAction)
        {
            //TODO:GIVING AN APPROPRITAE VALUE TO COMPOSITE UNDO REDO ACTION PARAMETER
            if (Body != null)
                Body.RemoveVariableInstances(VarName, compAction);
            foreach (SFCAction action in actions)
                action.Body.RemoveVariableInstances(VarName, compAction);
            foreach (Transition t in Transitions)
            {
                t.Body.RemoveVariableInstances(VarName, compAction);
            }
        }

        public void ApplyAddParameterToBlockInstances(string PouName, string VarName,
                                                      CompositeUndoRedoAction compAction)
        {
            try
            {
                VariableManager.PropagateAddParameter(PouName, VarName, compAction);
                if (Body != null)
                    Body.PropagateAddParameter2BlockInstance(PouName, VarName, compAction);

                foreach (SFCAction action in actions)
                    action.Body.PropagateAddParameter2BlockInstance(PouName, VarName, compAction);

                foreach (Transition t in Transitions)
                {
                    t.Body.PropagateAddParameter2BlockInstance(PouName, VarName, compAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void ApplyUpdateParameterValueToBlockInstances(string PouName, string VarName,
                                                              CompositeUndoRedoAction compAction, string varVal)
        {
            if (Body != null)
                Body.UpdateBlockInstanceVersionVar(PouName, VarName, compAction, varVal);

            foreach (SFCAction action in actions)
                action.Body.UpdateBlockInstanceVersionVar(PouName, VarName, compAction, varVal);

            foreach (Transition t in Transitions)
            {
                t.Body.UpdateBlockInstanceVersionVar(PouName, VarName, compAction, varVal);
            }
        }

        public void ApplyAddFBToBLockInstances(FBInstance fbi, string containerPouName)
        {
            try
            {
                if (Body != null)
                    Body.PropagateAddBlockInstance(fbi, containerPouName);

                foreach (SFCAction action in actions)
                    action.Body.PropagateAddBlockInstance(fbi, containerPouName);

                foreach (Transition t in Transitions)
                {
                    t.Body.PropagateAddBlockInstance(fbi, containerPouName);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void ApplyRemoveBlockToPouInstances(string blockTag, string parentName)
        {
            try
            {
                if (Body != null)
                    Body.PropagateRemovePouInstance(blockTag, parentName);

                foreach (SFCAction action in actions)
                    try
                    {
                        action.Body.PropagateRemovePouInstance(blockTag, parentName);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                foreach (Transition t in Transitions)
                    try
                    {
                        t.Body.PropagateRemovePouInstance(blockTag, parentName);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void ApplyRemovePouToBlocks(string Name)
        {
            if (Body != null)
                Body.PropagateRemovePou(Name);

            foreach (SFCAction action in actions)
                action.Body.PropagateRemovePou(Name);

            foreach (Transition t in Transitions)
            {
                t.Body.PropagateRemovePou(Name);
            }
        }


        public void PropagateRemoveParameterToBlockInstances(string pouName, string VarName,
                                                             CompositeUndoRedoAction compAction)
        {
            try
            {
                if (Body != null)
                    Body.RemoveBlockInstanceParameter(pouName, VarName, compAction);

                foreach (SFCAction action in actions)
                    action.Body.RemoveBlockInstanceParameter(pouName, VarName, compAction);

                foreach (Transition t in Transitions)
                {
                    t.Body.RemoveBlockInstanceParameter(pouName, VarName, compAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateRenameParameterToBlockInstances(string pouName, string oldVarName, string newVarName,
                                                             CompositeUndoRedoAction compAction)
        {
            try
            {
                this.Body.RenameBlockInstanceParameter(pouName, oldVarName, newVarName, compAction);
                VariableManager.PropagateRenameParameter(pouName, oldVarName, newVarName, compAction);
                if (Body != null)
                    Body.RenameBlockInstanceParameter(pouName, oldVarName, newVarName, compAction);

                foreach (SFCAction action in actions)
                    action.Body.RenameBlockInstanceParameter(pouName, oldVarName, newVarName, compAction);

                foreach (Transition t in Transitions)
                {
                    t.Body.RenameBlockInstanceParameter(pouName, oldVarName, newVarName, compAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateChangeBlockTagToExperssions(string pouName, string oldBlockTag, string newBlockTag,
                                                             CompositeUndoRedoAction compAction)
        {
            var bodyFbd = Body as BodyFbd;
            if (bodyFbd != null)
                bodyFbd.PropagateRenameBlockTagToExperssions(pouName, oldBlockTag, newBlockTag, compAction);
        }

        public void InternalApplyRenameVariableInstance(string oldVarName, string newVarName,
                                                        CompositeUndoRedoAction compAction)
        {
            try
            {
                if (Body != null)
                    Body.RenameVariableInstances(oldVarName, newVarName, compAction);

                foreach (SFCAction action in actions)
                    action.Body.RenameVariableInstances(oldVarName, newVarName, compAction);

                foreach (Transition t in Transitions)
                {
                    t.Body.RenameVariableInstances(oldVarName, newVarName, compAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void InternalApplyDeleteVariableInstance(string deletedVarName,
                                                        CompositeUndoRedoAction compAction)
        {
            try
            {
                if (Body != null)
                    Body.RemoveVariableInstances(deletedVarName, compAction);

                foreach (SFCAction action in actions)
                    action.Body.RemoveVariableInstances(deletedVarName, compAction);

                foreach (Transition t in Transitions)
                {
                    t.Body.RemoveVariableInstances(deletedVarName, compAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateRetypeParameterToBlockInstances(string pouName, string pVarName, string pVarType)
        {
            if (Body != null)
                Body.RetypeBlockInstanceParameter(pouName, pVarName, pVarType);

            foreach (SFCAction action in actions)
                action.Body.RetypeBlockInstanceParameter(pouName, pVarName, pVarType);

            foreach (Transition t in Transitions)
            {
                t.Body.RetypeBlockInstanceParameter(pouName, pVarName, pVarType);
            }
        }

        internal int getNewTempVarNo()
        {
            return tempVarCount++;
        }

        protected virtual Body CreateBody(XmlNode node, VariableManager vm)
        {
            return Body.CreateBody(this, node, VariableManager, null);
        }

        public void DoBeforeDelete()
        {
            Body.Container.DoBeforeDelete();
            if (this.nameManager != null)
                this.nameManager.ClearAll();
        }

        public bool IdentifierExists(string idString)
        {
            var res = false;
            if (Body != null)
                res |= Body.IdentifierExists(idString);
            if (variableManager != null)
                res |= VariableManager.FindVariable(idString) != null;
            return res;
        }

   
        private bool isIECLibrary = false;
        [Browsable(false)]
        public bool IsIECLibrary
        { get { return /*MainManager.CurrentProject is Project.ProjectEmbed && DDItemID>2000; */false; } set { isIECLibrary = value; } }
        internal bool Check(ref ErrorElementCollection errorList, bool checkPouFarinehType = true,bool ForceCheckPOU=false)
        {
            bool result = true;
            //var dep = this.DependentUnloadedUserDefinedPous;

            if (body == null)
                return true;
            if (!ForceCheckPOU&& body.LastSuccessfulCheckVersion != null && body.LastSuccessfulCheckVersion.EqualsAllParts(body.FullVersion))
            {
                MainManager.WriteInfo(Name + ": LastSuccessfulCheckVersion is Equals to FullVersion on Check POU");
                return true;
            }
            string additionalInfo = "";
            if (!NameValidityChecker.IsValidUnreservedName(Name, this, StructureType.Pou, out additionalInfo))
            {
                string errorMessage = "POU \"" + DisplayName + "\": Name \"" + Name + "\" invalid."+additionalInfo;
                var ge = new GeneralErrorElement(errorMessage);
                errorList.Add(ge);
                result = false;
            }


            if (checkPouFarinehType && pouFarinehType == null)
            {
                string errorMessage = "POU \"" + DisplayName + "\" PouFarinehType is null";
                var ge = new GeneralErrorElement(errorMessage);
                errorList.Add(ge);
                result = false;
            }

            if (BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock && Body != null &&
                (DDItemID > MAX_FLEXIBLE_DDITEMID || DDItemID < 2000))
            {
                string errorMessage = "POU " + DisplayName + " DDItemID \"" + DDItemID +
                                      "\" invalid (Acceptable range is between 2000 and " + MAX_FLEXIBLE_DDITEMID;
                var ge = new GeneralErrorElement(errorMessage);
                errorList.Add(ge);
                result = false;
            }
            if (VariableManager != null && BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock &&
                VariableManager.FFBBaseVariableCount > POU_MAX_RECURSIVE_PARAM_COUNT)
            {
                string errorMessage = "POU \"" + DisplayName + "\" parameter count too much. (Maximum is " +
                                      POU_MAX_RECURSIVE_PARAM_COUNT + ")";
                var ge = new GeneralErrorElement(errorMessage);
                errorList.Add(ge);
                result = false;
            }

            if (variableManager != null &&
                VariableManager.FFBBaseVariableCount > POU_MAX_RECURSIVE_PARAM_COUNT)
            {
                string errorMessage = "Pou \"" + this.DisplayName + "\" parameter count (" + VariableManager.FFBBaseVariableCount +
                                      ") exceeds Maximum number of supported parameters(" +
                                      POU_MAX_RECURSIVE_PARAM_COUNT + ")";
                var ge = new GeneralErrorElement(errorMessage);
                errorList.Add(ge);
                result = false;
            }
            if (this.IsExternalSource)
            {
                var externalSourceName = Path.Combine(MainManager.CurrentProject.ExternalFfbPath, this.Name);
                var headerFile = externalSourceName + ".h";
                var cppFile = externalSourceName + ".cpp";
                
                if ( !File.Exists(cppFile))
                {
                    GeneralErrorElement externalErr = new GeneralErrorElement("External POU \"" + this.Name + "\": CPP File Missing in project external Folder (" + cppFile + ")");
                    errorList.Add(externalErr);
                    result = false;
                }

            }

            if (VariableManager != null)
            {
                var res = VariableManager.CheckVariableManager(out errorList,this);
                result &= res;
            }
            if (!IsIECLibrary &&  !this.IsExternalSource)
            {
                result &= Body.Check(errorList);
                foreach (Transition t in Transitions)
                    result &= t.Body.Check(errorList);
                foreach (SFCAction ac in actions)
                    result &= ac.Body.Check(errorList);
            }
            
            if (result && body.FullVersion != null && pouFarinehType != null)
            {                
                body.LastSuccessfulCheckVersion= body.FullVersion.Clone() as FullVersion;                
                pouFarinehType.SavePouToDisk();
            }
            return result;
        }

        public void PushAction(IUndoRedoAction action)
        {
            if (body != null && UndoManager != null)
                body.UndoManager.PushAction(action);
        }

        public void RenameAction(string preName, string newName)
        {
            VariableManager.RenameActionVersionVariable(preName, newName);
        }

        public void RenameTransition(string preName, string newName)
        {
            VariableManager.RenameTransitionVersionVariable(preName, newName);
        }

        public void UpdateUseInHMI()
        {
            try
            {
                UpdateRelativeIndexes();
                var HMIUsedRelativeIndexes = new BitArray(20000);
              
                foreach (VariableBase var in VariableManager.FlatVariables)
                {
                    //      if (HMIUsedRelativeIndexes[(int) var.RelativeIndex])
                    try
                    {
                        var.UseInHMI = var.RelativeIndex < HMIUsedRelativeIndexes.Count && HMIUsedRelativeIndexes[(int)var.RelativeIndex]; // true;
                        if (var.RelativeIndex == HMIUsedRelativeIndexes.Count)
                            MainManager.WriteWarning("Outof range var = " + PouFileName + "." + var.FullFFBBaseName);

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("Update Use In HMI", e);
            }
        }

        #endregion

        #region EventHandlers

        public void OnOccurError(OccurErrorArgs args)
        {
            if (OccurError != null)
            {
                OccurError(args);
            }
        }

        #endregion

        #region IVariableManagerContainer Members

        PouBase IVariableManagerContainer.PouBase
        {
            get { return this; }
        }

        #endregion

        /* Commented
                * public static void DecryptFile(string Path)
               {

                   byte[] original = File.ReadAllBytes(Path + ".pou");
            
            
                   byte[] key = new byte[32];
                   byte[] IV = new byte[16];
                   byte[] encodedMessage = new byte[original.Length - 48];
                   string decodedMessage;

                   for (int i = 0; i < 32;i++ )
                       key[i] = original[i];
                   for (int i = 0; i < 16; i++)
                       IV[i] = original[i + 32];
                   for (int i = 0; i < original.Length - 48; i++)
                       encodedMessage[i] = original[i + 48];
            
                   decodedMessage = decryptStringFromBytes_AES(encodedMessage, key, IV);
                   File.WriteAllText(Path+"2.pou",decodedMessage);

                
               }*/

        #region Nested type: BlockPOUTypeEditor

        public class BlockPOUTypeEditor : UITypeEditor
        {
            private readonly ListBox list = new ListBox();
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
                           typeof(IWindowsFormsEditorService)) as
                       IWindowsFormsEditorService;

                if (wfes != null)
                {
                    list.DoubleClick += listBox1_DoubleClick;
                    list.Click += listBox1_DoubleClick;
                    list.Items.Clear();

                    for (int w = 0; w <= (int)PouType.Function; w++)
                        list.Items.Add(((PouType)w).ToString());

                    wfes.DropDownControl(list);
                    if (list.SelectedItem != null)
                    {
                        var pouType = (PouType)System.Enum.Parse(typeof(PouType), list.SelectedItem.ToString());
                        ((PouBase)context.Instance).PouType = pouType;
                        value = pouType;
                    }
                }
                MainManager.Instance.InitializeToolbars(true);

                return value;
            }

            private void listBox1_DoubleClick(object sender, EventArgs e)
            {
                if (wfes != null)
                    wfes.CloseDropDown();
            }
        }

        #endregion

        #region Nested type: POUTypeEditor

        public class POUTypeEditor : UITypeEditor
        {
            private readonly ListBox list = new ListBox();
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
                           typeof(IWindowsFormsEditorService)) as
                       IWindowsFormsEditorService;

                if (wfes != null)
                {
                    list.DoubleClick += listBox1_DoubleClick;
                    list.Click += listBox1_DoubleClick;
                    list.Items.Clear();

                    var pou = (PouBase)context.Instance;
                    if (pou.PouType != PouType.Function)
                        return null;
                    foreach (DataType dataType in TypeManager.Instance.DataTypes)
                        if (!(dataType.BaseType is GenericType))
                            list.Items.Add(dataType);

                    wfes.DropDownControl(list);
                    if (list.SelectedItem != null)
                    {
                        var dt = ((DataType)list.SelectedItem);
                        value = new Derived(dt.Name);
                    }
                }

                return value;
            }

            private void listBox1_DoubleClick(object sender, EventArgs e)
            {
                if (wfes != null)
                    wfes.CloseDropDown();
            }
        }
        public class DDItemIDEditor : UITypeEditor
        {
            private readonly ListBox list = new ListBox();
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
                           typeof(IWindowsFormsEditorService)) as
                       IWindowsFormsEditorService;

                if (wfes != null)
                {
                    list.DoubleClick += listBox1_DoubleClick;
                    list.Click += listBox1_DoubleClick;
                    list.Items.Clear();

                    var pou = (PouBase)context.Instance;

                    var avldditems = FunctionBlockDepository.GetAvailableDDItemIds(pou.DDItemID);
                    foreach (var w in avldditems)
                    {
                        list.Items.Add(w);
                    }

                    wfes.DropDownControl(list);
                    if (list.SelectedItem != null)
                    {
                        var dditemId = ((uint)list.SelectedItem);
                        value = dditemId;
                    }
                }

                return value;
            }

            private void listBox1_DoubleClick(object sender, EventArgs e)
            {
                if (wfes != null)
                    wfes.CloseDropDown();
            }
        }

        public bool IsDependentTo(PouBase dependentPou)
        {
            if ((Name.Equals(dependentPou.Name) && this.Equals(dependentPou))
                || DependentUserDefinedPous.Contains(dependentPou))
                return true;
            foreach (PouBase cur in DependentUserDefinedPous)
                if (cur.IsDependentTo(dependentPou))
                    return true;
            return false;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is PouBase))
                return false;
            //todo: complete checking on demand!
            var pou = (PouBase)obj;
            var res = Name.Equals(pou.Name);
            res &= GetType().Equals(pou.GetType());
            return res;
        }

        //public bool Matches(FFObject ffObject)
        //{
        //    throw new System.NotImplementedException();
        //}

        #endregion

        public void PropagateRenamePouToBlockInstances(string oldPouName, string newPouName)
        {
            VariableManager.ApplyRenamePou(oldPouName, newPouName);
            if (Body != null)
                Body.ApplyRenamePou(oldPouName, newPouName);

            foreach (SFCAction action in actions)
                action.Body.ApplyRenamePou(oldPouName, newPouName);

            foreach (Transition t in Transitions)
            {
                t.Body.ApplyRenamePou(oldPouName, newPouName);
            }
        }
        /// <summary>
        /// this function gets a block as input and finds its leaf block
        /// </summary>
        /// <param name="block">block to be searched</param>
        /// <param name="result">hashtable filled with data</param>
        public void FindLeafForBlock(FbdFunctionBlock block, Hashtable results)
        {
            if (block.Pou.UserDefined)
                block.Pou.FindLeafBlocks(results);
            else
            {
                var bname = block.Pou.DisplayName;
                var existing = results[bname];
                if (existing != null)
                {
                    results[bname] = (int)existing + 1;
                }
                else
                    results.Add(block.Pou.DisplayName, 1);
            }
        }

        public void FindLeafBlocks(Hashtable results)
        {
            var blocks = Body.GetAllBlocks();
            foreach (FbdFunctionFunctionBlockBase block in blocks)
            {
                if (block.Pou.UserDefined)
                    block.Pou.FindLeafBlocks(results);
                else
                {
                    var bname = block.Pou.DisplayName;
                    var existing = results[bname];
                    if (existing != null)
                    {
                        results[bname] = (int)existing + 1;
                    }
                    else
                        results.Add(block.Pou.DisplayName, 1);
                }
            }

        }

        public void DoBeforeExclude()
        {
            foreach (ProgrammingToolsElement element in body.Elements)
                if (element is GraphicalEditorElement)
                {
                    var graphicalEditorElement = (GraphicalEditorElement)element;
                    graphicalEditorElement.Detach();
                }
            if (this.nameManager != null)
                this.nameManager.ClearAll();
        }

        public void ClearOnClose()
        {
            pouFarinehType = null;
            if (errorList != null)
                errorList.Clear();
            body = null;
            variableManager = null;
            transitions = null;

        }

    }

    public class PouNameEditor : UITypeEditor
    {
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var pouBase = context.Instance as PouBase;
            if (NameValidityChecker.IsValidStructurally(value.ToString(), StructureType.Pou))
                return value;
            return pouBase != null ? pouBase.Name : "";
        }

        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }
    }

    public class Pou1131UIDefaultSmartObjectSelector : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        
      
    }
}
