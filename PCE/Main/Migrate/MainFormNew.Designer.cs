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
            this.imageListHelp = new System.Windows.Forms.ImageList(this.components);
            this.tabbedMDIManager = new Syncfusion.Windows.Forms.Tools.TabbedMDIManager(this.components);
            this.pnlSearchResult.SuspendLayout();
            this.searchResultControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mainFrameBarManager1)).BeginInit();
            this.SuspendLayout();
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
            this.pceToolbox1.Location = new System.Drawing.Point(1, 19);
            this.pceToolbox1.Name = "pceToolbox1";
            this.pceToolbox1.Size = new System.Drawing.Size(223, 119);
            this.pceToolbox1.TabIndex = 5;
            // 
            // pcePropertyGrid1
            // 
            this.pcePropertyGrid1.Location = new System.Drawing.Point(1, 19);
            this.pcePropertyGrid1.Name = "pcePropertyGrid1";
            this.pcePropertyGrid1.ReadOnly = false;
            this.pcePropertyGrid1.Size = new System.Drawing.Size(144, 125);
            this.pcePropertyGrid1.TabIndex = 7;
            // 
            // variableBrowser1
            // 
            this.variableBrowser1.Location = new System.Drawing.Point(1, 19);
            this.variableBrowser1.Name = "variableBrowser1";
            this.variableBrowser1.Size = new System.Drawing.Size(144, 89);
            this.variableBrowser1.TabIndex = 9;
            this.variableBrowser1.VariableManager = null;
            // 
            // errorlistView1
            // 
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
            this._outputView.Location = new System.Drawing.Point(1, 19);
            this._outputView.Name = "_outputView";
            this._outputView.Size = new System.Drawing.Size(794, 75);
            this._outputView.TabIndex = 11;
            // 
            // projectExplorer1
            // 
            this.projectExplorer1.Location = new System.Drawing.Point(1, 19);
            this.projectExplorer1.Name = "projectExplorer1";
            this.projectExplorer1.Size = new System.Drawing.Size(223, 52);
            this.projectExplorer1.TabIndex = 16;
            // 
            // debuggingFbdInstanceWindow1
            // 
            this.debuggingFbdInstanceWindow1.Location = new System.Drawing.Point(1, 200);
            this.debuggingFbdInstanceWindow1.Name = "debuggingFbdInstanceWindow1";
            this.debuggingFbdInstanceWindow1.Size = new System.Drawing.Size(1018, 195);
            this.debuggingFbdInstanceWindow1.TabIndex = 18;
            this.debuggingFbdInstanceWindow1.Visible = false;
           
            
            // 
            // pnlSearchResult
            // 
            this.pnlSearchResult.Controls.Add(this.searchResultControl1);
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
            this.mainFrameBarManager1.BarPositionInfo = ((System.IO.MemoryStream)(resources.GetObject("mainFrameBarManager1.BarPositionInfo")));
            this.mainFrameBarManager1.Form = this;

            // 
            // pbiFile
            // 
            // 
            // biNewProject
            // 
            // 
            // biOpen
            // 
            // 
            // biOpenLocalProject
            // 
            // 
            // biCloseCurrentPage
            // 
            // 
            // biCloseProject
            // 
            // 
            // biCancelLoadProject
            // 
            // 
            // biSaveProject
            // 
            // 
            // biSaveAs
            // 
            // 
            // biPrint
            // 
            // 
            // biFileExit
            // 
            // 
            // pbiEditMenu
            // 
            // 
            // biUndo
            // 
            // 
            // biRedo
            // 
            // 
            // biCut
            // 
            // 
            // biCopy
            // 
            // 
            // biPaste
            // 
            // 
            // biDelete
            // 
            // 
            // biFind
            // 
            // 
            // biFindNext
            // 
            // 
            // biReplace
            // 
            // 
            // pbiSelectTools
            // 
            // 
            // biSelect
            // 
            // 
            // biSelectArea
            // 
            // 
            // biSelectPointer
            // 
            // 
            // biSelectAll
            // 
            // 
            // pbiViewMenu
            // 
            // 
            // pbiWindowMenu
            // 
            // 
            // biViewProjectExplorer
            // 
            // 
            // biViewToolbox
            // 
            // 
            // biViewPropertyGrid
            // 
            // 
            // biViewVariableBrowser
            // 
            // 
            // biViewErrorlist
            // 
            // 
            // biViewOutput
            // 
            // 
            // biViewSearchResults
            // 
            // 
            // biVewOverview
            // 
            // 
            // biResetLayout
            // 
            // 
            // biZoomin
            // 
            // 
            // biZoomout
            // 
            // 
            // pbiBuild
            // 
            // 
            // biCheckPage
            // 
            // 
            // biBuildProject
            // 
            // 
            // biRebuildProject
            // 
            // 
            // pbiToolsMenu
            // 
            // 
            // biAppearance
            // 
            //
            //
            // biExportToExcel
            // 
            // 
            // biImportFromExcel
            // 
            // 
            // pbiWindow
            // 
            // 
            // biTabbedMDI
            // 
            // 
            // biWindowCascade
            // 
            // 
            // biWindowTileHorizental
            // 
            // 
            // biWindowTileVertical
            // 
            // 
            // biCloseAllWindows
            // 
            // 
            // parentBarItem13
            // 
            // 
            // biHelp
            // 
            // 
            // imageListHelp
            // 
            this.imageListHelp.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListHelp.ImageStream")));
            this.imageListHelp.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListHelp.Images.SetKeyName(0, "Help.ico");
            // 
            // biHelpIndex
            // 
            // 
            // biHelpSearch
            // 
            // 
            // biAbout
            // 
            // 
            // parentBarItem6
            // 
            // 
            // pbiIOPinsView
            // 
            // 
            // biIOPinsViewPinName
            // 
            // 
            // pibIOPinsViewChannelTag
            // 
            // 
            // barItem41
            // 
            // 
            // tabbedMDIManager
            // 
            this.tabbedMDIManager.AttachedTo = this;
            this.tabbedMDIManager.ImageSize = new System.Drawing.Size(16, 16);
            this.tabbedMDIManager.NeedUpdateHostedForm = false;
            this.tabbedMDIManager.TabStyle = typeof(Syncfusion.Windows.Forms.Tools.TabRendererDockingWhidbeyBeta);
            this.tabbedMDIManager.ThemesEnabled = true;
            this.tabbedMDIManager.BeforeDropDownPopup += new Syncfusion.Windows.Forms.Tools.DropDownPopupEventHandler(this.tabbedMDIManager_BeforeDropDownPopup);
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
            this.pnlSearchResult.ResumeLayout(false);
            this.searchResultControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mainFrameBarManager1)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion

        private IMdiDocumentHostAdapter CreateMdiDocumentHostAdapter()
        {
            return new LegacySyncfusionMdiAdapter(
                this,
                tabbedMDIManager,
                mainFrameBarManager1,
                pbiIOPinsView,
                () => MainManager.CurrentTheme);
        }

        private System.Windows.Forms.ImageList imageListFile;
        private System.Windows.Forms.ImageList imageListBuild;
        private System.Windows.Forms.ImageList imageListEdit;
        private System.Windows.Forms.ImageList imageListView;
        private System.Windows.Forms.ImageList imageListViewToolbars;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.HelpProvider mainHelpProvider;
        private Syncfusion.Windows.Forms.Tools.XPMenus.MainFrameBarManager mainFrameBarManager1;
        private System.Windows.Forms.ImageList imageListHelp;
        private Syncfusion.Windows.Forms.Tools.TabbedMDIManager tabbedMDIManager;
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
        private DXS.PCE.Main.Overview.OverviewUI overviewUI1;
    }
}
