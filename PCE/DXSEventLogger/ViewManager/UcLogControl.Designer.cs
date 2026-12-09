namespace DXS.EventLogger.ViewManager
{
    partial class UcLogControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UcLogControl));
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Event Logger");
            this.btnRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.btnClear = new System.Windows.Forms.ToolStripMenuItem();
            this.btnAddCategory = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnExportToText = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExport = new System.Windows.Forms.ToolStripMenuItem();
            this.btnImport = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnProperties = new System.Windows.Forms.ToolStripMenuItem();
            this.btnHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteCategoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPrevious = new System.Windows.Forms.ToolStripMenuItem();
            this.txtPageIndex = new System.Windows.Forms.ToolStripTextBox();
            this.btnNext = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.btnInfos = new System.Windows.Forms.ToolStripButton();
            this.btnWarning = new System.Windows.Forms.ToolStripButton();
            this.btnErrors = new System.Windows.Forms.ToolStripButton();
            this.treeContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.refreshToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clearToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.improtToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.propertiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToTextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cmniShowDlSummury = new System.Windows.Forms.ToolStripMenuItem();
            this.gridContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyMessageMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyLogMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.expandGroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.collapseGroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exportToExcelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imgLogTypes = new System.Windows.Forms.ImageList(this.components);
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.treeCatgoryList = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.gridEX1 = new Janus.Windows.GridEX.GridEX();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.lblTotalPageCount = new System.Windows.Forms.ToolStripLabel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
            this.gridEXExporter1 = new Janus.Windows.GridEX.Export.GridEXExporter(this.components);
            this.txtContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnCopy = new System.Windows.Forms.ToolStripMenuItem();
            this.treeContextMenuStrip.SuspendLayout();
            this.gridContextMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.Panel1.SuspendLayout();
            this.splitContainer5.Panel2.SuspendLayout();
            this.splitContainer5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).BeginInit();
            this.toolStrip1.SuspendLayout();
            this.txtContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRefresh
            // 
            this.btnRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnRefresh.Image = ((System.Drawing.Image)(resources.GetObject("btnRefresh.Image")));
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(28, 25);
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.ToolTipText = "Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnClear
            // 
            this.btnClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnClear.Image = ((System.Drawing.Image)(resources.GetObject("btnClear.Image")));
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(28, 25);
            this.btnClear.Text = "Clear";
            this.btnClear.ToolTipText = "Clear";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnAddCategory.Image = ((System.Drawing.Image)(resources.GetObject("btnAddCategory.Image")));
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(28, 25);
            this.btnAddCategory.Text = "Add Category";
            this.btnAddCategory.ToolTipText = "Add Category";
            this.btnAddCategory.Visible = false;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // btnExportToText
            // 
            this.btnExportToText.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnExportToText.Image = ((System.Drawing.Image)(resources.GetObject("btnExportToText.Image")));
            this.btnExportToText.Name = "btnExportToText";
            this.btnExportToText.Size = new System.Drawing.Size(28, 25);
            this.btnExportToText.Text = "Export To Text";
            this.btnExportToText.ToolTipText = "Export To Text";
            this.btnExportToText.Click += new System.EventHandler(this.btnExportToText_Click);
            // 
            // btnExport
            // 
            this.btnExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnExport.Image = ((System.Drawing.Image)(resources.GetObject("btnExport.Image")));
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(28, 25);
            this.btnExport.Text = "Export";
            this.btnExport.ToolTipText = "Export";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImport
            // 
            this.btnImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnImport.Image = ((System.Drawing.Image)(resources.GetObject("btnImport.Image")));
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(28, 25);
            this.btnImport.Text = "Import";
            this.btnImport.ToolTipText = "Import";
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // btnProperties
            // 
            this.btnProperties.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnProperties.Image = ((System.Drawing.Image)(resources.GetObject("btnProperties.Image")));
            this.btnProperties.Name = "btnProperties";
            this.btnProperties.Size = new System.Drawing.Size(28, 25);
            this.btnProperties.Text = "Properties";
            this.btnProperties.ToolTipText = "Properties";
            this.btnProperties.Click += new System.EventHandler(this.btnProperties_Click);
            // 
            // btnHelp
            // 
            this.btnHelp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnHelp.Image = ((System.Drawing.Image)(resources.GetObject("btnHelp.Image")));
            this.btnHelp.Name = "btnHelp";
            this.btnHelp.Size = new System.Drawing.Size(28, 25);
            this.btnHelp.Text = "Help";
            this.btnHelp.ToolTipText = "Help";
            this.btnHelp.Click += new System.EventHandler(this.btnHelp_Click);
            // 
            // deleteCategoryToolStripMenuItem
            // 
            this.deleteCategoryToolStripMenuItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.deleteCategoryToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("deleteCategoryToolStripMenuItem.Image")));
            this.deleteCategoryToolStripMenuItem.Name = "deleteCategoryToolStripMenuItem";
            this.deleteCategoryToolStripMenuItem.Size = new System.Drawing.Size(28, 25);
            this.deleteCategoryToolStripMenuItem.Text = "Delete Category";
            this.deleteCategoryToolStripMenuItem.ToolTipText = "Delete Category";
            this.deleteCategoryToolStripMenuItem.Click += new System.EventHandler(this.deleteCategoryToolStripMenuItem_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
            // 
            // btnPrevious
            // 
            this.btnPrevious.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnPrevious.Image = global::DXS.EventLogger.Properties.Resources.Back;
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(28, 25);
            this.btnPrevious.Text = "Previous";
            this.btnPrevious.ToolTipText = "Previous Grid Page";
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // txtPageIndex
            // 
            this.txtPageIndex.Name = "txtPageIndex";
            this.txtPageIndex.Size = new System.Drawing.Size(30, 25);
            this.txtPageIndex.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPageIndex.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtPageIndex_KeyUp);
            // 
            // btnNext
            // 
            this.btnNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnNext.Image = global::DXS.EventLogger.Properties.Resources.Forward;
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(28, 25);
            this.btnNext.Text = "Next";
            this.btnNext.ToolTipText = "Next Grid Page";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
            // 
            // btnInfos
            // 
            this.btnInfos.Checked = true;
            this.btnInfos.CheckOnClick = true;
            this.btnInfos.CheckState = System.Windows.Forms.CheckState.Checked;
            this.btnInfos.Image = ((System.Drawing.Image)(resources.GetObject("btnInfos.Image")));
            this.btnInfos.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnInfos.Name = "btnInfos";
            this.btnInfos.Size = new System.Drawing.Size(48, 22);
            this.btnInfos.Text = "Info";
            this.btnInfos.Click += new System.EventHandler(this.btnInfos_Click);
            // 
            // btnWarning
            // 
            this.btnWarning.Checked = true;
            this.btnWarning.CheckOnClick = true;
            this.btnWarning.CheckState = System.Windows.Forms.CheckState.Checked;
            this.btnWarning.Image = ((System.Drawing.Image)(resources.GetObject("btnWarning.Image")));
            this.btnWarning.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnWarning.Name = "btnWarning";
            this.btnWarning.Size = new System.Drawing.Size(72, 22);
            this.btnWarning.Text = "Warning";
            this.btnWarning.Click += new System.EventHandler(this.btnWarning_Click);
            // 
            // btnErrors
            // 
            this.btnErrors.Checked = true;
            this.btnErrors.CheckOnClick = true;
            this.btnErrors.CheckState = System.Windows.Forms.CheckState.Checked;
            this.btnErrors.Image = ((System.Drawing.Image)(resources.GetObject("btnErrors.Image")));
            this.btnErrors.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnErrors.Name = "btnErrors";
            this.btnErrors.Size = new System.Drawing.Size(57, 20);
            this.btnErrors.Text = "Errors";
            this.btnErrors.Click += new System.EventHandler(this.btnErrors_Click);
            // 
            // treeContextMenuStrip
            // 
            this.treeContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.refreshToolStripMenuItem,
            this.clearToolStripMenuItem,
            this.exportToolStripMenuItem,
            this.improtToolStripMenuItem,
            this.propertiesToolStripMenuItem,
            this.exportToTextToolStripMenuItem,
            this.cmniShowDlSummury});
            this.treeContextMenuStrip.Name = "treeContextMenuStrip";
            this.treeContextMenuStrip.Size = new System.Drawing.Size(216, 158);
            // 
            // refreshToolStripMenuItem
            // 
            this.refreshToolStripMenuItem.Name = "refreshToolStripMenuItem";
            this.refreshToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.refreshToolStripMenuItem.Text = "Refresh";
            this.refreshToolStripMenuItem.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // clearToolStripMenuItem
            // 
            this.clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            this.clearToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.clearToolStripMenuItem.Text = "Clear";
            this.clearToolStripMenuItem.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // exportToolStripMenuItem
            // 
            this.exportToolStripMenuItem.Name = "exportToolStripMenuItem";
            this.exportToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.exportToolStripMenuItem.Text = "Export";
            this.exportToolStripMenuItem.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // improtToolStripMenuItem
            // 
            this.improtToolStripMenuItem.Name = "improtToolStripMenuItem";
            this.improtToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.improtToolStripMenuItem.Text = "Improt";
            this.improtToolStripMenuItem.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // propertiesToolStripMenuItem
            // 
            this.propertiesToolStripMenuItem.Name = "propertiesToolStripMenuItem";
            this.propertiesToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.propertiesToolStripMenuItem.Text = "Properties";
            this.propertiesToolStripMenuItem.Click += new System.EventHandler(this.btnProperties_Click);
            // 
            // exportToTextToolStripMenuItem
            // 
            this.exportToTextToolStripMenuItem.Name = "exportToTextToolStripMenuItem";
            this.exportToTextToolStripMenuItem.Size = new System.Drawing.Size(215, 22);
            this.exportToTextToolStripMenuItem.Text = "Export to Text";
            this.exportToTextToolStripMenuItem.Click += new System.EventHandler(this.exportToTextToolStripMenuItem_Click);
            // 
            // cmniShowDlSummury
            // 
            this.cmniShowDlSummury.Name = "cmniShowDlSummury";
            this.cmniShowDlSummury.Size = new System.Drawing.Size(215, 22);
            this.cmniShowDlSummury.Text = "Show Download Summury";
            this.cmniShowDlSummury.Click += new System.EventHandler(this.cmniShowDlSummury_Click);
            // 
            // gridContextMenuStrip
            // 
            this.gridContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyMessageMenuItem,
            this.copyLogMenuItem,
            this.expandGroupsToolStripMenuItem,
            this.collapseGroupsToolStripMenuItem,
            this.exportToExcelToolStripMenuItem});
            this.gridContextMenuStrip.Name = "gridContextMenuStrip";
            this.gridContextMenuStrip.Size = new System.Drawing.Size(221, 114);
            // 
            // copyMessageMenuItem
            // 
            this.copyMessageMenuItem.Name = "copyMessageMenuItem";
            this.copyMessageMenuItem.Size = new System.Drawing.Size(220, 22);
            this.copyMessageMenuItem.Text = "Copy Message to Clipboard";
            this.copyMessageMenuItem.Click += new System.EventHandler(this.copyMessage_Click);
            // 
            // copyLogMenuItem
            // 
            this.copyLogMenuItem.Name = "copyLogMenuItem";
            this.copyLogMenuItem.Size = new System.Drawing.Size(220, 22);
            this.copyLogMenuItem.Text = "Copy Log to Clipboard";
            this.copyLogMenuItem.Click += new System.EventHandler(this.copyLogMenuItem_Click);
            // 
            // expandGroupsToolStripMenuItem
            // 
            this.expandGroupsToolStripMenuItem.Name = "expandGroupsToolStripMenuItem";
            this.expandGroupsToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.expandGroupsToolStripMenuItem.Text = "Expand Groups";
            this.expandGroupsToolStripMenuItem.Click += new System.EventHandler(this.expandGroupsToolStripMenuItem_Click);
            // 
            // collapseGroupsToolStripMenuItem
            // 
            this.collapseGroupsToolStripMenuItem.Name = "collapseGroupsToolStripMenuItem";
            this.collapseGroupsToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.collapseGroupsToolStripMenuItem.Text = "Collapse Groups";
            this.collapseGroupsToolStripMenuItem.Click += new System.EventHandler(this.collapseGroupsToolStripMenuItem_Click);
            // 
            // exportToExcelToolStripMenuItem
            // 
            this.exportToExcelToolStripMenuItem.Name = "exportToExcelToolStripMenuItem";
            this.exportToExcelToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.exportToExcelToolStripMenuItem.Text = "Export To Excel";
            this.exportToExcelToolStripMenuItem.Click += new System.EventHandler(this.exportToExcelToolStripMenuItem_Click);
            // 
            // imgLogTypes
            // 
            this.imgLogTypes.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgLogTypes.ImageStream")));
            this.imgLogTypes.TransparentColor = System.Drawing.Color.Transparent;
            this.imgLogTypes.Images.SetKeyName(0, "Success.ico");
            this.imgLogTypes.Images.SetKeyName(1, "Error.ico");
            this.imgLogTypes.Images.SetKeyName(2, "Info.ico");
            this.imgLogTypes.Images.SetKeyName(3, "Warning.ico");
            this.imgLogTypes.Images.SetKeyName(4, "error32.ico");
            this.imgLogTypes.Images.SetKeyName(5, "warning32.ico");
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer5);
            this.splitContainer2.Panel1.Controls.Add(this.toolStrip1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.txtMessage);
            this.splitContainer2.Size = new System.Drawing.Size(579, 371);
            this.splitContainer2.SplitterDistance = 259;
            this.splitContainer2.TabIndex = 2;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(0, 25);
            this.splitContainer5.Name = "splitContainer5";
            // 
            // splitContainer5.Panel1
            // 
            this.splitContainer5.Panel1.Controls.Add(this.treeCatgoryList);
            // 
            // splitContainer5.Panel2
            // 
            this.splitContainer5.Panel2.Controls.Add(this.gridEX1);
            this.splitContainer5.Size = new System.Drawing.Size(579, 234);
            this.splitContainer5.SplitterDistance = 193;
            this.splitContainer5.TabIndex = 11;
            // 
            // treeCatgoryList
            // 
            this.treeCatgoryList.ContextMenuStrip = this.treeContextMenuStrip;
            this.treeCatgoryList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeCatgoryList.ImageKey = "folder.ico";
            this.treeCatgoryList.ImageList = this.imageList1;
            this.treeCatgoryList.Location = new System.Drawing.Point(0, 0);
            this.treeCatgoryList.Name = "treeCatgoryList";
            treeNode1.Name = "EventLogger";
            treeNode1.Text = "Event Logger";
            this.treeCatgoryList.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.treeCatgoryList.SelectedImageIndex = 0;
            this.treeCatgoryList.Size = new System.Drawing.Size(193, 234);
            this.treeCatgoryList.TabIndex = 4;
            this.treeCatgoryList.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView1_AfterSelect);
            this.treeCatgoryList.MouseClick += new System.Windows.Forms.MouseEventHandler(this.treeCatgoryList_MouseClick);
            this.treeCatgoryList.MouseDown += new System.Windows.Forms.MouseEventHandler(this.treeCatgoryList_MouseDown);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "Errorlog.ico");
            this.imageList1.Images.SetKeyName(1, "imported.ico");
            this.imageList1.Images.SetKeyName(2, "folder.ico");
            this.imageList1.Images.SetKeyName(3, "archive.ico");
            // 
            // gridEX1
            // 
            this.gridEX1.AllowEdit = Janus.Windows.GridEX.InheritableBoolean.False;
            this.gridEX1.ContextMenuStrip = this.gridContextMenuStrip;
            this.gridEX1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEX1.FilterMode = Janus.Windows.GridEX.FilterMode.Automatic;
            this.gridEX1.FilterRowButtonStyle = Janus.Windows.GridEX.FilterRowButtonStyle.ConditionOperatorDropDown;
            this.gridEX1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.gridEX1.ImageList = this.imgLogTypes;
            this.gridEX1.Location = new System.Drawing.Point(0, 0);
            this.gridEX1.Name = "gridEX1";
            this.gridEX1.Size = new System.Drawing.Size(382, 234);
            this.gridEX1.TabIndex = 3;
            this.gridEX1.FormattingRow += new Janus.Windows.GridEX.RowLoadEventHandler(this.gridEX1_FormattingRow);
            this.gridEX1.GroupsChanged += new Janus.Windows.GridEX.GroupsChangedEventHandler(this.gridEX1_GroupsChanged);
            this.gridEX1.SelectionChanged += new System.EventHandler(this.gridEX1_SelectionChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnRefresh,
            this.btnClear,
            this.btnAddCategory,
            this.toolStripSeparator1,
            this.btnExportToText,
            this.btnExport,
            this.btnImport,
            this.toolStripSeparator2,
            this.btnProperties,
            this.btnHelp,
            this.deleteCategoryToolStripMenuItem,
            this.toolStripSeparator3,
            this.btnPrevious,
            this.toolStripLabel1,
            this.txtPageIndex,
            this.lblTotalPageCount,
            this.btnNext,
            this.toolStripSeparator4,
            this.btnInfos,
            this.btnWarning,
            this.btnErrors});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(579, 25);
            this.toolStrip1.TabIndex = 10;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(33, 22);
            this.toolStripLabel1.Text = "Page";
            // 
            // lblTotalPageCount
            // 
            this.lblTotalPageCount.Name = "lblTotalPageCount";
            this.lblTotalPageCount.Size = new System.Drawing.Size(27, 22);
            this.lblTotalPageCount.Text = "of 0";
            // 
            // txtMessage
            // 
            this.txtMessage.BackColor = System.Drawing.Color.White;
            this.txtMessage.ContextMenuStrip = this.txtContextMenuStrip;
            this.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMessage.Location = new System.Drawing.Point(0, 0);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.ReadOnly = true;
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.Size = new System.Drawing.Size(579, 108);
            this.txtMessage.TabIndex = 5;
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMessage_KeyDown);
            // 
            // toolStripTextBox1
            // 
            this.toolStripTextBox1.Name = "toolStripTextBox1";
            this.toolStripTextBox1.Size = new System.Drawing.Size(100, 23);
            // 
            // gridEXExporter1
            // 
            this.gridEXExporter1.GridEX = this.gridEX1;
            // 
            // txtContextMenuStrip
            // 
            this.txtContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnCopy});
            this.txtContextMenuStrip.Name = "treeContextMenuStrip";
            this.txtContextMenuStrip.Size = new System.Drawing.Size(103, 26);
            // 
            // btnCopy
            // 
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Size = new System.Drawing.Size(102, 22);
            this.btnCopy.Text = "Copy";
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // UcLogControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer2);
            this.Name = "UcLogControl";
            this.Size = new System.Drawing.Size(579, 371);
            this.treeContextMenuStrip.ResumeLayout(false);
            this.gridContextMenuStrip.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer5.Panel1.ResumeLayout(false);
            this.splitContainer5.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).EndInit();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.txtContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.ImageList imgLogTypes;
        private System.Windows.Forms.ContextMenuStrip gridContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem copyMessageMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyLogMenuItem;
        private System.Windows.Forms.ContextMenuStrip treeContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem refreshToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clearToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem improtToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem propertiesToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer5;
        private System.Windows.Forms.TreeView treeCatgoryList;
        private Janus.Windows.GridEX.GridEX gridEX1;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripMenuItem expandGroupsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem collapseGroupsToolStripMenuItem;
        private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
        private System.Windows.Forms.ToolStripMenuItem exportToExcelToolStripMenuItem;
        private Janus.Windows.GridEX.Export.GridEXExporter gridEXExporter1;
        private System.Windows.Forms.ToolStripMenuItem exportToTextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cmniShowDlSummury;
        private System.Windows.Forms.ToolStripMenuItem btnRefresh;
        private System.Windows.Forms.ToolStripMenuItem btnClear;
        private System.Windows.Forms.ToolStripMenuItem btnAddCategory;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem btnExportToText;
        private System.Windows.Forms.ToolStripMenuItem btnExport;
        private System.Windows.Forms.ToolStripMenuItem btnImport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem btnProperties;
        private System.Windows.Forms.ToolStripMenuItem btnHelp;
        private System.Windows.Forms.ToolStripMenuItem deleteCategoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem btnPrevious;
        private System.Windows.Forms.ToolStripTextBox txtPageIndex;
        private System.Windows.Forms.ToolStripMenuItem btnNext;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton btnInfos;
        private System.Windows.Forms.ToolStripButton btnWarning;
        private System.Windows.Forms.ToolStripButton btnErrors;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel lblTotalPageCount;
        private System.Windows.Forms.ContextMenuStrip txtContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem btnCopy;
    }
}