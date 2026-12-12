using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DXS.PCE.Main.Docking
{
    public enum NativeDocumentVisualStyle
    {
        Vs2005,
        Office2003,
        Office2007
    }

    public enum NativeDocumentOffice2007Theme
    {
        Blue,
        Black,
        Silver
    }

    /// <summary>
    /// Shell-neutral contract for hosting the existing legacy Page Forms in a native
    /// WinForms document surface. Implementations must preserve cancellable Form.Close.
    /// </summary>
    public interface INativeDocumentPageHost
    {
        event EventHandler ActiveDocumentChanged;
        Form ActiveDocument { get; }
        bool IsShuttingDown { get; }
        void AddDocument(Form document);
        Form[] GetDocuments();
        bool ContainsDocument(Form document);
        bool SelectDocument(Form document);
        bool CanCreateHorizontalGroup(Form document);
        bool CanCreateVerticalGroup(Form document);
        bool CreateNewHorizontalGroup(Form document);
        bool CreateNewVerticalGroup(Form document);
        bool CanMoveDocumentToAdjacentGroup(Form document, bool next);
        bool MoveDocumentToAdjacentGroup(Form document, bool next);
        bool RequestDocumentClose(Form document);
        bool CloseAllDocuments();
    }

    /// <summary>
    /// A native WinForms document surface for the existing document Forms.
    /// The host owns only their visual parentage; DocumentGroupLayoutModel remains
    /// the source of truth for group topology, membership and active selection.
    /// MainFormNew hosts this control inside its MDI client workspace; the shared
    /// DocumentGroupLayoutModel remains the source of truth for document topology.
    /// </summary>
    public sealed class NativeDocumentHost : UserControl, INativeDocumentPageHost
    {
        private sealed class SplitGroupPair
        {
            internal readonly string FirstGroupId;
            internal readonly string SecondGroupId;
            internal double Ratio;
            internal SplitGroupPair(string firstGroupId, string secondGroupId, double ratio)
            {
                FirstGroupId = firstGroupId;
                SecondGroupId = secondGroupId;
                Ratio = ratio;
            }
        }

        private sealed class DocumentEntry
        {
            internal readonly Form Document;
            internal readonly Control OriginalParent;
            internal readonly Form OriginalMdiParent;
            internal readonly bool OriginalTopLevel;
            internal readonly FormBorderStyle OriginalBorderStyle;
            internal readonly DockStyle OriginalDock;
            internal readonly FormWindowState OriginalWindowState;
            internal readonly bool OriginalVisible;
            internal TabPage Tab;

            internal DocumentEntry(Form document)
            {
                Document = document;
                OriginalParent = document.Parent;
                OriginalMdiParent = document.MdiParent;
                OriginalTopLevel = document.TopLevel;
                OriginalBorderStyle = document.FormBorderStyle;
                OriginalDock = document.Dock;
                OriginalWindowState = document.WindowState;
                OriginalVisible = document.Visible;
            }
        }

        private readonly DocumentGroupLayoutModel model;
        private readonly Panel surface;
        private readonly ToolStrip documentListStrip;
        private readonly ToolStripDropDownButton documentListButton;
        private readonly ContextMenuStrip documentTabContextMenu;
        private Form contextDocument;
        private ToolStripMenuItem contextCloseItem;
        private ToolStripMenuItem contextMoveNextItem;
        private ToolStripMenuItem contextMovePreviousItem;
        private ToolStripMenuItem contextNewHorizontalItem;
        private ToolStripMenuItem contextNewVerticalItem;
        private readonly Dictionary<string, TabControl> groupTabs = new Dictionary<string, TabControl>(StringComparer.Ordinal);
        private readonly Dictionary<Form, DocumentEntry> documents = new Dictionary<Form, DocumentEntry>();
        private bool rebuilding;
        private bool shuttingDown;
        private bool disposing;
        private bool closeButtonVisible = true;
        private bool closeOnMiddleButtonClick = true;
        private bool dropDownButtonVisible = true;
        private Color documentBackColor = SystemColors.Control;
        private Color documentForeColor = SystemColors.ControlText;

        public NativeDocumentHost(DocumentGroupLayoutModel layoutModel)
        {
            if (layoutModel == null) throw new ArgumentNullException("layoutModel");
            model = layoutModel;
            surface = new Panel { Dock = DockStyle.Fill, Margin = Padding.Empty };
            documentListButton = new ToolStripDropDownButton("Documents")
            {
                Name = "documentListButton",
                DisplayStyle = ToolStripItemDisplayStyle.Text,
                ToolTipText = "Open a document",
                AutoToolTip = true
            };
            documentListStrip = new ToolStrip
            {
                Name = "nativeDocumentListToolStrip",
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden,
                LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow,
                ShowItemToolTips = true
            };
            documentListStrip.Items.Add(documentListButton);
            documentTabContextMenu = CreateDocumentTabContextMenu();
            Controls.Add(surface);
            Controls.Add(documentListStrip);
            model.DocumentMembershipChanged += OnDocumentMembershipChanged;
            model.ActiveGroupChanged += OnActiveStateChanged;
            model.ActiveDocumentChanged += OnActiveStateChanged;
            RebuildLayout();
        }

        public event EventHandler ActiveDocumentChanged;

        public DocumentGroupLayoutModel LayoutModel { get { return model; } }
        public Form ActiveDocument { get { return model.ActiveDocument as Form; } }
        public bool IsShuttingDown { get { return shuttingDown; } }
        public int GroupCount { get { return groupTabs.Count; } }
        public int DocumentCount { get { return documents.Count; } }

        public bool CloseButtonVisible
        {
            get { return closeButtonVisible; }
            set
            {
                closeButtonVisible = value;
                foreach (var tabs in groupTabs.Values)
                    ((NativeDocumentTabControl)tabs).CloseButtonVisible = value;
            }
        }

        public bool CloseOnMiddleButtonClick
        {
            get { return closeOnMiddleButtonClick; }
            set
            {
                closeOnMiddleButtonClick = value;
                foreach (var tabs in groupTabs.Values)
                    ((NativeDocumentTabControl)tabs).CloseOnMiddleButtonClick = value;
            }
        }

        public bool DropDownButtonVisible
        {
            get { return dropDownButtonVisible; }
            set
            {
                dropDownButtonVisible = value;
                documentListButton.Visible = value;
                documentListStrip.Visible = value;
            }
        }

        public ToolStripDropDownButton DocumentListButton
        {
            get { return documentListButton; }
        }

        /// <summary>Rebuilds the visual split tree from the model without replacing any document Form.</summary>
        public void RefreshLayout()
        {
            RebuildLayout();
        }

        /// <summary>Applies the shell's visual style to native document tabs and list controls.</summary>
        public void SetDockingVisualStyle(NativeDocumentVisualStyle style)
        {
            switch (style)
            {
                case NativeDocumentVisualStyle.Office2003:
                    ApplyColors(Color.FromArgb(226, 232, 240), Color.FromArgb(35, 55, 80));
                    break;
                case NativeDocumentVisualStyle.Office2007:
                    SetDockingOffice2007Theme(NativeDocumentOffice2007Theme.Silver);
                    break;
                default:
                    ApplyColors(SystemColors.Control, SystemColors.ControlText);
                    break;
            }
        }

        public void SetDockingOffice2007Theme(NativeDocumentOffice2007Theme theme)
        {
            Color backColor;
            Color foreColor;
            switch (theme)
            {
                case NativeDocumentOffice2007Theme.Blue:
                    backColor = Color.FromArgb(221, 232, 247);
                    foreColor = Color.FromArgb(30, 57, 91);
                    break;
                case NativeDocumentOffice2007Theme.Black:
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

        private void ApplyColors(Color backColor, Color foreColor)
        {
            documentBackColor = backColor;
            documentForeColor = foreColor;
            BackColor = backColor;
            ForeColor = foreColor;
            surface.BackColor = backColor;
            documentListStrip.BackColor = backColor;
            documentListButton.ForeColor = foreColor;
            foreach (TabControl tabs in groupTabs.Values)
            {
                tabs.BackColor = backColor;
                tabs.ForeColor = foreColor;
            }
            Invalidate(true);
        }

        public void AddDocument(Form document)
        {
            AddDocument(document, model.ActiveGroupId);
        }

        public void AddDocument(Form document, string groupId)
        {
            if (document == null) throw new ArgumentNullException("document");
            if (document.IsDisposed) throw new ObjectDisposedException("document");
            if (disposing) throw new ObjectDisposedException("NativeDocumentHost");
            if (documents.ContainsKey(document))
                throw new InvalidOperationException("The document is already hosted.");

            if (string.IsNullOrEmpty(groupId))
                groupId = model.ActiveGroupId;

            model.AddDocument(document, groupId);
        }

        public Form[] GetDocuments()
        {
            return documents.Keys.ToArray();
        }

        public bool ContainsDocument(Form document)
        {
            return document != null && documents.ContainsKey(document);
        }

        public bool SelectDocument(Form document)
        {
            TabPage tab;
            if (!TryGetDocumentTab(document, out tab))
                return false;

            var tabs = tab.Parent as TabControl;
            if (tabs == null)
                return false;

            tabs.SelectedTab = tab;
            return model.ActivateDocument(document);
        }

        public bool CanCreateHorizontalGroup(Form document)
        {
            return FindDocumentGroupId(document) != null;
        }

        public bool CanCreateVerticalGroup(Form document)
        {
            return FindDocumentGroupId(document) != null;
        }

        public bool CreateNewHorizontalGroup(Form document)
        {
            return CreateNewGroup(document, DocumentGroupSplitOrientation.Horizontal);
        }

        public bool CreateNewVerticalGroup(Form document)
        {
            return CreateNewGroup(document, DocumentGroupSplitOrientation.Vertical);
        }

        public bool CanMoveDocumentToAdjacentGroup(Form document, bool next)
        {
            var groups = model.GetGroups();
            var index = FindDocumentGroupIndex(groups, document);
            return index >= 0 && (next ? index < groups.Count - 1 : index > 0);
        }

        public bool MoveDocumentToAdjacentGroup(Form document, bool next)
        {
            var groups = model.GetGroups();
            var index = FindDocumentGroupIndex(groups, document);
            var targetIndex = index + (next ? 1 : -1);
            if (index < 0 || targetIndex < 0 || targetIndex >= groups.Count)
                return false;

            var moved = model.MoveDocument(document, groups[targetIndex].Id);
            if (moved) SelectDocument(document);
            return moved;
        }

        private bool CreateNewGroup(Form document, DocumentGroupSplitOrientation orientation)
        {
            var groupId = FindDocumentGroupId(document);
            if (groupId == null) return false;

            var newGroupId = model.CreateSplitGroup(groupId, orientation, true, 0.5);
            var moved = model.MoveDocument(document, newGroupId);
            if (moved) SelectDocument(document);
            return moved;
        }

        private string FindDocumentGroupId(Form document)
        {
            if (document == null) return null;
            foreach (var group in model.GetGroups())
            {
                if (group.Documents.Any(item => ReferenceEquals(item, document)))
                    return group.Id;
            }
            return null;
        }

        private static int FindDocumentGroupIndex(IList<DocumentGroupSnapshot> groups, Form document)
        {
            if (document == null) return -1;
            for (var i = 0; i < groups.Count; i++)
            {
                if (groups[i].Documents.Any(item => ReferenceEquals(item, document)))
                    return i;
            }
            return -1;
        }

        private ContextMenuStrip CreateDocumentTabContextMenu()
        {
            var menu = new ContextMenuStrip();
            contextCloseItem = new ToolStripMenuItem("Close");
            contextMoveNextItem = new ToolStripMenuItem("Move Next");
            contextMovePreviousItem = new ToolStripMenuItem("Move Previous");
            contextNewHorizontalItem = new ToolStripMenuItem("New Horizontal Tab Group");
            contextNewVerticalItem = new ToolStripMenuItem("New Vertical Tab Group");

            contextCloseItem.Click += delegate
            {
                if (contextDocument != null) RequestDocumentClose(contextDocument);
                contextDocument = null;
            };
            contextMoveNextItem.Click += delegate
            {
                if (contextDocument != null) MoveDocumentToAdjacentGroup(contextDocument, true);
                contextDocument = null;
            };
            contextMovePreviousItem.Click += delegate
            {
                if (contextDocument != null) MoveDocumentToAdjacentGroup(contextDocument, false);
                contextDocument = null;
            };
            contextNewHorizontalItem.Click += delegate
            {
                if (contextDocument != null) CreateNewHorizontalGroup(contextDocument);
                contextDocument = null;
            };
            contextNewVerticalItem.Click += delegate
            {
                if (contextDocument != null) CreateNewVerticalGroup(contextDocument);
                contextDocument = null;
            };

            menu.Items.AddRange(new ToolStripItem[]
            {
                contextCloseItem,
                contextMoveNextItem,
                contextMovePreviousItem,
                contextNewHorizontalItem,
                contextNewVerticalItem,
                new ToolStripSeparator(),
                new ToolStripMenuItem("Cancel")
            });
            menu.Opening += OnDocumentTabContextMenuOpening;
            return menu;
        }

        private void OnDocumentTabContextMenuOpening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var sourceTabs = documentTabContextMenu.SourceControl as NativeDocumentTabControl;
            contextDocument = sourceTabs != null && sourceTabs.SelectedTab != null
                ? sourceTabs.SelectedTab.Tag as Form
                : ActiveDocument;
            if (contextDocument != null && contextDocument.IsDisposed)
                contextDocument = null;

            contextCloseItem.Enabled = contextDocument != null;
            contextMoveNextItem.Enabled = CanMoveDocumentToAdjacentGroup(contextDocument, true);
            contextMovePreviousItem.Enabled = CanMoveDocumentToAdjacentGroup(contextDocument, false);
            contextNewHorizontalItem.Enabled = CanCreateHorizontalGroup(contextDocument);
            contextNewVerticalItem.Enabled = CanCreateVerticalGroup(contextDocument);
            e.Cancel = contextDocument == null;
        }

        /// <summary>Requests a cancellable close. A canceled FormClosing leaves its tab and membership intact.</summary>
        public bool RequestDocumentClose(Form document)
        {
            if (document == null || document.IsDisposed) return false;
            document.Close();
            return document.IsDisposed;
        }

        /// <summary>
        /// Closes a stable snapshot. Documents that cancel FormClosing remain hosted;
        /// callers can inspect the return value and IsShuttingDown during close handlers.
        /// </summary>
        public bool CloseAllDocuments()
        {
            return CloseAllDocuments(document => document.Close());
        }

        // Internal overload keeps the shutdown state machine deterministic under
        // tests without throwing from a WinForms message/event callback.
        internal bool CloseAllDocuments(Action<Form> closeDocument)
        {
            if (closeDocument == null)
                throw new ArgumentNullException("closeDocument");

            shuttingDown = true;
            try
            {
                Form[] snapshot = documents.Keys.ToArray();
                foreach (Form document in snapshot)
                {
                    if (document != null && !document.IsDisposed)
                        closeDocument(document);
                }
            }
            finally
            {
                shuttingDown = false;
            }
            return documents.Count == 0;
        }

        public bool TryGetDocumentTab(Form document, out TabPage tab)
        {
            DocumentEntry entry;
            if (document != null && documents.TryGetValue(document, out entry))
            {
                tab = entry.Tab;
                return tab != null;
            }
            tab = null;
            return false;
        }

        public bool TryGetGroupTabControl(string groupId, out TabControl tabControl)
        {
            return groupTabs.TryGetValue(groupId, out tabControl);
        }

        private void OnDocumentMembershipChanged(object sender, EventArgs e)
        {
            if (!disposing) RebuildLayout();
        }

        private void OnActiveStateChanged(object sender, EventArgs e)
        {
            if (disposing || rebuilding) return;
            UpdateActiveSelection();
            UpdateDocumentListChecks();
            EventHandler handler = ActiveDocumentChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void RebuildLayout()
        {
            if (disposing || rebuilding || IsDisposed) return;
            rebuilding = true;
            try
            {
                var groups = model.GetGroups();
                var desiredDocuments = new HashSet<Form>(groups.SelectMany(group => group.Documents).OfType<Form>());

                // Detach every live Form before disposing the old split/tab controls.
                foreach (DocumentEntry entry in documents.Values.ToArray())
                {
                    if (entry.Document.IsDisposed) continue;
                    if (entry.Document.Parent != null)
                        entry.Document.Parent.Controls.Remove(entry.Document);
                    entry.Tab = null;
                }

                Control oldRoot = surface.Controls.Count == 0 ? null : surface.Controls[0];
                surface.Controls.Clear();
                groupTabs.Clear();
                if (oldRoot != null) oldRoot.Dispose();

                Control newRoot = BuildNode(model.GetLayoutTree());
                newRoot.Dock = DockStyle.Fill;
                surface.Controls.Add(newRoot);

                foreach (var group in groups)
                {
                    TabControl tabs;
                    if (!groupTabs.TryGetValue(group.Id, out tabs)) continue;
                    foreach (Form document in group.Documents.OfType<Form>())
                    {
                        if (document.IsDisposed) continue;
                        DocumentEntry entry;
                        if (!documents.TryGetValue(document, out entry))
                        {
                            entry = new DocumentEntry(document);
                            documents.Add(document, entry);
                            document.FormClosed += OnDocumentFormClosed;
                            document.Disposed += OnDocumentDisposed;
                            document.TextChanged += OnDocumentTextChanged;
                        }

                        var tab = new TabPage(document.Text) { Tag = document };
                        entry.Tab = tab;
                        tabs.TabPages.Add(tab);
                        AttachDocument(entry, tab);
                    }
                }

                foreach (Form staleDocument in documents.Keys.Where(document => !desiredDocuments.Contains(document)).ToArray())
                    DetachAndForgetDocument(staleDocument, true);

                UpdateActiveSelection();
                RefreshDocumentList();
            }
            finally
            {
                rebuilding = false;
            }
        }

        private Control BuildNode(DocumentGroupLayoutNodeSnapshot node)
        {
            if (node.IsGroup)
            {
                var tabs = new NativeDocumentTabControl
                {
                    Dock = DockStyle.Fill,
                    Tag = node.GroupId,
                    CloseButtonVisible = closeButtonVisible,
                    CloseOnMiddleButtonClick = closeOnMiddleButtonClick,
                    CloseDocument = RequestDocumentClose,
                    BackColor = documentBackColor,
                    ForeColor = documentForeColor,
                    ContextMenuStrip = documentTabContextMenu
                };
                groupTabs.Add(node.GroupId, tabs);
                tabs.SelectedIndexChanged += OnTabSelectionChanged;
                tabs.Enter += OnGroupSurfaceEnter;
                return tabs;
            }

            var split = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = node.Orientation == DocumentGroupSplitOrientation.Horizontal
                    ? Orientation.Horizontal : Orientation.Vertical,
                SplitterWidth = 5,
                Panel1MinSize = 24,
                Panel2MinSize = 24
            };
            var pair = new SplitGroupPair(FindFirstGroupId(node.First), FindFirstGroupId(node.Second), node.Ratio.Value);
            split.Tag = pair;
            split.Panel1.Controls.Add(BuildNode(node.First));
            split.Panel2.Controls.Add(BuildNode(node.Second));
            split.SizeChanged += delegate { ApplySplitRatio(split, pair.Ratio); };
            split.SplitterMoved += OnSplitterMoved;
            return split;
        }

        private static string FindFirstGroupId(DocumentGroupLayoutNodeSnapshot node)
        {
            while (node != null && !node.IsGroup)
                node = node.First;
            return node == null ? null : node.GroupId;
        }

        private void OnSplitterMoved(object sender, SplitterEventArgs e)
        {
            var split = sender as SplitContainer;
            var pair = split == null ? null : split.Tag as SplitGroupPair;
            if (split == null || pair == null) return;
            int available = split.Orientation == Orientation.Vertical
                ? split.ClientSize.Width - split.SplitterWidth
                : split.ClientSize.Height - split.SplitterWidth;
            if (available <= 0) return;
            double ratio = (double)split.SplitterDistance / available;
            if (ratio > 0.0 && ratio < 1.0)
            {
                pair.Ratio = ratio;
                model.UpdateSplitRatio(pair.FirstGroupId, pair.SecondGroupId, ratio);
            }
        }

        private static void ApplySplitRatio(SplitContainer split, double ratio)
        {
            if (split.IsDisposed || split.ClientSize.Width <= 0 || split.ClientSize.Height <= 0) return;
            int available = split.Orientation == Orientation.Vertical
                ? split.ClientSize.Width - split.SplitterWidth
                : split.ClientSize.Height - split.SplitterWidth;
            int minimum = split.Panel1MinSize + split.Panel2MinSize;
            if (available <= minimum) return;
            int distance = (int)Math.Round(available * ratio);
            int lower = split.Panel1MinSize;
            int upper = available - split.Panel2MinSize;
            distance = Math.Max(lower, Math.Min(upper, distance));
            try { split.SplitterDistance = distance; }
            catch (InvalidOperationException) { }
            catch (ArgumentOutOfRangeException) { }
        }

        private static void AttachDocument(DocumentEntry entry, TabPage tab)
        {
            Form document = entry.Document;
            if (document.IsDisposed) return;
            if (document.MdiParent != null)
                document.MdiParent = null;
            document.TopLevel = false;
            document.FormBorderStyle = FormBorderStyle.None;
            document.WindowState = FormWindowState.Normal;
            document.Dock = DockStyle.Fill;
            tab.Controls.Add(document);
            document.Show();
        }

        private void OnTabSelectionChanged(object sender, EventArgs e)
        {
            if (rebuilding) return;
            var tabs = sender as TabControl;
            var tab = tabs == null ? null : tabs.SelectedTab;
            var document = tab == null ? null : tab.Tag as Form;
            if (document != null)
                model.ActivateDocument(document);
        }

        private void OnGroupSurfaceEnter(object sender, EventArgs e)
        {
            // Rebuilding the split/tab tree can raise Enter while embedded Forms are
            // reattached. That is not a user activation and must not overwrite the
            // active group/document restored from the shared layout model.
            if (rebuilding || disposing) return;
            var tabs = sender as TabControl;
            if (tabs == null) return;
            model.ActivateGroup(tabs.Tag as string);
            if (tabs.SelectedTab != null)
            {
                var document = tabs.SelectedTab.Tag as Form;
                if (document != null) model.ActivateDocument(document);
            }
        }

        private void UpdateActiveSelection()
        {
            // Each group owns an active document even when that group is not the
            // globally active group. Rebuilds must restore every tab selection, not
            // just the single document exposed by model.ActiveDocument.
            foreach (var group in model.GetGroups())
            {
                var active = group.ActiveDocument as Form;
                if (active == null) continue;

                TabControl tabs;
                if (!groupTabs.TryGetValue(group.Id, out tabs)) continue;
                foreach (TabPage tab in tabs.TabPages)
                {
                    if (!ReferenceEquals(tab.Tag, active)) continue;
                    if (!ReferenceEquals(tabs.SelectedTab, tab))
                        tabs.SelectedTab = tab;
                    break;
                }
            }
        }

        private void OnDocumentFormClosed(object sender, FormClosedEventArgs e)
        {
            var document = sender as Form;
            if (document == null) return;
            DetachAndForgetDocument(document, false);
            model.RemoveDocument(document);
        }

        private void OnDocumentDisposed(object sender, EventArgs e)
        {
            var document = sender as Form;
            if (document == null) return;
            bool wasRegistered = documents.ContainsKey(document);
            DetachAndForgetDocument(document, false);
            if (wasRegistered) model.RemoveDocument(document);
        }

        private void RefreshDocumentList()
        {
            for (var i = documentListButton.DropDownItems.Count - 1; i >= 0; i--)
            {
                var oldItem = documentListButton.DropDownItems[i];
                documentListButton.DropDownItems.RemoveAt(i);
                oldItem.Dispose();
            }

            foreach (var group in model.GetGroups())
            {
                foreach (Form document in group.Documents.OfType<Form>())
                {
                    if (document.IsDisposed) continue;
                    var item = new ToolStripMenuItem(document.Text)
                    {
                        Tag = document,
                        Checked = ReferenceEquals(document, ActiveDocument)
                    };
                    item.Click += delegate { SelectDocument(document); };
                    documentListButton.DropDownItems.Add(item);
                }
            }

            documentListButton.Enabled = documentListButton.DropDownItems.Count > 0;
        }

        private void UpdateDocumentListChecks()
        {
            foreach (ToolStripMenuItem item in documentListButton.DropDownItems)
                item.Checked = ReferenceEquals(item.Tag, ActiveDocument);
        }

        private void OnDocumentTextChanged(object sender, EventArgs e)
        {
            var document = sender as Form;
            DocumentEntry entry;
            if (document != null && documents.TryGetValue(document, out entry) && entry.Tab != null)
            {
                entry.Tab.Text = document.Text;
                RefreshDocumentList();
            }
        }

        private void DetachAndForgetDocument(Form document, bool restoreOriginalParent)
        {
            DocumentEntry entry;
            if (!documents.TryGetValue(document, out entry)) return;
            documents.Remove(document);
            document.FormClosed -= OnDocumentFormClosed;
            document.Disposed -= OnDocumentDisposed;
            document.TextChanged -= OnDocumentTextChanged;
            if (document.IsDisposed) return;
            if (document.Parent != null)
                document.Parent.Controls.Remove(document);
            if (!restoreOriginalParent) return;

            if (entry.OriginalMdiParent != null && !entry.OriginalMdiParent.IsDisposed)
            {
                if (document.Visible) document.Hide();
                if (document.MdiParent != null) document.MdiParent = null;
                document.Dock = entry.OriginalDock;
                document.FormBorderStyle = entry.OriginalBorderStyle;
                document.WindowState = entry.OriginalWindowState;

                // WinForms requires a Form to be top-level before assigning an MDI parent.
                // Assigning MdiParent then restores the native MDI-child state (TopLevel=false).
                // Do not set TopLevel again after this assignment: that would contradict MDI ownership.
                document.TopLevel = true;
                document.MdiParent = entry.OriginalMdiParent;
            }
            else if (entry.OriginalParent != null && !entry.OriginalParent.IsDisposed)
            {
                document.Dock = entry.OriginalDock;
                document.FormBorderStyle = entry.OriginalBorderStyle;
                document.WindowState = entry.OriginalWindowState;
                document.TopLevel = false;
                entry.OriginalParent.Controls.Add(document);
            }
            else
            {
                document.Dock = entry.OriginalDock;
                document.FormBorderStyle = entry.OriginalBorderStyle;
                document.WindowState = entry.OriginalWindowState;
                document.TopLevel = entry.OriginalTopLevel;
            }

            if (entry.OriginalVisible && !document.Visible)
                document.Show();
            else if (!entry.OriginalVisible && document.Visible)
                document.Hide();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && !this.disposing)
            {
                this.disposing = true;
                model.DocumentMembershipChanged -= OnDocumentMembershipChanged;
                model.ActiveGroupChanged -= OnActiveStateChanged;
                model.ActiveDocumentChanged -= OnActiveStateChanged;
                foreach (Form document in documents.Keys.ToArray())
                    DetachAndForgetDocument(document, true);
                documentTabContextMenu.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Owner-drawn native document tabs with the close affordances used by the legacy MDI tab host.
    /// The host supplies the close delegate so FormClosing cancellation remains authoritative.
    /// </summary>
    public sealed class NativeDocumentTabControl : TabControl
    {
        private bool closeButtonVisible = true;
        private bool closeOnMiddleButtonClick = true;
        private Color? requestedBackColor;
        private Color? requestedForeColor;

        // Native TabControl can substitute system colors even in owner-draw mode.
        // Retain the requested palette explicitly for the renderer and callers.
        public override Color BackColor
        {
            get { return requestedBackColor ?? base.BackColor; }
            set
            {
                requestedBackColor = value;
                base.BackColor = value;
                Invalidate();
            }
        }

        public override Color ForeColor
        {
            get { return requestedForeColor ?? base.ForeColor; }
            set
            {
                requestedForeColor = value;
                base.ForeColor = value;
                Invalidate();
            }
        }

        public NativeDocumentTabControl()
        {
            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(176, 34);
            Padding = new Point(14, 5);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            BackColor = Color.FromArgb(242, 245, 249);
            ForeColor = Color.FromArgb(64, 78, 96);
        }

        public bool CloseButtonVisible
        {
            get { return closeButtonVisible; }
            set
            {
                if (closeButtonVisible == value) return;
                closeButtonVisible = value;
                Invalidate();
            }
        }

        public bool CloseOnMiddleButtonClick
        {
            get { return closeOnMiddleButtonClick; }
            set { closeOnMiddleButtonClick = value; }
        }

        public Func<Form, bool> CloseDocument { get; set; } = delegate { return false; };

        public Rectangle GetCloseButtonBounds(int tabIndex)
        {
            if (tabIndex < 0 || tabIndex >= TabPages.Count)
                return Rectangle.Empty;

            var tabBounds = GetTabRect(tabIndex);
            return new Rectangle(tabBounds.Right - 18,
                tabBounds.Top + Math.Max(0, (tabBounds.Height - 12) / 2), 12, 12);
        }

        public bool RequestCloseTab(int tabIndex)
        {
            if (tabIndex < 0 || tabIndex >= TabPages.Count)
                return false;

            var document = TabPages[tabIndex].Tag as Form;
            return document != null && CloseDocument(document);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= TabPages.Count)
                return;

            var bounds = GetTabRect(e.Index);
            var selected = e.Index == SelectedIndex;
            var background = selected ? ControlPaint.Light(BackColor) : BackColor;
            var textColor = selected ? ForeColor : ControlPaint.Dark(ForeColor);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var brush = new SolidBrush(background))
                e.Graphics.FillRectangle(brush, bounds);

            // Derive both tab-edge tones from the active native theme palette.
            using (var darkBorder = new Pen(ControlPaint.Dark(BackColor)))
                e.Graphics.DrawRectangle(darkBorder, bounds.Left, bounds.Top,
                    Math.Max(0, bounds.Width - 1), Math.Max(0, bounds.Height - 1));
            using (var lightBorder = new Pen(ControlPaint.Light(BackColor)))
                e.Graphics.DrawLine(lightBorder, bounds.Left + 1, bounds.Top + 1,
                    bounds.Right - 2, bounds.Top + 1);

            if (selected)
            {
                using (var accent = new SolidBrush(ForeColor))
                    e.Graphics.FillRectangle(accent, bounds.Left + 8, bounds.Bottom - 3,
                        Math.Max(0, bounds.Width - 16), 3);
            }

            var textBounds = Rectangle.Inflate(bounds, -12, -2);
            if (CloseButtonVisible)
                textBounds.Width = Math.Max(0, textBounds.Width - 20);

            TextRenderer.DrawText(e.Graphics, TabPages[e.Index].Text, Font, textBounds,
                textColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.Left);

            if (CloseButtonVisible)
                DrawCloseGlyph(e.Graphics, GetCloseButtonBounds(e.Index), ForeColor);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            var tabIndex = GetTabIndexAt(e.Location);
            if (tabIndex < 0)
                return;

            if (e.Button == MouseButtons.Middle && CloseOnMiddleButtonClick)
            {
                RequestCloseTab(tabIndex);
                return;
            }

            if (e.Button == MouseButtons.Left && CloseButtonVisible &&
                GetCloseButtonBounds(tabIndex).Contains(e.Location))
                RequestCloseTab(tabIndex);
        }

        private int GetTabIndexAt(Point location)
        {
            for (var i = 0; i < TabPages.Count; i++)
            {
                if (GetTabRect(i).Contains(location))
                    return i;
            }
            return -1;
        }

        private static void DrawCloseGlyph(Graphics graphics, Rectangle bounds, Color color)
        {
            if (bounds.IsEmpty) return;
            using (var pen = new Pen(color, 1.4f))
            {
                graphics.DrawLine(pen, bounds.Left + 3, bounds.Top + 3,
                    bounds.Right - 3, bounds.Bottom - 3);
                graphics.DrawLine(pen, bounds.Right - 3, bounds.Top + 3,
                    bounds.Left + 3, bounds.Bottom - 3);
            }
        }
    }

}
