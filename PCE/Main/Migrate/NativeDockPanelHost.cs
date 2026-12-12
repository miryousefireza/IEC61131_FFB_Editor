using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;

namespace DXS.PCE.Main.Migrate
{
    internal sealed class NativeDockPaneDefinition
    {
        public NativeDockPaneDefinition(Control control, string title, bool bottomGroup, bool defaultVisible, bool rightGroup = false)
        {
            Control = control;
            Title = title;
            BottomGroup = bottomGroup;
            RightGroup = rightGroup;
            DefaultVisible = defaultVisible;
        }

        public Control Control { get; private set; }
        public string Title { get; private set; }
        public bool BottomGroup { get; private set; }
        public bool RightGroup { get; private set; }
        public bool DefaultVisible { get; private set; }
    }

    /// <summary>
    /// Native WinForms host for the legacy tool panes. Document MDI remains owned by MainFormNew.
    /// The host reparents the existing controls; it never creates replacement editor/tool controls.
    /// </summary>
    internal sealed class NativeDockPanelHost
    {
        private sealed class Pane
        {
            public Control Control;
            public string Title;
            public bool BottomGroup;
            public bool RightGroup;
            public bool DefaultVisible;
            public bool Visible;
            public bool CanFloat = true;
            public TabPage Page;
            public Form FloatingForm;
            public Rectangle FloatingBounds;
        }

        private readonly Form _owner;
        private readonly MdiClient _mdiClient;
        private readonly Rectangle _mdiClientBaseBounds;
        private readonly TabControl _sideTabs;
        private readonly TabControl _rightTabs;
        private readonly TabControl _bottomTabs;
        private readonly Panel _leftSplitter;
        private readonly Panel _rightSplitter;
        private readonly Panel _bottomSplitter;
        private readonly List<Pane> _panes = new List<Pane>();
        private readonly ContextMenuStrip _paneMenu = new ContextMenuStrip();
        private Pane _contextPane;
        private bool _suppressNotifications;
        private bool _disposed;
        private int _sideWidth = 280;
        private int _rightWidth = 320;
        private int _bottomHeight = 210;
        private const int SplitterThickness = 6;
        private Panel _dragSplitter;
        private Point _dragOrigin;
        private int _dragStartValue;
        private string _dragKind;
        private Pane _dragPane;
        private Point _tabDragStart;

        public NativeDockPanelHost(Form owner, IEnumerable<NativeDockPaneDefinition> definitions)
        {
            if (owner == null) throw new ArgumentNullException("owner");
            if (definitions == null) throw new ArgumentNullException("definitions");

            _owner = owner;
            _mdiClient = FindMdiClient(owner);
            if (_mdiClient == null)
                throw new InvalidOperationException("The main form does not contain an MDI client.");

            _mdiClientBaseBounds = _mdiClient.Bounds;
            _mdiClient.Dock = DockStyle.None;

            _sideTabs = CreateTabControl();
            _rightTabs = CreateTabControl();
            _bottomTabs = CreateTabControl();
            _leftSplitter = CreateSplitter("Left");
            _rightSplitter = CreateSplitter("Right");
            _bottomSplitter = CreateSplitter("Bottom");
            _sideTabs.Alignment = TabAlignment.Top;
            _rightTabs.Alignment = TabAlignment.Top;
            _bottomTabs.Alignment = TabAlignment.Top;

            BuildContextMenu();
            _sideTabs.ContextMenuStrip = _paneMenu;
            _rightTabs.ContextMenuStrip = _paneMenu;
            _bottomTabs.ContextMenuStrip = _paneMenu;
            _sideTabs.MouseDoubleClick += TabControl_MouseDoubleClick;
            _rightTabs.MouseDoubleClick += TabControl_MouseDoubleClick;
            _bottomTabs.MouseDoubleClick += TabControl_MouseDoubleClick;

            foreach (NativeDockPaneDefinition definition in definitions)
                AddPane(definition);

            _owner.Controls.Add(_sideTabs);
            _owner.Controls.Add(_rightTabs);
            _owner.Controls.Add(_bottomTabs);
            _owner.Controls.Add(_leftSplitter);
            _owner.Controls.Add(_rightSplitter);
            _owner.Controls.Add(_bottomSplitter);
            _owner.Resize += Owner_Resize;
            LayoutPanes();
        }

