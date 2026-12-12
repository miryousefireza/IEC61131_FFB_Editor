using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Output;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Splash;
using System.Runtime.InteropServices;
using Action = System.Action;


namespace DXS.PCE.Main.Migrate
{
    public partial class MainFormNew : Form, IMdiWindowLayoutHost, IDockPanelLayoutHost
    {
        private static MainFormNew mainPageInstance = null;
        private Cursor pastCursor;
        private NativeDockPanelHost nativeDockPanelHost;
        // The native document host exposes its shutdown window to the legacy PageClosing bridge.
        // It is created during form initialization and owns all editor document Forms.
        private NativeDocumentHost nativeDocumentHost;
        private MenuStrip nativeMainMenuStrip;
        private Dictionary<string, ToolStripMenuItem> nativeMainMenuItems;
        private Dictionary<string, ToolStripItem> nativeToolbarItems;
        private ToolStripPanel nativeToolbarPanel;
        private bool closingDocumentsForMainWindowShutdown;

        bool IMdiWindowLayoutHost.IsClosingDocumentsForMainWindowShutdown
        {
            get
            {
                return closingDocumentsForMainWindowShutdown ||
                    (nativeDocumentHost != null && nativeDocumentHost.IsShuttingDown);
            }
        }

        // Preserve the historical command IDs used by the native WinForms menu items.
        private const string WindowTabbedMdiCommandId = "biTabbedMDI";
        private const string WindowCascadeCommandId = "biWindowCascade";
        private const string WindowTileHorizontalCommandId = "biWindowTileHorizental";
        private const string WindowTileVerticalCommandId = "biWindowTileVertical";
        private const string WindowCloseAllCommandId = "biCloseAllWindow";

        public void removeComponent(Control control)
        {
            MainManager.DockPanelHost?.DisableDocking(control);
        }

        internal void PastCursor()
        {
            if (pastCursor == null)
                return;

            Cursor restoreCursor = pastCursor;
            pastCursor = null;
            Cursor = restoreCursor;

            foreach (Form mdiChild in ((IMdiWindowLayoutHost)this).GetMdiChildren())
            {
                if (mdiChild != null && !mdiChild.IsDisposed)
                    mdiChild.Cursor = restoreCursor;
            }
        }

        internal void WaitCursor()
        {
            if (Cursor != Cursors.WaitCursor && pastCursor == null)
                pastCursor = Cursor;

            Cursor = Cursors.WaitCursor;
            foreach (Form mdiChild in ((IMdiWindowLayoutHost)this).GetMdiChildren())
            {
                if (mdiChild != null && !mdiChild.IsDisposed)
                    mdiChild.Cursor = Cursors.WaitCursor;
            }
        }

        internal void DefaultCursor()
        {
            pastCursor = null;
            Cursor = Cursors.Default;

            foreach (Form mdiChild in ((IMdiWindowLayoutHost)this).GetMdiChildren())
            {
                if (mdiChild != null && !mdiChild.IsDisposed)
                    mdiChild.Cursor = Cursors.Default;
            }
        }

        public Cursor LastCursor
        {
            get { return pastCursor; }
        }

        internal static void ShowStepMessage(string message)
        {
            if (MainManager.showStepMessages)
                MessageBox.Show(message);
        }

