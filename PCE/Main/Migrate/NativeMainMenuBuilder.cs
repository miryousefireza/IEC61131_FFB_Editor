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
            out Dictionary<string, ToolStripMenuItem> commandItems)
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

            var openGroup = AddGroup(roots["pbiFile"], "biOpen", "&Open");
            var selectGroup = AddGroup(roots["pbiEditMenu"], "pbiSelectTools", "Select Tools");
            var viewGroup = AddGroup(roots["pbiViewMenu"], "pbiWindowMenu", "Window");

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

                ToolStripItemCollection destination;
                switch (definition.Key)
                {
                    case "biOpenLocalProject":
                        destination = openGroup.DropDownItems;
                        break;
                    case "biSelect":
                    case "biSelectArea":
                    case "biSelectPointer":
                        destination = selectGroup.DropDownItems;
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
                        destination = viewGroup.DropDownItems;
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

        private static ToolStripMenuItem AddGroup(ToolStripMenuItem parent, string key, string caption)
        {
            var group = new ToolStripMenuItem(caption) { Name = key };
            parent.DropDownItems.Add(group);
            return group;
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