        private static MdiClient FindMdiClient(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                MdiClient mdiClient = child as MdiClient;
                if (mdiClient != null) return mdiClient;
            }
            return null;
        }

        private TabControl CreateTabControl()
        {
            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.None;
            tabs.Visible = false;
            tabs.Multiline = false;
            tabs.HotTrack = true;
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.SizeMode = TabSizeMode.Fixed;
            tabs.ItemSize = new Size(132, 30);
            tabs.Padding = new Point(14, 5);
            tabs.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            tabs.DrawItem += DrawModernTab;
            tabs.AllowDrop = true;
            tabs.MouseDown += DockTabs_MouseDown;
            tabs.MouseMove += DockTabs_MouseMove;
            tabs.MouseUp += delegate { _dragPane = null; };
            tabs.DragEnter += DockTabs_DragEnter;
            tabs.DragDrop += DockTabs_DragDrop;
            return tabs;
        }

        private Panel CreateSplitter(string kind)
        {
            var splitter = new Panel
            {
                Name = "native" + kind + "DockSplitter",
                BackColor = Color.FromArgb(218, 224, 232),
                Cursor = kind == "Bottom" ? Cursors.HSplit : Cursors.VSplit,
                Visible = false
            };
            splitter.MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button != MouseButtons.Left) return;
                _dragSplitter = splitter;
                _dragKind = kind;
                _dragOrigin = _owner.PointToClient(Control.MousePosition);
                _dragStartValue = kind == "Left" ? _sideWidth :
                    kind == "Right" ? _rightWidth : _bottomHeight;
                splitter.Capture = true;
            };
            splitter.MouseMove += delegate(object sender, MouseEventArgs e)
            {
                if (_dragSplitter != splitter || e.Button != MouseButtons.Left) return;
                Point current = _owner.PointToClient(Control.MousePosition);
                if (kind == "Left")
                    _sideWidth = Math.Max(160, Math.Min(_owner.ClientSize.Width / 2,
                        _dragStartValue + current.X - _dragOrigin.X));
                else if (kind == "Right")
                    _rightWidth = Math.Max(160, Math.Min(_owner.ClientSize.Width / 2,
                        _dragStartValue - (current.X - _dragOrigin.X)));
                else
                    _bottomHeight = Math.Max(110, Math.Min(_owner.ClientSize.Height / 2,
                        _dragStartValue - (current.Y - _dragOrigin.Y)));
                LayoutPanes();
            };
            splitter.MouseUp += delegate
            {
                if (_dragSplitter != splitter) return;
                _dragSplitter = null;
                _dragKind = null;
                splitter.Capture = false;
                NotifyLayoutChanged();
            };
            splitter.MouseEnter += delegate { splitter.BackColor = Color.FromArgb(70, 130, 210); };
            splitter.MouseLeave += delegate
            {
                if (_dragSplitter != splitter)
                    splitter.BackColor = Color.FromArgb(218, 224, 232);
            };
            return splitter;
        }

        private static void DrawModernTab(object sender, DrawItemEventArgs e)
        {
            var tabs = sender as TabControl;
            if (tabs == null || e.Index < 0 || e.Index >= tabs.TabPages.Count) return;
            bool selected = e.Index == tabs.SelectedIndex;
            Color back = selected ? Color.White : Color.FromArgb(242, 245, 249);
            Color fore = selected ? Color.FromArgb(32, 48, 68) : Color.FromArgb(91, 105, 121);
            using (var brush = new SolidBrush(back))
                e.Graphics.FillRectangle(brush, e.Bounds);
            if (selected)
            {
                using (var accent = new SolidBrush(Color.FromArgb(45, 115, 190)))
                    e.Graphics.FillRectangle(accent, e.Bounds.Left, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
            }
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text,
                tabs.Font, Rectangle.Inflate(e.Bounds, -10, -2), fore,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void DockTabs_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            var tabs = sender as TabControl;
            if (tabs == null) return;
            for (int i = 0; i < tabs.TabPages.Count; i++)
            {
                if (!tabs.GetTabRect(i).Contains(e.Location)) continue;
                _dragPane = FindPane(tabs.TabPages[i]);
                _tabDragStart = e.Location;
                return;
            }
            _dragPane = null;
        }

        private void DockTabs_MouseMove(object sender, MouseEventArgs e)
        {
            if (_dragPane == null || e.Button != MouseButtons.Left) return;
            Size threshold = SystemInformation.DragSize;
            Rectangle dragBounds = new Rectangle(
                _tabDragStart.X - threshold.Width / 2,
                _tabDragStart.Y - threshold.Height / 2,
                threshold.Width, threshold.Height);
            if (dragBounds.Contains(e.Location)) return;

            Pane pane = _dragPane;
            _dragPane = null;
            var data = new DataObject("NativeDockPane", pane);
            (sender as Control).DoDragDrop(data, DragDropEffects.Move);
        }

        private void DockTabs_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent("NativeDockPane")
                ? DragDropEffects.Move : DragDropEffects.None;
        }

        private void DockTabs_DragDrop(object sender, DragEventArgs e)
        {
            var pane = e.Data.GetData("NativeDockPane") as Pane;
            var targetTabs = sender as TabControl;
            if (pane == null || targetTabs == null) return;
            if (ReferenceEquals(targetTabs, _bottomTabs))
                MovePaneToRegion(pane, true, false);
            else if (ReferenceEquals(targetTabs, _rightTabs))
                MovePaneToRegion(pane, false, true);
            else
                MovePaneToRegion(pane, false, false);
        }

        private void AddPane(NativeDockPaneDefinition definition)
        {
            if (definition == null || definition.Control == null)
                throw new ArgumentException("Every native dock pane must have a control.", "definition");

            Pane pane = new Pane
            {
                Control = definition.Control,
                Title = definition.Title ?? definition.Control.Name,
                BottomGroup = definition.BottomGroup,
                RightGroup = definition.RightGroup,
                DefaultVisible = definition.DefaultVisible,
                Visible = definition.DefaultVisible,
                Page = new TabPage(definition.Title ?? definition.Control.Name)
            };

            Control control = pane.Control;
            if (control.Parent != null)
                control.Parent.Controls.Remove(control);
            control.Dock = DockStyle.Fill;
            pane.Page.Controls.Add(control);
            _panes.Add(pane);

            if (pane.Visible)
                AddPage(pane);
        }

        private void BuildContextMenu()
        {
            ToolStripMenuItem floatItem = new ToolStripMenuItem("Float");
            ToolStripMenuItem dockLeftItem = new ToolStripMenuItem("Dock Left");
            ToolStripMenuItem dockRightItem = new ToolStripMenuItem("Dock Right");
            ToolStripMenuItem dockBottomItem = new ToolStripMenuItem("Dock Bottom");
            ToolStripMenuItem hideItem = new ToolStripMenuItem("Hide");

            floatItem.Click += delegate { if (_contextPane != null) FloatPane(_contextPane); };
            dockLeftItem.Click += delegate { MovePaneToRegion(_contextPane, false, false); };
            dockRightItem.Click += delegate { MovePaneToRegion(_contextPane, false, true); };
            dockBottomItem.Click += delegate { MovePaneToRegion(_contextPane, true, false); };
            hideItem.Click += delegate { if (_contextPane != null) SetControlVisibility(_contextPane.Control, false); };

            _paneMenu.Items.Add(floatItem);
            _paneMenu.Items.Add(dockLeftItem);
            _paneMenu.Items.Add(dockRightItem);
            _paneMenu.Items.Add(dockBottomItem);
            _paneMenu.Items.Add(new ToolStripSeparator());
            _paneMenu.Items.Add(hideItem);
            _paneMenu.Opening += delegate(object sender, System.ComponentModel.CancelEventArgs e)
            {
                _contextPane = GetSelectedPane();
                bool hasPane = _contextPane != null;
                floatItem.Enabled = hasPane && _contextPane.CanFloat && _contextPane.FloatingForm == null;
                // Dock commands are available for both floating and already-docked panes,
                // allowing users to move a pane between the left, right and bottom groups.
                dockLeftItem.Enabled = hasPane && _contextPane.Visible;
                dockRightItem.Enabled = hasPane && _contextPane.Visible;
                dockBottomItem.Enabled = hasPane && _contextPane.Visible;
                hideItem.Enabled = hasPane;
            };
        }

        private Pane GetSelectedPane()
        {
            Control source = _paneMenu.SourceControl;
            TabControl tabs = source as TabControl;
            if (tabs != null)
                return FindPane(tabs.SelectedTab);

            // Context menus can report the child control rather than its floating
            // Form as SourceControl. Walk the parent chain so Dock remains available.
            Control current = source;
            while (current != null)
            {
                Form floatingForm = current as Form;
                if (floatingForm != null)
                {
                    Pane floatingPane = FindPane(floatingForm);
                    if (floatingPane != null) return floatingPane;
                }

                Pane directPane = FindPane(current);
                if (directPane != null) return directPane;
                current = current.Parent;
            }
            return null;
        }

        private void TabControl_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            TabControl tabs = sender as TabControl;
            if (tabs == null) return;
            for (int i = 0; i < tabs.TabPages.Count; i++)
            {
                if (tabs.GetTabRect(i).Contains(e.Location))
                {
                    Pane pane = FindPane(tabs.TabPages[i]);
                    if (pane != null) FloatPane(pane);
                    return;
                }
            }
        }

        private Pane FindPane(TabPage page)
        {
            foreach (Pane pane in _panes)
                if (pane.Page == page) return pane;
            return null;
        }

        private TabControl GetTabControl(Pane pane)
        {
            return pane.BottomGroup ? _bottomTabs : pane.RightGroup ? _rightTabs : _sideTabs;
        }

        private void AddPage(Pane pane)
        {
            TabControl tabs = GetTabControl(pane);
            if (!tabs.TabPages.Contains(pane.Page))
                tabs.TabPages.Add(pane.Page);
            tabs.SelectedTab = pane.Page;
            LayoutPanes();
        }

        private void RemovePage(Pane pane)
        {
            TabControl tabs = GetTabControl(pane);
            if (tabs.TabPages.Contains(pane.Page))
                tabs.TabPages.Remove(pane.Page);
            LayoutPanes();
        }

        public void DisableDocking(Control control)
        {
            Pane pane = FindPane(control);
            if (pane == null) return;
            pane.CanFloat = false;
            if (pane.FloatingForm != null)
                DockPane(pane, pane.Visible);
        }

        public bool IsControlFloating(Control control)
        {
            Pane pane = FindPane(control);
            return pane != null && pane.FloatingForm != null;
        }

        public bool GetControlVisibility(Control control)
        {
            Pane pane = FindPane(control);
            return pane != null && pane.Visible;
        }

        public void SetControlVisibility(Control control, bool visible)
        {
            Pane pane = FindPane(control);
            if (pane == null) return;
            if (pane.Visible == visible)
            {
                if (visible && pane.FloatingForm != null)
                {
                    pane.FloatingForm.Show();
                    pane.FloatingForm.Activate();
                }
                else if (visible)
                {
                    AddPage(pane);
                }
                return;
            }

            pane.Visible = visible;
            if (pane.FloatingForm != null)
            {
                if (visible)
                {
                    pane.FloatingForm.Show();
                    pane.FloatingForm.Activate();
                }
                else
                {
                    pane.FloatingForm.Hide();
                }
            }
            else if (visible)
            {
                AddPage(pane);
            }
            else
            {
                RemovePage(pane);
            }

            NotifyLayoutChanged();
        }

        public void LockDockPanelsUpdate()
        {
            _owner.SuspendLayout();
            if (_owner.IsHandleCreated)
            {
                try
                {
                    _owner.BeginInvoke((MethodInvoker)delegate { _owner.ResumeLayout(true); });
                }
                catch (InvalidOperationException)
                {
                    _owner.ResumeLayout(true);
                }
            }
            else
            {
                _owner.ResumeLayout(true);
            }
        }

        public void FloatAllDockControls()
        {
            foreach (Pane pane in _panes)
                if (pane.Visible && pane.CanFloat)
                    FloatPane(pane);
        }

        public void SaveDockLayout(string stateName)
        {
            if (String.IsNullOrEmpty(stateName)) return;
            string path = Path.GetFullPath(stateName + ".native.xml");
            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory)) Directory.CreateDirectory(directory);
            string temporaryPath = path + ".tmp";

            try
            {
                XmlWriterSettings settings = new XmlWriterSettings { Indent = true };
                using (XmlWriter writer = XmlWriter.Create(temporaryPath, settings))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("DockLayout");
                    writer.WriteAttributeString("version", "2");
                    foreach (Pane pane in _panes)
                    {
                        writer.WriteStartElement("Pane");
                        writer.WriteAttributeString("name", pane.Control.Name ?? String.Empty);
                        writer.WriteAttributeString("visible", pane.Visible.ToString());
                        writer.WriteAttributeString("floating", (pane.FloatingForm != null).ToString());
                        writer.WriteAttributeString("region", pane.BottomGroup ? "Bottom" : pane.RightGroup ? "Right" : "Left");
                        Rectangle bounds = pane.FloatingForm != null ? pane.FloatingForm.Bounds : pane.FloatingBounds;
                        writer.WriteAttributeString("x", bounds.X.ToString());
                        writer.WriteAttributeString("y", bounds.Y.ToString());
                        writer.WriteAttributeString("width", bounds.Width.ToString());
                        writer.WriteAttributeString("height", bounds.Height.ToString());
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                }

                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        public void LoadDockLayout(string stateName)
        {
            if (String.IsNullOrEmpty(stateName)) return;
            string path = stateName + ".native.xml";
            if (!File.Exists(path))
            {
                NotifyLayoutLoaded();
                return;
            }

            XmlDocument document = new XmlDocument();
            try
            {
                document.Load(path);
            }
            catch (XmlException)
            {
                LoadDefaultDockLayout(stateName);
                return;
            }

            XmlElement root = document.DocumentElement;
            if (root == null || root.Name != "DockLayout" ||
                (root.GetAttribute("version") != "1" && root.GetAttribute("version") != "2"))
            {
                LoadDefaultDockLayout(stateName);
                return;
            }

            _suppressNotifications = true;
            try
            {
                XmlNodeList nodes = document.SelectNodes("/DockLayout/Pane");
                foreach (XmlNode node in nodes)
                {
                    string name = GetAttribute(node, "name");
                    Pane pane = FindPane(name);
                    if (pane == null) continue;

                    bool visible = ParseBoolean(GetAttribute(node, "visible"), pane.DefaultVisible);
                    bool floating = ParseBoolean(GetAttribute(node, "floating"), false);
                    string region = GetAttribute(node, "region");
                    pane.BottomGroup = String.Equals(region, "Bottom", StringComparison.OrdinalIgnoreCase);
                    pane.RightGroup = String.Equals(region, "Right", StringComparison.OrdinalIgnoreCase);

                    // Version 1 layouts were saved before Project Explorer moved
                    // to the right-hand workspace. Migrate that one default pane
                    // while preserving the user's saved positions for other panes.
                    if (root.GetAttribute("version") == "1" &&
                        String.Equals(name, "projectExplorer1", StringComparison.OrdinalIgnoreCase))
                    {
                        pane.BottomGroup = false;
                        pane.RightGroup = true;
                    }
                    pane.FloatingBounds = new Rectangle(
                        ParseInteger(GetAttribute(node, "x"), 100),
                        ParseInteger(GetAttribute(node, "y"), 100),
                        Math.Max(240, ParseInteger(GetAttribute(node, "width"), 420)),
                        Math.Max(160, ParseInteger(GetAttribute(node, "height"), 320)));

                    if (pane.FloatingForm != null)
                        DockPane(pane, false);
                    pane.Visible = visible;
                    if (floating && visible && pane.CanFloat)
                        FloatPane(pane, false);
                    else if (visible)
                        AddPage(pane);
                    else
                        RemovePage(pane);
                }
            }
            finally
            {
                _suppressNotifications = false;
            }

            LayoutPanes();
            NotifyLayoutLoaded();
        }

        public void LoadDefaultDockLayout(string stateName)
        {
            _suppressNotifications = true;
            try
            {
                foreach (Pane pane in _panes)
                {
                    if (pane.FloatingForm != null)
                        DockPane(pane, false);
                    pane.Visible = pane.DefaultVisible;
                    if (pane.Visible)
                        AddPage(pane);
                    else
                        RemovePage(pane);
                }
            }
            finally
            {
                _suppressNotifications = false;
            }
            LayoutPanes();
            NotifyLayoutLoaded();
            NotifyLayoutChanged();
        }

        public void SetDockingOffice2007Theme(DockingHostOffice2007Theme theme)
        {
            Color backColor;
            Color foreColor;
            switch (theme)
            {
                case DockingHostOffice2007Theme.Blue:
                    backColor = Color.FromArgb(221, 232, 247);
                    foreColor = Color.FromArgb(30, 57, 91);
                    break;
                case DockingHostOffice2007Theme.Black:
                    backColor = Color.FromArgb(55, 55, 55);
                    foreColor = Color.WhiteSmoke;
                    break;
                default:
                    backColor = Color.FromArgb(235, 235, 235);
                    foreColor = Color.FromArgb(45, 45, 45);
                    break;
            }
            ApplyColors(backColor, foreColor);
        }

        public void SetDockingVisualStyle(DockingHostVisualStyle style)
        {
            switch (style)
            {
                case DockingHostVisualStyle.Office2003:
                    ApplyColors(Color.FromArgb(226, 232, 240), Color.FromArgb(35, 55, 80));
                    break;
                case DockingHostVisualStyle.Office2007:
                    SetDockingOffice2007Theme(DockingHostOffice2007Theme.Silver);
                    break;
                default:
                    ApplyColors(SystemColors.Control, SystemColors.ControlText);
                    break;
            }
        }

        private void ApplyColors(Color backColor, Color foreColor)
        {
            _sideTabs.BackColor = backColor;
            _sideTabs.ForeColor = foreColor;
            _rightTabs.BackColor = backColor;
            _rightTabs.ForeColor = foreColor;
            _bottomTabs.BackColor = backColor;
            _bottomTabs.ForeColor = foreColor;
            foreach (Pane pane in _panes)
            {
                pane.Page.BackColor = backColor;
                pane.Page.ForeColor = foreColor;
            }
        }

        private void FloatPane(Pane pane)
        {
            FloatPane(pane, true);
        }

        private void FloatPane(Pane pane, bool notify)
        {
            if (pane == null || !pane.CanFloat) return;
            if (pane.FloatingForm != null)
            {
                pane.FloatingForm.Show();
                pane.FloatingForm.Activate();
                return;
            }

            pane.Visible = true;
            RemovePage(pane);
            pane.Page.Controls.Remove(pane.Control);

            Form floating = new Form
            {
                Text = pane.Title,
                FormBorderStyle = FormBorderStyle.SizableToolWindow,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                MinimizeBox = false,
                MaximizeBox = true,
                Size = pane.FloatingBounds.IsEmpty ? new Size(420, 320) : pane.FloatingBounds.Size,
                Location = pane.FloatingBounds.IsEmpty ? new Point(100, 100) : pane.FloatingBounds.Location
            };
            floating.Controls.Add(pane.Control);
            floating.ContextMenuStrip = _paneMenu;

            // The hosted tool window fills the floating Form's client area, so its
            // own context menu may not receive right-clicks. Provide an explicit Dock
            // menu in the title area as a reliable docking affordance.
            MenuStrip floatingMenu = new MenuStrip { Dock = DockStyle.Top, GripStyle = ToolStripGripStyle.Hidden };
            ToolStripMenuItem dockMenu = new ToolStripMenuItem("Dock");
            dockMenu.DropDownItems.Add("Left", null, delegate { MovePaneToRegion(pane, false, false); });
            dockMenu.DropDownItems.Add("Right", null, delegate { MovePaneToRegion(pane, false, true); });
            dockMenu.DropDownItems.Add("Bottom", null, delegate { MovePaneToRegion(pane, true, false); });
            floatingMenu.Items.Add(dockMenu);
            floating.MainMenuStrip = floatingMenu;
            floating.Controls.Add(floatingMenu);
            pane.FloatingForm = floating;
            floating.FormClosing += FloatingForm_FormClosing;
            floating.FormClosed += FloatingForm_FormClosed;
            floating.Move += FloatingForm_GeometryChanged;
            floating.Resize += FloatingForm_GeometryChanged;
            floating.Show(_owner);
            if (notify) NotifyLayoutChanged();
        }

        private void FloatingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Form form = sender as Form;
            if (form == null || e.CloseReason != CloseReason.UserClosing) return;
            Pane pane = FindPane(form);
            if (pane == null) return;
            e.Cancel = true;
            pane.Visible = false;
            form.Hide();
            try
            {
                form.BeginInvoke((MethodInvoker)delegate
                {
                    if (pane.FloatingForm == form)
                        DockPane(pane, false);
                    NotifyLayoutChanged();
                });
            }
            catch (InvalidOperationException)
            {
                DockPane(pane, false);
                NotifyLayoutChanged();
            }
        }

        private void FloatingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form form = sender as Form;
            if (form == null) return;
            Pane pane = FindPane(form);
            if (pane != null)
                pane.FloatingForm = null;
        }

        private void FloatingForm_GeometryChanged(object sender, EventArgs e)
        {
            Form form = sender as Form;
            Pane pane = form == null ? null : FindPane(form);
            if (pane == null || _suppressNotifications) return;
            pane.FloatingBounds = form.Bounds;
        }

        private void MovePaneToRegion(Pane pane, bool bottomGroup, bool rightGroup)
        {
            if (pane == null) return;

            if (pane.FloatingForm != null)
            {
                pane.BottomGroup = bottomGroup;
                pane.RightGroup = rightGroup;
                DockPane(pane, true);
                return;
            }

            TabControl oldTabs = GetTabControl(pane);
            if (oldTabs.TabPages.Contains(pane.Page))
                oldTabs.TabPages.Remove(pane.Page);

            pane.BottomGroup = bottomGroup;
            pane.RightGroup = rightGroup;
            if (pane.Visible)
                AddPage(pane);
            else
                LayoutPanes();
            NotifyLayoutChanged();
        }

        private void DockPane(Pane pane, bool notify)
        {
            if (pane == null || pane.FloatingForm == null) return;
            Form floating = pane.FloatingForm;
            pane.FloatingBounds = floating.Bounds;
            floating.FormClosing -= FloatingForm_FormClosing;
            floating.FormClosed -= FloatingForm_FormClosed;
            floating.Move -= FloatingForm_GeometryChanged;
            floating.Resize -= FloatingForm_GeometryChanged;
            floating.Controls.Remove(pane.Control);
            pane.FloatingForm = null;
            pane.Page.Controls.Add(pane.Control);
            pane.Control.Dock = DockStyle.Fill;
            floating.Close();
            floating.Dispose();
            if (pane.Visible)
                AddPage(pane);
            if (notify) NotifyLayoutChanged();
        }

        private Pane FindPane(Control control)
        {
            foreach (Pane pane in _panes)
                if (pane.Control == control) return pane;
            return null;
        }

        private Pane FindPane(Form form)
        {
            foreach (Pane pane in _panes)
                if (pane.FloatingForm == form) return pane;
            return null;
        }

        private Pane FindPane(string name)
        {
            foreach (Pane pane in _panes)
                if (String.Equals(pane.Control.Name, name, StringComparison.OrdinalIgnoreCase))
                    return pane;
            return null;
        }

        private static string GetAttribute(XmlNode node, string name)
        {
            XmlAttribute attribute = node.Attributes == null ? null : node.Attributes[name];
            return attribute == null ? String.Empty : attribute.Value;
        }

        private static bool ParseBoolean(string value, bool fallback)
        {
            bool result;
            return Boolean.TryParse(value, out result) ? result : fallback;
        }

        private static int ParseInteger(string value, int fallback)
        {
            int result;
            return Int32.TryParse(value, out result) ? result : fallback;
        }

        internal void BringPanesToFront()
        {
            if (_disposed) return;
            if (_sideTabs.Visible) _sideTabs.BringToFront();
            if (_rightTabs.Visible) _rightTabs.BringToFront();
            if (_bottomTabs.Visible) _bottomTabs.BringToFront();
            if (_leftSplitter.Visible) _leftSplitter.BringToFront();
            if (_rightSplitter.Visible) _rightSplitter.BringToFront();
            if (_bottomSplitter.Visible) _bottomSplitter.BringToFront();
        }

        private void Owner_Resize(object sender, EventArgs e)
        {
            LayoutPanes();
        }

        private void LayoutPanes()
        {
            if (_disposed || _mdiClient.IsDisposed) return;

            int rightMargin = Math.Max(0, _owner.ClientSize.Width - _mdiClientBaseBounds.Right);
            int bottomMargin = Math.Max(0, _owner.ClientSize.Height - _mdiClientBaseBounds.Bottom);
            int availableWidth = Math.Max(0, _owner.ClientSize.Width - _mdiClientBaseBounds.Left - rightMargin);
            int availableHeight = Math.Max(0, _owner.ClientSize.Height - _mdiClientBaseBounds.Top - bottomMargin);

            bool showSide = _sideTabs.TabPages.Count > 0;
            bool showRight = _rightTabs.TabPages.Count > 0;
            bool showBottom = _bottomTabs.TabPages.Count > 0;
            int sideWidth = showSide ? Math.Min(_sideWidth, Math.Max(160, availableWidth / 2)) : 0;
            int rightWidth = showRight ? Math.Min(_rightWidth, Math.Max(160, availableWidth / 2)) : 0;
            int leftGrip = showSide ? SplitterThickness : 0;
            int rightGrip = showRight ? SplitterThickness : 0;
            int bottomHeight = showBottom ? Math.Min(_bottomHeight, Math.Max(110, availableHeight / 2)) : 0;
            int bottomGrip = showBottom ? SplitterThickness : 0;
            int mainWidth = Math.Max(120, availableWidth - sideWidth - rightWidth - leftGrip - rightGrip);
            int mainHeight = Math.Max(100, availableHeight - bottomHeight - bottomGrip);

            int mainLeft = _mdiClientBaseBounds.Left + sideWidth + leftGrip;
            int rightLeft = mainLeft + mainWidth + rightGrip;
            int bottomTop = _mdiClientBaseBounds.Top + mainHeight + bottomGrip;

            _mdiClient.Bounds = new Rectangle(mainLeft, _mdiClientBaseBounds.Top, mainWidth, mainHeight);
            _sideTabs.Bounds = new Rectangle(_mdiClientBaseBounds.Left, _mdiClientBaseBounds.Top, sideWidth, mainHeight);
            _rightTabs.Bounds = new Rectangle(rightLeft, _mdiClientBaseBounds.Top, rightWidth, mainHeight);
            _bottomTabs.Bounds = new Rectangle(mainLeft, bottomTop, mainWidth, bottomHeight);
            _leftSplitter.Bounds = new Rectangle(_mdiClientBaseBounds.Left + sideWidth, _mdiClientBaseBounds.Top, leftGrip, mainHeight);
            _rightSplitter.Bounds = new Rectangle(mainLeft + mainWidth, _mdiClientBaseBounds.Top, rightGrip, mainHeight);
            _bottomSplitter.Bounds = new Rectangle(mainLeft, _mdiClientBaseBounds.Top + mainHeight, mainWidth, bottomGrip);
            _sideTabs.Visible = showSide;
            _rightTabs.Visible = showRight;
            _bottomTabs.Visible = showBottom;
            _leftSplitter.Visible = showSide;
            _rightSplitter.Visible = showRight;
            _bottomSplitter.Visible = showBottom;

            if (showSide) _sideTabs.BringToFront();
            if (showRight) _rightTabs.BringToFront();
            if (showBottom) _bottomTabs.BringToFront();
            if (showSide) _leftSplitter.BringToFront();
            if (showRight) _rightSplitter.BringToFront();
            if (showBottom) _bottomSplitter.BringToFront();
        }

        private void NotifyLayoutChanged()
        {
            if (_suppressNotifications || _disposed) return;
            try
            {
                MainManager.Instance.OnDockLayoutChanged(this, EventArgs.Empty);
            }
            catch
            {
                // Layout persistence must not interrupt editor commands.
            }
        }

        private void NotifyLayoutLoaded()
        {
            try
            {
                MainManager.Instance.OnDockLayoutLoaded(this, EventArgs.Empty);
            }
            catch
            {
                // A failed tab-group restore must not prevent the main window from opening.
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _owner.Resize -= Owner_Resize;
            foreach (Pane pane in _panes)
            {
                if (pane.FloatingForm != null)
                {
                    pane.FloatingForm.FormClosing -= FloatingForm_FormClosing;
                    pane.FloatingForm.FormClosed -= FloatingForm_FormClosed;
                    pane.FloatingForm.Dispose();
                    pane.FloatingForm = null;
                }
            }
            _paneMenu.Dispose();
            _sideTabs.Dispose();
            _rightTabs.Dispose();
            _bottomTabs.Dispose();
            _leftSplitter.Dispose();
            _rightSplitter.Dispose();
            _bottomSplitter.Dispose();
        }
    }
}
