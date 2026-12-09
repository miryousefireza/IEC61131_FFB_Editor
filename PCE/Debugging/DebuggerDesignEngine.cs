using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Debugging.Actions;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

//using DXS.Scripting.EventLogger;

namespace DXS.PCE.Debugging
{
    /// <summary>
    /// This class contains the intraction information
    ///  of Generated Code (cpp) and EWS environment elements
    /// </summary>
    public class DebuggerDesignEngine : IDisposable
    {
        #region [ Constructors ]

        private DebuggerDesignEngine()
        {
            InitializeMapping();
            new DebuggingFbdInstanceWindow();
        }

        /// <summary>
        /// Initializes mapping for each building
        /// </summary>
        private void InitializeMapping()
        {
            lineIdCounter = 0;
            mapLineIdToAddress = new Dictionary<int, ProgrammingLocation>();
            mapAddressToLineId = new Dictionary<ProgrammingLocation, int>();
        }

        /// <summary>
        /// Initializes debugger engine 
        /// </summary>
        private void InitializeDebugging()
        {
            debuggingFBDInstances = new SortedDictionary<FbdFunctionBlock, CacheItem>();
            stackActivatedElementHistory = new Stack<FbdFunctionBlock>();
            DebuggingFbdInstancesWindow.Clear();

            if (qActions != null )
                qActions.Dispose();
                
            qActions = new QueueActions();
        }

        #region << Singlton Pattern >>
        private static DebuggerDesignEngine instance;

        /// <summary>
        /// Instantiates DebuggerMapping type
        /// </summary>
        /// <returns></returns>
        internal static DebuggerDesignEngine CreateDebugger()
        {
            DebuggerDesignEngine debugger = new DebuggerDesignEngine();
            return debugger;
//            return Load();
        }

        /// <summary>
        /// Gets current instance of DebuggerMapping 
        /// </summary>
        public static DebuggerDesignEngine Instance
        {
            get
            {
                if (instance == null)
                    instance = CreateDebugger();

                return instance;
            }
        }
        #endregion
        #endregion

        #region [ Variables ]
        //Caller cpp check method
        private const string checkCaller = "Debugger::Instance->Check";

        //Caller cpp uncheck method
        private const string uncheckCaller = "Debugger::Instance->Uncheck";

        //Maps line number to considered programmingtools element 
        private Dictionary<int, ProgrammingLocation> mapLineIdToAddress;

        //Maps programmingtools element  to considered  line number 
        private Dictionary<ProgrammingLocation, int> mapAddressToLineId;

        //Line id counter for each building project
        private int lineIdCounter;

        //Determines debugger is attached to running code.
        private bool isAttached;

        private SortedDictionary<FbdFunctionBlock, CacheItem> debuggingFBDInstances;
        private Stack<FbdFunctionBlock> stackActivatedElementHistory;
        private CacheItem activeFBDInstance;
        private QueueActions qActions;
        public event UpdateDebuggingBar UpdateUI;
        public static bool DebuggCodeActive = false;
        #endregion

        #region [ Prepare Mapper ]
        /// <summary>
        /// Prepare current DebuggerMapping for building.
        /// This methed should be called at starting building project ,Once. 
        /// </summary>
        public void ResetMapperBeforBuilding()
        {
            InitializeMapping();
        }
        #endregion

        #region [ Mapping Method ]

        #region << Error Generator >>
        private static string CreateError(string errNum, int lineID)
        {
            return "/*Error " + errNum +
                " in create check&unckeck of code generator : lineID = "
                + lineID + "*/";
        }
        #endregion

        #region << Line ID Counter >>
        /// <summary>
        /// Generate next id for considered line
        /// </summary>
        /// <returns> Next Count</returns>
        private int NextLineID()
        {
            ++lineIdCounter;
            return lineIdCounter;
        }

        #endregion

        #region << Check >>

        /// <summary>
        /// Create check method for code generating in building project
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="lineID"></param>
        /// <returns></returns>
        public string CreateCheckStatment(ProgrammingLocation sender, out int lineID)
        {
            int id = -1;
            try
            {
                id = NextLineID();
                lineID = id;
                AddCache(id, sender);

                return CreateCheckMethod(id);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                lineID = id;
                return CreateError("ERR02#", id);
            }
        }

        private static string CreateCheckMethod(int lineID)
        {
            return DebuggCodeActive ? "if (Debugger::Instance !=NULL && Debugger::Instance->IsActive) " + checkCaller + "(" + lineID + ");\r\n" : "";
        }

        #endregion

        #region << UnCheck >>

