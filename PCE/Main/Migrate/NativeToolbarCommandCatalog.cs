using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Describes one legacy toolbar without depending on Syncfusion XPMenus.
    /// Item keys intentionally refer to the stable IDs in the legacy designer.
    /// </summary>
    public sealed class NativeToolbarDefinition
    {
        private readonly ReadOnlyCollection<string> itemKeys;

        public NativeToolbarDefinition(string key, string caption, string[] itemKeys)
        {
            if (string.IsNullOrEmpty(key)) throw new ArgumentException("A toolbar key is required.", "key");
            if (string.IsNullOrEmpty(caption)) throw new ArgumentException("A toolbar caption is required.", "caption");
            if (itemKeys == null) throw new ArgumentNullException("itemKeys");

            Key = key;
            Caption = caption;
            this.itemKeys = new ReadOnlyCollection<string>((string[])itemKeys.Clone());
        }

        public string Key { get; private set; }
        public string Caption { get; private set; }
        public IList<string> ItemKeys { get { return itemKeys; } }
    }

    /// <summary>
    /// Vendor-neutral inventory of the seven legacy XPMenus toolbars.
    /// Order and item identities are copied from MainFormNew.Designer.cs.
    /// </summary>
    public static class NativeToolbarCommandCatalog
    {
        private static readonly ReadOnlyCollection<NativeToolbarDefinition> toolbars =
            new ReadOnlyCollection<NativeToolbarDefinition>(new[]
            {
                new NativeToolbarDefinition("barZoom", "Zoom", new[] { "biZoomin", "biZoomout" }),
                new NativeToolbarDefinition("barFile", "File", new[] { "biNewProject", "biOpen", "biSaveProject" }),
                new NativeToolbarDefinition("barBuild", "Build", new[] { "biCheckPage", "biBuildProject", "biRebuildProject" }),
                new NativeToolbarDefinition("barEdit", "Edit", new[] { "biCut", "biCopy", "biPaste", "biDelete", "biFind", "biUndo", "biRedo" }),
                new NativeToolbarDefinition("barViewToolboxes", "ViewToolBox", new[] { "biViewToolbox", "biViewPropertyGrid", "biViewProjectExplorer", "biViewOutput", "biViewErrorlist" }),
                new NativeToolbarDefinition("barHelp", "Help", new[] { "biHelp" }),
                new NativeToolbarDefinition("tbSelect", "Select", new[] { "biSelectPointer", "biSelectArea" })
            });

        public static IList<NativeToolbarDefinition> All
        {
            get { return toolbars; }
        }

        public static NativeToolbarDefinition Find(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;

            for (var i = 0; i < toolbars.Count; i++)
            {
                if (string.Equals(toolbars[i].Key, key, StringComparison.Ordinal))
                    return toolbars[i];
            }

            return null;
        }
    }
}
