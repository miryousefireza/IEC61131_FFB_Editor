using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DXS.EventLogger.FileManager;
using DXS.EventLogger.LogManager;


namespace DXS.EventLogger.ViewManager
{
    public partial class UcLogControl : UserControl
    {
        private bool _pageIndexChange;
        private int _totalPageCount;
        private ToolStrip _gridFilterToolStrip;
        private ToolStripTextBox _gridFilterTextBox;
        private ToolStripComboBox _gridGroupByCombo;
        private ToolStripLabel _gridGroupByLabel;
        private bool _refreshingGridGroupOptions;
        private ToolStrip _gridRecordNavigatorToolStrip;
        private ToolStripButton _firstRecordButton;
        private ToolStripButton _previousRecordButton;
        private ToolStripButton _nextRecordButton;
        private ToolStripButton _lastRecordButton;
        private ToolStripLabel _recordPositionLabel;

        public int TotalPageCount
        {
            get { return _totalPageCount; }
            set
            {
                _totalPageCount = value;
                lblTotalPageCount.Text = "of " + _totalPageCount;
            }
        }



        public int PageIndex { get; set; }

        public bool AutoRefresh { get; set; }

        public string ApplicationName { get; set; }

        private LogManager.LogManager LogManager
        {
            get
            {
                if (EventLoggerIntrface.Instance.Applications.ContainsKey(ApplicationName))
                    return EventLoggerIntrface.Instance.Applications[ApplicationName];
                return null;
            }
        }

        public UcLogControl()
        {
            InitializeComponent();
            InitializeNativeGridToolbar();

            try
            {
                btnInfos.Image = imgLogTypes.Images[2];
                btnWarning.Image = imgLogTypes.Images[5];
                btnErrors.Image = imgLogTypes.Images[4];
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }            
            //ApplicationName = appName;
            //RefreshCatagories();            
        }

        private void InitializeNativeGridToolbar()
        {
            _gridFilterToolStrip = new ToolStrip();
            _gridFilterToolStrip.Dock = DockStyle.Top;
            _gridFilterToolStrip.GripStyle = ToolStripGripStyle.Hidden;
            _gridFilterToolStrip.RenderMode = ToolStripRenderMode.System;
            _gridFilterTextBox = new ToolStripTextBox();
            _gridFilterTextBox.AutoSize = false;
            _gridFilterTextBox.Width = 180;
            _gridFilterTextBox.ToolTipText = "Filter visible log entries";
            _gridGroupByLabel = new ToolStripLabel("Group by:");
            _gridGroupByCombo = new ToolStripComboBox();
            _gridGroupByCombo.AutoSize = false;
            _gridGroupByCombo.Width = 150;
            _gridGroupByCombo.DropDownStyle = ComboBoxStyle.DropDownList;

            _gridFilterToolStrip.Items.Add(new ToolStripLabel("Filter:"));
            _gridFilterToolStrip.Items.Add(_gridFilterTextBox);
            _gridFilterToolStrip.Items.Add(new ToolStripSeparator());
            _gridFilterToolStrip.Items.Add(_gridGroupByLabel);
            _gridFilterToolStrip.Items.Add(_gridGroupByCombo);
            splitContainer5.Panel2.Controls.Add(_gridFilterToolStrip);
            _gridFilterToolStrip.BringToFront();

            _gridRecordNavigatorToolStrip = new ToolStrip();
            _gridRecordNavigatorToolStrip.Dock = DockStyle.Bottom;
            _gridRecordNavigatorToolStrip.GripStyle = ToolStripGripStyle.Hidden;
            _gridRecordNavigatorToolStrip.RenderMode = ToolStripRenderMode.System;
            _firstRecordButton = new ToolStripButton("First");
            _previousRecordButton = new ToolStripButton("Previous");
            _nextRecordButton = new ToolStripButton("Next");
            _lastRecordButton = new ToolStripButton("Last");
            _recordPositionLabel = new ToolStripLabel("Record 0 of 0");
            _gridRecordNavigatorToolStrip.Items.AddRange(new ToolStripItem[]
            {
                _firstRecordButton,
                _previousRecordButton,
                _nextRecordButton,
                _lastRecordButton,
                new ToolStripSeparator(),
                _recordPositionLabel
            });
            splitContainer5.Panel2.Controls.Add(_gridRecordNavigatorToolStrip);
            _gridRecordNavigatorToolStrip.BringToFront();
            _gridRecordNavigatorToolStrip.Visible = logGrid.RecordNavigator;

            _firstRecordButton.Click += delegate { logGrid.MoveToFirstRecord(); };
            _previousRecordButton.Click += delegate { logGrid.MoveToPreviousRecord(); };
            _nextRecordButton.Click += delegate { logGrid.MoveToNextRecord(); };
            _lastRecordButton.Click += delegate { logGrid.MoveToLastRecord(); };
            logGrid.RecordNavigatorChanged += delegate
            {
                _gridRecordNavigatorToolStrip.Visible = logGrid.RecordNavigator;
                UpdateNativeGridRecordNavigator();
            };
            logGrid.CurrentRecordChanged += delegate { UpdateNativeGridRecordNavigator(); };
            UpdateNativeGridRecordNavigator();

            _gridFilterTextBox.TextChanged += delegate { logGrid.FilterText = _gridFilterTextBox.Text; };
            _gridGroupByCombo.SelectedIndexChanged += delegate
            {
                if (_refreshingGridGroupOptions || _gridGroupByCombo.SelectedIndex < 0)
                    return;
                logGrid.GroupByColumnName = _gridGroupByCombo.SelectedIndex == 0
                    ? string.Empty
                    : Convert.ToString(_gridGroupByCombo.SelectedItem);
            };
            logGrid.GroupByBoxVisibleChanged += delegate { RefreshGridGroupOptions(); };
            RefreshGridGroupOptions();
        }

