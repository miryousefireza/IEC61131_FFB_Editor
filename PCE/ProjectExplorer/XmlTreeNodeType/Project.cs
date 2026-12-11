using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Compression;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Project;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.Versioning;
using ExcelImportExport;
using FileProvider;
using DXS.PCE.DataTypes.Depository;
using System.Globalization;
using DXS.PCE.Main.Preferences;
#if IsEmbedConfigurator
using DXS.PCE.EmbedDownloadManager;
#endif
//using DXS.PCE.ProjectExplorer.VersionControl;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class Project : FarinehType
    {
        #region Fields

        private static Project instance;
        // private readonly ProjectVCItem projectVCItem;
        //private readonly ProjectVCItem projectVCItem;
        private int pouFarinehTypeCount;
        private bool optimizeProjectFiles;
        private ToolStripMenuItem Report_POUexportedNonSmart;
        private ToolStripMenuItem Report_ExportedBlocksAndExportedParameters;
        private ToolStripMenuItem ReportMenu;

        #endregion.

        #region Constructors
        public Project(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                //ProjectVCItem.RenewInstance(this);
                //projectVCItem = ProjectVCItem.Instance;
            }


        }


        #endregion

        #region Properties
        public static Project Instance
        {
            get
            {
                if (instance == null)
                {
                    var xmlTreeView = MainManager.Instance.ProjectExplorerTree.XmlTreeView;
                    TreeNode project = xmlTreeView.GetChild(null, "Library");
                    if (project == null)
                        return null;

                    instance = ((Project)project.Tag);
                }
                return instance;
            }
            set { instance = value; }
        }

        public float DefaultPinSpacing
        {
            get
            {
                return MainManager.CurrentProject.DefaultPinSpacing;
            }
            set
            {
                MainManager.CurrentProject.DefaultPinSpacing = value;
            }
        }

        [Browsable(false)]
        public int PouFarinehTypeCount
        {
            get { return pouFarinehTypeCount; }
        }
        //    [Browsable(false)]
        [ReadOnly(true)]
        public bool OptimizeProjectFiles
        {
            get { return optimizeProjectFiles; }
            set { optimizeProjectFiles = value; }
        }
        //[Browsable(false)]
        //public ProjectVCItem ProjectVCItem
        //{
        //    get { return projectVCItem; }
        //}

        [ReadOnly(true)]
        [ToBeSaved]
        public Color DefUndeployedColor1
        {
            get
            {
                if (MainManager.CurrentProject != null)
                    return MainManager.CurrentProject.DefUndeployedColor1;
                return Color.Black;
            }
            set
            {
                if (MainManager.CurrentProject != null)
                    MainManager.CurrentProject.DefUndeployedColor1 = value;
            }
        }

        [ReadOnly(true)]
        [ToBeSaved]
        public Color DefUndeployedColor2
        {
            get
            {
                if (MainManager.CurrentProject != null)
                    return MainManager.CurrentProject.DefUndeployedColor2;
                return Color.Black;
            }
            set
            {
                if (MainManager.CurrentProject != null)
                    MainManager.CurrentProject.DefUndeployedColor2 = value;
            }
        }

        [ToBeSaved]
        [ReadOnly(true)]
        public Color DefDeployedColor1
        {
            get
            {
                if (MainManager.CurrentProject != null)
                    return MainManager.CurrentProject.DefDeployedColor1;
                return Color.Black;
            }
            set
            {
                if (MainManager.CurrentProject != null)
                    MainManager.CurrentProject.DefDeployedColor1 = value;
            }
        }

        public bool UseNMobdbus
        {
            get; set;
        }
        [ReadOnly(true)]
        [ToBeSaved]
        public Color DefDeployedColor2
        {
            get
            {
                if (MainManager.CurrentProject != null)
                    return MainManager.CurrentProject.DefDeployedColor2;
                return Color.Black;
            }
            set
            {
                if (MainManager.CurrentProject != null)
                    MainManager.CurrentProject.DefUndeployedColor2 = value;
            }
        }

        
        
        [ReadOnly(true)]
        [ToBeSaved]
        public ProjectVersion ProjectVersion
        {
            get
            {
                if (MainManager.CurrentProject != null)
                    return MainManager.CurrentProject.ProjectVersion;
                return new ProjectVersion();
            }
        }

       
            
        public bool ShowExecutionOrder
        {
            get
            {

                return MainManager.CurrentProject.ShowExecutionOrder ;
            }
            set
            {
                MainManager.CurrentProject.ShowExecutionOrder = value;
            }
        }
#endregion

