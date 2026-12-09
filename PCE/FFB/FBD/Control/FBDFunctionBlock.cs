using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using DXS.DAL;
using DXS.PCE.ControlLibrary.PCETreeListView.TreeListView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.ProjectExplorer.ExcelImportExport;

using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
//using DXS.PCE.DownloadManagement.HotDownload;
using DXS.PCE.FFB.SFC;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using Enum = System.Enum;



namespace DXS.PCE.FFB.FBD.Control
{
    public enum IOBlockType
    {
        InputBlock,
        NonIoBlock,
        OutputBlock,
    }

    public enum ActualExecutionTimeTypeEnum
    {
        Last,
        Max,
        Min,
        Average
    }

    public enum ReadBitsType
    {
        InputCoil = 0,
        DiscreteInput = 1
    }

    public enum ReadRegisterType
    {
        HoldingRegister = 0,
        InputRegister = 1
    }

    [Serializable]
    public class FbdFunctionBlock : FbdDeviceBlock, ICustomTypeDescriptor, IEquatable<FbdFunctionBlock>//, IOfflineDownloadItem
    {
        #region Delegates

        public delegate void ExportDataChangeHandler(object sender, FbdCancelEventArgs args);

        public delegate void ExportEventChangeHandler(object sender, FbdCancelEventArgs args);

        #endregion

        #region Constructors

        public FbdFunctionBlock(string manIdDevId, Fbd fbd, GoFbdElement goFbdElement,
                                DeviceFarinehType deployedOnDevice, string fbName)
            : this(manIdDevId, fbd, goFbdElement, deployedOnDevice, fbName, false)
        {
        }

        bool IEquatable<FbdFunctionBlock>.Equals(FbdFunctionBlock other)
        {
            var res = other.BlockTag == this.BlockTag && other.PouName == PouName && (ParentBody == other.ParentBody || this.Guid == other.Guid);
            return res;

            ///return Equals(other);
        }

