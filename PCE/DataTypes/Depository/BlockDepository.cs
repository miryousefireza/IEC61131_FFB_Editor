using System;
using System.Collections;
using System.Collections.Generic;
using DXS.PCE.Builder;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming;
using DXS.PCE.ProgressBarForm;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes.Depository
{
    [Serializable]
    public class BlockDepository
    {
        private static TwoProgressBarManager _propagateProgressManager;
        public static TwoProgressBarManager PropagateProgressManager
        {
            get
            {
                if (_propagateProgressManager == null)
                {
                    _propagateProgressManager = new TwoProgressBarManager();
                    _propagateProgressManager.GetProgressInstanceAndShowIt("Propagate...", false, true);
                }
                return _propagateProgressManager;
            }
        }


        internal static void SetProgressManagerToNull()
        {
            if (_propagateProgressManager != null)
                _propagateProgressManager.Close();
         //   _propagateProgressManager = null;
        }



        private static BlockDepository blockDepository;
        [NonSerialized]
        private NameManagerBase nameManager;

        private GlobalVariableManager globalVariableManager;

        private Hashtable manIdDevIdToFBList = new Hashtable();

        private BlockDepository()
        {
            blockDepository = this;
            globalVariableManager = new GlobalVariableManager();
            AddBasicPous();
            ExpressionParser = new ExpressionParser();
           

            FunctionDepository.OnChange += OnChange;
            FunctionBlockDepository.OnChange += OnChange;
            //CompositeBlockDepository.OnChange += OnChange;
        }


        public static BlockDepository ExistingInstance
        {
            get
            {
                return blockDepository;
            }
        }
        public static BlockDepository Instance
        {
            get
            {
                if (blockDepository == null)
                    blockDepository = new BlockDepository();
                return blockDepository;
            }
        }

        public NameManagerBase NameManager
        {
           get
           {
               return nameManager;
           }
        }

        public POUCollection UserDefinedPous
        {
            get
            {
                var res = new POUCollection();
                foreach (PouBase pou in DefaultDevicePous)
                    if (pou.UserDefined && pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
                        res.Add(pou);
                return res;
            }
        }

        public POUCollection DefaultDevicePous
        {
            get { return (POUCollection) manIdDevIdToFBList[FunctionBlockDepository.DefaultManIdDevId]; }
        }

 
        

       
       

        /*********************mohem*****************************/
        public FunctionBlockDepository FunctionBlockDepository
        {
            get { return FunctionBlockDepository.Instance; }
        }

      
        public FunctionDepository FunctionDepository
        {
            get { return FunctionDepository.Instance; }
        }

        public GlobalVariableManager GlobalVariableManager
        {
            get
            {
                if (globalVariableManager == null)
                    globalVariableManager = new GlobalVariableManager();
                return globalVariableManager;
            }
            set { globalVariableManager = value; }
        }

        public ExpressionParser ExpressionParser { get; set; }

        public Hashtable ManIdDevIdToFBList
        {
            get { return manIdDevIdToFBList; }
            set { manIdDevIdToFBList = value; }
        }

        public PouBase this[string key]
        {
            get
            {
                PouBase pou = FunctionDepository[key] ?? FunctionBlockDepository[key];
                return pou;
            }
        }

        public PouBase this[Body key]
        {
            get
            {
                foreach (POUCollection pous in manIdDevIdToFBList.Values)
                    foreach (PouBase pou in pous)
                    {
                        if (pou.Body == key || key.Parent == pou)
                            return pou;
                    }
                return null;
            }
        }

        public void ClearUserDefinedPous()
        {
            PouBase pou;
            for (int i = DefaultDevicePous.Count - 1; i >= 0; i--)
            {
                pou = DefaultDevicePous[i];
                if (pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock )
                    // pou.UserDefined && (pou.DDItemID > 2000 && pou.DDItemID < 3000))
                    Remove(pou);
            }
        }

        public event TNotifyEvent ChangeEvent;

        public void OnChange(object Sender)
        {
            if (ChangeEvent != null)
            {
                ChangeEvent(this);
            }
        }

        public ArrayList GetVariables(VariableManager variableManger, VariableClass variableClassSet, string type)
        {
            return GetVariables(variableManger, variableClassSet, type, true, true);
        }

        public ArrayList GetVariables(VariableManager variableManger, VariableClass variableClassSet, string type,
                                      bool includeInput, bool includeOutput)
        {
            int i;
            var variables = new ArrayList();

            if (type == "__SFCFB")
            {
                for (i = 0; i < variableManger.FBInstances.Count; i++)
                {
                    variables.Add(variableManger.FBInstances[i].Name);
                }
            }
            else
            {
                for (i = 0; i < variableManger.ImplicitLocalVars.Count; i++)
                {
                    if (variableManger.ImplicitLocalVars[i].Type.Name == type)
                    {
                        variables.Add(variableManger.ImplicitLocalVars[i].Name);
                    }
                }
                if (includeInput)
                    if ((variableClassSet | VariableClass.Input) == variableClassSet)
                    {
                        for (i = 0; i <= variableManger.InputVars.Count - 1; i++)
                        {
                            if (((string.IsNullOrEmpty(type)) ||
                                 TypeManager.Instance.IsTypeCompatible(type,
                                                                       variableManger.InputVars[i].VariableType().Name)))
                            {
                                variables.Add(variableManger.InputVars[i].Name);
                            }
                        }
                    }
                if (includeOutput)
                    if ((variableClassSet | VariableClass.Output) == variableClassSet)
                    {
                        for (i = 0; i <= variableManger.OutputVars.Count - 1; i++)
                        {
                            VariableBase v = variableManger.OutputVars[i];
                            if (((string.IsNullOrEmpty(type)) ||
                                 TypeManager.Instance.IsTypeCompatible(type, v.VariableType().Name)))
                            {
                                variables.Add(v.Name);
                            }
                        }
                    }
                if ((variableClassSet | VariableClass.InOut) == variableClassSet)
                {
                    for (i = 0; i <= variableManger.InOutVars.Count - 1; i++)
                    {
                        if ((string.IsNullOrEmpty(type) ||
                             TypeManager.Instance.IsTypeCompatible(type, variableManger.InOutVars[i].VariableType().Name)))
                        {
                            variables.Add(variableManger.InOutVars[i].Name);
                        }
                    }
                }
                if ((variableClassSet & VariableClass.Local) == VariableClass.Local)
                {
                    for (i = 0; i <= variableManger.LocalVars.Count - 1; i++)
                    {
                        if (((variableManger.LocalVars[i].getVariableKind() == TVariableKind.FunctionBlock) &&
                             (FunctionBlockDepository != null)))
                        {
                            
                        }
                        else
                        {
                            if ((string.IsNullOrEmpty(type) ||
                                 TypeManager.Instance.IsTypeCompatible(type,
                                                                       variableManger.LocalVars[i].VariableType().Name)))
                            {
                                variables.Add(variableManger.LocalVars[i].Name);
                            }
                        }
                    }
                }
                if ((variableClassSet & VariableClass.Extern) == VariableClass.Extern && variableManger.ExternalVars!=null)
                {
                    for (i = 0; i <= variableManger.ExternalVars.Count - 1; i++)
                    {
                        if ((string.IsNullOrEmpty(type) ||
                             TypeManager.Instance.IsTypeCompatible(type,
                                                                   variableManger.ExternalVars[i].VariableType().Name)))
                        {
                            variables.Add(variableManger.ExternalVars[i].Name);
                        }
                    }
                }
                if ((variableClassSet & VariableClass.Data) == VariableClass.Data && variableManger.DataVars != null)
                {
                    for (i = 0; i <= variableManger.DataVars.Count - 1; i++)
                    {
                        if ((string.IsNullOrEmpty(type) ||
                             TypeManager.Instance.IsTypeCompatible(type,
                                                                   variableManger.DataVars[i].VariableType().Name)))
                        {
                            variables.Add(variableManger.DataVars[i].Name);
                        }
                    }
                }
            }
            return variables;
        }

        public void AddBasicPous()
        {
            FunctionBlockDepository.Instance.AddBasicPous();
            FunctionDepository.AddBasicPous();
        }

        public void AddPou(PouBase pPou /*,string manIdDevId*/)
        {
            if (pPou.PouType == PouType.Function)
                FunctionDepository.AddFunction(pPou);
             
            else
                FunctionBlockDepository.AddFB(pPou, FunctionBlockDepository.DefaultManIdDevId);
        }

        public string getPouName(Body body)
        {
            foreach (PouBase pou in UserDefinedPous)
            {
                if (pou.Body == body)
                    return pou.Name;
            }
            string BodyOwnerName;
            FindVariableManager(body, out BodyOwnerName);
            return BodyOwnerName;
        }

        public PouBase GetBlock(string manIdDevId, string blockName)
        {
            var pou = FunctionBlockDepository.GetBlock(manIdDevId, blockName);

            if (pou == null)
            {
                //TODO: Remove bellowline when old projects converted
                pou = FunctionBlockDepository.GetBlock(FunctionBlockDepository.DefaultManIdDevId, blockName) ??  FunctionDepository[blockName]; //??
                

            }
            return pou;
        }

       

        public void Remove(PouBase pou)
        {
            try
            {
                if (DefaultDevicePous!=null)
                    DefaultDevicePous.Remove(pou);
             
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public VariableManager FindVariableManager(Body body, out string pName)
        {
            foreach (PouBase p in FunctionBlockDepository.FarinehFunctionBlocks)
                if (p.Body != null)
                {
                    if (p.Body == body)
                    {
                        pName = p.Name;
                        return p.VariableManager;
                    }
                    foreach (SFCAction ac in p.Actions)
                        if (ac.Body == body)
                        {
                            pName = ac.Name;
                            return ac.VariableManager;
                        }
                    foreach (Transition trans in p.Transitions)
                        if (trans.Body == body)
                        {
                            pName = trans.Name;
                            return trans.VariableManager;
                        }
                }
            pName = "";
            return null;
        }

        public static void PropagateAddVariableToBlocks(string pouName, string newVarName,
                                                        CompositeUndoRedoAction compAction,bool updateProgressInternal=true)
        {
            if (MainManager.Loading)
                return;
            try
            {
                if (pouName == null)
                    return;
                var count = Instance.UserDefinedPous.Count;
                
                if (updateProgressInternal)
                {
                    PropagateProgressManager.SetMainProgress(count);
                }
                PropagateProgressManager.MainTaskName = "\""+newVarName+"\": Propagate Add Variable to Blocks (User Defined)";
                foreach (PouBase ffb in Instance.UserDefinedPous)
                {    if (pouName != ffb.Name)
                    {
                        ffb.ApplyAddParameterToBlockInstances(pouName, newVarName, compAction);
                    }
                    PropagateProgressManager.MainValue++;
                }
                PropagateProgressManager.MainTaskName = "Propagate Add Variable to Blocks (ControlStrategiesRoot)";
               
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                if (updateProgressInternal)
                    SetProgressManagerToNull();
            }
        }

        public static void PropagateUpdateVariableValueToBlocks(string pouName, string newVarName,
                                                                CompositeUndoRedoAction compAction, string varVal)
        {
            if (MainManager.Loading)
                return;
            if (pouName == null)
                return;

            foreach (PouBase ffb in Instance.UserDefinedPous)
                if (pouName == ffb.Name)
                {
                    ffb.ApplyUpdateParameterValueToBlockInstances(pouName, newVarName, compAction, varVal);
                }
         
        }

        public static void PropagateAddFBToBlocks(FBInstance fbi, string pouName)
        {
            try
            {
                if (MainManager.Loading)
                    return;
                if (fbi == null)
                    return;
                var count = Instance.UserDefinedPous.Count;
               
                PropagateProgressManager.SetMainProgress(count);
                PropagateProgressManager.MainTaskName = "Propagate Add FB to Blocks (User Defined)";

                foreach (PouBase ffb in Instance.UserDefinedPous)
                {   if (!pouName.ToLower().Equals(ffb.DisplayName.ToLower()))
                {
                    ffb.ApplyAddFBToBLockInstances(fbi, pouName);
                }
                    PropagateProgressManager.MainValue++;
                }
                PropagateProgressManager.MainTaskName = "Propagate Add FB to Blocks (ControlStrategiesRoot)";
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                SetProgressManagerToNull();
            }

        }


      


        public static void PropagateRemoveVariableToBlocks(string pouName, string deletedVarName,
                                                           CompositeUndoRedoAction compAction,bool updateInternalProgress= true)
        {
            try
            {
                if (pouName == null)
                    return;
                var count = Instance.UserDefinedPous.Count;
             

                if (updateInternalProgress)
                    PropagateProgressManager.SetMainProgress(count);
                PropagateProgressManager.MainTaskName = "\""+deletedVarName+ "\": Propagate Remove Variable From User Defined Pous.";
                PouBase pou = blockDepository.GetBlock(FunctionBlockDepository.DefaultManIdDevId, pouName);
                if (pou != null)
                    pou.RemoveVariableInstance(deletedVarName, compAction);
                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    if (!pouName.ToLower().EndsWith(ffb.Name.ToLower()))
                    {
                        ffb.PropagateRemoveParameterToBlockInstances(pouName, deletedVarName, compAction);
                    }
                    PropagateProgressManager.MainValue++;
                }
                PropagateProgressManager.MainTaskName = "Propagate Remove Variable From Control Strategies.";
               
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                if (updateInternalProgress)
                   SetProgressManagerToNull();
            }

        }

        public static void PropagateRenameVariableToBlocks(string pouName, string oldVarName, string newVarName,
                                                           CompositeUndoRedoAction compAction, bool updateInternalProgress = true)
        {
            if (MainManager.Loading)
                return;
            try
            {
                if (pouName == null)
                    return;
                var pou = blockDepository.GetBlock(FunctionBlockDepository.DefaultManIdDevId, pouName);
                if (pou != null)
                {
                    pou.UpdateVariableInstance(oldVarName, newVarName, compAction);
                }

                var count = Instance.UserDefinedPous.Count;
                
                if (updateInternalProgress)
                {
                    PropagateProgressManager.SetMainProgress(count);
                }
                PropagateProgressManager.MainTaskName = "\""+newVarName+"\": Propagate Rename Variable From User Defined Pous.";

                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    if (!pouName.ToLower().Equals(ffb.DisplayName.ToLower()))
                        ffb.PropagateRenameParameterToBlockInstances(pouName, oldVarName, newVarName, compAction);
                    //ffb.PropagateRenameToExperssions(pouName, oldVarName, newVarName, compAction);
                    //ffb.InternalApplyRenameVariableInstance(oldVarName, newVarName, compAction);
                    PropagateProgressManager.MainValue++;
                }
              

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                if( updateInternalProgress )
                    SetProgressManagerToNull();
            }

        }
        public static void PropagateChangeBlockTagToCSs(string pouName, string oldBlockTag, string newBlockTag,
                                                           CompositeUndoRedoAction compAction)
        {
            if (MainManager.Loading)
                return;
            try
            { 
            if (pouName == null)
                return;
            MainManager.WriteInfo("Updating \"Block References\" For Block with OldTag=\""+oldBlockTag+"\" NewBlockTag="+newBlockTag);
            var pou = blockDepository.GetBlock(FunctionBlockDepository.DefaultManIdDevId, pouName);
            if (pou != null)
            {
                pou.UpdateVariableInstance(oldBlockTag, newBlockTag, compAction);
            }
           
           
            MainManager.WriteInfo("Updating \"Block References\" with OldTag=\""+oldBlockTag+"\" NewBlockTag="+newBlockTag+" Finieshed Successfully");
            
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static void PropagateRenameCSToBlocks(string oldPouName, string newPouName,
                                                                  CompositeUndoRedoAction compAction)
        {
            if (MainManager.Loading)
                return;
            try
            {
                foreach (PouBase ffb in Instance.UserDefinedPous)
                    ffb.PropagateRenamePouToBlockInstances(oldPouName, newPouName);
               

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static void PropagateRenamePouToBlocks(string oldPouName, string newPouName,
                                                                  CompositeUndoRedoAction compAction)
        {
            if (MainManager.Loading)
                return;
            try
            {
                foreach (PouBase ffb in Instance.UserDefinedPous)
                    ffb.PropagateRenamePouToBlockInstances(oldPouName, newPouName);
               

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static void PropagateRemovePouInstanceToBlocks(string blockTag, string pouName)
        {
            if (MainManager.Loading)
                return;
            try
            {
                var count = Instance.UserDefinedPous.Count;
               
                PropagateProgressManager.SetMainProgress(count);
                PropagateProgressManager.MainTaskName = "Propagate Remove From User Defined Pous.";

                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    if (!pouName.ToLower().Equals(ffb.DisplayName.ToLower()))
                    {
                        ffb.ApplyRemoveBlockToPouInstances(blockTag, pouName);
                    }
                    PropagateProgressManager.MainValue++;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                SetProgressManagerToNull();
            }
        }

        public static void PropagateRemovePouToBlocks(string pouName)
        {

            try
            {
                var count = Instance.UserDefinedPous.Count;
              
                PropagateProgressManager.SetMainProgress(count);
                PropagateProgressManager.MainTaskName = "Propagate Remove From User Defined Pous.";
                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    if (!pouName.ToLower().Equals(ffb.DisplayName.ToLower()))
                    {
                        ffb.ApplyRemovePouToBlocks(pouName);
                    }
                    PropagateProgressManager.MainValue++;
                }
                PropagateProgressManager.MainTaskName = "Propagate Remove From Control Strategies.";

               
            }
            finally 
            {
                SetProgressManagerToNull();
            }
        }

        public static void PropagateRemoveSmartinstancestToBlocks(string pouName, string smartObjectName)
        {
            
            
        }

        public static void PropagateRetypeVariableToBlockInstance(string PouName, Variable v, string dtName)
        {
            if (MainManager.Loading)
                return;
            try
            {
                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    if (v != null && ffb.DisplayName != ((VariableManager) v.VariableManager).POUName)
                        ffb.PropagateRetypeParameterToBlockInstances(
                            PouName, v.Name, dtName);
                }
               
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public static List<FBInstance> getFBInstancesRecursive(string PouName)
        {
            var res = new List<FBInstance>();
            try
            {
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }
       
        public static void PropagateRenamePouToBlockInstances(string oldPouName, string newPouName)
        {
            if (MainManager.Loading)
                return;
            try
            {
                foreach (PouBase ffb in Instance.UserDefinedPous)
                {
                    ffb.PropagateRenamePouToBlockInstances(oldPouName, newPouName);
                }
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        

        public static bool BlockTagExists(string ManIDDevId, FbdFunctionFunctionBlockBase fbdFunctionBlock, string blockTag, out string conflictingPouName)
        {
            if (MainManager.Loading)
            {
                conflictingPouName = ""; 
                return false;
            }
           
            conflictingPouName = ""; 
            return false;
        }

        public static bool BlockGuidExists(FbdFunctionBlock fbdFunctionBlock, out FbdFunctionBlock conflictingBlock)
        {
            if (MainManager.Loading)
            {
                conflictingBlock = null; 
                return false;
            }
         
            conflictingBlock = null; 
            return false;
        }

        public static VariableBase getVariableByAddr(VariableAddress variableAddress)
        {
            var pou = Instance.FunctionBlockDepository[variableAddress.RootPouName];
            if (pou==null)
                return null;
            return pou.VariableManager.FindRecursiveByVariableAddr(variableAddress.LocalIDs);
        }

        public void ClearOnClose()
        {
            try
            {
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("Starting BlockDepository.Instance.ClearOnClose");
                    MainManager.WriteInfo("\tStarting NameManager.ClearAll: ");
                } 
                if (NameManager!=null)
                NameManager.ClearAll();
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("\tNameManager.ClearAll Done.");                
                    MainManager.WriteInfo("BlockDepository.Instance.ClearOnClose Done");
                }
                ExpressionParser.ClearOnClose();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
    }
}
