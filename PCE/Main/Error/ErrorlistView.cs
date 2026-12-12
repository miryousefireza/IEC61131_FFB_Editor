using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Error;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Summary description for Errorlist.
    /// </summary>
    public class ErrorlistView : UserControl
    {
        private IContainer components;
        public System.Windows.Forms.ToolStrip errorlistToolBar;
        private System.Windows.Forms.ToolStripButton errorsBarItem;

        private int _maxErrorsShow = 5000;

        private readonly List<ErrorListViewItem > _items = new List<ErrorListViewItem>();

        public List<ErrorListViewItem> Items { get { return _items; } }

        public List<ErrorListViewItem> InvisibleErrors
        {
            get { return invisibleErrors; }
        }
        public bool ShowError { get; set; }

        public bool ShowWarnings { get; set; }

        public bool ShowMessages { get; set; }

        private readonly List<ErrorListViewItem> invisibleErrors;
        private ImageList imageList1;
        private System.Windows.Forms.ToolStripButton messagesBarItem;
        private Panel panelErrorList;
        
        
        private DataGridView lstErrors;
        internal ImageList imgLogTypes;
        private ContextMenuStrip gridContextMenuStrip;
        private ToolStripMenuItem expandGroupsToolStripMenuItem;
        private ToolStripMenuItem collapseGroupsToolStripMenuItem;
        private ToolStripMenuItem CopyRowToClipboard;
        private ToolStripMenuItem CopyDescriptionToClipboard;
        private System.Windows.Forms.ToolStripButton warningsBarItem;
   
        public ErrorlistView()
        {
            // This call is required by the Windows.Forms Form Designer.
            ShowError = true;
            InitializeComponent();
            invisibleErrors = new List<ErrorListViewItem>();
            // TODO: Add any initialization after the InitForm call
        }

        public ErrorManager ErrorManager { get; set; }

        public DataGridView LstErrors
        {
            get { return lstErrors; }
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        public void Clear()
        {
            if (InvokeRequired)
                Invoke(new Action(Clear));
            else
            {
                Items.Clear();
                InvisibleErrors.Clear();
                if (lstErrors != null)
                {
                    try
                    {
                        lstErrors.DataSource = null;
                        lstErrors.Columns.Clear();
                    }
                    catch (Exception)
                    {
                    }
                }
                RefreshItems();
            }
        }

        private void errorsBarItem_Click(object sender, EventArgs e)
        {
            errorsBarItem.Checked = !errorsBarItem.Checked;
            ShowError = errorsBarItem. Checked;
            RefreshItems();
        }

        private void warningsBarItem_Click(object sender, EventArgs e)
        {
            warningsBarItem.Checked = !warningsBarItem.Checked;
            ShowWarnings = warningsBarItem.Checked;
            RefreshItems();
        }

        private void messagesBarItem_Click(object sender, EventArgs e)
        {
            messagesBarItem.Checked = !messagesBarItem.Checked;
            ShowMessages = messagesBarItem.Checked;
            RefreshItems();
        }


        private void lstErrors_RowDoubleClick(object sender, MouseEventArgs e)
        {
            
            if(lstErrors.SelectedRows.Count==0)
                return;
            var row = lstErrors.SelectedRows[0].DataBoundItem as ErrorListViewItem;
            if(row == null)
                return;
            if (!(row.Tag is EditorErrorElementBase) && !(row.Tag is ScheduleErrorElement))
                return;
            if (row.Tag is EditorErrorElementBase)
            {
                var errorElementBase = row.Tag as EditorErrorElementBase;
                if (errorElementBase == null || errorElementBase.Body == null)
                    return;
                string PageName;
                BlockDepository.Instance.FindVariableManager(errorElementBase.Body, out PageName);
                var page = errorElementBase.Body.GetPage();
                DesktopManager.Instance.OpenEditor(page, "", null);
                var editor = page.Editor;
                if (editor == null)
                    return;

                if (errorElementBase is TextualErrorElement && editor is ITextualEditor)
                {
                    var error = errorElementBase as TextualErrorElement;
                    int lineNumber = error.TextualEditorElement.StartLineNumber + 1;
                    int ColumnNumber = error.TextualEditorElement.StartColumnNumber + 1;
                    try
                    {
                        ((ITextualEditor)editor).NavigateToPosition(lineNumber, ColumnNumber);
                    }
                    catch (Exception ee)
                    {
                        MainManager.WriteError(ee);
                    }
                }
                else if (errorElementBase is SFCErrorElement && editor is SFCEditor)
                {
                    var error = errorElementBase as SFCErrorElement;

                    var sfcEditor = (SFCEditor) editor;

                    if (sfcEditor.Current != null)
                        sfcEditor.Current.Selected = false;
                    sfcEditor.Current = error.ErrorElement;

                    if (sfcEditor.Current != null)
                        sfcEditor.Current.Selected = true;
                    sfcEditor.FocusCurrentElement();
                    MainManager.PropertyGrid.SelectedObject = error.ErrorElement;
                }
                else if (errorElementBase is LadderErrorElement && editor is LadderEditor)
                {
                    var error = errorElementBase as LadderErrorElement;
                    var ladderEditor = editor as LadderEditor;

                    ladderEditor.DeselectAll();
                    error.ErrorElement.Selected = true;
                    ladderEditor.FocusElement(error.ErrorElement);
                    MainManager.PropertyGrid.SelectedObject = error.ErrorElement;
                }
                else if (errorElementBase is FBDErrorElement)
                {
                    try
                    {
                        var fbderror = errorElementBase as FBDErrorElement;

                        if (fbderror.ErrorElement != null)
                        {
                            if (
                                fbderror.ErrorElement.GoObject == null)
                                DesktopManager.Instance.OpenEditor(fbderror.ErrorElement.ParentBody.GetPage(), "", null);

                            fbderror.ErrorElement.Error = true;
                            if (fbderror.ErrorElement.GoObject != null & fbderror.ErrorElement.GoFbdEditorBase != null)
                            {
                                fbderror.ErrorElement.GoFbdEditorBase.ScrollRectangleToVisible(
                                    new RectangleF(fbderror.ErrorElement.GoObject.Position,
                                                   fbderror.ErrorElement.GoObject.Size));
                                fbderror.ErrorElement.GoFbdEditorBase.Selection.Clear();
                                fbderror.ErrorElement.GoFbdEditorBase.Selection.Add(fbderror.ErrorElement.GoObject);
                            }
                        }
                        MainManager.PropertyGrid.SelectedObject = fbderror.ErrorElement;
                    }
                    catch (ArgumentException ex)
                    {
                        //EWSEventLogger.WriteError(null, ex);
                    }
                }
            }
        }

        public static Object RefreshItemsLockObject = new Object();

        public delegate void RefreshItemsDelegate();

        public void RefreshItems()
        {
            if (this.InvokeRequired)
                BeginInvoke(new RefreshItemsDelegate(DoRefreshItems));
            else
                DoRefreshItems();
        }
        public void RefreshItemsForceUpdate()
        {
            if (this.InvokeRequired)
                BeginInvoke(new RefreshItemsDelegate(DoRefreshItemsForceRefresh));
            else
                DoRefreshItemsForceRefresh();
        }

        private void DoRefreshItems()
        {
            try
            {

                var data = new List<ErrorListViewItem>();
                var tempItems = GetTempItems();
                foreach (var item in tempItems)
                {
                    if (item.ImageIndex == 0 && ShowError)
                        data.Add(item);
                    else if (item.ImageIndex == 2 && ShowWarnings)
                        data.Add(item);
                    else if (item.ImageIndex == 1 && ShowMessages)
                        data.Add(item);
                    else
                        InvisibleErrors.Add(item);
                    if (Builder.CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                        return; 
                }
                lstErrors.SetDataBinding(data, "");
                if (lstErrors.RootTable == null)
                {
                    lstErrors.RetrieveStructure();
                }
                else
                    lstErrors.Refresh();
                if (lstErrors.RootTable != null)
                {
                    if (lstErrors.RootTable.Columns[0] != null)
                    {
                        lstErrors.RootTable.Columns[0].ColumnType = ColumnType.Image;
                        lstErrors.RootTable.Columns[0].AllowSize = false;
                        lstErrors.RootTable.Columns[0].Caption = "!";
                        lstErrors.RootTable.Columns[0].Width = 20;
                    }
                    if (lstErrors.RootTable.Columns[1] != null)
                        lstErrors.RootTable.Columns[1].Width = 130;
                    if (lstErrors.RootTable.Columns[2] != null)
                        lstErrors.RootTable.Columns[2].Width = 220;
                    if (lstErrors.RootTable.Columns[3] != null)
                        lstErrors.RootTable.Columns[3].Width = 100;
                    if (lstErrors.RootTable.Columns[4] != null)
                        lstErrors.RootTable.Columns[4].Width = 450;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            // todo : Basir's code . dont be suprised of my inetlligence
            //var wholeList = new ArrayList(LstErrors.Items);
            //wholeList.AddRange(InvisibleErrors);
            //Clear();
            //InvisibleErrors.Clear();
            //foreach (ListViewItem item in wholeList)
            //{
            //    if (item.ImageIndex == 0 && ShowError)
            //        LstErrors.Items.Add(item);
            //    else if (item.ImageIndex == 2 && ShowWarnings)
            //        LstErrors.Items.Add(item);
            //    else if (item.ImageIndex == 1 && ShowMessages)
            //        LstErrors.Items.Add(item);
            //    else
            //        InvisibleErrors.Add(item);
            //}
        }

        private List<ErrorListViewItem> GetTempItems()
        {
            var tempItems = new List<ErrorListViewItem>();
            var mustAddItem = _maxErrorsShow;
            if (Items.Count < mustAddItem)
                mustAddItem = Items.Count;
            tempItems.AddRange(Items.GetRange(0, mustAddItem));

            mustAddItem = _maxErrorsShow - mustAddItem;
            if (invisibleErrors.Count < mustAddItem)
                mustAddItem = invisibleErrors.Count;
            tempItems.AddRange(invisibleErrors.GetRange(0, mustAddItem));
            invisibleErrors.Clear();
            return tempItems;
        }

        private void DoRefreshItemsForceRefresh()
        {
            try
            {

                var tempItems = GetTempItems();
                var data = new List<ErrorListViewItem>();
                foreach (var item in tempItems)
                {
                    if (item.ImageIndex == 0 && ShowError)
                        data.Add(item);
                    else if (item.ImageIndex == 2 && ShowWarnings)
                        data.Add(item);
                    else if (item.ImageIndex == 1 && ShowMessages)
                        data.Add(item);
                    else
                        InvisibleErrors.Add(item);
                    if (Builder.CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                        return; 
                }
                lstErrors.SetDataBinding(data, "");
                if (lstErrors.RootTable == null)
                {
                    lstErrors.RetrieveStructure();
                }
                else
                    lstErrors.Refresh();
                if (lstErrors.RootTable != null)
                {
                    if (lstErrors.RootTable.Columns[0] != null)
                    {
                        lstErrors.RootTable.Columns[0].ColumnType = ColumnType.Image;
                        lstErrors.RootTable.Columns[0].AllowSize = false;
                        lstErrors.RootTable.Columns[0].Caption = "!";
                        lstErrors.RootTable.Columns[0].Width = 20;
                    }
                    if (lstErrors.RootTable.Columns[1] != null)
                        lstErrors.RootTable.Columns[1].Width = 130;
                    if (lstErrors.RootTable.Columns[2] != null)
                        lstErrors.RootTable.Columns[2].Width = 220;
                    if (lstErrors.RootTable.Columns[3] != null)
                        lstErrors.RootTable.Columns[3].Width = 100;
                    if (lstErrors.RootTable.Columns[4] != null)
                        lstErrors.RootTable.Columns[4].Width = 450;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            // todo : Basir's code . dont be suprised of my inetlligence
            //var wholeList = new ArrayList(LstErrors.Items);
            //wholeList.AddRange(InvisibleErrors);
            //Clear();
            //InvisibleErrors.Clear();
            //foreach (ListViewItem item in wholeList)
            //{
            //    if (item.ImageIndex == 0 && ShowError)
            //        LstErrors.Items.Add(item);
            //    else if (item.ImageIndex == 2 && ShowWarnings)
            //        LstErrors.Items.Add(item);
            //    else if (item.ImageIndex == 1 && ShowMessages)
            //        LstErrors.Items.Add(item);
            //    else
            //        InvisibleErrors.Add(item);
            //}
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ErrorlistView));
            this.panelErrorList = new System.Windows.Forms.Panel();
            this.lstErrors = new System.Windows.Forms.DataGridView();
            this.gridContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.expandGroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.collapseGroupsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imgLogTypes = new System.Windows.Forms.ImageList(this.components);
            this.errorlistToolBar = new System.Windows.Forms.ToolStrip();
            this.errorsBarItem = new System.Windows.Forms.ToolStripButton();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.warningsBarItem = new System.Windows.Forms.ToolStripButton();
            this.messagesBarItem = new System.Windows.Forms.ToolStripButton();
            this.CopyRowToClipboard = new System.Windows.Forms.ToolStripMenuItem();
            this.CopyDescriptionToClipboard = new System.Windows.Forms.ToolStripMenuItem();
            this.panelErrorList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lstErrors)).BeginInit();
            this.gridContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelErrorList
            // 
            this.panelErrorList.Controls.Add(this.lstErrors);
            this.panelErrorList.Controls.Add(this.errorlistToolBar);
            this.panelErrorList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelErrorList.Location = new System.Drawing.Point(0, 0);
            this.panelErrorList.Name = "panelErrorList";
            this.panelErrorList.Size = new System.Drawing.Size(680, 190);
            this.panelErrorList.TabIndex = 0;
            // 
            // lstErrors
            // 
            this.lstErrors.ReadOnly = true;
            this.lstErrors.ContextMenuStrip = this.gridContextMenuStrip;
            this.lstErrors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstErrors.AllowUserToAddRows = false;
            this.lstErrors.AllowUserToDeleteRows = false;
            this.lstErrors.AutoGenerateColumns = true;
            this.lstErrors.MultiSelect = false;
            this.lstErrors.RowHeadersVisible = false;
            this.lstErrors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.lstErrors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.None;
            this.lstErrors.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lstErrors.Location = new System.Drawing.Point(0, 25);
            this.lstErrors.Name = "lstErrors";
            this.lstErrors.Size = new System.Drawing.Size(680, 165);
            this.lstErrors.TabIndex = 4;
            this.lstErrors.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lstErrors_RowDoubleClick);
            this.lstErrors.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.lstErrors_CellFormatting);
            // 
            // gridContextMenuStrip
            // 
            this.gridContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.expandGroupsToolStripMenuItem,
            this.collapseGroupsToolStripMenuItem,
            this.CopyRowToClipboard,
            this.CopyDescriptionToClipboard});
            this.gridContextMenuStrip.Name = "gridContextMenuStrip";
            this.gridContextMenuStrip.Size = new System.Drawing.Size(235, 114);
            // 
            // expandGroupsToolStripMenuItem
            // 
            this.expandGroupsToolStripMenuItem.Name = "expandGroupsToolStripMenuItem";
            this.expandGroupsToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.expandGroupsToolStripMenuItem.Text = "Expand Groups";
            this.expandGroupsToolStripMenuItem.Click += new System.EventHandler(this.expandGroupsToolStripMenuItem_Click);
            // 
            // collapseGroupsToolStripMenuItem
            // 
            this.collapseGroupsToolStripMenuItem.Name = "collapseGroupsToolStripMenuItem";
            this.collapseGroupsToolStripMenuItem.Size = new System.Drawing.Size(234, 22);
            this.collapseGroupsToolStripMenuItem.Text = "Collapse Groups";
            this.collapseGroupsToolStripMenuItem.Click += new System.EventHandler(this.collapseGroupsToolStripMenuItem_Click);
            // 
            // imgLogTypes
            // 
            this.imgLogTypes.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgLogTypes.ImageStream")));
            this.imgLogTypes.TransparentColor = System.Drawing.Color.Transparent;
            this.imgLogTypes.Images.SetKeyName(0, "Success.ico");
            this.imgLogTypes.Images.SetKeyName(1, "Error.ico");
            this.imgLogTypes.Images.SetKeyName(2, "Info.ico");
            this.imgLogTypes.Images.SetKeyName(3, "Warning.ico");
            // 
            // imageList1
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "");
            this.imageList1.Images.SetKeyName(1, "");
            this.imageList1.Images.SetKeyName(2, "");
            // 
            // Native WinForms Error List filter toolbar.
            this.errorlistToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.errorlistToolBar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.errorlistToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.errorlistToolBar.ImageScalingSize = new System.Drawing.Size(16, 16);
            this.errorlistToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.errorsBarItem,
                new System.Windows.Forms.ToolStripSeparator(),
                this.warningsBarItem,
                new System.Windows.Forms.ToolStripSeparator(),
                this.messagesBarItem });
            this.errorlistToolBar.Location = new System.Drawing.Point(0, 0);
            this.errorlistToolBar.Name = "errorlistToolBar";
            this.errorlistToolBar.Size = new System.Drawing.Size(680, 25);
            this.errorlistToolBar.TabIndex = 0;
            // errorsBarItem
            this.errorsBarItem.Checked = true;
            this.errorsBarItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.errorsBarItem.Image = this.imageList1.Images[0];
            this.errorsBarItem.Text = "Errors";
            this.errorsBarItem.Click += new System.EventHandler(this.errorsBarItem_Click);
            // warningsBarItem
            this.warningsBarItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.warningsBarItem.Image = this.imageList1.Images[1];
            this.warningsBarItem.Text = "Warnings";
            this.warningsBarItem.Click += new System.EventHandler(this.warningsBarItem_Click);
            // messagesBarItem
            this.messagesBarItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.messagesBarItem.Image = this.imageList1.Images[2];
            this.messagesBarItem.Text = "Messages";
            this.messagesBarItem.Click += new System.EventHandler(this.messagesBarItem_Click);
            // CopyRowToClipboard
            // 
            this.CopyRowToClipboard.Name = "CopyRowToClipboard";
            this.CopyRowToClipboard.Size = new System.Drawing.Size(234, 22);
            this.CopyRowToClipboard.Text = "Copy Row to Clipboard";
            this.CopyRowToClipboard.Click += new System.EventHandler(this.CopyRowToClipboard_Click);
            // 
            // CopyDescriptionToClipboard
            // 
            this.CopyDescriptionToClipboard.Name = "CopyDescriptionToClipboard";
            this.CopyDescriptionToClipboard.Size = new System.Drawing.Size(234, 22);
            this.CopyDescriptionToClipboard.Text = "Copy Description to Clipboard";
            this.CopyDescriptionToClipboard.Click += new System.EventHandler(this.CopyCellToClipboard_Click);
            // 
            // ErrorlistView
            // 
            this.Controls.Add(this.panelErrorList);
            this.Name = "ErrorlistView";
            this.Size = new System.Drawing.Size(680, 190);
            this.panelErrorList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lstErrors)).EndInit();
            this.gridContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private void ConfigureGridColumns()
        {
            if (lstErrors.Columns.Contains("Icon"))
            {
                lstErrors.Columns["Icon"].HeaderText = "!";
                lstErrors.Columns["Icon"].Width = 24;
                lstErrors.Columns["Icon"].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            if (lstErrors.Columns.Contains("Type")) lstErrors.Columns["Type"].Width = 130;
            if (lstErrors.Columns.Contains("Source")) lstErrors.Columns["Source"].Width = 220;
            if (lstErrors.Columns.Contains("Device")) lstErrors.Columns["Device"].Width = 100;
            if (lstErrors.Columns.Contains("Description")) lstErrors.Columns["Description"].Width = 450;
        }

        private void lstErrors_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                var column = lstErrors.Columns[e.ColumnIndex];
                if (string.Equals(column.DataPropertyName, "Icon", StringComparison.OrdinalIgnoreCase) && e.Value != null)
                {
                    var imageKey = Convert.ToString(e.Value) + ".ico";
                    if (imgLogTypes.Images.ContainsKey(imageKey))
                    {
                        e.Value = imgLogTypes.Images[imageKey];
                        e.FormattingApplied = true;
                    }
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void CollapseGroupsByType()
        {
            if (lstErrors.Columns.Contains("Type"))
                lstErrors.Sort(lstErrors.Columns["Type"], ListSortDirection.Ascending);

            var seenTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataGridViewRow gridRow in lstErrors.Rows)
            {
                var item = gridRow.DataBoundItem as ErrorListViewItem;
                if (item == null)
                    continue;

                var groupName = item.Type ?? string.Empty;
                var firstInGroup = seenTypes.Add(groupName);
                gridRow.Visible = firstInGroup;
                gridRow.HeaderCell.Value = firstInGroup ? groupName : null;
            }
            lstErrors.RowHeadersVisible = true;
        }

        private void ExpandAllGroups()
        {
            foreach (DataGridViewRow gridRow in lstErrors.Rows)
                gridRow.Visible = true;
            lstErrors.RowHeadersVisible = false;
        }

        private void collapseGroupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                CollapseGroupsByType();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void expandGroupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                ExpandAllGroups();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void CopyRowToClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstErrors.SelectedRows.Count > 0)
                {
                    var row = lstErrors.SelectedRows[0].DataBoundItem as ErrorListViewItem;
                    if (row != null)
                    {
                        var text = row.Type + "\t" + row.Source + "\t" + row.Device + "\t" + row.Description;
                        Clipboard.SetText(text);
                    }
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
            
        }

        private void CopyCellToClipboard_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstErrors.SelectedRows.Count > 0)
                {
                    var row = lstErrors.SelectedRows[0].DataBoundItem as ErrorListViewItem;
                    var row2 = lstErrors.SelectedItems[0].GetRow();                    
                    if (row != null)
                        Clipboard.SetText(row.Description);
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                base.OnPaint(e);
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
                this.Invalidate();
            }
        }
    }
}
