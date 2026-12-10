using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Describes one legacy MainForm command without depending on XPMenus types.
    /// The catalog is the compatibility source for the native MenuStrip/ToolStrip
    /// migration; command handlers remain owned by MainFormNew.
    /// </summary>
    public sealed class NativeMainMenuCommandDefinition
    {
        public NativeMainMenuCommandDefinition(string key, string menuGroup, string text, string handlerName, bool visible)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("A command key is required.", "key");
            if (string.IsNullOrEmpty(menuGroup)) throw new ArgumentException("A menu group is required.", "menuGroup");
            if (string.IsNullOrEmpty(text)) throw new ArgumentException("A command caption is required.", "text");
            if (string.IsNullOrEmpty(handlerName)) throw new ArgumentException("A command handler is required.", "handlerName");

            Key = key;
            MenuGroup = menuGroup;
            Text = text;
            HandlerName = handlerName;
            Visible = visible;
        }

        public string Key { get; private set; }
        public string MenuGroup { get; private set; }
        public string Text { get; private set; }
        public string HandlerName { get; private set; }
        public bool Visible { get; private set; }
    }

    /// <summary>
    /// Vendor-neutral inventory of the 47 click-bound commands in the legacy
    /// MainFormNew designer. Captions and handler names intentionally preserve
    /// current source behavior, including legacy naming quirks.
    /// </summary>
    public static class NativeMainMenuCommandCatalog
    {
        private static readonly ReadOnlyCollection<NativeMainMenuCommandDefinition> commands =
            new ReadOnlyCollection<NativeMainMenuCommandDefinition>(new[]
            {
                new NativeMainMenuCommandDefinition("biNewProject", "File", "&New Project", "biNewProject_Click", true),
                new NativeMainMenuCommandDefinition("biOpenLocalProject", "File", "Local Project", "biOpenLocalProject_Click", true),
                new NativeMainMenuCommandDefinition("biCloseCurrentPage", "File", "&Close", "biCloseCurrentPage_Click", true),
                new NativeMainMenuCommandDefinition("biCloseProject", "File", "Close Project", "biCloseProject_Click", true),
                new NativeMainMenuCommandDefinition("biCancelLoadProject", "File", "Cancel Load", "biCancelLoadProject_Click", true),
                new NativeMainMenuCommandDefinition("biSaveProject", "File", "&Save", "biSaveProject_Click", true),
                new NativeMainMenuCommandDefinition("biSaveAs", "File", "Save As...", "biSaveAll_Click", true),
                new NativeMainMenuCommandDefinition("biPrint", "File", "Print...", "biPrint_Click", true),
                new NativeMainMenuCommandDefinition("biFileExit", "File", "Exit", "biFileExit_Click", true),

                new NativeMainMenuCommandDefinition("biUndo", "Edit", "Undo", "biUndo_Click", true),
                new NativeMainMenuCommandDefinition("biRedo", "Edit", "Redo", "biRedo_Click", true),
                new NativeMainMenuCommandDefinition("biCut", "Edit", "Cut", "biCut_Click", true),
                new NativeMainMenuCommandDefinition("biCopy", "Edit", "Copy", "biCopy_Click", true),
                new NativeMainMenuCommandDefinition("biPaste", "Edit", "Paste", "biPaste_Click", true),
                new NativeMainMenuCommandDefinition("biDelete", "Edit", "Delete", "biDelete_Click", true),
                new NativeMainMenuCommandDefinition("biFind", "Edit", "FindDialog", "biFind_Click", true),
                new NativeMainMenuCommandDefinition("biFindNext", "Edit", "FindDialog Next", "biFindNext_Click", true),
                new NativeMainMenuCommandDefinition("biReplace", "Edit", "Replace", "biReplace_Click", false),
                new NativeMainMenuCommandDefinition("biSelect", "Edit", "Select", "biSelect_Click", true),
                new NativeMainMenuCommandDefinition("biSelectArea", "Edit", "Select Area", "biSelectArea_Click", true),
                new NativeMainMenuCommandDefinition("biSelectPointer", "Edit", "Pointer", "biSelectPointer_Click", true),
                new NativeMainMenuCommandDefinition("biSelectAll", "Edit", "Select All", "biSelectAll_Click", true),

                new NativeMainMenuCommandDefinition("biViewProjectExplorer", "View", "Project Explorer", "biViewProjectExplorer_Click", true),
                new NativeMainMenuCommandDefinition("biViewToolbox", "View", "Toolbox", "biViewToolbox_Click", true),
                new NativeMainMenuCommandDefinition("biViewPropertyGrid", "View", "Property Grid", "biViewPropertyGrid_Click", true),
                new NativeMainMenuCommandDefinition("biViewVariableBrowser", "View", "Variable Browser", "biViewVariableBrowser_Click", true),
                new NativeMainMenuCommandDefinition("biViewErrorlist", "View", "Error List", "biViewErrorlist_Click", true),
                new NativeMainMenuCommandDefinition("biViewOutput", "View", "Output", "biViewOutput_Click", true),
                new NativeMainMenuCommandDefinition("biViewSearchResults", "View", "Search Results", "biViewSearchResults_Click", true),
                new NativeMainMenuCommandDefinition("biVewOverview", "View", "Overview", "biVewOverview_Click", true),
                new NativeMainMenuCommandDefinition("biResetLayout", "View", "Reset Layout", "biResetLayout_Click", true),
                new NativeMainMenuCommandDefinition("biZoomin", "View", "Zoom In", "biZoomin_Click", true),
                new NativeMainMenuCommandDefinition("biZoomout", "View", "Zoom Out", "biZoomout_Click", true),

                new NativeMainMenuCommandDefinition("biCheckPage", "Build", "Check Page", "biCheckPage_Click", true),
                new NativeMainMenuCommandDefinition("biBuildProject", "Build", "Builld Project", "biBuildProject_Click", true),
                new NativeMainMenuCommandDefinition("biRebuildProject", "Build", "Rebuild Project", "biRebuildProject_Click", true),

                new NativeMainMenuCommandDefinition("biExportToExcel", "Tools", "Export To Excel", "biExportToExcel_Click", true),
                new NativeMainMenuCommandDefinition("biImportFromExcel", "Tools", "Import From Excel", "biImportFromExcel_Click", true),

                new NativeMainMenuCommandDefinition("biTabbedMDI", "Window", "Tabbed MDI", "biTabbedMDI_Click", true),
                new NativeMainMenuCommandDefinition("biWindowCascade", "Window", "Cascade", "biWindowCascade_Click", true),
                new NativeMainMenuCommandDefinition("biWindowTileHorizental", "Window", "Tile Horizental", "biWindowTileHorizental_Click", true),
                new NativeMainMenuCommandDefinition("biWindowTileVertical", "Window", "Tile Vertical", "biWindowTileVertical_Click", true),
                new NativeMainMenuCommandDefinition("biCloseAllWindows", "Window", "Close All Windows", "biCloseAllWindows_Click", true),

                new NativeMainMenuCommandDefinition("biHelp", "Help", "Contents", "biHelp_Click", true),
                new NativeMainMenuCommandDefinition("biHelpIndex", "Help", "Index", "biHelpIndex_Click", true),
                new NativeMainMenuCommandDefinition("biHelpSearch", "Help", "Search", "biHelpSearch_Click", true),
                new NativeMainMenuCommandDefinition("biAbout", "Help", "About", "biAbout_Click", true)
            });

        public static IList<NativeMainMenuCommandDefinition> All
        {
            get { return commands; }
        }

        public static NativeMainMenuCommandDefinition Find(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;

            for (int i = 0; i < commands.Count; i++)
            {
                if (string.Equals(commands[i].Key, key, StringComparison.Ordinal))
                    return commands[i];
            }

            return null;
        }
    }
}
