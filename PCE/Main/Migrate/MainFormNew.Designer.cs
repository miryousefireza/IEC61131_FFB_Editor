using System;
using System.Windows.Forms;
using DXS.PCE.Main.Output;
using DXS.PCE.Main.Property;
using DXS.PCE.Main.Toolbox;


namespace DXS.PCE.Main.Migrate
{
    partial class MainFormNew
    {
       
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainFormNew));
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbpceToolbox1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbpcePropertyGrid1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbvariableBrowser1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccberrorlistView1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccb_outputView = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbprojectExplorer1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbpnlSearchResult = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccbdebuggingFbdInstanceWindow1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection ccboverviewUI1 = new Syncfusion.Windows.Forms.Tools.CaptionButtonsCollection();
            this.mainPageDockingManager = new Syncfusion.Windows.Forms.Tools.DockingManager(this.components);
            this.imageListViewToolbars = new System.Windows.Forms.ImageList(this.components);
            this.pceToolbox1 = new DXS.PCE.Main.Toolbox.PCEToolbox();
            this.pcePropertyGrid1 = new DXS.PCE.Main.Property.PCEPropertyGrid();
            this.variableBrowser1 = new DXS.PCE.VariableBrowser.VariableBrowser();
            this.errorlistView1 = new DXS.PCE.Main.Migrate.ErrorlistView();
            this._outputView = new DXS.PCE.Main.Output.OutputView();
            this.projectExplorer1 = new DXS.PCE.ProjectExplorer.ProjectExplorer();
            this.debuggingFbdInstanceWindow1 = new DXS.PCE.Debugging.DebuggingFbdInstanceWindow();
            this.pnlSearchResult = new System.Windows.Forms.Panel();
            this.searchResultControl1 = new DXS.PCE.ProjectExplorer.Searcher.SearchResultControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.overviewUI1 = new DXS.PCE.Main.Overview.OverviewUI();
            this.imageListFile = new System.Windows.Forms.ImageList(this.components);
            this.imageListBuild = new System.Windows.Forms.ImageList(this.components);
            this.imageListEdit = new System.Windows.Forms.ImageList(this.components);
            this.imageListView = new System.Windows.Forms.ImageList(this.components);
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.mainHelpProvider = new System.Windows.Forms.HelpProvider();
            this.mainFrameBarManager1 = new Syncfusion.Windows.Forms.Tools.XPMenus.MainFrameBarManager(this);
            this.bar1 = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "MainMenu");
            this.pbiFile = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biNewProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biOpen = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biOpenLocalProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCloseCurrentPage = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCloseProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCancelLoadProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biSaveProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biSaveAs = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biPrint = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biFileExit = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pbiEditMenu = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biUndo = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biRedo = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCut = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCopy = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biPaste = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biDelete = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biFind = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biFindNext = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biReplace = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pbiSelectTools = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biSelect = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biSelectArea = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biSelectPointer = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biSelectAll = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pbiViewMenu = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.pbiWindowMenu = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biViewProjectExplorer = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewToolbox = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewPropertyGrid = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewVariableBrowser = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewErrorlist = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewOutput = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biViewSearchResults = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biVewOverview = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biResetLayout = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biZoomin = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biZoomout = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pbiBuild = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biCheckPage = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biBuildProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biRebuildProject = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
                        this.pbiToolsMenu = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biAppearance = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biExportToExcel = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biImportFromExcel = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pbiWindow = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biTabbedMDI = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biWindowCascade = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biWindowTileHorizental = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biWindowTileVertical = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biCloseAllWindows = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.parentBarItem13 = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biHelp = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.imageListHelp = new System.Windows.Forms.ImageList(this.components);
            this.biHelpIndex = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biHelpSearch = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.biAbout = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.barZoom = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "tbZoom");
            this.barFile = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "File");
            this.barBuild = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "Build");
            this.barEdit = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "Edit");
            this.barViewToolboxes = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "ViewToolBox");
            this.barHelp = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "Help");
            this.tbSelect = new Syncfusion.Windows.Forms.Tools.XPMenus.Bar(this.mainFrameBarManager1, "Select");
            this.parentBarItem6 = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.pbiIOPinsView = new Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem();
            this.biIOPinsViewPinName = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.pibIOPinsViewChannelTag = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.barItem41 = new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem();
            this.tabbedMDIManager = new Syncfusion.Windows.Forms.Tools.TabbedMDIManager(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.mainPageDockingManager)).BeginInit();
            this.pnlSearchResult.SuspendLayout();
            this.searchResultControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainFrameBarManager1)).BeginInit();
            this.SuspendLayout();
            // 
            // mainPageDockingManager
            // 
            this.mainPageDockingManager.ActiveCaptionFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.World);
            this.mainPageDockingManager.AutoHideInterval = 350;
            this.mainPageDockingManager.AutoHideTabFont = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.World);
            this.mainPageDockingManager.DockLayoutStream = ((System.IO.MemoryStream)(resources.GetObject("mainPageDockingManager.DockLayoutStream")));
            this.mainPageDockingManager.DockTabFont = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.World);
            this.mainPageDockingManager.HostControl = this;
            this.mainPageDockingManager.ImageList = this.imageListViewToolbars;
            this.mainPageDockingManager.InActiveCaptionFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.World);
            this.mainPageDockingManager.Office2007Theme = Syncfusion.Windows.Forms.Office2007Theme.Silver;
            this.mainPageDockingManager.PersistState = true;
            this.mainPageDockingManager.ThemesEnabled = true;
            this.mainPageDockingManager.CaptionButtons.Add(new Syncfusion.Windows.Forms.Tools.CaptionButton(Syncfusion.Windows.Forms.Tools.CaptionButtonType.Close, "CloseButton"));
            this.mainPageDockingManager.CaptionButtons.Add(new Syncfusion.Windows.Forms.Tools.CaptionButton(Syncfusion.Windows.Forms.Tools.CaptionButtonType.Pin, "PinButton"));
            this.mainPageDockingManager.CaptionButtons.Add(new Syncfusion.Windows.Forms.Tools.CaptionButton(Syncfusion.Windows.Forms.Tools.CaptionButtonType.Menu, "MenuButton"));
            this.mainPageDockingManager.CaptionButtons.Add(new Syncfusion.Windows.Forms.Tools.CaptionButton(Syncfusion.Windows.Forms.Tools.CaptionButtonType.Maximize, "MaximizeButton"));
            this.mainPageDockingManager.CaptionButtons.Add(new Syncfusion.Windows.Forms.Tools.CaptionButton(Syncfusion.Windows.Forms.Tools.CaptionButtonType.Restore, "RestoreButton"));
            this.mainPageDockingManager.SetDockLabel(this.pceToolbox1, "Toolbox");
            ccbpceToolbox1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.pceToolbox1, ccbpceToolbox1);
            this.mainPageDockingManager.SetDockLabel(this.pcePropertyGrid1, "Property Grid");
            ccbpcePropertyGrid1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.pcePropertyGrid1, ccbpcePropertyGrid1);
            this.mainPageDockingManager.SetDockLabel(this.variableBrowser1, "Variable Browser");
            ccbvariableBrowser1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.variableBrowser1, ccbvariableBrowser1);
            this.mainPageDockingManager.SetDockLabel(this.errorlistView1, "Errors");
            ccberrorlistView1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.errorlistView1, ccberrorlistView1);
            this.mainPageDockingManager.SetDockLabel(this._outputView, "Output");
            ccb_outputView.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this._outputView, ccb_outputView);
            this.mainPageDockingManager.SetDockLabel(this.projectExplorer1, "Project Explorer");
            ccbprojectExplorer1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.projectExplorer1, ccbprojectExplorer1);
            this.mainPageDockingManager.SetDockLabel(this.pnlSearchResult, "Search");
            ccbpnlSearchResult.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.pnlSearchResult, ccbpnlSearchResult);
            this.mainPageDockingManager.SetDockLabel(this.debuggingFbdInstanceWindow1, "DebuggingFbdInstanceWindow");
            ccbdebuggingFbdInstanceWindow1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.debuggingFbdInstanceWindow1, ccbdebuggingFbdInstanceWindow1);
            this.mainPageDockingManager.SetDockLabel(this.overviewUI1, "Overview");
            ccboverviewUI1.MergeWith(this.mainPageDockingManager.CaptionButtons, false);
            this.mainPageDockingManager.SetCustomCaptionButtons(this.overviewUI1, ccboverviewUI1);
            // 
            // imageListViewToolbars
            // 
            this.imageListViewToolbars.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListViewToolbars.ImageStream")));
            this.imageListViewToolbars.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListViewToolbars.Images.SetKeyName(0, "Trend.ico");
            this.imageListViewToolbars.Images.SetKeyName(1, "Watch.ico");
            this.imageListViewToolbars.Images.SetKeyName(2, "Deployment.ico");
            this.imageListViewToolbars.Images.SetKeyName(3, "Exceptions.ico");
            this.imageListViewToolbars.Images.SetKeyName(4, "Output.ico");
            this.imageListViewToolbars.Images.SetKeyName(5, "ProjectExplorer.ico");
            this.imageListViewToolbars.Images.SetKeyName(6, "Properties.ico");
            this.imageListViewToolbars.Images.SetKeyName(7, "Reports.ico");
            this.imageListViewToolbars.Images.SetKeyName(8, "Toolbox.ico");

            // 
            // pceToolbox1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.pceToolbox1, true);
            this.pceToolbox1.Location = new System.Drawing.Point(1, 19);
            this.pceToolbox1.Name = "pceToolbox1";
            this.pceToolbox1.Size = new System.Drawing.Size(223, 119);
            this.pceToolbox1.TabIndex = 5;
            // 
            // pcePropertyGrid1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.pcePropertyGrid1, true);
            this.pcePropertyGrid1.Location = new System.Drawing.Point(1, 19);
            this.pcePropertyGrid1.Name = "pcePropertyGrid1";
            this.pcePropertyGrid1.ReadOnly = false;
            this.pcePropertyGrid1.Size = new System.Drawing.Size(144, 125);
            this.pcePropertyGrid1.TabIndex = 7;
            // 
            // variableBrowser1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.variableBrowser1, true);
            this.variableBrowser1.Location = new System.Drawing.Point(1, 19);
            this.variableBrowser1.Name = "variableBrowser1";
            this.variableBrowser1.Size = new System.Drawing.Size(144, 89);
            this.variableBrowser1.TabIndex = 9;
            this.variableBrowser1.VariableManager = null;
            // 
            // errorlistView1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.errorlistView1, true);
            this.errorlistView1.ErrorManager = null;
            this.errorlistView1.Location = new System.Drawing.Point(1, 19);
            this.errorlistView1.Name = "errorlistView1";
            this.errorlistView1.ShowError = true;
            this.errorlistView1.ShowMessages = false;
            this.errorlistView1.ShowWarnings = false;
            this.errorlistView1.Size = new System.Drawing.Size(1018, 195);
            this.errorlistView1.TabIndex = 9;
            // 
            // _outputView
            // 
            this.mainPageDockingManager.SetEnableDocking(this._outputView, true);
            this._outputView.Location = new System.Drawing.Point(1, 19);
            this._outputView.Name = "_outputView";
            this._outputView.Size = new System.Drawing.Size(794, 75);
            this._outputView.TabIndex = 11;
            // 
            // projectExplorer1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.projectExplorer1, true);
            this.projectExplorer1.Location = new System.Drawing.Point(1, 19);
            this.projectExplorer1.Name = "projectExplorer1";
            this.projectExplorer1.Size = new System.Drawing.Size(223, 52);
            this.projectExplorer1.TabIndex = 16;
            // 
            // debuggingFbdInstanceWindow1
            // 
            this.mainPageDockingManager.SetEnableDocking(this.debuggingFbdInstanceWindow1, true);
            this.debuggingFbdInstanceWindow1.Location = new System.Drawing.Point(1, 200);
            this.debuggingFbdInstanceWindow1.Name = "debuggingFbdInstanceWindow1";
            this.debuggingFbdInstanceWindow1.Size = new System.Drawing.Size(1018, 195);
            this.debuggingFbdInstanceWindow1.TabIndex = 18;
            this.debuggingFbdInstanceWindow1.Visible = false;
           
            
            // 
            // pnlSearchResult
            // 
            this.pnlSearchResult.Controls.Add(this.searchResultControl1);
            this.mainPageDockingManager.SetEnableDocking(this.pnlSearchResult, true);
            this.pnlSearchResult.Location = new System.Drawing.Point(1, 19);
            this.pnlSearchResult.Name = "pnlSearchResult";
            this.pnlSearchResult.Size = new System.Drawing.Size(1018, 195);
            this.pnlSearchResult.TabIndex = 12;
            this.pnlSearchResult.Visible = false;
            // 
            // searchResultControl1
            // 
            this.searchResultControl1.Controls.Add(this.tabPage1);
            this.searchResultControl1.Controls.Add(this.tabPage2);
            this.searchResultControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchResultControl1.Location = new System.Drawing.Point(0, 0);
            this.searchResultControl1.Name = "searchResultControl1";
            this.searchResultControl1.SelectedIndex = 0;
            this.searchResultControl1.Size = new System.Drawing.Size(1018, 195);
            this.searchResultControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1010, 169);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1010, 169);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;
           
            
            // 
            // overviewUI1
            // 
            this.overviewUI1.AutoSize = true;
            this.mainPageDockingManager.SetEnableDocking(this.overviewUI1, true);
            this.overviewUI1.Location = new System.Drawing.Point(1, 19);
            this.overviewUI1.Name = "overviewUI1";
            this.overviewUI1.Size = new System.Drawing.Size(1018, 195);
            this.overviewUI1.TabIndex = 51;
            
           
            // 
            // imageListFile
            // 
            this.imageListFile.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListFile.ImageStream")));
            this.imageListFile.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListFile.Images.SetKeyName(0, "New.ico");
            this.imageListFile.Images.SetKeyName(1, "OpenProject.ico");
            this.imageListFile.Images.SetKeyName(2, "DataServer.ico");
            this.imageListFile.Images.SetKeyName(3, "Save.ico");
            this.imageListFile.Images.SetKeyName(4, "SaveAll.ico");
            this.imageListFile.Images.SetKeyName(5, "CloseProject.ico");
            // 
            // imageListBuild
            // 
            this.imageListBuild.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListBuild.ImageStream")));
            this.imageListBuild.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListBuild.Images.SetKeyName(0, "Build.ico");
            this.imageListBuild.Images.SetKeyName(1, "CheckPage.ico");
            this.imageListBuild.Images.SetKeyName(2, "CheckProject.ico");
            this.imageListBuild.Images.SetKeyName(3, "ReBuild.ico");
            // 
            // imageListEdit
            // 
            this.imageListEdit.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListEdit.ImageStream")));
            this.imageListEdit.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListEdit.Images.SetKeyName(0, "Copy.ico");
            this.imageListEdit.Images.SetKeyName(1, "Cut.ico");
            this.imageListEdit.Images.SetKeyName(2, "Paste.ico");
            this.imageListEdit.Images.SetKeyName(3, "DoBiRedoClicked.ico");
            this.imageListEdit.Images.SetKeyName(4, "Search.ico");
            this.imageListEdit.Images.SetKeyName(5, "DoBiUndoClick.ico");
            this.imageListEdit.Images.SetKeyName(6, "RemoveNode.ico");
            this.imageListEdit.Images.SetKeyName(7, "Search.ico");
            this.imageListEdit.Images.SetKeyName(8, "Pointer.ico");
            this.imageListEdit.Images.SetKeyName(9, "SelectRegion.ico");
            // 
            // imageListView
            // 
            this.imageListView.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListView.ImageStream")));
            this.imageListView.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListView.Images.SetKeyName(0, "ZoomOut.ico");
            this.imageListView.Images.SetKeyName(1, "ZoomIn.ico");
            
            // 
            // mainHelpProvider
            // 
            this.mainHelpProvider.HelpNamespace = "";
            // 
            // mainFrameBarManager1
            // 
            this.mainFrameBarManager1.AutoLoadCustomData = true;
            this.mainFrameBarManager1.AutoSaveCustomData = true;
            this.mainFrameBarManager1.BarPositionInfo = ((System.IO.MemoryStream)(resources.GetObject("mainFrameBarManager1.BarPositionInfo")));
            this.mainFrameBarManager1.Bars.Add(this.bar1);
            this.mainFrameBarManager1.Bars.Add(this.barZoom);
            this.mainFrameBarManager1.Bars.Add(this.barFile);
            this.mainFrameBarManager1.Bars.Add(this.barBuild);
            this.mainFrameBarManager1.Bars.Add(this.barEdit);
            this.mainFrameBarManager1.Bars.Add(this.barViewToolboxes);
            this.mainFrameBarManager1.Bars.Add(this.barHelp);
            this.mainFrameBarManager1.Bars.Add(this.tbSelect);
            this.mainFrameBarManager1.Categories.Add("&File");
            this.mainFrameBarManager1.Categories.Add("&Edit");
            this.mainFrameBarManager1.Categories.Add("&View");
            this.mainFrameBarManager1.Categories.Add("&Project");
            this.mainFrameBarManager1.Categories.Add("&Build");
            this.mainFrameBarManager1.Categories.Add("SourceControl");
            this.mainFrameBarManager1.Categories.Add("&Tools");
            this.mainFrameBarManager1.Categories.Add("&Windows");
            this.mainFrameBarManager1.Categories.Add("&Help");
            this.mainFrameBarManager1.CurrentBaseFormType = "";
            this.mainFrameBarManager1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.mainFrameBarManager1.Form = this;
            this.mainFrameBarManager1.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.pbiViewMenu,
            this.pbiWindowMenu,
            this.biViewToolbox,
            this.biViewPropertyGrid,
            this.biViewVariableBrowser,
            this.biViewProjectExplorer,
            this.biViewOutput,
            this.biViewErrorlist,
            this.parentBarItem13,
            this.biZoomin,
            this.biZoomout,
            this.biResetLayout,
            this.parentBarItem6,
            this.pbiIOPinsView,
            this.biIOPinsViewPinName,
            this.pibIOPinsViewChannelTag,
            this.biViewSearchResults,
            this.biHelp,
            this.biHelpIndex,
            this.biHelpSearch,
            this.biAbout,
            this.pbiEditMenu,
            this.pbiFile,
            this.biUndo,
            this.biNewProject,
            this.biRedo,
            this.biOpen,
            this.biCut,
            this.biOpenLocalProject,
            this.biCloseCurrentPage,
            this.biCloseProject,
            this.biCancelLoadProject,
            this.biSaveProject,
            this.biSaveAs,
            this.biPrint,
            this.biFileExit,
            this.biCopy,
            this.biPaste,
            this.biDelete,
            this.biFind,
            this.biFindNext,
            this.biReplace,
            this.pbiSelectTools,
            this.biSelectArea,
            this.biSelectPointer,
            this.biSelectAll,
            this.biSelect,
            this.pbiBuild,
            this.biCheckPage,
            this.biRebuildProject,
            this.biBuildProject,
            this.pbiWindow,
            this.biWindowCascade,
            this.biWindowTileHorizental,
            this.biWindowTileVertical,
            this.pbiToolsMenu,
            this.biCloseAllWindows,
            this.biAppearance,
            this.biExportToExcel,
            this.biImportFromExcel,
            this.barItem41,
            this.biTabbedMDI,
            this.biVewOverview});
            this.mainFrameBarManager1.ResetCustomization = false;
            // 
            // bar1
            // 
            this.bar1.BarName = "MainMenu";
            this.bar1.BarStyle = ((Syncfusion.Windows.Forms.Tools.XPMenus.BarStyle)((((Syncfusion.Windows.Forms.Tools.XPMenus.BarStyle.AllowQuickCustomizing | Syncfusion.Windows.Forms.Tools.XPMenus.BarStyle.IsMainMenu) 
            | Syncfusion.Windows.Forms.Tools.XPMenus.BarStyle.Visible) 
            | Syncfusion.Windows.Forms.Tools.XPMenus.BarStyle.DrawDragBorder)));
            this.bar1.Caption = "MainMenu";
            this.bar1.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.pbiFile,
            this.pbiEditMenu,
            this.pbiViewMenu,
            this.pbiBuild,
            this.pbiToolsMenu,
            this.pbiWindow,
            this.parentBarItem13});
            this.bar1.Manager = this.mainFrameBarManager1;
            // 
            // pbiFile
            // 
            this.pbiFile.CategoryIndex = 0;
            this.pbiFile.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiFile.ID = "File";
            this.pbiFile.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biNewProject,
            this.biOpen,
            this.biCloseCurrentPage,
            this.biCloseProject,
            this.biCancelLoadProject,
            this.biSaveProject,
            this.biSaveAs,
            this.biPrint,
            this.biFileExit});
            this.pbiFile.SeparatorIndices.AddRange(new int[] {
            0,
            2,
            4,
            6,
            7});
            this.pbiFile.Text = "&File";
            // 
            // biNewProject
            // 
            this.biNewProject.CategoryIndex = 0;
            this.biNewProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biNewProject.ID = "&New Project";
            this.biNewProject.ImageIndex = 0;
            this.biNewProject.ImageList = this.imageListFile;
            this.biNewProject.Shortcut = System.Windows.Forms.Shortcut.CtrlN;
            this.biNewProject.Text = "&New Project";
            this.biNewProject.Click += new System.EventHandler(this.biNewProject_Click);
            // 
            // biOpen
            // 
            this.biOpen.CategoryIndex = 0;
            this.biOpen.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biOpen.ID = "&Open";
            this.biOpen.ImageIndex = 1;
            this.biOpen.ImageList = this.imageListFile;
            this.biOpen.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biOpenLocalProject});
            this.biOpen.Style = Syncfusion.Windows.Forms.VisualStyle.OfficeXP;
            this.biOpen.Text = "&Open";
            // 
            // biOpenLocalProject
            // 
            this.biOpenLocalProject.CategoryIndex = 0;
            this.biOpenLocalProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biOpenLocalProject.ID = "biOpenLocalProject";
            this.biOpenLocalProject.ImageIndex = 1;
            this.biOpenLocalProject.ImageList = this.imageListFile;
            this.biOpenLocalProject.Text = "Local Project";
            this.biOpenLocalProject.Click += new System.EventHandler(this.biOpenLocalProject_Click);
            
            // 
            // biCloseCurrentPage
            // 
            this.biCloseCurrentPage.CategoryIndex = 0;
            this.biCloseCurrentPage.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCloseCurrentPage.ID = "biCloseCurrentPage";
            this.biCloseCurrentPage.ImageList = this.imageListFile;
            this.biCloseCurrentPage.Text = "&Close";
            this.biCloseCurrentPage.Click += new System.EventHandler(this.biCloseCurrentPage_Click);
            // 
            // biCloseProject
            // 
            this.biCloseProject.CategoryIndex = 0;
            this.biCloseProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCloseProject.ID = "Close Project";
            this.biCloseProject.ImageIndex = 5;
            this.biCloseProject.ImageList = this.imageListFile;
            this.biCloseProject.Text = "Close Project";
            this.biCloseProject.Click += new System.EventHandler(this.biCloseProject_Click);
            // 
            // biCancelLoadProject
            // 
            this.biCancelLoadProject.CategoryIndex = 0;
            this.biCancelLoadProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCancelLoadProject.ID = "Cancel Load";
            this.biCancelLoadProject.ImageIndex = 6;
            this.biCancelLoadProject.ImageList = this.imageListFile;
            this.biCancelLoadProject.Text = "Cancel Load";
            this.biCancelLoadProject.Click += new System.EventHandler(this.biCancelLoadProject_Click);
            // 
            // biSaveProject
            // 
            this.biSaveProject.CategoryIndex = 0;
            this.biSaveProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSaveProject.Enabled = true;
            this.biSaveProject.ID = "biSave";
            this.biSaveProject.ImageIndex = 3;
            this.biSaveProject.ImageList = this.imageListFile;
            this.biSaveProject.Shortcut = System.Windows.Forms.Shortcut.CtrlS;
            this.biSaveProject.Text = "&Save";
            this.biSaveProject.Click += new System.EventHandler(this.biSaveProject_Click);
            // 
            // biSaveAs
            // 
            this.biSaveAs.CategoryIndex = 0;
            this.biSaveAs.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSaveAs.Enabled = true;
            this.biSaveAs.ID = "biSaveAs";
            this.biSaveAs.ImageIndex = 4;
            this.biSaveAs.ImageList = this.imageListFile;
            this.biSaveAs.Shortcut = System.Windows.Forms.Shortcut.CtrlShiftS;
            this.biSaveAs.Text = "Save As...";
            this.biSaveAs.Click += new System.EventHandler(this.biSaveAll_Click);
            // 
            // biPrint
            // 
            this.biPrint.CategoryIndex = 0;
            this.biPrint.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biPrint.Enabled = false;
            this.biPrint.ID = "biPrint";
            this.biPrint.ImageIndex = 4;
            this.biPrint.ImageList = this.imageListFile;
            this.biPrint.Shortcut = System.Windows.Forms.Shortcut.CtrlShiftP;
            this.biPrint.Text = "Print...";
            this.biPrint.Click += new System.EventHandler(this.biPrint_Click);
            
            
            
            // 
            // biFileExit
            // 
            this.biFileExit.CategoryIndex = 0;
            this.biFileExit.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biFileExit.ID = "biExit";
            this.biFileExit.Shortcut = System.Windows.Forms.Shortcut.CtrlE;
            this.biFileExit.Text = "Exit";
            this.biFileExit.Click += new System.EventHandler(this.biFileExit_Click);
            // 
            // pbiEditMenu
            // 
            this.pbiEditMenu.CategoryIndex = 1;
            this.pbiEditMenu.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiEditMenu.ID = "biEditMenu";
            this.pbiEditMenu.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biUndo,
            this.biRedo,
            this.biCut,
            this.biCopy,
            this.biPaste,
            this.biDelete,
            this.biFind,
            this.biFindNext,
            this.biReplace,
            this.pbiSelectTools,
            this.biSelectAll});
            this.pbiEditMenu.SeparatorIndices.AddRange(new int[] {
            2,
            6,
            9,
            10});
            this.pbiEditMenu.Text = "Edit";
            // 
            // biUndo
            // 
            this.biUndo.CategoryIndex = 1;
            this.biUndo.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biUndo.ID = "biUndo";
            this.biUndo.ImageIndex = 5;
            this.biUndo.ImageList = this.imageListEdit;
            this.biUndo.Shortcut = System.Windows.Forms.Shortcut.CtrlZ;
            this.biUndo.Text = "Undo";
            this.biUndo.Click += new System.EventHandler(this.biUndo_Click);
            // 
            // biRedo
            // 
            this.biRedo.CategoryIndex = 1;
            this.biRedo.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biRedo.ID = "DoBiRedoClicked";
            this.biRedo.ImageIndex = 3;
            this.biRedo.ImageList = this.imageListEdit;
            this.biRedo.Shortcut = System.Windows.Forms.Shortcut.CtrlY;
            this.biRedo.Text = "Redo";
            this.biRedo.Click += new System.EventHandler(this.biRedo_Click);
            // 
            // biCut
            // 
            this.biCut.CategoryIndex = 1;
            this.biCut.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCut.ID = "biCut";
            this.biCut.ImageIndex = 1;
            this.biCut.ImageList = this.imageListEdit;
            this.biCut.Shortcut = System.Windows.Forms.Shortcut.CtrlX;
            this.biCut.Text = "Cut";
            this.biCut.Click += new System.EventHandler(this.biCut_Click);
            // 
            // biCopy
            // 
            this.biCopy.CategoryIndex = 1;
            this.biCopy.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCopy.ID = "biCopy";
            this.biCopy.ImageIndex = 0;
            this.biCopy.ImageList = this.imageListEdit;
            this.biCopy.Shortcut = System.Windows.Forms.Shortcut.CtrlC;
            this.biCopy.Text = "Copy";
            this.biCopy.Click += new System.EventHandler(this.biCopy_Click);
            // 
            // biPaste
            // 
            this.biPaste.CategoryIndex = 1;
            this.biPaste.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biPaste.ID = "biPaste";
            this.biPaste.ImageIndex = 2;
            this.biPaste.ImageList = this.imageListEdit;
            this.biPaste.Shortcut = System.Windows.Forms.Shortcut.CtrlV;
            this.biPaste.Text = "Paste";
            this.biPaste.Click += new System.EventHandler(this.biPaste_Click);
            // 
            // biDelete
            // 
            this.biDelete.CategoryIndex = 1;
            this.biDelete.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biDelete.ID = "biDelete";
            this.biDelete.ImageIndex = 6;
            this.biDelete.ImageList = this.imageListEdit;
            this.biDelete.Shortcut = System.Windows.Forms.Shortcut.Del;
            this.biDelete.Text = "Delete";
            this.biDelete.Click += new System.EventHandler(this.biDelete_Click);
            // 
            // biFind
            // 
            this.biFind.CategoryIndex = 1;
            this.biFind.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biFind.ID = "biFind";
            this.biFind.ImageIndex = 4;
            this.biFind.ImageList = this.imageListEdit;
            this.biFind.Shortcut = System.Windows.Forms.Shortcut.CtrlF;
            this.biFind.Text = "FindDialog";
            this.biFind.Click += new System.EventHandler(this.biFind_Click);
            // 
            // biFindNext
            // 
            this.biFindNext.CategoryIndex = 1;
            this.biFindNext.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biFindNext.ID = "biFindNext";
            this.biFindNext.ImageList = this.imageListEdit;
            this.biFindNext.Shortcut = System.Windows.Forms.Shortcut.F3;
            this.biFindNext.Text = "FindDialog Next";
            this.biFindNext.Click += new System.EventHandler(this.biFindNext_Click);
            // 
            // biReplace
            // 
            this.biReplace.CategoryIndex = 1;
            this.biReplace.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biReplace.ID = "biReplace";
            this.biReplace.Shortcut = System.Windows.Forms.Shortcut.CtrlH;
            this.biReplace.Text = "Replace";
            this.biReplace.Visible = false;
            this.biReplace.Click += new System.EventHandler(this.biReplace_Click);
            // 
            // pbiSelectTools
            // 
            this.pbiSelectTools.CategoryIndex = 1;
            this.pbiSelectTools.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiSelectTools.ID = "biSelectTools";
            this.pbiSelectTools.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biSelect,
            this.biSelectArea,
            this.biSelectPointer});
            this.pbiSelectTools.SeparatorIndices.AddRange(new int[] {
            2});
            this.pbiSelectTools.Style = Syncfusion.Windows.Forms.VisualStyle.OfficeXP;
            this.pbiSelectTools.Text = "Select Tools";
            // 
            // biSelect
            // 
            this.biSelect.CategoryIndex = 1;
            this.biSelect.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSelect.ID = "biSelect";
            this.biSelect.ImageList = this.imageListEdit;
            this.biSelect.Text = "Select";
            this.biSelect.Click += new System.EventHandler(this.biSelect_Click);
            // 
            // biSelectArea
            // 
            this.biSelectArea.CategoryIndex = 1;
            this.biSelectArea.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSelectArea.ID = "biSelectRegion";
            this.biSelectArea.ImageIndex = 9;
            this.biSelectArea.ImageList = this.imageListEdit;
            this.biSelectArea.Text = "Select Area";
            this.biSelectArea.Click += new System.EventHandler(this.biSelectArea_Click);
            // 
            // biSelectPointer
            // 
            this.biSelectPointer.CategoryIndex = 1;
            this.biSelectPointer.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSelectPointer.ID = "biSelectPointer";
            this.biSelectPointer.ImageIndex = 8;
            this.biSelectPointer.ImageList = this.imageListEdit;
            this.biSelectPointer.Text = "Pointer";
            this.biSelectPointer.Click += new System.EventHandler(this.biSelectPointer_Click);
            // 
            // biSelectAll
            // 
            this.biSelectAll.CategoryIndex = 1;
            this.biSelectAll.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biSelectAll.ID = "biSelectAll";
            this.biSelectAll.Shortcut = System.Windows.Forms.Shortcut.CtrlA;
            this.biSelectAll.Text = "Select All";
            this.biSelectAll.Click += new System.EventHandler(this.biSelectAll_Click);
            // 
            // pbiViewMenu
            // 
            this.pbiViewMenu.CategoryIndex = 2;
            this.pbiViewMenu.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiViewMenu.ID = "biView";
            this.pbiViewMenu.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.pbiWindowMenu,
            this.biZoomin,
            this.biZoomout});
            this.pbiViewMenu.SeparatorIndices.AddRange(new int[] {
            1});
            this.pbiViewMenu.Text = "View";
            // 
            // pbiWindowMenu
            // 
            this.pbiWindowMenu.CategoryIndex = 2;
            this.pbiWindowMenu.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiWindowMenu.ID = "biViewWindow";
            this.pbiWindowMenu.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biViewProjectExplorer,
            this.biViewToolbox,
            this.biViewPropertyGrid,
            this.biViewVariableBrowser,
            this.biViewErrorlist,
            this.biViewOutput,
            this.biViewSearchResults,
            this.biVewOverview,
            this.biResetLayout});
            this.pbiWindowMenu.SeparatorIndices.AddRange(new int[] {
            15});
            this.pbiWindowMenu.Style = Syncfusion.Windows.Forms.VisualStyle.OfficeXP;
            this.pbiWindowMenu.Text = "Window";
            // 
            // biViewProjectExplorer
            // 
            this.biViewProjectExplorer.CategoryIndex = 2;
            this.biViewProjectExplorer.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewProjectExplorer.ID = "biViewProjectExplorer";
            this.biViewProjectExplorer.ImageIndex = 5;
            this.biViewProjectExplorer.ImageList = this.imageListViewToolbars;
            this.biViewProjectExplorer.Text = "Project Explorer";
            this.biViewProjectExplorer.Click += new System.EventHandler(this.biViewProjectExplorer_Click);
            // 
            // biViewToolbox
            // 
            this.biViewToolbox.CategoryIndex = 2;
            this.biViewToolbox.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewToolbox.ID = "biViewToolbox";
            this.biViewToolbox.ImageIndex = 8;
            this.biViewToolbox.ImageList = this.imageListViewToolbars;
            this.biViewToolbox.Text = "Toolbox";
            this.biViewToolbox.Click += new System.EventHandler(this.biViewToolbox_Click);
            // 
            // biViewPropertyGrid
            // 
            this.biViewPropertyGrid.CategoryIndex = 2;
            this.biViewPropertyGrid.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewPropertyGrid.ID = "biViewPropertyGrid";
            this.biViewPropertyGrid.ImageIndex = 6;
            this.biViewPropertyGrid.ImageList = this.imageListViewToolbars;
            this.biViewPropertyGrid.Text = "Property Grid";
            this.biViewPropertyGrid.Click += new System.EventHandler(this.biViewPropertyGrid_Click);
            // 
            // biViewVariableBrowser
            // 
            this.biViewVariableBrowser.CategoryIndex = 2;
            this.biViewVariableBrowser.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewVariableBrowser.ID = "biViewVariableBrowser";
            this.biViewVariableBrowser.ImageList = this.imageListViewToolbars;
            this.biViewVariableBrowser.Text = "Variable Browser";
            this.biViewVariableBrowser.Click += new System.EventHandler(this.biViewVariableBrowser_Click);
            // 
            // biViewErrorlist
            // 
            this.biViewErrorlist.CategoryIndex = 2;
            this.biViewErrorlist.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewErrorlist.ID = "biViewErrorlist";
            this.biViewErrorlist.ImageIndex = 3;
            this.biViewErrorlist.ImageList = this.imageListViewToolbars;
            this.biViewErrorlist.Text = "Error List";
            this.biViewErrorlist.Click += new System.EventHandler(this.biViewErrorlist_Click);
            // 
            // biViewOutput
            // 
            this.biViewOutput.CategoryIndex = 2;
            this.biViewOutput.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewOutput.ID = "biViewOutput";
            this.biViewOutput.ImageIndex = 4;
            this.biViewOutput.ImageList = this.imageListViewToolbars;
            this.biViewOutput.Text = "Output";
            this.biViewOutput.Click += new System.EventHandler(this.biViewOutput_Click);
            // 
            // biViewSearchResults
            // 
            this.biViewSearchResults.CategoryIndex = 2;
            this.biViewSearchResults.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biViewSearchResults.ID = "biViewSearchResults";
            this.biViewSearchResults.Text = "Search Results";
            this.biViewSearchResults.Click += new System.EventHandler(this.biViewSearchResults_Click);
           
            // 
            // biVewOverview
            // 
            this.biVewOverview.CategoryIndex = 2;
            this.biVewOverview.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biVewOverview.ID = "biViewOverview";
            this.biVewOverview.Text = "Overview";
            this.biVewOverview.Click += new System.EventHandler(this.biVewOverview_Click);
            // 
            // biResetLayout
            // 
            this.biResetLayout.CategoryIndex = 2;
            this.biResetLayout.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biResetLayout.ID = "biViewResetLayout";
            this.biResetLayout.Text = "Reset Layout";
            this.biResetLayout.Click += new System.EventHandler(this.biResetLayout_Click);
            // 
            // biZoomin
            // 
            this.biZoomin.CategoryIndex = 2;
            this.biZoomin.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biZoomin.ID = "biZoomIn";
            this.biZoomin.ImageIndex = 1;
            this.biZoomin.ImageList = this.imageListView;
            this.biZoomin.Text = "Zoom In";
            this.biZoomin.Click += new System.EventHandler(this.biZoomin_Click);
            // 
            // biZoomout
            // 
            this.biZoomout.CategoryIndex = 2;
            this.biZoomout.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biZoomout.ID = "biZoomOut";
            this.biZoomout.ImageIndex = 0;
            this.biZoomout.ImageList = this.imageListView;
            this.biZoomout.Text = "Zoom Out";
            this.biZoomout.Click += new System.EventHandler(this.biZoomout_Click);
            // 
            // pbiBuild
            // 
            this.pbiBuild.CategoryIndex = 4;
            this.pbiBuild.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiBuild.ID = "biBuildMenu";
            this.pbiBuild.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biCheckPage,
            this.biBuildProject,
            this.biRebuildProject});
            this.pbiBuild.SeparatorIndices.AddRange(new int[] {
            2});
            this.pbiBuild.Text = "Build";
            // 
            // biCheckPage
            // 
            this.biCheckPage.CategoryIndex = 4;
            this.biCheckPage.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCheckPage.Enabled = true;
            this.biCheckPage.ID = "biCheckCurrentPage";
            this.biCheckPage.ImageIndex = 1;
            this.biCheckPage.ImageList = this.imageListBuild;
            this.biCheckPage.Text = "Check Page";
            this.biCheckPage.Click += new System.EventHandler(this.biCheckPage_Click);
           
            // 
            // biBuildProject
            // 
            this.biBuildProject.CategoryIndex = 4;
            this.biBuildProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biBuildProject.Enabled = true;
            this.biBuildProject.ID = "biBuilldProject";
            this.biBuildProject.ImageIndex = 0;
            this.biBuildProject.ImageList = this.imageListBuild;
            this.biBuildProject.Text = "Builld Project";
            this.biBuildProject.Click += new System.EventHandler(this.biBuildProject_Click);
            // 
            // biRebuildProject
            // 
            this.biRebuildProject.CategoryIndex = 4;
            this.biRebuildProject.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biRebuildProject.Enabled = true;
            this.biRebuildProject.ID = "biRebuildProject";
            this.biRebuildProject.ImageIndex = 3;
            this.biRebuildProject.ImageList = this.imageListBuild;
            this.biRebuildProject.Text = "Rebuild Project";
            this.biRebuildProject.Click += new System.EventHandler(this.biRebuildProject_Click);
                       
            // 
            // pbiToolsMenu
            // 
            this.pbiToolsMenu.CategoryIndex = 8;
            this.pbiToolsMenu.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiToolsMenu.ID = "biToolsMenu";
            this.pbiToolsMenu.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biAppearance,
            this.biExportToExcel,
            this.biImportFromExcel});
            this.pbiToolsMenu.SeparatorIndices.AddRange(new int[] {
            2,
            5,
            8,
            9});
            this.pbiToolsMenu.Text = "Tools";
            
            // 
            // biAppearance
            // 
            this.biAppearance.CategoryIndex = 8;
            this.biAppearance.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biAppearance.ID = "biAppearance";
            this.biAppearance.Text = "Appearance";
            this.biAppearance.Visible = false;
            //
            //
            // biExportToExcel
            // 
            this.biExportToExcel.CategoryIndex = 8;
            this.biExportToExcel.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biExportToExcel.ID = "biExportToExel";
            this.biExportToExcel.Text = "Export To Excel";
            this.biExportToExcel.Click += new System.EventHandler(this.biExportToExcel_Click);
            // 
            // biImportFromExcel
            // 
            this.biImportFromExcel.CategoryIndex = 8;
            this.biImportFromExcel.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biImportFromExcel.ID = "biImportFromExcel";
            this.biImportFromExcel.Text = "Import From Excel";
            this.biImportFromExcel.Click += new System.EventHandler(this.biImportFromExcel_Click);
           
            
            
           
           
            
            // 
            // pbiWindow
            // 
            this.pbiWindow.CategoryIndex = 9;
            this.pbiWindow.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiWindow.ID = "biWindowMenu";
            this.pbiWindow.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biTabbedMDI,
            this.biWindowCascade,
            this.biWindowTileHorizental,
            this.biWindowTileVertical,
            this.biCloseAllWindows});
            this.pbiWindow.SeparatorIndices.AddRange(new int[] {
            2,
            4});
            this.pbiWindow.Text = "Window";
            // 
            // biTabbedMDI
            // 
            this.biTabbedMDI.CategoryIndex = 9;
            this.biTabbedMDI.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biTabbedMDI.ID = "biTabbedMDI";
            this.biTabbedMDI.Text = "Tabbed MDI";
            this.biTabbedMDI.Click += new System.EventHandler(this.biTabbedMDI_Click);
            // 
            // biWindowCascade
            // 
            this.biWindowCascade.CategoryIndex = 9;
            this.biWindowCascade.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biWindowCascade.ID = "biWindowCascade";
            this.biWindowCascade.Text = "Cascade";
            this.biWindowCascade.Click += new System.EventHandler(this.biWindowCascade_Click);
            // 
            // biWindowTileHorizental
            // 
            this.biWindowTileHorizental.CategoryIndex = 9;
            this.biWindowTileHorizental.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biWindowTileHorizental.ID = "biWindowTileHorizental";
            this.biWindowTileHorizental.Text = "Tile Horizental";
            this.biWindowTileHorizental.Click += new System.EventHandler(this.biWindowTileHorizental_Click);
            // 
            // biWindowTileVertical
            // 
            this.biWindowTileVertical.CategoryIndex = 9;
            this.biWindowTileVertical.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biWindowTileVertical.ID = "biWindowTileVertical";
            this.biWindowTileVertical.Text = "Tile Vertical";
            this.biWindowTileVertical.Click += new System.EventHandler(this.biWindowTileVertical_Click);
            // 
            // biCloseAllWindows
            // 
            this.biCloseAllWindows.CategoryIndex = 9;
            this.biCloseAllWindows.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biCloseAllWindows.ID = "biCloseAllWindow";
            this.biCloseAllWindows.Text = "Close All Windows";
            this.biCloseAllWindows.Click += new System.EventHandler(this.biCloseAllWindows_Click);
            // 
            // parentBarItem13
            // 
            this.parentBarItem13.CategoryIndex = 10;
            this.parentBarItem13.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.parentBarItem13.ID = "biHelpMenu";
            this.parentBarItem13.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biHelp,
            this.biHelpIndex,
            this.biHelpSearch,
            this.biAbout});
            this.parentBarItem13.SeparatorIndices.AddRange(new int[] {
            3});
            this.parentBarItem13.Text = "Help";
            // 
            // biHelp
            // 
            this.biHelp.CategoryIndex = 10;
            this.biHelp.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biHelp.ID = "biHelp";
            this.biHelp.ImageIndex = 0;
            this.biHelp.ImageList = this.imageListHelp;
            this.biHelp.Text = "Contents";
            this.biHelp.Click += new System.EventHandler(this.biHelp_Click);
            // 
            // imageListHelp
            // 
            this.imageListHelp.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListHelp.ImageStream")));
            this.imageListHelp.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListHelp.Images.SetKeyName(0, "Help.ico");
            // 
            // biHelpIndex
            // 
            this.biHelpIndex.CategoryIndex = 10;
            this.biHelpIndex.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biHelpIndex.ID = "biHelpIndex";
            this.biHelpIndex.Text = "Index";
            this.biHelpIndex.Click += new System.EventHandler(this.biHelpIndex_Click);
            // 
            // biHelpSearch
            // 
            this.biHelpSearch.CategoryIndex = 10;
            this.biHelpSearch.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biHelpSearch.ID = "biHelpSearch";
            this.biHelpSearch.Text = "Search";
            this.biHelpSearch.Click += new System.EventHandler(this.biHelpSearch_Click);
            // 
            // biAbout
            // 
            this.biAbout.CategoryIndex = 10;
            this.biAbout.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biAbout.ID = "biAbout";
            this.biAbout.Text = "About";
            this.biAbout.Click += new System.EventHandler(this.biAbout_Click);
            // 
            // barZoom
            // 
            this.barZoom.BarName = "tbZoom";
            this.barZoom.Caption = "Zoom";
            this.barZoom.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biZoomin,
            this.biZoomout});
            this.barZoom.Manager = this.mainFrameBarManager1;
            // 
            // barFile
            // 
            this.barFile.BarName = "File";
            this.barFile.Caption = "File";
            this.barFile.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biNewProject,
            this.biOpen,
            this.biSaveProject});
            this.barFile.Manager = this.mainFrameBarManager1;
            // 
            // barBuild
            // 
            this.barBuild.BarName = "Build";
            this.barBuild.Caption = "Build";
            this.barBuild.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biCheckPage,
            this.biBuildProject,
            this.biRebuildProject});
            this.barBuild.Manager = this.mainFrameBarManager1;
            // 
            // barEdit
            // 
            this.barEdit.BarName = "Edit";
            this.barEdit.Caption = "Edit";
            this.barEdit.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biCut,
            this.biCopy,
            this.biPaste,
            this.biDelete,
            this.biFind,
            this.biUndo,
            this.biRedo});
            this.barEdit.Manager = this.mainFrameBarManager1;
            // 
            // barViewToolboxes
            // 
            this.barViewToolboxes.BarName = "ViewToolBox";
            this.barViewToolboxes.Caption = "ViewToolBox";
            this.barViewToolboxes.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biViewToolbox,
            this.biViewPropertyGrid,
            this.biViewProjectExplorer,
            this.biViewOutput,
            this.biViewErrorlist});
            this.barViewToolboxes.Manager = this.mainFrameBarManager1;
            // 
            // barHelp
            // 
            this.barHelp.BarName = "Help";
            this.barHelp.Caption = "Help";
            this.barHelp.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biHelp});
            this.barHelp.Manager = this.mainFrameBarManager1;
           
            // 
            // tbSelect
            // 
            this.tbSelect.BarName = "Select";
            this.tbSelect.Caption = "Select";
            this.tbSelect.Items.AddRange(new Syncfusion.Windows.Forms.Tools.XPMenus.BarItem[] {
            this.biSelectPointer,
            this.biSelectArea});
            this.tbSelect.Manager = this.mainFrameBarManager1;
            
            // 
            // parentBarItem6
            // 
            this.parentBarItem6.CategoryIndex = 12;
            this.parentBarItem6.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.parentBarItem6.ID = "Check in to Server";
            this.parentBarItem6.Style = Syncfusion.Windows.Forms.VisualStyle.OfficeXP;
            this.parentBarItem6.Text = "Check in to Server";
            // 
            // pbiIOPinsView
            // 
            this.pbiIOPinsView.CategoryIndex = 2;
            this.pbiIOPinsView.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pbiIOPinsView.ID = "pbiIOPinsView";
            this.pbiIOPinsView.Text = "IOPinsView";
            // 
            // biIOPinsViewPinName
            // 
            this.biIOPinsViewPinName.CategoryIndex = 2;
            this.biIOPinsViewPinName.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.biIOPinsViewPinName.ID = "pbiIOPinsViewPinName";
            this.biIOPinsViewPinName.Text = "Pin Name";
            // 
            // pibIOPinsViewChannelTag
            // 
            this.pibIOPinsViewChannelTag.CategoryIndex = 2;
            this.pibIOPinsViewChannelTag.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.pibIOPinsViewChannelTag.ID = "pibIOPinsViewChannelTag";
            this.pibIOPinsViewChannelTag.Text = "Channel Tag";
            
           
            // 
            // barItem41
            // 
            this.barItem41.CategoryIndex = 5;
            this.barItem41.CustomTextFont = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.barItem41.ID = "biSelectServer";
            this.barItem41.Text = "Select Server";
            // 
            // tabbedMDIManager
            // 
            this.tabbedMDIManager.AttachedTo = this;
            this.tabbedMDIManager.ImageSize = new System.Drawing.Size(16, 16);
            this.tabbedMDIManager.NeedUpdateHostedForm = false;
            this.tabbedMDIManager.TabStyle = typeof(Syncfusion.Windows.Forms.Tools.TabRendererDockingWhidbeyBeta);
            this.tabbedMDIManager.ThemesEnabled = true;
            this.tabbedMDIManager.BeforeDropDownPopup += new Syncfusion.Windows.Forms.Tools.DropDownPopupEventHandler(this.tabbedMDIManager_BeforeDropDownPopup);
            this.tabbedMDIManager.TabControlAdded += new Syncfusion.Windows.Forms.Tools.TabbedMDITabControlEventHandler(this.tabbedMDIManager_TabControlAdded);
            // Native WinForms status strip and progress indicator
            this.statusBarAdv1 = new System.Windows.Forms.StatusStrip();
            this.statusBarAdvPanel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusBarAdvPanel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusBarAdvPanel3 = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusBarAdvPanel4 = new System.Windows.Forms.ToolStripStatusLabel();
            this.progressBarAdv1 = new System.Windows.Forms.ToolStripProgressBar();
            this.statusBarAdv1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusBarAdv1.Name = "statusBarAdv1";
            this.statusBarAdv1.SizingGrip = true;
            this.statusBarAdv1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.statusBarAdvPanel1,
                this.statusBarAdvPanel2,
                this.statusBarAdvPanel3,
                this.statusBarAdvPanel4,
                this.progressBarAdv1});
            this.statusBarAdvPanel1.Name = "statusBarAdvPanel1";
            this.statusBarAdvPanel1.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusBarAdvPanel1.Text = String.Empty;
            this.statusBarAdvPanel2.Name = "statusBarAdvPanel2";
            this.statusBarAdvPanel2.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusBarAdvPanel2.Text = String.Empty;
            this.statusBarAdvPanel3.Name = "statusBarAdvPanel3";
            this.statusBarAdvPanel3.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusBarAdvPanel3.Text = String.Empty;
            this.statusBarAdvPanel4.Name = "statusBarAdvPanel4";
            this.statusBarAdvPanel4.Spring = true;
            this.statusBarAdvPanel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusBarAdvPanel4.Text = String.Empty;
            this.progressBarAdv1.Name = "progressBarAdv1";
            this.progressBarAdv1.Size = new System.Drawing.Size(210, 16);
            this.progressBarAdv1.Minimum = 0;
            this.progressBarAdv1.Maximum = 100;
            this.progressBarAdv1.Value = 0;
            this.progressBarAdv1.Visible = false;

            // 
            // MainFormNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1020, 549);
            this.Controls.Add(this.statusBarAdv1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.Name = "MainFormNew";
            this.Text = "DXS PCE";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainFormNew_FormClosing);
            this.Load += new System.EventHandler(this.newMainForm_Load);
            this.MdiChildActivate += new System.EventHandler(this.MainFormNew_MdiChildActivate);
            ((System.ComponentModel.ISupportInitialize)(this.mainPageDockingManager)).EndInit();
            this.pnlSearchResult.ResumeLayout(false);
            this.searchResultControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainFrameBarManager1)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.ImageList imageListFile;
        private System.Windows.Forms.ImageList imageListBuild;
        private System.Windows.Forms.ImageList imageListEdit;
        private System.Windows.Forms.ImageList imageListView;
        private System.Windows.Forms.ImageList imageListViewToolbars;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.HelpProvider mainHelpProvider;
        private Syncfusion.Windows.Forms.Tools.XPMenus.MainFrameBarManager mainFrameBarManager1;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar bar1;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biNewProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiFile;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem biOpen;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biOpenLocalProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCloseCurrentPage;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCloseProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCancelLoadProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSaveProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSaveAs;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biPrint;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biFileExit;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiEditMenu;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCut;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biUndo;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biRedo;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCopy;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biPaste;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biDelete;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biFind;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biFindNext;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biReplace;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiSelectTools;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSelectArea;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSelectPointer;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSelectAll;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biSelect;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiViewMenu;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiWindowMenu;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewToolbox;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewPropertyGrid;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewVariableBrowser;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewProjectExplorer;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewOutput;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewErrorlist;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biZoomin;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biZoomout;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biResetLayout;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiBuild;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCheckPage;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biRebuildProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biBuildProject;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiWindow;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biWindowCascade;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biWindowTileHorizental;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biWindowTileVertical;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiToolsMenu;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem parentBarItem13;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biAbout;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biCloseAllWindows;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barZoom;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barFile;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barBuild;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barEdit;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barViewToolboxes;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar barHelp;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biHelp;
        private System.Windows.Forms.ImageList imageListHelp;
        private Syncfusion.Windows.Forms.Tools.TabbedMDIManager tabbedMDIManager;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biAppearance;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biExportToExcel;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biImportFromExcel;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem barItem41;
        private Syncfusion.Windows.Forms.Tools.XPMenus.Bar tbSelect;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem pbiIOPinsView;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biIOPinsViewPinName;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem pibIOPinsViewChannelTag;
        private Syncfusion.Windows.Forms.Tools.DockingManager mainPageDockingManager;
        private PCEToolbox pceToolbox1;
        private PCEPropertyGrid pcePropertyGrid1;
        private DXS.PCE.VariableBrowser.VariableBrowser variableBrowser1;
        private ErrorlistView errorlistView1;
        private Output.OutputView _outputView;
        //private System.Windows.Forms.RichTextBox textOutput;
        private System.Windows.Forms.Panel pnlSearchResult;
        private DXS.PCE.ProjectExplorer.Searcher.SearchResultControl searchResultControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private DXS.PCE.ProjectExplorer.ProjectExplorer projectExplorer1;
        private System.Windows.Forms.StatusStrip statusBarAdv1;
        private System.Windows.Forms.ToolStripProgressBar progressBarAdv1;
        private System.Windows.Forms.ToolStripStatusLabel statusBarAdvPanel1;
        private System.Windows.Forms.ToolStripStatusLabel statusBarAdvPanel2;
        private System.Windows.Forms.ToolStripStatusLabel statusBarAdvPanel3;
        private System.Windows.Forms.ToolStripStatusLabel statusBarAdvPanel4;
        private DXS.PCE.Debugging.DebuggingFbdInstanceWindow debuggingFbdInstanceWindow1;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biHelpSearch;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biHelpIndex;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biViewSearchResults;
        private Syncfusion.Windows.Forms.Tools.XPMenus.ParentBarItem parentBarItem6;


        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biTabbedMDI;
        private DXS.PCE.Main.Overview.OverviewUI overviewUI1;
        private Syncfusion.Windows.Forms.Tools.XPMenus.BarItem biVewOverview;
    }
}