        private void UpdateNativeGridRecordNavigator()
        {
            if (_recordPositionLabel == null || logGrid == null)
                return;

            var count = logGrid.RecordCount;
            var current = logGrid.CurrentRecordNumber;
            _recordPositionLabel.Text = count == 0
                ? "Record 0 of 0"
                : "Record " + current + " of " + count;

            if (_firstRecordButton != null) _firstRecordButton.Enabled = current > 1;
            if (_previousRecordButton != null) _previousRecordButton.Enabled = current > 1;
            if (_nextRecordButton != null) _nextRecordButton.Enabled = current > 0 && current < count;
            if (_lastRecordButton != null) _lastRecordButton.Enabled = current > 0 && current < count;
        }

        private void RefreshGridGroupOptions()
        {
            if (_gridGroupByCombo == null || logGrid == null)
                return;

            var selected = logGrid.GroupByColumnName;
            _refreshingGridGroupOptions = true;
            try
            {
                _gridGroupByCombo.Items.Clear();
                _gridGroupByCombo.Items.Add("(None)");
                foreach (var columnName in logGrid.GetGroupableColumnNames())
                    _gridGroupByCombo.Items.Add(columnName);

                var selectedIndex = 0;
                if (!string.IsNullOrEmpty(selected))
                {
                    for (var i = 1; i < _gridGroupByCombo.Items.Count; i++)
                    {
                        if (string.Equals(Convert.ToString(_gridGroupByCombo.Items[i]), selected, StringComparison.Ordinal))
                        {
                            selectedIndex = i;
                            break;
                        }
                    }
                }
                _gridGroupByCombo.SelectedIndex = selectedIndex;
                _gridGroupByLabel.Visible = logGrid.GroupByBoxVisible;
                _gridGroupByCombo.Visible = logGrid.GroupByBoxVisible;
            }
            finally
            {
                _refreshingGridGroupOptions = false;
            }
        }

        public bool ShowInfo
        {
            get { return btnInfos.Checked; }
        }
        public bool ShowError
        {
            get { return btnErrors.Checked; }
        }
        public bool ShowWarning
        {
            get { return btnWarning.Checked; }
        }
        

        public string CatagoryName { get; set; }

        private TreeNode DownloadNode_
        {
            get
            {
                try
                {
                    if (treeCatgoryList != null && treeCatgoryList.Nodes.Count > 0 && treeCatgoryList.Nodes[0].Nodes["Downloads"] != null)
                        return treeCatgoryList.Nodes[0].Nodes["Downloads"];
                    return null;
                }
                catch (Exception e)
                {
                    return null;
                }
            }
        }
        