        public FbdFunctionBlock(string manIdDevId, Fbd fbd, GoFbdElement goFbdElement,
                                DeviceFarinehType deployedOnDevice, string fbName, bool isCopy, string pBlockTag = null)
            : base(manIdDevId, fbd, goFbdElement, fbName, deployedOnDevice)
        {
            try
            {
                pouType = fbName;
                if (string.IsNullOrEmpty(Guid))
                    Guid = System.Guid.NewGuid().ToString();
                //var pou2 = BlockDepository.Instance.GetBlock(manIdDevId, pouType);
                var strDeviceName =  "";
                if (ParentFbd != null && string.IsNullOrEmpty(pBlockTag))
                {
                    var newBlockTag = ParentFbd.GetNewBlockTag(DisplayTypeName, this);
                    if (!isCopy)
                        BlockTag = newBlockTag;
                }
                //      this.deployedOnDevice = null;
                UpdateUIDuetoDeployedChanged();
               
                AddPinsDueToFunctionDeclaration();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        #endregion

        #region Fields

        [NonSerialized]
        private string message = "";
        private string previousSmartAndGuidOnDal = "";

        #endregion

        #region Properties

        [Browsable(false)]
        public bool HasPendingOffLineChanges
        {
            get
            {
                return InstanceVariableManager.PendingChangesVars.Count > 0;
            }
        }


        [Browsable(false)]
        public bool Deployed
        {
            get { return false; }
        }

        [Browsable(false)]
        public bool NotDeployed
        {
            get { return DeployedOnDevice == null; }
        }

        [Browsable(false)]
        public VariableBase ModeBlockVariable
        {
            get
            {
                var vm = InstanceVariableManager ?? (Pou != null ? Pou.VariableManager : null);
                if (vm == null)
                    return null;
                return vm.FindVariable(VariableManagement.VariableManager.MODE_BLK_VAR_NAME);
            }
        }

        

        public VariableBase ActualBlockModeVariable
        {
            get
            {
                if (ActualInstanceVariableManager != null)
                    return ActualInstanceVariableManager.FindVariable("MODE_BLK") ??
                           ActualInstanceVariableManager.FindVariable("Block Mode");
                return null;
            }
        }

        //public void SetBlockTag(string value, bool isInteractive)
        //{
        //    base.SetBlockTag(value, isInteractive, false);
        //    AdaptSmartInstanceWithBlockTagChange(value);
        //}
        //public void AdaptSmartInstanceWithBlockTagChange(string value)
        //{

        //}
     

        public int LoopId
        {
            get;
            set;
        }

        public override bool Check()
        {
            var res = base.Check();
           
            try
            {
                var block = this;
                string errorMessage;
                var fb = this;

                
                string additionalInfo = "";
                if (!NameValidityChecker.IsValidUnreservedName(block.Description, null,  StructureType.Pou,out additionalInfo) || (!string.IsNullOrEmpty(BlockTag) && BlockTag.Length > 32))
                {
                    Error = true;
                    errorMessage = "BlockTag for Block \"" + block.Description + "\" invalid."+ additionalInfo+" ";
                    if (!string.IsNullOrEmpty(BlockTag) && BlockTag.Length > 32)
                        errorMessage += ": Length exceeds allows 32 characters";
                    AddError(new FBDErrorElement(errorMessage, block)
                                 {
                                     ErrorWarningType = ErrorWarningTypeEnum.Error,
                                     Description = errorMessage
                                 });
                    res = false;
                }
                string conflicStr;
               

               
                FbdFunctionBlock conflictingBlock = null;
               

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        private void CheckChannelValidity()
        {
            
        }


        public bool CheckIfBuilt()
        {
            return CheckIfBuilt(true, true, true);
        }

        public bool CheckIfBuilt(bool checkDLBuilt, bool checkSimulationBuild)
        {
            return CheckIfBuilt(true, checkDLBuilt, checkSimulationBuild);
        }

        public bool CheckIfBuilt(bool addErrorsToElements, bool checkDLBuilt, bool checkSimulationBuild)
        {
            bool res = true;
            if (Pou != null && Pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
            {
                string x86SimDllAddress = Builder.CodeGenerator.CodeGenerator.OutputPathCPP + "\\FFB" + Pou.DDItemID +
                                    @"\" + "x86Simulation" + "\\FFB.dll";
                //dllAddress = CodeGenerator.OutputPathCPP + "\\FFB" + "2000" + @"\" + "x86Simulation" + "\\FFB.dll";
                if (checkSimulationBuild && !System.IO.File.Exists(x86SimDllAddress))
                {
                    if (addErrorsToElements)
                    {
                        Error = true;
                        string errorMessage = "Simulation Code for POU \"" + Pou.DisplayName + "\" (DDItemID=" +
                                              Pou.DDItemID + ") is not generated(Is not built)";
                        AddError(new FBDErrorElement(errorMessage, this)
                                     {
                                         ErrorWarningType = ErrorWarningTypeEnum.Error,
                                         Description = errorMessage
                                     });
                    }
                    if (checkSimulationBuild)
                        res = false;
                }
                string PPC_DllAddress = Builder.CodeGenerator.CodeGenerator.OutputPathCPP + "\\FFB" + Pou.DDItemID +
                                    @"\ppc\so-be-g\libFFBBase_g.so";
                //dllAddress = CodeGenerator.OutputPathCPP + "\\FFB" + "2000" + @"\" + "x86Simulation" + "\\FFB.dll";
                if (checkDLBuilt && !System.IO.File.Exists(PPC_DllAddress))
                {
                    if (addErrorsToElements)
                    {
                        Error = true;
                        string errorMessage = "PPC Code for POU \"" + Pou.DisplayName + "\" " + " (DDItemID=" +
                                              Pou.DDItemID + ") is not generated(Is not built)";
                        AddError(new FBDErrorElement(errorMessage, this)
                                     {
                                         ErrorWarningType = ErrorWarningTypeEnum.Error,
                                         Description = errorMessage
                                     });
                    }
                    if (checkDLBuilt)
                        res = false;
                }
            }
            return res;
        }


        public override bool CheckForCopy()
        {
            return true;// return base.CheckForCopy();
        }


    
        [DynamicBrowsable("Deployed")]
        public string BlockError
        {
            get
            {
                if (ActualInstanceVariableManager == null)
                    return "";
                VariableBase v = ActualInstanceVariableManager.FindVariable("BLOCK_ERR");
                if (v == null)
                    return "";
                string res = v.MonitoringDisplayText;
                return res;
            }
        }


       
        //[Browsable(false)]
        //[DynamicBrowsable("Deployed")]
        //public BlockMode BlockMonitoringPermittedMode
        //{
        //    get
        //    {
        //        if (ActualInstanceVariableManager == null)
        //            return BlockMode.Auto;
        //        return GetBlockMonitoringPermittedMode();
        //    }
        //}


        public bool IsIOBlock
        {
            get
            {
                if (Pou == null || Pou.BlockPouType != BlockPouTypeEnum.StandardFFPou)
                    return false;
                return ChannelVar != null;
            }
        }

              
        

        internal Variable ChannelVar
        {
            get { return ActualInstanceVariableManager != null ? ActualInstanceVariableManager.FindVariable("CHANNEL") as Variable : null; }
        }

        [Browsable(false)]
        public uint ChannelNo
        {
            get
            {
                    return 0;               
            }
            set
            {
                if (!IsIOBlock)
                    return;
                var channelVar = ChannelVar;
                var errMsg = "";
                
                channelVar.Modified = true;
                channelVar.InitialValue = value.ToString();
            }
        }

        

        #region ActualExecutionTime

        private float lastActualExecutionTimeMilliSec;

        [Browsable(false)]
        public float LastActualExecutionTimeMilliSec
        {
            get
            {
                if (lastActualExecutionTimeMilliSec == 0)
                    UpdateLastExecutionTime();

                return lastActualExecutionTimeMilliSec;
            }
            set
            {
                MaxActualExecutionTimeMilliSec = Math.Max(MaxActualExecutionTimeMilliSec, value);
                if (value > 0)
                {
                    if (MinNonZeroActualExecutionTimeAssigned)
                        MinNonZeroActualExecutionTimeMilliSec = Math.Min(MinNonZeroActualExecutionTimeMilliSec, value);
                    else
                    {
                        MinNonZeroActualExecutionTimeMilliSec = value;
                        MinNonZeroActualExecutionTimeAssigned = true;
                    }
                }
                lastActualExecutionTimeMilliSec = value;

            }
        }

        internal void UpdateLastExecutionTime()
        {
            try
            {
                LastActualExecutionTimeMilliSec = ActualExecutionTimeInMilliSec;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        [Browsable(false)]
        public float MaxActualExecutionTimeMilliSec { get; set; }

        //        [Category("Diagnostics")]
        [Browsable(true)]
        [ReadOnly(true)]
        public bool MinNonZeroActualExecutionTimeAssigned { get; set; }

        [DynamicBrowsable("MinActualExecutionTimeAssigned")]
        [Browsable(false)]
        public float MinNonZeroActualExecutionTimeMilliSec { get; set; }

        [Category("Diagnostics")]
        [Browsable(false)]
        public override double DefaultExecutionTime
        {
            get
            {
                if (deployedOnDeviceCache != null)
                {
                        return 10;
                   
                }
                if (Pou == null)
                    return 500;
#if X86
                switch (FBType.Name)
                {
                    case "AnalogInput":
                    case "AnalogOutput":
                        return 1;
                    case "DiscreteInput":
                    case "ManualLoader":
                    case "Bias/Gain":
                    case "ControlSelector":
                    case "Ratio":
                    case "DiscreteOutput":
                    case "DeviceControl":
                    case "OutputSplitter":
                        return 2;
                    case "PDControl":
                    case "PIDControl":
                        return 1;
                    default:
                        return 2;
                }

#else
                var pouType = Constants.DDItemId2FFBlockType(Pou.DDItemID);
                switch (pouType)
                {
                    //AnalogInput     = 1 ,
                    case Constants.FFFunctionBlockType.AnalogInput:
                    case Constants.FFFunctionBlockType.AnalogOutput://    = 2 ,
                        return 0.7;
                    case Constants.FFFunctionBlockType.DiscreteInput:// = 3 ,
                    case Constants.FFFunctionBlockType.DiscreteOutput://= 4 ,
                    case Constants.FFFunctionBlockType.Bias_Gain://       = 5,
                    case Constants.FFFunctionBlockType.ManualLoader://    = 6,
                        return 0.1;
                    case Constants.FFFunctionBlockType.PDControl: //= 7,
                    case Constants.FFFunctionBlockType.PIDControl: //= 8,
                        return 0.3;
                    case Constants.FFFunctionBlockType.Ratio: //= 9,
                    case Constants.FFFunctionBlockType.ControlSelector: //=10,
                        return 0.5;
                    case Constants.FFFunctionBlockType.Resource: //=11,
                    case Constants.FFFunctionBlockType.Advance_PV: //=12,
                    case Constants.FFFunctionBlockType.Basic_PV: //=13,
                    case Constants.FFFunctionBlockType.Discrete_PV: //=14,
                    case Constants.FFFunctionBlockType.Flow_Cal: //=15,
                    case Constants.FFFunctionBlockType.Pressure_Cal_Basic: // =16,
                    case Constants.FFFunctionBlockType.Radarlevel_Cal_Basic: //=17,
                    case Constants.FFFunctionBlockType.Temperature_Cal_Basic: //=18,
                    case Constants.FFFunctionBlockType.DeviceControl: // =19,
                    case Constants.FFFunctionBlockType.OutputSplitter: // =20,
                    case Constants.FFFunctionBlockType.SignalCharacterizer: // =21,
                    case Constants.FFFunctionBlockType.LeadLag: // =22,
                    case Constants.FFFunctionBlockType.DeadTime: //=23,
                    case Constants.FFFunctionBlockType.Integrator: // =24,
                    case Constants.FFFunctionBlockType.Pulse_Input: // =25,
                    case Constants.FFFunctionBlockType.Complex_AO: // =26,
                    case Constants.FFFunctionBlockType.Complex_Do: // =27,
                    case Constants.FFFunctionBlockType.Step_Output_Pid: //=28,
                    case Constants.FFFunctionBlockType.SetpointRampGenerator: //=29,
                    case Constants.FFFunctionBlockType.Arithmetic: //=30,
                    case Constants.FFFunctionBlockType.Calculate_Analog: //=31,
                    case Constants.FFFunctionBlockType.Timer: //=32,
                    case Constants.FFFunctionBlockType.AnalogAlarm: //=33,
                    case Constants.FFFunctionBlockType.DiscreteAlarm: //=34,
                    case Constants.FFFunctionBlockType.Analog_Human_Interface: //=35,
                    case Constants.FFFunctionBlockType.Discrete_Human_Interface: //=36,
                        return 0.1;
                    case Constants.FFFunctionBlockType.MDI:             // =37,
                        return 0.09;
                    case Constants.FFFunctionBlockType.MDO: // =38,
                        return 0.2F;
                    case Constants.FFFunctionBlockType.MAI: //=39,
                        return 0.4;
                    case Constants.FFFunctionBlockType.MAO: // =40,
                        return 0.4;
                    case Constants.FFFunctionBlockType.Resource_Block_2: // =41,
                    case Constants.FFFunctionBlockType.Calculate_Discrete: //=42,
                    case Constants.FFFunctionBlockType.Input_Selector: // =43,
                    case Constants.FFFunctionBlockType.FFB: // =44,
                    case Constants.FFFunctionBlockType.AngCntRateLimit: //  =45,
                    case Constants.FFFunctionBlockType.AngCntScaler: // =46,
                    case Constants.FFFunctionBlockType.AngCntSignalGenerator: //=47,
                    case Constants.FFFunctionBlockType.AngCntSignalSelector: //=48,
                    case Constants.FFFunctionBlockType.AngContFilter: //=49,
                    case Constants.FFFunctionBlockType.AngContLimit: //=50,
                    case Constants.FFFunctionBlockType.AngContRamp: //=51,
                    case Constants.FFFunctionBlockType.LogicalAnd: //=53,
                    case Constants.FFFunctionBlockType.LogicalBidirectionalEdgeTrigger: //= 54,
                    case Constants.FFFunctionBlockType.LogicalBooleanFanInput: //= 55,
                    case Constants.FFFunctionBlockType.LogicalBooleanFanOutput: //= 56,
                    case Constants.FFFunctionBlockType.LogicalMultiplexer: //= 57,
                    case Constants.FFFunctionBlockType.LogicalNegativeEdgeTrigger: //= 58,
                        return 0.1;
                    case Constants.FFFunctionBlockType.LogicalNot: //= 59,
                    case Constants.FFFunctionBlockType.LogicalOr: //= 60,
                        return 0.002F;
                    case Constants.FFFunctionBlockType.LogicalPositiveEdgeTrigger: //= 61,
                    case Constants.FFFunctionBlockType.LogicalResetSetFlipFlop: //= 62,
                    case Constants.FFFunctionBlockType.LogicalSetResetFlipFlop: //= 63,
                    case Constants.FFFunctionBlockType.LogicalTransfer: //= 64,
                    case Constants.FFFunctionBlockType.MathAbsoluteValue: //= 65,
                    case Constants.FFFunctionBlockType.MathAdd: //= 66,
                    case Constants.FFFunctionBlockType.MathComparator: // = 67,
                    case Constants.FFFunctionBlockType.MathDivide: // = 68,
                    case Constants.FFFunctionBlockType.MathMultiply: // = 69,
                    case Constants.FFFunctionBlockType.MathSubtract: //= 70,
                    case Constants.FFFunctionBlockType.TimerCounter: // = 71,
                    case Constants.FFFunctionBlockType.TimerDateTimeEvent: //= 72,
                    case Constants.FFFunctionBlockType.TimerOffDelayTimer: //= 73,
                    case Constants.FFFunctionBlockType.TimerOnDelayTimer: //= 74,
                        return 0.1;
                    case Constants.FFFunctionBlockType.TimerRetentiveTimerFunction: //= 75,
                        return 0.005;
                    case Constants.FFFunctionBlockType.TimerTimedPulseFunction: //= 76
                        return 0.1;
                    //case "AnalogInput":
                    //    case "DiscreteInput":
                    //    case "ManualLoader":
                    //    case "Bias/Gain":
                    //    case "ControlSelector":
                    //    case "Ratio":
                    //    case "AnalogOutput":
                    //    case "DiscreteOutput":
                    //    case "DeviceControl":
                    //    case "OutputSplitter":
                    //        return 2;
                    //    case "PDControl":
                    //    case "PIDControl":
                    //        return 5;
                    //    default:
                    default:
                        return 0.1;
                }
#endif
            }
        }

        #endregion

        public IOBlockType IOBlockType
        {
            get
            {
                if (Pou == null)
                    return IOBlockType.NonIoBlock;
                var pouType = Constants.DDItemId2FFBlockType(Pou.DDItemID);

                switch (pouType)
                {
                    case Constants.FFFunctionBlockType.DiscreteInput:// =37,
                    case Constants.FFFunctionBlockType.AnalogInput:// =37,
                    case Constants.FFFunctionBlockType.MDI:// =37,
                    case Constants.FFFunctionBlockType.Modbus_ReadBit:
                    case Constants.FFFunctionBlockType.Modbus_ReadBits_8:
                    case Constants.FFFunctionBlockType.Modbus_ReadBits_64:
                    case Constants.FFFunctionBlockType.Modbus_ReadRegister:
                    case Constants.FFFunctionBlockType.Modbus_ReadRegisters_8:
                    case Constants.FFFunctionBlockType.Modbus_ReadRegisters_32:
                    case Constants.FFFunctionBlockType.MAI://=39,
                        return IOBlockType.InputBlock;
                    case Constants.FFFunctionBlockType.DiscreteOutput:// =37,
                    case Constants.FFFunctionBlockType.AnalogOutput:// =37,
                    case Constants.FFFunctionBlockType.MDO:// =38,
                    case Constants.FFFunctionBlockType.MAO:// =40,
                    case Constants.FFFunctionBlockType.Modbus_WriteBit:
                    case Constants.FFFunctionBlockType.Modbus_WriteBits_8:
                    case Constants.FFFunctionBlockType.Modbus_WriteBits_64:
                    case Constants.FFFunctionBlockType.Modbus_WriteRegister:
                    case Constants.FFFunctionBlockType.Modbus_WriteRegisters_8:
                    case Constants.FFFunctionBlockType.Modbus_WriteRegisters_32:
                        return Control.IOBlockType.OutputBlock;
                    default:
                        return Control.IOBlockType.NonIoBlock;

                }
            }
        }
        public string Message
        {
            get { return message; }
            set { message = value; }
        }

        [Browsable(false)]
        public override string PouType
        {
            get
            {
                if (pou == null && pouType != "UNKNOWN")
                {
                    pou = BlockDepository.Instance.FunctionBlockDepository.GetBlock(manIdDevId, pouType);
                }
                if (pou != null)
                {
                    pouType = pou.Name;
                }
                return pou != null ? pou.Name : pouType;
            }
            set
            {
                SetType(ManIdDevId, value,value!=TypeName,false);
                if (GoFbdElement != null && GoFbdElement.Editor != null)
                {
                    GoFbdElement.GoFbdEditor.Refresh();
                }
            }
        }

        [Browsable(false)]
        public GoFunctionBlock RelatedGoFunctionBlock
        {
            get { return (GoFunctionBlock)GoFbdElement; }
        }

        [Browsable(false)]
        public string FBName
        {
            get { return TypeName; }
        }

        [Browsable(false)]
        public PouBase FunctionBlock
        {
            get
            {
                var res = BlockDepository.Instance.FunctionBlockDepository.GetBlock(ManIdDevId, FBName);
                if (res == null)
                    res = BlockDepository.Instance.FunctionBlockDepository.GetBlock(FunctionBlockDepository.DefaultManIdDevId, FBName);
                return res;
            }
        }
       

      
        

        [Browsable(false)]
        public override GoFunctionFunctionBlockBase RelatedGoFunctionFunctionBlock
        {
            get { return RelatedGoFunctionBlock; }
        }

       
       
        [Browsable(false)]
        public bool HasAttributes
        {
            get
            {
                if (ActualInstanceVariableManager != null)
                {
                    var att = ActualInstanceVariableManager.FindVariable("Attributes") as Variable;
                    if (att == null || att.TypeName != "DS166")
                        return false;
                    return true;
                }
                return false;
            }
        }

        [Browsable(false)]
        public float PreviousActualExecutionTimeInMillisec
        { get; set; }

        [DynamicBrowsable("HasAttributes")]
        public float ActualExecutionTimeInMilliSec
        {
            get
            {
                if (!HasAttributes)
                    return 0;
                var att = ActualInstanceVariableManager.FindVariable("Attributes") as Variable;
                if (att == null || att.MonitoringValueObj == null && !(att.MonitoringValueObj is StructValue))
                    return 0;
                var svi = att.MonitoringValueObj as StructValue;
                if (svi != null)
                {
                    var sviStr = svi.StructValues["ExecutionTime"].StringValue;
                    if (string.IsNullOrEmpty(sviStr))
                        return 0;
                    var u = uint.Parse(sviStr);
                    return 0;
                }
                return 0;
            }
        }

       

        //[Browsable(false)]
        //public float LastActualExecutionTime
        //{
        //    get;
        //    set;
        //}

        [Browsable(false)]
        public int ExecutionTimeNotChangedCount
        {
            get;
            set;
        }

        //public override string BlockTagForPropertyGrid
        //{
        //    get { return base.BlockTagForPropertyGrid; }
        //    set
        //    {
        //        var oldScheduleItem = ScheduleItem;
        //        base.BlockTagForPropertyGrid = value;
        //        if (oldScheduleItem!=null)
        //        {
        //            try
        //            {
        //                oldScheduleItem.CSSchedule.DeviceScheduleControl.OpenScheduleEditor();
        //                var sce = oldScheduleItem.CSSchedule.DeviceScheduleControl.ScheduleOwner.ScheduleEditor;
        //                sce.UndoManager.PushAction(new ForceSaveAction(sce));
        //                oldScheduleItem.Label = value;
        //            }
        //            catch (Exception e)
        //            {
        //                MainManager.WriteError(e);
        //            }
        //        }
        //    }
        //}

       


        [DisplayName("Block Tag")]
        [CompositeNotPropagate]
        [Browsable(true)]
        public override string BlockTagForPropertyGrid
        {
            get { return base.BlockTagForPropertyGrid; }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length > 32)
                {
                    DialogManager.ShowError("BlockTag Length is not allowed to exceed 32 Characters.");
                    return;
                }
                var oldBlockTag = BlockTag;
                base.BlockTagForPropertyGrid = value;
                BlockDepository.PropagateChangeBlockTagToCSs(TypeName, oldBlockTag, value, new CompositeUndoRedoAction());
            }
        }

       



        public int FFBBaseVarCount
        {
            get
            {
                if (Pou == null || Pou.VariableManager == null)
                    return 0;
                int result = (Pou.VariableManager.FFBBaseVariableCount + 7);
                return result;
            }
        }

        private bool addToFlexibleWrapper = true;

        [Browsable(false)]
        public bool AddToFlexibleWrapper
        {
            get { return addToFlexibleWrapper; }
            set { addToFlexibleWrapper = value; }
        }

        [DynamicBrowsable("IsEmbedBlock")]
        [Logical]
        [DisplayName("AddToFlexibleWrapper")]
        public bool AddToFlexibleWrapperForPropertyGrid
        {
            get { return AddToFlexibleWrapper; }
            set 
            { 
                AddToFlexibleWrapper = value;
            }
        } 

        public override string DisplayTitle
        {
            get
            {
                return InstanceName;
            }
        }
        #endregion

        #region Methods

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            try
            {
                base.AttachTo(fbd, attachType);
                if (InstanceVariableManager != null)
                    InstanceVariableManager.VariableManagerContainer = RelatedVariable;
                if (attachType == AttachType.Paste)
                {
                   
                }
                fbd.BodyFBD.PouBase.NameManager.AddElement(this);

                if (!Main.Migrate.MainManager.Loading )
                    AddScheduleItem();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public bool IsPriorIOType(IOBlockType first, IOBlockType second)
        {
            return (int)first < (int)second;
        }
        public void AddScheduleItem()
        {
            try
            {
                
                if (ImportFromExcel.IsImportFromExcel)
                    return;
               
                if (Pou != null &&
                    (Pou.DDItemID == 2147617520 || Pou.DDItemID == 131376 || Pou.DDItemID == 131313 ||
                     Pou.DDItemID == 131562)) //ResourceBlock HACK
                    return;
               
                

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        public override void Detach()
        {
            base.Detach();
            foreach (FbdInputPin pn in InputPins)
                pn.ContainerFbd = null;

            foreach (FbdOutputPin pn in OutputPins)
                pn.ContainerFbd = null;

            //if (Pou != null && Pou.BlockPouType != BlockPouTypeEnum.StandardFFPou)
            //    DeployedOnDevice = null;
        }

        public override bool Equals(object other)
        {
            var otherFB = other as FbdFunctionBlock;
            if (otherFB == null)
                return false;
            //            return Equals(other.LOcaDisplayTypeName, DisplayTypeName); note:to be checked
            return Equals(otherFB.Guid, Guid);
        }

        public static string MODBUS_MULTIPLICITY_VARNAME = "MB_REG_Count";

        [DisplayName("Multiplicity")]
        public int MultiplicityForPropertyGrid
        {
            get { return Multiplicity; }
            set
            {
                if (InstanceMultipleVar == null)
                    return;

                if (value < InstanceMultipleVar.MinCount || value > InstanceMultipleVar.MaxCount)
                {
                    DialogManager.ShowInfo(
                        "Selected value for Multiplicity is not in \"Acceptable Range\". Please select a value between " +
                        InstanceMultipleVar.MinCount + " and " + InstanceMultipleVar.MaxCount + " and try again.");
                    return;
                }

                Multiplicity = value;
            }
        }

        [Browsable(false)]
        public override int Multiplicity
        {
            get { return base.Multiplicity; }
            set
            {
                base.Multiplicity = value;

                if (base.Multiplicity == value && this.ActualFBInstance != null && this.ActualFBInstance.InstanceVariableManager != null &&
                    this.ActualFBInstance.InstanceVariableManager.FindVariable(MODBUS_MULTIPLICITY_VARNAME) != null)
                {

                    var MB_RegCountVar =
                        this.ActualFBInstance.InstanceVariableManager.FindVariable(MODBUS_MULTIPLICITY_VARNAME);
                    if (MB_RegCountVar != null)
                    {
                        var mb_RegVal =
                            (MB_RegCountVar.InitialValueObj as LiteralValue);
                        if (mb_RegVal == null)
                        {
                            mb_RegVal = new LiteralValue(value);
                        }
                        else
                            mb_RegVal.FValue = value.ToString();

                        MB_RegCountVar.Modified = true;
                        var err = "";
                       
                    }
                }
            }
        }

        public override void SetType(string maniddevid, string newType, bool changeTag, bool forceUpdatePins = false,bool updatePinsOnly = false)
        {
            try
            {
                string oldPouType = PouType;
                pouType = newType;
                PouBase pouBase = !string.IsNullOrEmpty(maniddevid) ? BlockDepository.Instance.FunctionBlockDepository.GetBlock(maniddevid, newType) : BlockDepository.Instance.FunctionBlockDepository[newType];
                if (pouBase == null)
                {
                    return;
                }
                var needUpdatePins = pou != pouBase;
                pou = pouBase;

                if (needUpdatePins || forceUpdatePins )
                    RefreshPinsFromFuncDep(updatePinsOnly);

                if (GoFbdElement != null)
                {
                    RelatedGoFunctionBlock.RelatedFunctionBlock = this;
                    RelatedGoFunctionBlock.Refresh();
                }
                bool shouldsettag = false;
                if (!MainManager.LoadingByNewThread && changeTag && ParentFbd != null)
                {
                    var oldName = BlockTag;
                    if (!string.IsNullOrEmpty(BlockTag) && BlockTag.Length > 3)
                    {
                        string blocktagNoNum = "";
                        for (int w = BlockTag.Length - 1; w >= 0; w--)
                        {
                            if (!Char.IsDigit(BlockTag[w]))
                            {
                                blocktagNoNum = BlockTag.Substring(0, w + 1);
                                break;
                            }
                        }
                        string conflicStr;
                        var manIdDevType = FunctionBlockDepository.DefaultManIdDevId;
                        var blockTagExists = BlockDepository.BlockTagExists(manIdDevType, this, BlockTag, out conflicStr);
                        if ((string.IsNullOrEmpty(oldPouType) || oldPouType.Contains(blocktagNoNum)) && blockTagExists)
                            shouldsettag = true;

                    }
                    if (shouldsettag)
                        BlockTag = ParentFbd.GetNewBlockTag(DisplayTypeName, this);
                    if (!string.IsNullOrEmpty(oldName) && oldName != BlockTag)
                        ParentFbd.BodyFBD.PouBase.NameManager.RenameElement(Naming.NamingElementType.FunctionBlock, oldName, BlockTag, this);
                }
                if (newType == "UNKNOWN")
                {
                    pou = null;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void SetFunctionBlockDevice(string deviceName, HseNetwork hseRoot)
        {
            SetDeployedOnDevice(deviceName, hseRoot);
            if (GoFbdElement != null)
                RelatedGoFunctionBlock.RefreshInstanceName();
        }

        public void RefreshPinsFromFuncDep(bool updateOnly = false)
        {
            try
            {
                if (updateOnly)
                {
                    int inPinIndex = 0;

                    for (int w = InputPins.Count - 1; w >= 0; w--)
                    {
                        try
                        {
                            var inPin = InputPins[w];
                            var searchPin = FunctionBlock.getInputPinByName(inPin.Name);
                            if (searchPin == null)
                            {
                                FunctionBlock.getInputPinByName(inPin.Name);
                            }
                            if (searchPin == null)//A pin should be removed
                            {
                                InputPins.RemoveAt(w);
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }

                    foreach (Variable inVar in FunctionBlock.InputPins)
                    {
                        try
                        {
                            if (getPinByName(inVar.Name) != null)//A pin should be added 
                            {

                            }
                            else
                            //A pin has been added to POUBase should be added to instance
                            {
                                var newInstancePin = new FbdInputPin(ContainerFbd, this, inVar);
                                AddInputPin(inVar, inPinIndex);
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                        inPinIndex++;
                    }
                    
                    //Update OutputPins
                    int outPinIndex = 0;

                    for (int w = OutputPins.Count - 1; w >= 0; w--)
                    {
                        try
                        {
                            var outPin = OutputPins[w];
                            if (FunctionBlock.getOutputPinByName(outPin.Name) == null)//A pin should be removed
                            {
                                OutputPins.RemoveAt(w);
                            }
                        }
                        catch(Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }

                    foreach (Variable outVar in FunctionBlock.OutputPins)
                    {
                        try
                        {
                            if (getPinByName(outVar.Name) != null)//A pin should be added 
                            {

                            }
                            else
                            //A pin has been added to POUBase should be added to instance
                            {
                                var newInstancePin = new FbdOutputPin(ContainerFbd, this, outVar);
                                AddOutputPin(outVar, outPinIndex);
                            }
                            outPinIndex ++;
                        }catch(Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }


                    return;
                }

                InputPins.Clear();
                OutputPins.Clear();
                foreach (Variable pin in FunctionBlock.InputPins)
                {
                    InputPins.Add(new FbdInputPin(ContainerFbd, this, pin));
                }
                foreach (Variable pin in FunctionBlock.OutputPins)
                {
                    OutputPins.Add(new FbdOutputPin(ContainerFbd, this, pin));
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            //foreach (Variable pin in FunctionBlock.InputEvents)
            //{
            //    var fpin = new FbdInputPin(ContainerFbd, this, pin) {IsEvent = true};
            //}

            //foreach (Variable pin in FunctionBlock.OutputEvents)
            //{
            //    var fpin = new FbdOutputPin(ContainerFbd, this, pin) {IsEvent = true};
            //}
        }

        public override void CopyTo(GoFbdElement pGoElement)
        {
            try
            {
                base.CopyTo(pGoElement);
                var dest = (FbdFunctionBlock)pGoElement.FbdElement;
                dest.DeployedDeviceGuid = DeployedDeviceGuid;
                const VarCollection vc = null;
                if (RelatedVariable != null)
                    dest.RelatedVariable = (FBInstance)RelatedVariable.Clone(vc);

                dest.BlockTag = BlockTag;
                dest.Detach();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public override void CopyTo(FbdElement destElem)
        {
            CopyTo(destElem, BlockTag);
        }
        public void CopyTo(FbdElement destElem, string newTag)
        {
            try
            {
                if (destElem == null || !(destElem is FbdFunctionBlock))
                    return;
                var dest = destElem as FbdFunctionBlock;
                dest.BlockTag = newTag;
                base.CopyTo(destElem);
                if (destElem == null)
                    return;
                const VarCollection vc = null;
                if (RelatedVariable != null)
                    dest.RelatedVariable = (FBInstance)RelatedVariable.Clone(vc);

                //dest.Detach();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            if (!CodeAdded)
            {
                STCodeStartLine = currentLineNo;
                STCodeStartColumn = currentColNo;
                STCodeEndLine = currentLineNo;
                STCodeEndColumn = currentColNo + BlockTag.Length;
            }
            return BlockTag;
        }

        private string GetInParamSTCode(bool includeIstanceName)
        {
            string result = "";
            string pinCode;
            string instanceNameStr = "";
            if (includeIstanceName)
                instanceNameStr = BlockTag + ".";
            foreach (FbdInputPin pin in InputPins)
                if (pin.HasInputLink())
                {
                    pinCode = instanceNameStr + pin.GetSTCode(0, 0);
                    if (pinCode.Trim() != "")
                    {
                        pinCode += "\r\n";
                        if (result != "")
                            result = result + "," + pinCode;
                        else
                            result = pinCode;
                    }
                }

            return result;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            STCodeStartLine = currentLineNo;
            STCodeStartColumn = currentColNo;
            //            code = instanceName + "(" + getParamSTCode() + ")";
            //            ExecutionOrderId = ContainerFbd.getExecId(); kourosh
            string code = BlockTag + "(";
            code += GetInParamSTCode(false) + "\r\n";
            code += ");\r\n";
            //         code += getOutParamSTCode(currentLineNo, 0, false);

            var sl = new StringList { Text = code };
            STCodeEndLine = STCodeStartLine + sl.Count - 1;
            if (STCodeEndLine == STCodeEndLine)
                STCodeEndColumn = currentColNo + code.Length;
            else if (sl.Count > 0)
                STCodeEndColumn = STCodeStartLine + sl[sl.Count - 1].Length;
            else
                STCodeEndColumn = STCodeStartColumn;
            CodeAdded = true;
            return code;
        }

        internal override void AddPinsDueToFunctionDeclaration()
        {
            try
            {
                InputPins.Clear();
                OutputPins.Clear();
                if (InstanceVariableManager != null)
                {
                    if (InstanceMultipleVar != null)
                    {
                        InstanceMultipleVar.VarCollection.Collapse();
                        InstanceMultipleVar.VarCollection.Expand();
                    }
                    //if (InstanceVariableManager.MultipleVar.VarCollection.MultiVar != null)
                    //    InstanceVariableManager.AssignRelativeIndex();
                    foreach (VariableBase inputVar in InstanceVariableManager.InputVars/*.SortByRelativeIndex*/)
                    {
                        AddInputPin(inputVar);
                    }
                    //if (InstanceVariableManager.MultipleVar.VarCollection.MultiVar != null)
                    //    InstanceVariableManager.AssignRelativeIndex();
                    foreach (VariableBase outputVar in InstanceVariableManager.OutputVars/*.SortByRelativeIndex*/)
                        AddOutputPin(outputVar);

                    if (InstanceVariableManager.InputEvents != null)
                        foreach (VariableBase inputEvent in InstanceVariableManager.InputEvents)
                            AddOutputPin(inputEvent);

                    if (InstanceVariableManager.OutputEvents != null)
                        foreach (VariableBase outputEvent in InstanceVariableManager.OutputEvents)
                            AddOutputPin(outputEvent);
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal void ApplyRetypeVariable(string pVarName, string pVarType)
        {
            VariableBase v = InstanceVariableManager.FindVariable(pVarName);
            if (v != null)
                v.TypeName = pVarType;
        }

        public override void ApplyRenameVariable(string pOldVarName, string pNewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
            if (string.Equals(pOldVarName, pNewVarName, StringComparison.InvariantCultureIgnoreCase))
                return;
            var mgr = InstanceVariableManager;
            if (mgr != null)
                mgr.RenameVariable(pOldVarName, pNewVarName);
            base.ApplyRenameVariable(pOldVarName, pNewVarName, compAction);
            //VariableBase v = InstanceVariableManager.FindVariable(pOldVarName);
            //v.Name = pNewVarName;
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
            try
            {
                if (Pou == null)
                    return;
                var v = Pou.VariableManager.FindVariable(varName);
                if (v == null)
                    return;
                base.ApplyAddVariable(varName, compAction);
                if (InstanceVariableManager != null)
                    InstanceVariableManager.getVarCollection(v.VarClass).AddVariable(varName, v.TypeName);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
            try
            {
                base.ApplyRemoveVariable(varName, compAction);
                var mgr = InstanceVariableManager;
                if (mgr != null)
                    mgr.RemoveVariable(varName);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e.Message);
            }
        }

        public override List<FbdFunctionBlock> getScheduleGroupItems()
        {
            var result = new List<FbdFunctionBlock> { this };
            return result;
        }

        internal void RefreshInactiveDueToMode()
        {
        }

      
        public bool CheckOnlineDeviceValidity(ref List<string> checkErrors)
        {
               return true;
        }


        #endregion

        #region overrided eventhandlers

        protected override void DoAfterTagChanged()
        {
            if (RelatedGoFunctionBlock != null)
            {
                //                    RelatedGoFunctionBlock.RefreshTags();
                RelatedGoFunctionBlock.RefreshInstanceName();
            }
        }
        //[Browsable(false)]
        //public abstract Block DeviceBlock { get; }
        #endregion

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                var newNode = doc.CreateElement("block");
                AddBasicAttributes(doc, newNode);
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "start-time", StartTime.ToString());
                XmlHandler.AddAttribute(doc, newNode, "data-export", exportData.ToString());
                XmlHandler.AddAttribute(doc, newNode, "event-export", exportEvent.ToString());
                //ke881212      XmlHandler.AddAttribute(doc, newNode, "smart-object", SmartObject.Trim());
                // XmlHandler.AddAttribute(doc, newNode, "smart-object", SmartObject);
                XmlHandler.AddAttribute(doc, newNode, "instanceName", BlockTag);
                XmlHandler.AddAttribute(doc, newNode, "timeTrigger", TimeTrigger.ToString());
                XmlHandler.AddAttribute(doc, newNode, "nextBlockTag", GetNextBlock());
                XmlHandler.AddAttribute(doc, newNode, "isEditedByUser", GetIsEditedByUser().ToString());
                XmlHandler.AddAttribute(doc, newNode, "startTime", StartTime.ToString());
                XmlHandler.AddAttribute(doc, newNode, "lastActualExecutionTime", LastActualExecutionTimeMilliSec.ToString());
                XmlHandler.AddAttribute(doc, newNode, "minNonZeroActualExecutionTimeAssigned", MinNonZeroActualExecutionTimeAssigned.ToString());
                XmlHandler.AddAttribute(doc, newNode, "minNonZeroActualExecutionTime", MinNonZeroActualExecutionTimeMilliSec.ToString());
                XmlHandler.AddAttribute(doc, newNode, "maxActualExecutionTime", MaxActualExecutionTimeMilliSec.ToString());
                XmlHandler.AddAttribute(doc, newNode, "AddToFlexibleWrapper", AddToFlexibleWrapper.ToString());

                XmlHandler.AddAttribute(doc, newNode, "pouType",
                                        Pou != null
                                            ? Pou.PouType.ToString()
                                            : DataTypes.PouType.FunctionBlock.ToString());



                if (Guid != null)
                    XmlHandler.AddAttribute(doc, newNode, "guid", Guid.ToString());
                if (Deployed)
                {
                    try
                    {
                        XmlHandler.AddAttribute(doc, newNode, "valueVersion", ValueVersion.ToString());
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                #region Appearance

                //    SaveAppearance(doc, newNode);

                #endregion

                Fbd.SavePoint(doc, newNode, Location);

                foreach (FbdInputPin pin in InputPins)
                    pin.Save(doc, newNode);
                foreach (FbdOutputPin pin in OutputPins)
                    pin.Save(doc, newNode);

                #region FBInstance Members

                if (DeployedOnDevice != null)
                {
                    newNode.SetAttribute("AssignedTo", DeployedOnDevice.Guid.ToString());
                }
                //if (GuidOnDal != null)
                //{
                //    newNode.SetAttribute("guid-on-dal", GuidOnDal);
                //}
                //if (SmartInstanceGuidOnDal != null)
                //{
                //    newNode.SetAttribute("smart-instance-guid-on-dal", SmartInstanceGuidOnDal);
                //}
                if (ManIdDevId != null)
                {
                    newNode.SetAttribute("man-id-dev-id", ManIdDevId);
                }
                
                //if (InstanceVariableManager!=null)
                //    InstanceVariableManager.StoreTo(doc, newNode);
                //InstanceVariableManager.StoreTo(doc, newNode, false, true);

                #endregion


                parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static FbdFunctionBlock Load(Fbd fbd, XmlNode Node)
        {
            string fbName = "";
            try
            {
                FbdFunctionBlock functionBlock;
                var Multiplicity = 0;
                try
                {
                    var blockTypeName = Node.Attributes.GetNamedItem("typeName").Value;
                    /*if HIST	todo: shahin check				
                                        if (blockTypeName == "PIDControl")
                                            blockTypeName = "PROPORTIONALINTEGRALDERIVATIVE";
                                        var manIdDevType = Node.Attributes.GetNamedItem("man-id-dev-id").Value;
                    */
                    string manIdDevType = null;
                    var instanceNameAttr = Node.Attributes.GetNamedItem("instanceName");
                    var instanceName = "";
                    if (instanceNameAttr != null)
                        instanceName = instanceNameAttr.Value.ToString();
                    //if (blockTypeName.EndsWith(fbd.BodyFBD.PouBase.DisplayName,StringComparison.CurrentCultureIgnoreCase))
                    //{
                    //    MessageBox.Show("Could not load FunctionBlock "+blockTypeName+ "\"" + instanceName +
                    //                    "\" in itself because there would be a Cycle");
                    //    return null;
                    //}
                    functionBlock =
                        new FbdFunctionBlock(manIdDevType, fbd, null, null, blockTypeName, true, instanceName);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return null;
                }
                try
                {
                    fbName = functionBlock.TypeName;
                    functionBlock.LoadBasicAttributes(Node);
                    var multiplicityAttr = Node.Attributes.GetNamedItem("multiplicity");
                    if (multiplicityAttr != null)
                        Multiplicity = int.Parse(multiplicityAttr.Value);
                    if (Node.Attributes.GetNamedItem("timeTrigger") != null)
                        functionBlock.TimeTrigger = Convert.ToBoolean(Node.Attributes.GetNamedItem("timeTrigger").Value);
                    functionBlock.NextBlockTag = Node.Attributes.GetNamedItem("nextBlockTag") != null ? Node.Attributes.GetNamedItem("nextBlockTag").Value : null;

                    functionBlock.IsEditedByUser = Node.Attributes.GetNamedItem("isEditedByUser") != null && Convert.ToBoolean(Node.Attributes.GetNamedItem("isEditedByUser").Value);

                    if (Node.Attributes.GetNamedItem("startTime") != null)
                        functionBlock.StartTime = Convert.ToDouble(Node.Attributes.GetNamedItem("startTime").Value);
                    if (Node.Attributes.GetNamedItem("man-id-dev-id") != null)
                    {
                        functionBlock.manIdDevId = Node.Attributes.GetNamedItem("man-id-dev-id").Value;
                    }
                    if (Node.Attributes.GetNamedItem("lastActualExecutionTime") != null)
                    {
                        functionBlock.LastActualExecutionTimeMilliSec = float.Parse(Node.Attributes.GetNamedItem("lastActualExecutionTime").Value);
                    }

                    if (Node.Attributes.GetNamedItem("minNonZeroActualExecutionTimeAssigned") != null)
                    {
                        functionBlock.MinNonZeroActualExecutionTimeAssigned = bool.Parse(Node.Attributes.GetNamedItem("minNonZeroActualExecutionTimeAssigned").Value);
                    }

                    if (Node.Attributes.GetNamedItem("minNonZeroActualExecutionTime") != null)
                    {
                        functionBlock.LastActualExecutionTimeMilliSec = float.Parse(Node.Attributes.GetNamedItem("minNonZeroActualExecutionTime").Value);
                    }

                    if (Node.Attributes.GetNamedItem("maxActualExecutionTime") != null)
                    {
                        functionBlock.LastActualExecutionTimeMilliSec = float.Parse(Node.Attributes.GetNamedItem("maxActualExecutionTime").Value);
                    }
                  
                    if (Node.Attributes.GetNamedItem("AddToFlexibleWrapper") != null)
                        functionBlock.AddToFlexibleWrapper =bool.Parse(Node.Attributes.GetNamedItem("AddToFlexibleWrapper").Value.ToString());
                    try
                    {
                        var nameElem = Node.Attributes.GetNamedItem("instanceName");
                        if (nameElem != null && !string.IsNullOrEmpty(nameElem.Value))
                            functionBlock.BlockTag = nameElem.Value;
                        else if (functionBlock.ContainerFbd != null)
                        {
                            string newTag =
                                functionBlock.ContainerFbd.GetNewBlockTag( /*functionBlock.ManIdDevId, */
                                    functionBlock.DisplayTypeName, functionBlock);
                            functionBlock.BlockTag = newTag;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    #region FFFBInstance

                    
                   
                    var guidAttr = Node.Attributes.GetNamedItem("guid");
                    if (guidAttr != null)
                    {
                        functionBlock.Guid = guidAttr.Value;
                    }
                    else
                    {
                        functionBlock.Guid = System.Guid.NewGuid().ToString();
                        MainManager.SetShouldForceSaveForCompatibility(true, functionBlock);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                try
                {
                    var relatedVar = fbd.VariableManager.FindVariable(functionBlock.InstanceName) as FBInstance;
                    {
                        var vmNodeFound = false;
                        foreach (XmlElement chldElem in Node.ChildNodes)
                        {
                            if (chldElem.Name == "INTERFACE")
                            {
                                vmNodeFound = true;
                                break;
                            }
                        }
                        VariableManager vm;
                        if (vmNodeFound || relatedVar == null || relatedVar.InstanceVariableManager == null)
                        {
                            vm = new VariableManager(functionBlock.Pou);
                            vm.LoadFrom(Node);
                        }
                        else
                        {
                            vm = relatedVar.InstanceVariableManager.Clone(functionBlock.RelatedVariable, VariableManagerType.Instance);
                        }
                        if (functionBlock.Pou != null)
                        {
                            if (functionBlock.InstanceVariableManager != null)
                                functionBlock.InstanceVariableManager.Import(functionBlock.Pou.VariableManager);
                            if (relatedVar != null)
                                functionBlock.RelatedVariable = relatedVar;
                            //else                                if (functionBlock.InstanceVariableManager != null)
                            if (functionBlock.InstanceVariableManager != null)
                                functionBlock.InstanceVariableManager.ImportValues(vm);
                            if (functionBlock.RelatedVariable != null)
                                functionBlock.RelatedVariable.UpdateFixedVariables();
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                var dataAddressVar = Node.Attributes.GetNamedItem("DataAddress");
                
                var relativeDataAddressVar = Node.Attributes.GetNamedItem("RelativeDataAddress");
                
                
                try
                {
                    if (functionBlock.InstanceVariableManager != null)
                    {
                        if (functionBlock.Pou != null && functionBlock.InstanceVariableManager.Pou.UserDefined)
                            functionBlock.InstanceVariableManager.AddManualParameters(false, functionBlock.Pou);
                        else
                            functionBlock.InstanceVariableManager.RemoveManualParameters(false, functionBlock.Pou);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }

                functionBlock.Multiplicity = Multiplicity;
                    #endregion

                ////ke870410functionBlock.AddFbToVariableManager(tfbd.VariableManager);
                try
                {
                    if (Node.Attributes.GetNamedItem("start-time") != null &&
                        Node.Attributes.GetNamedItem("start-time").Value != null)
                    {
                        functionBlock.StartTime =
                            double.Parse(Node.Attributes.GetNamedItem("start-time").Value);
                    }
                    if (Node.Attributes.GetNamedItem("data-export") != null &&
                        Node.Attributes.GetNamedItem("data-export").Value != null)
                    {
                        functionBlock.exportData = bool.Parse(Node.Attributes.GetNamedItem("data-export").Value);
                    }
                    if (Node.Attributes.GetNamedItem("event-export") != null &&
                        Node.Attributes.GetNamedItem("event-export").Value != null)
                    {
                        functionBlock.exportEvent =
                            bool.Parse(Node.Attributes.GetNamedItem("event-export").Value);
                    }
                    

                   

                    if (Node.Attributes.GetNamedItem("pinSpacing") != null &&
                        Node.Attributes.GetNamedItem("pinSpacing").Value != null)
                    {
                        functionBlock.PinSpacing = float.Parse(Node.Attributes.GetNamedItem("pinSpacing").Value);
                    }

                    functionBlock.ClearInputs();
                    functionBlock.ClearOutputs();


                    
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                var fPosition = new PointF();
                foreach (XmlNode childnode in Node.ChildNodes)
                {
                    try
                    {
                        try
                        {
                            if (childnode.NodeType == XmlNodeType.Element)
                            {
                                if (childnode.Name.ToUpper() == "POSITION")
                                {
                                    fPosition = Fbd.LoadPoint(childnode);
                                    functionBlock.Location = fPosition;
                                }
                                else if ((childnode.Name.ToUpper() == "INPUTVARIABLES"))
                                {
                                    FbdInputPin pin = FbdInputPin.Load(fbd, childnode);
                                    pin.Container = functionBlock;
                                    functionBlock.InputPins.Add(pin);
                                    if (functionBlock.Pou != null &&
                                        functionBlock.Pou.VariableManager.MultipleVar != null && functionBlock.InstanceVariableManager != null)
                                    {
                                        if (functionBlock.InstanceVariableManager != null && functionBlock.InstanceVariableManager.MultipleVar.IsMultipleOf(pin.Name))
                                            functionBlock.InstanceVariableManager.MultipleVar.AddMultiple(pin.Name);
                                    }
                                }
                                else if ((childnode.Name.ToUpper() == "OUTPUTVARIABLES"))
                                {
                                    var pin = FbdOutputPin.Load(fbd, childnode);
                                    functionBlock.OutputPins.Add(pin);
                                    pin.Container = functionBlock;
                                    if (functionBlock.Pou != null &&
                                        functionBlock.InstanceVariableManager != null && functionBlock.InstanceVariableManager.MultipleVar != null)
                                    {
                                        if (functionBlock.InstanceVariableManager != null && functionBlock.InstanceVariableManager.MultipleVar.IsMultipleOf(pin.Name))
                                            functionBlock.InstanceVariableManager.MultipleVar.AddMultiple(pin.Name);
                                    }
                                }
                                else if (childnode.Name.ToUpper() == "DOCUMENTATION")
                                {
                                    functionBlock.Documentation = childnode.Value;
                                }
                                else if (childnode.Name.ToUpper() == "INTERFACE")
                                {
                                }
                            }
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
                if (functionBlock.Pou != null && functionBlock.Pou.Body is BodySFC)
                    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER
                    functionBlock.ApplyAddVariable("RST_SEQ", null);
                functionBlock.Location = fPosition;
                if (functionBlock.InstanceVariableManager != null && functionBlock.InstanceVariableManager.MultipleVar != null)
                {
                    functionBlock.InstanceVariableManager.MultipleVar.VarCollection.Collapse();
                    functionBlock.InstanceVariableManager.MultipleVar.VarCollection.Expand();
                    //functionBlock.InstanceVariableManager.AssignRelativeIndex();
                }
                return functionBlock;
            }
            catch (Exception e)
            {
                DialogManager.ShowError("Error in loading FunctionBlock \"" + fbName + "\"" + e.Message);
                MainManager.WriteError(e);
            }

            return null;
        }

        #endregion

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
        // public PropertyDescriptorCollection PropertiesCache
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

        private bool SetSmartToDAL(string value)
        {
            bool success = true;
           
            return success;
        }


        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg, XmlTreeNode relatedNode)
        {
            var res = base.Find(txt, type, devClass, arg, relatedNode);

            if ((string.IsNullOrEmpty(devClass) || this.DeployedOnDevice == null || this.DeployedOnDevice.Name == devClass) && ( arg == SearchArg.All))
            {
                
            }
            else if (arg == SearchArg.ExecutionOrder)
            {
                if (ExecutionOrderId.ToString() == txt)
                    res.Add(new SearchedBlockInstanceItem(this, relatedNode));
            }
            return res;
        }


       
        [Browsable(false)]
        public override List<VariableBase> getMonitorVars(List<FbdElement> visitedElements)
        {
            //    get
            {
                if (visitedElements.IndexOf(this) < 0)
                    visitedElements.Add(this);
                if (ActualInstanceVariableManager == null)
                    return new List<VariableBase>();
                var vars = ActualInstanceVariableManager.GetInputOutputVars();
                try
                {
                    var blockModeVar = (Variable)ActualBlockModeVariable;
                    if (blockModeVar != null)
                        vars.Add(blockModeVar);
                    if (HasAttributes)
                    {
                        var blockAttrVar = (Variable)ActualInstanceVariableManager.FindVariable("Attributes");
                        vars.Add(blockAttrVar);
                    }
                   
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return vars;
            }
        }

        [Browsable(false)]
        public FbdFunctionBlock FB
        {
            get { return this; }
        }

        [Browsable(false)]
        public uint ChannelCount
        {
            get
            {
                if (Pou == null)
                    return 0;
                var blockType = Constants.DDItemId2FFBlockType(Pou.DDItemID);
                switch (blockType)
                {
                    case Constants.FFFunctionBlockType.AnalogInput:
                    case Constants.FFFunctionBlockType.AnalogOutput:
                    case Constants.FFFunctionBlockType.DiscreteInput:
                    case Constants.FFFunctionBlockType.DiscreteOutput:
                        return 1;
                    case Constants.FFFunctionBlockType.MDI:
                    case Constants.FFFunctionBlockType.MAI:
                        return (uint)OutputPins.Count;
                    case Constants.FFFunctionBlockType.MDO:
                    case Constants.FFFunctionBlockType.MAO:
                        return (uint)InputPins.Count;
                    default:
                        return 0;
                }
            }
        }

        public override void DoBeforeDelete()
        {
            base.DoBeforeDelete();
            var vm = ExistingInstanceVariableManager;
            VariableBase variable = (vm != null) ? vm.getVariableByName("Channel") : null;
            if (variable != null)
            {
                ;// RackView.ChannelRelatedVariable.Remove(variable.InitialValue);
            }
            if (ParentBody != null )
            {
                BlockDepository.PropagateRemoveVariableToBlocks(TypeName,
                                                                BlockTag,
                                                                null);
            }
            RemoveFBFromVariableManager();
          
        }

        [Browsable(false)]
        public BitArray HMIUsedVariableRelativeIndexes
        {
            get
            {
                var res = new BitArray(20000);
                try
                {
                    if (InstanceVariableManager != null)
                        foreach (VariableBase v in InstanceVariableManager.FlatVariables)
                            if ((v.UseInHMI || v.ExportData || v.ExportEvent) && (v.RelativeIndex > 0 && v.RelativeIndex < 100000))
                                res[(int)v.RelativeIndex] = true;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }
        }

        public void UpdateExecutionErrors()
        {

            bool hasExistingExecError = false;
            FBDExecutionErrorElement exsistingFBDExecutionErrorElement = null;
            foreach (FBDErrorElement er in Errors)
            {
                if (er is FBDExecutionErrorElement)
                {
                    exsistingFBDExecutionErrorElement = (FBDExecutionErrorElement)er;
                    break;
                }
            }
            bool hasNewExecutionError = (Pou != null && Pou.UserDefined) && ExecutionTimeNotChangedCount > 5 && !(DeployedOnDevice != null && false);
            if (exsistingFBDExecutionErrorElement == null && hasNewExecutionError)//AddExecError
            {
                var errorDesc = "Block \"" + BlockTag + "\" seems to not execute. ExectutionTime " + LastActualExecutionTimeMilliSec/*ActualExecutionTimeInMilliSec*/ + " is not being changed ";
                var fbdError = new FBDExecutionErrorElement(errorDesc, this);
                var olderrors = new List<ErrorElementBase>();
                var newErrors = new List<ErrorElementBase> { fbdError };
                MainManager.Instance.UpdateErrorUI(olderrors, newErrors);
                AddError(fbdError);
            }
            else if (exsistingFBDExecutionErrorElement != null && !hasNewExecutionError)//Remove execution Error
            {
                var olderrors = new List<ErrorElementBase> { exsistingFBDExecutionErrorElement };
                var newErrors = new List<ErrorElementBase>();
                MainManager.Instance.UpdateErrorUI(olderrors, newErrors);
                Errors.Remove(exsistingFBDExecutionErrorElement);
            }

        }

       
        public bool UsedInHMI
        {
            get
            {
                return false;
            }
        }

        public string UseInHMIDescription
        {
            get
            {
                var res = "";
                return res;
            }
        }

        public FbdFunctionBlock Clone(Fbd newFbd, string newTag)
        {
            var clone = new FbdFunctionBlock(manIdDevId, newFbd, null, DeployedOnDevice, TypeName, true);
            CopyTo(clone, newTag);
            return clone;
        }

        

        public void PrintConnectedBlockInformation()
        {
            MainManager.WriteInfo("");
            MainManager.WriteInfo("Information of " + BlockTag);
            MainManager.WriteInfo("----------------ConnectedLHSBlocks--------------------");
            foreach (var block in ConnectedLHSBlocks)
            {
                if (block is FbdFunctionBlock)
                    MainManager.WriteInfo("\t\t" + (block as FbdFunctionBlock).BlockTag);
            }
            MainManager.WriteInfo("----------------ConnectedRHSBlocks--------------------");
            foreach (var block in ConnectedRHSBlocks)
            {
                if (block is FbdFunctionBlock)
                    MainManager.WriteInfo("\t\t" + (block as FbdFunctionBlock).BlockTag);
            }
            MainManager.WriteInfo("----------------ConnectedLHSPins--------------------");
            foreach (var pin in ConnectedLHSPins)
            {
                MainManager.WriteInfo("\t\t" + pin.Name);
            }

            MainManager.WriteInfo("----------------ConnectedRHSPins--------------------");
            foreach (var pin in ConnectedRHSPins)
            {
                MainManager.WriteInfo("\t\t" + pin.Name);
            }

            MainManager.WriteInfo("----------------InputPins--------------------");
            foreach (var pin in InputPins)
            {
                MainManager.WriteInfo("\t\t" + pin.Name);
            }

            MainManager.WriteInfo("----------------OutputPins--------------------");
            foreach (var pin in OutputPins)
            {
                MainManager.WriteInfo("\t\t" + pin.Name);
            }
        }


    }

    public class UISmartObjectSelectorForCompositeBlock : StringConverter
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


    public class UISmartObjectSelector : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            var standardValues = new List<string>();
            if (context.Instance is object[])
            {
                return new StandardValuesCollection(standardValues.ToArray());
            }
            {
                var fb = (FbdFunctionBlock)context.Instance;
                if (fb.ManIdDevId == null)
                {
                    return new StandardValuesCollection(standardValues.ToArray());
                }
                
                standardValues.Add("N/A");
                return new StandardValuesCollection(standardValues.ToArray());
            }
        }
    }

    public class UISmartInstanceSelector : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            var standardValues = new List<string>();
            if (context.Instance is object[])
            {
                return new StandardValuesCollection(standardValues.ToArray());
            }

            var fb = (FbdFunctionBlock)context.Instance;
            if (fb.ManIdDevId == null)
            {
                return new StandardValuesCollection(standardValues.ToArray());
            }

            var currentFBDFunctionBlock = context.Instance as FbdFunctionBlock;
            
           
            var sObjects = new List<string>();
            

            standardValues.AddRange(sObjects.ToArray());

            return new StandardValuesCollection(standardValues.ToArray());
        }
    }

    public class SmartInstanceSelectorItem
    {
        public string Name;
        public object Tag;
        public SmartInstanceSelectorItem(string itemName, object itemTag)
        {
            Name = itemName;
            Tag = itemTag;
        }
        public override string ToString()
        {
            return Name;
        }


    }

    public class ChannelSelector : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
        GetStandardValues(ITypeDescriptorContext context)
        {
            var standardValues = new List<string>() { "0" };
            {
                var fb = (FbdFunctionBlock)context.Instance;
                if (fb.ManIdDevId == null)
                {
                    return new StandardValuesCollection(standardValues.ToArray());
                }
                var functionBlock = fb;
                if (functionBlock.DeployedOnDevice == null ||
                    !(functionBlock.DeployedOnDevice is GeneralHseDevice))
                {
                    if (functionBlock.DeployedOnDevice == null)
                    {
                        DialogManager.ShowInfo("Please deploy the device before selecting the channel");
                        return new StandardValuesCollection(standardValues.ToArray());
                    }
                }

                
                return new StandardValuesCollection(standardValues.ToArray());
            }
        }
    }

    public class ModbusRTUSelector : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            var standardValues = new List<string>() { "0" };
            {
                var fb = (FbdFunctionBlock)context.Instance;
                if (fb.ManIdDevId == null)
                {
                    return new StandardValuesCollection(standardValues.ToArray());
                }
                var functionBlock = fb;
               
                {
                    if (functionBlock.DeployedOnDevice == null)
                    {
                        DialogManager.ShowInfo("Please deploy the device before selecting the channel");
                        return new StandardValuesCollection(standardValues.ToArray());
                    }
                }
                //var mb = functionBlock.DeployedOnDevice as ModbusGatewayDevice;v
                //if (mb!=null)
                //var freeChannels = MainManager.Instance.ProjectExplorerTree.getFreeChannels(fb);
                //foreach (var channel in freeChannels)
                //{
                //    try
                //    {
                //        string channelText = channel.ChannelAddress;
                //        if (!string.IsNullOrEmpty(channel.Tag))
                //            channelText = channel.Tag + "(" + channelText + ")";

                //        standardValues.Add(channelText);
                //    }
                //    catch (Exception e)
                //    {
                //        MainManager.WriteError(e);
                //    }
                //}
                return new StandardValuesCollection(standardValues.ToArray());
            }

        }
    }

    class ScheduleItemTypeConvertor : StringConverter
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