        public MainFormNew()
        {
            try
            {
                MainManager.ShowStepMessage("MainPage Constructor Enter");
                mainPageInstance = this;
                ShowStepMessage("MainPage InitializeComponent Enter");
                InitializeComponent();

                nativeMainMenuStrip = NativeMainMenuBuilder.Build(
                    ResolveNativeMenuHandler,
                    out nativeMainMenuItems,
                    imageListFile,
                    imageListEdit,
                    imageListBuild,
                    imageListView,
                    imageListViewToolbars,
                    imageListHelp);
                var nativeToolStrips = NativeToolbarBuilder.Build(
                    ResolveNativeMenuHandler,
                    out nativeToolbarItems,
                    imageListFile,
                    imageListEdit,
                    imageListBuild,
                    imageListView,
                    imageListViewToolbars,
                    imageListHelp);
                nativeToolbarPanel = new ToolStripPanel
                {
                    Name = "nativeToolbarPanel",
                    Dock = DockStyle.Top,
                    Orientation = Orientation.Horizontal,
                    AutoSize = true
                };
                // Present the legacy command groups on one clean horizontal row.
                // Keep each command's original handler and image, but merge the groups
                // into a single overflow-enabled native ToolStrip.
                var unifiedToolbar = new ToolStrip
                {
                    Name = "nativeUnifiedToolbar",
                    GripStyle = ToolStripGripStyle.Hidden,
                    LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow,
                    ImageScalingSize = new Size(20, 20),
                    ShowItemToolTips = true,
                    Stretch = false
                };
                foreach (var sourceStrip in nativeToolStrips)
                {
                    if (unifiedToolbar.Items.Count > 0 && sourceStrip.Items.Count > 0)
                        unifiedToolbar.Items.Add(new ToolStripSeparator());
                    while (sourceStrip.Items.Count > 0)
                    {
                        ToolStripItem commandItem = sourceStrip.Items[0];
                        sourceStrip.Items.RemoveAt(0);
                        unifiedToolbar.Items.Add(commandItem);
                    }
                    sourceStrip.Dispose();
                }
                nativeToolbarPanel.Join(unifiedToolbar);

                MainMenuStrip = nativeMainMenuStrip;
                Controls.Add(nativeToolbarPanel);
                Controls.Add(nativeMainMenuStrip);
                nativeMainMenuStrip.BringToFront();

                // All nine tool panes are hosted by NativeDockPanelHost.

                nativeDockPanelHost = new NativeDockPanelHost(this, new[]
                {
                    new NativeDockPaneDefinition(projectExplorer1, "Project Explorer", false, true, true),
                    new NativeDockPaneDefinition(pceToolbox1, "Toolbox", false, true),
                    new NativeDockPaneDefinition(pcePropertyGrid1, "Property Grid", false, true, true),
                    new NativeDockPaneDefinition(variableBrowser1, "Variable Browser", false, true),
                    new NativeDockPaneDefinition(overviewUI1, "Overview", false, true),
                    new NativeDockPaneDefinition(debuggingFbdInstanceWindow1, "Debugging FBD Instance", false, false),
                    new NativeDockPaneDefinition(_outputView, "Output", true, true),
                    new NativeDockPaneDefinition(errorlistView1, "Errors", true, true),
                    new NativeDockPaneDefinition(pnlSearchResult, "Search", true, false)
                });

                SetMainManagerControls();
                pcePropertyGrid1.PropertyValueChanged += MainManager.propertyGrid_PropertyValueChanged;
                SetNativeCommandEnabled("biExportToExcel", MainManager.CurrentProject != null);
                SetNativeCommandEnabled("biImportFromExcel", MainManager.CurrentProject != null);
                SetNativeCommandEnabled("biPrint", false);
                
                MainManager.ShowStepMessage("MainPage InitializeComponent Leave");

                SetNativeDocumentHost(new NativeDocumentHost(MainManager.DesktopManager.DocumentLayout));
              
                Closing += MainForm_Closing;
                Closed += MainPage_Closed;
                FormClosed += MainFormNew_FormClosed;

#region [ Inserted from MainPage ]

                Application.DoEvents();
                CheckForIllegalCrossThreadCalls = false; // Siadati
                Application.DoEvents();
                SplashScreen.SetStatus("Initializing ...");
                Application.DoEvents();
                Activate();
                Application.DoEvents();
                SplashScreen.SetStatus("Finalizing ...");
                Application.DoEvents();


                ShowStepMessage("MainPage OpenGrammer Enter");
                MainManager.Instance.OpenGrammar();
                ShowStepMessage("MainPage OpenGrammer Leave");
                Application.DoEvents();

#endregion

                MainManager.ErrorManager = new Error.ErrorManager(MainManager.ErrorlistView1);
                MainManager.ErrorlistView1.ErrorManager = MainManager.ErrorManager;


                MainOutputManager.Instance.UpdateOutputContextMenu();
               

                mainHelpProvider.HelpNamespace = Configs.HelpPath;
                mainHelpProvider.SetShowHelp(this, true);


                // Native WinForms toolbars use plain Undo/Redo buttons; the old Syncfusion history-list setup is obsolete.

                MainManager.Instance.RefreshDialogDefpathes();
                MainManager.InitDirectory = MainManager.getInitPathFromRegistry();

            }
            catch (Exception e)
            {
                MessageBox.Show(e.ToString(), "Main Page Constructor", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        public bool getControlDockState(Control c)
        {
            return ((IDockPanelLayoutHost)this).IsControlFloating(c);
        }
        public bool getControlVisibilityState(Control c)
        {
            return ((IDockPanelLayoutHost)this).GetControlVisibility(c);
        }

        void IDockPanelLayoutHost.DisableDocking(Control control)
        {
            nativeDockPanelHost.DisableDocking(control);
        }

        bool IDockPanelLayoutHost.IsControlFloating(Control control)
        {
            return nativeDockPanelHost.IsControlFloating(control);
        }

        bool IDockPanelLayoutHost.GetControlVisibility(Control control)
        {
            return nativeDockPanelHost.GetControlVisibility(control);
        }

        void IDockPanelLayoutHost.SetControlVisibility(Control control, bool visible)
        {
            nativeDockPanelHost.SetControlVisibility(control, visible);
        }

        void IDockPanelLayoutHost.LockDockPanelsUpdate()
        {
            nativeDockPanelHost.LockDockPanelsUpdate();
        }

        void IMdiWindowLayoutHost.RestoreTabGroupStates()
        {
            if (nativeDocumentHost == null)
                return;

            // DocumentGroupLayoutModel is the source of truth for native group topology.
            // Its restore notifications rebuild the native split/tab tree.
            nativeDocumentHost.RefreshLayout();
        }

        void IDockPanelLayoutHost.SaveDockLayout(string stateName)
        {
            nativeDockPanelHost.SaveDockLayout(stateName);
        }

        void IDockPanelLayoutHost.LoadDockLayout(string stateName)
        {
            nativeDockPanelHost.LoadDockLayout(stateName);
        }

        void IMdiWindowLayoutHost.SetDockingVisualStyle(DockingHostVisualStyle style)
        {
            nativeDockPanelHost.SetDockingVisualStyle(style);
            if (nativeDocumentHost != null)
            {
                var nativeStyle = style == DockingHostVisualStyle.Office2003
                    ? NativeDocumentVisualStyle.Office2003
                    : style == DockingHostVisualStyle.Office2007
                        ? NativeDocumentVisualStyle.Office2007
                        : NativeDocumentVisualStyle.Vs2005;
                nativeDocumentHost.SetDockingVisualStyle(nativeStyle);
            }

        }

        void IDockPanelLayoutHost.SetDockingOffice2007Theme(DockingHostOffice2007Theme theme)
        {
            nativeDockPanelHost.SetDockingOffice2007Theme(theme);
            if (nativeDocumentHost != null)
            {
                var nativeTheme = theme == DockingHostOffice2007Theme.Blue
                    ? NativeDocumentOffice2007Theme.Blue
                    : theme == DockingHostOffice2007Theme.Black
                        ? NativeDocumentOffice2007Theme.Black
                        : NativeDocumentOffice2007Theme.Silver;
                nativeDocumentHost.SetDockingOffice2007Theme(nativeTheme);
            }
        }

        void IMdiWindowLayoutHost.SelectMdiChildMenuItem(Form activeChild)
        {
            var nativeWindowMenu = nativeMainMenuItems["pbiWindow"];

            for (var i = nativeWindowMenu.DropDownItems.Count - 1; i >= 0; i--)
            {
                var existing = nativeWindowMenu.DropDownItems[i];
                if (existing.Tag is Form)
                {
                    nativeWindowMenu.DropDownItems.RemoveAt(i);
                    existing.Dispose();
                }
            }

            foreach (Form mdiChild in ((IMdiWindowLayoutHost)this).GetMdiChildren())
            {
                var document = mdiChild;
                var documentItem = new ToolStripMenuItem(document.Text)
                {
                    Tag = document,
                    Checked = ReferenceEquals(document, activeChild)
                };
                documentItem.Click += (sender, args) =>
                {
                    var selectedDocument = ((ToolStripMenuItem)sender).Tag as Form;
                    if (selectedDocument != null && !selectedDocument.IsDisposed)
                        ((IMdiWindowLayoutHost)this).SelectMdiChildTab(selectedDocument);
                };
                nativeWindowMenu.DropDownItems.Add(documentItem);
            }

        }

        void IDockPanelLayoutHost.LoadDefaultDockLayout(string stateName)
        {
            nativeDockPanelHost.LoadDefaultDockLayout(stateName);
        }

        void IDockPanelLayoutHost.FloatAllDockControls()
        {
            nativeDockPanelHost.FloatAllDockControls();
        }


        public void InitReportControlElements()
        {
           
        }

        private EventHandler ResolveNativeMenuHandler(string handlerName)
        {
            var method = GetType().GetMethod(handlerName, BindingFlags.Instance | BindingFlags.NonPublic);
            if (method == null)
                throw new InvalidOperationException("Native menu handler was not found: " + handlerName);

            return (EventHandler)Delegate.CreateDelegate(typeof(EventHandler), this, method);
        }

        private void SetNativeCommandEnabled(string key, bool enabled)
        {
            ToolStripMenuItem menuItem;
            if (nativeMainMenuItems != null && nativeMainMenuItems.TryGetValue(key, out menuItem))
                menuItem.Enabled = enabled;

            ToolStripItem toolbarItem;
            if (nativeToolbarItems != null && nativeToolbarItems.TryGetValue(key, out toolbarItem))
                toolbarItem.Enabled = enabled;
        }

        private void SetNativeCommandVisible(string key, bool visible)
        {
            ToolStripMenuItem menuItem;
            if (nativeMainMenuItems != null && nativeMainMenuItems.TryGetValue(key, out menuItem))
                menuItem.Visible = visible;

            ToolStripItem toolbarItem;
            if (nativeToolbarItems != null && nativeToolbarItems.TryGetValue(key, out toolbarItem))
                toolbarItem.Visible = visible;
        }

        private void SetMainManagerControls()
        {
            MainManager.SetExportToExcelEnabled = enabled =>
            {
                SetNativeCommandEnabled("biExportToExcel", enabled);
            };
            MainManager.SetImportFromExcelEnabled = enabled =>
            {
                SetNativeCommandEnabled("biImportFromExcel", enabled);
            };
            MainManager.OpenFileDialog = openFileDialog;
            MainManager.SaveFileDialog = saveFileDialog;
            MainManager.Instance.SetSaveEnabled = enabled =>
            {
                SetNativeCommandEnabled("biSaveProject", enabled);
            };
            MainManager.Instance.SetSaveAsEnabled = enabled =>
            {
                SetNativeCommandEnabled("biSaveAs", enabled);
            };
            MainManager.Instance.SetPrintEnabled = enabled =>
            {
                SetNativeCommandEnabled("biPrint", enabled);
            };
            MainManager.SetBuildProjectEnabled = enabled =>
            {
                SetNativeCommandEnabled("biBuildProject", enabled);
            };
            MainManager.Instance.SetRebuildProjectEnabled = enabled =>
            {
                SetNativeCommandEnabled("biRebuildProject", enabled);
            };
            MainManager.Instance.SetCheckPageEnabled = enabled =>
            {
                SetNativeCommandEnabled("biCheckPage", enabled);
            };
            MainManager.Instance.SetCopyEnabled = enabled =>
            {
                SetNativeCommandEnabled("biCopy", enabled);
            };
            MainManager.Instance.SetPasteEnabled = enabled =>
            {
                SetNativeCommandEnabled("biPaste", enabled);
            };
            MainManager.Instance.SetCloseProjectEnabled = enabled =>
            {
                SetNativeCommandEnabled("biCloseProject", enabled);
            };
            MainManager.Instance.SetCancelLoadProjectVisible = visible =>
            {
                SetNativeCommandVisible("biCancelLoadProject", visible);
            };
            MainManager.Instance.SetCloseCurrentPageEnabled = enabled =>
            {
                SetNativeCommandEnabled("biCloseCurrentPage", enabled);
            };
            MainManager.Instance.SetOpenLocalProjectEnabled = enabled =>
            {
                SetNativeCommandEnabled("biOpenLocalProject", enabled);
            };
            MainManager.Instance.SetNewProjectEnabled = enabled =>
            {
                SetNativeCommandEnabled("biNewProject", enabled);
            };
            MainManager.WindowLayoutHost = this;
            MainManager.DockPanelHost = this;
            MainManager.variableBrowser1 = variableBrowser1;
            MainManager.OverviewUI = overviewUI1;
            MainManager.ErrorlistView1 = errorlistView1;
            MainManager.Instance.ProjectExplorerTree = projectExplorer1;
            MainManager.PropertyGrid = pcePropertyGrid1;
            MainManager.SearchResultControl = searchResultControl1;
            MainManager.variableBrowser1 = variableBrowser1;
            MainManager.OutputView = _outputView;
            MainManager.ToolBox = pceToolbox1;
            MainManager.ProgressBar = progressBarAdv1;
            MainManager.StsCurrentUser = statusBarAdvPanel1;
            MainManager.StsProjectName = statusBarAdvPanel2;
            MainManager.StsProgramStatus = statusBarAdvPanel3;
            MainManager.StsProgramSubStatus = statusBarAdvPanel4;
            MainManager.Instance.debuggingFbdInstanceWindow1 = debuggingFbdInstanceWindow1;
        }

        private static void MainPage_Closed(object sender, EventArgs e)
        {
            MainManager.Instance.DoMainPageClosed();
        }

        private void MainForm_Closing(object sender, CancelEventArgs e)
        {
            MainManager.DoBeforeClosing(sender, e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0010/*WM_CLOSE*/)
            {
                try
                {
                    DesktopManager.Instance.SaveDocumentLayoutState();
                    nativeDockPanelHost.SaveDockLayout("PCEDockingState");
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }


            }
            base.WndProc(ref m);
        }

        public static MainFormNew Instance
        {
            get
            {
                if (mainPageInstance == null)
                    mainPageInstance = new MainFormNew();
                return mainPageInstance;
            }
        }


        private void newMainForm_Load(object sender, EventArgs e)
        {
            Main.Migrate.MainManager.DoBeforeMainFormLoad();
        }

   
        public Project.Project CurrentProject
        {
            get { return MainManager.CurrentProject; }
            set { MainManager.CurrentProject = value; }
        }

#region [ Output Event Handler ]

        internal static void WriteTextToOutput(string s)
        {
            MainOutputManager.Instance.WriteTextToOutput(s);
             }

#endregion
        
        bool IMdiWindowLayoutHost.CanCreateHorizontalTabGroup()
        {
            if (nativeDocumentHost != null)
            {
                Form activeDocument = nativeDocumentHost.ActiveDocument;
                return activeDocument != null && nativeDocumentHost.CanCreateHorizontalGroup(activeDocument);
            }

            return false;
        }

        void IMdiWindowLayoutHost.CreateHorizontalTabGroup()
        {
            if (nativeDocumentHost != null)
            {
                Form activeDocument = nativeDocumentHost.ActiveDocument;
                if (activeDocument != null)
                    nativeDocumentHost.CreateNewHorizontalGroup(activeDocument);
                return;
            }


        }

        bool IMdiWindowLayoutHost.CanCreateVerticalTabGroup()
        {
            if (nativeDocumentHost != null)
            {
                Form activeDocument = nativeDocumentHost.ActiveDocument;
                return activeDocument != null && nativeDocumentHost.CanCreateVerticalGroup(activeDocument);
            }

            return false;
        }

        void IMdiWindowLayoutHost.CreateVerticalTabGroup()
        {
            if (nativeDocumentHost != null)
            {
                Form activeDocument = nativeDocumentHost.ActiveDocument;
                if (activeDocument != null)
                    nativeDocumentHost.CreateNewVerticalGroup(activeDocument);
                return;
            }


        }

        void IMdiWindowLayoutHost.DetachFromMdiContainer(bool preserveWindowState)
        {
            // Native documents are embedded in the dedicated MDI-client surface;
            // the former tab manager must not detach or reparent them.
            if (nativeDocumentHost != null)
                return;


        }

        void IMdiWindowLayoutHost.AttachToMdiContainer()
        {
            if (nativeDocumentHost != null)
            {
                nativeDocumentHost.BringToFront();
                return;
            }


        }

        void IMdiWindowLayoutHost.LayoutMdi(MdiLayout layout)
        {
            this.LayoutMdi(layout);
        }

        Form[] IMdiWindowLayoutHost.GetMdiChildren()
        {
            return nativeDocumentHost != null ? nativeDocumentHost.GetDocuments() : new Form[0];
        }

        void IMdiWindowLayoutHost.HostMdiChild(Form child)
        {
            if (child == null)
                throw new ArgumentNullException("child");
            if (nativeDocumentHost == null)
                throw new InvalidOperationException("The native document host is not active.");
            if (nativeDocumentHost.ContainsDocument(child))
            {
                nativeDocumentHost.SelectDocument(child);
                return;
            }

            nativeDocumentHost.AddDocument(child);
        }

        Form IMdiWindowLayoutHost.GetMainWindowForm()
        {
            return this;
        }

        Form IMdiWindowLayoutHost.GetActiveMdiChild()
        {
            return nativeDocumentHost != null
                ? nativeDocumentHost.ActiveDocument
                : this.ActiveMdiChild;
        }

        Cursor IMdiWindowLayoutHost.GetCursor()
        {
            return this.Cursor;
        }

        void IMdiWindowLayoutHost.SetCursor(Cursor cursor)
        {
            this.Cursor = cursor;
        }

        void IMdiWindowLayoutHost.PulseMainWindowTopMost()
        {
            var wasTopMost = this.TopMost;
            this.TopMost = true;
            this.TopMost = wasTopMost;
        }

        void IMdiWindowLayoutHost.ActivateMainWindow()
        {
            this.TopMost = true;
            this.Focus();
            this.BringToFront();
            this.TopMost = false;
            this.Activate();
        }

        void IMdiWindowLayoutHost.SetMainWindowEnabled(bool enabled)
        {
            this.Enabled = enabled;
        }

        void IMdiWindowLayoutHost.SetMainWindowText(string text)
        {
            this.Text = text;
        }

        void IMdiWindowLayoutHost.RefreshMainWindow()
        {
            this.Refresh();
        }

        void IMdiWindowLayoutHost.SuspendMainWindowLayout()
        {
            this.SuspendLayout();
        }

        void IMdiWindowLayoutHost.ResumeMainWindowLayout(bool performLayout)
        {
            this.ResumeLayout(performLayout);
        }

        void IMdiWindowLayoutHost.PastCursor()
        {
            PastCursor();
        }

        void IMdiWindowLayoutHost.WaitCursor()
        {
            WaitCursor();
        }

        void IMdiWindowLayoutHost.DefaultCursor()
        {
            DefaultCursor();
        }

        Cursor IMdiWindowLayoutHost.GetLastCursor()
        {
            return LastCursor;
        }

        bool IMdiWindowLayoutHost.IsMainWindowInvokeRequired()
        {
            return this.InvokeRequired;
        }

        IAsyncResult IMdiWindowLayoutHost.BeginInvokeOnMainWindow(Delegate method, params object[] args)
        {
            return this.BeginInvoke(method, args);
        }

        object IMdiWindowLayoutHost.InvokeOnMainWindow(Delegate method, params object[] args)
        {
            return this.Invoke(method, args);
        }

        void IMdiWindowLayoutHost.CloseMainWindow()
        {
            this.Close();
        }

        void IMdiWindowLayoutHost.SetMainWindowState(FormWindowState state)
        {
            this.WindowState = state;
        }

        bool IMdiWindowLayoutHost.IsNativeDocumentHostActive
        {
            get { return nativeDocumentHost != null; }
        }

        // NativeDocumentHost.ActiveDocumentChanged uses the same document refresh
        // pipeline as WinForms MdiChildActivate, without pretending an embedded Form
        // is an MDI child.
        internal void NativeDocumentHost_ActiveDocumentChanged(object sender, EventArgs e)
        {
            MainManager.Instance.OnMdiChildActivate(sender, e);
        }

        // The MDI client is a special WinForms control and accepts only MDI child Forms.
        // NativeDocumentHost is a UserControl, so it must be layered over the MDI client
        // in the main form's control collection, using the MDI client's current bounds.
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (nativeDocumentHost != null)
                SetNativeDocumentHost(nativeDocumentHost);
        }

        private void NativeDocumentHostOwner_Resize(object sender, EventArgs e)
        {
            if (nativeDocumentHost == null || nativeDocumentHost.IsDisposed)
                return;

            foreach (Control control in Controls)
            {
                if (control is MdiClient)
                {
                    nativeDocumentHost.Bounds = control.Bounds;
                    break;
                }
            }

            nativeDocumentHost.BringToFront();
            if (nativeDockPanelHost != null)
                nativeDockPanelHost.BringPanesToFront();
            if (nativeToolbarPanel != null)
                nativeToolbarPanel.BringToFront();
            if (nativeMainMenuStrip != null)
                nativeMainMenuStrip.BringToFront();
        }

        // Keep the native host's event subscription paired with its ownership by this form.
        internal void SetNativeDocumentHost(NativeDocumentHost host)
        {
            if (nativeDocumentHost != null)
            {
                nativeDocumentHost.ActiveDocumentChanged -= NativeDocumentHost_ActiveDocumentChanged;
                Resize -= NativeDocumentHostOwner_Resize;
                foreach (Control control in Controls)
                {
                    if (control is MdiClient)
                    {
                        control.SizeChanged -= NativeDocumentHostOwner_Resize;
                        break;
                    }
                }
                if (nativeDocumentHost.Parent != null)
                    nativeDocumentHost.Parent.Controls.Remove(nativeDocumentHost);
            }

            nativeDocumentHost = host;

            if (nativeDocumentHost != null)
            {
                nativeDocumentHost.ActiveDocumentChanged += NativeDocumentHost_ActiveDocumentChanged;
                Control mdiClient = null;
                foreach (Control control in Controls)
                {
                    if (control is MdiClient)
                    {
                        mdiClient = control;
                        break;
                    }
                }

                if (mdiClient == null)
                    throw new InvalidOperationException("The main form does not contain an MDI client.");

                nativeDocumentHost.Dock = DockStyle.None;
                nativeDocumentHost.Bounds = mdiClient.Bounds;
                if (nativeDocumentHost.Parent != this)
                    Controls.Add(nativeDocumentHost);

                Resize -= NativeDocumentHostOwner_Resize;
                Resize += NativeDocumentHostOwner_Resize;
                mdiClient.SizeChanged -= NativeDocumentHostOwner_Resize;
                mdiClient.SizeChanged += NativeDocumentHostOwner_Resize;
                NativeDocumentHostOwner_Resize(this, EventArgs.Empty);
            }
        }

        void IMdiWindowLayoutHost.SubscribeMdiChildActivate(EventHandler handler)
        {
            this.MdiChildActivate += handler;
        }

        void IMdiWindowLayoutHost.ActivateMainWindowNormally()
        {
            this.Activate();
        }

        void IMdiWindowLayoutHost.SetMainWindowIcon(Icon icon)
        {
            this.Icon = icon;
        }

        bool IMdiWindowLayoutHost.CloseMdiChild(Form child)
        {
            if (child == null)
                return false;

            if (nativeDocumentHost != null)
            {
                if (!nativeDocumentHost.ContainsDocument(child))
                    return false;

                // Preserve the host contract's "request accepted" result even when
                // FormClosing cancels the close and the document remains hosted.
                nativeDocumentHost.RequestDocumentClose(child);
                return true;
            }

            foreach (Form mdiChild in ((IMdiWindowLayoutHost)this).GetMdiChildren())
            {
                if (mdiChild == child)
                {
                    // Form.Close owns the normal WinForms closing/disposal lifecycle.
                    // Do not call Dispose explicitly: FormClosing handlers may cancel
                    // the close (for example, when an editor has unsaved changes).
                    mdiChild.Close();
                    return true;
                }
            }

            return false;
        }

        bool IMdiWindowLayoutHost.CloseAllMdiChildren()
        {
            if (nativeDocumentHost != null)
                return nativeDocumentHost.CloseAllDocuments();

            Form[] mdiChildren = ((IMdiWindowLayoutHost)this).GetMdiChildren();
            foreach (Form child in mdiChildren)
            {
                if (child != null && !child.IsDisposed)
                    child.Close();
            }

            return System.Array.TrueForAll(mdiChildren, child => child == null || child.IsDisposed);
        }

        void IMdiWindowLayoutHost.SelectMdiChildTab(Form child)
        {
            if (child == null || child.IsDisposed)
                return;

            if (nativeDocumentHost != null)
            {
                if (nativeDocumentHost.ContainsDocument(child))
                    nativeDocumentHost.SelectDocument(child);
                return;
            }

            if (child.MdiParent != this)
                return;

            // Activate the actual MDI child instead of resolving its tab by caption.
            // Captions are not unique (and may contain the unsaved marker), while the
            // MDI manager already owns the mapping between each child and its tab/group.
            child.Activate();
        }

        private void biOpenLocalProject_Click(object sender, EventArgs e)
        {
            MainManager.OpenProjectDialog();
        }

        private void biCloseCurrentPage_Click(object sender, EventArgs e)
        {
            MainManager.CloseProject();
        }

        private void biCloseProject_Click(object sender, EventArgs e)
        {
            MainManager.CloseProject();
        }

        private void biCancelLoadProject_Click(object sender, EventArgs e)
        {
            MainManager.DoCancelLoadProject();
        }

        private void biSaveAll_Click(object sender, EventArgs e)
        {
            MainManager.SaveAsDialog();
        }
        private void biPrint_Click(object sender, EventArgs e)
        {
            MainManager.PrintDialog();
        }
        private void biUndo_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoBiUndoClick(sender, e);
        }

        private void biRedo_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoBiRedoClicked(sender, e);
        }