        private TreeNode GetParentFolderNode(CategoryParentFolderType parentFolderType)
        {
            try
            {
                if (parentFolderType == CategoryParentFolderType.None)
                    return treeCatgoryList.Nodes[0];
                var node = treeCatgoryList.Nodes[0].Nodes[parentFolderType.ToString()];
                return node;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        private void FillLogItemView(IGridLogItem gridLogItem)
        {
            txtMessage.Text = gridLogItem != null ? gridLogItem.Text : "";
            Application.DoEvents();
        }

        public void DoAutoRefresh()
        {
            if (!AutoRefresh)
                return;
            foreach (TreeNode node in treeCatgoryList.Nodes[0].Nodes)
            {
                if(LogManager.CategoryItems.ContainsKey(node.Name))
                {
                    var catItem = LogManager.CategoryItems[node.Name];
                    node.Text = catItem.GetTreeNodeText;
                    if (catItem.UnreadLogs > 0)
                        node.NodeFont = new Font(treeCatgoryList.Font, FontStyle.Bold);
                }
            }           
            FillLogViewer();
        }

        public void RefreshCatagories()
        {
            try
            {
                btnPrevious.Enabled = false;
                btnNext.Enabled = false;
                PageIndex = 0;
                treeCatgoryList.Nodes[0].Nodes.Clear();
                treeCatgoryList.Nodes[0].ImageKey = "folder.ico";
                treeCatgoryList.Nodes[0].SelectedImageKey = "folder.ico";
                foreach (KeyValuePair<string, CategoryItem> item in LogManager.CategoryItems)
                {
                    if (item.Value.IsMustSaveOnFolder)
                        continue;
                    var value = item.Value.GetTreeNodeText;
                    treeCatgoryList.Nodes[0].Nodes.Add(item.Key, value, "Errorlog.ico", "Errorlog.ico");
                    treeCatgoryList.Nodes[0].Nodes[item.Key].Text = item.Value.GetTreeNodeText;
                    if (item.Value.UnreadLogs > 0)
                        treeCatgoryList.Nodes[0].Nodes[item.Key].NodeFont = new Font(treeCatgoryList.Font,
                                                                                     FontStyle.Bold);
                }
               foreach (KeyValuePair<string, CategoryItem> item in LogManager.CategoryItems)
                {
                    if(item.Value.CategoryParentFolderType != CategoryParentFolderType.None)
                    {
                        AddParentFolderNode(item.Value.CategoryParentFolderType);
                    }
                    var parentNode = GetParentFolderNode(item.Value.CategoryParentFolderType);
                    if (item.Value.IsMustSaveOnFolder && parentNode != null)
                    {
                        var value = item.Value.GetTreeNodeText;
                        parentNode.Nodes.Add(item.Key, value, "Errorlog.ico", "Errorlog.ico");
                        parentNode.Nodes[item.Key].Text = item.Value.GetTreeNodeText;
                        if (item.Value.UnreadLogs > 0)
                            parentNode.Nodes[item.Key].NodeFont = new Font(treeCatgoryList.Font,
                                                                                         FontStyle.Bold);
                    }
                }               
                treeCatgoryList.Nodes[0].Expand();
                Application.DoEvents();
                foreach (TreeNode node in treeCatgoryList.Nodes[0].Nodes)
                {
                    if (LogManager.CategoryItems.ContainsKey(node.Name))
                    {
                        var catItem = LogManager.CategoryItems[node.Name];
                        node.Text = catItem.GetTreeNodeText;
                        if (catItem.UnreadLogs > 0)
                            node.NodeFont = new Font(treeCatgoryList.Font, FontStyle.Bold);
                    }
                }
            }
            catch (Exception e)
            {
                ShowException(e);
            }
        }

        private void AddParentFolderNode(CategoryParentFolderType categoryParentFolderType)
        {
            var currentNode = GetParentFolderNode(categoryParentFolderType);
            if(currentNode != null)
                return;

            var node = treeCatgoryList.Nodes[0].Nodes.Add(categoryParentFolderType.ToString(), categoryParentFolderType.ToString(), "folder.ico", "folder.ico");
            node.Text = categoryParentFolderType.ToString();


        }

        private void FillLogViewer()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                FillLogViewer(CatagoryName);
            }
            catch (Exception e)
            {
                ShowException(e);
            }
            Cursor = Cursors.Default;
        }