        /// <summary>
        /// Create check method for code generating in building project
        /// </summary>
        /// <param name="lineID"></param>
        /// <returns></returns>
        public string CreateUncheckStatment(int lineID)
        {
            try
            {
                return CreateUncheckMethod(lineID);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return CreateError("ERR03#", lineID);
            }
        }
        private static string CreateUncheckMethod(int lineID)
        {
            return DebuggCodeActive ? "if (Debugger::Instance->IsActive) " + uncheckCaller + "(" + lineID + ");\r\n" : "";
        }

        #endregion

        /// <summary>
        /// Create check & uncheck method for code generating in building project
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="statement"></param>
        /// <returns></returns>
        public string CreateDebugStatment(ProgrammingLocation sender, string statement)
        {
            int lineID = -1;

            try
            {
                lineID = NextLineID();
                AddCache(lineID, sender);

                return CreateCheckMethod(lineID) + statement + CreateUncheckMethod(lineID);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return CreateError("ERR01#", lineID) + statement;
            }
        }


        public int LinesCount
        {
            get
            {
                if (mapLineIdToAddress != null)
                    return mapLineIdToAddress.Count;
                throw new Exception("Project should be built.");
            }
        }

        private void AddCache(int lineNumber, ProgrammingLocation sender)
        {
            mapLineIdToAddress.Add(lineNumber, sender);
            mapAddressToLineId.Add(sender, lineNumber);

        }

        #endregion

        #region [ Properties ]

        /// <summary>
        /// Gets or sets value that determines debugger 
        /// is attached to running code.
        /// </summary>
        internal bool IsAttached
        {
            get { return isAttached; }
            set { isAttached = value; }
        }
        #endregion

        #region [ IDisposable Members ]
        public void Dispose()
        {
            if (qActions != null && !qActions.Disposing)
                qActions.Dispose();
        }

        #endregion

        #region [ User Requested Action ]
        /// <summary>
        /// Attaches debugger to running code.
        /// </summary>
        public void Attach(List<BreakPointDetail> breakpoints)
        {
            IsAttached = true;
            InitializeDebugging();
            List<FbdFunctionBlock> fbdInstances = new List<FbdFunctionBlock>();
            foreach (BreakPointDetail bp in breakpoints)
            {
                if (fbdInstances.Contains(bp.FbInstance))
                    fbdInstances.Add(bp.FbInstance);
                this.SetBreakPoint(bp.FbInstance, bp.ProgrammingLocation, true);
            }

            foreach (FbdFunctionBlock fbdInstance in fbdInstances)
                ExecuteAction(fbdInstance, new AttachAction());
            OnUpdateUI(DebuggerState.AttachedRunning);

        }

        /// <summary>
        /// Detaches debugger to running code.
        /// </summary>
        public void Detach()
        {
            if (IsAttached)
            {
                IsAttached = false;
                foreach (FbdFunctionBlock functionBlock in debuggingFBDInstances.Keys)
                {
                    ExecuteAction(functionBlock , new DetachAction());
                }

            }
            OnUpdateUI(DebuggerState.Detached);
            if (DebuggingFbdInstancesWindow!=null)
                DebuggingFbdInstancesWindow.Clear();
        }

        public void StepIn() { if (IsAttached) ExecuteAction(new StepInAction()); }
        public void StepOut() { if (IsAttached) ExecuteAction(new StepOutAction()); }
        public void StepOver() { if (IsAttached) ExecuteAction(new StepOverAction()); }
        public void Run() { if (IsAttached) ExecuteAction(new RunAction()); }
        public void Pause() { if (IsAttached) ExecuteAction(new PauseAction()); }
        public void ClearAllBreakPoints() { if (IsAttached) ExecuteAction(new ClearAllBreakPointsAction()); }

        public void RunToCursor(ProgrammingLocation element)
        {
            foreach (ProgrammingLocation key in mapAddressToLineId.Keys)
            {
                if (key.IsEqual(element))
                {
                    if (IsAttached)
                        ExecuteAction(new RunToCursorAction(mapAddressToLineId[key]));
                    break;
                }
            }
        }

        public void SetBreakPoint(FbdFunctionBlock fbdInstance, ProgrammingLocation element)
        {
            SetBreakPoint(fbdInstance, element, true);
        }
        public void ClearBreakPoint(FbdFunctionBlock fbdInstance, ProgrammingLocation element)
        {
            SetBreakPoint(fbdInstance, element, false);
        }

        public int GetLine(ProgrammingLocation element)
        {
            foreach (ProgrammingLocation key in mapAddressToLineId.Keys)
            {
                if (key.IsEqual(element))
                    return mapAddressToLineId[key];
            }
            return -1;
        }