        private void biCut_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoCutBarItemClicked();
        }

        private void biCopy_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoCopyBarItemClicked();
        }

        private void biPaste_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoPasteBarItemClicked();
        }

        private void biDelete_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoDeleteBarItemClicked();
        }

        private void biFind_Click(object sender, EventArgs e)
        {
            MainManager.Instance.FindDialog();
        }

        private void biFindNext_Click(object sender, EventArgs e)
        {
            searchResultControl1.showNextItem();
        }

        private void biReplace_Click(object sender, EventArgs e)
        {
        }

        private void biSelect_Click(object sender, EventArgs e)
        {
            MainManager.Instance.SetSelectMode();
        }

        private void biZoomin_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoZoomIn();
        }

        private void biSelectArea_Click(object sender, EventArgs e)
        {
            MainManager.Instance.SetSelectRegionMode();
        }

        private void biSelectPointer_Click(object sender, EventArgs e)
        {
            MainManager.Instance.selectPointerItemInAllTabs();
        }

        private void biSelectAll_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoSelectAllCurrentPage();
        }

        private void biViewToolbox_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoViewToolboxClicked();
        }

        private void biViewPropertyGrid_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoViewProprtyGridClicked();
        }

      

        private void biCheckPage_Click(object sender, EventArgs e)
        {
            MainManager.Instance.CheckCurrentPage(true);
        }

       

        private void biBuildProject_Click(object sender, EventArgs e)
        {
            MainManager.Instance.BuildProject();
        }

        private void biRebuildProject_Click(object sender, EventArgs e)
        {
            MainManager.Instance.RebuildProject();

        }
        

        private void biExportToExcel_Click(object sender, EventArgs e)
        {
           
            MainManager.Instance.DoExportAllProjectToExcel();

        }

        private void biImportFromExcel_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoImportAllProjectFromExcel();
        }

        private void biExportDALInfo_Click(object sender, EventArgs e)
        {
        }

        private void biWindowCascade_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoOnBarClick(WindowCascadeCommandId);
        }

        private void biWindowTileHorizental_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoOnBarClick(WindowTileHorizontalCommandId);
        }

        private void biAbout_Click(object sender, EventArgs e)
        {
            About.Aboutdlg about = new About.Aboutdlg();
            about.Show();
        }

        private void biCloseAllWindows_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoOnBarClick(WindowCloseAllCommandId);
        }

        private void biWindowTileVertical_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoOnBarClick(WindowTileVerticalCommandId);
        }

   
        private void biNewProject_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biNewProject_Click");
            MainManager.DoNewProjectClicked();
        }

        private void biSaveProject_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biSaveProject_Click");
            MainManager.SaveProject(true);
        }

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool SetForegroundWindow(IntPtr hwnd);

      

        private void biViewProjectExplorer_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biViewProjectExplorer_Click");
            MainManager.ShowControl(projectExplorer1);
        }

        private void biViewVariableBrowser_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biViewVariableBrowser_Click");
            MainManager.ShowControl(variableBrowser1);
        }

        private void biViewErrorlist_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biViewErrorlist_Click");
            MainManager.ShowControl(errorlistView1);
        }

        private void biViewOutput_Click(object sender, EventArgs e)
        {
            MainManager.WriteInfo("biViewOutput_Click");
            MainManager.ShowControl(_outputView);
        }


        private void biZoomout_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoZoomOut();
        }

        private void MainFormNew_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.Cancel)
                return;

            // The legacy PageClosing handler skips its per-document save checks when
            // WinForms closes MDI children as part of parent shutdown. The native host
            // closes embedded Forms explicitly, so preserve that same boundary with a
            // narrowly scoped state that is visible only during this close snapshot.
            closingDocumentsForMainWindowShutdown = true;
            try
            {
                if (!DoMainPageClosing())
                    e.Cancel = true;
            }
            finally
            {
                closingDocumentsForMainWindowShutdown = false;
            }
        }

        private void MainFormNew_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (nativeDocumentHost != null)
            {
                NativeDocumentHost host = nativeDocumentHost;
                SetNativeDocumentHost(null);
                host.Dispose();
            }

            if (nativeDockPanelHost != null)
            {
                nativeDockPanelHost.Dispose();
                nativeDockPanelHost = null;
            }

            if (ReferenceEquals(MainManager.DockPanelHost, this))
                MainManager.DockPanelHost = null;
            if (ReferenceEquals(MainManager.WindowLayoutHost, this))
                MainManager.WindowLayoutHost = null;
        }

        private bool DoMainPageClosing()
        {
            MainManager.DoSaveEventLogger();
            DesktopManager.Instance.SuspendDocumentLayoutPersistence();
            try
            {
                // Capture the application documents before detaching the tab manager.
                // Detach can change the manager's internal child collection, so shutdown
                // must close a stable snapshot of the original document Forms.
                if (nativeDocumentHost != null && !nativeDocumentHost.CloseAllDocuments())
                {
                    DesktopManager.Instance.ResumeDocumentLayoutPersistence();
                    DesktopManager.Instance.SaveDocumentLayoutState();
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                DesktopManager.Instance.ResumeDocumentLayoutPersistence();
                DesktopManager.Instance.SaveDocumentLayoutState();
                return false;
            }
        }

        private void biFileExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void biResetLayout_Click(object sender, EventArgs e)
        {
            MainManager.DoResetLayout();
      }

        private void biViewSearchResults_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoViewSearchResultClicked();
        }


        private void biHelpIndex_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, Configs.HelpPath, HelpNavigator.Index);
        }
        private void biHelp_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, Configs.HelpPath, HelpNavigator.TableOfContents);
        }

        private void biHelpSearch_Click(object sender, EventArgs e)
        {
            Help.ShowHelp(this, Configs.HelpPath, HelpNavigator.Topic);
        }

        

        private void biTabbedMDI_Click(object sender, EventArgs e)
        {
            MainManager.Instance.DoOnBarClick(WindowTabbedMdiCommandId);
        }


        private void biVewOverview_Click(object sender, EventArgs e)
        {
            MainManager.DoViewOverviewClicked();
        }
      


        private void OnSelectedNodeUpdated(object sender)
        {
            if (MainManager.PropertyGrid.InvokeRequired)
                MainManager.PropertyGrid.Invoke(new Action(() => MainManager.PropertyGrid.Refresh()));
            else
                MainManager.PropertyGrid.Refresh();
        }

     

    }
}