        private void FillLogViewer(string categoryName)
        {

            if (!string.IsNullOrEmpty(categoryName) &&
                LogManager.CategoryItems.ContainsKey(categoryName))
            {
                var categoryItem = LogManager.CategoryItems[categoryName];                
                //if(categoryItem.IsDownloadCategory /*&& categoryItem.Logs.Count == 0*/)
                //    LogFileManager.ForceLoadCategory(categoryItem);
                if (!_pageIndexChange)
                    categoryItem.UpdateLogs();
                categoryItem.UnreadLogs = 0;
                var curentLog = new List<ILogItem>();
                curentLog.AddRange(categoryItem.Logs);
                if(!ShowInfo || !ShowError || !ShowWarning)
                {
                    curentLog.Clear();
                    if(ShowInfo && ShowError)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Info || k.LogType == LogType.Error));
                    }
                    else if (ShowInfo && ShowWarning)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Info || k.LogType == LogType.Warning));
                    }
                    else if (ShowWarning && ShowError)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Warning || k.LogType == LogType.Error));
                    }
                    else if (ShowInfo)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Info));
                    }
                    else if (ShowError)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Error));
                    }
                    else if (ShowWarning)
                    {
                        curentLog.AddRange(categoryItem.Logs.Where(k => k.LogType == LogType.Warning));
                    }
                }
                var gridDaraTemp = new List<GridLogItem>();
                var gridDaraTimeTemp = new List<GridLogTimeItem>();
                var gridDataPsTemp = new List<GridProjectServerLogItem>();
                string description = "Log";
                if (curentLog.Count > 0)
                {
                    if(curentLog[0] is LogItem)
                    {
                        gridDaraTemp.AddRange(curentLog.OfType<LogItem>().Select(log => new GridLogItem(log)).ToList());
                        description = "Log";
                    }
                    else if (curentLog[0] is LogTimeItem)
                    {
                        gridDaraTimeTemp.AddRange(curentLog.OfType<LogTimeItem>().Select(log => new GridLogTimeItem(log)).ToList());
                        description = "TimeLog";
                    }
                    else if (curentLog[0] is ProjectServerLogItem)
                    {
                        gridDataPsTemp.AddRange(curentLog.OfType<ProjectServerLogItem>().Select(log => new GridProjectServerLogItem(log)).ToList());
                        description = "ProjectServerLogItem";
                    }
                }
                var pageCounts = gridDaraTemp.Count / categoryItem.CategoryConfig.ShowLogNumber;
                if (gridDaraTemp.Count % categoryItem.CategoryConfig.ShowLogNumber == 0)
                    pageCounts--;
                var sIndex = PageIndex*categoryItem.CategoryConfig.ShowLogNumber;
                var count = categoryItem.CategoryConfig.ShowLogNumber;
                var retrieveStructureTag = "";
                   
                if (gridDaraTimeTemp.Count > 0)
                {
                    if (gridDaraTimeTemp.Count < sIndex + count)
                        count = gridDaraTimeTemp.Count % categoryItem.CategoryConfig.ShowLogNumber;
                    var gridDaraTime = gridDaraTimeTemp.GetRange(sIndex, count);
                    logGrid.SetDataBinding(gridDaraTime, "");
                    retrieveStructureTag = description;
                }
                else if (gridDataPsTemp.Count > 0)
                {
                    if (gridDataPsTemp.Count < sIndex + count)
                        count = gridDataPsTemp.Count % categoryItem.CategoryConfig.ShowLogNumber;
                    var gridDaraTime = gridDataPsTemp.GetRange(sIndex, count);
                    logGrid.SetDataBinding(gridDaraTime, "");
                    retrieveStructureTag = description;
                    
                }
                else
                {
                    if (gridDaraTemp.Count < sIndex + count)
                        count = gridDaraTemp.Count % categoryItem.CategoryConfig.ShowLogNumber;
                    var gridDara = gridDaraTemp.GetRange(sIndex, count);
                    logGrid.SetDataBinding(gridDara, "");
                    retrieveStructureTag = "Log";
                }

                if (logGrid.RootTable == null || logGrid.Tag.ToString() != description)
                {
                    logGrid.RetrieveStructure();
                }
                else
                    logGrid.Refresh();
                logGrid.Tag = retrieveStructureTag;
                RefreshRootTable(categoryItem);

                DoPageButtonsEnabled(pageCounts);
                _pageIndexChange = false;

            }
        }

        private void DoPageButtonsEnabled(int pageCounts)
        {
            if (pageCounts == -1)
                pageCounts++;
            if (PageIndex == 0)
                btnPrevious.Enabled = false;
            else
                btnPrevious.Enabled = true;
            if (PageIndex == pageCounts)
                btnNext.Enabled = false;
            else
                btnNext.Enabled = true;
            TotalPageCount = pageCounts + 1;                        
            txtPageIndex.Text = (PageIndex + 1).ToString();
            //txtPageIndex.Text = "Page " + (PageIndex + 1) + " of " + (pageCounts + 1);
        }

        private void RefreshRootTable(CategoryItem categoryItem)
        {
            if (categoryItem != null && categoryItem.CategoryConfig != null)
            {
                logGrid.GridLineStyle = categoryItem.CategoryConfig.GridLineStyle;
                logGrid.GridLines = categoryItem.CategoryConfig.GridLines;
                
                logGrid.RecordNavigator = categoryItem.CategoryConfig.RecordNavigator;
                logGrid.GroupByBoxVisible = categoryItem.CategoryConfig.GroupByBox;
                RefreshGridGroupOptions();
                logGrid.RowHeaders = categoryItem.CategoryConfig.RowHeaders ? NativeInheritableBoolean.True : NativeInheritableBoolean.False;
                logGrid.VisualStyle = categoryItem.CategoryConfig.VisualStyleOffice2003 ? NativeVisualStyle.Office2003 : NativeVisualStyle.Standard;
                logGrid.ThemedAreas = categoryItem.CategoryConfig.UseXpVisualStyles ? NativeThemedArea.All : NativeThemedArea.None;
                logGrid.AlternatingColors = categoryItem.CategoryConfig.AlternatingRows;
            }

            if (logGrid.RootTable != null && categoryItem != null && categoryItem.CategoryConfig != null)
            {
                if (logGrid.RootTable.Columns["ProjectName"] != null)
                    logGrid.RootTable.Columns["ProjectName"].Visible = categoryItem.CategoryConfig.ShowProjectName;
                if (logGrid.RootTable.Columns["Date"] != null)
                    logGrid.RootTable.Columns["Date"].Visible = categoryItem.CategoryConfig.ShowDate;
                if (logGrid.RootTable.Columns["Time"] != null) 
                    logGrid.RootTable.Columns["Time"].Visible = categoryItem.CategoryConfig.ShowTime;
                if (logGrid.RootTable.Columns["DateTime"] != null) 
                    logGrid.RootTable.Columns["DateTime"].Visible = categoryItem.CategoryConfig.ShowDateTime;
                if (logGrid.RootTable.Columns["ActionType"] != null) 
                    logGrid.RootTable.Columns["ActionType"].Visible = categoryItem.CategoryConfig.ShowActionType;
                if (logGrid.RootTable.Columns["ErrorCode"] != null) 
                    logGrid.RootTable.Columns["ErrorCode"].Visible = categoryItem.CategoryConfig.ShowErrorCode;
                if (logGrid.RootTable.Columns["UserName"] != null) 
                    logGrid.RootTable.Columns["UserName"].Visible = categoryItem.CategoryConfig.ShowUserName;
                if (logGrid.RootTable.Columns["PrivateMemorySize"] != null) 
                    logGrid.RootTable.Columns["PrivateMemorySize"].Visible = categoryItem.CategoryConfig.ShowPrivateSize;
                if (logGrid.RootTable.Columns["VirtualMemorySize"] != null) 
                    logGrid.RootTable.Columns["VirtualMemorySize"].Visible = categoryItem.CategoryConfig.ShowVirtualSize;
                if (logGrid.RootTable.Columns["Message"] != null) 
                    logGrid.RootTable.Columns["Message"].Width = 500;                
            }
            if (logGrid.RootTable != null && logGrid.RootTable.Columns.Count> 0 && logGrid.RootTable.Columns[0] != null)
            {
                logGrid.RootTable.Columns[0].ColumnType = NativeColumnType.Image;
                logGrid.RootTable.Columns[0].AllowSize = false;
                logGrid.RootTable.Columns[0].Caption = "";
                if (!AutoRefresh)
                    logGrid.RootTable.Columns[0].Width = 20;
            }

            if (logGrid.RootTable != null)
                foreach (NativeGridGroup group in logGrid.RootTable.Groups)
                {
                    group.Column.Visible = false;
                }
        }

        public void ForceSaveCatgories()
        {

            try
            {
                LogManager.ForceSaveAllCategories();
            }
            catch (Exception e)
            {
                ShowException(e);
            }
        }

        public void SetectTreeNode(string nodeName)
        {
            foreach (TreeNode treeNode in treeCatgoryList.Nodes[0].Nodes)
            {
                if (treeNode.Name == nodeName)
                {
                    treeCatgoryList.SelectedNode = treeNode;
                    break;
                }
            }
            var parentFolderNodes = GetParentFolderNodes();
            foreach (var parentFolderNode in parentFolderNodes)
            {
                foreach (TreeNode treeNode in parentFolderNode.Nodes)
                {
                    if (treeNode.Name == nodeName)
                    {
                        treeCatgoryList.SelectedNode = treeNode;
                        break;
                    }
                }
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                var parnetFolderNodes = GetParentFolderNodes();

                if(treeCatgoryList.SelectedNode != null && treeCatgoryList.SelectedNode.Parent != null && !parnetFolderNodes.Contains(treeCatgoryList.SelectedNode))
                {
                    CatagoryName = treeCatgoryList.SelectedNode.Name;
                    PageIndex = 0;
                    FillLogViewer();
                    treeCatgoryList.SelectedNode.Text = LogManager.CategoryItems[CatagoryName].GetTreeNodeText;
                    treeCatgoryList.SelectedNode.NodeFont = new Font(treeCatgoryList.Font, FontStyle.Regular);
                    //LogManager.AddForceSaveCatogories(treeCatgoryList.SelectedNode.Name);
                    deleteCategoryToolStripMenuItem.Enabled = false;
                    if(!LogManager.FileExists(CatagoryName))
                        deleteCategoryToolStripMenuItem.Enabled = true;
                }
                else if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    deleteCategoryToolStripMenuItem.Enabled = false;
                    RefreshCatagories();
                }

                if (treeCatgoryList.SelectedNode != null)
                {
                    DoUnSelectTreeNodes();
                    treeCatgoryList.SelectedNode.BackColor = SystemColors.Highlight;
                    treeCatgoryList.SelectedNode.ForeColor = SystemColors.HighlightText;
                }                
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        public void ClearAllCategoriesOnClosing()
        {
            foreach (CategoryItem categoryItem in LogManager.CategoryItems.Values)
            {
                categoryItem.ClearCategory();
            }
        }

        public void ClearDownloadCategories()
        {
            try
            {
                var downloadNode = GetParentFolderNode(CategoryParentFolderType.Downloads);
                if (downloadNode != null)
                    foreach (TreeNode childDlNode in downloadNode.Nodes)
                    {
                        var cName = childDlNode.Name;
                        if (LogManager.CategoryItems.ContainsKey(cName))
                            LogManager.CategoryItems[cName].ClearCategory();
                    }
            }
            catch (Exception e)
            {
                ShowException(e);
            }
        }

        private void DoUnSelectTreeNodes()
        {
            treeCatgoryList.Nodes[0].BackColor = Color.White;
            treeCatgoryList.Nodes[0].ForeColor = Color.Black;
            foreach (TreeNode node in treeCatgoryList.Nodes[0].Nodes)
            {
                node.BackColor = Color.White;
                node.ForeColor = Color.Black;
            }
            var parentNodes = GetParentFolderNodes();
            foreach (var downloadNode in parentNodes)
            {
                foreach (TreeNode node in downloadNode.Nodes)
                {
                    node.BackColor = Color.White;
                    node.ForeColor = Color.Black;
                }
            }
        }

        private List<TreeNode> GetParentFolderNodes()
        {
            var res = new List<TreeNode>();
            foreach (var parentFolder in Enum.GetValues(typeof(CategoryParentFolderType)))
            {
                var parentFolderType = (CategoryParentFolderType) parentFolder;
                var parentNode = GetParentFolderNode(parentFolderType);
                if(parentNode != null)
                    res.Add(parentNode);
            }
            return res;
        }

        private void logGrid_SelectionChanged(object sender, EventArgs e)
        {
            try
            {
                IGridLogItem logItem = null;
                if (logGrid.SelectedItems.Count > 0)
                {
                    logItem = logGrid.SelectedItems[0].GetRow().DataRow as IGridLogItem;                
                }
                FillLogItemView(logItem);
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }       

        private void logGrid_FormattingRow(object sender, NativeRowLoadEventArgs e)
        {
            try
            {
                if (e.Row.RowType == NativeRowType.Record && e.Row.Cells["LType"] != null)
                {
                    e.Row.Cells["LType"].ImageKey = e.Row.Cells["LType"].Text +".ico";         
                }
                else if (e.Row.RowType == NativeRowType.GroupHeader)
                {
                    e.Row.GroupCaption += string.Format(" ({0})", e.Row.Children);
                }
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                var passWordForm = new FrmLogClearPassword();
                var pass = "Pce_Admin!";
                if(treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    passWordForm.InitForm("Are you sure you want to clear all catogories?", "Clear All");                   
                    if(passWordForm.ShowDialog() == DialogResult.Yes)
                    {
                        if (passWordForm.Password == pass)
                        {
                            foreach (TreeNode childNode in treeCatgoryList.SelectedNode.Nodes)
                            {
                                LogManager.ClearCatogory(childNode.Name);
                            }
                            RefreshCatagories();
                        }
                        else
                            MessageBox.Show("Password is incorrect", "Clear All", MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                    }
                    //if(MessageBox.Show("Are you sure you want to clear all catogories?","Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    //{
                    //    foreach (TreeNode childNode in treeCatgoryList.SelectedNode.Nodes)
                    //    {
                    //        LogManager.ClearCatogory(childNode.Name);                           
                    //    }
                    //    RefreshCatagories();
                    //}
                }
                else if(treeCatgoryList.SelectedNode != null)
                {
                    var q = string.Format("Are you sure you want to clear '{0}' ?", treeCatgoryList.SelectedNode.Name);
                    var caption = string.Format("Clear '{0}' Category", treeCatgoryList.SelectedNode.Name);
                    passWordForm.InitForm(q, caption);
                    if (passWordForm.ShowDialog() == DialogResult.Yes)
                    {
                        if (passWordForm.Password == pass)
                        {
                            LogManager.ClearCatogory(treeCatgoryList.SelectedNode.Name);
                            treeCatgoryList.SelectedNode.Text = treeCatgoryList.SelectedNode.Name;
                        }
                        else
                            MessageBox.Show("Password is incorrect", caption, MessageBoxButtons.OK,
                                            MessageBoxIcon.Error);
                    }
                    //if (MessageBox.Show(q, "Clear All", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    //{
                    //    LogManager.ClearCatogory(treeCatgoryList.SelectedNode.Name);
                    //    treeCatgoryList.SelectedNode.Text = treeCatgoryList.SelectedNode.Name;
                    //}
                }
                FillLogViewer();
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        public void RefreshView()
        {
            try
            {
                deleteCategoryToolStripMenuItem.Enabled = false;        
                if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    RefreshCatagories();
                }
                else
                {
                    FillLogViewer();
                    if (!string.IsNullOrEmpty(CatagoryName) && LogManager.CategoryItems.ContainsKey(CatagoryName))
                    {
                        var node = GetCategoryTreeNode(CatagoryName);
                        if(node != null)
                            node.Text = LogManager.CategoryItems[CatagoryName].GetTreeNodeText;
                        if (!LogManager.FileExists(CatagoryName))
                        deleteCategoryToolStripMenuItem.Enabled = true; 
                    }                       
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private TreeNode GetCategoryTreeNode(string categoryName)
        {
            var node = treeCatgoryList.Nodes[0].Nodes[CatagoryName];
            if (node != null)
                return node;
            var parentFolderNodes = GetParentFolderNodes();
            foreach (var parentFolderNode in parentFolderNodes)
            {
                var childNode = parentFolderNode.Nodes[CatagoryName];
                if (childNode != null)
                    return childNode;
                
            }
            return null;

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshView();
        }

        private void copyMessage_Click(object sender, EventArgs e)
        {
            try
            {
                if (logGrid.SelectedItems.Count > 0)
                {
                    var logItem = logGrid.SelectedItems[0].GetRow().DataRow as GridLogItem;
                    if (logItem != null) 
                        Clipboard.SetText(logItem.Message);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void copyLogMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (logGrid.SelectedItems.Count > 0)
                {
                    var logItem = logGrid.SelectedItems[0].GetRow().DataRow as GridLogItem;
                    if (logItem != null)
                        Clipboard.SetText(logItem.Text);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            try
            {
                string applicationName = LogManager.ApplicationName;
                if (applicationName != null)
                {
                    if (applicationName.ToLowerInvariant().Equals("hmi"))
                    {
                        //HtmlHelp.ShowHelpContent("AboutEventLog");
                    }
                    else if (applicationName.ToLowerInvariant().Equals("pce"))
                    {
                        //HtmlHelp.ShowHelpContent("ToolsMenu");
                    }
                }
            }
            catch (Exception e1)
            {
                ShowException(e1);
            }
        }

        private void btnProperties_Click(object sender, EventArgs e)
        {
            try
            {
                var categoryConfig = new FrmCategoryProperties();
                categoryConfig.AutoRefresh = AutoRefresh;
                categoryConfig.Grid = logGrid;
                if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    categoryConfig.CategoryConfig = LogManager.AllCategoryConfig;
                    categoryConfig.SelectedCategory = "All Categories";
                    categoryConfig.LoadCategory();
                    if (categoryConfig.ShowDialog() == DialogResult.OK)
                    {
                        var resConfig = categoryConfig.GetCurrentCategoryConfig();
                        LogManager.AllCategoryConfig = resConfig;
                        foreach (TreeNode node in treeCatgoryList.Nodes[0].Nodes)
                        {
                            LogManager.SetCategoryConfig(node.Name, resConfig);
                        }
                        PageIndex = 0;
                        FillLogViewer();
                        AutoRefresh = categoryConfig.AutoRefresh;
                        LogManager.SaveLoggingConfig();
                    }
                    else
                    {
                        foreach (TreeNode node in treeCatgoryList.Nodes[0].Nodes)
                        {
                            var categoryItem = LogManager.CategoryItems[node.Name];
                            RefreshRootTable(categoryItem);
                        }

                    }
                }
                else if (treeCatgoryList.SelectedNode != null && LogManager.CategoryItems.ContainsKey(treeCatgoryList.SelectedNode.Name))
                {
                    categoryConfig.SelectedCategory = treeCatgoryList.SelectedNode.Name;
                    categoryConfig.CategoryConfig =
                        LogManager.CategoryItems[treeCatgoryList.SelectedNode.Name].CategoryConfig;
                    categoryConfig.LoadCategory();
                    if (categoryConfig.ShowDialog() == DialogResult.OK)
                    {
                        var resConfig = categoryConfig.GetCurrentCategoryConfig();
                        LogManager.SetCategoryConfig(treeCatgoryList.SelectedNode.Name, resConfig);
                        PageIndex = 0;
                        FillLogViewer();
                        AutoRefresh = categoryConfig.AutoRefresh;
                    }
                    else
                    {
                        var categoryItem = LogManager.CategoryItems[CatagoryName];
                        RefreshRootTable(categoryItem);
                    }

                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }            
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                LogManager.ImportCategory();
                RefreshCatagories();
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var parentFolderNodes = GetParentFolderNodes();
                if (treeCatgoryList.SelectedNode != null && !parentFolderNodes.Contains(treeCatgoryList.SelectedNode) && treeCatgoryList.SelectedNode != treeCatgoryList.Nodes[0])
                {
                    LogManager.ExportCategory(treeCatgoryList.SelectedNode.Name);
                }
                else if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    MessageBox.Show("Please select a category to export it.", "Export request", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void treeCatgoryList_MouseClick(object sender, MouseEventArgs e)
        {
            return;
            TreeNode nodeAt = treeCatgoryList.GetNodeAt(e.X, e.Y);
            if(nodeAt != null)
            {
                treeCatgoryList.SelectedNode = nodeAt;
            }
        }

        private void ShowException(Exception exception)
        {
            try
            {
                //todo: resolve exception on here
                MessageBox.Show(exception.Message, "Error on Event Logger", MessageBoxButtons.OK, MessageBoxIcon.Error);
                FillLogViewer(CatagoryName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private void expandGroupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                logGrid.ExpandGroups();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void collapseGroupsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                logGrid.CollapseGroups();
            }
            catch (Exception exception)
            {
                Console.WriteLine(exception);
            }
        }

        private void logGrid_GroupsChanged(object sender, NativeGroupsChangedEventArgs e)
        {
            try
            {
                var categoryItem = LogManager.CategoryItems[CatagoryName];
                RefreshRootTable(categoryItem);              
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            try
            {
                var frmAddCategory = new FrmAddCategory();
                if (frmAddCategory.ShowDialog() == DialogResult.OK)
                {
                    var catName = frmAddCategory.CategoryName;
                    if (LogManager.CategoryItems.ContainsKey(catName))
                    {
                        MessageBox.Show( "Category with same name already exist.","Error on add category",
                                         MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;                        
                    }
                    LogManager.AddCatagory(catName);
                    RefreshCatagories();
                    LogManager.SaveLoggingConfig();
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void deleteCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (treeCatgoryList.SelectedNode != null && treeCatgoryList.SelectedNode != treeCatgoryList.Nodes[0])
                {
                    var deleteConfirmText = string.Format("Are you sure you want to delete '{0}' category",
                                                          treeCatgoryList.SelectedNode.Name);
                    if (MessageBox.Show(deleteConfirmText, "Delete confirmation",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        LogManager.DeleteCategory(treeCatgoryList.SelectedNode.Name);
                        RefreshCatagories();
                        LogManager.SaveLoggingConfig();
                        deleteCategoryToolStripMenuItem.Enabled = false;
                    }
                }
                else if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    MessageBox.Show("Please select a category to delete it.", "Delete Category", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {            
            PageIndex--;
            _pageIndexChange = true;
            FillLogViewer();
        }
        
        private void btnNext_Click(object sender, EventArgs e)
        {
            PageIndex++;
            _pageIndexChange = true;
            FillLogViewer();
        }

        private void btnExportToText_Click(object sender, EventArgs e)
        {
            ExportToText();
        }

        private void exportToExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var parentFolderNodes = GetParentFolderNodes();
                if (treeCatgoryList.SelectedNode != null && !parentFolderNodes.Contains(treeCatgoryList.SelectedNode) &&
                    treeCatgoryList.SelectedNode != treeCatgoryList.Nodes[0])
                {
                    LogManager.ExportCategoryToExcel(treeCatgoryList.SelectedNode.Name, logGridExporter);
                }
                else if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0])
                {
                    MessageBox.Show("Please select a category to export it.", "Export request", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void ExportToText()
        {
            try
            {
                var parentFoldeNodes = GetParentFolderNodes();
                if (treeCatgoryList.SelectedNode != null && !parentFoldeNodes.Contains(treeCatgoryList.SelectedNode)&& treeCatgoryList.SelectedNode != treeCatgoryList.Nodes[0])
                {
                    LogManager.ExportToTextCategory(treeCatgoryList.SelectedNode.Name);
                }
                else if (treeCatgoryList.SelectedNode == treeCatgoryList.Nodes[0] || parentFoldeNodes .Contains(treeCatgoryList.SelectedNode))
                {
                    MessageBox.Show("Please select a category to export it.", "Export request", MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void exportToTextToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExportToText();
        }





        private void cmniShowDlSummury_Click(object sender, EventArgs e)
        {
            var dlSummeryPath = GetDlSummeryPath();

            if (!string.IsNullOrEmpty(dlSummeryPath))
            {
                EventLoggerIntrface.Instance.RaiseShowDownloadSummery(null, dlSummeryPath);
            }
        }

        private string GetDlSummeryPath()
        {
            var dlSummeryPath = "";
            var downloadNode = GetParentFolderNode(CategoryParentFolderType.Downloads); 
            if (treeCatgoryList.SelectedNode != null && treeCatgoryList.SelectedNode != downloadNode &&
                treeCatgoryList.SelectedNode != treeCatgoryList.Nodes[0])
            {
                var cName = treeCatgoryList.SelectedNode.Name;
                if (LogManager.CategoryItems.ContainsKey(cName))
                {
                    var categoryItem = LogManager.CategoryItems[cName];
                    if (categoryItem.IsDownloadCategory && Directory.Exists(categoryItem.CategoryDirectoryPath))
                    {
                        var smartDlPath = Path.Combine(categoryItem.CategoryDirectoryPath,
                                                       @"SmartPlanSummary\SmartPlanSummary.Xml");
                        if (File.Exists(smartDlPath))
                            dlSummeryPath = smartDlPath;
                    }
                }
            }
            return dlSummeryPath;
        }

        private void treeCatgoryList_MouseDown(object sender, MouseEventArgs e)
        {
            TreeNode nodeAt = treeCatgoryList.GetNodeAt(e.X, e.Y);
            if(nodeAt != null && e.Button == MouseButtons.Right)
            {
                treeCatgoryList.SelectedNode = nodeAt;
                var dlSummeryPath = GetDlSummeryPath();
                if (string.IsNullOrEmpty(dlSummeryPath))
                    cmniShowDlSummury.Enabled = false;
                else
                    cmniShowDlSummury.Enabled = true;
            }
        }

        private void btnInfos_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            RefreshView();
        }

        private void btnWarning_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            RefreshView();
        }

        private void btnErrors_Click(object sender, EventArgs e)
        {
            PageIndex = 0;
            RefreshView();
        }

        private void txtPageIndex_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if(e.KeyCode == Keys.Enter)
                {
                    var newPageIndex = 0;
                    var b = int.TryParse(txtPageIndex.Text, out newPageIndex);
                    if(b)
                    {
                        if(newPageIndex > 0 && newPageIndex <= TotalPageCount)
                        {
                            PageIndex = newPageIndex - 1;
                            RefreshView();
                        }
                        else
                        {                            
                            MessageBox.Show("Input Page number must between 1 and "+ TotalPageCount, "Input format", MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);                            
                            treeCatgoryList.Select();
                        }
                    }
                    else
                    {
                        MessageBox.Show("Input Page number is not in correct format", "Input format", MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                        treeCatgoryList.Select();
                    }
                }
            }
            catch (Exception exception)
            {
                ShowException(exception);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            try
            {
                if(!string.IsNullOrEmpty(txtMessage.SelectedText))
                    Clipboard.SetText(txtMessage.SelectedText);
                else
                    Clipboard.SetText(txtMessage.Text);
            }
            catch (Exception exception)
            {
                
            }
        }

        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyData == (Keys.Control | Keys.C))
            //    btnCopy_Click(null, null);
        }

       


    }
}