#region Methods

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType>{this};
                foreach (FarinehType farinehType in Children)
                {
                    res.AddRange(farinehType.RecursiveProjectServerItems);
                }
                return res;
            }
        }

        public FfbRoot FfbRoot
        {
            get
            {
                if (Node == null) return null;
                foreach (XmlTreeNode child in Node.Nodes)
                    if (child.Tag is FfbRoot)
                        return (FfbRoot)child.Tag;
                return null;
            }
        }

        private FfbRoot FindFfbRoot()
        {
            if (Node?.Nodes == null) return null;
            foreach (XmlTreeNode child in Node.Nodes)
            {
                if (child.Tag is FfbRoot)
                    return (FfbRoot)child.Tag;
            }
            return null;
        }



        public override ContextMenuStrip GetContextMenuStrip()
        {
            var menuStrip = base.GetContextMenuStrip();
            
            if (!MainManager.TreeEditEnabled)
                return menuStrip;
            menuStrip.Items.Add(new ToolStripSeparator());
            Report_POUexportedNonSmart = new ToolStripMenuItem("POUs And Non-Smart Exported Parameters");
            Report_ExportedBlocksAndExportedParameters = new ToolStripMenuItem("Exported Blocks And Parameters");
            ReportMenu = new ToolStripMenuItem("Reporting");
            
            ReportMenu.DropDownItems.AddRange(new ToolStripMenuItem[]{Report_POUexportedNonSmart, Report_ExportedBlocksAndExportedParameters});

            Report_ExportedBlocksAndExportedParameters.Click += new EventHandler(Report_ExportedBlocksAndExportedParameters_Click);


                             
            
            var exportAllParamsToExcel = new ToolStripMenuItem("Export To Excel (All Parameters)");
            var exportSelectedParamsToExcel = new ToolStripMenuItem("Export To Excel (Selected Parameters)");
            var exportModifiedParamsToExcel = new ToolStripMenuItem("Export To Excel (Modified Parameters)");
            var importFromExcel = new ToolStripMenuItem("Import From Excel");
            exportAllParamsToExcel.Click += ExportAllToExcel_Click;
            importFromExcel.Click += ImportFromExcel_Click;
            exportSelectedParamsToExcel.Click += ExportSelectedToExcel_Click;
            exportModifiedParamsToExcel.Click += ExportModifiedToExcel_Click;
            menuStrip.Items.Add(new ToolStripSeparator());
            menuStrip.Items.Add(exportAllParamsToExcel);
            menuStrip.Items.Add(exportSelectedParamsToExcel);
            menuStrip.Items.Add(exportModifiedParamsToExcel);
            menuStrip.Items.Add(importFromExcel);        
            return menuStrip;

        }

        void ExportSelectedToExcel_Click(object sender, EventArgs e)
        {
            DoExportProjectToExcel(ExportingParameterSelectedType.Selected);
        }

        void ExportModifiedToExcel_Click(object sender, EventArgs e)
        {
            DoExportProjectToExcel(ExportingParameterSelectedType.Modified);
        }

        void ExportAllToExcel_Click(object sender, EventArgs e)
        {
            DoExportProjectToExcel(ExportingParameterSelectedType.All);
        }

        internal static void DoExportProjectToExcel(ExportingParameterSelectedType exportingParameterSelectedType)
        {
            if (!Util.ExcelIsInstalled())
            {
                MainManager.WriteError("Excel is not installed on this machine");
                return;
            }
            try
            {
                ProjectImportExport.ExcelProgressManager.FrmProgressBar.Text = "Export Project to Excel";
                var exporter = new ProjectExportToExcel();
                exporter.ExportingParameterSelectedType = exportingParameterSelectedType;
                var fbdElements = new List<ProgrammingToolsElement>();
               
                ProjectImportExport.ExcelProgressManager.SetMainProgress(4);
               
                ProjectImportExport.ExcelProgressManager.MainValue++;
                if (ProjectImportExport.ExcelProgressManager.Cancel)
                {
                    ProjectImportExport.SetProgressManagerToNull();
                    return;
                }
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Export Fbd Elements";                
                exporter.GetDataIntoSheets(fbdElements);
                ProjectImportExport.ExcelProgressManager.MainValue++;
                if (ProjectImportExport.ExcelProgressManager.Cancel)
                {
                    ProjectImportExport.SetProgressManagerToNull();
                    return;
                }
               
                
                ProjectImportExport.SetProgressManagerToNull();
                var exportRes = exporter.WriteDataToExcel(MainManager.CurrentProject.Name);
                if (exportRes)
                    MainManager.WriteInfo("Export Project to excel done.");
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
            finally
            {
                ProjectImportExport.SetProgressManagerToNull();
            }
        }

 
        internal static void DoImportProjectFromExcel()
        {
            try
            {
                if (!Util.ExcelIsInstalled())
                    return;

               
                ProjectImportExport.ExcelProgressManager.SetMainProgress(10);
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Check Excel...";

                var importer = new ProjectImportFromExcel();
                var check = importer.ReadFileAndCheckIt();
                if (!check)
                    return;
                ProjectImportExport.ExcelProgressManager.MainValue++;
                if (ProjectImportExport.ExcelProgressManager.Cancel)
                {
                    ProjectImportExport.SetProgressManagerToNull();
                    return;
                }
                var mustDeleteDevices = new List<TreeNode>();
                var mustDeleteCses = new List<TreeNode>();
                var comAction = new TreeCompositeUndoRedoAction();
                var openForms = new List<Form>();
                Form[] mdiChildren = MainManager.WindowLayoutHost?.GetMdiChildren();
                if (mdiChildren != null)
                {
                    foreach (var openFrm in mdiChildren)
                        openForms.Add(openFrm);
                }
                foreach (var openFrm in openForms)
                {
                    openFrm.Close();
                }
                
                foreach (XmlTreeNode mustDeleteNode in mustDeleteCses)
                {
                    ProjectExplorer.Instance.XmlTreeView.DeleteInteractive(mustDeleteNode, true, comAction);
                }
                foreach (TreeNode node1 in HseNetwork.Instance.Node.Nodes)
                {
                    mustDeleteDevices.Add(node1);
                }
                foreach (XmlTreeNode mustDeleteNode in mustDeleteDevices)
                {
                    ProjectExplorer.Instance.XmlTreeView.DeleteInteractive(mustDeleteNode, true, comAction);
                }

                BlockDepository.Instance.NameManager.ClearAll();

                importer.DoImportFromExcel();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
            finally
            {
                ProjectImportExport.SetProgressManagerToNull();
            }

        }
        void ImportFromExcel_Click(object sender, EventArgs e)
        {
            DoImportProjectFromExcel();
        }


        void Report_ExportedBlocksAndExportedParameters_Click(object sender, EventArgs e)
        {
           // throw new NotImplementedException();
        }




      


        private bool hasBeenCheckedForInputLinkValidity = false;
        public bool HasBeenCheckedForInputLinkValidity
        {
            get { return hasBeenCheckedForInputLinkValidity; }
            set { hasBeenCheckedForInputLinkValidity = value; }
        }
        public override void DoAfterSave( XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave(args);

            try
            {
                ProjectExplorer projectExplorerTree = MainManager.Instance.ProjectExplorerTree;

                foreach (XmlTreeNode treeNode in projectExplorerTree.XmlTreeView.Nodes)
                {
                    pouFarinehTypeCount = countPouFarinehTypes(treeNode);
                }
                args.XmlElement.SetAttribute("PouFarinehTypeCount", pouFarinehTypeCount.ToString());

                //args.XmlElement.SetAttribute("startIpForPubsSubsLinks", PubsSubsStartIPAddress.ToString());
                //args.XmlElement.SetAttribute("startPortForPubsSubsLinks", PubsSubs_StartPortNumber.ToString());

                //if (!HasBeenCheckedForInputLinkValidity &&args.Document,args.XmlElement.Attributes.GetNamedItem("HasBeenCheckedForInputLinkValidity"==null)
                //{
                //    XmlHandler.AddAttribute(args.Document,args.XmlElement,  "HasBeenCheckedForInputLinkValidity", PubsSubsStartIPAddress.ToString());

                //}
                //initialize itemProgressBar for saveProject process. It is updated in PouFarinehType.DoAfterSave
                MainManager.initializeMainPageItemProgressBar(pouFarinehTypeCount);

#region Update Optimize File Option
                //optimizeProjectFiles = MainManager.OptimizeProjectFiles(OptimizeProjectFiles);
                args.XmlElement.SetAttribute("OptimizeProjectFiles", OptimizeProjectFiles.ToString()
                    );
#endregion
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }


        private static int countPouFarinehTypes(TreeNode root)
        {
            int count = 0;
            if (root != null && root.Nodes != null && root.Nodes.Count != 0)
            {
                foreach (TreeNode treeNode in root.Nodes)
                {
                    if (treeNode.Tag is PouFarinehType)
                    {
                        count++;
                    }
                    count += countPouFarinehTypes(treeNode);
                }
            }
            return count;
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.XmlElement.GetAttribute("PouFarinehTypeCount") != null)
                {
                    try
                    {
                        pouFarinehTypeCount = int.Parse(args.XmlElement.GetAttribute("PouFarinehTypeCount"));
                    }
                    catch
                    {
                        pouFarinehTypeCount = 0;
                    }
                }

                if (args.ActionType == XmlTreeViewActionType.AddXml ||
                    args.ActionType == XmlTreeViewActionType.AddInteractive) //Load
                {
                    var optimizeProjectAttr = args.XmlElement.Attributes.GetNamedItem("OptimizeProjectFiles");

                    if (optimizeProjectAttr != null )
                    {
                        if (optimizeProjectAttr.Value == "None")
                            OptimizeProjectFiles = PreferenceAppSettings.OptimizeProjectFiles;
                        // in this situation it's new project
                        else
                        {
                            bool opt;
                            bool.TryParse(optimizeProjectAttr.Value, out opt);
                            OptimizeProjectFiles = opt;
                        }

                    }
                    else
                        OptimizeProjectFiles = false;
                            //Project wit var optimizeProjectAttr = args.XmlElement.Attributes.GetNamedItem("OptimizeProjectFiles");


                    
                    MainManager.initializeMainPageItemProgressBar(pouFarinehTypeCount);


#region Update Optimize File Option

                    var b = OptimizeProjectFiles;
                    optimizeProjectFiles =
                        MainCompressionManager.ChangeProjectFilesCompressionStateIfNeeded(b);
                    args.XmlElement.SetAttribute("OptimizeProjectFiles", optimizeProjectFiles.ToString()
                        );

#endregion

                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        public static ArrayList ListAllTreeNodes()
        {
            var allTreeNodes = new ArrayList();
            ProjectSearcher.listChildren(allTreeNodes,
                                         MainManager.Instance.ProjectExplorerTree.XmlTreeView.GetChild(null, "Project"));
            return allTreeNodes;
        }


        public void CompleteLoad()
        {
//            instance.Node.Nodes[] 
        }

        public override string GetTooltip()
        {
            var res = "";
            if (MainManager.CurrentProject != null)
                res += MainManager.CurrentProject.ProjectVersion.ToString() + Environment.NewLine;
            var currentProcess = System.Diagnostics.Process.GetCurrentProcess();
            long totalBytesOfMemoryUsed = currentProcess.WorkingSet64;
            long privateMemorySize64 = currentProcess.PrivateMemorySize64;

            var privateSize = (privateMemorySize64 / 1024) / 1024;
            var virtualSize = (currentProcess.VirtualMemorySize64 / 1024) / 1024;
            var dif = Math.Round((privateSize / (double)virtualSize), 2);

            res += "Private Memory Size: " + privateSize + " MB" + Environment.NewLine;
            res += "Virtual Memory Size: " + virtualSize + " MB" + Environment.NewLine;
            res += "Private/Virtual: " + dif + Environment.NewLine;
            res += "Current User: " + "1234" + Environment.NewLine;
            //var getTotalMemory = GC.GetTotalMemory(false);
            //res += "currentProcess.WorkingSet64: " + totalBytesOfMemoryUsed/1024 +" KB"+ Environment.NewLine;
            //res += "currentProcess.PrivateMemorySize64: " + privateMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.VirtualMemorySize64: " + currentProcess.VirtualMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.NonpagedSystemMemorySize64: " + currentProcess.NonpagedSystemMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.PagedMemorySize64: " + currentProcess.PagedMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.PagedSystemMemorySize64: " + currentProcess.PagedSystemMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.PeakPagedMemorySize64: " + currentProcess.PeakPagedMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.PeakVirtualMemorySize64: " + currentProcess.PeakVirtualMemorySize64 / 1024 + " KB" + Environment.NewLine;
            //res += "currentProcess.PeakWorkingSet64: " + currentProcess.PeakWorkingSet64 / 1024 + " KB" + Environment.NewLine;
            ////res += "currentProcess.PrivateMemorySize64: " + currentProcess. / 1024 + " KB" + Environment.NewLine;
            //res += "GC.GetTotalMemory(false): " + getTotalMemory / 1024 + " KB" + Environment.NewLine;
            //res += "MaxWorkingSet: " + currentProcess.MaxWorkingSet + Environment.NewLine;
            //res += "Environment.WorkingSet: " + Environment.WorkingSet / 1024 + " KB" + Environment.NewLine;
            //res += "Environment.SystemPageSize: " + Environment.SystemPageSize / 1024 + " KB" + Environment.NewLine;
            
            return res.Trim();
        }

        public override void ClearOnClose()
        {
            instance = null;            
        }

#endregion

                    


    }
}