        public void SetBreakPoint(FbdFunctionBlock fbdInstance,
            ProgrammingLocation element, bool status)
        {
            if(!IsAttached)
                return;
            int line = GetLine(element);
            if ( line != -1 )
                        ExecuteAction(fbdInstance,new SetBreakPointAction(line, status));
            else
                throw new Exception("ProgrammingLocation by id " +
                    " was not added to Debugger design engine.");
        }
        
        internal void ExecuteAction(UserRequestAction userRequestedAction)
        {
            if (activeFBDInstance == null) throw new NullReferenceException("activeFBDInstance is null");
            if (activeFBDInstance != null)
                ExecuteAction(activeFBDInstance.FBDInstance, userRequestedAction);
        }
        internal void ExecuteAction(FbdFunctionBlock fbdInstance, UserRequestAction userRequestedAction)
        {
            userRequestedAction.FbdInstnace = fbdInstance;
            qActions.PerformAction(userRequestedAction);
        }
        #endregion

        #region [ Internal Debugger Requested Action ]
        /// <summary>
        /// Updates values of internal running debugger code. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="action0"></param>
        /// <param name="action1"></param>
        public void UpdateValue(FbdFunctionBlock sender, int action0, int action1)
        {
            if (!IsAttached)
                return;
            try
            {
                switch ((DebuggerActions) action0)
                {
                    case DebuggerActions.Done:
                        {
                            MainManager.WriteError("Done Received for " + action1);
                            qActions.AcknowledgeAction();
                            if (action1 == (int) DebuggerActions.Attach)
                                OnUpdateUI(DebuggerState.AttachedRunning);
                            if (action1 == (int)DebuggerActions.Detach && qActions.NonAckedActionsCount == 0)
                            {
                                InitializeDebugging();
                            }
                            break;
                        }

                    case DebuggerActions.HitLocation:
                        {
                            int hitline = action1;
                            if (action1 != (int) DebuggerActions.Done)
                            {
                                //HitLocation Action

                                ProgrammingLocation toolElements = mapLineIdToAddress[hitline];

                                if (!debuggingFBDInstances.ContainsKey(sender)) // new sender arrived
                                {
                                    CacheItem cacheSender = new CacheItem(hitline, sender, toolElements);

                                    debuggingFBDInstances.Add(sender, cacheSender);
                                    DebuggingFbdInstancesWindow.AddFbdInstance(sender);
                                    SetActiveFBDInstance(cacheSender);
                                    MainManager.WriteError("New Sender Received ");
                                }

                                else
                                    UpdateCacheItem(sender, hitline, toolElements);

                                break;
                            }
                            else // OutOfDebuggingAction
                            {
                                if (debuggingFBDInstances.ContainsKey(sender))
                                {
                                    CacheItem itemCache = debuggingFBDInstances[sender];

                                    if (IsItemUsed(itemCache, sender))
                                        itemCache.ToolsElement.HitInactive();
                                    else
                                        itemCache.ToolsElement.RemoveActive_Inacitve();

                                    debuggingFBDInstances.Remove(sender);
                                    DebuggingFbdInstancesWindow.RemoveFbdInstance(sender);
                                    SetActiveFBDInstance(null);
                                    MainManager.WriteError("Sender Deleted");
                                }
                            }
                            break;
                        }
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public DebuggingFbdInstanceWindow DebuggingFbdInstancesWindow
        {
            get { return MainManager.Instance.debuggingFbdInstanceWindow1; }
        }

        private void SetActiveFBDInstance(CacheItem activeItem)
        {
            if (activeItem != null)
            {
                foreach (CacheItem cacheItem in debuggingFBDInstances.Values)
                    if (cacheItem.FBDInstance != activeItem.FBDInstance)
                        cacheItem.IsActived = false;

                activeItem.IsActived = true;

                stackActivatedElementHistory.Push(activeItem.FBDInstance);
                activeFBDInstance = activeItem;
                DebuggingFbdInstancesWindow.SetActiveFbdInstance(activeItem.FBDInstance);
            }
            else
            {
                while (stackActivatedElementHistory.Count > 0)
                {
                    FbdFunctionBlock fbdInstance = stackActivatedElementHistory.Pop();
                    if (debuggingFBDInstances.ContainsKey(fbdInstance))
                    {
                        SetActiveFBDInstance(debuggingFBDInstances[fbdInstance]);
                        break;
                    }
                }
            }
            if (debuggingFBDInstances.Count > 0)
                OnUpdateUI(DebuggerState.AttachedDebugging);
            else
                OnUpdateUI(DebuggerState.AttachedRunning);
        }

        private bool IsItemUsed(CacheItem item, FbdFunctionBlock otherwiseInstance)
        {
            bool isUsed = false;
            foreach (CacheItem cacheItem in debuggingFBDInstances.Values)
                if (cacheItem.FBDInstance != otherwiseInstance &&
                    cacheItem.LineNumber == item.LineNumber && !cacheItem.IsActived)
                {
                    isUsed = true;
                    break;
                }

            return isUsed;
        }
        private void UpdateCacheItem(FbdFunctionBlock fbdInstance, int newHitLine,
            ProgrammingLocation newToolsElement)
        {
            CacheItem existedItemCache = debuggingFBDInstances[fbdInstance];
            //qActions.AcknowledgeAction();
            if ( existedItemCache.LineNumber == newHitLine ) 
                return; // Item is not changed

            if (IsItemUsed(existedItemCache, fbdInstance))
                existedItemCache.ToolsElement.HitInactive();
            else
                existedItemCache.ToolsElement.RemoveActive_Inacitve();

            debuggingFBDInstances[fbdInstance].LineNumber = newHitLine; //update item
            debuggingFBDInstances[fbdInstance].ToolsElement = newToolsElement; //update item

            debuggingFBDInstances[fbdInstance].ToolsElement.HitActive(fbdInstance);
        } 
        #endregion

        #region [ Load & Save ]
        public bool Load()
        {
            try
            {
                string fileName = OutputPath;
                string Info = "DebuggerDesignEngine file name = " + fileName;
                MainManager.WriteInfo(Info);
                var mapLineIDAddr = new Dictionary<int, ProgrammingLocation>();
                var mapAddrLineID = new Dictionary<ProgrammingLocation, int>();

                var doc = new XmlDocument();
                if (!File.Exists(fileName))
                {
                    return false;
                }
                doc.Load(fileName);

                XmlElement rootElement = doc.DocumentElement;
                int lineIDCounter = Convert.ToInt32(rootElement.Attributes["LineIDCounter"].Value);

                XmlNode mappingItems = rootElement.ChildNodes[0];
                if (mappingItems != null && mappingItems.ChildNodes != null)
                    foreach (XmlElement element in mappingItems.ChildNodes)
                    {
                        int lineId = Convert.ToInt32(element.Attributes["Key"].Value);
                        ProgrammingLocation pl = ProgrammingLocation.LoadFrom(element.FirstChild);

                        mapLineIDAddr.Add(lineId, pl);
                        mapAddrLineID.Add(pl, lineId);
                    }

                this.lineIdCounter = lineIDCounter;
                this.mapLineIdToAddress = mapLineIDAddr;
                this.mapAddressToLineId = mapAddrLineID;
                return true;
            }
            catch //(Exception e)
            {
//                MainManager.WriteError(e);
                return false;
            }

        }
        public bool Save()
        {
            try
            {
                XmlDocument doc = new XmlDocument();

                XmlElement rootElement = doc.CreateElement("DebuggerDesignEngine");
                XmlHandler.AddAttribute(doc, rootElement, "LineIDCounter", this.lineIdCounter.ToString());

                XmlElement mappingItems = doc.CreateElement("MappingItems");
                foreach (KeyValuePair<int, ProgrammingLocation> keyValuePair in mapLineIdToAddress)
                {
                    try
                    {
                        XmlElement cacheItemElement = doc.CreateElement("CacheItem");

                        XmlHandler.AddAttribute(doc, cacheItemElement, "Key", keyValuePair.Key.ToString());
                        cacheItemElement.AppendChild(keyValuePair.Value.StoreTo(doc));

                        mappingItems.AppendChild(cacheItemElement);
                    }
                    catch //(Exception e)
                    {
                    //    MainManager.WriteError(e);
                    }
                }
                string fileName = OutputPath;
                if (!string.IsNullOrEmpty(fileName))
                {
                    rootElement.AppendChild(mappingItems);
                    doc.AppendChild(rootElement);
                    string dirname = fileName.Remove(fileName.LastIndexOf('\\'));
                    if (!Directory.Exists(dirname))
                        Directory.CreateDirectory(dirname);
                    doc.Save(fileName);
                }
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
           }
        }
        private static string OutputPath
        {
            get 
            { 
                var currentPrj = MainManager.CurrentProject;
                return currentPrj != null?currentPrj.OutputPathCPP + "\\Debugger.Design.Engine.xml":""; 
            }
        }

        #endregion        

        private void OnUpdateUI(DebuggerState state)
        {
            if (UpdateUI != null)
                UpdateUI(state);
        }
        public void ActiveFBDInstance(FbdFunctionBlock item)
        {
            if (item == null) throw new ArgumentNullException("item");

            if (debuggingFBDInstances != null)
                if (debuggingFBDInstances.ContainsKey(item))
                    if (activeFBDInstance == null ||
                        activeFBDInstance.FBDInstance != item)
                        SetActiveFBDInstance(debuggingFBDInstances[item]);
        }
    }

}
