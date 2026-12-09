using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Reflection.Emit;
using System.Windows.Forms;
using DXS.DAL;
#if HIST
#else
using DXS.FieldBus.Foundation.ParameterHandler;
#endif
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using System.Drawing;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public abstract class FbdDeviceBlock : FbdFunctionFunctionBlockBase, IBlockInstance
    {
        protected FbdDeviceBlock(string manIdDevId, Fbd fbd, GoFbdElement relatedGoObject, string pTypeName,
                                 DeviceFarinehType deployedOnDevice)
            : base(manIdDevId, fbd, relatedGoObject, pTypeName)
        {
            DeployedOnDevice = deployedOnDevice;
            ValueVersion = 1;
        }

        public abstract double DefaultExecutionTime { get; }

        private string guid;
        [ReadOnly(true)]
        public string Guid { get{ return guid;} set{ guid = value;} }

        private ulong valueVersion;
        [ReadOnly(true)]
        public ulong ValueVersion
        {
            get { return valueVersion; }
            set { valueVersion = value;}
        }

        public Color EffectiveColor1
        {
            get
            {
                Color res = MainManager.CurrentProject.DefUndeployedColor1;
                if (DeployedOnDevice==null && Pou.BlockPouType == BlockPouTypeEnum.StandardFFPou)
                {
                    res = MainManager.CurrentProject.DefUndeployedColor1;// GoFunctionBlock.Color1;//Color.Gray;
                }
                else
                {
                    if (DeployedOnDevice != null)
                    {
                       res = MainManager.CurrentProject.DefDeployedColor1;// Color.MistyRose;
                    }
                }
                return res;
            }
        }
        [NonSerialized]
        protected DeviceFarinehType deployedOnDeviceCache;
        //[Browsable(false)]
        //public abstract Block DeviceBlock { get; }
        //[NonSerialized]
        private string blockTag;
        private string deviceName;
        [Browsable(false)]
        public string DeviceName
        {
            get
            {
                if (DeployedOnDevice != null)
                     return DeployedOnDevice.DeviceTag;
                return null;
                //else if (deviceName == null)
                //    deviceName = deployedOnDevice == null ? null : deployedOnDevice.NodeName;
                //return deviceName;
            } 
            //set
            //{
            //    deviceName = value;
            //}
        }

        [Browsable(false)]
        public string CopyFromBlockTag { get; set; }
        
        [DisplayName("BlockTag")]
        [CompositeNotPropagate]
        [Browsable(true)]
        public virtual string BlockTagForPropertyGrid
        {
            get { return BlockTag; }
            set 
            {
                SetBlockTag(value, true);
                if (this is FbdFunctionBlock && this.ActualFBInstance != null)
                {
                    AdeptSmartInstanceWithBlockTagChange(this.ActualFBInstance.FullFFBBaseName);

                }
            }
        }

        [Browsable(false)]
        [Editor(typeof(BlockTagEditor), typeof(UITypeEditor))]
        [Logical]
        [Variable]
        [MultipleNotAllowed]
        public override string BlockTag
        {
            get { return blockTag; }
            set 
            {
                SetBlockTag(value, false);
            }
        }

      

        public void SetBlockTag(string value, bool isInteractive)
        {
            try
            {
                SetBlockTag(value, isInteractive, false);
                if (!string.IsNullOrEmpty(value) && DeployedOnDevice != null && this is FbdFunctionBlock)
                    ((FbdFunctionBlock)this).AddScheduleItem();

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public void AdeptSmartInstanceWithBlockTagChange(string value)
        {
        }
        public void SetBlockTag(string value, bool isInteractive, bool forceAddvar)
        {
            var renamed = false;
            try
            {
                if (relatedVariable==null && ContainerFbd != null && ContainerFbd.VariableManager.FindVariable(value) != null && ContainerFbd.VariableManager.FindVariable(value) is FBInstance)
                {
                    relatedVariable = (FBInstance) ContainerFbd.VariableManager.FindVariable(value);
                }
                
                bool blockTagExists = !isInteractive ?false: ContainerFbd != null && ContainerFbd.BlockTagExists(ManIdDevId, value, this);
                var namingStructureType = StructureType.Pou;
                
                string additionalInfo = "";
                bool nameValid = !isInteractive ? true : NameValidityChecker.IsValidUnreservedName(value, null, namingStructureType,out additionalInfo);
                bool variableConflict = !isInteractive ? false: (ContainerFbd != null && ContainerFbd.VariableManager.FindVariable(value) != null && ContainerFbd.VariableManager.FindVariable(value) != relatedVariable);
               // NameValidityChecker.
               
                if (!nameValid || variableConflict || (blockTagExists))
                {
                    return;
                }
                var conflictingBlockDesc="";
                if (ContainerFbd != null && ContainerFbd.BlockTagExists(ManIdDevId, value, this, out conflictingBlockDesc))
                {
                    var cSName = "";
                       Main.Migrate.MainManager.WriteError(cSName+ParentBody.PouBase.Name + ": Block Tag \"" + value + "\" already exists (" + conflictingBlockDesc + ")");
                    return;
                }
                try
                {
                    var oldRelatedVar = RelatedVariable;
                    blockTag = value;
                    if (!forceAddvar && oldRelatedVar != null && oldRelatedVar.Name != value)
                    {
                        string oldName = oldRelatedVar.Name;
                        oldRelatedVar.Name = value;
                        if (IsInactive &&!MainManager.LoadListPrioritySuccessful && ParentBody != null)
                            BlockDepository.PropagateRenameVariableToBlocks(ParentBody.PouBase.DisplayName, oldName, value, new UndoRedo.CompositeUndoRedoAction());

                        if (ParentBody != null && isInteractive && ParentBody.PouBase.NameManager!=null)
                            renamed = ParentBody.PouBase.NameManager.RenameElement( NamingElementType.FunctionBlock, oldName, value, this);

                    }
                    else if (ContainerFbd != null && value != ""&&!ParentBody.PouBase.Loading)
                    {
                        AddFbToVariableManager(ContainerFbd.VariableManager);
                        if (oldRelatedVar!=null)
                            RelatedVariable.InstanceVariableManager.ImportValues(oldRelatedVar.InstanceVariableManager);
                    //    BlockDepository.PropagateAddVariableToBlocks(TypeName,  value, new CompositeUndoRedoAction());
                    }

                    if (GoFunctionFunctionBlockBase != null)
                        GoFunctionFunctionBlockBase.RefreshInstanceName();
                   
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
            finally
            {
                if (isInteractive && !renamed)
                    MainManager.WriteError(value + " is not a valid blockTag");
            }
            return;
        }

      //  [NonSerialized]
        private FBInstance relatedVariable;

        //[Browsable(false)]
        //DeviceFarinehType DeployedOnDevice { get; set; }
        [Browsable(false)]
        public FBInstance RelatedVariable
        {
            get
            {
                try
                {
                    if (relatedVariable == null && VariableManager != null && !string.IsNullOrEmpty(BlockTag))
                    {
                        var v = (FBInstance)VariableManager.FindVariable(BlockTag);
                        if (v != null)
                            RelatedVariable = v;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(ParentBody.PouBase.Name+"."+ blockTag,e);
                }
                return relatedVariable;
            }
            set
            {
                try
                {
                    relatedVariable = value;
                    if (InstanceVariableManager!= null)
                        InstanceVariableManager.VariableManagerContainer = relatedVariable;
                    if (relatedVariable != null)
                        try
                        {
                            var vm = relatedVariable.InstanceVariableManager;
                            if (vm == null)
                                return;
                            if (vm.MultipleVar != null && relatedVariable != null)
                            {
                                //relatedVariable.InstanceVariableManager.InputVars.Collapse();
                                relatedVariable.InstanceVariableManager.MultipleVar.Multiplicity =
                                    relatedVariable.InstanceVariableManager.NonEIInputPins.Count;
                                if (relatedVariable != null && InstanceMultipleVar != null && InstanceMultipleVar.Multiplicity>0)
                                {
                                    InstanceMultipleVar.VarCollection.Collapse();
                                    InstanceMultipleVar.VarCollection.Expand();
                                    //if (relatedVariable.InstanceVariableManager.MultipleVar.VarCollection.MultiVar != null)
                                    //    relatedVariable.InstanceVariableManager.AssignRelativeIndex();
                                }
                            }
                            if (RelatedVariable != null)
                                RelatedVariable.RelatedBlock = this;
                            UpdateMultiVar();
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
        }

        private Guid deployedOnDeviceGuid = System.Guid.Empty;

        [Browsable(false)]
        public Guid DeployedDeviceGuid
        {
            get { return deployedOnDeviceGuid; }
            set { deployedOnDeviceGuid = value; }
        }
        [Browsable(false)]
        public virtual DeviceFarinehType DeployedOnDevice
        {
            get
            {
                return null;
            }
            set
            {
                try
                {
                    if (deployedOnDeviceCache == value)
                        return;
                    if (value != null)
                        deployedOnDeviceGuid = value.Guid;
                    else
                        deployedOnDeviceGuid = System.Guid.Empty;
                    deployedOnDeviceCache = value;
                    if (deployedOnDeviceCache != null)
                    {
                        if (Pou != null && Pou.UserDefined)
                            ManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                        else
                            ManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                    }
                    if (ContainerFbd != null && ContainerFbd.BodyFBD.PouBase.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
                    {
                        deviceGuid = null;
                        if (InstanceVariableManager != null)
                            InstanceVariableManager.RemoveFixedVariables();
                        return;
                    }
                    if (!IsDetached)
                        UpdateUIDuetoDeployedChanged();
                    if (value == null) return;

                    //DeviceName = value.NodeName;
                    if (RelatedVariable != null)
                        RelatedVariable.UpdateFixedVariables();
                    //if (this.GoFbdEditorBase!=null &&this is FbdFunctionBlock)
                    //{
                    //    var fb = this as FbdFunctionBlock;                   
                    //    if (fb.ScheduleItem != null)
                    //        fb.ScheduleItem.Delete();
                    //    ScheduleCollection.Instance.DeployedFbdFunctionBlock(fb,null);
                    //    //fb.AddScheduleItem();
                    //}
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public bool isNewBlock = false;
        public bool IsNewBlock
        {
            get
            {
                return isNewBlock;
            }
            set
            {
                isNewBlock = value;
            }
        }
        [Browsable(false)]
        public virtual DeviceFarinehType DeployedOnDeviceInteractive
        {
            get { return DeployedOnDevice; }
            set
            {
                DeployedOnDevice = value;
                if (value != null)
                {
                    if (Pou != null && Pou.UserDefined)
                        ManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                    else
                        ManIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                    IsNewBlock = true;
                }
            
            if (this.GoFbdEditorBase != null )
                {
               //     foreach (var fbitem in this.getScheduleGroupItems())
                    var fbitem = this;
                    {
                        var fb = fbitem as FbdFunctionBlock;

                      
                        var compositeUndoRedoAction = new CompositeUndoRedoAction();
                     
                    }
                   
                }
            }
        }

        private double startTime;
        protected InstanceVariableManager LoadedVariableValues;

        [ToBeSaved]
        public double StartTime
        {
            get
            {
                //if (startTime < 100)
                //    startTime = 100;
                return startTime;
            }
            set
            {
                //if (value<100)
                //    return;
                startTime = value;
            }
        }
        public void SetDeployedInteractive(DeviceFarinehType deviceFarinehType, CompositeUndoRedoAction undoRedoAction)
        {
                      

            var fb = this as FbdFunctionBlock;
            var prevDeployedOnDevice = this.deployedOnDeviceCache;
            if (prevDeployedOnDevice != null && prevDeployedOnDevice != deviceFarinehType && fb != null)
            {
            }
            DeployedOnDevice = deviceFarinehType;

            if (deviceFarinehType != null && string.IsNullOrEmpty(Guid))
                Guid = System.Guid.NewGuid().ToString();
            
           
           
           DesktopManager.ShowEditor(this.ParentBody.GetPage());
        }

        protected override void DoAfterGofbdElementSet()
        {            
            base.DoAfterTagChanged();
            UpdateUIDuetoDeployedChanged();
        }

        public void UpdateUIDuetoDeployedChanged()
        {
            DeviceFarinehType value = deployedOnDeviceCache;
            if (GoFunctionFunctionBlockBase == null || GoFunctionFunctionBlockBase.FBDFunctionFunctionBlockBase != this)
                return;
            if (value == null && Pou != null && Pou.BlockPouType == BlockPouTypeEnum.StandardFFPou)
            {
                deviceGuid = null;
            }
            else
            {
                if (value != null)
                {
                    deviceGuid = value.Guid;
                }
            }
            Color1 = EffectiveColor1;
            if (RelatedGoFunctionFunctionBlock != null)
            {
                RelatedGoFunctionFunctionBlock.RefreshInstanceName();
            }
        }

        //[Browsable(false)]
        //public abstract Block DeviceBlock { get; }

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            try
            {
                base.AttachTo(fbd, attachType);
                var block = (BlockTag == null) ? null : fbd.getBlock(BlockTag);
                var newName = "";
                switch (attachType)
                {
                   
                    case AttachType.Paste:
                        if (MainManager.ClipboardElementType != ClipboardElementType.Cut)
                        {
                            newName = fbd.GetNewBlockTag(DisplayTypeName, this);
                            SetBlockTag(newName, false, true);
                        }
                        break;
                    case AttachType.LoadElement:
                        if (block == null || !block.Equals(this))
                        {
                            newName = fbd.GetNewBlockTag(DisplayTypeName, this);
                            SetBlockTag(newName, false, true);
                        }
                        break;
                }


                foreach (FbdInputPin pn in InputPins)
                    pn.AttachTo(fbd, attachType);

                foreach (FbdOutputPin pn in OutputPins)
                    pn.AttachTo(fbd, attachType);

                if (RelatedVariable != null)
                {
                    RelatedVariable.Attach(ParentFbd.VariableManager.FBInstances);
                }
                if (RelatedVariable != null)
                    RelatedVariable.RelatedBlock = this;
                if (InstanceMultipleVar != null && InstanceMultipleVar.Multiplicity>0)
                    SetIOPinMultipleCount( InstanceMultipleVar);
                    
                if (fbd.Elements.IndexOf(this) >= 0)
                {
                    //Error
                }
                else
                    fbd.Elements.Add(this);
               
                //setting deployed on device if the action is cut
                var editor = (ContainerFbd != null)?ContainerFbd.BodyFBD.Editor: null;
                if (editor != null)
                    if (editor.ClipboardElementType == ClipboardElementType.Cut)
                    {
                        var devices = MainManager.Instance.ProjectExplorerTree.HSEDevices;
                        
                    }
            

                if (DeployedOnDevice != null)
                    ReloadContainerRelatedAppearance();
                UpdateUIDuetoDeployedChanged();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        
        [Browsable(false)]
        public FBInstance ActualFBInstance
        {
            get
            {
                if (GoFunctionFunctionBlockBase == null || GoFunctionFunctionBlockBase.GoFbdEditor == null ||
                    GoFunctionFunctionBlockBase.GoFbdEditor.BlockInstance == null || GoFunctionFunctionBlockBase.GoFbdEditor.BlockInstance.InstanceVariableManager.FindVariable(BlockTag) == null)
                    return RelatedVariable;
                return
                    (FBInstance)
                    GoFunctionFunctionBlockBase.GoFbdEditor.BlockInstance.InstanceVariableManager.FindVariable(BlockTag);
            }
        }
   
        [Browsable(false)]
        public VariableManager ActualInstanceVariableManager
        {
            get
            {
                if (ActualFBInstance != null && ActualFBInstance.InstanceVariableManager != null)
                    return ActualFBInstance.InstanceVariableManager;
                return InstanceVariableManager; //KE: Hack by ke replaced from Null to this
            }
        }
        
        [Browsable(false)]
        public string InstanceName
        {
            get { return BlockTag; }
            set { BlockTag = value; }
        }

        //[Browsable(false)]
        //public override bool IsInComposite
        //{
        //    get
        //    {
        //        return ParentBody != null && ParentBody.PouBase != null &&
        //               ParentBody.PouBase.PouType == DataTypes.PouType.Composite;
        //    }
        //}

        //[Browsable(false)]
        //public override bool IsInCompositeTampelate
        //{
        //    get
        //    {

        //        return IsInComposite && (ParentBody is DXS.PCE.Composite.BodyComposite); 
        //    }
        //}

        //[Browsable(false)]
        //public override bool IsNotInCompositeTampelate
        //{
        //    get { return !IsInCompositeTampelate; }
        //}
       
        [Browsable(false)]
        public PouFarinehType PouFarinehTypeForDeployed
        {
            get
            {
                     return PouFarinehType;
            }
        }

        [Browsable(false)]
        public string MainPouName
        {
            get
            {
                if (PouFarinehTypeForDeployed == null)
                    return "";
               return PouFarinehTypeForDeployed.PouName;
            }
        }

        //[DynamicBrowsable("IsInComposite")]
        //public string CompositeBlockTag
        //{
        //    get
        //    {
        //        string res = this.BlockTag;

        //        try
        //        {
        //            if (this.ParentBody.EditorBase == null || ParentBody.EditorBase.BlockInstance==null)
        //                return BlockTag;
        //            if (ParentBody.EditorBase.BlockInstance.POU.PouType != DataTypes.PouType.Composite)
        //                return BlockTag;
        //            //var compositePou = ParentBody.EditorBase.BlockInstance.POU.PouType;
        //            var containingComposite = ParentBody.EditorBase.BlockInstance.RelatedBlock as Composite.CompositeBlock;
        //            if (containingComposite==null||!(containingComposite.TemplateTag_InstanceTag.ContainsKey(BlockTag)))
        //                return BlockTag;
        //            res = containingComposite.InstanceName + "_" + containingComposite.TemplateTag_InstanceTag[BlockTag];
        //        }
        //        catch (Exception e)
        //        {
        //            MainManager.WriteError(e);
        //        }
        //        return res;
        //    }
        //}

        [Graphical]
        [Logical]
        [Variable]
        [Browsable(false)]
        public override string Name
        {
            get { return InstanceName; }
            set { InstanceName = value; }
        }
        
//        [Browsable(false)]
        [Browsable(false)]
        public InstanceVariableManager ExistingInstanceVariableManager
        {
            get
            {
                if (RelatedVariable != null)
                {
                    return RelatedVariable.ExistingInstanceVariableManager;

                }
                return null;
            }
        }

        [Browsable(false)]
        public InstanceVariableManager InstanceVariableManager
        {
            get
            {
                try
                {
                    if (RelatedVariable == null)
                    {
                        if (ContainerVariableManager == null)
                            return null;
                        AddFbToVariableManager(ContainerVariableManager);
                    }
                    if (RelatedVariable != null)
                        return RelatedVariable.InstanceVariableManager;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return null;
            }
        }

        public override void AddFbToVariableManager(VariableManager pVariableManager)
        {
            try
            {
                if (string.IsNullOrEmpty(blockTag))
                    return;
                if (pVariableManager.FindVariable(blockTag) != null)
                {
                    RelatedVariable = (FBInstance)pVariableManager.FindVariable(blockTag);
                    //if (RelatedVariable != null)
                    //    RelatedVariable.Persistent = false;
                    return;
                }
                VarCollection parent;
                parent = pVariableManager.FBInstances;

                var fbi = Pou != null ? new FBInstance(parent, blockTag, /*DisplayName*/Pou.DisplayName, this) : new FBInstance(parent, blockTag, TypeName, this);
                //fbi.Persistent = false;
                //BlockDepository.PropagateAddVariableToBlocks(POU, pInstanceName);
                parent.Add(fbi);
                //if (fbi.InstanceVariableManager.FBInstances.Count>0)
                //fvName = ((FBInstance)fbi.InstanceVariableManager.FBInstances[0]).FullFFBBaseName;
                fbi.VarCollection = parent;
                if (/*Pou != null ||*/ ParentBody.PouBase!=null /*&& Pou.Body == null*/)
                {
                    var pou1 = ParentBody.PouBase;
               //     BlockDepository.PropagateAddFBToBlocks(fbi, pou1.DisplayName/*ParentBody.PouBase.DisplayName*/);
                }
                relatedVariable = fbi;
                UpdateMultiVar();
                //CompleteInstanceVMLoad(this,relatedVariable);
                //     fbi.VarCollection.Add(fbi);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void UpdateMultiVar()
        {
            try
            {
                foreach (var pin in NonEIInputPins)
                {
                    if (Pou != null &&
                        Pou.VariableManager.MultipleVar != null && InstanceVariableManager != null)
                    {
                        if (InstanceVariableManager != null && InstanceVariableManager.MultipleVar.IsMultipleOf(pin.Name))
                            InstanceVariableManager.MultipleVar.AddMultiple(pin.Name);
                    }
                }                
                if (Pou != null && InstanceVariableManager != null && InstanceVariableManager.MultipleVar!=null)
                {
                    InstanceVariableManager.MultipleVar.VarCollection.Collapse();
                    InstanceVariableManager.MultipleVar.VarCollection.Expand();
                    //if (InstanceVariableManager.MultipleVar.VarCollection.MultiVar != null)
                    //    InstanceVariableManager.AssignRelativeIndex();
                }
                             }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RemoveFBFromVariableManager()
        {
            if (ParentFbd != null)
            {
                ParentFbd.VariableManager.Delete(blockTag);
                //BlockDepository.PropagateRemoveVariableToBlocks(POU, blockTag);
                BlockDepository.PropagateRemovePouInstanceToBlocks(blockTag, ContainerFbd.ParentBody.PouBase.DisplayName);
                relatedVariable = null;
            }
        }

        [Browsable(false)]
        internal Variable InstanceMultipleVar
        {
            get
            {
                return InstanceVariableManager!=null?InstanceVariableManager.MultipleVar:null;
            }
        }

        [Browsable(false)]
        internal Variable PouMultipleVar
        {
            get
            {
                if (Pou==null)
                    return null;
                return Pou.VariableManager.MultipleVar;
            }
        }
        internal void UpdateGoBlockMultiplocity()
        {
            if (InstanceMultipleVar==null)
                return;
            
            setMultipleIOCount(InstanceMultipleVar.Multiplicity);
        }
        private void setMultipleIOCount(int value)
        {
            try
            {
                if (value > InstanceMultipleVar.MaxCount || value < InstanceMultipleVar.MinCount )
                    return;
                if (GoFbdElement != null && GoFbdElement.GoFbdEditor!=null)
                {
                    GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
                }
                
                //InstanceVariableManager.SetVariableInputCount(value);
                InstanceMultipleVar.VarCollection.SetVariableInputCount(value);
                UpdateBlockIOPinsDueToVars(InstanceMultipleVar.VarCollection);
            //    UpdateBlockIOPinsDueToVars(InstanceMultipleVar.VarCollection);

                if (GoFbdElement != null && GoFbdElement.GoFbdEditor!=null)
                    GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public abstract List<FbdFunctionBlock> getScheduleGroupItems();
        public void SetDeployedOnDevice(string pdeviceName, HseNetwork hseRoot)
        {
            DeviceFarinehType device = null;
            if (!DeviceName.Equals("unassigned"))
            {
                var allDevices = hseRoot.Node.Nodes;
                foreach (XmlTreeNode cur in allDevices)
                {
                    if (cur.Tag is DeviceFarinehType)
                    {
                        var dev = (DeviceFarinehType)cur.Tag;
                        if (dev.NodeName != null && dev.NodeName.Equals(pdeviceName))
                        {
                            device = dev;
                            break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(Guid ))
                    Guid = System.Guid.NewGuid().ToString();
                if (device != null && device.CanBeAssignedTo(Pou.DDItemID))
                    DeployedOnDevice = device;
            }
            else
                DeployedOnDevice = null;
        }


        public bool IsFlexibleFunctionBlock()
        {
            var res = false;
            try
            {
                res =(DeployedOnDevice == null)  && Pou.DDItemID >= 2000 && Pou.DDItemID <= 3000;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        public override bool CheckForCopy()
        {
            var res = base.CheckForCopy();
            if (Pou != null && (this is FbdFunctionBlock &&
                      !(Pou.VariableManager.SimilarTo(
                           InstanceVariableManager))))
            {
                var vm = InstanceVariableManager;
                if (InstanceVariableManager != null)
                {
                    InstanceVariableManager.Import(pou.VariableManager);
                    InstanceVariableManager.ImportValues(vm);
                }
            }
            return res;
        }

        public override bool Check()
        {
            bool res = true;
            try {
                res = base.Check();
                if (Pou != null && (this is FbdFunctionBlock &&
                          !(Pou.VariableManager.SimilarTo(
                               InstanceVariableManager))))
                {
                    var vm = InstanceVariableManager;
                    //if (InstanceVariableManager != null)
                    //{
                    //    InstanceVariableManager.Import(pou.VariableManager);
                    //    InstanceVariableManager.ImportValues(vm);
                    //}
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        public override string Description
        {
            get { return BlockTag; }
        }

        public override void CopyTo(FbdElement DestElement)
        {
            try
            {
                base.CopyTo(DestElement);

                if (!(DestElement is FbdDeviceBlock))
                    return;                
                var dest = (FbdDeviceBlock)DestElement;
                dest.Guid = System.Guid.NewGuid().ToString();
                dest.ValueVersion = ValueVersion;
                dest.Multiplicity = Multiplicity;
                //if(DeviceName != null)
                dest.DeployedDeviceGuid = DeployedDeviceGuid;
                //    dest.DeviceName = DeviceName;
                if(DeployedOnDevice != null)
                    dest.DeployedOnDevice = DeployedOnDevice;
                if (RelatedVariable != null&&dest.InstanceVariableManager == null)
                    //{
                    //    var vc = new VarCollection(null as VariableManagerBase, VariableClass.FunctionBock);
                    //    var relatedVarCopy = (FBInstance)RelatedVariable.Clone(vc);
                    ////    if (dest.InstanceVariableManager != null)
                    //        dest.RelatedVariable = relatedVarCopy;

                    //}
                    //else
                    //if (dest.RelatedVariable==null)
                    //    dest.RelatedVariable= (FBInstance) RelatedVariable.Clone(this.RelatedVariable.VarCollection);
                    if (dest.InstanceVariableManager != null)
                    {
                        dest.InstanceVariableManager.ImportValues(InstanceVariableManager);
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        //[Browsable(false)]
        //public int VariableInputCount
        //{
        //    get
        //    {
        //        if (InstanceVariableManager.InputVars.MultiVar == null)
        //            return 0;
        //        return InstanceVariableManager.InputVars.MultiVar.Multiplicity;
        //    }
        //}
        public string GetNextBlock()
        {
            try
            {
               
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        public override string GetPinVariable(FBDPin pin)
        {
            return ActualFBInstance.InstanceVariableManager.FindVariable(pin.Name).DisplayMonitoringValue;
        }
        [Browsable(false)]
        public override FbdDeviceBlock ContainingDeviceBlock
        {
            get { return this; }
        }
        [DynamicBrowsable("IsMultiple")]
        public override int Multiplicity
        {
            get
            {
                if (InstanceVariableManager!=null && InstanceMultipleVar != null )
                    return InstanceMultipleVar.Multiplicity;

                if (Pou != null && PouMultipleVar != null)
                {
                    return PouMultipleVar.Multiplicity;
                }
                return 0;
            }
            set
            {
                if (InstanceMultipleVar==null || value > InstanceMultipleVar.MaxCount || value < InstanceMultipleVar.MinCount)
                    return;
                if (value > PouMultipleVar.MaxCount || value < PouMultipleVar.MinCount)
                    return;
                if (InstanceVariableManager != null && InstanceMultipleVar != null)
                    InstanceMultipleVar.Multiplicity = value;
                setMultipleIOCount(value);
            }
        }

        [Browsable(false)]
        public override bool IsMultiple
        {
            get
            {
                return InstanceMultipleVar != null || PouMultipleVar!=null;
            }
        }

        protected static void CompleteInstanceVMLoad(FbdDeviceBlock functionBlock, FBInstance relatedVar)
        {
            try
            {
                if (functionBlock.Pou==null||functionBlock.Pou.Loading)
                    return;
                //if (functionBlock.InstanceVariableManager != null)
                functionBlock.InstanceVariableManager.Import(functionBlock.Pou.VariableManager);
                if (functionBlock.LoadedVariableValues != null)
                    functionBlock.InstanceVariableManager.ImportValues(functionBlock.LoadedVariableValues);
                var variable = (Variable)functionBlock.InstanceVariableManager.FindVariable("CHANNEL");
                if (relatedVar != null)
                    functionBlock.RelatedVariable = relatedVar;
                //else                                if (functionBlock.InstanceVariableManager != null)
                //if (functionBlock.InstanceVariableManager != null)
                //    functionBlock.InstanceVariableManager.ImportValues(vm);
                if (functionBlock.RelatedVariable!=null)
                    functionBlock.RelatedVariable.UpdateFixedVariables();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

      

       

    }
}
