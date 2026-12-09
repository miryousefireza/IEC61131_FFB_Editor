using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Documents;
using DXS.PCE.FFD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.DataTypes.Depository
{
    public class FunctionBlockDepository
    {
        private static FunctionBlockDepository instance;
        public static FunctionBlockDepository Instance
        {
            get
            {
                if (instance==null)
                    instance = new FunctionBlockDepository();
                return instance;
            }
        }

        public POUCollection farinehStandardFunctionBlocksCache;

        public static string DefaultManIdDevId
        {
            get { return "FFFFFFFFFF"; }
        }

    

        public Hashtable manIdDevIdToFBList
        {
            get
            {
                if (BlockDepository.Instance == null)
                    return null;
                return BlockDepository.Instance.ManIdDevIdToFBList;
            }
        }
       
        public PouBase this[string key]
        {
            get
            {
                try
                {
                    string displayName = key;
                    //int openParanthesisLocation=displayName.IndexOf('(');
                    //if (openParanthesisLocation != -1)
                    //{
                    //    displayName = displayName.Remove(openParanthesisLocation);
                    //    displayName = displayName.Replace(" ", "");
                    //}
                    if (displayName.Length >= DataType.BRAND_NAME.Length && displayName.Substring(0, DataType.BRAND_NAME.Length) == DataType.BRAND_NAME + "")
                    {
                        displayName = displayName.Remove(0, 9);
                    }
#if DictioryVarCollection
                    var newpou = FarinehFunctionBlocks[displayName];
                    if (newpou != null)
                        return newpou;
                    if (manIdDevIdToFBList.ContainsKey(ModbusV1ManIdDevId))
                    {
                        var col = (POUCollection) manIdDevIdToFBList[ModbusV1ManIdDevId]; 
                        newpou = col[displayName];
                        if (newpou != null)
                            return newpou;
                    }

                    if (manIdDevIdToFBList.ContainsKey(ModbusV2ManIdDevId))
                    {
                        var col = (POUCollection) manIdDevIdToFBList[ModbusV2ManIdDevId];
                        newpou = col[displayName];
                        if (newpou != null)
                            return newpou;
                    }                       
                    if (CompositeFunctionBlocks != null)
                    {
                        newpou = CompositeFunctionBlocks[displayName];
                        if (newpou != null)
                            return newpou;
                        
                    }
                    return null;

#endif
                    foreach (PouBase pou in FarinehFunctionBlocks)
                    {
                        if (pou.DisplayName.ToLower() == displayName.ToLower())
                        {
                            return pou;
                        }
                    }
                   
                    
                   
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return null;
            }
        }

        public PouBase this[uint key]
        {
            get
            {
                foreach (PouBase block in FarinehFunctionBlocks)
                {
                    if (block.DDItemID == key)
                    {
                        return block;
                    }
                }
                return null;
            }
        }

        public POUCollection FarinehFunctionBlocks
        {
            get {
                if (farinehFunctinBlocksCache == null)
                    UpdateFarinehFunctionBlocksCache();
                return farinehFunctinBlocksCache;
            }
        }
       

        public bool FarinehFunctionBlocksCachePauseUpdate { get; set;}
        private POUCollection farinehFunctinBlocksCache;
        internal void UpdateFarinehFunctionBlocksCache()
        {
            if (FarinehFunctionBlocksCachePauseUpdate)
                return;
            
            farinehFunctinBlocksCache = new POUCollection();
            if (manIdDevIdToFBList.Count == 0  &&  manIdDevIdToFBList[DefaultManIdDevId] == null)
                return ;
            foreach (PouBase poubase in BlockDepository.Instance.DefaultDevicePous)
                if (poubase.PouType == PouType.FunctionBlock)
                    farinehFunctinBlocksCache.Add(poubase);
          
            UpdateFarinehUserDefinedFunctionBlocks();
        }
        
        private POUCollection UserDefinedFarinehFunctionBlocksCache;
        public POUCollection UserDefinedFarinehFunctionBlocks
        {
            get {
                if (UserDefinedFarinehFunctionBlocksCache==null)
                     UpdateFarinehUserDefinedFunctionBlocks();
                return UserDefinedFarinehFunctionBlocksCache;
            }
        }

        private void UpdateFarinehUserDefinedFunctionBlocks()
        {
            UserDefinedFarinehFunctionBlocksCache = new POUCollection();
            foreach (PouBase poubase in FarinehFunctionBlocks)
                if (poubase.UserDefined)
                    UserDefinedFarinehFunctionBlocksCache.Add(poubase);
        }

        public POUCollection FarinehStandardFunctionBlocksCache
        {
            get
            {
                if (farinehStandardFunctionBlocksCache == null)
                    farinehStandardFunctionBlocksCache = getFarinehStandardFunctionBlocks();
                return farinehStandardFunctionBlocksCache;
            }
        }

        public event TNotifyEvent OnChange;

        

        public void RemoveFB(PouBase fb, string manIdDevId)
        {
            if (manIdDevId == null)
            {
                manIdDevId = DefaultManIdDevId;
            }
            var fbs = (POUCollection) manIdDevIdToFBList[manIdDevId];
            if (fbs != null)
            {
                fbs.Remove(fb);
                fb.ManIdDevIdCache = "";
                UpdateFarinehFunctionBlocksCache();
            }
        }

        public PouBase AddFB(PouBase fb, string manIdDevId)
        {
            if(!string.IsNullOrEmpty( manIdDevId) && Instance.manIdDevIdToFBList.ContainsKey(manIdDevId))
            {
                var pouList = Instance.manIdDevIdToFBList[manIdDevId] as POUCollection;
                foreach (PouBase pou in pouList)
                {
                    if (string.Equals(pou.Name, fb.Name, StringComparison.InvariantCultureIgnoreCase) && pou.DDItemID == fb.DDItemID)
                    {
                        MainManager.WriteInfo(string.Format("pou '{0}' already exsits, aborting add pou to depository.", fb.Name));
                        return pou;
                    }
                }
            }
            //return PropagateAddPouInstance(manIdDevId, fb);
            if (manIdDevId == null)
            {
                manIdDevId = DefaultManIdDevId;
            }
            AssignId(fb);
            return AddFB(manIdDevId, fb);
        }

        private PouBase AddFB(string manIdDevId, PouBase fb)
        {
            //if (manIdDevId == null)
            //{
            //    manIdDevId = DefaultManIdDevId;
            //}
            //AssignId(fb);
            var fbs = (POUCollection) manIdDevIdToFBList[manIdDevId];
            if (fbs == null)
            {
                fbs = new POUCollection();
                manIdDevIdToFBList.Add(manIdDevId.ToUpper(), fbs);
            }
            PouBase newFb = fb.Name != "" ? GetBlock(manIdDevId, fb.Name) : GetBlock(manIdDevId, fb.DDItemID);

            if (newFb != null)
            {
                return newFb;
            }
            fbs.Add(fb);
            fb.ManIdDevIdCache = manIdDevId;
            if (!MainManager.LoadingByNewThread)
                UpdateFarinehFunctionBlocksCache();
            if (OnChange != null)
            {
                OnChange(this);
            }
            return fb;
        }

        private PouBase AddFB(string name, int inputCount, int outputCount, string category,
                              BlockPouTypeEnum pBlockPouTypeEnum)
        {
            var fb = new PouBase(name, PouType.FunctionBlock, pBlockPouTypeEnum)
                         {
                             InputCount = inputCount,
                             OutputCount = outputCount,
                             Category = category
                         };
            return AddFB(DefaultManIdDevId, fb);
        }

        private PouBase AddFB(string name, int inputCount, int outputCount, BlockPouTypeEnum pBlockPouTypeEnum)
        {
            return AddFB(name, inputCount, outputCount, "", pBlockPouTypeEnum);
        }

        private void AssignId(PouBase fb)
        {
            if (fb.Body is BodyFFD )
            {
                return;
            }
            if (fb.DDItemID == 0)
            {
                uint ddItemID = 2000;
                while (DdItemExistsInFarinehFunctionBlocks(fb, ddItemID))
                {
                    ddItemID++;
                }
                fb.DDItemID = ddItemID;
            }
            //fb.DDItemID = GetNewDDItemID();
        }

        public static List<uint> UsedFlexibleDDItemIds
        {
            get {
                return GetUsedDDItemIds(null);
            }
        }

        public static List<uint> AvailableFlexibleDDItemIds
        {
            get {
                return GetAvailableDDItemIds(0);
            }
        }

        public static List<uint> GetUsedDDItemIds(PouBase pouBase=null)
        {
            var ddItems = new List<uint>();
            foreach (PouBase ffb in BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks)
            {
                if (!(ffb.Body is BodyFFD) &&
                    ffb != pouBase && !ffb.IsBasic )
                {
                    ddItems.Add(ffb.DDItemID);
                }
            }
            return ddItems;
        }

        public static List<uint> GetAvailableDDItemIds(uint currentDDItemId)
        {
            var ddItems = new List<uint>();
            for (uint w = 2000; w <= PouBase.MAX_FLEXIBLE_DDITEMID; w++)
                if (w == currentDDItemId || UsedFlexibleDDItemIds.IndexOf(w) < 0)
                {
                    ddItems.Add(w);
                }
            return ddItems;
        }

        public bool DdItemExistsInFarinehFunctionBlocks(PouBase pou, uint NewDDItem)
        {
            var usedDDitems = GetUsedDDItemIds(pou);
            return usedDDitems.Contains(NewDDItem);
        }

        public ArrayList GetCategories(BlockPouTypeEnum blockType)
        {
            var result = new ArrayList();
            foreach (PouBase pou in FarinehFunctionBlocks)
                if (pou.PouType == PouType.FunctionBlock && ((pou.BlockPouType & blockType) == pou.BlockPouType))
                {
                    PouBase fbprop = pou;
                    if (result.IndexOf(fbprop.Category) < 0)
                        result.Add(fbprop.Category);
                }
            if (result.Count == 1)
                result.Add("User Defined");
            return result;
        }

        public ArrayList GetFBsByCategory(string category)
        {
            var result = new ArrayList();
            foreach (PouBase FB in FarinehFunctionBlocks)
                if (FB.Category == category)
                    result.Add(FB);
            return result;
        }

        


        private POUCollection getFarinehStandardFunctionBlocks()
        {
            var res = new POUCollection();
            if (manIdDevIdToFBList.Count == 0 && manIdDevIdToFBList[DefaultManIdDevId] == null)
                return null;
            foreach (PouBase poubase in (POUCollection) manIdDevIdToFBList[DefaultManIdDevId]
                /* equal to BlockDepository.Instance.Pous*/)
                if (poubase.PouType == PouType.FunctionBlock)
                    res.Add(poubase);
            return res;
        }

        private void AddBasicFunctionBlocks()
        {
            uint DDItemId = 5000;


            PouBase currentFB = AddFB(DataType.BRAND_NAME+"SR", 2, 1 + 1, "Bistable Elements", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "S1";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "R";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q1";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            currentFB.FullDisplayName = "Set/Reset FlipFlop";

            currentFB.ToolTipText = "The SR Flip Flop executes Set(S) or Reset R) instructions only when the input is 1";
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"RS", 2, 1 + 1, "Bistable Elements", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "R1";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";

            (currentFB.VariableManager.NonEIInputPins[1]).Name = "S";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
            
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q1";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";

            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            
            currentFB.ToolTipText = "The RS Flip Flop executes Set(S) or Reset (R) only when the input is 1";
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"S", 1, 1 + 1, "Bistable Elements", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "S";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            currentFB.VariableManager.AssignRelativeIndex2();
            
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            
            currentFB.ToolTipText = "The Set Output instruction is only executed when the input is 1";
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"R", 1, 1 + 1, "Bistable Elements", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "R";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            
            currentFB.ToolTipText = "The Reset Output instruction is only executed when the input is 1";
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"F_TRIG", 1, 1 + 1, "Edge detection", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "CLK";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            
            currentFB.VariableManager.LocalVars.AddVariable("M_f","BOOL");

            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            
            currentFB.ToolTipText =
                "When the CLK input of F_TRIG is FALSE, its output will stand at 1 after its first execution";
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"R_TRIG", 1, 1 + 1, "Edge detection", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "CLK";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";

            currentFB.VariableManager.LocalVars.AddVariable("M_r", "BOOL");
            
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            
            currentFB.ToolTipText =
                "When the CLK input of R_TRIG is connected to a value of 1, its Q output will stand at 1 after its first execution";
            currentFB.DDItemID = DDItemId++;

            for (int i = 0; i < 5; ++i )
            {
                string _type = "";
                if(i > 0)
                    _type = "_" + Constants.counterTypes[i];
                string type = Constants.counterTypes[i];
                currentFB = AddFB(DataType.BRAND_NAME+"CTU" + _type, 3, 2 + 1, "Counter", BlockPouTypeEnum.Standard1131Pou);
                (currentFB.VariableManager.NonEIInputPins[0]).Name = "CU";
                (currentFB.VariableManager.NonEIInputPins[1]).Name = "R";
                (currentFB.VariableManager.NonEIInputPins[2]).Name = "PV";
                (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
                (currentFB.VariableManager.NonEOOutputPins[1]).Name = "CV";
                (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[2]).TypeName = type;
                (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = type;
                currentFB.EnableInputIndex = -1;
                currentFB.EnableOutputIndex = -1;
                currentFB.VariableManager.AssignRelativeIndex2();
                
                currentFB.CodeName = DataType.BRAND_NAME+"CTU";
                currentFB.TemplateType = type;
                currentFB.IsTemplateStructure = true;
                currentFB.ToolTipText = "The Up Counter instruction increments the value of PV";
                currentFB.DDItemID = DDItemId++;

                currentFB = AddFB(DataType.BRAND_NAME+"CTD" + _type, 3, 2 + 1, "Counter", BlockPouTypeEnum.Standard1131Pou);
                (currentFB.VariableManager.NonEIInputPins[0]).Name = "CD";
                (currentFB.VariableManager.NonEIInputPins[1]).Name = "LD";
                (currentFB.VariableManager.NonEIInputPins[2]).Name = "PV";
                (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
                (currentFB.VariableManager.NonEOOutputPins[1]).Name = "CV";
                (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[2]).TypeName = type;
                (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = type;
                currentFB.EnableInputIndex = -1;
                currentFB.EnableOutputIndex = -1;
                
                currentFB.CodeName = DataType.BRAND_NAME+"CTD";
                currentFB.TemplateType = type;
                currentFB.IsTemplateStructure = true;
                currentFB.ToolTipText = "The Down Counter instruction decrements the value PV";
                currentFB.DDItemID = DDItemId++;
                currentFB.VariableManager.AssignRelativeIndex2();

                currentFB = AddFB(DataType.BRAND_NAME+"CTUD" + _type, 5, 3 + 1, "Counter", BlockPouTypeEnum.Standard1131Pou);
                (currentFB.VariableManager.NonEIInputPins[0]).Name = "CU";
                (currentFB.VariableManager.NonEIInputPins[1]).Name = "CD";
                (currentFB.VariableManager.NonEIInputPins[2]).Name = "R";
                (currentFB.VariableManager.NonEIInputPins[3]).Name = "LD";
                (currentFB.VariableManager.NonEIInputPins[4]).Name = "PV";
                (currentFB.VariableManager.NonEOOutputPins[0]).Name = "QU";
                (currentFB.VariableManager.NonEOOutputPins[1]).Name = "QD";
                (currentFB.VariableManager.NonEOOutputPins[2]).Name = "CV";
                (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[2]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[3]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEIInputPins[4]).TypeName = type;
                (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "BOOL";
                (currentFB.VariableManager.NonEOOutputPins[2]).TypeName = type;
                currentFB.EnableInputIndex = -1;
                currentFB.EnableOutputIndex = -1;
                
                currentFB.CodeName = DataType.BRAND_NAME+"CTUD";
                currentFB.TemplateType = type;
                currentFB.IsTemplateStructure = true;
                currentFB.ToolTipText = "The UP-Down Counter instruction decrements or increments the value PV";
                currentFB.DDItemID = DDItemId++;
                currentFB.VariableManager.AssignRelativeIndex2();
            }

        currentFB = AddFB(DataType.BRAND_NAME+"TP", 3, 2 + 1, "Timers", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "INPUT";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "PT";
            (currentFB.VariableManager.NonEIInputPins[2]).Name = "Reset";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[1]).Name = "ET";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "TIME";
            (currentFB.VariableManager.NonEIInputPins[2]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "TIME";
            currentFB.VariableManager.LocalVars.AddVariable("prevInput", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("firstTime", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("counting_start_time", "TIME");
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            
            currentFB.ToolTipText = "A rising signal edge at input starts the pulse. Output remains set for the time PT regardless of changes in the input signal";
            currentFB.DDItemID = DDItemId++;
            currentFB.VariableManager.AssignRelativeIndex2();

            currentFB = AddFB(DataType.BRAND_NAME+"TON", 3, 2 + 1, "Timers", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "INPUT";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "PT";
            (currentFB.VariableManager.NonEIInputPins[2]).Name = "Reset";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[1]).Name = "ET";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "TIME";
            (currentFB.VariableManager.NonEIInputPins[2]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "TIME";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "TIME";
            currentFB.VariableManager.LocalVars.AddVariable("prevInput", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("firstTime", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("counting_start_time", "TIME");
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            
            currentFB.ToolTipText = "A rising edge at the input causes a rising edge at output after the time PT has expired";
            currentFB.DDItemID = DDItemId++;
            currentFB.VariableManager.AssignRelativeIndex2();

            currentFB = AddFB(DataType.BRAND_NAME+"TOF", 3, 2 + 1, "Timers", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "INPUT";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "PT";
            (currentFB.VariableManager.NonEIInputPins[2]).Name = "Reset";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[1]).Name = "ET";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "TIME";
            (currentFB.VariableManager.NonEIInputPins[2]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "TIME";
            currentFB.VariableManager.LocalVars.AddVariable("prevInput", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("firstTime", "BOOL");
            currentFB.VariableManager.LocalVars.AddVariable("counting_start_time", "TIME");
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            
            currentFB.ToolTipText = "A rising edge at the input causes a rising edge at output. A falling edge at the input causes a falling edge at output delayed by the time PT";
            currentFB.DDItemID = DDItemId++;
            currentFB.VariableManager.AssignRelativeIndex2();

            currentFB = AddFB(DataType.BRAND_NAME+"RTC", 2, 2 + 1,  "Timers",BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "EN";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "PDT";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "Q";
            (currentFB.VariableManager.NonEOOutputPins[1]).Name = "CDT";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "TIME";//"DT";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "TIME";//"DT";
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"SEMA", 2, 1 + 1, "Timers", BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "CLAIM";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "RELEASE";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "BUSY";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            
            currentFB.VariableManager.LocalVars.AddVariable("X", "BOOL");

            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;
            currentFB.VariableManager.AssignRelativeIndex2();
            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"IECAnalogAlarm", 6, 4 + 1, "Advanced", BlockPouTypeEnum.Standard1131Pou);

            (currentFB.VariableManager.NonEIInputPins[0]).Name = "INPUT";
            (currentFB.VariableManager.NonEIInputPins[1]).Name = "Deviation";
            (currentFB.VariableManager.NonEIInputPins[2]).Name = "HI_HI_LIM";
            (currentFB.VariableManager.NonEIInputPins[3]).Name = "HI_LIM";
            (currentFB.VariableManager.NonEIInputPins[4]).Name = "LO_LIM";
            (currentFB.VariableManager.NonEIInputPins[5]).Name = "LO_LO_LIM";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "HI_HI";
            (currentFB.VariableManager.NonEOOutputPins[1]).Name = "HI";
            (currentFB.VariableManager.NonEOOutputPins[2]).Name = "LO";
            (currentFB.VariableManager.NonEOOutputPins[3]).Name = "LO_LO";

            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "REAL";
            (currentFB.VariableManager.NonEIInputPins[1]).TypeName = "REAL";
            (currentFB.VariableManager.NonEIInputPins[2]).TypeName = "REAL";
            (currentFB.VariableManager.NonEIInputPins[3]).TypeName = "REAL";
            (currentFB.VariableManager.NonEIInputPins[4]).TypeName = "REAL";
            (currentFB.VariableManager.NonEIInputPins[5]).TypeName = "REAL";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[1]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[2]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[3]).TypeName = "BOOL";
            currentFB.EnableInputIndex = -1;
            currentFB.EnableOutputIndex = -1;

            currentFB.DDItemID = DDItemId++;

            currentFB = AddFB(DataType.BRAND_NAME+"UNKNOWN", 1, 1 + 1, BlockPouTypeEnum.Standard1131Pou);
            (currentFB.VariableManager.NonEIInputPins[0]).Name = "EN";
            (currentFB.VariableManager.NonEIInputPins[0]).TypeName = "BOOL";
            (currentFB.VariableManager.NonEOOutputPins[0]).Name = "EO";
            (currentFB.VariableManager.NonEOOutputPins[0]).TypeName = "BOOL";
            currentFB.EnableInputIndex = 0;
            currentFB.EnableOutputIndex = 0;
            
            currentFB.DDItemID = DDItemId++;
            currentFB.VariableManager.AssignRelativeIndex2();
            farinehStandardFunctionBlocksCache = getFarinehStandardFunctionBlocks();

            foreach(PouBase standardFB in this.FarinehStandardFunctionBlocksCache )
                standardFB.UpdateStructDTCache();

            //DW2F
            {
                var typeName1 = ElementaryTypesEnum.WORD.ToString();
                var typeName2 = ElementaryTypesEnum.REAL.ToString();
                currentFB =
                    AddFB(
                    /*  DataType.BRAND_NAME + "" + */"TwoWord2Float"
                        , 2 /*+ 1*/ /*ENI*/,2, "Type Conversion",
                        BlockPouTypeEnum.Standard1131Pou);
                currentFB.OutputType = typeName2;
                var vm = currentFB.VariableManager;
                vm.NonEIInputPins[0].Name = "IN0";
                vm.NonEIInputPins[1].Name = "IN1";
                vm.NonEIInputPins[0].TypeName = typeName1;
                vm.NonEIInputPins[1].TypeName = typeName1;

                vm.NonEOOutputPins[0].Name = "Output";
                vm.NonEOOutputPins[0].TypeName = typeName2;

                currentFB.Nary = 1;
                currentFB.DDItemID = DDItemId++;

            }

            //F2DW
            {
                var typeName1 = ElementaryTypesEnum.REAL.ToString();
                var typeName2 = ElementaryTypesEnum.WORD.ToString();
                currentFB =
                    AddFB(
                    /*DataType.BRAND_NAME + "" +*/ "Float2TwoWord"
                        , 1 /*+ 1*/ /*ENI*/,3, "Type Conversion",
                        BlockPouTypeEnum.Standard1131Pou);
                currentFB.OutputType = typeName2;
                var vm = currentFB.VariableManager;
                vm.NonEIInputPins[0].Name = "Input";
                vm.NonEIInputPins[0].TypeName = typeName1;

                vm.NonEOOutputPins[0].Name = "Out0";
                vm.NonEOOutputPins[0].TypeName = typeName2;
                vm.NonEOOutputPins[1].Name = "Out1";
                vm.NonEOOutputPins[1].TypeName = typeName2;

                currentFB.Nary = 1;
                currentFB.DDItemID = DDItemId++;

            }
        }

        public void AddBasicPous()
        {
            AddBasicFunctionBlocks();
        }

        public PouBase GetFunctionBlock(string manIdDevId, uint ddItemId)
        {
            var fbs = (POUCollection) manIdDevIdToFBList[manIdDevId];
            foreach (PouBase fb in fbs)
            {
                if (fb.DDItemID == ddItemId)
                {
                    return fb;
                }
            }
            return null;
        }

        public void CleanUpFarinehFFBs()
        {
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("Starting FunctionBlockDepository.Instance.CleanUpFarinehFFBs...");
                MainManager.WriteInfo("\tFarinehFunctionBlocks.Count before:" + FarinehFunctionBlocks.Count);
                MainManager.WriteInfo("\t");
            }
            var toBeRemoved = new ArrayList();
            foreach (PouBase block in FarinehFunctionBlocks)
                if (block.DDItemID >= 2000 && block.DDItemID <= 3000)
                    toBeRemoved.Add(block);
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("toBeRemoved.Count:"+ toBeRemoved.Count);
                MainManager.WriteInfo("BlockDepository.Instance.DefaultDevicePous.Count, before:" + BlockDepository.Instance.DefaultDevicePous.Count);                                               
            }
            foreach (PouBase block in toBeRemoved)
            {
                BlockDepository.Instance.DefaultDevicePous.Remove(block);
            }

            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("BlockDepository.Instance.DefaultDevicePous.Count, after:" + BlockDepository.Instance.DefaultDevicePous.Count);
            }
        }

        public PouBase GetBlock(string manIdDevId, uint ddItemId)
        {
            if (manIdDevId == null)
            {
                manIdDevId = DefaultManIdDevId;
            }
            var functionBlocks = (POUCollection) manIdDevIdToFBList[manIdDevId.ToUpper()];
            if (functionBlocks == null)
            {
                return null;
            }
            foreach (PouBase pouBase in functionBlocks)
            {
                var f = pouBase.BlockPouType;
                if (pouBase.DDItemID == ddItemId)
                {
                    return pouBase;
                }
            }
            return null;
        }

#if !DictioryVarCollection        
        public PouBase GetBlock(string manIdDevId, string blockName)
        {
            //var toUpperBlockName = blockName.ToUpperInvariant();
            if (MainManager.LoadingByNewThread && MainManager.PouBaseDictionary.ContainsKey(blockName))
                return MainManager.PouBaseDictionary[blockName];
            if (manIdDevId == null)
            {
                manIdDevId = DefaultManIdDevId;
            }
            var functionBlocks = (POUCollection) manIdDevIdToFBList[manIdDevId.ToUpper()];
            if (functionBlocks == null)
            {
                return null;
            }

            
            for (int i = functionBlocks.Count - 1; i >= 0; i--)
            {
                PouBase pouBase = functionBlocks[i];
                //TODO::Remove this hack code to check if null 
                if (pouBase != null && !string.IsNullOrEmpty(pouBase.DisplayName) &&
                    (pouBase.DisplayName == blockName || pouBase.Name== blockName))
                {
                    try
                    {
                        if (MainManager.LoadingByNewThread)
                            lock (MainManager.PouBaseDictionary)
                            {
                                if (!MainManager.PouBaseDictionary.ContainsKey(blockName))
                                    MainManager.PouBaseDictionary.Add(blockName, pouBase);
                            }
                    }
                    catch (Exception e)
                    {
                       MainManager.WriteError(e);
                    }
                    return pouBase;
                }
            }
            if(MainManager.LoadingByNewThread)
                for (int i = functionBlocks.Count - 1; i >= 0; i--)
                {
                    PouBase pouBase = functionBlocks[i];
                    if (!string.IsNullOrEmpty(pouBase.DisplayName) &&
                        (string.Equals(pouBase.DisplayName, blockName, StringComparison.CurrentCultureIgnoreCase)) ||
                        string.Equals(pouBase.Name, blockName,
                                      StringComparison.CurrentCultureIgnoreCase))
                    {
                        if (MainManager.LoadingByNewThread)
                            lock (MainManager.PouBaseDictionary)
                            {
                                if (!MainManager.PouBaseDictionary.ContainsKey(blockName))
                                    MainManager.PouBaseDictionary.Add(blockName, pouBase);
                            }
                      //  Main.Docking.DesktopManager.Instance.OpenEditor(pouBase.Body.GetPage(), "", null);
                       // pouBase.Body.Page.Editor.PushAction(new ForceSaveAction(pouBase.Body.Page.Editor));
                        return pouBase;
                    }
                }
            return null;
        }
#else

        public PouBase GetBlock(string manIdDevId, string blockName)
        {
            if (MainManager.LoadingByNewThread && MainManager.PouBaseDictionary.ContainsKey(blockName))
                return MainManager.PouBaseDictionary[blockName];
            if (manIdDevId == null)
            {
                manIdDevId = DefaultManIdDevId;
            }
            var functionBlocks = (POUCollection)manIdDevIdToFBList[manIdDevId.ToUpper()];
            if (functionBlocks == null)
            {
                return null;
            }
                        
            var pouBaseBlock = functionBlocks[blockName];
            if (pouBaseBlock != null)
            {
                try
                {
                    if (MainManager.LoadingByNewThread)
                    {
                        lock (MainManager.PouBaseDictionary)
                        {
                            if (!MainManager.PouBaseDictionary.ContainsKey(blockName))
                                MainManager.PouBaseDictionary.Add(blockName, pouBaseBlock);
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return pouBaseBlock;
            }
            if (!string.IsNullOrEmpty(blockName) && blockName.ToUpper().StartsWith("MODBUS"))
            {
                var ModbusfunctionBlocks = (POUCollection)manIdDevIdToFBList[ModbusV1ManIdDevId.ToUpper()];
                if (ModbusfunctionBlocks != null)
                {
                    PouBase pouBase = ModbusfunctionBlocks[blockName];
                    if (pouBase != null)
                        return pouBase;
                }                   
                ModbusfunctionBlocks = (POUCollection)manIdDevIdToFBList[ModbusV2ManIdDevId.ToUpper()];
                if (ModbusfunctionBlocks != null)
                {
                    PouBase pouBase = ModbusfunctionBlocks[blockName];
                    if (pouBase != null)
                        return pouBase;
                }                    
            }
            return null;
        }
#endif

        private static PouBase GetPouBase(string blockName, POUCollection functionBlocks)
        {
            var bNameToUpperInvariant = blockName; //.ToUpperInvariant();
            var pouBasesList = functionBlocks.OfType<PouBase>().ToList();
            PouBase pouBaseRes = pouBasesList.FirstOrDefault(pouBase => pouBase.DisplayName == bNameToUpperInvariant && pouBase.Name == bNameToUpperInvariant);
            return pouBaseRes;
        }

        public uint GetNewDDItemID()
        {
            var dditems = new List<uint>();
            foreach (PouBase ffb in FarinehFunctionBlocks)
                if (!ffb.IsBasic && !(ffb.Body is BodyFFD))
                    dditems.Add(ffb.DDItemID);

            uint dditemid;
            for (dditemid = 2000; dditems.Contains(dditemid);)
            {
                dditemid++;
            }
            return dditemid;
        }

        public void ClearOnClose()
        {
            try
            {
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("Starting FunctionBlockDepository.Instance.ClearOnClose");
                    MainManager.WriteInfo("\tfarinehFunctinBlocksCache.Count, before: " +(farinehFunctinBlocksCache!= null ? farinehFunctinBlocksCache.Count.ToString(): "NULL"));
                    MainManager.WriteInfo("\tfarinehStandardFunctionBlocksCache.Count, before: " + (farinehStandardFunctionBlocksCache!= null ?farinehStandardFunctionBlocksCache.Count.ToString(): "NULL"));
                    MainManager.WriteInfo("\tUserDefinedFarinehFunctionBlocksCache.Count, before: " +(UserDefinedFarinehFunctionBlocksCache!= null ? UserDefinedFarinehFunctionBlocksCache.Count.ToString(): "NULL"));
         
                }
         
                farinehFunctinBlocksCache = null;
                farinehStandardFunctionBlocksCache = null;
                UserDefinedFarinehFunctionBlocksCache = null;

                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("FunctionBlockDepository.Instance.ClearOnClose Done, List set to null.");             
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
    }
}
