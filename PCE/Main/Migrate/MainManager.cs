using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.CommonForms.WPF;
using DXS.PCE.Main.Dialog;
using DXS.EventLogger.LogManager;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DepMgt.Shared;
using DXS.PCE.Main.CheckProject;
using DXS.PCE.Main.StatusBar;
using DXS.PCE.Naming.Tools;
using DepConstants;

using DXS.EventLogger;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using Microsoft.VisualBasic.Devices;
using Syncfusion.Runtime.Serialization;

using DXS.PCE.Builder.CodeGenerator;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;

//using DXS.PCE.DownloadManager.Session;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.FFD;
using DXS.PCE.HSENetwork;
using DXS.PCE.Interfaces;
using DXS.PCE.Logging;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Output;
using DXS.PCE.Main.Preferences;
using DXS.PCE.Main.Progress;
using DXS.PCE.Main.Property;
using DXS.PCE.Main.Toolbox;
using GroupView = DXS.PCE.Main.Toolbox.GroupView;
using DXS.PCE.Project;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;
using FileProvider.FileServerWebService;
//using MainManagentExternal;
using Microsoft.Win32;
using Syncfusion.Windows.Forms;
using Syncfusion.Windows.Forms.Tools;
using Syncfusion.Windows.Forms.Tools.XPMenus;
using ZetaCompressionLibrary;
using CodeGenerator = DXS.PCE.Builder.CodeGenerator.CodeGenerator;
using DXS.PCE.VariableManagement;
using System.Drawing;
using Enum = System.Enum;
using FileProvider;
using DXS.PCE.Main.Overview;
using DXS.PCE.DataTypes.ErrorElements;
using SearchOption=System.IO.SearchOption;
using XmlHandler = XmlHandling.XmlHandler;
using ProjectNode = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project;

public delegate void ShowControlDelegateShowControlNoInvoke(Control control,bool controlVisiblity);

//using SecurityManager=DXSSecurity.SecurityManager;

namespace DXS.PCE.Main.Migrate
{
    // Shell-neutral MDI operations used by command dispatch. The legacy shell currently
    // implements this contract with Syncfusion; a native WinForms shell can provide
    // the same operations without changing engineering command logic.
    internal interface IMdiWindowLayoutHost
    {
        bool CanCreateHorizontalTabGroup();
        void CreateHorizontalTabGroup();
        bool CanCreateVerticalTabGroup();
        void CreateVerticalTabGroup();
        void DetachFromMdiContainer(bool preserveWindowState);
        void AttachToMdiContainer();
        void LayoutMdi(MdiLayout layout);
        Form[] GetMdiChildren();
    }

    public enum RepeatConfirmationType
    {
        No,
        NoToAll,
        YesToAll,
    }
    public class MainManager : IMainManager
    {
        #region Fields

        private static MainManager instance;
        //private readonly WatchManager watchManager = new WatchManager();

        public static CommandManager.MainChart MainChart { get; set; }

        private static LALRParser expressionParser;
        private static LALRParser ilparser;
        private static LALRParser stparser;
        private static LALRParser lightSTParser;
        private static LALRParser cffparser;
        public static string Path_Intilinalize_OpenDial;
        //private GoFunctionBlock watchingBlock;
        private readonly ErrorElementCollection errors = new ErrorElementCollection();
        private static readonly Page newPage;
        private static FileAccessor fileAccessor;
        private static bool loading;
        private static bool first = true;
        private static IUndoable curFocusedUndoable;
        private static IUndoable preFocusedUndoable;

        private static BarItem redoCounterItem;
        private static BarItem undoCounterItem;

        private static bool toolbarInitialized = false;

        private static string theme = "Default";
        private static Project.Project currentProject;
        private static readonly ToolStripMenuItem simulationStartMenu = new ToolStripMenuItem("Start Simulation");

        public static ToolStripMenuItem SimulationStopMenu
        {
            get { return simulationStopMenu; }
        }

        public static ToolStripMenuItem SimulationStartMenu
        {
            get { return simulationStartMenu; }
        }

        private static ToolStripMenuItem simulationStopMenu = new ToolStripMenuItem("Stop Simulation");

        private static ClipboardElementType clipboardElementType;
        public static ClipboardElementType ClipboardElementType 
        { 
            get { return clipboardElementType; } 
        set { clipboardElementType = value; } 
        }
        #region [ EventHandler's ToolBar ]

        private static Assembly assembly;
        private static LALRParser cffParser;
        public static bool ConnectionViaDal = false;
        private static string debugFileName = "";
        private const string PCE_REG_ADDR_PARAMETERS = @"SOFTWARE\Farineh\ProgrammingTools\Parameters";
        internal static bool showStepMessages = false;

        public ErrorElementCollection Errors
        {
            get { return errors; }
        }

        public static string[] StartupArgs { get; set; }
        #endregion

        #endregion

        private static bool _treeEditEnabled = true;
        private static bool _logicEditEnabled = true;
        private static bool _monitoringAndReportigEnabled = true;
        private static bool _hartAssetManagmentEnabled = false;
        private static bool _h1AssetManagmentEnabled = false;

        public static bool TreeEditEnabled
        {
            get { return _treeEditEnabled /*&& MainManager.Instance.AvailableMemoryCheckOk()*/; }
            set { _treeEditEnabled = value; }
        }

        public static bool LogicEditEnabled
        {
            get { return _logicEditEnabled /* && MainManager.Instance.AvailableMemoryCheckOk()*/; }
            set { _logicEditEnabled = value; }
        }

        public static bool MonitoringAndReportigEnabled
        {
            get { return _monitoringAndReportigEnabled  /*&& MainManager.Instance.AvailableMemoryCheckOk()*/; }
            set
            {
                _monitoringAndReportigEnabled = value;
                OnStatusChagedInteractive();
            }
        }


        private static BackgroundWorker _backgroundWorker;
        public static BackgroundWorker BackgroundWorker
        {
            get
            {
                return _backgroundWorker;
            }
        }
        public static bool NewThread { get; set; }
        private static Dictionary<FarinehType, XmlTreeViewAfterDoAction> _onLoadingFarinehTypes = new Dictionary<FarinehType, XmlTreeViewAfterDoAction>();
        public static Dictionary<FarinehType, XmlTreeViewAfterDoAction> OnLoadingFarinehTypes { get { return _onLoadingFarinehTypes; } }
        public static bool ShouldCancelLoad { get; set; }
        public static bool LoadingByNewThread
        {
            get
            {
                return Loading && NewThread;
            }
        }

        private static DateTime LastGarbageCollectionDone;

        private readonly static List<FarinehType> _farinehInstances = new List<FarinehType>();

        public static List<FarinehType> FarinehInstances
        {
            get { return _farinehInstances; }
        }

        private static RepeatConfirmationType autoCorrectSmartGuidOfFBInstances = RepeatConfirmationType.No;    

        public static RepeatConfirmationType AutoCorrectSmartGuidOfFBInstances
        {
            get { return autoCorrectSmartGuidOfFBInstances; }
            set { autoCorrectSmartGuidOfFBInstances = value; }
        }

        public static bool LogOnClose
        {
            get
            {
                var logOnClose = PreferenceAppSettings.LogOnCloseProject;
                return logOnClose;
            }
            
        }

        public static bool MemoryLogging
        {
            get
            {
                var memoryLogging = PreferenceAppSettings.MemoryLogging;
                return memoryLogging;
            }

        }

        #region Constructors

        public MainManager()
        {
            PCEEventLogger.BrandNameForInit = BrandNameEnum.APAT;
            var brandName = "FDSScript";           
            pceEventLogger = new PCEEventLogger(brandName);

            OccurError += project_OccurError;
            Errors.AfterInsertedError -= Body_AfterOccursError;
            Errors.AfterInsertedError += Body_AfterOccursError;
            //          FFDAL.AfterDALNodeDataChange += FFDAL_AfterDALNodeDataChange;
          

            
       }

        #endregion

        #region Properties

        public static bool CommandLineShowDialog { get; set; }

        public static MainManager ExistingInstance
        {
            get { return instance; }
        }

        internal ParentBarItem windowParentBarItem { get; set; }

