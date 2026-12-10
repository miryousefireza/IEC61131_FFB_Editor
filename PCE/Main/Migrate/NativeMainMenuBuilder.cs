using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Builds the legacy main-menu hierarchy with standard WinForms MenuStrip items.
    /// Handler resolution is supplied by the owning form so this class has no dependency
    /// on XPMenus or on the concrete MainFormNew type.
    /// </summary>
    public static class NativeMainMenuBuilder
    {
        private static readonly string[] RootKeys =
        {
            "pbiFile", "pbiEditMenu", "pbiViewMenu", "pbiBuild",
            "pbiToolsMenu", "pbiWindow", "parentBarItem13"
        };

        private static readonly string[] RootCaptions =
        {
            "&File", "Edit", "View", "Build", "Tools", "Window", "Help"
        };

        public static MenuStrip Build(Func<string, EventHandler> resolveHandler,
            out Dictionary<string, ToolStripMenuItem> commandItems, params ImageList[] imageLists)
        {
            if (resolveHandler == null)
                throw new ArgumentNullException("resolveHandler");

            commandItems = new Dictionary<string, ToolStripMenuItem>(StringComparer.Ordinal);
            var menu = new MenuStrip
            {
                Name = "nativeMainMenuStrip",
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden,
                RenderMode = ToolStripRenderMode.System
            };

            var roots = new Dictionary<string, ToolStripMenuItem>(StringComparer.Ordinal);
            for (var i = 0; i < RootKeys.Length; i++)
            {
                var root = new ToolStripMenuItem(RootCaptions[i]) { Name = RootKeys[i] };
                roots.Add(RootKeys[i], root);
                menu.Items.Add(root);
                commandItems.Add(RootKeys[i], root);
            }

            var groups = new Dictionary<string, ToolStripMenuItem>(StringComparer.Ordinal);

            foreach (var definition in NativeMainMenuCommandCatalog.All)
            {
                var item = new ToolStripMenuItem(definition.Text)
                {
                    Name = definition.Key,
                    Visible = definition.Visible,
                    Tag = definition.Key
                };

                var handler = resolveHandler(definition.HandlerName);
                if (handler == null)
                    throw new InvalidOperationException("No native menu handler was resolved for " + definition.HandlerName + ".");
                item.Click += handler;
                ApplyShortcut(item, definition.Key);
                ApplyImage(item, definition.Key, imageLists);

                ToolStripItemCollection destination;
                switch (definition.Key)
                {
                    case "biOpenLocalProject":
                        destination = GetOrAddGroup(groups, commandItems, roots["pbiFile"], "biOpen", "&Open").DropDownItems;
                        break;
                    case "biSelect":
                    case "biSelectArea":
                    case "biSelectPointer":
                        destination = GetOrAddGroup(groups, commandItems, roots["pbiEditMenu"], "pbiSelectTools", "Select Tools").DropDownItems;
                        break;
                    case "biViewProjectExplorer":
                    case "biViewToolbox":
                    case "biViewPropertyGrid":
                    case "biViewVariableBrowser":
                    case "biViewErrorlist":
                    case "biViewOutput":
                    case "biViewSearchResults":
                    case "biVewOverview":
                    case "biResetLayout":
                        destination = GetOrAddGroup(groups, commandItems, roots["pbiViewMenu"], "pbiWindowMenu", "Window").DropDownItems;
                        break;
                    default:
                        destination = GetRoot(roots, definition.MenuGroup).DropDownItems;
                        break;
                }

                AddSeparatorIfRequired(destination, definition.Key);
                destination.Add(item);
                commandItems.Add(definition.Key, item);
            }

            return menu;
        }

        private static ToolStripMenuItem GetOrAddGroup(IDictionary<string, ToolStripMenuItem> groups,
            IDictionary<string, ToolStripMenuItem> commandItems, ToolStripMenuItem parent, string key, string caption)
        {
            ToolStripMenuItem group;
            if (groups.TryGetValue(key, out group))
                return group;

            group = new ToolStripMenuItem(caption) { Name = key };
            groups.Add(key, group);
            commandItems.Add(key, group);
            parent.DropDownItems.Add(group);
            return group;
        }

        private static void ApplyImage(ToolStripMenuItem item, string key, ImageList[] imageLists)
        {
            int listIndex = -1;
            int imageIndex = -1;

            switch (key)
            {
                case "biNewProject": listIndex = 0; imageIndex = 0; break;
                case "biOpenLocalProject": listIndex = 0; imageIndex = 1; break;
                case "biCloseProject": listIndex = 0; imageIndex = 5; break;
                case "biCancelLoadProject": listIndex = 0; imageIndex = 6; break;
                case "biSaveProject": listIndex = 0; imageIndex = 3; break;
                case "biSaveAs": listIndex = 0; imageIndex = 4; break;
                case "biPrint": listIndex = 0; imageIndex = 4; break;
                case "biUndo": listIndex = 1; imageIndex = 5; break;
                case "biRedo": listIndex = 1; imageIndex = 3; break;
                case "biCut": listIndex = 1; imageIndex = 1; break;
                case "biCopy": listIndex = 1; imageIndex = 0; break;
                case "biPaste": listIndex = 1; imageIndex = 2; break;
                case "biDelete": listIndex = 1; imageIndex = 6; break;
                case "biFind": listIndex = 1; imageIndex = 4; break;
                case "biSelectArea": listIndex = 1; imageIndex = 9; break;
                case "biSelectPointer": listIndex = 1; imageIndex = 8; break;
                case "biViewProjectExplorer": listIndex = 4; imageIndex = 5; break;
                case "biViewToolbox": listIndex = 4; imageIndex = 8; break;
                case "biViewPropertyGrid": listIndex = 4; imageIndex = 6; break;
                case "biViewErrorlist": listIndex = 4; imageIndex = 3; break;
                case "biViewOutput": listIndex = 4; imageIndex = 4; break;
                case "biZoomin": listIndex = 3; imageIndex = 1; break;
                case "biZoomout": listIndex = 3; imageIndex = 0; break;
                case "biCheckPage": listIndex = 2; imageIndex = 1; break;
                case "biBuildProject": listIndex = 2; imageIndex = 0; break;
                case "biRebuildProject": listIndex = 2; imageIndex = 3; break;
                case "biHelp": listIndex = 5; imageIndex = 0; break;
            }

            if (listIndex >= 0 && imageLists != null && listIndex < imageLists.Length &&
                imageLists[listIndex] != null && imageIndex >= 0 && imageIndex < imageLists[listIndex].Images.Count)
            {
                item.Image = imageLists[listIndex].Images[imageIndex];
                item.ImageScaling = ToolStripItemImageScaling.SizeToFit;
            }
        }

        private static void ApplyShortcut(ToolStripMenuItem item, string key)
        {
            switch (key)
            {
                case "biNewProject": item.ShortcutKeys = Keys.Control | Keys.N; break;
                case "biSaveProject": item.ShortcutKeys = Keys.Control | Keys.S; break;
                case "biSaveAs": item.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S; break;
                case "biPrint": item.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P; break;
                case "biFileExit": item.ShortcutKeys = Keys.Control | Keys.E; break;
                case "biUndo": item.ShortcutKeys = Keys.Control | Keys.Z; break;
                case "biRedo": item.ShortcutKeys = Keys.Control | Keys.Y; break;
                case "biCut": item.ShortcutKeys = Keys.Control | Keys.X; break;
                case "biCopy": item.ShortcutKeys = Keys.Control | Keys.C; break;
                case "biPaste": item.ShortcutKeys = Keys.Control | Keys.V; break;
                case "biDelete": item.ShortcutKeys = Keys.Delete; break;
                case "biFind": item.ShortcutKeys = Keys.Control | Keys.F; break;
                case "biFindNext": item.ShortcutKeys = Keys.F3; break;
                case "biReplace": item.ShortcutKeys = Keys.Control | Keys.H; break;
                case "biSelectAll": item.ShortcutKeys = Keys.Control | Keys.A; break;
            }
        }

        private static ToolStripMenuItem GetRoot(IDictionary<string, ToolStripMenuItem> roots, string group)
        {
            switch (group)
            {
                case "File": return roots["pbiFile"];
                case "Edit": return roots["pbiEditMenu"];
                case "View": return roots["pbiViewMenu"];
                case "Build": return roots["pbiBuild"];
                case "Tools": return roots["pbiToolsMenu"];
                case "Window": return roots["pbiWindow"];
                case "Help": return roots["parentBarItem13"];
                default: throw new InvalidOperationException("Unknown native menu group: " + group);
            }
        }

        private static void AddSeparatorIfRequired(ToolStripItemCollection items, string key)
        {
            string previous = items.Count == 0 ? null : items[items.Count - 1].Name;
            bool separator =
                (key == "biCloseCurrentPage" && previous == "biOpen") ||
                (key == "biCancelLoadProject" && previous == "biCloseProject") ||
                (key == "biSaveProject" && previous == "biCancelLoadProject") ||
                (key == "biPrint" && previous == "biSaveAs") ||
                (key == "biCut" && previous == "biRedo") ||
                (key == "biFind" && previous == "biDelete") ||
                (key == "biSelectAll" && previous == "pbiSelectTools") ||
                (key == "biZoomin" && previous == "pbiWindowMenu") ||
                (key == "biRebuildProject" && previous == "biBuildProject") ||
                (key == "biImportFromExcel" && previous == "biExportToExcel") ||
                (key == "biWindowTileHorizental" && previous == "biWindowCascade") ||
                (key == "biCloseAllWindows" && previous == "biWindowTileVertical") ||
                (key == "biAbout" && previous == "biHelpSearch");

            if (separator)
                items.Add(new ToolStripSeparator());
        }
    }
}
