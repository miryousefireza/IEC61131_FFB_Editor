using DXS.PCE.Modern.Controls;
using DXS.PCE.Modern.Models;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DXS.PCE.Completion.Contracts;
using System.Runtime.InteropServices;
using System.Drawing;
namespace DXS.PCE.Modern.Forms
{
    internal sealed class MainForm : Form
    {
        private readonly TreeView projectTree = new();
        private readonly TabControl workspaceTabs = new();
        private readonly RichTextBox output = new();
        private readonly Label statusLabel = new() { Text = "● Ready" };
        private readonly ToolStrip toolStrip = new();
        private SplitContainer? workspaceSplit;
        private TableLayoutPanel? workspaceRight;
        private Panel? outputPanel;
        private bool closingAfterPrompt;
        private ToolStripMenuItem? projectExplorerMenuItem;
        private ToolStripMenuItem? outputWindowMenuItem;
        private ToolStripMenuItem? darkThemeMenuItem;
        private LegacyProjectDescriptor? activeLegacyProject;
        private string? activeProjectFolder;
        private readonly List<string> projectTreeWarnings = new();

        private sealed class ReadOnlyFileTabInfo
        {
            public string FilePath { get; }
            public ReadOnlyFileTabInfo(string filePath) => FilePath = filePath;
        }