        public static MainManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new MainManager();
                return instance;
            }
        }



        public static Cursor Cursor
        {
            get { return MainFormNew.Instance.Cursor; }
            set { MainFormNew.Instance.Cursor = value; }
        }

        internal static TabbedMDIManager tabbedMDIManager { get; set; }
        internal static IMdiWindowLayoutHost WindowLayoutHost { get; set; }
       

     

       

               

        public static MainFormNew MainPage
        {
            get { return MainFormNew.Instance; }
        }


        public static LALRParser LightSTParser
        {
            get { return lightSTParser; }
        }

        public LALRParser STParser
        {
            get { return stparser; }
        }

        public LALRParser ILParser
        {
            get { return ilparser; }
        }

        public static LALRParser ExpressionParser
        {
            get { return expressionParser; }
        }

        public static FileAccessor FileAccessor
        {
            get { return fileAccessor; }
            set
            {
                fileAccessor = value;
            }
        }

        private static bool startedUp;

        public static bool StartedUp
        {
            get { return startedUp; }
            set
            {
                startedUp = value;
                OnStatusChagedInteractive();
            }
        }

        public static bool BuildInProgress
        {
            get { return buildInProgress; }
            set
            {
                ChangeBlockModeEnabled = !value;
                RootMenuModeEnabled = !value;
                BlocksParamImportEnabled = !value;
                if (buildInProgress != value)
                {
                    buildInProgress = value;
                    OnStatusChagedInteractive();
                }
            }
        }

             
       
       
        public static bool ChangeBlockModeEnabled
        {
            get;
            set;
        }
        public static bool RootMenuModeEnabled
        {
            get;
            set;
        }
        public static bool BlocksParamImportEnabled
        {
            get;
            set;
        }
       
        

        public static void OnStatusChagedInteractive()
        {
            if (DesktopManager.ExistingInsance != null)
                DesktopManager.Instance.UpdateReadOnlyOfPages();
            if (MainChart != null)
                MainChart.CheckForTransitionsInteractive();
        }

        public static bool Loading
        {
            get { return loading; }
            set { loading = value; }
        }

        internal static PCEPropertyGrid PropertyGrid { get; set; }

        internal static ErrorlistView ErrorlistView1 { get; set; }

        internal static System.Windows.Forms.OpenFileDialog OpenFileDialog { get; set; }

        public static PCEToolbox ToolBox { get; set; }
        internal static System.Windows.Forms.SaveFileDialog SaveFileDialog { get; set; }


        internal static OverviewUI OverviewUI { get; set; }

        internal static BarItem BiExportToExcel { get; set; }
        internal static BarItem BiImportFromExcel { get; set; }

        public static BarItem BiLogin { get; set; }
        public static BarItem BiLogout { get; set; }
        public static BarItem BiSelectPointer { get; set; }
        public static BarItem BiSelectArea { get; set; }
        public static BarItem BiZoomIn { get; set; }
        public static BarItem BiZoomOut { get; set; }
        public static BarItem BiViewToolbox { get; set; }
        public static BarItem BiViewOutput { get; set; }
        public static BarItem BiViewErrors { get; set; }
        public static BarItem BiViewPropertyGrid { get; set; }
        public static BarItem BiViewVariableBrowser { get; set; }
        public static BarItem BiViewProjectExplorer { get; set; }
        public static BarItem BiViewWatch { get; set; }
        public static BarItem BiViewSearchResults { get; set; }


        public static OutputView OutputView { get; set; }

        public static RichTextBox Output { get { return OutputView.TextOutput; } }

        public static ParentBarItem BiIOPinsView { get; set; }


        public static SearchResultControl SearchResultControl { get; set; }

        public static Panel SearchResultPanel
        {
            get
            {
                if (SearchResultControl == null)
                    return null;
                return (Panel)SearchResultControl.Parent;
            }
        }

        public static ErrorManager ErrorManager { get; set; }

        public static IUndoable CurFocusedUndoable
        {
            get { return curFocusedUndoable; }
        }

        public static IUndoable PreFocusedUndoable
        {
            get { return preFocusedUndoable; }
        }

        public ParentBarItem pbiUndo { get; set; }
        public ParentBarItem pbiRedo { get; set; }

        public static ToolStripProgressBar ProgressBar { get; set; }

        public ImageList ToolBoxImages { get; set; }
        public static ToolStripStatusLabel StsCurrentUser { get; set; }
        public static ToolStripStatusLabel StsProjectName { get; set; }
        public static ToolStripStatusLabel StsProgramStatus { get; set; }
        public static ToolStripStatusLabel StsProgramSubStatus { get; set; }


        public BarItem BiSaveAs { get; set; }
        public BarItem BiPrint { get; set; }
        public BarItem BiSave { get; set; }
        public static BarItem BiBuildProject { get; set; }
        public BarItem BiReBuildProject { get; set; }
        public BarItem BiCheckPage { get; set; }
        public BarItem BiCopy { get; set; }
        public BarItem BiCut { get; set; }
        public BarItem BiPaste { get; set; }
        public BarItem BiUndo { get; set; }
        public BarItem BiRedo { get; set; }
        public BarItem BiCloseCurrentPage { get; set; }
        public BarItem BiFindNext { get; set; }
        public BarItem BiSelectAll { get; set; }
        public BarItem BiSelect { get; set; }
        public BarItem BiCloseProject { get; set; }
        public BarItem BiCancelLoadProject { get; set; }
        public BarItem biOpenLocalProject { get; set; }
        public BarItem biNewProject { get; set; }
        public BarItem BiDelete { get; set; }
        public BarItem BiFind { get; set; }
        public BarItem BiWorkSpace { get; set; }
         public BarItem BiSynchronization { get; set; }
        public BarItem BiViewPendingChanges { get; set; }
        public BarItem BiGetLatestVersion { get; set; }
        public BarItem BiGetSpecificVersion { get; set; }
        public BarItem BiCheckInProject { get; set; }
        public BarItem BiCheckInDal { get; set; }
        public BarItem BiRestorationPoint { get; set; }
        public BarItem BiCreateRestorationPoint { get; set; }
        public BarItem BiRestoretoCheckPoint { get; set; }
        public BarItem BiHpiCommunication { get; set; }
        public BarItem BiHpiCommunicationProvide { get; set; }
        public BarItem BiHpiCommunicationRecieve { get; set; }
        public ParentBarItem VisualStylesParentBarItem { get; set; }
        public ParentBarItem Office2007ParentBarItem { get; set; }
        public MainFrameBarManager mainFrameBarManager1 { get; set; }
        public ParentBarItem debugParentBarItem { get; set; }
        public TabControlAdv tabControl { get; set; }
        public BarItem biMonitoringState { get; set; }
        public DebuggingFbdInstanceWindow debuggingFbdInstanceWindow1 { get; set; }
        public ImageList ToolBarImages { get; set; }
        public ParentBarItem biOpen { get; set; }
        public static ParentBarItem pbiFile { get; set; }
        public static ParentBarItem pbiEdit { get; set; }
        public static ParentBarItem pbiTools { get; set; }
        public static ParentBarItem pbiProjectServer { get; set; }
        public static ParentBarItem pbiHelp { get; set; }
        public static ParentBarItem pbiDebug { get; set; }
        public static ParentBarItem pbiBuild { get; set; }
        public static ParentBarItem pbiView { get; set; }
        public static Bar BarBuild { get; set; }
        public static Bar BarFile { get; set; }
        public static Bar BarEdit { get; set; }
        public static Bar BarHelp { get; set; }
        public static Bar BarMainMenu { get; set; }

        #endregion

        #region Methods

        private int GarbageCollectionCount = 1;
        private void Application_Idle(object sender, EventArgs e)
        {
            try
            {
                if (BuildInProgress || Loading || LoadingByNewThread )
                    return;
                var dif = (DateTime.Now - LastGarbageCollectionDone).TotalSeconds;
                if(dif > 10)
                {
                    AvailableMemoryCheckOk();
              //      WriteInfo("Calling MainManager.CollectGC() --> Call #:" + GarbageCollectionCount+" Call Time: " + DateTime.Now);
                    MainManager.CollectGC();
                    LastGarbageCollectionDone = DateTime.Now;
                    GarbageCollectionCount++;
                }
                if (WrapperErrors.Count > 0)
                {

                    for (int i = 0; i < WrapperErrors.Count; i++)
                    {
                        var wrapperError = WrapperErrors.Dequeue();
                        if (wrapperError is Exception)
                        {
                            var wrapExcep = wrapperError as Exception;
                            WriteError(wrapExcep);
                        }
                        else if (wrapperError is string)
                        {
                            var strWrapErr = wrapperError as string;
                            WriteError(strWrapErr);
                        }
                    }
                }

                    
            }
            catch (Exception ee)
            {
                WriteError(ee);
            }
        }


        private static string GetMemoryUsage()
        {
            /*
            PrivateMemorySize
            The number of bytes that the associated process has allocated that cannot be shared with other processes.
            PeakVirtualMemorySize
            The maximum amount of virtual memory that the process has requested.
            PeakPagedMemorySize
            The maximum amount of memory that the associated process has allocated that could be written to the virtual paging file.
            PagedSystemMemorySize
            The amount of memory that the system has allocated on behalf of the associated process that can be written to the virtual memory paging file.
            PagedMemorySize
            The amount of memory that the associated process has allocated that can be written to the virtual memory paging file.
            NonpagedSystemMemorySize
            The amount of memory that the system has allocated on behalf of the associated process that cannot be written to the virtual memory paging file.
            */
            double f = 1024.0 * 1024.0;
            
                var p = Process.GetCurrentProcess();
            var res =DateTime.Now.ToString() +"\t" + (p.PrivateMemorySize64/f).ToString("#.##0") + "\t";
            res += (p.WorkingSet64 / f).ToString("#.##0") + "\t";
            res += (p.PeakVirtualMemorySize64 / f).ToString("#.##0") + "\t";
            res += (p.PeakPagedMemorySize64 / f).ToString("#.##0") + "\t";
            res += (p.PagedSystemMemorySize64 / f).ToString("#.##0") + "\t";
            res += (p.PagedMemorySize64 / f).ToString("#.##0") + "\t";
            res += (p.NonpagedSystemMemorySize64 / f).ToString("#.##0") + "\t";
                //Console.WriteLine("Private memory size64: {0}", (p.PrivateMemorySize64 / f).ToString("#,##0"));
                //Console.WriteLine("Working Set size64: {0}", (p.WorkingSet64 / f).ToString("#,##0"));
                //Console.WriteLine("Peak virtual memory size64: {0}", (p.PeakVirtualMemorySize64 / f).ToString("#,##0"));
                //Console.WriteLine("Peak paged memory size64: {0}", (p.PeakPagedMemorySize64 / f).ToString("#,##0"));
                //Console.WriteLine("Paged system memory size64: {0}", (p.PagedSystemMemorySize64 / f).ToString("#,##0"));
                //Console.WriteLine("Paged memory size64: {0}", (p.PagedMemorySize64 / f).ToString("#,##0"));
                //Console.WriteLine("Nonpaged system memory size64: {0}", (p.NonpagedSystemMemorySize64 / f).ToString("#,##0"));
            return res;
        }


        public bool CheckIfCurrentMemoryIsCritical(out float privateSizeInMB, out float virtualSize)
        {
            privateSizeInMB = -1;
            virtualSize = -1;
            try
            {
                var currentProcess = GetMemorySize(out privateSizeInMB, out virtualSize);
                var dif = Math.Round((privateSizeInMB / (double)virtualSize), 2);
                var res = ((dif > .80 && privateSizeInMB > 500) ||
                           (dif > .70 && privateSizeInMB > 750) ||
                           (dif > .60 && privateSizeInMB > 1000));
                if (res)
                {
                    WriteInfo("Optimizing Current Memory Usages...");
                    CollectGC();
                    Thread.Sleep(200);
                    currentProcess = GetMemorySize(out privateSizeInMB, out virtualSize);
                    dif = Math.Round((privateSizeInMB / (double)virtualSize), 2);
                    res = ((dif > .80 && privateSizeInMB > 500) ||
                           (dif > .70 && privateSizeInMB > 750) ||
                           (dif > .60 && privateSizeInMB > 1000));

                    var availablePhysicalMemoryMb = ComputerInfo.AvailablePhysicalMemory / 1024 / 1024;
                    var availableVirtualMemoryMb = ComputerInfo.AvailableVirtualMemory / 1024 / 1024;
            
                    var memStr = privateSizeInMB + " MB";
                    if (privateSizeInMB > 1023)
                    {
                        memStr = privateSizeInMB / 1024 + " GB";
                    }
                    res &= (availablePhysicalMemoryMb < 300 /*&& availableVirtualMemoryMb < 300*/);
                    if (res)
                    {
                        var message = string.Format("Current PCE used Memory is Critical: PCE Used Private Memory={0}. ComputerInfo.AvailablePhysicalMemory={1}, ComputerInfo.AvailableVirtualMemory={2}.", memStr, availablePhysicalMemoryMb, availableVirtualMemoryMb);
                        WriteWarning(message);
                    }


                }
                return res;
            }
            catch (Exception e)
            {
                WriteError(e);
                CollectGC();
                return false;
            }
        }

        public static Process GetMemorySize(out float privateSizeInMB, out float virtualSize)
        {
            var currentProcess = Process.GetCurrentProcess();
            privateSizeInMB = (currentProcess.PrivateMemorySize64/1024)/1024;
            virtualSize = (currentProcess.VirtualMemorySize64 / 1024) / 1024;
            return currentProcess;
        }

        public static bool CheckIfCurrentMemoryIsNearCritical()
        {
            float privateSizeInMB;
            float virtualSize;
            return Instance.CheckIfCurrentMemoryIsCritical(out privateSizeInMB, out virtualSize);
        }

        public bool CheckIfCurrentMemoryIsNearCritical(out float privateSizeInMB, out float virtualSize)
        {
            var currentProcess = Process.GetCurrentProcess();
            privateSizeInMB = (currentProcess.PrivateMemorySize64/1024)/1024;
            virtualSize = (currentProcess.VirtualMemorySize64/1024)/1024;
            var dif = Math.Round((privateSizeInMB / (double)virtualSize), 2);
            var res = ((dif > .80 && privateSizeInMB > 400) ||
                    (dif > .70 && privateSizeInMB > 600) ||
                    (dif > .60 && privateSizeInMB > 800));
            if (res)
            {
                //MainO
                //WriteInfo("Memory Optimization done in CurrentMemory Unit");
                MainManager.CollectGC();
                Thread.Sleep(200);
                currentProcess = Process.GetCurrentProcess();
                privateSizeInMB = (currentProcess.PrivateMemorySize64 / 1024) / 1024;
                virtualSize = (currentProcess.VirtualMemorySize64 / 1024) / 1024;
                dif = Math.Round((privateSizeInMB / (double)virtualSize), 2);
                res = ((dif > .80 && privateSizeInMB > 400) ||
                    (dif > .70 && privateSizeInMB > 600) ||
                    (dif > .60 && privateSizeInMB > 800));
           
            }
            return res;
        }

        private ComputerInfo _computerInfo;
        public ComputerInfo ComputerInfo
        {
            get
            {
                if(_computerInfo == null)
                    _computerInfo = new ComputerInfo();
                return _computerInfo;
            }
        }

        private int _memoryWarningMessageCount;
        internal bool AvailableMemoryCheckOk()
        {
            const int maxMemoryMessageCount = 3;
            if (_memoryWarningMessageCount > maxMemoryMessageCount)
                return false;

            float privateSizeInMB;
            float virtualSize;
            if (CheckIfCurrentMemoryIsCritical(out privateSizeInMB, out virtualSize))
            {
                var availablePhysicalMemoryMb = ComputerInfo.AvailablePhysicalMemory / 1024 / 1024;
                var availableVirtualMemoryMb = ComputerInfo.AvailableVirtualMemory / 1024 / 1024;
                var memoryInfo = string.Format(", AvailablePhysicalMemory= {0} MB, AvailablePhysicalMemory= {1} MB", availablePhysicalMemoryMb, availableVirtualMemoryMb);
                var memStr = privateSizeInMB + " MB";
                if (privateSizeInMB > 1023)
                {
                    memStr = privateSizeInMB/1024 + " GB";
                }

                var message =
                    string.Format("Current PCE used Memory is Critical: PCE Used Private Memory =" + memStr + memoryInfo +
                                  ". Please restart PCE to free some memory." /*, , dif * 100*/);
                if (_memoryWarningMessageCount == maxMemoryMessageCount)
                {
                    message += Environment.NewLine +
                               "PCE Used Memory is Critical. Application is being closed automatically Now...";
                }
                ShowMessageBox(message, "PCE Memory Critical", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                WriteError(message);
                _memoryWarningMessageCount++;
                PceEventLogger.ForceSaveAllCategories();
                if (_memoryWarningMessageCount == maxMemoryMessageCount)
                {
                    Process.GetCurrentProcess().Kill();
                }
                return false;
            }
            else
            {
                _memoryWarningMessageCount = 0;
            }
            return true;
        }

        public static DialogResult ShowMessageBox(string text, string caption, MessageBoxButtons messageBoxButtons = MessageBoxButtons.OK, MessageBoxIcon messageBoxIcon = MessageBoxIcon.Information)
        {
            var topMostForms = Instance.HideOpenForms();
            var res = DialogManager.Show(text, caption, messageBoxButtons, messageBoxIcon);
            Instance.RestoreOpenForms(topMostForms);
            return res;
        }

        private List<Form> HideOpenForms()
        {
            FormCollection fc = Application.OpenForms;
            var topMostForms = new List<Form>();
            foreach (Form frm in fc)
            {
                if (frm.TopMost)
                    topMostForms.Add(frm);                    
            }
            foreach (var topMostForm in topMostForms)
            {
                topMostForm.Hide();
            }
            Application.DoEvents();
            return topMostForms;
        }

        private void RestoreOpenForms(List<Form> topMostForms)
        {            
            foreach (var topMostForm in topMostForms)
            {
                topMostForm.StartPosition = FormStartPosition.CenterScreen; 
                topMostForm.Show();
            }
            Application.DoEvents();
        }

        private static bool OpenProject()
        {
            return OpenProject("");
        }

        internal void labelStatusSetText(string pLabelStatusText)
        {
//            LabelStatus.Text = pLabelStatusText;
            StatusBarManager.Instance.ProgramSubStatus = pLabelStatusText;
        }

        public void AddErrorUI(ErrorElementBase err, int errIndex)
        {
        }


        internal static void ShowStepMessage(string message)
        {
            if (showStepMessages)
            {
                DialogManager.ShowInfo(message);
            }
        }

      

        internal static void PastCursor()
        {
            MainPage.PastCursor();
        }

    

        private static RepeatConfirmationType autoCorrectOutCasts = RepeatConfirmationType.No;

        public static RepeatConfirmationType AutoCorrectOutCast
        {
            get { return autoCorrectOutCasts; }
            set { autoCorrectOutCasts = value; }
        }

        public static void SaveProject(bool changeCursor,bool SaveDIS=true)
        {
            WritePlanInfo("Start of SaveProject()", null, "Memory");
          
            //Cursor recentCursor = Cursor;
            try
            {
                if (CurrentProject == null)
                {
                    return;             
                }
                if (!Instance.AvailableMemoryCheckOk())
                {
                    DialogManager.ShowError("Cannot save project when Application Memory is Critical...Aborting save...", "Save Error");
                    return;
                }
                MainManager.WriteInfo("Saving Project \""+CurrentProject.Name+"\"");
                //  WaitCursor();
                WaitCursor();
                //if (changeCursor)
                //{
                //    WaitCursor();
                //}
                MainPage.Enabled = false;

                string fileName = CurrentProject.FileName;

                //add new project event to windows Event viewer
                Instance.PceEventLogger.WriteInfo(Instance,
                                         CurrentProject.Name + " just saved!\r\nProject file name : " +
                                         CurrentProject.FileName + "\r\nProject Directory : " + CurrentProject.FullPath);
                if (!string.IsNullOrEmpty(fileName))
                {
                    Save(fileName,SaveDIS);
                }
                else
                {
                    SaveAsDialog();
                }
              
            }
            catch (Exception e)
            {
                ProgressBarManager.Instance.itemProgressBarSetVisibility(false);
                ProgressBarManager.Instance.itemProgressBarSetValue(0);
                Application.DoEvents();
                Console.Out.WriteLine(e.Message);
                WriteError(e);
                //PastCursor();
                PastCursor();
            }
            MainPage.Enabled = true;
            if (changeCursor)
            {
                PastCursor();
                //    Cursor = recentCursor;
            }
            WriteInfo("Project \"" + CurrentProject.Name + "\" was saved successfully");
            WritePlanInfo("End of SaveProject()", null, "Memory");
          
        }

        public static void WaitCursor()
        {
            MainPage.WaitCursor();
        }
        public static void DefaultCursor()
        {
            MainPage.DefaultCursor();
        }

        internal static bool CloseProject(bool retVal)
        {
            
            WriteInfo("Closing Project"+(CurrentProject!=null? "\"" + CurrentProject.Name+"\"":"")+" ...");

            WaitCursor();
            if (CurrentProject != null)
            {
                //ProjectServerInterface.Instance.CloseProjectActions();
                //ProjectServerInterface.Instance = null;
                if (!EditorsSaved())
                {
                    DialogResult result =
                        DialogManager.Show(
                            "This operation will close current project, Do you want to Save changes to your project?",
                            "Confirm Close Project",
                            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

                    if (result == DialogResult.Cancel)
                    {
                        PastCursor();
                        return false;
                    }
                    if (result == DialogResult.Yes || result == DialogResult.No)
                    {
                        var loadingValue = Loading;
                        Loading = false;
                        if (result == DialogResult.Yes)
                        {
                            WriteInfo("Saving Project \"" + CurrentProject.Name + "\" ...");
                            SaveProject(false);
                            WriteInfo("Project Saved \"" + CurrentProject.Name + "\"");
                        }
                        Loading = loadingValue;
                        OverviewManager.OverviewUI.Clear();
                        CurrentProject.Close();
                        CurrentProject = null;
                    }
                }
                else
                {
                    DialogResult result =
                        DialogManager.ShowQuestionWarning(
                            "This operation will close current project, Do you want to continue?",
                            "Confirm Close Project");

                    if (result == DialogResult.No)
                    {
                        PastCursor();
                        return false;
                    }

                    if (result == DialogResult.Yes)
                    {
                        CloseProject();
                        CurrentProject = null;
                    }
                }
            }
            ClearErrorList();
            //            BiImportFromExcel.Enabled = false;
            //            BiExportToExcel.Enabled = false;
            PastCursor();
            ProjectExplorer.XmlTreeNodeType.Project.Instance = null;           
            WriteInfo("Project Closed");
            return true;
        }

        public static bool IsProjectSaved()
        {
            return EditorsSaved() ;
        }

        public static void DoCancelLoadProject()
        {
            ShouldCancelLoad = true;
        }

        public static bool CloseProject()
        {
            if (CurrentProject !=null)
            {
                WriteInfo("Closing Project...");
            }
            WaitCursor();
            if (CurrentProject == null)
            {
                FileAccessor = null;
                PastCursor();
                return true;
            }

            var editorsSaved = EditorsSaved();
            if (!editorsSaved)
            {
                DialogResult result =
                    DialogManager.Show(
                        "This operation will close your project, Do you want to Save changes to your project?",
                        "Confirm Close Project",
                        MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1);

                if (result == DialogResult.Cancel)
                {
                    //                    BiProjectSecurityManager.Visible = true;
                    PastCursor();
                    return false;
                }
                //                if (result == DialogResult.No)
                //                {
                //                    BiProjectSecurityManager.Visible = true;
                //                }

                WriteInfo("Saving Project..."+currentProject.Name);
                if (result == DialogResult.Yes)
                {
                    SaveProject(false);
                }
                WriteInfo("Project..." + currentProject.Name + " Saved successfully");
            }

            CloseProjectResetIDE();
            
           

            UpdateStatusProjectName("");
            WriteInfo("Project Closed");            
            return true;
        }

        public static VariableBrowser.VariableBrowser variableBrowser1 { get; set; }

        private static void CloseProjectResetIDE()
        {
            try
            {
                SearchResultControl.clear();
                ToolBox.ClearAll();
                variableBrowser1.Clear();
                //add new project event to windows Event viewer
                Instance.PceEventLogger.WriteInfo(Instance, "Closing project " + CurrentProject.Name);
                
                if (HseNetwork.Instance!=null)
                    foreach (var device in HseNetwork.Instance.Devices)
                    {
                        device.ClearOnClose();
                    }
                Instance.ProjectExplorerTree.CloseProject();
                if (CurrentProject != null)
                    CurrentProject.Close();
                CurrentProject = null;
                Instance.UpdateButtonsEnabled();
                Instance.UpdateFormCaption();
                FileAccessor = null;
                BiImportFromExcel.Enabled = false;
                BiExportToExcel.Enabled = false;
                ClearErrorList();
                PastCursor();
                OverviewManager.GoOverview.Observed = null;
                PropertyGrid.SelectedObject = null;
                _onLoadingFarinehTypes.Clear();
                PouBaseDictionary.Clear();
                FontNameDictonary.Clear();
              
                ObjectCountManager.Instance.Clear();
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

     

       

        private readonly PCEEventLogger pceEventLogger;

        public PCEEventLogger PceEventLogger
        {
            get { return pceEventLogger; }
        }

        public static Project.Project CurrentProject
        {
            get { return currentProject; }
            set
            {
                currentProject = value;
                OnStatusChagedInteractive();
            }
        }

        public static string InfoCashe = "";
        public static void ClearInfoCache()
        {
            MainOutputManager.AppendText(InfoCashe);
            InfoCashe = "";
        }

        private static bool infoTextCacheEnabled;
        public static bool InfoTextCacheEnabled
        {
            get
            { return infoTextCacheEnabled; }
            set
            {
                //if (!value && infoTextCacheEnabled)
                //{
                //    ClearInfoCache();
                //}
                //infoTextCacheEnabled = value;
            }
        }

        public static void SaveLogFile(string categoryName)
        {
            ExistingInstance.PceEventLogger.SaveLogFile(categoryName);
        }


        #region Write Error,Info,...

        public static void WritePlanInfo(string s, object obj = null, string categoryName = "", string actionType = "")
        {
            if (MemoryLogging)
            {
                float privateSizeInMB;
                float virtualSize;
                Instance.CheckIfCurrentMemoryIsCritical(out privateSizeInMB, out virtualSize);
                var exteraTxt = "";
                if (obj != null)
                {
                    var bf = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                    MemoryStream ms = new MemoryStream();
                    byte[] Array;
                    bf.Serialize(ms, obj);
                    Array = ms.ToArray();
                    var objSize = Array.Length;
                    exteraTxt += "\tSize: " + objSize + "\tType: " + obj.GetType();
                }
                exteraTxt += string.Format("\tPrivateSizeInMB: {0}\tVirtualSize: {1}\t", privateSizeInMB, virtualSize);
                WriteInfo(s + exteraTxt, categoryName, actionType);

                var outPath = CurrentProject != null ? CurrentProject.PCEPath : @"C:\";
               
            }

        }


        public static void WriteInfo(string s, string categoryName = "", string actionType = "")
        {
            EventLogManager.Instance.AddInfoToQueue(s, categoryName, actionType);

        }

        public static void WriteError(Exception exception, string categoryName = "", string actionType = "")
        {
            EventLogManager.Instance.AddErrorToQueue(exception, categoryName, actionType);
        }

        public static void WriteError(string s, string categoryName = "", string actionType = "")
        {
            EventLogManager.Instance.AddErrorToQueue(s, categoryName, actionType);
        }

        public static void WriteError(string additionalMessage, Exception e, string categoryName = "", string actionType = "")
        {
            EventLogManager.Instance.AddErrorToQueue(e, categoryName, actionType, additionalMessage);
        }

        public static void WriteWarning(string s, string categoryName = "", string actionType = "")
        {
            EventLogManager.Instance.AddWarningToQueue(s, categoryName, actionType);
        }

        public static void WriteMonitoringInfo(string s)
        {
            WriteMonitoringInfo(s, DateTime.Now);
        }
        public static void WriteMonitoringInfo(string s, DateTime dateTime, string categoryName = "PCEMonitoring", string actionType = "")
        {
            EventLogManager.Instance.AddMonitoringToQueue(s, dateTime, categoryName, actionType);
        } 



        Queue<Object> WrapperErrors = new Queue<object>();
        public void WriteErrorFromWrapper(Exception exception)
        {
            WrapperErrors.Enqueue(exception);
        }

             

        #endregion

        
        public void RebuildProject()
        {
            if (CurrentProject != null)
            {
                var buildOptions = new BuildOptionController();
                var BuildSimulation = true;
                var BuildHSEDevice = true;
                
                    var frmBuildOptions = new frmBuildOptions();
                    frmBuildOptions.BuildOptionController = buildOptions;
                    frmBuildOptions.ConfigBuildOptions();
               
                if (Directory.Exists(CurrentProject.OutputPathCPP))
                {
                    CodeGenerator.DeleteDirectory(CurrentProject.OutputPathCPP);
                }
                Directory.CreateDirectory(CurrentProject.OutputPathCPP);
                CodeGenerator.ClearBuildData();

                if (!BuildProject(true))
                {
                    DialogManager.ShowError("Build failed. try again!", "Error : Building error");
                }
            }
        }
        public bool BuildProject()
        {
            var buildOptions = new BuildOptionController();
            var buildOptsConfiged = buildOptions.ConfigBuildOptions();
            if (!buildOptsConfiged)
                return false;
            return BuildProject(false);
        }

        public bool BuildProject(bool pIsRebuild = false)
        {
            BuildInProgress = true;
            CodeGenerator.BuildProcessValidity = true;
            var startTime = DateTime.Now;
            if (CurrentProject == null)
                return false;
            Errors.Clear();
            ClearErrorList();
            WaitCursor();

            CacheModifiedPous();
            SaveProject(false);
            bool result = false;

            
            Project.Project.UseCache = true;
            try
            {
                if (StaticNums.isCSharp)
                {
                    var cSharpBuilder =
                        new CSharpBuilder();

                    string[] sourcesStr;
                    result = CodeGenerator.BuildProject(cSharpBuilder, out sourcesStr, Errors,pIsRebuild);
                    //SetDebuggingEnable(false);
                    if (result)
                    {
                        var compileResults = cSharpBuilder.BuildAssembly(sourcesStr);
                        
                    }
                }
                else
                {
                    result = CodeGenerator.BuildProject(Errors, pIsRebuild);
                   

                }


                if (result)
                    DebuggerDesignEngine.Instance.Save();
                PastCursor();

               
                if (ErrorlistView1.Items.Count > 0)
                {
                    MainManager.WriteInfo(" BuildProject() ShowControl(ErrorlistView1)");
                    ShowControl(ErrorlistView1);
                }
            }
            catch (Exception e)
            {
                WriteError(e);
            }
            Project.Project.UseCache = false;

            CodeGenerator.ShouldCancelBuildThread = false;
            var instanceVariablesId = InstanceVariablesId.Instance;
            if (instanceVariablesId != null)
                instanceVariablesId.close();
            //BuildInProgress = false;
            ClearModifiedPousCache();
            return result;
        }

        private void CacheModifiedPous()
        {
            foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                try
                {
                    pou.LogicallyModifiedAndCurrentlySaved = pou.LogicallyModified;
                }
                catch (Exception e)
                {
                    WriteError(e);
                }
            
        }
        private void ClearModifiedPousCache()
        {
            foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                pou.LogicallyModifiedAndCurrentlySaved = false;
            
        }

        public void OpenGrammar()
        {
//            assembly = Assembly.LoadFrom(Application.ExecutablePath);
            //Stream st;
            string stgrammerFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "ST.cgt");

            string ilgrammerFileName =Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
           "Resources",
           "Configuration",
            "IL.cgt");
            string cffgrammerFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "CFF.cgt");

            WriteInfo("Reading file...");
            //            long t1 = DateTime.Now.Ticks;
            try
            {
                var STReader = new CGTReader(stgrammerFileName);
                var ILReader = new CGTReader(ilgrammerFileName);
                var CFFReader = new CGTReader(cffgrammerFileName);
                stparser = STReader.CreateNewParser(null);
                ilparser = ILReader.CreateNewParser(null);
                expressionParser = STReader.CreateNewParser(null);
                CffParser = CFFReader.CreateNewParser(null);
                stparser.CompileLanguageType = CompileLanguageTypeEnum.ST;
                ilparser.CompileLanguageType = CompileLanguageTypeEnum.IL;
                lightSTParser = STReader.CreateNewParser(null);
                expressionParser.CompileLanguageType = CompileLanguageTypeEnum.ST;
                CffParser.CompileLanguageType = CompileLanguageTypeEnum.CFF;
                //long t2 = DateTime.Now.Ticks;
                //WriteInfo(String.Format("Reading the Compiled Grammar Table File took {0}ms", (t2 - t1)/10000));
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public static void OpenProjectDialog()
        {
            bool isNewEWS = OpenProject();     

        }

        private static string initDirectory = "";
        private static bool buildInProgress;

        public static string InitDirectory
        {
            get
            {
                if (string.IsNullOrEmpty(initDirectory))
                    return initDirectory = getInitPathFromRegistry();
                return initDirectory;
            }
            set
            {
                Instance.RefreshDialogDefpathes();
                initDirectory = value;
            }
        }

        public static DockingManager MainPageDockingManager { get; set; }


        private Thread LoadUnloadedPousThread;

        private void CompletePouLoad()
        {
            ProjectExplorerTree.Enabled = true;
            //Monitori
            CurrentProject.LoadUnloadedPous();
        }

        public static bool HackHseLdAddresses = false;

        private static void HackHseLdAddressesReplace(string filePath)
        {
            if(!HackHseLdAddresses)
                return;
            if (CurrentProject == null || CurrentProject.ProjectVersion == null)
                return;
#if HISTT//2
            if (CurrentProject.ProjectVersion.SaveProjectVersion == SaveProjectVersion.PCE)
            {
                var path = Instance.CreateProjectZipFile();
                if (!string.IsNullOrEmpty(path))
                    WriteInfo("Project Back up created and saved on: " + path);
            }        
            const SaveProjectVersion newVersion = SaveProjectVersion.HIST;
#else
            if (CurrentProject.ProjectVersion.SaveProjectVersion == SaveProjectVersion.HIST)
            {
                DialogManager.ShowWarning("This project saved by HIST version last time.", "Pce Version Type");
            }
            const SaveProjectVersion newVersion = SaveProjectVersion.PCE;
#endif

            if(File.Exists(filePath))
            {
                try
                {
                    var txt = File.ReadAllText(filePath);
                    if (txt.Contains("FF03"))
                    {
                        var messageText = "Do you want to change device type from 'FF03' to 'FF01' and save it?";
                        var dialogRes = DialogManager.ShowQuestion(messageText, "Device support Confirmation");
                        if (dialogRes != DialogResult.Yes)
                            return;
                        var oldText1 = "manufacture-id-decive-type=\"654321FF03\"";
                        var newText1 = "manufacture-id-decive-type=\"654321FF01\"";
                        var oldText2 = @"\654321\FF03\010101.cff";
                        var newText2 = @"\654321\FF01\010101.cff";
                        txt = txt.Replace(oldText1, newText1);
                        txt = txt.Replace(oldText2, newText2);
                        File.WriteAllText(filePath, txt);

                     
                    }
                    var pceFiles = Directory.GetFiles(Path.GetDirectoryName(filePath), "*.*", SearchOption.AllDirectories);
                    foreach (var pceFile in pceFiles)
                    {
                        var pceText = File.ReadAllText(pceFile);
                        if (!pceText.Contains("654321FF03"))
                            continue;
                        pceText = pceText.Replace("654321FF03", "654321FF01");
                        File.WriteAllText(pceFile, pceText);
                    }
                }
                catch (Exception e)
                {
                    WriteError(e);
                }
            }

            CurrentProject.ProjectVersion.SaveProjectVersion = newVersion;
        }


        public static string CodeAttribute
        {
            get
            {
                XmlDocument doc = new XmlDocument();
                if (MainManager.CurrentProject == null) return "";
                string securityFilePath = MainManager.CurrentProject.FullPath + MainManager.CurrentProject.Name + ".prj";
                if (!File.Exists(securityFilePath)) return "";
                doc.Load(securityFilePath);
                XmlAttribute codeAttribute = GetSecurityHashAttribute(doc);
                if (codeAttribute != null)
                    return codeAttribute.Value;
                return "";
            }
            set
            { 
                XmlDocument doc = new XmlDocument();
                string securityFilePath = MainManager.CurrentProject.FullPath + MainManager.CurrentProject.Name + ".prj";
                doc.Load(securityFilePath);
                XmlAttribute codeAttribute = GetSecurityHashAttribute(doc);
                if (codeAttribute == null)
                {
                    if (doc.FirstChild != null)
                    {
                        XmlAttribute att = doc.CreateAttribute("Code");
                        att.Value = value;
                        doc.FirstChild.Attributes.Append(att);
                    }
                }
                else
                    codeAttribute.Value = value;
                doc.Save(securityFilePath);
            }
        }

        private static XmlAttribute GetSecurityHashAttribute(XmlDocument doc)
        {
            if (doc.FirstChild != null && doc.FirstChild.Attributes != null && doc.FirstChild.Attributes.GetNamedItem("Code") != null)
            {
                XmlAttribute codeAttribute = doc.FirstChild.Attributes["Code"];
                return codeAttribute;
            }
            return null;
        }

        private static DateTime loadStartTime;

        public static object OpenLock = new object(); //add miryousefi 99/05/14
        public static object LoadLock = new object(); //add miryousefi 99/05/14
        public static object LogLock = new object(); //add miryousefi 99/05/14
        public static bool OpenProject(string filePath)
        {
            OnLoadingFarinehTypes.Clear();
            Loading = true;
            CodeGenerator.ShouldCancelBuildThread = false;
            ShouldCancelLoad = false;
            bool retVal = true;
            loadStartTime = DateTime.Now;
            var secstartTime = DateTime.Now;
            SetShouldForceSaveForCompatibility(false, null);
            WritePlanInfo("Before Open Project", null, "Memory");
            try
            {
                OpenFileDialog.FilterIndex = 0;
                OpenFileDialog.RestoreDirectory = true;
                if (filePath == "")
                {
                    string extention = "";
                    extention += "prj files (*.prj)|*.prj|";
                    extention += "all files (*.*)|*.*";
                    OpenFileDialog.InitialDirectory = InitDirectory;
                    OpenFileDialog.AddExtension = true;
                    OpenFileDialog.DereferenceLinks = true;
                    OpenFileDialog.Filter = extention;
                    if (OpenFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        MainManager.IsLargeProject = false;
                        WriteInfo("");
                        loadStartTime = DateTime.Now;
                        filePath = OpenFileDialog.FileName;
                        secstartTime = DateTime.Now;

                        

                        if (CurrentProject != null)
                            CloseProject();

                        var path = System.IO.Path.GetDirectoryName(filePath);
                        if (path.Contains(" ") ||
                            path.Contains(".") ||
                            path.Contains("(") || path.Contains(")"))
                                                {
                                                    var genError = "Project Name contains invalid character: ['(' , ') ','  ',' , '.' ] , Please remove invalid character(s)  from the project path and try again";
                                                    MessageBox.Show(genError);
                                                    return false;
                                                }


                       
                    }
                    else
                    {
                        Loading = false;
                        PastCursor();
                        return false;
                    }

                    //bool folderNameProblem = false;
                    var invalidChars = new List<char>();

                    if (filePath.Contains('%'))
                        invalidChars.Add('%');


                    var s = filePath.Replace("\\", "%");
                    var pathParts = s.Split('%');
                    for (int w = 1; w < pathParts.Length - 1; w++)
                    {
                        var pathPart = pathParts[w];
                        if (!char.IsLetter(pathPart[0]) &&
                            (w < pathParts.Length - 2 || !char.IsLetterOrDigit(pathPart[0])))
                            invalidChars.Add(pathPart[0]);
                        for (int i = 1; i < pathPart.Length; i++)
                        {
                            var partLetter = pathPart[i];
                            if (!char.IsLetterOrDigit(partLetter) && partLetter != '_')
                                invalidChars.Add(pathPart[i]);
                        }
                    }
                    string folderErrorMessage = null;

                }
               
                MainPage.Enabled = false;
                if (!CloseProject(retVal))
                {
                    Loading = false;
                    MainPage.Enabled = true;
                    return false;
                }

                WaitCursor();
                string dirPath = filePath.Remove(filePath.LastIndexOf("\\")) + "\\";
                var doc = new XmlDocument();
                doc.Load(filePath);

                XmlAttribute codeAttribute = GetSecurityHashAttribute(doc);

                if (codeAttribute != null)
                {
                    string securityHash = codeAttribute.Value;

                    
                }

                string pcePath = Path.Combine(dirPath, "PCE");
                string ewsPath = Path.Combine(dirPath, "EWS");
                try
                {
                    if (!Directory.Exists(pcePath) && Directory.Exists(ewsPath))
                    {
                        Directory.Move(ewsPath, pcePath);
                    }
                }
                catch (Exception e)
                {
                    WriteError(e);
                }


                var projectTypeAttr = doc.FirstChild.Attributes.GetNamedItem("ProjectType");

                if (projectTypeAttr != null)
                {
                    var prjType = (ProjectType)System.Enum.Parse(typeof(ProjectType), projectTypeAttr.Value);
                }
                
                    CurrentProject = new LibraryProject(filePath.Replace(dirPath, "").Replace(".prj", ""), dirPath);


                var projectLoadStartTime = DateTime.Now;
                MainManager.WriteInfo("Load Current Project ......");
                CurrentProject.LoadProject(filePath, doc);
                WritePlanInfo("CurrentProject.LoadProject(filePath, doc)", null, "Memory");
                var projectLoadEndTime = DateTime.Now;
                var prLoadTime = projectLoadEndTime - projectLoadStartTime;
                WriteInfo("CurrentProject.LoadProject Time was " + prLoadTime.ToString());
                MainManager.WriteInfo(("CurrentProject.LoadProject Time was " + prLoadTime.ToString()));

                var endsecTime = DateTime.Now;
                var secTime = endsecTime - secstartTime;
                WriteInfo("Security Time was " + secTime.ToString());

                Instance.ClearMessages();
                StaticNums.Reset();
                WriteInfo("Loading project \"" + filePath + "\"");
                WaitCursor();

                try
                {
                    WritePlanInfo("Before MainPage.MdiChildren.Initialize();", null, "Memory");                  
                    MainPage.MdiChildren.Initialize();
                    WritePlanInfo("After MainPage.MdiChildren.Initialize();", null, "Memory");

                    WritePlanInfo("Before Dal Config", null, "Memory");
                    string TreeFileName = Path.Combine(CurrentProject.PCEPath, CurrentProject.Name + ".Tree");
                    HackHseLdAddressesReplace(TreeFileName);
                    try
                    {
                        var dalConfigStartTime = DateTime.Now;
                       
                        var dalConfigEndTime = DateTime.Now;
                        var dalConfigTime = dalConfigEndTime - dalConfigStartTime;
                        WriteInfo("dalConfig Time was " + dalConfigTime.ToString());
                    }
                    catch (Exception e)
                    {
                        DialogManager.ShowError("Error in Configuring DALExplorer:" + e.Message);
                        WriteError("Error in Configuring DALExplorer:", e);
                    }
                    WritePlanInfo("After Dal Config", null, "Memory");
                    var preStartTime = DateTime.Now;
                    WritePlanInfo("Before Instance.ProjectExplorerTree.OpenProject(TreeFileName);", null, "Memory");
                    lock (OpenLock)   // miryousefi  99 / 05 / 14
                    {
                        Instance.ProjectExplorerTree.OpenProject(TreeFileName);
                         if (ShouldCancelLoad)
                    {
                        WriteInfo("Load Project was canceled.");
                        //return false; 
                    }
                    }
                    lock(LoadLock)  // miryousefi  99 / 05 / 14
                    {
                        WritePlanInfo("After Instance.ProjectExplorerTree.OpenProject(TreeFileName);", null, "Memory");
                        var preEndTime = DateTime.Now;
                        var preLoadTime = preEndTime - preStartTime;
                        WriteInfo("ProjectExplorer Load Time was " + preLoadTime.ToString());
                        foreach (PouBase pou in BlockDepository.Instance.FunctionBlockDepository.UserDefinedFarinehFunctionBlocks)
                        {
                            if (pou.VariableManager != null)
                                pou.VariableManager.EnableOnChangeHandler();
                        }
                        WriteInfo("Project \"" + filePath + "\" Loaded");
                    }
                }
                catch (Exception e)
                {
                    DialogManager.ShowError("Error in loading project:" + e.Message, "Error in loading project");
                    WriteError("Error in loading project:", e);
                    CloseProject();
                    Loading = false;
                    PastCursor();
                    MainPage.Enabled = true;
                    return false;
                }
                PastCursor();
                WritePlanInfo("Before Update UI Form", null, "Memory");
                //add new project event to windows Event viewer
                lock (LogLock)  // miryousefi  99 / 05 / 14
                Instance.PceEventLogger.WriteInfo(null, "Openning project " + CurrentProject.Name);
                var componentInitStartTime = DateTime.Now;
                Instance.InitializeToolbars(true);
                Instance.UpdateButtonsEnabled();
                Instance.UpdateFormCaption();

                MainPage.Enabled = true;
                Application.DoEvents();
                WritePlanInfo("After Enable Main Page", null, "Memory");

                _backgroundWorker = new BackgroundWorker();
                _backgroundWorker.WorkerSupportsCancellation = true;
                _backgroundWorker.DoWork += new DoWorkEventHandler(backgroundWorker_DoWork);
                NewThread = true;
                _backgroundWorker.RunWorkerAsync();

                var componentInitEndTime = DateTime.Now;
               
                
                           
                UpdateStatusProjectName(MainManager.CurrentProject.Name);
            }
            catch (Exception e3) //open project has not been successful
            {
                ProgressBarManager.Instance.itemProgressBarSetVisibility(false);
                ProgressBarManager.Instance.itemProgressBarSetValue(0);
                Application.DoEvents();
                Console.Out.WriteLine(e3.Message);
                WriteError(e3);
                PastCursor();
            }
            
            Project.Project.UseCache = false;
            return retVal;
        }

        private static bool isLargeProject;

        internal static bool IsLargeProject
        {
            get { return isLargeProject; }
            set
            {
                isLargeProject = value;                
            }
        }

        private static void backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            MainManager.WriteInfo("backgroundWorker_DoWork()");
            LoadPouUsingThread();
           
            if (!ShouldCancelLoad)
            {
                if (MainPage.InvokeRequired)
                    MainPage.Invoke(new System.Action(DoBindToHpiPS));
                else
                    DoBindToHpiPS();
            }
            
        }

        private static void DoBindToHpiPS()
        {

        }

        private static List<PouFarinehType> ShouldForceSaveForCompatibilityPous = new List<PouFarinehType>();

        private static bool shouldForceSaveForCompatibility = false;
        public static bool ShouldForceSaveForCompatibility
        {
            get { return shouldForceSaveForCompatibility; }
            set { shouldForceSaveForCompatibility = value; }
        }

        public static void SetShouldForceSaveForCompatibility(bool shouldForceSaveForCompatibility, FbdFunctionFunctionBlockBase fbdFunctionBlock,string message ="GUID was not assigned, Autoassiging GUID...")
        {
            ShouldForceSaveForCompatibility = shouldForceSaveForCompatibility;
            if(ShouldForceSaveForCompatibility)
            {
                MainManager.WriteWarning("Block \""+fbdFunctionBlock.ParentBody.BodyName +"."+ fbdFunctionBlock.BlockTag +"\" "+message);
                var pou = fbdFunctionBlock.PouFarinehType;
                if(!ShouldForceSaveForCompatibilityPous.Contains(pou))
                    ShouldForceSaveForCompatibilityPous.Add(pou);
            }
            else
                ShouldForceSaveForCompatibilityPous.Clear();
        }

        

     

        private static void LoadPouUsingThread()
        {
            WritePlanInfo("Start of LoadPouUsingThread()", null, "Memory");
            //var startTime = DateTime.Now;
            DoActiveMenu(false);
            try
            {
                MainManager.CollectGC();
                LoadPousNew();
                if (ShouldCancelLoad)
                {
                    DoCancelLoad();
                    return;
                }
                CurrentProject.LoadUnloadedPous();

                //CurrentProject.CompLoadPous();
               
                BiImportFromExcel.Enabled = true;
                BiExportToExcel.Enabled = true;
                // WriteInfo("ComponentInitTime was " + componentInitime.ToString());
                BuildInProgress = false;
                            
            }
            catch (Exception e)
            {
                Console.WriteLine(e);

            }
            //finally
            //{
            //    Loading = false;
            //}
            PastCursor();
            MainPage.Enabled = true;
            var endTime = DateTime.Now;
            var loadTime = endTime - loadStartTime;
            WriteInfo("Load Time was " + loadTime);
            
            try
            {

                if (ShouldForceSaveForCompatibility)
                {
                    var dialogResult = DialogManager.ShowQuestion3Button("There are some compatibility issues for current project that needs save. Save Now?", "Save confirmation");
                    if (dialogResult == DialogResult.Yes)
                    {
                        //var csRootFoldr = (ControlStrategyFolder)ControlStrategiesRoot.Instance.Node.Tag;
                        //csRootFoldr.ForceSaveAllChildren();
                        bool autoSaveEnabled = true;
                        if (ShouldForceSaveForCompatibilityPous.Count > 20)
                        {
                            var msgRes = DialogManager.Show("Due to large number of ControlStrategies to be saved, PCE has to autosave during the load, Please ensure that you backuped your project before \"Load\" operation. Are you sure you want to \"Load\" with AutoSave?",
                                             "AutoSave Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                            if (msgRes != DialogResult.Yes)
                            {
                                return;
                            }
                            autoSaveEnabled = true;
                        }
                        float w = 0;
                        Page mustBeClosePage = null;
                        foreach (var shouldForceSaveForCompatibilityPou in ShouldForceSaveForCompatibilityPous)
                        {                            
                            shouldForceSaveForCompatibilityPou.AddForceSaveAction();
                            if (autoSaveEnabled)
                            {
                                try
                                {
                                    var page = shouldForceSaveForCompatibilityPou.GetPage();
                                    DesktopManager.Instance.OpenEditor(page, "", null);
                                    MainManager.WriteInfo(shouldForceSaveForCompatibilityPou.Name + ": Saving Editor " + page.Name + " ...");
                                    page.Editor.SaveEditorData();
                                    if (mustBeClosePage != null)
                                        DesktopManager.Instance.ClosePage(mustBeClosePage);
                                    mustBeClosePage = page;
                                }
                                catch (Exception e)
                                {
                                    WriteError(e);
                                }
                            }
                        }
                        if (mustBeClosePage != null)
                            DesktopManager.Instance.ClosePage(mustBeClosePage);
                        SaveProject(false);
                        SetShouldForceSaveForCompatibility(false, null);
                    }
                }
            }
            catch (Exception exception)
            {
                WriteError(exception);
            }
            finally
            {
                Loading = false;
                MainManager.OnStatusChagedInteractive();
                DoActiveMenu(true);
                NewThread = false;
            }            
            WritePlanInfo("End of LoadPouUsingThread()", null, "Memory");
        }

       public static void DoCancelLoad()
        {
            try
            {
                ShouldCancelLoad = true;
                SearchResultControl.clear();
                ToolBox.ClearAll();
                variableBrowser1.Clear();
                Instance.PceEventLogger.WriteInfo(Instance, "Closing project " + CurrentProject.Name);
                Instance.ProjectExplorerTree.CloseProject();
                if (CurrentProject != null)
                    CurrentProject.Close();
                CurrentProject = null;
                ClearErrorList();
                PastCursor();
                PropertyGrid.SelectedObject = null;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            Loading = false;
            OnStatusChagedInteractive();
            DoActiveMenu(true);
            NewThread = false;
        }

        private static void DoActiveMenu(bool activeStatus)
        {

            try
            {
                if (Instance.BiCancelLoadProject != null)
                    Instance.BiCancelLoadProject.Visible = !activeStatus;
                if (Instance.biOpenLocalProject != null)
                    Instance.biOpenLocalProject.Enabled = activeStatus;

                if (Instance.biNewProject != null)
                    Instance.biNewProject.Enabled = activeStatus;

             
                if (Instance.BiCloseProject != null)
                    Instance.BiCloseProject.Enabled = activeStatus;

                if (Instance.BiWorkSpace != null)
                    Instance.BiWorkSpace.Enabled = activeStatus;

                if (Instance.BiCheckPage != null)
                    Instance.BiCheckPage.Enabled = activeStatus;
                
                
                if (BiBuildProject != null)
                    BiBuildProject.Enabled = activeStatus;

                if (Instance.BiReBuildProject != null)
                    Instance.BiReBuildProject.Enabled = activeStatus;

                if (Instance.BiRestorationPoint != null)
                    Instance.BiRestorationPoint.Enabled = activeStatus;

                if (Instance.BiRestoretoCheckPoint != null)
                    Instance.BiRestoretoCheckPoint.Enabled = activeStatus;

                if (Instance.BiSave != null)
                    Instance.BiSave.Enabled = activeStatus;

                if (Instance.BiSaveAs != null)
                    Instance.BiSaveAs.Enabled = activeStatus;

                if (Instance.BiPrint != null)
                    Instance.BiPrint.Enabled = activeStatus;

                

                if (Instance.BiSynchronization != null)
                    Instance.BiSynchronization.Enabled = activeStatus;

                if (Instance.BiHpiCommunication != null)
                    Instance.BiHpiCommunication.Enabled = activeStatus;

                if (Instance.BiCloseCurrentPage != null)
                    Instance.BiCloseCurrentPage.Enabled = activeStatus;

                if (Instance.BiViewPendingChanges != null)
                    Instance.BiViewPendingChanges.Enabled = activeStatus;

                if (Instance.BiHpiCommunicationProvide != null)
                    Instance.BiHpiCommunicationProvide.Enabled = activeStatus;

                if (Instance.BiHpiCommunicationRecieve != null)
                    Instance.BiHpiCommunicationRecieve.Enabled = activeStatus;

            }
            catch (Exception e)
            {
                WriteError(e);
            }

            Application.DoEvents();
        }

        public static Dictionary<string, PouBase> PouBaseDictionary= new Dictionary<string, PouBase>();

        public static Dictionary<string, Font> FontNameDictonary = new Dictionary<string, Font>();

        public static Font GetFont(string fontStr)
        {
            try
            {
                if (!FontNameDictonary.ContainsKey(fontStr))
                {
                    var fc = new FontConverter();
                    var font = SystemFonts.DefaultFont;
                    try
                    {
                        var font1 = (Font)fc.ConvertFromString(fontStr);
                        font = font1;                        
                    }
                    catch (Exception e)
                    {
                        return font;
                    }
                    lock (FontNameDictonary)
                    {
                        if (!FontNameDictonary.ContainsKey(fontStr))
                            FontNameDictonary.Add(fontStr, font);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return FontNameDictonary[fontStr];
        }

        public static bool LoadListPrioritySuccessful { get; set; }

        private static readonly List<string> _skipLoadList = new List<string>();

        public static List<string> SkipLoadList
        {
            get { return _skipLoadList; }
        }
        private static readonly List<string> _skipLoadZones = new List<string>();

        public static List<string> SkipLoadZones
        {
            get { return _skipLoadZones; }
        }

        public static void LoadPousNew()
        {
            WritePlanInfo("Start of LoadPousNew()", null, "Memory");
            bool fastLoad = PreferenceAppSettings.FastLoad;
            PouBaseDictionary.Clear();
            WriteInfo("");
            
            
            try
            {
                bool loadSuccessful;
                bool scheduleLoadStarted=false;
                var loadList = LoadPousListPriorarity(out loadSuccessful);
                LoadListPrioritySuccessful = loadSuccessful;

                var mustLoad = new Dictionary<FarinehType,XmlTreeViewAfterDoAction>();
                foreach (var keyValuePair in loadList)
                {
                    foreach (KeyValuePair<FarinehType, XmlTreeViewAfterDoAction> xmlTreeViewAfterDoAction in OnLoadingFarinehTypes)
                    {
                        if (keyValuePair.Key == xmlTreeViewAfterDoAction.Key.Name && !mustLoad.ContainsKey(xmlTreeViewAfterDoAction.Key))
                        {
                            mustLoad.Add(xmlTreeViewAfterDoAction.Key, xmlTreeViewAfterDoAction.Value);                            
                        }
                    }
                }


                foreach (KeyValuePair<FarinehType, XmlTreeViewAfterDoAction> xmlTreeViewAfterDoAction in OnLoadingFarinehTypes)
                    if (!mustLoad.ContainsKey(xmlTreeViewAfterDoAction.Key))                       
                        mustLoad.Add(xmlTreeViewAfterDoAction.Key, xmlTreeViewAfterDoAction.Value);
                var i = 1;
                var j = 1;

              
                //fastLoad = false;
                if (fastLoad && loadSuccessful)
                    WriteInfo("Start New Pou Loading (Parallel) ...");
                else
                    WriteInfo("Start New Pou Loading (Serial) ...");
                
                if (fastLoad && loadSuccessful)
                {                
                    var parallelList = GetParallelList(mustLoad, loadList);
                    foreach (var parallel in parallelList)
                    {
                        //                        foreach (var dicItem in parallelList) //<  int, Dictionary < FarinehType, XmlTreeViewAfterDoAction >> 
                        //                      {
                        MainManager.WriteInfo("Loading List " + parallel.Key);
                        var parallelItemsStr = "";
                        foreach (var pair in parallel.Value)
                        {
                          //  if(pair.Key.)
                            parallelItemsStr += pair.Key.Node.Name + ",";
                        }
                        //                }

#if TestNonParallel
                        foreach (KeyValuePair<FarinehType, XmlTreeViewAfterDoAction> farinehType in parallel.Value)
#else
                        Parallel.ForEach(parallel.Value, (farinehType, loopState) =>
#endif
                        {
                            try
                            {

                                
                                if (ShouldCancelLoad)
                                {
                                    DoActiveMenu(true);
#if TestNonParallel
                                    break;
                                }
#else
                                    loopState.Break();
                                } 
#endif
                            var elemName = farinehType.Key.Name;
                            

                            //WriteInfo(
                            //    string.Format(
                            //        "({0}/{1}) {2} Loading: {3} ...", i++,
                            //        mustLoad.Count,
                            //        farinehType.Key.GetType().Name,
                            //        elemName));

                            farinehType.Key.DoAfterAdd(farinehType.Value);
                            Application.DoEvents();
                            WriteInfo(
                             string.Format(
                                 "({0}/{1}) {2} Load finished for {3} ...", i++,
                                 mustLoad.Count,
                                 farinehType.Key.GetType().Name,
                                 elemName));
                        }
                            catch (Exception e)
            {
                WriteError(e);
            }
#if TestNonParallel
        }
                    
#else
        }
                       );
#endif
                        foreach (var keyValuePair in parallel.Value)
                        {
                            if (ShouldCancelLoad)
                            {
                                DoActiveMenu(true);
                                break;
                            }
                            var pouFarinehType = keyValuePair.Key as PouFarinehType;
                            if (pouFarinehType != null)
                            {
                                try
                                {
                                    FunctionBlockDepository.Instance.UpdateFarinehFunctionBlocksCache();
                                    if (pouFarinehType.Pou != null)
                                    {
                                        pouFarinehType.Pou.UpdateStructDTCache();
                                        pouFarinehType.AddPouToDepository2();
                                    }
                                    WriteInfo(string.Format("({0}/{1}) {2} UpdateStructDTCache finished for {3} ...",
                                                            j++,
                                                            mustLoad.Count,
                                                            pouFarinehType.GetType().Name,
                                                            pouFarinehType.Name));
                                }
                                catch (Exception e)
                                {
                                    MainManager.WriteError(e);
                                }
                            }
                        }
                        if (ShouldCancelLoad)
                        {
                            DoActiveMenu(true);
                            break;
                        }
                    }
                }
                else
                {
                    foreach (var farinehType in mustLoad)
                    {
                        try
                        {
                            if (ShouldCancelLoad)
                            {
                                DoActiveMenu(true);
                                break;
                            }
                            
                            WriteInfo(string.Format("({0}/{1}) {2} Loading: {3} ...", i, mustLoad.Count,
                                                    farinehType.Key.GetType().Name, farinehType.Key.Name));
                            farinehType.Key.DoAfterAdd(farinehType.Value);
                            var pouFarinehType = farinehType.Key as PouFarinehType;
                            if (pouFarinehType != null)
                            {
                                FunctionBlockDepository.Instance.UpdateFarinehFunctionBlocksCache();
                                pouFarinehType.Pou.UpdateStructDTCache();
                                pouFarinehType.AddPouToDepository2();
                            }
                            Application.DoEvents();
                            i++;
                        }
                        catch (Exception e)
                        {
                            WriteError(e);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                WriteError(e);
            }
            if(!LoadListPrioritySuccessful)
                SavePousListPriorarity();
            LoadListPrioritySuccessful = false;
            WriteInfo("Pou Loading Done.");
            WritePlanInfo("End of LoadPousNew()", null, "Memory");

        }

        private static SortedDictionary<int, Dictionary<FarinehType, XmlTreeViewAfterDoAction>> GetParallelList(Dictionary<FarinehType,XmlTreeViewAfterDoAction> mustLoadedDictionary, Dictionary<string, int> loadListLevelDic)
        {
            var pouLastLevel = 10000;
            var scheduleLastLevel = 10001;
            var sorted = new SortedDictionary<int, Dictionary<FarinehType, XmlTreeViewAfterDoAction>>();
            sorted.Add(pouLastLevel, new Dictionary<FarinehType, XmlTreeViewAfterDoAction>());
            sorted.Add(scheduleLastLevel, new Dictionary<FarinehType, XmlTreeViewAfterDoAction>());
            foreach (var xmlTreeViewAfterDoAction in mustLoadedDictionary)
            {
                var pou = xmlTreeViewAfterDoAction.Key as PouFarinehType;
                if(pou != null)
                {
                    if(loadListLevelDic.ContainsKey(pou.Name))
                    {
                        var key = loadListLevelDic[pou.Name];
                        if (!sorted.ContainsKey(key))
                            sorted.Add(key, new Dictionary<FarinehType, XmlTreeViewAfterDoAction>());
                        sorted[key].Add(xmlTreeViewAfterDoAction.Key, xmlTreeViewAfterDoAction.Value);
                    }
                   
                }
            }

            foreach (var xmlTreeViewAfterDoAction in mustLoadedDictionary)
            {
                var visitedItem = sorted.Any(added => added.Value.Values.Contains(xmlTreeViewAfterDoAction.Value));
                if (!visitedItem)
                {
                    if (!sorted[pouLastLevel].ContainsKey(xmlTreeViewAfterDoAction.Key))
                        sorted[pouLastLevel].Add(xmlTreeViewAfterDoAction.Key, xmlTreeViewAfterDoAction.Value);
                }
            }

            return sorted;
        }

        internal static bool EditorsSaved()
        {
            bool result = true;
            try
            {
                    return true;
                
                foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                {
                    if (!(pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock))
                        continue;

                    var page = pou.Body.Page;
                    if (page != null)
                    {
                        IEditor curEditor = page.Editor;//ke901128???why pou.Body.GetPage().Editor;
                        if (curEditor != null)
                        {
                            var b = curEditor.UndoManager.IsSaved();
                            result &= b;
                        }
                    }
                }
                var treeSaved= Instance.ProjectExplorerTree.XmlTreeView.UndoManager.IsSaved();
                result &= treeSaved;

                foreach (Page cur in DesktopManager.Instance.Pages)
                {
                   
                    if (cur.Editor is GoFbdEditorBase)
                    {
                        var b = ((GoFbdEditorBase)cur.Editor).UndoManager.IsSaved();
                        result &= b;
                    }
                }
             
            }
            catch (Exception e)
            {
                WriteError(e);
            }
            return result;
        }

        public ProjectExplorer.ProjectExplorer ProjectExplorerTree { get; set; }

        public static DesktopManager DesktopManager
        {

            get { return DesktopManager.Instance; }
        }

        public static void DoSaveEventLogger()
        {
            try
            {
                EventLoggerIntrface.Instance.ForceSaveAllCategories();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }


#endregion

        public void mainPageDockingManager_NewDockStateEndLoad(object sender, System.EventArgs e)
        {
            tabbedMDIManager.LoadTabGroupStates();
        }

        public void mainPageDockingManager_DockStateChanged(object sender, DockStateChangeEventArgs arg)
        {
            
            try
            {
                AppStateSerializer app = new AppStateSerializer(SerializeMode.BinaryFile, "PCEDockingState");
                MainPageDockingManager.SaveDockState(app);
                app.PersistNow();
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public static void DoBeforeClosing(object sender, CancelEventArgs e)
        {
            try
            {

                

                if (!EditorsSaved())
                {
                    DialogResult ConfirmSaveResult = DialogResult.No;
                        ConfirmSaveResult = DialogManager.ShowQuestion3Button("Do you want to Save changes to your project before exit?",
                                        "Confirm Close Project");

                    if (ConfirmSaveResult == DialogResult.Cancel)
                    {
                        e.Cancel = true;
                        PastCursor();
                        return;
                    }

                    if (ConfirmSaveResult == DialogResult.Yes)
                    {
                        SaveProject(false);
                    }
                }
                Instance.ProjectExplorerTree.CloseProject();
                if (CurrentProject != null)
                    CurrentProject.Close();
                Instance.UpdateFormCaption();

                CloseSession();
                EventLogManager.ShouldStopLoggingThread = true;            
                DebuggerDesignEngine.Instance.Dispose();
                AppDomain.CurrentDomain.DomainUnload += CurrentDomain_DomainUnload;
            }
            catch (Exception EX_NAME)
            {
                WriteError(EX_NAME);
            }
            EventLogManager.ShouldStopLoggingThread = true;
            PastCursor();
        }

        private static void CurrentDomain_DomainUnload(object sender, EventArgs e)
        {
            DebuggerDesignEngine.Instance.Dispose();
        }


        public LALRParser CffParser
        {
            get { return cffParser; }
            set { cffParser = value; }
        }

        public static Assembly Assembly
        {
            get { return assembly; }
        }

        


        private static Dictionary<string, int> LoadPousListPriorarity(out bool loadSuccessful)
        {
            loadSuccessful = false;
            var res = new Dictionary<string, int>();
            try
            {
                var path = Path.Combine(CurrentProject.PCEPath, "SaveList.xml");
                if (!File.Exists(path))
                    return res;
                var doc = new XmlDocument();
                doc.Load(path);
                foreach (XmlNode xmlNode in doc.DocumentElement.ChildNodes)
                {
                    var name = xmlNode.Attributes.GetNamedItem("Name").Value;
                    var level = xmlNode.Attributes.GetNamedItem("Level").Value;
                    if (!res.ContainsKey(name))
                        res.Add(name, int.Parse(level));
                }
                loadSuccessful = true;
            }
            catch (Exception e)
            {
                WriteError(e);
            }
            return res;
        }

        public static SortedDictionary<int , List<PouBase>> GetPousListPriorarity()
        {
            var res = new SortedDictionary<int, List<PouBase>>();

            var ffbRootNode = XmlTreeView.Instance.GetChildInWholeTree("Flexible Function Blocks", null);
            var pous = GetPousFlixableList(ffbRootNode);
            var mainList = new List<PouFarinehType>();
            foreach (var pouFarinehType in pous)
            {
                var tempPou = new List<PouFarinehType>();
                FindPouList(pouFarinehType, tempPou);
                foreach (var farinehType in tempPou)
                {
                    if (!mainList.Contains(farinehType))
                        mainList.Add(farinehType);
                }
            }
            foreach (var pouFarinehType in mainList)
            {
                var pouBase = pouFarinehType.Pou;
                var key = pouBase.RecursiveDependentUserDefinedPous.Count;
                if (!res.ContainsKey(key))
                    res.Add(key, new List<PouBase>());
                if(!res[key].Contains(pouBase))
                    res[key].Add(pouBase);
            }
            return res;
        }


        private static void EnsureProjectInstance()
        {
            if (ProjectNode.Instance == null)
            {
                var projectNode = XmlTreeView.Instance.FindNodeByType("Project");
                if (projectNode != null && projectNode.Tag is ProjectNode)
                {
                    ProjectNode.Instance = (ProjectNode)projectNode.Tag;
                }
                else
                {
                    var projectNodeByCaption = XmlTreeView.Instance.GetChildInWholeTree("Library", null);
                    if (projectNodeByCaption != null && projectNodeByCaption.Tag is ProjectNode)
                        ProjectNode.Instance = (ProjectNode)projectNodeByCaption.Tag;
                }

                if (ProjectNode.Instance == null)
                    MainManager.WriteWarning("ProjectNode.Instance could not be initialized.");
            }
        }

        private static void SavePousListPriorarity()
        {

            try
            {
                var res = new Dictionary<string, string>();

                var ffbRoot = FindFfbRoot();
                if (ffbRoot == null)
                {
                    MainManager.WriteWarning("FfbRoot not found. Skipping save priority list.");
                    return;
                }
                var ffbRootNode = ffbRoot?.Node;
                var pous = GetPousFlixableList(ffbRootNode);
                var mainList = new List<PouFarinehType>();
                foreach (var pouFarinehType in pous)
                {                   
                    var tempPou = new List<PouFarinehType>();
                    FindPouList(pouFarinehType, tempPou);
                    foreach (var farinehType in tempPou)
                    {
                        if(!mainList.Contains(farinehType))
                            mainList.Add(farinehType);
                    }
                }
                foreach (var pouFarinehType in mainList)
                {
                    if (!res.ContainsKey(pouFarinehType.Name))
                        res.Add(pouFarinehType.Name, pouFarinehType.Pou.RecursiveDependentUserDefinedPous.Count.ToString());
                }
                var doc = XmlHandler.SetUpXMLFileFirstTime("PouList");
                foreach (var pair in res)
                {
                    var pouItem = doc.CreateElement("PouItem");
                    XmlHandler.AddAttribute(doc, pouItem, "Name", pair.Key);
                    XmlHandler.AddAttribute(doc, pouItem, "Level", pair.Value);
                    doc.DocumentElement.AppendChild(pouItem);
                }
                var path = Path.Combine(CurrentProject.PCEPath, "SaveList.xml");
                doc.Save(path);
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        private static void FindPouList(PouFarinehType pou, List<PouFarinehType> pouList)
        {
            if (pou.Pou != null)
            {
                foreach (var userDefind in pou.Pou.RecursiveDependentUserDefinedPous)
                {
                    FindPouList(userDefind.PouFarinehType, pouList);
                }
                pouList.Add(pou);  
            }
                   
        }

        public static ProjectNode GetProjectInstance()
        {
            if (ProjectNode.Instance == null)
            {
                var projectNode = XmlTreeView.Instance.GetChild(null, "Library");
                if (projectNode != null && projectNode.Tag is ProjectNode)
                    ProjectNode.Instance = (ProjectNode)projectNode.Tag;
            }
            return ProjectNode.Instance;
        }

        private static List<PouFarinehType> GetPousFlixableList(TreeNode treeNode)
        {
            var res = new List<PouFarinehType>();
            if (treeNode == null)
                return res;
            foreach (TreeNode node in treeNode.Nodes)
            {
                var pouFarinehType = node.Tag as PouFarinehType;
                if (pouFarinehType != null)
                    res.Add(pouFarinehType);
                res.AddRange(GetPousFlixableList(node));
            }
            return res;
        }
        private static void Save(string fileName,bool saveDIS)
        {
            WritePlanInfo("Start of Save()", null, "Memory");
            WaitCursor();

            try
            {
                SavePousListPriorarity();
                string TreeFileName = CurrentProject.PCEPath + CurrentProject.Name + ".Tree";

                Instance.ProjectExplorerTree.SaveProject(TreeFileName);

                CurrentProject.SaveProject(fileName);
            }
            catch (Exception ee)
            {
                DialogManager.ShowError(ee.Message);
            }
                 
            PastCursor();
            WritePlanInfo("End of Save()", null, "Memory");
          
        }

        internal static void SaveAsDialog()
        {
            try
            {
                WaitCursor();
            l:
                string extention;
                extention = "PCE Project files (*.prj)|*.prj";
                //extention += "all files (*.*)|*.*";

                SaveFileDialog.InitialDirectory = InitDirectory;
                SaveFileDialog.AddExtension = true;
                SaveFileDialog.DereferenceLinks = true;
                try
                {
                    SaveFileDialog.Filter = extention;
                }
                catch (Exception e)
                {
                    WriteError(e);
                }
                SaveFileDialog.FilterIndex = 0;
                SaveFileDialog.RestoreDirectory = true;
                SaveFileDialog.DefaultExt = extention;
                var oldProjectName = CurrentProject.Name;
                if (SaveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string path = Path.GetDirectoryName(SaveFileDialog.FileName);
                    string newProjectPath = Path.GetDirectoryName(SaveFileDialog.FileName);
                    //Path.Combine(Path.GetDirectoryName(SaveFileDialog.FileName),
                    if (newProjectPath.Contains(" "))
                    {
                        DialogManager.ShowError(
                            "The folder you have selected is not supported, please select a folder name without Blanks");
                        goto l;
                    }
                    string newProjectFileName = Path.GetFileName(SaveFileDialog.FileName);
                    //                                     Path.GetFileName(SaveFileDialog.FileName) + "\\");
                    //Directory.CreateDirectory(Path.Combine(Path.GetDirectoryName(SaveFileDialog.FileName),
                    //                                       Path.GetFileName(SaveFileDialog.FileName)));
                    string currentProjectRoot = CurrentProject.FullPath;
                    CurrentProject.Name = newProjectFileName.Substring(0, newProjectFileName.IndexOf("."));
                    CurrentProject.FileName = Path.Combine(newProjectPath, newProjectFileName);
                    if (newProjectPath[newProjectPath.Length - 1] != "\\"[0])
                        newProjectPath += "\\";
                    CopyDirectory(currentProjectRoot, newProjectPath);
                    File.Move(Path.Combine(newProjectPath, oldProjectName + ".prj"),
                              Path.Combine(newProjectPath, newProjectFileName));
                    var pcePath = Path.Combine(newProjectPath, "PCE");
                    //File.Move(Path.Combine(newProjectPath, oldProjectName + ".prj"), Path.Combine(newProjectPath, newProjectFileName + ".prj"));
                    File.Move(Path.Combine(pcePath, oldProjectName + ".tree"),
                              Path.Combine(pcePath, CurrentProject.Name + ".tree"));

                    CurrentProject.FullPath = newProjectPath;
                    Instance.ProjectExplorerTree.SaveActionQueue.UpdatePathsInActionQueue(currentProjectRoot, newProjectPath);
                    //CurrentProject.Name = newProjectName;// tokens[tokens.Length - 1];
                    //ProjectExplorerTree.XmlTreeView.PushAction(new ForceSaveAction(ProjectExplorerTree.XmlTreeView));
                    SaveProject(false);
                    string[] tokens = newProjectPath.Split(new[] { '\\' }, StringSplitOptions.RemoveEmptyEntries);
                    Instance.UpdateFormCaption();
                    UpdateStatusProjectName(CurrentProject.Name);
                }

              
                PastCursor();
                Instance.UpdateFormCaption();
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }
        internal static void PrintDialog()
        {
            try
            {
                Page focusedEditorPage = null;
                foreach (var p in DesktopManager.Instance.Pages)
                    if (Instance.ActiveMdiChild == p) focusedEditorPage = p;
                
                else if (focusedEditorPage.Editor is Printing.IPrintable)
                    focusedEditorPage.Editor.PrintPreview();
                
                else throw new Exception();
            }
            catch
            {
                DialogManager.ShowError("You do not have any document open, or no printable document currently has focus","Error");
            }
        }
        private static void CopyDirectory(string srcDirectory, string destDirectory)
        {
             Utils.CopyDirectory(srcDirectory,destDirectory);
        }

        public static string DebugFileName
        {
            get { return debugFileName; }
            set { debugFileName = value; }
        }

        public static void AddNewWatch(GoFunctionBlock goFunctionBlock)
        {
            AddNewWatch(new List<GoFunctionBlock>() { goFunctionBlock });
        }

#if HIST//2
       

        
       
       
        
        private static void CloseSession()
        {
        }

        private static void LoadDeviceRepository()
        {
            Instance.getDefaultDirectory();
        }

#endif
        public static void AddNewWatch(List<GoFunctionBlock> goFunctionBlocks)
        {
            var fbinstances = new List<FBInstance>();
            foreach (var goFunctionBlock in goFunctionBlocks)
            {
                var fbi = (goFunctionBlock.GoFbdEditor.BlockInstance != null
                               ? (FBInstance)
                                 goFunctionBlock.GoFbdEditor.BlockInstance.InstanceVariableManager.FindVariable(
                                     goFunctionBlock.RelatedFunctionBlock.BlockTag)
                               : goFunctionBlock.RelatedFunctionBlock.RelatedVariable) ??
                          goFunctionBlock.RelatedFunctionBlock.RelatedVariable;
                fbinstances.Add(fbi);
            }
            //goFunctionBlocks.FBDFunctionFunctionBlockBase.ResultVariable
        }

      
      

        public static void DoMdiChildActivated(Form ActiveMdiChild)
        {
            try
            {
                if (ActiveMdiChild == null)
                {
                    PropertyGrid.SelectedObject = null;
                    variableBrowser1.Clear();
                }
                else
                {
                    ActiveMdiChild.MouseDown += Instance.ActiveMdiChild_MouseDown;
                    ActiveMdiChild.MouseUp += Instance.ActiveMdiChild_MouseUp;
                    ActiveMdiChild.MouseMove += Instance.ActiveMdiChild_MouseMove;


                    ////TODO: May be deleted                
                    //if (ProjectExplorerTree.NavigateButton != null && ProjectExplorerTree.NavigateButton.Pushed)
                    //{
                    //    String lable = ActiveMdiChild.Text;

                    //    if (lable[lable.Length - 1] == '*')
                    //        lable = lable.Substring(0, lable.Length - 1);
                    //    XmlTreeNode active = ProjectExplorerTree.GetNodeByText(lable);
                    //    ProjectExplorerTree.XmlTreeView.Select();
                    //    ProjectExplorerTree.XmlTreeView.SelectedNode = active;
                    //}
                    //TODO: END
                    if (ActiveMdiChild is Page)
                    {
                        var page = ActiveMdiChild as Page;
                        BiIOPinsView.Visible = (page.Editor is GoFbdEditorBase);
                        //For checking the page for Include
                        if (page.Editor != null && page.Editor.BodyBase != null &&
                            !page.Editor.UndoManager.IsEmpty())
                        {
                            page.Cursor = Cursors.WaitCursor;
                            if (  page.Editor.UndoManager.ContainsActionOfType(ActionType.logicalAction))
                            {
                                //page.Editor.BodyBase.RemovePageErrors();
                               if (PreferenceAppSettings.AutoCheckEnabled)
                                {
                                    ClearErrorList();
                                    page.Editor.BodyBase.Check(Instance.Errors);
                                }
                            }
                            page.Cursor = MainPage.LastCursor;
                        }

                        if (page.Editor is GoFbdEditorBase)
                        {
                            var gfbdEd = page.Editor as GoFbdEditorBase;
                            OverviewManager.ShowPage(page);
                        }
                        if (page.Editor is GoFBDEditorFF)
                        {
                            variableBrowser1.Enabled = false;
                        }
                        else variableBrowser1.Enabled = true;

                        try
                        {
                            if (page.Editor != null)
                            {
                                variableBrowser1.VariableManager = page.Editor.VariableManager;

                                var pou = BlockDepository.Instance[page.Editor.BodyBase];


                                //if (pou != null && !pou.IsControlStrategy && pou.PouFarinehType != null &&
                                //    pou.PouFarinehType.Node.Parent != null &&
                                //    pou.PouFarinehType.Node.Parent.Text != "Control Strategies")
                                //    if (page.Editor.BlockInstance != null)
                                //    {
                                //        AddNewWatch(page.Editor.BlockInstance);
                                //    }
                                variableBrowser1.FillTree(true);
                            }
                        }
                        catch (Exception e1)
                        {
                            WriteError(e1);
                        }

                        if (true)
                            if (page.Editor is SFCEditor)
                            {
                                //PropertyGrid.Enabled = !MonitorManager.MonitoringActive;
                                PropertyGrid.ReadOnly = false;
                                MainToolBoxManager.Instance.GroupViewSFCEnabled(true);
                                PropertyGrid.SelectedObjects =
                                    ((SFCEditor)page.Editor).SelectedList.ToArray();
                            }
                            else if (page.Editor is LadderEditor)
                            {
                                //PropertyGrid.Enabled = true;
                                PropertyGrid.ReadOnly = false;
                                MainToolBoxManager.Instance.GroupViewLadderEnabled(true);
                                PropertyGrid.SelectedObjects =
                                    ((LadderEditor)page.Editor).SelectedList.ToArray();
                            }
                            else if (page.Editor is ITextualEditor)
                            {
                                PropertyGrid.SelectedObject = null;
                            }
                            else if (page.Editor is GoFBDEditorFF)
                            {
                                MainToolBoxManager.Instance.GroupViewFFDEnabled(true);                            }
                           
                            else if (page.Editor is GoFbdEditorBase)
                            {
                                MainToolBoxManager.Instance.GroupViewFBDEnabled(true);
                            }
                            
                    }
                    Instance.InitializeToolbars();
                }
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }



        internal static string GetProjectName()
        {
            string fullPath = CurrentProject.FullPath.Remove(CurrentProject.FullPath.Length - 1, 1);
            int lastIndex = fullPath.LastIndexOf('\\');
            string projectPath = fullPath.Substring(0, lastIndex);
            projectPath += Path.DirectorySeparatorChar;
            FileServerAccessor.LocalProjectPath = projectPath;
            return CurrentProject.Name;
        }

        private static void ResetSecondaryImagesInProjectTree(XmlTreeNode node)
        {
            node.SecondaryImageKey = "null.bmp";
            foreach (XmlTreeNode child in node.Nodes)
            {
                ResetSecondaryImagesInProjectTree(child);
            }
        }

        internal static string getInitPathFromRegistry()
        {
            string subkey = PCE_REG_ADDR_PARAMETERS;
            string defWorkingDir = @"D:\PCEProjects";
            var MyReg = Registry.CurrentUser.OpenSubKey(subkey);
            if (MyReg == null)
            {
                MyReg = Registry.CurrentUser.CreateSubKey(subkey);
                if (!Directory.Exists(defWorkingDir))
                {
                    try
                    {
                        Directory.CreateDirectory(defWorkingDir);
                    }
                    catch
                    {
                        defWorkingDir = @"C:\PCEProjects";
                        if (!Directory.Exists(defWorkingDir))
                        {
                            try
                            {
                                Directory.CreateDirectory(defWorkingDir);
                            }
                            catch
                            {
                                DialogManager.ShowError("Could not create working directory " + defWorkingDir);
                            }
                        }
                    }
                }
                MyReg.SetValue("DefaultDirectory", defWorkingDir);
            }
            string res = (string)MyReg.GetValue("DefaultDirectory", defWorkingDir);
            return res;
        }

        internal static void CreateProjectFiles()
        {
            try
            {
                CurrentProject.InitializeNewProject();

                if (newPage != null)
                {
                    var pou = BlockDepository.Instance[newPage.Text];
                  
                }

                //add new project event to windows Event viewer
                if (CurrentProject != null)
                {
                    try
                    {
                        Instance.PceEventLogger.WriteInfo(Instance,
                                                 "New project with name " + CurrentProject.Name +
                                                 " just created!\r\nProject Directory : " + CurrentProject.FullPath);
                    }
                    catch (Exception e)
                    {
                        WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public static bool AutoCorrectAllGuidConflicts { get; set; }

        

        public static bool CheckBlockChannel { get; set; }


        public static void SetPceWindowActive()
        {
            try
            {
                var topMost = MainFormNew.Instance.TopMost;
                MainFormNew.Instance.TopMost = true;
                MainFormNew.Instance.TopMost = topMost;
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public static void ClearErrorList()
        {
            Instance.Errors.Clear();
            ErrorManager.Clear();
        }

        

        internal static bool ToggleMonitoringStatus(bool showConfirmation)
        {
           
            return false;
        }

       

        private static FarinehType GetFarinehType(object selectedObject)
        {
            FarinehType fType = null;
            if (selectedObject is PouBase)
            {
                fType = ((PouBase)selectedObject).PouFarinehType;
            }
            else if (selectedObject is FarinehType)
            {
                fType = (FarinehType)selectedObject;
            }
           
            return fType;
        }

    


        

        internal static void tabbedMDIManager_BeforeDropDownPopup(object sender, DropDownPopupEventArgs e)
        {
            Instance.DoSwithTheme(sender, e);
        }

        internal static void ContextMenuItem_BeforePopup(object sender, CancelEventArgs e)
        {
            Instance.DoContextMenuItemBeforePopup();
        }

        public static void propertyGrid_PropertyValueChanged(object s, PropertyValueChangedEventArgs e)
        {
            object selectedObject = PropertyGrid.SelectedObject;
            var fType = GetFarinehType(selectedObject);
            if (fType == null)
            {
                var editor = Instance.ActiveMdiChild is Page ? ((Page)(Instance.ActiveMdiChild)).Editor : null;
                CompositeUndoRedoAction compositeUndoRedoAction;
                if (editor != null)
                {
                    //NOTE: handle multiple value change for smartObjects 
                    //Added4TheSakeOfSmartObjects
                    try
                    {
                        if (e.ChangedItem.Label != null)
                        {
                           
                            {
                                var propName = e.ChangedItem.PropertyDescriptor.Name;//e.ChangedItem.Label;
                                
                                
                                if (PropertyGrid.SelectedObjects.Length > 1)
                                {
                                    //when multiple objects are changed with multiple old values 
                                    //(i.e: e.ChangedItem is MultiPropertyDescriptorGridEntry),
                                    //e.OldValue is not properly set 
                                    //as a result, some multiply set values in property grid can not be undone for now.
                                    //The bug will be fixed in the next release of VS and will be fixed here as well! :D
                                 compositeUndoRedoAction = PushPropChangedAction(editor, PropertyGrid.SelectedObjects, propName/*e.ChangedItem.Label*/,
                                                          e.OldValue,
                                                          e.ChangedItem.Value,
                                                          e.ChangedItem.PropertyDescriptor.Attributes);
                                }
                                else
                                {
                                  compositeUndoRedoAction = PushPropChangedAction(editor, selectedObject, propName/*Label*/, e.OldValue,
                                                          e.ChangedItem.Value,
                                                          e.ChangedItem.PropertyDescriptor.Attributes);
                                }
                                
                                
                            }
                        }
                    }
                    catch (Exception e1)
                    {
                        WriteError(e1);
                    }
                }

                return;
            }
            else
            {
                
                
                if (CurFocusedUndoable != null)
                    PushPropChangedAction(CurFocusedUndoable, selectedObject,
                                          e.ChangedItem.PropertyDescriptor.Name, e.OldValue,
                                          e.ChangedItem.Value, e.ChangedItem.PropertyDescriptor.Attributes);
                else ; //TODO: What should be done for Card,... actions?

                bool success = true;
                if (fType != null) // It is not Card
                {
                    success = fType.DoAfterPropertyChanged();
                }
                if (!success)
                {
                    PropertyGrid.SelectedGridItem.PropertyDescriptor.SetValue(selectedObject, e.OldValue);
                }
            }
        }

       
        private static CompositeUndoRedoAction PushPropChangedAction(IUndoable editor, object[] owners, string propertyName,
                                                  object oldValue,
                                                  object newValue, AttributeCollection attributes)
        {
            var composite = new CompositeUndoRedoAction();
            foreach (object owner in owners)
                PushPropChangedAction(editor, owner, propertyName, oldValue, newValue, attributes, composite);
            editor.PushAction(composite);
            return composite;
        }

        private static CompositeUndoRedoAction PushPropChangedAction(IUndoable editor, object owner, string propertyName, object oldValue,
                                                  object newValue, AttributeCollection attributes)
        {
            var composite = new CompositeUndoRedoAction();
            PushPropChangedAction(editor, owner, propertyName, oldValue, newValue, attributes, composite);
            editor.PushAction(composite);
            return composite;
        }

        private static void PushPropChangedAction(IUndoable editor, object owner, string propertyName, object oldValue,
                                                  object newValue, AttributeCollection attributes
                                                  , CompositeUndoRedoAction composite)
        {
            if (owner == null || propertyName == null || oldValue == null || newValue == null)
                return;
            var classIsLogical = owner.GetType().GetCustomAttributes(typeof(LogicalAttribute), true) != null;
            bool isExcludedFromClassAttributes = (attributes[typeof(ExcludedAttribute)] != null);

            bool isBIRelated = (attributes[typeof(BlockInstanceEditorRelatedAttribute)] != null);
            bool isForceRefresh = (attributes[typeof(ForceRefreshScheduleAttribute)] != null);
            bool isForceSave = (attributes[typeof(ToBeSavedAttribute)] != null);
            bool isLogical = (attributes[typeof(LogicalAttribute)] != null) ||
                (classIsLogical && !isExcludedFromClassAttributes);
            bool isVariabel = (attributes[typeof(VariableAttribute)] != null);
            bool isGraphical = (attributes[typeof(GraphicalAttribute)] != null);

            string className = "DXS.PCE.UndoRedo.";

            className += (isBIRelated) ? "BIEditorRelated" : "";
            className += (isForceRefresh) ? "ForceRefreshSchedule" : "";
            className += (isForceSave) ? "ToBeSaved" : "";
            className += (isGraphical) ? "Graphical" : "";
            className += (isLogical) ? "Logical" : "";
            className += (isVariabel) ? "Variable" : "";
            className += "PropertyChangedAction";

            if(System.Type.GetType(className) == null)
                className = "DXS.PCE.UndoRedo.PropertyChangedAction";
            ConstructorInfo constructorInfo = System.Type.GetType(className) != null
                                                  ? System.Type.GetType(className).GetConstructor(new[] { typeof(IUndoable), typeof(object), typeof(string), typeof(object), typeof(object) })
                                                  : null;
            IUndoRedoAction action = null;
            if (constructorInfo != null)
                action =
                    (IUndoRedoAction)constructorInfo.Invoke(new[] { editor, owner, propertyName, oldValue, newValue });
            if (action != null)
            {
                composite.AddAction(action);
#if TestScript
                EditorScriptManager.Instance.AddScriptObject(action, editor);
#endif
            }
        }
        
        public void DoInitializeMainForm()
        {
           
            SetControlVisibility(debuggingFbdInstanceWindow1, false);
            SetControlVisibility(SearchResultControl.Parent, false);

        }

        internal void FindDialog()
        {
            var page = Instance.ActiveMdiChild as Page;
            if (ProjectExplorerTree.XmlTreeView.Active)
                ProjectSearcher.initiateSearch(ProjectExplorerTree.XmlTreeView, 0);
             else if (page != null)
                ProjectSearcher.initiateSearch(ProjectExplorerTree.XmlTreeView, page.RelatedTreeNode, 1);
        }


        public void UpdateDocks()
        {
            MainPageDockingManager.LockDockPanelsUpdate();
        }

        private static void MigrateOldXStreamDALFile(string filePath)
        {
            try
            {
                var file = new StreamReader(filePath);

                var fileContent = file.ReadToEnd();
                //fileContent = fileContent.Replace("Farineh", "DXS");
                //fileContent = fileContent.Replace("Farine", "DXS");
                fileContent = fileContent.Replace("FarineHMIDAL", "DXSHMIDAL");
                fileContent = fileContent.Replace("Farine.DAL.", "DXS.DAL.");
                //// \654321\FF03\010202.cff
                //var pat = "cff-address=\"\\654321\\FF03\\";
                //int idx = fileContent.IndexOf(pat);
                //if (idx>=0)
                //{
                //    var s = fileContent.Substring(idx, pat.Length + 6);
                //    var s1 = pat + "010101";

                //    fileContent = fileContent.(idx,s)

                //}
                //}
                //cff-address="\654321\FF03\010202.cff"

                file.Close();
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
                while (File.Exists(filePath))
                    Thread.Sleep(50);
                var destfile = new StreamWriter(filePath);
                destfile.Write(fileContent);
                destfile.Close();
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public void SetScrollMode()
        {
            var page = Instance.ActiveMdiChild as Page;
            if (page != null && page.Editor is IGraphicalEditor)
            {
                if (Instance.ActiveMdiChild != null)
                {
                    var editor = (((Page)Instance.ActiveMdiChild).Editor as IGraphicalEditor);
                    if (editor != null)
                        editor.SetScrollMode();
                }
            }
            else
                return;
        }

        public void SetSelectRegionMode()
        {
            var page = Instance.ActiveMdiChild as Page;
            if (page != null && page.Editor is IGraphicalEditor)
            {
                if (Instance.ActiveMdiChild != null)
                {
                    var editor = (((Page)Instance.ActiveMdiChild).Editor as IGraphicalEditor);
                    if (editor != null)
                        editor.SelectRegionMode();
                }
            }
            else
                return;
        }

        public void SetSelectMode()
        {
            var page = Instance.ActiveMdiChild as Page;
            if (page != null && page.Editor is IGraphicalEditor)
            {
                if (Instance.ActiveMdiChild != null)
                {
                    var editor = (((Page)Instance.ActiveMdiChild).Editor as IGraphicalEditor);
                    if (editor != null)
                        editor.SetNormalMode();
                }
            }
            else
                return;
        }

        internal void AddViewError_Warning(ErrorElementBase errorElementBase,bool refreshGrid = true)
        {
            var item = MakeErrorJanusViewItem(errorElementBase);
            AddErrorItemToView(errorElementBase, item, refreshGrid);
            //          errorlistView1.LstErrors.View = View.Details;
        }


        internal void AddErrorItemToView(ErrorElementBase errorElementBase, JanusViewItem item,bool refRreshView=true)
        {
            if (item.ImageIndex == 0 && ErrorlistView1.ShowError)
                ErrorlistView1.Items.Add(item);
            else if (item.ImageIndex == 2 && ErrorlistView1.ShowWarnings)
                ErrorlistView1.Items.Add(item);
            else
                ErrorlistView1.InvisibleErrors.Add(item);
            DesktopManager.Instance.ApplyTextualDiagnostic(errorElementBase.Body, errorElementBase);
            if (refRreshView)
                ErrorlistView1.RefreshItems();
       //     MainManager.WriteInfo("ErrorListItemCount = "+ErrorlistView1.Items.Count); 
        }

        internal void RefreshDialogDefpathes()
        {
            OpenFileDialog.InitialDirectory = InitDirectory;
            SaveFileDialog.InitialDirectory = InitDirectory;
        }

        public void getDefaultDirectory()
        {
            RefreshDialogDefpathes();
        }

        private static ListViewItem MakeErrorListViewItem(ErrorElementBase errorElementBase)
        {
            try
            {
                var col2Str = "";
                if (errorElementBase.Body != null)
                    col2Str = errorElementBase.ErrorWarningType + " in " + errorElementBase.Body.BodyName;
                 else if (errorElementBase is DeviceErrorElement)
                {
                    var devError = (DeviceErrorElement)errorElementBase;
                    col2Str = devError.ToString();
                    //var devTag = devError.DeviceFarinehType != null ? devError.DeviceFarinehType.DeviceTag : "NULL";
                    //var rutTag = devError.ErrorElement != null ? devError.ErrorElement.NodeName : "NULL";
                    //col2Str = "Error in '" + devTag + "' Device by '" + rutTag + "' RTUAddress.";
                }
                else
                    col2Str = errorElementBase.ErrorWarningType.ToString();
                var strItems = new string[5];
                if (errorElementBase is TextualErrorElement)
                    strItems[0] = ((TextualErrorElement)errorElementBase).TextualerrorType;
                else
                    strItems[0] = errorElementBase.ErrorTypeString;
                strItems[1] = col2Str;

                strItems[2] = errorElementBase.Description;
                int imageIndex = 0;
                if (errorElementBase.ErrorWarningType == ErrorWarningTypeEnum.Warning)
                    imageIndex = 2;
                var item = new ListViewItem(strItems, imageIndex);
                item.Tag = errorElementBase;
                item.BeginEdit();
                item.ImageIndex = imageIndex;
                return item;
            }
            catch (Exception e)
            {
                WriteError(e);
                return null;
            }
        }

        internal static JanusViewItem MakeErrorJanusViewItem(ErrorElementBase errorElementBase)
        {
            try
            {
                var col2Str = "";
                if (errorElementBase.Body != null)
                    col2Str = errorElementBase.ErrorWarningType + " in " + errorElementBase.Body.BodyName;
               
                else if (errorElementBase is DeviceErrorElement)
                {
                    var devError = (DeviceErrorElement)errorElementBase;
                    col2Str = devError.ToString();
                    //var devTag = devError.DeviceFarinehType != null ? devError.DeviceFarinehType.DeviceTag : "NULL";
                    //var rutTag = devError.ErrorElement != null ? devError.ErrorElement.NodeName : "NULL";
                    //col2Str = "Error in '" + devTag + "' Device by '" + rutTag + "' RTUAddress.";
                }
                else
                    col2Str = errorElementBase.ErrorWarningType.ToString();
                var strItems = new string[5];
                if (errorElementBase is TextualErrorElement)
                    strItems[0] = ((TextualErrorElement)errorElementBase).TextualerrorType;
                else
                    strItems[0] = errorElementBase.ErrorTypeString;
                strItems[1] = col2Str;

                strItems[2] = errorElementBase.Description;
                int imageIndex = 0;
                if (errorElementBase.ErrorWarningType == ErrorWarningTypeEnum.Warning)
                    imageIndex = 2;
                strItems[3] = errorElementBase.Device;
                var item = new JanusViewItem(strItems);
                item.Tag = errorElementBase;
                //item.BeginEdit();
                item.ImageIndex = imageIndex;
                return item;
            }
            catch (Exception e)
            {
                WriteError(e);
                return null;
            }
        }

        public void UpdateErrorUI(List<ErrorElementBase> pastErrors, List<ErrorElementBase> newErrors)
        {
            foreach (var newErr in newErrors)
                if (pastErrors.IndexOf(newErr) < 0)
                {
                    AddViewError_Warning(newErr, false);
                }
            foreach (var pastErr in pastErrors)
                if (newErrors.IndexOf(pastErr) < 0)
                {
                    Instance.RemoveErrorUI(pastErr);
                }
            ErrorlistView1.RefreshItems();
        }

        internal static void project_OccurError(OccurErrorArgs args)
        {
            Instance.AddViewError_Warning(args.Error);
        }

        public void RemoveElementErrors(GraphicalEditorElement graphicalEditorElement)
        {
            for (int i = Errors.Count - 1; i >= 0; i--)
            {
                var error = Errors[i];
                if (!(error is GraphicalErrorElement) ||
                    ((GraphicalErrorElement)error).Element != graphicalEditorElement) continue;
                Errors.RemoveAt(i);
                RemoveErrorUI(error);
            }
            //           errorlistView1.RefreshItems();
        }

        public void AddElementErrors(GraphicalEditorElement graphicalEditorElement)
        {
            foreach (var error in graphicalEditorElement.Errors)
            {
                if (!Errors.Contains(error))
                    Errors.Add(error);
            }
            ErrorlistView1.RefreshItems();
        }

        public void UpdateElementErrors(GraphicalEditorElement graphicalEditorElement)
        {
            RemoveElementErrors(graphicalEditorElement);
            AddElementErrors(graphicalEditorElement);
        }

        public void RemoveErrorUI(ErrorElementBase err)
        {
            for (int w = ErrorlistView1.Items.Count - 1; w >= 0; w--)
            {
                var item = ErrorlistView1.Items[w];
                if (item.Tag != null && item.Tag == err)
                {
                    ErrorlistView1.Items.Remove(item);
                }
            }
            ErrorlistView1.LstErrors.Refresh();
        }

        public float Zoom(float zoomScale)
        {
            var page = Instance.ActiveMdiChild as Page;
            if (page != null && page.Editor is IGraphicalEditor && Instance.ActiveMdiChild != null)
            {
                var editor = (((Page)Instance.ActiveMdiChild).Editor as IGraphicalEditor);
                if (editor != null)
                    editor.Zoom(editor.ZoomScale * zoomScale);
                //                variableBrowser1.FillVariableTreeView();
                //                projectExplorer1.FillTreeViewTreeEditable(null);
                if (editor != null)
                    return editor.ZoomScale;
            }
            return 1;
        }


        public void DoZoomIn()
        {
            Zoom((float)1.2);            
        }

        internal void DoZoomOut()
        {
            Zoom((float)0.8);         

        }

        internal void CheckCurrentPage(bool showCheckResultInDialog=false)
        {
            MainManager.AutoCorrectOutCast = RepeatConfirmationType.No; ; 
            AutoCorrectAllGuidConflicts = false;
            AutoCorrectSmartGuidOfFBInstances = RepeatConfirmationType.No;
            CodeGenerator.ShouldCancelBuildThread = false;
            Project.Project.UseCache = false;
            var page = ActiveMdiChild as Page;
            bool res = true;
            if (page != null && page.Editor != null && page.Editor != null)
            {
                DesktopManager.SaveAllOpenEditors();
                page.Cursor = Cursors.WaitCursor;
                ClearErrorList();
                if (page.Editor.BodyBase != null && page.Editor.BodyBase.PouBase != null)
                {
                    var errors = new ErrorElementCollection();
                    page.Editor.BodyBase.PouBase.Check(ref errors,true,true);
                    foreach(ErrorElementBase err in errors)
                    {
                        AddViewError_Warning(err,false);
                    }
                }
                else                    
                    page.Editor.Check(Errors);
                page.Cursor = Cursors.Default;
                ErrorlistView1.RefreshItemsForceUpdate();
            }
            if (ErrorlistView1.Items.Count > 0)
            {
                MainManager.WriteInfo("CheckCurrentPage ErrorlistView1 Items.Count > 0");
                ShowControl(ErrorlistView1);
            }
            else
            {
                DialogManager.ShowInfo("Check Page Succeeded");
            }
        }

        public void DoPointerBarItemSelect()
        {
            if (ActiveMdiChild != null && ((Page)ActiveMdiChild).Editor is IGraphicalEditor)
            {
                ((Page)ActiveMdiChild).Editor.SetNormalMode();
            }
        }

        public void DoUnDoBarItemClicked()
        {
            DoBiUndoClick(null, null);
            //            Page page = ActiveMdiChild as Page;
            //            if (page != null)
            //            {
            //                DoBiUndoClick(null, null);
            //                page.Cursor = Cursors.Default;
            //            }
        }

        public void DoRedoBarItemClicked()
        {
            //this.projectExplorer1.DoBiRedoClicked();

            DoBiRedoClicked(null, null);
            //            Page page = ActiveMdiChild as Page;
            //            if (page != null)
            //            {
            //                DoBiRedoClicked(null, null);
            //                page.Cursor = Cursors.Default;
            //            }
        }

        

        public void DoCutBarItemClicked()
        {
            var page = ActiveMdiChild as Page;
            if (page != null)
            {
                if (page.Editor is LadderEditor)
                    ((LadderEditor)(page.Editor)).CutCurrentElementToClipBoard();
                else if (page.Editor is SFCEditor)
                    ((SFCEditor)(page.Editor)).CutCurrentElementToClipBoard();
                else if (page.Editor is ITextualEditor textualEditor)
                    textualEditor.CutSelection();
                else if (page.Editor is GoFBDEditorFF)
                    ((GoFBDEditorFF)(page.Editor)).CutSelectionToClipBoard();
               

                page.Cursor = Cursors.Default;
            }
        }

        public void DoCopyBarItemClicked()
        {
            var page = ActiveMdiChild as Page;
            IEditor editor;
            if (page == null || (editor = page.Editor) == null
                || (editor is GoFbdEditorBase && !((GoFbdEditorBase)editor).Active))
                return;
            page.Editor.CopySelectionToClipboard();
            page.Cursor = Cursors.Default;
        }

        public Form ActiveMdiChild
        {
            get { return MainFormNew.Instance.ActiveMdiChild; }
        }



        public void DoPasteBarItemClicked()
        {
            var page = ActiveMdiChild as Page;
            IEditor editor;
            if (page == null || (editor = page.Editor) == null
                || (editor is GoFbdEditorBase && !((GoFbdEditorBase)editor).Active))
                return;

            page.Editor.Paste();
            page.Cursor = Cursors.Default;
        }

        public void DoDeleteBarItemClicked()
        {
            var current = CurFocusedUndoable;
            if (current != null && current is XmlTreeView)
            {
                ((XmlTreeView)current).OnDeleteKeyDown();
            }
            else
            {
                var page = ActiveMdiChild as Page;
                IEditor editor;
                if (page == null || (editor = page.Editor) == null
                    || (editor is GoFbdEditorBase && !((GoFbdEditorBase)editor).Active))
                    return;
                page.Editor.DeleteSelectedElements();
                page.Cursor = Cursors.Default;
            }
        }

        public void ClearCurFocusedUndoable()
        {
            preFocusedUndoable = curFocusedUndoable;
            curFocusedUndoable = null;
            EmptyUndoRedoList(pbiUndo, true);
            EmptyUndoRedoList(pbiRedo, false);
        }

        private void EmptyUndoRedoList(ParentBarItem pbi, bool isUndo)
        {
            if (pbi == null)
                return;
            pbi.Items.Clear();
            if (isUndo)
            {
                undoCounterItem.Text = "Nothing to DoBiUndoClick";
                pbi.Items.Add(undoCounterItem);
            }
            else
            {
                redoCounterItem.Text = "Nothing to DoBiRedoClicked";
                pbi.Items.Add(redoCounterItem);
            }
        }

        public void SetCurFocusedUndoableTo(IUndoable undoable)
        {
            curFocusedUndoable = undoable;
            UpdateUndoList();
            UpdateRedoList();
        }

        private void UpdateUndoList()
        {
            if (CurFocusedUndoable != null && CurFocusedUndoable.UndoManager!=null)
            {
                List<IUndoRedoAction> elements = CurFocusedUndoable.UndoManager.GetUndoElements();
                UpdateUndoRedoList(pbiUndo, elements, true);
            }
        }

        private void UpdateRedoList()
        {
            if (CurFocusedUndoable != null && CurFocusedUndoable.UndoManager != null)
            {
                List<IUndoRedoAction> elements = CurFocusedUndoable.UndoManager.GetRedoElements();
                UpdateUndoRedoList(pbiRedo, elements, false);
            }
        }

        /// <summary>
        /// </summary>
        /// <param name="pbi"></param>
        /// <param name="listOfActions"></param>
        /// <param name="isUndo">True means DoBiUndoClick and False means DoBiRedoClicked</param>
        private void UpdateUndoRedoList(ParentBarItem pbi, List<IUndoRedoAction> listOfActions, bool isUndo)
        {
            return;
            MainPage.SuspendLayout();
            if (isUndo)
            {
                try
                {
                    var temp = new Stack<IUndoRedoAction>();
                    if (listOfActions.Count == 0)
                    {
                        EmptyUndoRedoList(pbi, isUndo);
                    }
                    else
                    {
                        pbi.Items.Clear();
                        int i = 0;

                        foreach (IUndoRedoAction action in listOfActions)
                        {
                            temp.Push(action);
                        }
                        foreach (IUndoRedoAction action in temp)
                        {
                            i++;
                            BarItem newItem = new BarItem();
                            newItem.PaintStyle = PaintStyle.TextOnly;
                            newItem.Text = i + " " + action.Description;
                            newItem.Click += newItemUndo_Click;
                            newItem.Selected += newItemUndo_MouseEnter;
                            newItem.Unselected += newItemUndo_MouseLeave;

                            newItem.Tag = i;
                            //foreach (ButtonItem button in bi.SubItems)
                            //{
                            //    int tag = (int) button.Tag + 1;
                            //    button.Tag = tag;
                            //}

                            //                            pbi.Items.Add(newItem);
                        }

                        pbi.Items.Add(undoCounterItem);
                        undoCounterItem.Text = "DoBiUndoClick 0 Action(s)";
                    }
                }
                catch (Exception ex)
                {
                    WriteError(ex);
                }
            }
            else
            {
                try
                {
                    if (listOfActions.Count == 0)
                    {
                        EmptyUndoRedoList(pbi, isUndo);
                    }
                    else
                    {
                        pbi.Items.Clear();
                        int i = 0;
                        foreach (IUndoRedoAction action in listOfActions)
                        //                        int to = Math.Min(MAXVIEWABLELISTCOUNT - 1, listOfActions.Count - 1);
                        //                        for (int c = 0; c <= to; c++)
                        {
                            i++;
                            BarItem newItem = new BarItem();
                            newItem.PaintStyle = PaintStyle.TextOnly;
                            newItem.Text = i + " " + action.Description;

                            newItem.Click += newItemRedo_Click;
                            newItem.Selected += newItemRedo_MouseEnter;
                            newItem.Unselected += newItemRedo_MouseLeave;

                            newItem.Tag = i;

                            pbi.Items.Add(newItem);
                        }

                        pbi.Items.Add(redoCounterItem);
                        redoCounterItem.Text = "DoBiRedoClicked 0 Action(s)";
                    }
                }
                catch (Exception ex)
                {
                    WriteError(ex);
                }
            }
            MainPage.ResumeLayout();
        }

        public void DoBiUndoClick(object sender, EventArgs e)
        {
            if (curFocusedUndoable != null)
            {
                curFocusedUndoable.Undo();
                PropertyGrid.Refresh();
            }
        }

        public void DoBiRedoClicked(object sender, EventArgs e)
        {
            if (curFocusedUndoable != null)
            {
                curFocusedUndoable.Redo();
                PropertyGrid.Refresh();
            }
        }

        public void DoUndoPopouClicked()
        {
            if (CurFocusedUndoable != null)
                CurFocusedUndoable.Undo();
            //                UpdateUndoList();
        }

        public void DoNewRedoItemClicked(object sender)
        {
            if (CurFocusedUndoable == null)
                return;
            var item = (BarItem)sender;
            int redoActioNumber = (int)item.Tag;
            for (int i = 0; i < redoActioNumber; i++)
                CurFocusedUndoable.Redo();
        }

        public void DoUndoItemClicked(object sender)
        {
            if (CurFocusedUndoable == null)
                return;
            var item = (BarItem)sender;
            int undoActioNumber = (int)item.Tag;
            for (int i = 0; i < undoActioNumber; i++)
                CurFocusedUndoable.Undo();
        }

        internal void initUndoRedoList()
        {
            undoCounterItem = new BarItem();
            undoCounterItem.Enabled = false;
            redoCounterItem = new BarItem();
            redoCounterItem.Enabled = false;

            EmptyUndoRedoList(pbiUndo, true);
            EmptyUndoRedoList(pbiRedo, false);
        }

        public void ClearMessages()
        {
            ClearErrorList();
        }

        public event OccurError OccurError;

        private void Body_AfterOccursError(object sender, ErrorElementBase errorElement)
        {
            if (OccurError != null)
            {
                var args = new OccurErrorArgs(errorElement.Body, errorElement);
                OccurError(args);
            }
        }


        private void newItemUndo_Click(object sender, EventArgs e)
        {
            Instance.DoUndoItemClicked(sender);
        }

        private void newItemRedo_Click(object sender, EventArgs e)
        {
            Instance.DoNewRedoItemClicked(sender);
        }

        private void newItemUndo_MouseEnter(object sender, EventArgs e)
        {
            BarItem item = (BarItem)sender;
            int undoActioNumber = (int)item.Tag;
            for (int i = 0; i < undoActioNumber; i++)
                pbiUndo.Items[i].Checked = true;
            undoCounterItem.Text = "DoBiUndoClick " + undoActioNumber + " Action(s)";
        }

        private void newItemRedo_MouseEnter(object sender, EventArgs e)
        {
            BarItem item = (BarItem)sender;
            int redoActionNumber = (int)item.Tag;
            for (int i = 0; i < redoActionNumber; i++)
                pbiRedo.Items[i].Checked = true;
            redoCounterItem.Text = "DoBiRedoClicked " + redoActionNumber + " Action(s)";
        }

        private void newItemUndo_MouseLeave(object sender, EventArgs e)
        {
            BarItem item = (BarItem)sender;
            int undoActioNumber = (int)item.Tag;
            for (int i = 0; i < undoActioNumber; i++)
                pbiUndo.Items[i].Checked = false;
        }

        private void newItemRedo_MouseLeave(object sender, EventArgs e)
        {
            BarItem item = (BarItem)sender;
            int redoActionNumber = (int)item.Tag;
            for (int i = 0; i < redoActionNumber; i++)
                pbiRedo.Items[i].Checked = false;
        }

        public void DoRedoPopupClicked()
        {
            if (CurFocusedUndoable != null)
                CurFocusedUndoable.Redo();
            //                UpdateRedoList();
        }

        internal void InitializeToolbars(bool forceRefresh)
        {
            try
            {
                if (!forceRefresh && toolbarInitialized)
                    return;
                if (CurrentProject == null)
                    return;
                MainToolBoxManager.Instance.InitializePanelsDock();
                MainToolBoxManager.Instance.CreateTabContorlFBDCatagory();
                MainToolBoxManager.Instance.FillTabControlFBD();

                MainToolBoxManager.Instance.CreateTabContorlFFDCatagory();
                MainToolBoxManager.Instance.FillTabControlFFD();
                toolbarInitialized = true;
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        internal void InitializeToolbars()
        {
            InitializeToolbars(false);

        }



        public static void DoNewProjectClicked()
        {
            WaitCursor();
            CodeGenerator.ShouldCancelBuildThread = false;

            DebuggerDesignEngine.CreateDebugger();

            var newProjectForm = new NewProjectForm();

            if (!newProjectForm.NewProject(InitDirectory))
            {
                PastCursor();
                return;
            }
            if (CurrentProject != null)
            {
                if (!CloseProject())
                {
                    PastCursor();
                    return;
                }
            }
            Instance.ClearMessages();
            StaticNums.Reset();
            ProjectExplorer.XmlTreeNodeType.Project.Instance = null;
            CurrentProject = new LibraryProject(newProjectForm.NewProjectName, newProjectForm.NewProjectFullPath);

           
            CreateProjectFiles();

            CurrentProject.DoAfterAddNewProject(newProjectForm.NewProjectFullPath);
          
            Instance.ProjectExplorerTree.OpenProject(CurrentProject.PCEPath + CurrentProject.Name +
                                                     ".tree");
            if (ProjectNode.Instance == null)
            {
                var projectNode = XmlTreeView.Instance.FindNodeByType("Project");
                if (projectNode != null && projectNode.Tag is ProjectNode)
                    ProjectNode.Instance = (ProjectNode)projectNode.Tag;
            }
            Instance.UpdateButtonsEnabled();

            
            SaveProject(false);
            Instance.UpdateFormCaption();
            //Added in order to make *.prj file for the first time
            Instance.InitializeToolbars(true);
            if (CurrentProject != null)
                UpdateStatusProjectName(CurrentProject.Name);
            PastCursor();

            MainManager.IsLargeProject = false;
            BiImportFromExcel.Enabled = true;
            BiExportToExcel.Enabled = true;

            MainManager.WriteInfo("DoNewProjectClicked Done!");
           
        }

        internal void UpdateFormCaption()
        {
            if (CurrentProject != null)
            {
                var fullPathStr = Path.Combine(CurrentProject.FullPath, CurrentProject.Name);

                MainPage.Text = "\"" + fullPathStr + "\" - " + Configs.formCaption;
            }
            else
            {
#if MB_RTU_Configurator
                MainPage.Text = "RTU Configurator";
#else
#if !Farineh
                    MainPage.Text = "MAPIDE";
#else
                    MainPage.Text = "Engineering Workstation IDE";
#endif
#endif
          }                        
        }

        public string GetCurrentProjectPath()
        {
            if (CurrentProject == null)
                return null;
            return CurrentProject.FullPath;
        }

        internal void UpdateButtonsEnabled()
        {
          
            BiCopy.Enabled = CurrentProject != null && ActiveMdiChild != null && ActiveMdiChild is Page &&
                             ((Page)ActiveMdiChild).Editor is IGraphicalEditor;
            BiPaste.Enabled = CurrentProject != null && ActiveMdiChild != null && ActiveMdiChild is Page &&
                              ((Page)ActiveMdiChild).Editor is IGraphicalEditor;
            
        }

        internal static void initializeMainPageItemProgressBar(int maxValue)
        {
            ProgressBarManager.Instance.itemProgressBarSetMax(maxValue);
            ProgressBarManager.Instance.itemProgressBarSetValue(0);
            if (!ProgressBarManager.Instance.itemProgressBarGetVisibility())
            {
                ProgressBarManager.Instance.itemProgressBarSetVisibility(true);
            }
            MainPage.Refresh();
            if (ProgressBarManager.Instance.itemProgressBarGetValue() ==
                ProgressBarManager.Instance.itemProgressBarGetMax())
            {
                ProgressBarManager.Instance.itemProgressBarSetVisibility(false);
                Thread.Sleep(500);

                MainPage.Refresh();
            }
        }

        //public void UpdateDataTable()
        //{
        //    if (InvokeRequired)
        //    {
        //        BeginInvoke(new Action(UpdateDataTable));
        //        return;
        //    }
        //    CurrentTab.UpdateDataTable();
        //}

        public void OpenNodeInEditor(XmlTreeNode node)
        {
            if (MemoryLogging)
                MainManager.WriteInfo("OpenNodeInEditr for " + node.Name + " before getpage");
            if (node.Tag is Standard1131PouFarinehType )
            {
                var iecPou = node.Tag as Standard1131PouFarinehType;
                if (iecPou.Pou!=null && iecPou.Pou.IsIECLibrary)
                    return;
            }
            var page = ((FarinehType) node.Tag).GetPage();
            if (MemoryLogging)
                MainManager.WriteInfo("OpenNodeInEditr for " + node.Name + " after getpage");

            if (page != null)
            {
                page.Activate();
                page.RelatedTreeNode = node;
            }
            else
                return;
            string pageClickPath = "";
            if (page.Editor != null)
                pageClickPath = page.Editor.ClickPath;

            if (MemoryLogging)
                MainManager.WriteInfo("OpenNodeInEditr for " + node.Name + " before openeditor");

            DesktopManager.Instance.OpenEditor(page, pageClickPath, null);
            if (MemoryLogging)

                MainManager.WriteInfo("OpenNodeInEditr for " + node.Name + " after openeditor");

            UpdateButtonsEnabled();
        }

        public void DoExportClickHandler()
        {
            throw new NotImplementedException();
        }

        public void DoImportClicked()
        {
            //  Importer.ImportContent(ControlStrategiesRoot.Instance);
            throw new NotImplementedException();
        }

        public void DoMonitorClick()
        {
            if (MonitoringAndReportigEnabled)
            {
#if TestScript
                if (MonitoringActive)
                    EditorScriptManager.Instance.AddScriptObject(new ProjectLevelScriptObject(ProjectLevelActionType.StopMonitoring));
                else
                    EditorScriptManager.Instance.AddScriptObject(new ProjectLevelScriptObject(ProjectLevelActionType.StartMonitoring));
#endif
            }
            else
                DialogManager.ShowInfo("You have insufficient privileges to Monitor.");
        }

        public void AddToErrorList(ErrorListItem item)
        {
            var str = new[] { "", item.Source, item.Description , item.Device};
            var listViewItem = new JanusViewItem(str);
            listViewItem.ImageIndex = (int)item.Type;
            if (item.Owner is ScheduleErrorElement)
            {
                listViewItem.Tag = (item.Owner as ScheduleErrorElement);
            }


            ErrorlistView1.Items.Add(listViewItem);
        }

        public void selectPointerItemInAllTabs()
        {
            ToolBox.gvSFC.SelectedItem = 0;
            ToolBox.gvLadderToolbox.SelectedItem = 0;
            selectPointerInTabAndChilds(ToolBox.tcFF);
            selectPointerInTabAndChilds(ToolBox.tcFBD);
        }

        private static void selectPointerInTabAndChilds(TabControl tabControlAdv)
        {
            foreach (TabPage tabPage in tabControlAdv.TabPages)
            {
                if (tabPage.Controls.Count == 0)
                    continue;
                if (tabPage.Controls[0] is TabControl)
                    selectPointerInTabAndChilds(((TabControl)tabPage.Controls[0]));
                else if (tabPage.Controls[0] is GroupView)
                {
                    var view = (GroupView)tabPage.Controls[0];
                    view.SelectedItem = 0;
                }
                else
                    throw new Exception("Contrains can be either GroupView or TabControl");
            }
        }


        public void ApplySFCStatusMonitoring(LibraryProject.RefreshSFCMonitoringEventargs eventArgs)
        {
            var pou = eventArgs.Pou;
            var sfcEditor = ((BodySFC)pou.Body).Editor;
            if (sfcEditor != null)
                sfcEditor.UpdateMonitoring();
        }

        public void disableProjectOpening()
        {
            //            biNewProject.Enabled = false;
        }

        public void enableProjectOpening()
        {
            //            biOpenLocalProject.Enabled = true;
            //            biOpenServerProject.Enabled = true;
            //            biNewProject.Enabled = true;
            //      TODO:      cmdOpenDocument.Enabled = true;
        }


        public void ImportActiveCS()
        {
            //var cs = GetActiveCS();
            //if (cs != null)
            //    Importer.ImportContent(cs);
   //         throw new NotImplementedException();
        }

        public void ExportActiveCS()
        {
            //var cs = GetActiveCS();
            //if (cs != null)
            //    ExcelExporter.ExportParameters(cs.Node, cs.NodeName);
        }

       

        public void DoOnBarClick(object sender)
        {
            var item = sender as BarItem;
            //            HseNetwork.Instance.TreeView.
            WaitCursor();
            try
            {
               
              
                if (item != null)
                    ApplyBarItemClick(item.ID);
            }
            catch (Exception ee)
            {
                WriteError(ee);
            }
            PastCursor();
        }

        private void ApplyBarItemClick(string barItemID)
        {
            switch (barItemID)
            {
                case "Close":
                    if (ActiveMdiChild != null)
                        ActiveMdiChild.Close();
                    break;
                case "NewHorizontalTabGroup":
                    if (WindowLayoutHost != null && WindowLayoutHost.CanCreateHorizontalTabGroup())
                        WindowLayoutHost.CreateHorizontalTabGroup();
                    else
                        DialogManager.ShowInfo("Reset window layout and then Click to create the Horizontal Group");
                    break;
                case "NewVerticalTabGroup":
                    if (WindowLayoutHost != null && WindowLayoutHost.CanCreateVerticalTabGroup())
                        WindowLayoutHost.CreateVerticalTabGroup();
                    else
                        DialogManager.ShowInfo("Reset window layout and then Click to create the Vertical Group");
                    break;
                case "biWindowTileVertical":
                    if (WindowLayoutHost != null)
                    {
                        WindowLayoutHost.DetachFromMdiContainer(true);
                        WindowLayoutHost.LayoutMdi(MdiLayout.TileVertical);
                    }
                    break;
                case "biWindowTileHorizental":
                    if (WindowLayoutHost != null)
                    {
                        WindowLayoutHost.DetachFromMdiContainer(true);
                        WindowLayoutHost.LayoutMdi(MdiLayout.TileHorizontal);
                    }
                    break;
                case "biWindowCascade":
                    if (WindowLayoutHost != null)
                    {
                        WindowLayoutHost.DetachFromMdiContainer(true);
                        WindowLayoutHost.LayoutMdi(MdiLayout.Cascade);
                    }
                    break;
                case "biTabbedMDI":
                    WindowLayoutHost?.AttachToMdiContainer();
                    //          MainPage.arrLayoutMdi(MdiLayout.ArrangeIcons);
                    break;
                case "Exit":
                    MainPage.Close();
                    break;
                case "Default":
                    ChangeTheme(barItemID, VisualStyle.Default);
                    break;
                case "Office2003":
                    ChangeTheme(barItemID, VisualStyle.Office2003);
                    break;
                case "biCloseAllWindow":
                    closeWindows();
                    break;
            }
        }

        private void closeWindows()
        {
            if (WindowLayoutHost == null)
                return;

            WindowLayoutHost.DetachFromMdiContainer(true);
            foreach (Form child in WindowLayoutHost.GetMdiChildren())
            {
                child.Close();
            }
            WindowLayoutHost.AttachToMdiContainer();
        }

        public static void ShowControl(Control control, bool controlVisibility=true)
        {
            MainPage.BeginInvoke( new ShowControlDelegateShowControlNoInvoke(ShowControlNoInvoke),new object[] {control,controlVisibility});
        }
        public static void SetControlVisibility(Control control, bool controlVisibility )
        {
            MainManager.WriteInfo("SetControlVisibility");
            try
            {
                MainPage.BeginInvoke(new ShowControlDelegateShowControlNoInvoke(ShowControlNoInvoke), new object[] { control, controlVisibility });
            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }
        public static void ShowControlNoInvoke(Control control, bool controlVisibility = true)
        {
            MainManager.WriteInfo("ShowControlNoInvoke");
            try
            {

                if (control.Height < 50)
                    control.Height = 50;

                if (control.Width  < 100)
                    control.Width = 100;


                if (control.Right > Screen.PrimaryScreen.Bounds.Right)
                    control.Left = Screen.PrimaryScreen.Bounds.Right-control.Width;

                if (control.Bottom > Screen.PrimaryScreen.Bounds.Bottom)
                    control.Top = Screen.PrimaryScreen.Bounds.Bottom - control.Height;
                

                if (MainPageDockingManager.GetDockVisibility(control) == controlVisibility)
                {
                    if (controlVisibility)
                        MainPageDockingManager.ActivateControl(control);
                }
                else
                {
                    MainPageDockingManager.SetDockVisibility(control, controlVisibility);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        internal void OnOfficeThemeSelected(object sender, EventArgs e)
        {
            var item = sender as BarItem;
            Office2007ParentBarItem.Checked = true;
            //            this.toolBoxView1.gBToolBox.VisualStyle = VisualStyle.Office2007;
            MainPageDockingManager.VisualStyle = VisualStyle.Office2007;
            //            this.solutionExplorerView1.solutionExplorerToolBar.Style = VisualStyle.Office2007;
            //            this.classView1.classViewToolBar.Style = VisualStyle.Office2007;
            //            this.objectBrowserView1.objectBrowserToolBar.Style = VisualStyle.Office2007;
            mainFrameBarManager1.Style = VisualStyle.Office2007;
            //            this.projectParentBarItem.Style = VisualStyle.Office2007;
            debugParentBarItem.Style = VisualStyle.Office2007;
            //this.tabbedMDIManager.TabStyle = typeof(TabRendererDockingWhidbey);
            if (item != null)
                switch (item.ID)
                {
                    case "Blue":
                        ApplyOffice2007Theme(Office2007Theme.Blue, 220, 235, 254,
                                             Color.MidnightBlue);
                        //                        MainPage.ColorScheme = Office2007Theme.Blue;
                        tabbedMDIManager.TabStyle = typeof(TabRendererOffice2007);
                        if (tabControl != null)
                        {
                            tabControl.Office2007ColorScheme = Office2007Theme.Blue;
                            tabControl.TabPanelBackColor = Color.FromArgb(191, 219, 255);
                        }
                        break;
                    case "Black":
                        ApplyOffice2007Theme(Office2007Theme.Black, 166, 172, 181, Color.White);
                        //                      MainPage.ColorScheme = Office2007Theme.Black;
                        tabbedMDIManager.TabStyle = typeof(TabRendererOffice2007);
                        if (tabControl != null)
                        {
                            tabControl.Office2007ColorScheme = Office2007Theme.Black;
                            tabControl.TabPanelBackColor = Color.Black;
                        }
                        break;
                    case "Silver":
                        ApplyOffice2007Theme(Office2007Theme.Silver, 209, 211, 225, Color.Black);
                        //          MainPage.ColorScheme = Office2007Theme.Silver;
                        if (tabControl != null)
                        {
                            tabbedMDIManager.TabStyle = typeof(TabRendererOffice2007);
                            tabControl.Office2007ColorScheme = Office2007Theme.Silver;
                            tabControl.TabPanelBackColor = Color.Silver;
                        }
                        break;
                }
            foreach (BarItem i in Office2007ParentBarItem.Items)
            {
                i.Checked = i.ID == item.ID;
            }

            foreach (BarItem i in VisualStylesParentBarItem.Items)
                i.Checked = false;
            theme = "Office2007";
        }

        private void ApplyOffice2007Theme(Office2007Theme theme, int r, int g, int b,
                                          Color forecolor)
        {
            mainFrameBarManager1.Office2007Theme = theme;
            //            this.projectParentBarItem.Office2007Theme = theme;
            MainPageDockingManager.Office2007Theme = theme;
            debugParentBarItem.Office2007Theme = theme;
            //            this.solutionExplorerView1.solutionExplorerToolBar.Office2007Theme = theme;
            //            this.classView1.classViewToolBar.Office2007Theme = theme;
            //            this.objectBrowserView1.objectBrowserToolBar.Office2007Theme = theme;
            //            this.toolBoxView1.gBToolBox.Office2007Theme = theme;
            SetColorToViewItems(Color.FromArgb(r, g, b), forecolor);
        }

        private void SetColorToViewItems(Color backColor, Color forecolor)
        {
            
        }

        public void ShowTab(Control control)
        {
            MainManager.WriteInfo("ShowTab(Control control)");
            ShowControl(control);
        }

        internal void ChangeTheme(string itemID, VisualStyle type)
        {
            foreach (BarItem i in VisualStylesParentBarItem.Items)
            {
                if (i.ID == itemID)
                    i.Checked = true;
                else
                    i.Checked = false;
            }
            foreach (BarItem i in Office2007ParentBarItem.Items)
                i.Checked = false;

            switch (type)
            {
                case VisualStyle.Default:
                    /*
                                        this.toolBoxView1.gBToolBox.VisualStyle = Syncfusion.Windows.Forms.VisualStyle.VS2005;
                                        this.toolBoxView1.gvLadderToolbox.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcComponents.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcWindowsForms.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcGeneral.BackColor = Color.FromArgb(218, 216, 221);
                    */

                    MainPageDockingManager.VisualStyle = VisualStyle.VS2005;

                    /*
                                        this.solutionExplorerView1.solutionExplorerToolBar.Style = VisualStyle.VS2005;
                                        this.solutionExplorerView1.solutionExplorerToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();
                    */

                    /*
                                        this.classView1.classViewToolBar.Style = VisualStyle.VS2005;
                                        this.classView1.classViewToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();
                    */

                    /*
                                        this.objectBrowserView1.objectBrowserToolBar.Style = VisualStyle.VS2005;
                                        this.objectBrowserView1.objectBrowserToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();
                    */


                    mainFrameBarManager1.Style = VisualStyle.VS2005;
                    //                    this.projectParentBarItem.Style = VisualStyle.VS2005;
                    debugParentBarItem.Style = VisualStyle.VS2005;
                    tabbedMDIManager.TabStyle = typeof(TabRendererWhidbey);
                    SetColorToViewItems(SystemColors.Control, Color.Black);
                    theme = "VS2005";
                    break;
                case VisualStyle.Office2003:
                    /*
                                        this.toolBoxView1.gBToolBox.VisualStyle = Syncfusion.Windows.Forms.VisualStyle.Office2003;
                                        this.toolBoxView1.gvLadderToolbox.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcComponents.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcWindowsForms.BackColor = Color.FromArgb(218, 216, 221);
                                        this.toolBoxView1.gvcGeneral.BackColor = Color.FromArgb(218, 216, 221);
                    */

                    MainPageDockingManager.VisualStyle = type;

                    /*
                                        this.solutionExplorerView1.solutionExplorerToolBar.Style = type;
                                        this.solutionExplorerView1.solutionExplorerToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();

                                        this.classView1.classViewToolBar.Style = type;
                                        this.classView1.classViewToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();

                                        this.objectBrowserView1.objectBrowserToolBar.Style = type;
                                        this.objectBrowserView1.objectBrowserToolBar.BackgroundColor = new Syncfusion.Drawing.BrushInfo();
                    */


                    mainFrameBarManager1.Style = type;
                    //                    this.projectParentBarItem.Style = type;
                    debugParentBarItem.Style = type;
                    tabbedMDIManager.TabStyle = typeof(TabRendererWhidbey);
                    theme = "Office2003";
                    SetColorToViewItems(SystemColors.Control, Color.Black);
                    break;
            }
        }

        public void ShowSearchResultTab()
        {
            SearchResultControl.Visible = true;
            MainManager.WriteInfo("ShowSearchResultTab()");
            ShowControl(SearchResultControl);
        }

      

        public void DoSwithTheme(object sender, DropDownPopupEventArgs e)
        {
            switch (theme)
            {
                case "VS2005":
                    e.ParentBarItem.Style = VisualStyle.VS2005;
                    break;
                case "Office2003":
                    e.ParentBarItem.Style = VisualStyle.Office2003;
                    break;
                case "Office2007":
                    e.ParentBarItem.Style = VisualStyle.Office2007;
                    break;
            }
        }

        public void DoContextMenuItemBeforePopup()
        {
            switch (theme)
            {
                case "VS2005":
                    tabbedMDIManager.ContextMenuItem.Style = VisualStyle.VS2005;
                    break;
                case "Office2003":
                    tabbedMDIManager.ContextMenuItem.Style = VisualStyle.Office2003;
                    break;
                case "Office2007":
                    tabbedMDIManager.ContextMenuItem.Style = VisualStyle.Office2007;
                    break;
            }
        }

        

        internal void RemoveTabControl(object sender, TabbedMDITabControlEventArgs args)
        {
            if (tabbedMDIManager.MdiChildren != null && tabbedMDIManager.MdiChildren.Length == 0)
                variableBrowser1.Clear();
        }

        public void DoMainPageClosed()
        {
            
        }

        public void ShowProperties()
        {
            MainManager.WriteInfo("ShowProperties()");
            ShowControl(PropertyGrid);
        }


        public void RefreshVariableBrowser()
        {
            if (variableBrowser1 != null)
            {
                variableBrowser1.FillTree(true);
            }
        }

        public void RefreshViews()
        {
            if (variableBrowser1 != null)
            {
                variableBrowser1.VariableManager = null;
            }
            return;
        }

#region  [ Mouse Handlers ]

        internal void ActiveMdiChild_MouseDown(object sender, MouseEventArgs e)
        {
            if (((Page)ActiveMdiChild).Editor is IGraphicalEditor)
            {
                if (((IGraphicalEditor)((Page)ActiveMdiChild).Editor).State == GraphicalEditorState.Scroll)
                {
                    ActiveMdiChild.Cursor = IconManager.GetCursor("CURSOR.harrow.cur");
                }
            }
        }

        internal void ActiveMdiChild_MouseMove(object sender, MouseEventArgs e)
        {
            if (ActiveMdiChild is Page && ((Page)ActiveMdiChild).Editor is IGraphicalEditor)
            {
                if (((IGraphicalEditor)((Page)ActiveMdiChild).Editor).State == GraphicalEditorState.Scroll)
                {
                    ActiveMdiChild.Cursor = IconManager.GetCursor("CURSOR.H_MOVE.CUR");
                }
            }
        }

        internal void ActiveMdiChild_MouseUp(object sender, MouseEventArgs e)
        {
            if (((Page)ActiveMdiChild).Editor is IGraphicalEditor)
            {
                if (((IGraphicalEditor)((Page)ActiveMdiChild).Editor).State == GraphicalEditorState.Scroll)
                {
                    ((Page)ActiveMdiChild).Editor.SetNormalMode();
                    ActiveMdiChild.Cursor = IconManager.GetCursor("CURSOR.harrow.cur");
                }
            }
        }

        public void ProjectBrowser_Tree_DoubleClick(object sender, EventArgs e)
        {
            if (((XmlTreeView)sender).SelectedNode == null)
            {
                return;
            }
            //            XmlTreeNode node = ((XmlTreeView) sender).SelectedNode;
            //            ControlStrategy cs = node.Tag as ControlStrategy;
            //            XmlTreeViewCancelEventArgs xmlTreeViewCancelEventArgs = new XmlTreeViewCancelEventArgs(false,XmlTreeViewAction.Select,node );
            //            if(cs!=null)
            //            {
            //                cs.DoBeforeDeviceEdit((XmlTreeView)sender, xmlTreeViewCancelEventArgs);
            //               // cs.DoAfterDeviceAdd();
            //            }
            //            if (!xmlTreeViewCancelEventArgs.Cancel)
            //            {
#if TestScript
            EditorScriptManager.Instance.AddScriptObject(new ProjectLevelScriptObject(ProjectLevelActionType.OpenPage, ((XmlTreeView)sender).SelectedNode.Name));
#endif
            OpenNodeInEditor(((XmlTreeView)sender).SelectedNode);
            //            }
        }

#endregion

        public void EnableSaveButton()
        {
            BiSave.Enabled = true;
        }

        public void DisableSaveButton()
        {
            BiSave.Enabled = false;
        }

      

        public void DoSelectAllCurrentPage()
        {
            if (ActiveMdiChild as Page != null && ((Page)ActiveMdiChild).Editor != null)
                ((Page)ActiveMdiChild).Editor.SelectAll();
        }

        public void DoViewToolboxClicked()
        {
            MainManager.WriteInfo("DoViewToolboxClicked");
            ShowControl(ToolBox);
        }

        public void DoViewProjectExplorerClicked()
        {
            MainManager.WriteInfo("ProjectExplorerTree");
            ShowControl(ProjectExplorerTree);
        }

        public void DoViewVariableBrowserClicked()
        {
            MainManager.WriteInfo("DoViewVariableBrowserClicked");
            ShowControl(variableBrowser1);
        }


        public void DoViewProprtyGridClicked()
        {
            MainManager.WriteInfo("DoViewProprtyGridClicked");
            ShowControl(PropertyGrid);
        }

       

        public void DoViewOutputClicked()
        {
            MainManager.WriteInfo("DoViewOutputClicked");
            ShowControl(Output);
        }

        public void DoViewErrorsClicked()
        {
            MainManager.WriteInfo("DoViewErrorsClicked");
            ShowControl(ErrorlistView1);
        }


        public void DoViewSearchResultClicked()
        {
            MainManager.WriteInfo("DoViewSearchResultClicked");
            ShowControl(SearchResultPanel);
        }

       
        internal void OnMdiChildActivate(object sender, EventArgs e)
        {
            if (ActiveMdiChild != null)
            {
                ActiveMdiChild.Activate();
                foreach (BarItem i in windowParentBarItem.Items)
                {
                    if (i.Text == ActiveMdiChild.Text)
                        i.Checked = true;
                    else
                        i.Checked = false;
                }
            }
        }


        

        internal static void DoBindToServerClicked()
        {
            if (CurrentProject == null)
            {
                DialogManager.ShowError("There is no open projexts", "Project Error");
                return;
            }
            SaveProject(false);
            
        }


      

#region Yaser PCEMonitoringMode
        // A)OpenProjectForMonitoring B)ShowSmartBlock C)TurnOnlineAndMonitor
        public static void ShowSmartBlock(string smartInstanceGuid)
        {
        }

        public static bool StartMonitoring()
        {
           
            {
                return ToggleMonitoringStatus(false);
            }

        }

       
     

        public static bool OpenProjectForMonitoring(string filePath)
        {
            if (CurrentProject != null && CurrentProject.FileName == filePath)
            {
                Loading = false;
                return true; 
            }
            return OpenProject(filePath);
        }

#endregion

        public static void CheckForStartupMode()
        {
            if (StartupArgs != null && StartupArgs.Length == 2)
            {
                var projectPath = StartupArgs[0];
                var smartInstanceGuid = StartupArgs[1];
                if (MainManager.OpenProjectForMonitoring(projectPath))
                {
                    var err = "";


                    MainFormNew.Instance.TopMost = true;
                    MainFormNew.Instance.Focus();

                    MainFormNew.Instance.BringToFront();

                    MainFormNew.Instance.TopMost = false;
                    MainFormNew.Instance.Activate();
                }
            }
            else if (StartupArgs != null)
            {
                DoCommandLineRun(StartupArgs);
            }
        }

        private delegate bool OpenProjectForCommandLine(string path);
        private delegate void OpenForCommandLine(string path);
        private delegate bool CloseProjectForCommandLine();
        private delegate bool ShowPCEHSEBrowserForCommandLine();
        private delegate void RebuildForCommandLine();
        private delegate void TurnOffLineForCommandLine();
        private delegate void TurnOnLineForCommandLine();
        private delegate void ResetAllDevicesForCommandLine();
        private delegate void ResetDeviceCommandLine(DeviceFarinehType device);
        private delegate void DownloadForCommandLine();
        private delegate void ClearOutputPanel();
        private delegate bool MonitoringForCommandLine(bool param);
        private delegate void CommandLineDelegate(string args);

#if Farineh
public static void DoCommandLineRun(string []args)
        {
            var argParam = string.Join("###", args);
            var commandLineThread = new Thread(()=>DoCommandLineRunByThread(argParam));
            commandLineThread.Priority = ThreadPriority.Lowest;
            commandLineThread.Start();           
        }

        private static void DoCommandLineRunByThread(string argParam)
        {
            if (MainPage.InvokeRequired)
                MainPage.BeginInvoke(new CommandLineDelegate(DoCommandLineRunNoInvoke), argParam);
            else
                DoCommandLineRunNoInvoke(argParam);
        }

        internal static void DoCommandLineRun(string args1, string args2 = "", string args3 = "")
        {
            if (string.Equals(args1 ,"-OpenProject" ,StringComparison.InvariantCultureIgnoreCase) || args1 == "")
            {
                var projectPath = args2;
                if (!string.IsNullOrEmpty(projectPath))
                {
                    Loading = true;
                    if (MainPage.InvokeRequired)
                        MainPage.BeginInvoke(new OpenProjectForCommandLine(OpenProjectForMonitoring), projectPath);
                    else
                        OpenProjectForMonitoring(projectPath);
                }
            }
            else if (string.Equals(args1 , "-CloseProject" ,StringComparison.InvariantCultureIgnoreCase)|| args1 == "")
            {
                if (MainPage.InvokeRequired)
                    MainPage.BeginInvoke(new CloseProjectForCommandLine(CloseProject));
                else
                    CloseProject();
            }
           
            else if (string.Equals(args1, "-Rebuild",StringComparison.InvariantCultureIgnoreCase)  || args1 == "")
            {
                if (MainPage.InvokeRequired)
                    MainPage.BeginInvoke(new RebuildForCommandLine(Instance.RebuildProject));
                else
                    MainManager.Instance.RebuildProject();
            }
           
                        
            else if (string.Equals(args1, "-OpenPage",StringComparison.InvariantCultureIgnoreCase)  || args1 == "")
            {
                if (MainPage.InvokeRequired)
                    MainPage.BeginInvoke(new OpenForCommandLine(OpenPageEditor), args2);
                else
                    OpenPageEditor(args2);
            }

            else if (string.Equals(args1, "-ExpandTreeNode" ,StringComparison.InvariantCultureIgnoreCase) || args1 == "")
            {
                if (MainPage.InvokeRequired)
                    MainPage.BeginInvoke(new OpenForCommandLine(ExpandTreeNode), args2);
                else
                    ExpandTreeNode(args2);
            }

            else if (string.Equals(args1, "-ClearOutput", StringComparison.InvariantCultureIgnoreCase) || args1 == "")
            {
                if (MainPage.InvokeRequired)
                    MainPage.BeginInvoke(new ClearOutputPanel(MainOutputManager.Instance.ClearOutputPanel));
                else
                    MainOutputManager.Instance.ClearOutputPanel();
            }
         
       
        }
#endif

        public static void DoCommandLineRunNoInvoke(string paramArgs)
        {
            if(string.IsNullOrEmpty(paramArgs))
                return;
            CommandLineShowDialog = true;
            var args = Regex.Split(paramArgs, "###");
            for (int i = 0; i < args.Length; i++)
            {
                var args1 = args[i];
                var args2 = "";
                var args3 = "";
                if (string.Equals(args1, "-OpenProject", StringComparison.InvariantCultureIgnoreCase) || args[i] == "" ||
                    string.Equals(args[i], "-ResetDeviceHighLevel", StringComparison.InvariantCultureIgnoreCase) || args[i] == "" ||
                    string.Equals(args[i], "-ResetDeviceLowLevel", StringComparison.InvariantCultureIgnoreCase) || args[i] == "" ||
                    string.Equals(args[i], "-OpenPage", StringComparison.InvariantCultureIgnoreCase) || args[i] == "" ||
                    string.Equals(args[i] , "-ExpandTreeNode",StringComparison.InvariantCultureIgnoreCase)  || args[i] == "")
                {
                    args2 = args[i + 1];
                    i++;
                }
                else if(string.Equals(args1,"-SetDeviceTag",StringComparison.OrdinalIgnoreCase))
                {
                    //args2 is deviceTag and args3 is device IP
                    args2 = args[i + 1];
                    i++;
                    args3 = args[i + 1];
                    i++;
                }
                var thread = new Thread(() => DoCommandLineRun(args1, args2, args3));
                thread.Start();
                while (thread.IsAlive || Loading || BuildInProgress )
                {
                    Application.DoEvents();
                }
            }
            CommandLineShowDialog = false;
        }

        private static void OpenPageEditor(string pageName)
        {
            var node = XmlTreeView.Instance.GetChildInWholeTree(pageName, null);

            if (node == null)
            {
                var ffbRoot = FindFfbRoot();
                if(ffbRoot?.Node != null)
            node = XmlTreeView.Instance.GetChildInWholeTree(pageName, ffbRoot.Node);
            }

            if (node != null)
            {
                
                var farinehType = node.Tag as FarinehType;
                if (farinehType != null)
                {
                    var page = farinehType.GetPage();
                    DesktopManager.OpenEditor(page, "", null);
                }                
            }
        }
        private static FfbRoot FindFfbRoot()
        {
            if (ProjectNode.Instance != null)
            {
                return ProjectNode.Instance.FfbRoot;
            }
            var ffbRootNode = XmlTreeView.Instance.FindNodeByType("ffb-root");
            if (ffbRootNode != null && ffbRootNode.Tag is FfbRoot)
                return (FfbRoot)ffbRootNode.Tag;

            var ffbRootNodeCaption = XmlTreeView.Instance.GetChildInWholeTree("Flexible Function Blocks", null);
            if (ffbRootNodeCaption != null && ffbRootNodeCaption.Tag is FfbRoot)
                return (FfbRoot)ffbRootNodeCaption.Tag;

            return null;
        }

        private static void ExpandTreeNode(string treeName)
        {
            var node = XmlTreeView.Instance.GetChildInWholeTree(treeName, null);
            if (node != null)
            {
                var parent = node;
                while (parent!= null)
                {
                    parent.Expand();
                    parent = parent.Parent;
                }
            }
        }

        public static void DoViewOverviewClicked()
        {
            MainManager.WriteInfo("DoViewOverviewClicked");
            ShowControl(OverviewUI);
        }
        internal static void DoBeforeMainFormLoad()
        {
            try
            {

                StartedUp = false;
                ShowStepMessage("MainPage Load Enter");
                //MainManager.Instance.ChangeTheme("Default", VisualStyle.Default);

                Instance.mainFrameBarManager1.LockHostedFormForMDIChanges = true;


                MainPage.WindowState = FormWindowState.Maximized;
                MainPage.MdiChildActivate += Instance.OnMdiChildActivate;
                //this.mainFrameBarManager1.GetBarControl(this.mainFrameBarManager1.GetMergedEquivalent(this.mainToolBar, this.mainToolBar)).RowIndex = 0;
                //this.mainFrameBarManager1.GetBarControl(this.mainFrameBarManager1.GetMergedEquivalent(this.bar2, this.bar2)).RowIndex = 0;

                //this.mainFrameBarManager1.GetBarControl(this.mainFrameBarManager1.GetMergedEquivalent(codeEditorForm.bar2, codeEditorForm.bar2)).RowIndex = 1;
                //this.mainFrameBarManager1.GetBarControl(this.mainFrameBarManager1.GetMergedEquivalent(codeEditorForm.bar4, codeEditorForm.bar4)).RowIndex = 1;

                //ketmp mainPageDockingManager.CaptionButtons["CloseButton"].ImageIndex = 92;
                //                signalViewer.Visible = true;
                //var environmentPreferencesModel =
                //PreferencesModel.Instance.GetPreferenceModel(PreferenceSet.Environment) as EnvironmentPreferencesModel;
                //if (environmentPreferencesModel != null && environmentPreferencesModel.AutomaticTurnOnline)
                //{
                //    ShowPCEHSEBrowser();
                //    TurnOnline();
                //}
                LoadDeviceRepository();

                //todo uncomment splashScreen
                //         this.splashControl1.ShowDialogSplash(this);
                MainToolBoxManager.Instance.SetEnableViewGroup(false);
                Application.DoEvents();
                //SetDebuggingEnable(true);
                Application.DoEvents();
                MainManager.Instance.getDefaultDirectory();
                ShowStepMessage("MainPage Avtivate enter");
                MainPage.Activate();
                ShowStepMessage("MainPage InitializeToolbars enter");
                MainManager.Instance.InitializeToolbars();
                ShowStepMessage("MainPage InitializeToolbars leave");
                MainManager.Instance.UpdateButtonsEnabled();
                ShowStepMessage("MainPage Load Leave");
                MainManager.Instance.DoInitializeMainForm();
                //InitializeDeployementExplorer();
                MainManager.StartedUp = true;

                try
                {
/*                    AppStateSerializer appState = new AppStateSerializer(SerializeMode.BinaryFile, @"PCEDockingState", IsolatedStorageScope.Application);
                    MainPageDockingManager.LoadDockState(appState);
*/
                    AppStateSerializer app = new AppStateSerializer(SerializeMode.BinaryFile, "PCEDockingState");
                    MainPageDockingManager.LoadDockState(app);

                }
                catch (Exception e)
                {
                    WriteError(e);
                }

                

                for (int w = 0; w <= 4; w++)
                {
                    OnStatusChagedInteractive();
                }
                CheckForStartupMode();

#if MB_RTU_Configurator
                MainPage.Text = "Farineh RTU Configurator";
#else
#if Farineh
                    MainPage.Text = "DXS PCE";
                //                MainPage.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
#else
                    MainPage.Text = "MAPIDE";
                    MainPage.Icon = ((System.Drawing.Icon)(IconManager.GetIcon("MAPIDE64_64.ico")));
#endif
#endif

                TreeEditEnabled = true;
                LogicEditEnabled = true;

                EventLogManager.Instance.StartThread();
                //outputThread = new Thread(DoLogThreadWorks);
                //outputThread.Start();
            }
            catch (Exception e1)
            {
                WriteError(e1);
                DialogManager.ShowError(e1.Message, "MainFormLoad Error");
            }
        }

  
        public static void ExtractZipFile(string zipFileName, string targetFolderPath)
        {
            var winRarPath = @"C:\Program Files\WinRAR\WinRAR.exe";
            if (!File.Exists(winRarPath))
                winRarPath = @"C:\Program Files (x86)\WinRAR\WinRAR.exe";

            ProcessStartInfo startInfo = new ProcessStartInfo(winRarPath);
            startInfo.WindowStyle = ProcessWindowStyle.Maximized;
            startInfo.Arguments = string.Format(@"x {0} *.* {1}", zipFileName, targetFolderPath);
            try
            {
                // Call WaitForExit and then the using statement will close. 
                using (Process exeProcess = Process.Start(startInfo))
                {
                    exeProcess.WaitForExit();
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

       
        public string CreateProjectVersionFile()
        {
            if (CurrentProject == null)
            {
                WriteError("Project is not open...");
                return "";
            }
            var projectVersionPath = CurrentProject.FullPath.Trim('\\') + "_ProjectVerion.Xml";
            var xmlDoc = XmlHandling.XmlHandler.SetUpXMLFileFirstTime("ProjectVersions");
            var projectVersionNode = CurrentProject.ProjectVersion.GetXmlNode(xmlDoc);
            if (xmlDoc.DocumentElement != null)
                xmlDoc.DocumentElement.AppendChild(projectVersionNode);
            xmlDoc.Save(projectVersionPath);
            return projectVersionPath;            
        }

        public static string GetStackTrace()
        {
            var res = "";
            StackTrace stackTrace = new StackTrace(); // get call stack
            StackFrame[] stackFrames = stackTrace.GetFrames(); // get method calls (frames)

            // write call stack method names
            foreach (StackFrame stackFrame in stackFrames)
            {
                
                var method = stackFrame.GetMethod();
                if (method.Name != "GetStackTrace")
                    res += method.Name  + Environment.NewLine;// +"==> ";
            }
            return res;
        }

        public static XmlDocument GetXmlDocumentWithCheckOptimization(string filePath)
        {
            try
            {
                try
                {
                    var doc = new XmlDocument();
                    doc.Load(filePath);
                    return doc;
                }
                catch (Exception ex)
                {
                    var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(filePath);
                    var ms = new MemoryStream(xmlDocBytes);
                    var doc = new XmlDocument();
                    doc.Load(ms);
                    return doc;
                }
            }
            catch (Exception e)
            {
                return null;
            }        
        }

       
        public static void SaveXmlDocumentWithCheckOptimization(XmlDocument xmlDocument, string filePath, bool forceSaveOptimization = false)
        {
            if (PreferenceAppSettings.OptimizeProjectFiles || forceSaveOptimization)
                CompressionHelper.CompressXmlDocument(filePath, xmlDocument);
            else
                xmlDocument.Save(filePath);
        }


       
        internal static void CollectGC()
        {
            
        }

        public void UpdatePageBreakVisibility()
        {
            if (Instance.ActiveMdiChild != null && ((Page)Instance.ActiveMdiChild).Editor is GoFbdEditorBase)
            {
                var editor = ((Page)Instance.ActiveMdiChild).Editor as GoFbdEditorBase;
                editor.UpdatePageBreakVisibility();
            }
        }


        private static void UpdateStatusProjectName(string projectName)
        {
            StatusBarManager.Instance.ProjectName = projectName;
        }

        internal static void DoResetLayout()
        {
            DXS.PCE.DataTypes.Utils.DeleteFile("PCEDockingState.bin");
            string localFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            DXS.PCE.DataTypes.Utils.DeleteContentOfFolder(Path.Combine(localFolder,"IsolatedStorage"));

            try
            {
                var enumerator = (IEnumerator)MainPageDockingManager.Controls;
                Control control;
                while (enumerator.MoveNext())
                {
                    control = (Control)enumerator.Current;
                    MainPageDockingManager.FloatControl(control, new Rectangle(control.Location,control.Size));
                }
            }
            catch (Exception e)
            {
                WriteError(e);
            }

            try
            {
                if (File.Exists("PCEDockingStateDefault.bin"))
                {
                    AppStateSerializer app = new AppStateSerializer(SerializeMode.BinaryFile, "PCEDockingStateDefault");
                    MainPageDockingManager.LoadDockState(app);
                }
                else
                    MainPageDockingManager.LoadDesignerDockState();
                Instance.DoInitializeMainForm();

            }
            catch (Exception e)
            {
                WriteError(e);
            }
        }

        public void DoExportAllProjectToExcel()
        {
            if (CurrentProject==null)
                return;
            ProjectExplorer.XmlTreeNodeType.Project.DoExportProjectToExcel(ExportingParameterSelectedType.All);
        }
        public void DoImportAllProjectFromExcel()
        {
            if (CurrentProject==null)
                return;
            XmlTreeView.Instance.SelectedNode = XmlTreeView.Instance.Nodes[0] as XmlTreeNode;
            ProjectExplorer.XmlTreeNodeType.Project.DoImportProjectFromExcel();
        }
    }
    
    public class EventLogManager
    {

        private static EventLogManager _instance;
        private Thread outputThread;//= new Thread(DoLogThreadWorks);
        private Thread memoryOutputThread;//= new Thread(DoLogThreadWorks);
        private static bool _shouldStopLoggingThread;
        private System.Collections.Concurrent.ConcurrentQueue<LogQueueObject> _logQueue =
            new System.Collections.Concurrent.ConcurrentQueue<LogQueueObject>();        

        public static bool ShouldStopLoggingThread
        {
            get { return _shouldStopLoggingThread; }
            set
            {
                _shouldStopLoggingThread = value;
                if (value) 
                    Thread.Sleep(500);
            }
        }

        public static EventLogManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new EventLogManager();
                return _instance;
            }
        }

        public void AddInfoToQueue(string s, string categoryName, string actionName, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            WriteTextToOutput(s, Color.Blue, categoryName, actionName, targetOfLogItem);
        }

        public void AddErrorToQueue(Exception exception, string categoryName, string actionName, string additionalExceptionMessage = "", TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            var txt = exception!=null? exception.Message:additionalExceptionMessage;
            if(!string.IsNullOrEmpty(additionalExceptionMessage))
                txt = additionalExceptionMessage + (exception==null?"": (": " + exception.Message));
            WriteTextToOutput(txt, Color.Red, categoryName, actionName, targetOfLogItem, LogType.Error, exception);
        }

        public void AddErrorToQueue(string text, string categoryName, string actionName, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            WriteTextToOutput(text, Color.Red, categoryName, actionName, targetOfLogItem, LogType.Error, null);
        }

        public void AddWarningToQueue(string s, string categoryName, string actionName, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            WriteTextToOutput(s, Color.SaddleBrown, categoryName, actionName, targetOfLogItem, LogType.Warning);
        }

        public void AddMonitoringToQueue(string s, DateTime dateTime, string categoryName, string actionName, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            if (string.IsNullOrEmpty(categoryName))
                categoryName = "PCEMonitoring";
            if (outputThread.IsAlive)
            {
                var logItem = new LogQueueObject(s, Color.Purple, categoryName, actionName, LogType.MonitoringLog, null, dateTime, targetOfLogItem);
                logItem.Source = MainManager.Instance;
                _logQueue.Enqueue(logItem);
            }
            else
            {
                WriteLogQueueToOutput();
                ActualWriteTextToOutput(s, Color.Purple);
            }
        }

        private delegate void WriteToOtputDelegateWithColor(string text, Color color);

        private void ActualWriteTextToOutput(string s, Color color)
        {
            if (MainManager.Output.InvokeRequired)
            {
                try
                {
                    MainManager.Output.Invoke(new WriteToOtputDelegateWithColor(ActualWriteTextToOutput), s, color);
                }
                catch (ObjectDisposedException disposedException)
                {

                }
                catch (Exception e)
                {
                    // MessageBox.Show(e.Message);
                }
            }
            else
                MainOutputManager.Instance.WriteTextToOutput(s, color);
        }

        private void DoLogThreadWorks()
        {
            while (true)
            {
                Thread.Sleep(400);
                if (ShouldStopLoggingThread)
                    break;
                if (MainManager.Output.IsDisposed)
                    break;
                WriteLogQueueToOutput();
            }
        }
        private void DoLogThreadWorksForMemory()
        {
            while (true)
            {
                Thread.Sleep(15000);

                if (ShouldStopLoggingThread)
                    break;
                if (MainManager.Output.IsDisposed)
                    break;
                MainManager.WritePlanInfo("Memory Info Every 15 Sec: ", null, "Memory");
            }
        }

        private void WriteLogQueueToOutput()
        {

            var maxItemCount = 0;
            var log = "";
            var eventLogDic = new Dictionary<string, List<LogQueueObject>>();
            var queueCount = _logQueue.Count;
            queueCount = Math.Max(queueCount, 10000);            
            var lastColor = Color.Blue;
            {
                if (_logQueue.Count > 0)
                {
                    LogQueueObject logItem;
                    var b = _logQueue.TryPeek(out logItem);
                    if (b && logItem.TargetOfLogItem != TargetOfLogItem.EventLogger)
                        lastColor = logItem.Color;
                }
                while (_logQueue.Count > maxItemCount)
                {
                    LogQueueObject lastLog;
                    var b = _logQueue.TryDequeue(out lastLog);
                    if (lastLog != null && b)
                    {
                        if (string.IsNullOrEmpty(lastLog.CategoryName))
                            lastLog.CategoryName = "";
                        if (!eventLogDic.ContainsKey(lastLog.CategoryName))
                            eventLogDic.Add(lastLog.CategoryName, new List<LogQueueObject>());
                        if (_logQueue.Count > 2000 && lastColor != lastLog.Color && log.Length < 20000)
                        {
                            lastColor = Color.Black;
                        }
                        else if ((lastColor != lastLog.Color && !string.IsNullOrEmpty(log)) || log.Length > 50000)
                        {
                            ActualWriteTextToOutput(log.Trim(), lastColor);
                            log = "";
                            if (lastLog.TargetOfLogItem == TargetOfLogItem.EventLoggerAndOutput || lastLog.TargetOfLogItem == TargetOfLogItem.Output)
                                lastColor = lastLog.Color;
                        }
                        if (eventLogDic[lastLog.CategoryName].Count > queueCount)
                        {
                            MainManager.Instance.PceEventLogger.DoWriteToLog(eventLogDic[lastLog.CategoryName], lastLog.CategoryName);
                            eventLogDic[lastLog.CategoryName].Clear();
                        }
                        if (lastLog.TargetOfLogItem == TargetOfLogItem.EventLoggerAndOutput || lastLog.TargetOfLogItem == TargetOfLogItem.EventLogger)
                            eventLogDic[lastLog.CategoryName].Insert(0, lastLog);
                        if (lastLog.TargetOfLogItem == TargetOfLogItem.EventLoggerAndOutput || lastLog.TargetOfLogItem == TargetOfLogItem.Output)
                        {
                            log += lastLog.TextForOutput + Environment.NewLine;
                            if (lastColor != Color.Black)
                                lastColor = lastLog.Color;                        
                        }
                        //MainManager.Instance.PceEventLogger.DoWriteToLog(lastLog);
                    }
                }
            }
            foreach (var logsQueue in eventLogDic)
            {
                if(logsQueue.Value.Count > 0)
                    MainManager.Instance.PceEventLogger.DoWriteToLog(logsQueue.Value, logsQueue.Key);
            }
            if (!string.IsNullOrEmpty(log))
                ActualWriteTextToOutput(log.Trim(), lastColor);
        }

        private void WriteTextToOutput(string s, Color cl, string categoryName, string actionName, TargetOfLogItem targetOfLogItem,
                                       LogType logType = LogType.Info, Exception exception = null)
        {
            float privateSize;
            float virtualSize;
        //    MainManager.GetMemorySize(out privateSize, out virtualSize);
            var logItem = new LogQueueObject(s, cl, categoryName, actionName, logType, exception, targetOfLogItem);
        //    logItem.PrivateMemorySize = privateSize;
          //  logItem.VirtualMemorySize = virtualSize;
            logItem.Source = MainManager.Instance;
            if (outputThread != null && outputThread.IsAlive)
            {                
                _logQueue.Enqueue(logItem);
            }
            else
            {
                WriteLogQueueToOutput();
                MainManager.Instance.PceEventLogger.DoWriteToLog(logItem);
                ActualWriteTextToOutput(logItem.TextForOutput, cl);
            }

        }

        public void StartThread()
        {
            outputThread = new Thread(DoLogThreadWorks);
            outputThread.Start();
            memoryOutputThread = new Thread(DoLogThreadWorksForMemory);
            memoryOutputThread.Start();
        }
    }

    public class ObjectCountManager
    {
        private readonly Dictionary<string , int> _objectCount = new Dictionary<string, int>(); 

        private static ObjectCountManager _instance;
        public static ObjectCountManager Instance
        {
            get
            {
                if(_instance == null)
                    _instance = new ObjectCountManager();
                return _instance;
            }
        }

        public Dictionary<string, int> ObjectCount { get { return _objectCount; } }
 
        public void Clear()
        {
            ObjectCount.Clear();
        }

        public void AddToObjectCounter(object obj)
        {
            var key = GetObjKey(obj);
            if(!ObjectCount.ContainsKey(key))
                ObjectCount.Add(key, 0);
            ObjectCount[key]++;
        }

        private string GetObjKey(object o)
        {
            var res = "";
            try
            {
                StackTrace stackTrace = new StackTrace(); // get call stack
                StackFrame[] stackFrames = stackTrace.GetFrames(); // get method calls (frames)
                if (stackFrames != null && stackFrames.Length > 2)
                {
                    var method = stackFrames[2].GetMethod();
                    if (method.DeclaringType != null)
                        res += method.DeclaringType.Name + ".";
                    res += method.Name;
                }
                res += "\t";
                if (o != null)
                    res += o.ToString();
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
            }
            return res;
        }

      
  

        public void PrintObjectCountInformation()
        {
            var list = ObjectCount.Select(k => k.Key + "\t" + k.Value).ToList();
            var group1 = new Dictionary<string, int>();
            var group2 = new Dictionary<string, int>();
            foreach (var obj in ObjectCount)
            {
                var parts = obj.Key.Split('\t');
                if(!group1.ContainsKey(parts[0]))
                    group1.Add(parts[0], 0);
                if(!group2.ContainsKey(parts[1]))
                    group2.Add(parts[1], 0);
                group1[parts[0]] += obj.Value;
                group2[parts[1]] += obj.Value;
            }
            var list2 = group1.Select(k => k.Key + "\t" + k.Value).ToList();
            var list3 = group2.Select(k => k.Key + "\t" + k.Value).ToList();
            var txt = Environment.NewLine + string.Join(Environment.NewLine, list) + Environment.NewLine;
            var txt2 = Environment.NewLine + string.Join(Environment.NewLine, list2) + Environment.NewLine;
            var txt3 = Environment.NewLine + string.Join(Environment.NewLine, list3) + Environment.NewLine;
            MainManager.WriteInfo(txt);
            MainManager.WriteInfo("===========================================================");
            MainManager.WriteInfo(txt2);
            MainManager.WriteInfo("===========================================================");
            MainManager.WriteInfo(txt3);
        }
    }

   

}