        public MainForm()
        {
            Text = "PCE · IEC 61131-3 Engineering Studio";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1120, 720);
            Size = new Size(1480, 920);
            BackColor = Theme.Window;
            ForeColor = Theme.Text;
            Font = Theme.UiFont;
            AutoScaleMode = AutoScaleMode.Dpi;
            FormClosing += MainFormClosing;
            KeyPreview = true;

            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Theme.Window };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
            Controls.Add(root);
            root.Controls.Add(BuildMenu(), 0, 0);
            root.Controls.Add(BuildToolbar(), 0, 1);
            root.Controls.Add(BuildWorkspace(), 0, 2);
            root.Controls.Add(BuildStatusBar(), 0, 3);
            AddOutput("PCE Modern initialized. Open a project folder or an ST/IL source file to begin.");
            AddFbdWorkspaceTab();
            NewDocument();
            LoadWindowLayout();
            ApplyTheme();
        }

        private MenuStrip BuildMenu()
        {
            var menu = new MenuStrip { BackColor = Theme.Surface, ForeColor = Theme.Text, Renderer = new ToolStripProfessionalRenderer(new DarkColorTable()) };
            var file = new ToolStripMenuItem("File");
            file.DropDownItems.Add(CreateMenuItem("New ST/IL file", Keys.Control | Keys.N, (_, _) => NewDocument()));
            file.DropDownItems.Add(CreateMenuItem("Open file...", Keys.Control | Keys.O, (_, _) => OpenFile()));
            file.DropDownItems.Add(new ToolStripMenuItem("Open project folder...", null, (_, _) => OpenProjectFolder()));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(CreateMenuItem("Save", Keys.Control | Keys.S, (_, _) => SaveCurrent()));
            file.DropDownItems.Add(CreateMenuItem("Save All", Keys.Control | Keys.Shift | Keys.S, (_, _) => SaveAllDocuments()));
            file.DropDownItems.Add(new ToolStripMenuItem("Save As...", null, (_, _) => SaveCurrentAs()));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(CreateMenuItem("Close document", Keys.Control | Keys.W, (_, _) => CloseCurrentDocument()));
            file.DropDownItems.Add(new ToolStripMenuItem("Exit", null, (_, _) => Close()));

            var edit = new ToolStripMenuItem("Edit");
            edit.DropDownItems.Add(CreateMenuItem("Undo", Keys.Control | Keys.Z, (_, _) => CurrentEditor()?.UndoEdit()));
            edit.DropDownItems.Add(CreateMenuItem("Redo", Keys.Control | Keys.Y, (_, _) => CurrentEditor()?.RedoEdit()));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(CreateMenuItem("Cut", Keys.Control | Keys.X, (_, _) => CurrentEditor()?.CutText()));
            edit.DropDownItems.Add(CreateMenuItem("Copy", Keys.Control | Keys.C, (_, _) => CurrentEditor()?.CopyText()));
            edit.DropDownItems.Add(CreateMenuItem("Paste", Keys.Control | Keys.V, (_, _) => CurrentEditor()?.PasteText()));
            edit.DropDownItems.Add(CreateMenuItem("Select All", Keys.Control | Keys.A, (_, _) => CurrentEditor()?.SelectAllText()));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(CreateMenuItem("Find...", Keys.Control | Keys.F, (_, _) => FindInDocument()));

            var view = new ToolStripMenuItem("View");
            view.DropDownItems.Add(CreateMenuItem("Zoom In", Keys.Control | Keys.Oemplus, (_, _) => CurrentEditor()?.ZoomIn()));
            view.DropDownItems.Add(CreateMenuItem("Zoom Out", Keys.Control | Keys.OemMinus, (_, _) => CurrentEditor()?.ZoomOut()));
            view.DropDownItems.Add(CreateMenuItem("Reset Zoom", Keys.Control | Keys.D0, (_, _) => CurrentEditor()?.ResetZoom()));
            view.DropDownItems.Add(new ToolStripSeparator());
            projectExplorerMenuItem = new ToolStripMenuItem("Project Explorer") { Checked = true, CheckOnClick = true };
            projectExplorerMenuItem.CheckedChanged += (_, _) => SetProjectExplorerVisible(projectExplorerMenuItem.Checked);
            view.DropDownItems.Add(projectExplorerMenuItem);
            outputWindowMenuItem = new ToolStripMenuItem("Output / Diagnostics") { Checked = true, CheckOnClick = true };
            outputWindowMenuItem.CheckedChanged += (_, _) => SetOutputVisible(outputWindowMenuItem.Checked);
            view.DropDownItems.Add(outputWindowMenuItem);
            view.DropDownItems.Add(new ToolStripSeparator());
            darkThemeMenuItem = new ToolStripMenuItem("Dark theme") { Checked = Theme.IsDark, CheckOnClick = true };
            darkThemeMenuItem.CheckedChanged += (_, _) =>
            {
                Theme.SetDark(darkThemeMenuItem.Checked);
                ApplyTheme();
                SaveWindowLayout();
            };
            view.DropDownItems.Add(darkThemeMenuItem);
            view.DropDownItems.Add(new ToolStripMenuItem("Reset Window Layout", null, (_, _) => ResetWindowLayout(projectExplorerMenuItem, outputWindowMenuItem)));

            var project = new ToolStripMenuItem("Project");
            project.DropDownItems.Add(new ToolStripMenuItem("Open legacy PCE project...", null, (_, _) => OpenLegacyProject()));
            project.DropDownItems.Add(new ToolStripMenuItem("Open project folder...", null, (_, _) => OpenProjectFolder()));
            project.DropDownItems.Add(CreateMenuItem("Refresh project view", Keys.F5, (_, _) => RefreshProjectView()));
            project.DropDownItems.Add(new ToolStripSeparator());
            project.DropDownItems.Add(new ToolStripMenuItem("Validate active project", null, (_, _) => ValidateActiveProject()));
            project.DropDownItems.Add(new ToolStripMenuItem("Build (compiler migration pending)", null, (_, _) => ExplainBuildStatus()));
            var help = new ToolStripMenuItem("Help");
            help.DropDownItems.Add(new ToolStripMenuItem("Migration status", null, (_, _) => ShowMigrationStatus()));
            menu.Items.AddRange(new ToolStripItem[] { file, edit, view, project, help });
            MainMenuStrip = menu;
            return menu;
        }

        private static ToolStripMenuItem CreateMenuItem(string text, Keys shortcut, EventHandler click)
        {
            var item = new ToolStripMenuItem(text) { ShortcutKeys = shortcut };
            item.Click += click;
            return item;
        }

        private Control BuildToolbar()
        {
            toolStrip.Dock = DockStyle.Fill;
            toolStrip.BackColor = Theme.SurfaceRaised;
            toolStrip.ForeColor = Theme.Text;
            toolStrip.GripStyle = ToolStripGripStyle.Hidden;
            toolStrip.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());
            AddTool("＋ New", (_, _) => NewDocument());
            AddTool("Open", (_, _) => OpenFile());
            AddTool("Save", (_, _) => SaveCurrent(), true);
            toolStrip.Items.Add(new ToolStripSeparator());
            AddTool("Undo", (_, _) => CurrentEditor()?.UndoEdit());
            AddTool("Redo", (_, _) => CurrentEditor()?.RedoEdit());
            toolStrip.Items.Add(new ToolStripSeparator());
            AddTool("Find", (_, _) => FindInDocument());
            toolStrip.Items.Add(new ToolStripSeparator());
            AddTool("A+", (_, _) => CurrentEditor()?.ZoomIn());
            AddTool("A−", (_, _) => CurrentEditor()?.ZoomOut());
            AddTool("100%", (_, _) => CurrentEditor()?.ResetZoom());
            toolStrip.Items.Add(new ToolStripSeparator());
            AddTool("Validate", (_, _) => ValidateActiveProject(), true);
            AddTool("Build", (_, _) => ExplainBuildStatus());
            return toolStrip;
        }

        private void AddTool(string text, EventHandler click, bool primary = false)
        {
            var button = new ToolStripButton(text) { DisplayStyle = ToolStripItemDisplayStyle.Text, ForeColor = Theme.Text, BackColor = primary ? Theme.Accent : Theme.SurfaceRaised, Margin = new Padding(4, 5, 4, 5), Padding = new Padding(8, 3, 8, 3) };
            button.Click += click;
            toolStrip.Items.Add(button);
        }

        private Control BuildWorkspace()
        {
            var split = workspaceSplit = new SplitContainer { Size = new Size(1400, 800), Dock = DockStyle.Fill, SplitterDistance = 265, BackColor = Theme.Border, Panel1MinSize = 190, Panel2MinSize = 600 };
            split.Panel1.BackColor = Theme.Surface;
            split.Panel2.BackColor = Theme.Window;

            var left = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Theme.Surface, Padding = new Padding(10) };
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            var projectTitle = new Label { Text = "PROJECT EXPLORER", ForeColor = Theme.Muted, Font = Theme.UiFontBold, TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill };
            left.Controls.Add(projectTitle, 0, 0);
            projectTree.Dock = DockStyle.Fill;
            projectTree.BorderStyle = BorderStyle.None;
            projectTree.BackColor = Theme.Surface;
            projectTree.ForeColor = Theme.Text;
            projectTree.Font = Theme.UiFont;
            projectTree.HideSelection = false;
            projectTree.NodeMouseDoubleClick += (_, e) =>
            {
                if (e.Node.Tag is LegacyProjectTreeNode pouNode && pouNode.IsPouNode)
                {
                    if (pouNode.SourceFileExists)
                        OpenLegacyPouPreview(pouNode.SourceFilePath);
                    else
                        AddOutput("POU SOURCE MISSING: " + pouNode.SourceFilePath);
                    return;
                }

                if (e.Node.Tag is string path && File.Exists(path))
                {
                    if (string.Equals(Path.GetExtension(path), ".prj", StringComparison.OrdinalIgnoreCase))
                        OpenLegacyProject(path);
                    else
                        OpenDocument(path);
                }
            };
            left.Controls.Add(projectTree, 0, 1);
            split.Panel1.Controls.Add(left);

            var right = workspaceRight = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Theme.Window, Padding = new Padding(1) };
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 74));
            right.RowStyles.Add(new RowStyle(SizeType.Percent, 26));
            workspaceTabs.Dock = DockStyle.Fill;
            workspaceTabs.Font = Theme.UiFontBold;
            workspaceTabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            workspaceTabs.SizeMode = TabSizeMode.Fixed;
            workspaceTabs.ItemSize = new Size(190, 34);
            workspaceTabs.Padding = new Point(16, 6);
            workspaceTabs.DrawItem += DrawTab;
            workspaceTabs.SelectedIndexChanged += (_, _) => UpdateWindowTitle();
            workspaceTabs.MouseUp += WorkspaceTabsMouseUp;
            workspaceTabs.MouseDown += WorkspaceTabsMouseDown;
            var tabMenu = new ContextMenuStrip { Renderer = new ToolStripProfessionalRenderer(new DarkColorTable()) };
            tabMenu.Items.Add("Close", null, (_, _) => CloseCurrentDocument());
            tabMenu.Items.Add("Close All Documents", null, (_, _) => CloseAllDocumentTabs());
            workspaceTabs.ContextMenuStrip = tabMenu;
            right.Controls.Add(workspaceTabs, 0, 0);

            var panel = outputPanel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface, Padding = new Padding(10, 6, 10, 8) };
            var outputTitle = new Label { Text = "OUTPUT / DIAGNOSTICS", ForeColor = Theme.Muted, Font = Theme.UiFontBold, Dock = DockStyle.Top, Height = 24 };
            output.Dock = DockStyle.Fill;
            output.BackColor = Theme.Editor;
            output.ForeColor = Theme.Muted;
            output.BorderStyle = BorderStyle.None;
            output.Font = Theme.CodeFont;
            output.ReadOnly = true;
            var outputMenu = new ContextMenuStrip { Renderer = new ToolStripProfessionalRenderer(new DarkColorTable()) };
            outputMenu.Items.Add("Copy selected text", null, (_, _) => CopyOutputText(false));
            outputMenu.Items.Add("Copy all output", null, (_, _) => CopyOutputText(true));
            outputMenu.Items.Add(new ToolStripSeparator());
            outputMenu.Items.Add("Clear output", null, (_, _) => ClearOutput());
            output.ContextMenuStrip = outputMenu;
            panel.Controls.Add(output);
            panel.Controls.Add(outputTitle);
            right.Controls.Add(panel, 0, 1);
            split.Panel2.Controls.Add(right);
            return split;
        }


        private void SetProjectExplorerVisible(bool visible)
        {
            if (workspaceSplit == null) return;
            workspaceSplit.Panel1Collapsed = !visible;
            SetStatus(visible ? "Project Explorer shown" : "Project Explorer hidden");
        }

        private void SetOutputVisible(bool visible)
        {
            if (workspaceRight == null || outputPanel == null) return;
            workspaceRight.SuspendLayout();
            try
            {
                workspaceRight.RowStyles[0].SizeType = SizeType.Percent;
                workspaceRight.RowStyles[0].Height = visible ? 74 : 100;
                workspaceRight.RowStyles[1].SizeType = SizeType.Percent;
                workspaceRight.RowStyles[1].Height = visible ? 26 : 0;
                outputPanel.Visible = visible;
            }
            finally { workspaceRight.ResumeLayout(true); }
            SetStatus(visible ? "Output window shown" : "Output window hidden");
        }

        private void ResetWindowLayout(ToolStripMenuItem? projectExplorerItem, ToolStripMenuItem? outputWindowItem)
        {
            if (projectExplorerItem != null) projectExplorerItem.Checked = true;
            if (outputWindowItem != null) outputWindowItem.Checked = true;
            if (workspaceSplit != null)
            {
                workspaceSplit.Panel1Collapsed = false;
                if (workspaceSplit.Width > 900) workspaceSplit.SplitterDistance = 265;
            }
            SetOutputVisible(true);
            SetStatus("Window layout reset");
        }


        private void ApplyTheme()
        {
            BackColor = Theme.Window;
            ForeColor = Theme.Text;
            Font = Theme.UiFont;
            ApplyThemeToControls(this);

            foreach (TabPage page in workspaceTabs.TabPages)
                page.BackColor = Theme.Editor;

            statusLabel.ForeColor = Theme.Muted;
            statusLabel.BackColor = Theme.Surface;
            projectTree.BackColor = Theme.Surface;
            projectTree.ForeColor = Theme.Text;
            output.BackColor = Theme.Editor;
            output.ForeColor = Theme.Text;
            toolStrip.BackColor = Theme.SurfaceRaised;
            toolStrip.ForeColor = Theme.Text;
            toolStrip.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());
            Invalidate(true);
        }

        private static void ApplyThemeToControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is CodeEditorView editorView)
                {
                    editorView.ApplyTheme();
                    continue;
                }

                if (control is MenuStrip || control is ToolStrip)
                {
                    var strip = (ToolStrip)control;
                    strip.BackColor = Theme.Surface;
                    strip.ForeColor = Theme.Text;
                    strip.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());
                    foreach (ToolStripItem item in strip.Items)
                        ApplyThemeToToolStripItem(item);
                }
                else if (control is TreeView)
                {
                    control.BackColor = Theme.Surface;
                    control.ForeColor = Theme.Text;
                }
                else if (control is RichTextBox)
                {
                    control.BackColor = Theme.Editor;
                    control.ForeColor = Theme.Text;
                }
                else if (control is SplitContainer)
                {
                    control.BackColor = Theme.Border;
                    control.ForeColor = Theme.Text;
                }
                else if (control is TabControl)
                {
                    control.BackColor = Theme.Window;
                    control.ForeColor = Theme.Text;
                }
                else if (control is Label)
                {
                    control.BackColor = Theme.Surface;
                    control.ForeColor = Theme.Muted;
                }
                else if (control is Panel || control is TableLayoutPanel || control is TabPage)
                {
                    control.BackColor = Theme.Surface;
                    control.ForeColor = Theme.Text;
                }
                else
                {
                    control.ForeColor = Theme.Text;
                }

                ApplyThemeToControls(control);
            }
        }

        private static void ApplyThemeToToolStripItem(ToolStripItem item)
        {
            item.BackColor = Theme.Surface;
            item.ForeColor = Theme.Text;
            if (item is ToolStripDropDownItem dropDown)
                foreach (ToolStripItem child in dropDown.DropDownItems)
                    ApplyThemeToToolStripItem(child);
        }

        private void LoadWindowLayout()
        {
            var state = WindowLayoutStore.Load();
            if (state == null) return;

            Theme.SetDark(state.DarkTheme);
            if (darkThemeMenuItem != null) darkThemeMenuItem.Checked = state.DarkTheme;

            if (state.Width >= MinimumSize.Width && state.Height >= MinimumSize.Height)
            {
                var bounds = new Rectangle(state.Left, state.Top, state.Width, state.Height);
                var workingArea = Screen.AllScreens.Select(screen => screen.WorkingArea)
                    .FirstOrDefault(area => area.IntersectsWith(bounds));
                if (workingArea != Rectangle.Empty)
                {
                    bounds.Width = Math.Min(bounds.Width, workingArea.Width);
                    bounds.Height = Math.Min(bounds.Height, workingArea.Height);
                    bounds.X = Math.Max(workingArea.Left, Math.Min(bounds.X, workingArea.Right - bounds.Width));
                    bounds.Y = Math.Max(workingArea.Top, Math.Min(bounds.Y, workingArea.Bottom - bounds.Height));
                    Bounds = bounds;
                }
            }

            if (state.Maximized) WindowState = FormWindowState.Maximized;
            if (projectExplorerMenuItem != null) projectExplorerMenuItem.Checked = state.ProjectExplorerVisible;
            if (outputWindowMenuItem != null) outputWindowMenuItem.Checked = state.OutputVisible;

            if (workspaceSplit != null && state.ProjectExplorerWidth >= workspaceSplit.Panel1MinSize &&
                state.ProjectExplorerWidth <= Math.Max(workspaceSplit.Panel1MinSize, Width - workspaceSplit.Panel2MinSize))
                workspaceSplit.SplitterDistance = state.ProjectExplorerWidth;

            SetProjectExplorerVisible(state.ProjectExplorerVisible);
            SetOutputVisible(state.OutputVisible);
        }

        private void SaveWindowLayout()
        {
            var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            try
            {
                WindowLayoutStore.Save(new WindowLayoutState
                {
                    Left = bounds.Left,
                    Top = bounds.Top,
                    Width = bounds.Width,
                    Height = bounds.Height,
                    Maximized = WindowState == FormWindowState.Maximized,
                    ProjectExplorerVisible = projectExplorerMenuItem?.Checked ?? true,
                    OutputVisible = outputWindowMenuItem?.Checked ?? true,
                    DarkTheme = Theme.IsDark,
                    ProjectExplorerWidth = workspaceSplit?.SplitterDistance ?? 265
                });
            }
            catch (Exception ex)
            {
                AddOutput("Could not save window layout: " + ex.Message);
            }
        }

        private void AddFbdWorkspaceTab()
        {
            var page = new TabPage("FBD Workspace") { BackColor = Theme.Editor, ForeColor = Theme.Text };
            var message = new Label
            {
                Dock = DockStyle.Fill,
                Text = "FUNCTION BLOCK DIAGRAM WORKSPACE\r\n\r\nThe legacy FBD graph model, connectors, serialization and editing commands have not yet been ported.\r\nThis workspace is intentionally read-only until those services are migrated and regression-tested.",
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Theme.Muted,
                Font = Theme.UiFont
            };
            page.Controls.Add(message);
            workspaceTabs.TabPages.Add(page);
        }

        private Control BuildStatusBar()
        {
            var bar = new Panel { Dock = DockStyle.Fill, BackColor = Theme.AccentSoft, Padding = new Padding(12, 3, 12, 3) };
            statusLabel.Dock = DockStyle.Left;
            statusLabel.AutoSize = false;
            statusLabel.Width = 360;
            statusLabel.ForeColor = Color.FromArgb(155, 215, 255);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            var right = new Label { Text = ".NET Framework 4.8  |  Windows Forms  |  Native UI", Dock = DockStyle.Right, AutoSize = false, Width = 360, ForeColor = Theme.Text, TextAlign = ContentAlignment.MiddleRight };
            bar.Controls.Add(statusLabel);
            bar.Controls.Add(right);
            return bar;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            // Keep document navigation independent of the focused editor control.
            if ((keyData & Keys.Control) == Keys.Control &&
                (keyData & Keys.KeyCode) == Keys.Tab)
            {
                SelectAdjacentDocument((keyData & Keys.Shift) == Keys.Shift ? -1 : 1);
                return true;
            }

            if (keyData == (Keys.Control | Keys.W))
            {
                CloseCurrentDocument();
                return true;
            }

            if (keyData == Keys.F5)
            {
                RefreshProjectView();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SelectAdjacentDocument(int direction)
        {
            var count = workspaceTabs.TabPages.Count;
            if (count < 2) return;

            var current = workspaceTabs.SelectedIndex;
            if (current < 0) current = 0;
            var next = (current + direction + count) % count;
            workspaceTabs.SelectedIndex = next;
            CurrentEditor()?.FocusEditor();
            UpdateWindowTitle();
        }

        private void NewDocument()
        {
            var document = new EditorDocumentView();
            AddDocumentTab(document);
            SetStatus("New ST/IL document created");
        }

        private void AddDocumentTab(EditorDocumentView document)
        {
            var page = new TabPage(document.DocumentTitle) { BackColor = Theme.Editor, ForeColor = Theme.Text, Tag = document };
            document.DocumentChanged += (_, _) =>
            {
                page.Text = document.DocumentTitle;
                UpdateWindowTitle();
            };
            page.Controls.Add(document);
            workspaceTabs.TabPages.Add(page);
            workspaceTabs.SelectedTab = page;
            document.Editor.FocusEditor();
            UpdateWindowTitle();
        }

        private EditorDocumentView? CurrentDocument() => workspaceTabs.SelectedTab?.Tag as EditorDocumentView;
        private IEditorSurface? CurrentEditor() => CurrentDocument();

        private void OpenFile()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Open IEC source file",
                Filter = "IEC source files|*.st;*.il;*.scl;*.txt|Structured Text|*.st|Instruction List|*.il|All files|*.*",
                Multiselect = true
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            foreach (var file in dialog.FileNames) OpenDocument(file);
        }

        private enum ProjectFileOpenKind
        {
            EditableTextSource,
            LegacyProject,
            VisualEngineeringDocument,
            ProjectMetadata,
            Unsupported
        }

        private static ProjectFileOpenKind ClassifyProjectFile(string path)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".st":
                case ".il":
                case ".scl":
                case ".txt":
                    return ProjectFileOpenKind.EditableTextSource;
                case ".prj":
                    return ProjectFileOpenKind.LegacyProject;
                case ".fbd":
                case ".ld":
                case ".sfc":
                    return ProjectFileOpenKind.VisualEngineeringDocument;
                case ".xml":
                case ".tree":
                case ".project":
                case ".pce":
                    return ProjectFileOpenKind.ProjectMetadata;
                default:
                    return ProjectFileOpenKind.Unsupported;
            }
        }

        private void OpenDocument(string path)
        {
            string fullPath;
            try
            {
                fullPath = Path.GetFullPath(path);
                if (!File.Exists(fullPath))
                    throw new FileNotFoundException("The selected file does not exist.", fullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not access the selected file.\r\n" + ex.Message,
                    "Open file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var openKind = ClassifyProjectFile(fullPath);
            if (openKind == ProjectFileOpenKind.LegacyProject)
            {
                OpenLegacyProject(fullPath);
                return;
            }
            if (openKind == ProjectFileOpenKind.ProjectMetadata)
            {
                OpenReadOnlyMetadataFile(fullPath);
                return;
            }
            if (openKind != ProjectFileOpenKind.EditableTextSource)
            {
                var extension = Path.GetExtension(fullPath).ToLowerInvariant();
                var explanation = openKind == ProjectFileOpenKind.VisualEngineeringDocument
                    ? "This is a " + extension + " engineering diagram. The native FBD/Ladder/SFC editor and serializer have not been migrated yet. The file was not opened as text to avoid accidental corruption."
                    : "This file type is not supported by the native ST/IL text editor.";
                AddOutput("OPEN FILE: " + fullPath + " — " + explanation);
                MessageBox.Show(this, explanation, "File type not supported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (TabPage tab in workspaceTabs.TabPages)
            {
                if ((tab.Tag is EditorDocumentView existing && string.Equals(existing.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)) ||
                    (tab.Tag is ReadOnlyFileTabInfo readOnly && string.Equals(readOnly.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)))
                {
                    workspaceTabs.SelectedTab = tab;
                    return;
                }
            }
            try
            {
                AddDocumentTab(new EditorDocumentView(fullPath));
                SetStatus($"Opened {Path.GetFileName(fullPath)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not open the file.\r\n{ex.Message}", "Open file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenReadOnlyMetadataFile(string fullPath)
        {
            foreach (TabPage tab in workspaceTabs.TabPages)
            {
                if ((tab.Tag is ReadOnlyFileTabInfo existing &&
                    string.Equals(existing.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)) ||
                    (tab.Tag is EditorDocumentView openDocument &&
                    string.Equals(openDocument.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)))
                {
                    workspaceTabs.SelectedTab = tab;
                    return;
                }
            }

            const long maximumPreviewBytes = 2 * 1024 * 1024;
            try
            {
                var info = new FileInfo(fullPath);
                if (info.Length > maximumPreviewBytes)
                {
                    var message = "The metadata file is larger than 2 MB and was not loaded into the preview.";
                    AddOutput("METADATA PREVIEW: " + fullPath + " — " + message);
                    MessageBox.Show(this, message, "Metadata preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string content;
                using (var reader = new StreamReader(fullPath, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true))
                    content = reader.ReadToEnd();

                var preview = new RichTextBox
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    DetectUrls = false,
                    BorderStyle = BorderStyle.None,
                    BackColor = Theme.Editor,
                    ForeColor = Theme.Text,
                    Font = Theme.CodeFont,
                    WordWrap = false,
                    HideSelection = false,
                    Text = content
                };
                var page = new TabPage(Path.GetFileName(fullPath) + " [read-only]")
                {
                    BackColor = Theme.Editor,
                    ForeColor = Theme.Text,
                    Tag = new ReadOnlyFileTabInfo(fullPath)
                };
                page.Controls.Add(preview);
                workspaceTabs.TabPages.Add(page);
                workspaceTabs.SelectedTab = page;
                SetStatus("Read-only metadata preview: " + Path.GetFileName(fullPath));
                AddOutput("Opened read-only metadata preview: " + fullPath);
                UpdateWindowTitle();
            }
            catch (Exception ex)
            {
                AddOutput("METADATA PREVIEW ERROR: " + fullPath + " — " + ex.Message);
                MessageBox.Show(this, "Could not preview the metadata file.\r\n" + ex.Message,
                    "Metadata preview", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenLegacyPouPreview(string fullPath)
        {
            foreach (TabPage tab in workspaceTabs.TabPages)
            {
                if ((tab.Tag is ReadOnlyFileTabInfo existing &&
                    string.Equals(existing.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)) ||
                    (tab.Tag is EditorDocumentView openDocument &&
                    string.Equals(openDocument.FilePath, fullPath, StringComparison.OrdinalIgnoreCase)))
                {
                    workspaceTabs.SelectedTab = tab;
                    return;
                }
            }

            try
            {
                var document = LegacyPouSourceDocument.Load(fullPath);
                if (document.CanEdit)
                {
                    var editableDocument = new EditorDocumentView(document);
                    AddDocumentTab(editableDocument);
                    SetStatus("Opened editable " + document.Language + " POU: " + document.PouName);
                    AddOutput("Opened legacy POU source for editing: " + document.FilePath);
                    AddOutput("Only the existing ST/IL body is editable. POU identity, interface variables, actions and transitions remain unchanged.");
                    AddOutput("Saving updates the original plain-XML POU atomically and checks for external file changes first.");
                    UpdateWindowTitle();
                    return;
                }

                var preview = new CodeEditorView
                {
                    Dock = DockStyle.Fill,
                    IsReadOnly = true
                };
                preview.SetDocumentLanguage(document.Language);
                preview.SourceText = document.SourceText;
                var pouType = string.IsNullOrWhiteSpace(document.PouType) ? "POU" : document.PouType;
                var page = new TabPage(document.PouName + " · " + document.Language + " [read-only]")
                {
                    BackColor = Theme.Editor,
                    ForeColor = Theme.Text,
                    Tag = new ReadOnlyFileTabInfo(document.FilePath),
                    ToolTipText = pouType + " · " + document.StructureSummary + " · " + document.FilePath
                };
                page.Controls.Add(preview);
                workspaceTabs.TabPages.Add(page);
                workspaceTabs.SelectedTab = page;
                SetStatus("Read-only " + document.Language + " POU preview: " + document.PouName);
                AddOutput("Extracted " + document.Language + " body from legacy POU (native syntax view, read-only): " + document.FilePath);
                AddOutput("POU structure: " + document.StructureSummary + ". " + document.InterfaceSummary + ".");
                foreach (var variable in document.Variables)
                {
                    var declaration = string.IsNullOrWhiteSpace(variable.TypeName)
                        ? variable.Name
                        : variable.Name + " : " + variable.TypeName;
                    if (!string.IsNullOrWhiteSpace(variable.InitialValue))
                        declaration += " := " + variable.InitialValue;
                    AddOutput("  " + variable.Section + " / " + declaration);
                }
                if (!string.IsNullOrWhiteSpace(document.FullDisplayName))
                    AddOutput("Legacy display name: " + document.FullDisplayName);
                if (!string.IsNullOrWhiteSpace(document.UniqueId))
                    AddOutput("Legacy POU UID: " + document.UniqueId);
                AddOutput("This is a compressed persisted-XML preview. The source archive does not include the matching Zeta compressor, so editing and saving remain disabled.");
                UpdateWindowTitle();
            }
            catch (Exception ex)
            {
                AddOutput("POU PREVIEW ERROR: " + fullPath + " — " + ex.Message);
                MessageBox.Show(this, "Could not preview the legacy POU source.\r\n" + ex.Message,
                    "POU source preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void SaveCurrent()
        {
            var document = CurrentDocument();
            if (document is null) return;
            if (string.IsNullOrWhiteSpace(document.FilePath)) { SaveCurrentAs(); return; }
            try
            {
                document.Save();
                SetStatus($"Saved {Path.GetFileName(document.FilePath)}");
                UpdateWindowTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save the file.\r\n{ex.Message}", "Save file", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveAllDocuments()
        {
            var selected = workspaceTabs.SelectedTab;
            foreach (TabPage tab in workspaceTabs.TabPages)
            {
                if (!(tab.Tag is EditorDocumentView document) || !document.IsDirty) continue;
                workspaceTabs.SelectedTab = tab;
                if (string.IsNullOrWhiteSpace(document.FilePath))
                {
                    SaveCurrentAs();
                    if (document.IsDirty) { workspaceTabs.SelectedTab = selected; return; }
                }
                else
                {
                    try
                    {
                        if (!document.Save()) { workspaceTabs.SelectedTab = selected; return; }
                        SetStatus($"Saved {Path.GetFileName(document.FilePath)}");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, $"Could not save {document.DocumentTitle}.\r\n{ex.Message}", "Save All", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        workspaceTabs.SelectedTab = tab;
                        return;
                    }
                }
            }
            if (selected != null && !selected.IsDisposed) workspaceTabs.SelectedTab = selected;
            UpdateWindowTitle();
        }

        private void SaveCurrentAs()
        {
            var document = CurrentDocument();
            if (document is null) return;
            if (document.IsLegacyPouDocument)
            {
                MessageBox.Show(this,
                    "Save As is disabled for a legacy POU. Its identity and project references must be changed through the engineering project model.",
                    "Legacy POU", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var dialog = new SaveFileDialog
            {
                Title = "Save IEC source file",
                Filter = "Structured Text|*.st|Instruction List|*.il|Text file|*.txt|All files|*.*",
                DefaultExt = "st",
                AddExtension = true,
                FileName = Path.GetFileName(document.FilePath ?? "Untitled.st")
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                document.SaveAs(dialog.FileName);
                SetStatus($"Saved {Path.GetFileName(dialog.FileName)}");
                UpdateWindowTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Could not save the file.\r\n{ex.Message}", "Save As", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CloseCurrentDocument()
        {
            CloseTabPage(workspaceTabs.SelectedTab);
        }

        private void CloseTabPage(TabPage? page)
        {
            if (page == null || page.IsDisposed) return;
            if (page.Tag is EditorDocumentView document && !ConfirmDiscard(document)) return;
            workspaceTabs.TabPages.Remove(page);
            page.Dispose();
            if (workspaceTabs.TabPages.Count == 0) NewDocument();
            UpdateWindowTitle();
        }

        private void CloseAllDocumentTabs()
        {
            // Preflight every editable document before removing any document tab.
            // A Cancel never leaves the workspace half-closed; read-only previews
            // need no prompt but are closed with the other document tabs.
            var documents = workspaceTabs.TabPages.Cast<TabPage>()
                .Where(tab => tab.Tag is EditorDocumentView || tab.Tag is ReadOnlyFileTabInfo).ToList();

            foreach (var page in documents)
            {
                if (page.IsDisposed || !workspaceTabs.TabPages.Contains(page)) continue;
                workspaceTabs.SelectedTab = page;
                if (page.Tag is EditorDocumentView document && !ConfirmDiscard(document))
                {
                    workspaceTabs.SelectedTab = page;
                    return;
                }
            }

            foreach (var page in documents)
            {
                if (page.IsDisposed || !workspaceTabs.TabPages.Contains(page)) continue;
                workspaceTabs.TabPages.Remove(page);
                page.Dispose();
            }

            if (workspaceTabs.TabPages.Count == 0) NewDocument();
            UpdateWindowTitle();
        }

        private bool ConfirmDiscard(EditorDocumentView document)
        {
            if (!document.IsDirty) return true;
            var result = MessageBox.Show(this, $"Save changes to {document.DocumentTitle.TrimEnd(' ', '*')}?", "Unsaved changes", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.No) return true;
            var current = CurrentDocument();
            if (!ReferenceEquals(current, document))
            {
                foreach (TabPage tab in workspaceTabs.TabPages)
                    if (ReferenceEquals(tab.Tag, document)) workspaceTabs.SelectedTab = tab;
            }
            SaveCurrent();
            return !document.IsDirty;
        }

        private void MainFormClosing(object? sender, FormClosingEventArgs e)
        {
            if (closingAfterPrompt) return;
            foreach (TabPage tab in workspaceTabs.TabPages)
            {
                if (tab.Tag is EditorDocumentView document && !ConfirmDiscard(document))
                {
                    e.Cancel = true;
                    return;
                }
            }
            closingAfterPrompt = true;
            SaveWindowLayout();
        }

        private void OpenProjectFolder()
        {
            using var dialog = new FolderBrowserDialog { Description = "Select an IEC 61131-3 project folder" };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            activeLegacyProject = null;
            activeProjectFolder = Path.GetFullPath(dialog.SelectedPath);
            UpdateWindowTitle();
            PopulateProjectTree(activeProjectFolder);
            SetStatus(projectTreeWarnings.Count == 0
                ? $"Project folder: {activeProjectFolder}"
                : $"Project folder loaded with {projectTreeWarnings.Count} access warning(s)");
            AddOutput($"Loaded folder view: {activeProjectFolder}");
            ReportProjectTreeWarnings();
        }

        private void RefreshProjectView()
        {
            try
            {
                if (activeLegacyProject != null)
                {
                    var treeState = CaptureProjectTreeState();
                    var refreshed = LegacyProjectDescriptor.Load(activeLegacyProject.FilePath);
                    activeLegacyProject = refreshed;
                    PopulateLegacyProjectTree(refreshed);
                    RestoreProjectTreeState(treeState);
                    UpdateWindowTitle();
                    SetStatus("Legacy project view refreshed");
                    AddOutput("Refreshed read-only legacy project metadata: " + refreshed.FilePath);
                    return;
                }

                if (!string.IsNullOrWhiteSpace(activeProjectFolder))
                {
                    var treeState = CaptureProjectTreeState();
                    PopulateProjectTree(activeProjectFolder!);
                    RestoreProjectTreeState(treeState);
                    SetStatus(projectTreeWarnings.Count == 0
                        ? "Project folder view refreshed"
                        : $"Project view refreshed with {projectTreeWarnings.Count} access warning(s)");
                    AddOutput("Refreshed project folder view: " + activeProjectFolder);
                    ReportProjectTreeWarnings();
                    return;
                }

                SetStatus("No project folder is open");
            }
            catch (Exception ex)
            {
                AddOutput("PROJECT REFRESH ERROR: " + ex.Message);
                MessageBox.Show(this, "Could not refresh the project view.\r\n" + ex.Message,
                    "Refresh project", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenLegacyProject(string? filePath = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                using var dialog = new OpenFileDialog
                {
                    Title = "Open legacy PCE project",
                    Filter = "PCE project files (*.prj)|*.prj|All files|*.*",
                    CheckFileExists = true,
                    Multiselect = false
                };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                filePath = dialog.FileName;
            }

            if (string.IsNullOrWhiteSpace(filePath)) return;

            try
            {
                var descriptor = LegacyProjectDescriptor.Load(filePath!);
                activeProjectFolder = null;
                activeLegacyProject = descriptor;
                PopulateLegacyProjectTree(descriptor);
                UpdateWindowTitle();
                AddLegacyProjectSummaryTab(descriptor);
                AddOutput("Opened legacy PCE project container for read-only inspection: " + descriptor.FilePath);
                AddOutput("The legacy project model/compiler is not yet loaded; no project data was modified.");
                SetStatus("Legacy project inspected: " + descriptor.ProjectName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not inspect the legacy PCE project.\r\n" + ex.Message,
                    "Open legacy project", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AddOutput("PROJECT OPEN ERROR: " + ex.Message);
            }
        }

        private void AddLegacyProjectSummaryTab(LegacyProjectDescriptor descriptor)
        {
            foreach (TabPage existing in workspaceTabs.TabPages)
            {
                if (existing.Tag is string existingPath && string.Equals(existingPath, descriptor.FilePath, StringComparison.OrdinalIgnoreCase))
                {
                    workspaceTabs.SelectedTab = existing;
                    return;
                }
            }

            var page = new TabPage("Project: " + descriptor.ProjectName)
            {
                BackColor = Theme.Editor,
                ForeColor = Theme.Text,
                Tag = descriptor.FilePath
            };
            var summary = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                DetectUrls = true,
                BorderStyle = BorderStyle.None,
                BackColor = Theme.Editor,
                ForeColor = Theme.Text,
                Font = Theme.CodeFont,
                WordWrap = false,
                Text = descriptor.ToSummaryText()
            };
            page.Controls.Add(summary);
            workspaceTabs.TabPages.Add(page);
            workspaceTabs.SelectedTab = page;
            UpdateWindowTitle();
        }

        private void PopulateLegacyProjectTree(LegacyProjectDescriptor descriptor)
        {
            projectTree.BeginUpdate();
            projectTree.Nodes.Clear();

            var root = new TreeNode(descriptor.ProjectName + "  [PCE project]") { Tag = descriptor.ProjectDirectory };
            projectTree.Nodes.Add(root);

            var modelRoot = root.Nodes.Add("Engineering model  (" + descriptor.TreeNodeCount + " nodes)");
            foreach (var modelNode in descriptor.TreeNodes)
                modelRoot.Nodes.Add(CreateLegacyTreeNode(modelNode));

            var dataRoot = root.Nodes.Add("PCE data files  (" + descriptor.PceDataFiles.Count + ")");
            foreach (var path in descriptor.PceDataFiles
                .Where(path => new[] { ".xml", ".pou", ".st", ".il", ".fbd", ".ld", ".sfc", ".tree" }
                    .Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
                .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase))
            {
                var fileNode = dataRoot.Nodes.Add(Path.GetFileName(path));
                fileNode.Tag = path;
            }

            root.Expand();
            modelRoot.Expand();
            dataRoot.Expand();
            projectTree.EndUpdate();
        }

        private static TreeNode CreateLegacyTreeNode(LegacyProjectTreeNode modelNode)
        {
            var label = string.IsNullOrWhiteSpace(modelNode.Caption) ? "(unnamed)" : modelNode.Caption;
            if (!string.IsNullOrWhiteSpace(modelNode.Type))
                label += "  [" + modelNode.Type + "]";
            if (modelNode.IsPouNode)
            {
                label += modelNode.SourceFileExists ? "  [source found]" : "  [source missing]";
            }
            var node = new TreeNode(label)
            {
                Tag = modelNode.IsPouNode ? (object)modelNode : modelNode.Guid,
                ToolTipText = modelNode.IsPouNode
                    ? (modelNode.SourceFileExists ? "Double-click to inspect ST/IL source: " + modelNode.SourceFilePath : "Expected source file: " + modelNode.SourceFilePath)
                    : modelNode.Guid
            };
            foreach (var child in modelNode.Children)
                node.Nodes.Add(CreateLegacyTreeNode(child));
            return node;
        }

        private void PopulateProjectTree(string directory)
        {
            projectTreeWarnings.Clear();
            projectTree.BeginUpdate();
            try
            {
                projectTree.Nodes.Clear();
                var rootName = Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                var root = new TreeNode(string.IsNullOrWhiteSpace(rootName) ? directory : rootName) { Tag = directory };
                projectTree.Nodes.Add(root);
                if (!Directory.Exists(directory))
                {
                    AddProjectTreeWarning(root, "Project directory is unavailable or access is denied.", directory);
                    projectTreeWarnings.Add("Project directory is unavailable or access is denied: " + directory);
                }
                else
                {
                    AddDirectoryNodes(root, directory, 0);
                }
                root.Expand();
            }
            finally
            {
                projectTree.EndUpdate();
            }
        }

        private void AddDirectoryNodes(TreeNode parent, string directory, int depth)
        {
            if (depth > 5) return;

            foreach (var subDirectory in EnumerateDirectoriesForTree(directory, parent))
            {
                var name = Path.GetFileName(subDirectory);
                if (name is ".git" or "bin" or "obj" or ".vs" or "packages") continue;

                // Do not follow junctions/symbolic links: they can create cycles or
                // unexpectedly traverse outside the selected project directory.
                try
                {
                    var attributes = File.GetAttributes(subDirectory);
                    if ((attributes & FileAttributes.ReparsePoint) != 0) continue;
                }
                catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
                {
                    projectTreeWarnings.Add("Could not inspect directory '" + subDirectory + "': " + ex.Message);
                    var inaccessibleNode = parent.Nodes.Add(name);
                    inaccessibleNode.Tag = subDirectory;
                    AddProjectTreeWarning(inaccessibleNode, "Directory could not be inspected.", subDirectory);
                    continue;
                }

                var node = parent.Nodes.Add(name);
                node.Tag = subDirectory;
                AddDirectoryNodes(node, subDirectory, depth + 1);
            }

            foreach (var file in EnumerateProjectFilesForTree(directory, parent))
            {
                var node = parent.Nodes.Add(Path.GetFileName(file));
                node.Tag = file;
            }
        }

        private IEnumerable<string> EnumerateDirectoriesForTree(string directory, TreeNode parent)
        {
            try
            {
                return Directory.EnumerateDirectories(directory)
                    .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
            {
                var message = "Could not list subdirectories of '" + directory + "': " + ex.Message;
                projectTreeWarnings.Add(message);
                AddProjectTreeWarning(parent, "Subfolders could not be read.", directory);
                return Array.Empty<string>();
            }
        }

        private IEnumerable<string> EnumerateProjectFilesForTree(string directory, TreeNode parent)
        {
            try
            {
                return Directory.EnumerateFiles(directory)
                    .Where(file => new[] { ".st", ".il", ".scl", ".xml", ".project", ".pce", ".prj", ".tree" }
                        .Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                    .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch (Exception ex) when (ex is UnauthorizedAccessException || ex is IOException || ex is System.Security.SecurityException)
            {
                var message = "Could not list project files in '" + directory + "': " + ex.Message;
                projectTreeWarnings.Add(message);
                AddProjectTreeWarning(parent, "Project files could not be read.", directory);
                return Array.Empty<string>();
            }
        }

        private static void AddProjectTreeWarning(TreeNode parent, string message, string path)
        {
            var warning = parent.Nodes.Add("⚠ " + message);
            warning.ForeColor = Color.DarkOrange;
            warning.Tag = path;
        }

        private void ReportProjectTreeWarnings()
        {
            if (projectTreeWarnings.Count == 0) return;
            AddOutput("PROJECT EXPLORER: " + projectTreeWarnings.Count + " location(s) could not be fully read.");
            foreach (var warning in projectTreeWarnings.Take(20))
                AddOutput("  " + warning);
            if (projectTreeWarnings.Count > 20)
                AddOutput("  ... and " + (projectTreeWarnings.Count - 20) + " additional warning(s).");
        }

        private (HashSet<string> ExpandedPaths, string? SelectedPath) CaptureProjectTreeState()
        {
            var expanded = new HashSet<string>(StringComparer.Ordinal);
            foreach (TreeNode root in projectTree.Nodes)
                CaptureExpandedNodes(root, expanded);

            return (expanded, projectTree.SelectedNode?.FullPath);
        }

        private static void CaptureExpandedNodes(TreeNode node, HashSet<string> expanded)
        {
            if (node.IsExpanded) expanded.Add(node.FullPath);
            foreach (TreeNode child in node.Nodes)
                CaptureExpandedNodes(child, expanded);
        }

        private void RestoreProjectTreeState((HashSet<string> ExpandedPaths, string? SelectedPath) state)
        {
            foreach (TreeNode root in projectTree.Nodes)
                RestoreExpandedNodes(root, state.ExpandedPaths);

            if (!string.IsNullOrWhiteSpace(state.SelectedPath))
            {
                var selected = FindNodeByFullPath(state.SelectedPath!);
                if (selected != null)
                {
                    projectTree.SelectedNode = selected;
                    selected.EnsureVisible();
                }
            }
        }

        private static void RestoreExpandedNodes(TreeNode node, HashSet<string> expanded)
        {
            if (expanded.Contains(node.FullPath)) node.Expand();
            foreach (TreeNode child in node.Nodes)
                RestoreExpandedNodes(child, expanded);
        }

        private TreeNode? FindNodeByFullPath(string fullPath)
        {
            foreach (TreeNode root in projectTree.Nodes)
            {
                var found = FindNodeByFullPath(root, fullPath);
                if (found != null) return found;
            }
            return null;
        }

        private static TreeNode? FindNodeByFullPath(TreeNode node, string fullPath)
        {
            if (string.Equals(node.FullPath, fullPath, StringComparison.Ordinal)) return node;
            foreach (TreeNode child in node.Nodes)
            {
                var found = FindNodeByFullPath(child, fullPath);
                if (found != null) return found;
            }
            return null;
        }

        private void FindInDocument()
        {
            var editor = CurrentEditor();
            if (editor is null) return;
            using var dialog = new Form
            {
                Text = "Find / Replace", FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MinimizeBox = false, MaximizeBox = false,
                ShowInTaskbar = false, ClientSize = new Size(470, 184), BackColor = Theme.Surface, ForeColor = Theme.Text,
                Font = Theme.UiFont
            };
            var findLabel = new Label { Text = "Find:", AutoSize = true, Location = new Point(14, 14), ForeColor = Theme.Text };
            var findInput = new TextBox { Location = new Point(112, 10), Width = 340, BackColor = Theme.Editor, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            var replaceLabel = new Label { Text = "Replace with:", AutoSize = true, Location = new Point(14, 48), ForeColor = Theme.Text };
            var replaceInput = new TextBox { Location = new Point(112, 44), Width = 340, BackColor = Theme.Editor, ForeColor = Theme.Text, BorderStyle = BorderStyle.FixedSingle };
            var matchCase = new CheckBox { Text = "Match case", AutoSize = true, Location = new Point(112, 76), ForeColor = Theme.Text };
            var findNext = new Button { Text = "Find next", Location = new Point(112, 112), Width = 92, FlatStyle = FlatStyle.Flat, BackColor = Theme.Accent, ForeColor = Color.White };
            var replace = new Button { Text = "Replace", Location = new Point(210, 112), Width = 76, FlatStyle = FlatStyle.Flat, BackColor = Theme.SurfaceRaised, ForeColor = Theme.Text };
            var replaceAll = new Button { Text = "Replace all", Location = new Point(292, 112), Width = 92, FlatStyle = FlatStyle.Flat, BackColor = Theme.SurfaceRaised, ForeColor = Theme.Text };
            var close = new Button { Text = "Close", DialogResult = DialogResult.Cancel, Location = new Point(390, 112), Width = 62, FlatStyle = FlatStyle.Flat, BackColor = Theme.SurfaceRaised, ForeColor = Theme.Text };
            findNext.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(findInput.Text)) return;
                if (!editor.FindNext(findInput.Text, matchCase.Checked))
                    MessageBox.Show(dialog, "Text not found in the current document.", "Find", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            replace.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(findInput.Text)) return;
                if (editor.SourceText.Substring(editor.SelectionStart, editor.SelectionLength).Equals(findInput.Text,
                    matchCase.Checked ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase))
                    editor.ReplaceSelection(replaceInput.Text);
                if (!editor.FindNext(findInput.Text, matchCase.Checked))
                    MessageBox.Show(dialog, "No further match was found.", "Replace", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            replaceAll.Click += (_, _) =>
            {
                if (string.IsNullOrEmpty(findInput.Text)) return;
                var count = editor.ReplaceAll(findInput.Text, replaceInput.Text, matchCase.Checked);
                MessageBox.Show(dialog, $"Replaced {count} occurrence(s).", "Replace all", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            dialog.Controls.AddRange(new Control[] { findLabel, findInput, replaceLabel, replaceInput, matchCase, findNext, replace, replaceAll, close });
            dialog.CancelButton = close;
            dialog.Shown += (_, _) => findInput.Focus();
            dialog.ShowDialog(this);
        }

        private void ValidateActiveProject()
        {
            if (activeLegacyProject == null)
            {
                using var dialog = new OpenFileDialog
                {
                    Title = "Select PCE project to validate",
                    Filter = "PCE project files (*.prj)|*.prj|All files|*.*",
                    CheckFileExists = true,
                    Multiselect = false
                };
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                OpenLegacyProject(dialog.FileName);
                if (activeLegacyProject == null) return;
            }

            var project = activeLegacyProject;
            var errors = new List<string>();
            var warnings = new List<string>();
            var passed = new List<string>();

            if (File.Exists(project.FilePath)) passed.Add("Project file exists");
            else errors.Add("Project file is missing: " + project.FilePath);
            if (project.HasGlobalVariableManager) passed.Add("GlobalVariableManager node found");
            else warnings.Add("GlobalVariableManager node was not found in the project XML");
            if (project.HasProjectVersionNode) passed.Add("Project version metadata found");
            else warnings.Add("PCEProjectVersion metadata was not found");
            if (project.HasPceDirectory) passed.Add("PCE data directory exists");
            else errors.Add("PCE data directory is missing");
            if (project.HasTreeFile) passed.Add("Project tree parsed (" + project.TreeNodeCount + " nodes)");
            else errors.Add("Project .tree file was not found");

            var identifiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var duplicateIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CollectTreeIdentifiers(project.TreeNodes, identifiers, duplicateIds);
            if (duplicateIds.Count == 0) passed.Add("Tree node GUIDs are unique");
            else errors.Add("Duplicate tree node GUIDs: " + string.Join(", ", duplicateIds));

            if (project.TreeNodeCount == 0) warnings.Add("The engineering tree is empty");
            if (project.PceDataFiles.Count == 0) warnings.Add("No top-level files were found in the PCE data directory");
            else passed.Add(project.PceDataFiles.Count + " PCE data file(s) discovered");
            if (project.PouNodeCount > 0)
            {
                passed.Add(project.ExistingPouFileCount + " of " + project.PouNodeCount + " POU source file(s) resolved from the engineering tree");
                if (project.MissingPouFiles.Count > 0)
                    warnings.Add(project.MissingPouFiles.Count + " POU source file(s) referenced by the tree are missing");
                if (project.InvalidPouPaths.Count > 0)
                    errors.Add(project.InvalidPouPaths.Count + " POU/folder path(s) are invalid or outside the legacy FFB directory and were ignored");
            }
            else
            {
                warnings.Add("No supported POU unit nodes were found under the legacy FFB library root");
            }

            ValidateTreeNodeMetadata(project.TreeNodes, errors, warnings, passed);
            ValidateGlobalVariableNames(project, warnings, passed);
            ValidatePceDataFiles(project, errors, warnings, passed);

            var pouValidation = LegacyPouProjectValidator.Validate(project.PouFilePaths);
            if (pouValidation.CheckedCount > 0)
                passed.Add(pouValidation.EditableCount + " plain-XML ST/IL POU source(s) validated");
            if (pouValidation.CompressedReadOnlyCount > 0)
                warnings.Add(pouValidation.CompressedReadOnlyCount + " compressed POU source(s) decoded as read-only; compressed write-back is not supported");
            foreach (var issue in pouValidation.Issues)
                errors.Add("POU source validation failed: " + issue.FilePath + " — " + issue.Message);

            var lines = new List<string>
            {
                "PCE PROJECT VALIDATION",
                "Project: " + project.ProjectName,
                "Path: " + project.FilePath,
                "Validated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                string.Empty,
                "PASSED (" + passed.Count + ")"
            };
            lines.AddRange(passed.Select(x => "  ✓ " + x));
            lines.Add(string.Empty);
            lines.Add("WARNINGS (" + warnings.Count + ")");
            lines.AddRange(warnings.Select(x => "  ! " + x));
            lines.Add(string.Empty);
            lines.Add("ERRORS (" + errors.Count + ")");
            lines.AddRange(errors.Select(x => "  ✗ " + x));
            lines.Add(string.Empty);
            lines.Add("Validation includes project metadata, tree identifiers, readable top-level PCE XML files and referenced ST/IL POU source documents.");
            lines.Add("Compressed POU files are reported as read-only when the legacy decompressor is available.");
            lines.Add("This is a structural/source-document check, not an IEC compile or code-generation build.");

            AddOutput("Validation finished for " + project.ProjectName + ": " + errors.Count + " error(s), " + warnings.Count + " warning(s).");
            SetStatus(errors.Count == 0 ? "Project validation passed with " + warnings.Count + " warning(s)" : "Project validation found " + errors.Count + " error(s)");
            ShowReportTab("Validation: " + project.ProjectName, string.Join(Environment.NewLine, lines));
        }

        private static void ValidateTreeNodeMetadata(IEnumerable<LegacyProjectTreeNode> nodes, IList<string> errors, IList<string> warnings, IList<string> passed)
        {
            var missingGuid = 0;
            var missingCaption = 0;
            var visited = 0;
            Inspect(nodes);
            if (missingGuid == 0) passed.Add("All " + visited + " tree node(s) have identifiers");
            else warnings.Add(missingGuid + " tree node(s) have no GUID");
            if (missingCaption > 0) warnings.Add(missingCaption + " tree node(s) have no caption");

            void Inspect(IEnumerable<LegacyProjectTreeNode> items)
            {
                foreach (var item in items)
                {
                    visited++;
                    if (string.IsNullOrWhiteSpace(item.Guid) || string.Equals(item.Guid, "Not specified", StringComparison.OrdinalIgnoreCase)) missingGuid++;
                    if (string.IsNullOrWhiteSpace(item.Caption) || string.Equals(item.Caption, "Not specified", StringComparison.OrdinalIgnoreCase)) missingCaption++;
                    Inspect(item.Children);
                }
            }
        }


        private static void ValidateGlobalVariableNames(LegacyProjectDescriptor project, IList<string> warnings, IList<string> passed)
        {
            if (!project.HasGlobalVariableManager)
                return;

            var duplicateNames = project.GlobalVariableNames
                .GroupBy(name => name, StringComparer.OrdinalIgnoreCase)
                .Where(group => group.Count() > 1)
                .Select(group => group.Key)
                .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (project.GlobalVariableEntryCount > project.GlobalVariableNames.Count)
            {
                warnings.Add((project.GlobalVariableEntryCount - project.GlobalVariableNames.Count) +
                    " global variable entr(y/ies) have no usable name attribute");
            }

            if (duplicateNames.Count == 0)
                passed.Add("Global variable names are unique (case-insensitive)");
            else
                warnings.Add("Repeated global variable names (case-insensitive): " + string.Join(", ", duplicateNames));
        }

        private static void ValidatePceDataFiles(LegacyProjectDescriptor project, IList<string> errors, IList<string> warnings, IList<string> passed)
        {
            var xmlFiles = project.PceDataFiles.Where(path => string.Equals(Path.GetExtension(path), ".xml", StringComparison.OrdinalIgnoreCase)).ToList();
            var parsedXml = 0;
            var emptyFiles = 0;
            var unreadableFiles = 0;
            foreach (var path in project.PceDataFiles)
            {
                try
                {
                    var info = new FileInfo(path);
                    if (!info.Exists)
                    {
                        errors.Add("PCE data file disappeared after project load: " + Path.GetFileName(path));
                        continue;
                    }
                    if (info.Length == 0)
                    {
                        emptyFiles++;
                        continue;
                    }
                    if (!string.Equals(Path.GetExtension(path), ".xml", StringComparison.OrdinalIgnoreCase)) continue;

                    var settings = new System.Xml.XmlReaderSettings
                    {
                        DtdProcessing = System.Xml.DtdProcessing.Ignore,
                        XmlResolver = null,
                        IgnoreComments = true,
                        IgnoreWhitespace = true
                    };
                    using (var reader = System.Xml.XmlReader.Create(path, settings))
                        while (reader.Read()) { }
                    parsedXml++;
                }
                catch (UnauthorizedAccessException) { unreadableFiles++; }
                catch (IOException) { unreadableFiles++; }
                catch (System.Xml.XmlException ex)
                {
                    errors.Add("Malformed XML file " + Path.GetFileName(path) + ": " + ex.Message);
                }
            }

            if (xmlFiles.Count == 0) warnings.Add("No top-level XML data files were found for syntax validation");
            else passed.Add(parsedXml + " of " + xmlFiles.Count + " XML data file(s) parsed successfully");
            if (emptyFiles > 0) warnings.Add(emptyFiles + " empty PCE data file(s) found");
            if (unreadableFiles > 0) warnings.Add(unreadableFiles + " PCE data file(s) could not be read due to access or I/O errors");
        }

        private static void CollectTreeIdentifiers(IEnumerable<LegacyProjectTreeNode> nodes, ISet<string> seen, ISet<string> duplicates)
        {
            foreach (var node in nodes)
            {
                if (!string.IsNullOrWhiteSpace(node.Guid) && !string.Equals(node.Guid, "Not specified", StringComparison.OrdinalIgnoreCase))
                {
                    if (!seen.Add(node.Guid)) duplicates.Add(node.Guid);
                }
                CollectTreeIdentifiers(node.Children, seen, duplicates);
            }
        }

        private void ShowReportTab(string title, string content)
        {
            var page = new TabPage(title) { BackColor = Theme.Editor, ForeColor = Theme.Text, Tag = "report:" + title };
            var report = new RichTextBox
            {
                Dock = DockStyle.Fill, ReadOnly = true, DetectUrls = true,
                BorderStyle = BorderStyle.None, BackColor = Theme.Editor,
                ForeColor = Theme.Text, Font = Theme.CodeFont, WordWrap = false,
                Text = content
            };
            page.Controls.Add(report);
            workspaceTabs.TabPages.Add(page);
            workspaceTabs.SelectedTab = page;
        }

        private void ExplainBuildStatus()
        {
            AddOutput("BUILD NOT AVAILABLE: the legacy IEC compiler/build pipeline has not yet been ported and connected to this .NET Framework 4.8 host.");
            AddOutput("No build was run and no success is being reported. The next required migration is the parser/compiler service and its dependencies.");
            SetStatus("Build engine migration pending");
            MessageBox.Show(this, "The native editor is operational for opening and editing ST/IL files. The original IEC compile pipeline and FBD model are not connected yet, so Build is intentionally disabled.", "Build engine not migrated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowMigrationStatus()
        {
            MessageBox.Show(this,
                "Implemented in this migration slice:\r\n• Native .NET Framework 4.8 WinForms shell\r\n• ST/IL file open, edit, save and Save As\r\n• Syntax colouring, line numbers, breakpoints, basic completion menu and editor zoom\r\n• Editor zoom by Ctrl+Plus/Minus, Ctrl+Mouse Wheel and reset with Ctrl+0\r\n• Document tabs with close buttons, middle-click close, Ctrl+W, Ctrl+Tab and Ctrl+Shift+Tab navigation\r\n• Project Explorer refresh with F5 for folder and read-only legacy project views\r\n• Project folder/file explorer\r\n• Read-only parsing of legacy .prj metadata and .tree hierarchy\r\n• Structural project validation (missing components and duplicate tree GUID checks)\r\n• Legacy engineering tree nodes and PCE data files displayed in Project Explorer\r\n\r\nStill to port:\r\n• Legacy object deserialization into editable engineering objects\r\n• Legacy IEC parser/compiler/build services\r\n• FBD/Ladder/SFC editors and graph serialization\r\n• Toolbox, property panels, full diagnostics and language intelligence",
                "Migration status", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void WorkspaceTabsMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            for (var i = 0; i < workspaceTabs.TabCount; i++)
            {
                var bounds = workspaceTabs.GetTabRect(i);
                if (!GetTabCloseBounds(bounds).Contains(e.Location)) continue;
                workspaceTabs.SelectedIndex = i;
                CloseTabPage(workspaceTabs.TabPages[i]);
                return;
            }
        }

        private void WorkspaceTabsMouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Middle) return;
            for (var i = 0; i < workspaceTabs.TabCount; i++)
                if (workspaceTabs.GetTabRect(i).Contains(e.Location))
                {
                    CloseTabPage(workspaceTabs.TabPages[i]);
                    break;
                }
        }

        private static Rectangle GetTabCloseBounds(Rectangle tabBounds)
        {
            const int size = 14;
            return new Rectangle(tabBounds.Right - size - 7, tabBounds.Top + (tabBounds.Height - size) / 2, size, size);
        }

        private void DrawTab(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= workspaceTabs.TabPages.Count) return;
            var selected = e.Index == workspaceTabs.SelectedIndex;
            using var brush = new SolidBrush(selected ? Theme.SurfaceRaised : Theme.Window);
            e.Graphics.FillRectangle(brush, e.Bounds);
            var closeBounds = GetTabCloseBounds(e.Bounds);
            var textBounds = Rectangle.FromLTRB(e.Bounds.Left + 7, e.Bounds.Top, closeBounds.Left - 4, e.Bounds.Bottom);
            TextRenderer.DrawText(e.Graphics, workspaceTabs.TabPages[e.Index].Text, Theme.UiFontBold, textBounds,
                selected ? Theme.Text : Theme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            var closeColor = selected ? Theme.Text : Theme.Muted;
            using (var pen = new Pen(closeColor, 1.6f))
            {
                e.Graphics.DrawLine(pen, closeBounds.Left + 4, closeBounds.Top + 4, closeBounds.Right - 4, closeBounds.Bottom - 4);
                e.Graphics.DrawLine(pen, closeBounds.Right - 4, closeBounds.Top + 4, closeBounds.Left + 4, closeBounds.Bottom - 4);
            }
            if (selected)
                using (var pen = new Pen(Theme.Accent, 2)) e.Graphics.DrawLine(pen, e.Bounds.Left + 8, e.Bounds.Bottom - 2, e.Bounds.Right - 8, e.Bounds.Bottom - 2);
        }

        private void UpdateWindowTitle()
        {
            var document = CurrentDocument();
            var projectLabel = activeLegacyProject == null ? string.Empty : " [" + activeLegacyProject.ProjectName + "]";
            Text = $"{document?.DocumentTitle ?? "No document"}{projectLabel} — PCE · IEC 61131-3 Engineering Studio";
            if (document is not null && workspaceTabs.SelectedTab is { } page) page.Text = document.DocumentTitle;
        }

        private void SetStatus(string message) => statusLabel.Text = "● " + message;

        private void AddOutput(string message)
        {
            if (output.IsDisposed) return;
            output.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}\r\n");
        }

        private void CopyOutputText(bool all)
        {
            var text = all || output.SelectionLength == 0
                ? output.Text
                : output.SelectedText;
            if (string.IsNullOrEmpty(text)) return;

            try
            {
                Clipboard.SetText(text);
                SetStatus(all || output.SelectionLength == 0 ? "Output copied" : "Selected output copied");
            }
            catch (ExternalException ex)
            {
                AddOutput("CLIPBOARD ERROR: " + ex.Message);
                SetStatus("Could not copy output");
            }
        }

        private void ClearOutput()
        {
            output.Clear();
            SetStatus("Output cleared");
        }

        private sealed class DarkColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder => Theme.Border;
            public override Color MenuItemSelected => Theme.SurfaceRaised;
            public override Color MenuItemSelectedGradientBegin => Theme.SurfaceRaised;
            public override Color MenuItemSelectedGradientEnd => Theme.SurfaceRaised;
            public override Color ToolStripDropDownBackground => Theme.Surface;
            public override Color ImageMarginGradientBegin => Theme.Surface;
            public override Color ImageMarginGradientMiddle => Theme.Surface;
            public override Color ImageMarginGradientEnd => Theme.Surface;
            public override Color MenuItemPressedGradientBegin => Theme.AccentSoft;
            public override Color MenuItemPressedGradientEnd => Theme.AccentSoft;
        }
    }
}
