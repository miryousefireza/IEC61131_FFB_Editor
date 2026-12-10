using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Windows.Forms;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Creates standard WinForms ToolStrip controls for the seven legacy command bars.
    /// Existing MainFormNew handlers remain the owners of command behavior.
    /// </summary>
    public static class NativeToolbarBuilder
    {
        public static IList<ToolStrip> Build(Func<string, EventHandler> resolveHandler,
            out Dictionary<string, ToolStripItem> commandItems, params ImageList[] imageLists)
        {
            if (resolveHandler == null)
                throw new ArgumentNullException("resolveHandler");

            commandItems = new Dictionary<string, ToolStripItem>(StringComparer.Ordinal);
            var strips = new List<ToolStrip>();

            foreach (var definition in NativeToolbarCommandCatalog.All)
            {
                var strip = new ToolStrip
                {
                    Name = definition.Key,
                    AccessibleName = definition.Caption,
                    GripStyle = ToolStripGripStyle.Visible,
                    LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow,
                    ShowItemToolTips = true,
                    ImageScalingSize = new Size(16, 16)
                };

                foreach (var key in definition.ItemKeys)
                {
                    ToolStripItem item;
                    if (key == "biOpen")
                    {
                        var open = new ToolStripDropDownButton("&Open")
                        {
                            Name = "biOpen",
                            DisplayStyle = ToolStripItemDisplayStyle.Image,
                            Image = GetImage("biOpen", imageLists),
                            ImageScaling = ToolStripItemImageScaling.SizeToFit,
                            ToolTipText = "Open",
                            AutoToolTip = true
                        };
                        commandItems.Add(open.Name, open);
                        var localProject = CreateMenuCommand("biOpenLocalProject", resolveHandler, imageLists);
                        open.DropDownItems.Add(localProject);
                        commandItems.Add(localProject.Name, localProject);
                        item = open;
                    }
                    else
                    {
                        item = CreateButtonCommand(key, resolveHandler, imageLists);
                        commandItems.Add(item.Name, item);
                    }

                    strip.Items.Add(item);
                }

                strips.Add(strip);
            }

            return new ReadOnlyCollection<ToolStrip>(strips);
        }

        private static ToolStripButton CreateButtonCommand(string key,
            Func<string, EventHandler> resolveHandler, ImageList[] imageLists)
        {
            var definition = NativeMainMenuCommandCatalog.Find(key);
            if (definition == null)
                throw new InvalidOperationException("No legacy menu command definition exists for toolbar item " + key + ".");

            var handler = resolveHandler(definition.HandlerName);
            if (handler == null)
                throw new InvalidOperationException("No native toolbar handler was resolved for " + definition.HandlerName + ".");

            var button = new ToolStripButton(definition.Text)
            {
                Name = key,
                DisplayStyle = ToolStripItemDisplayStyle.Image,
                Image = GetImage(key, imageLists),
                ImageScaling = ToolStripItemImageScaling.SizeToFit,
                ToolTipText = definition.Text,
                AutoToolTip = true
            };
            button.Click += handler;
            return button;
        }

        private static ToolStripMenuItem CreateMenuCommand(string key,
            Func<string, EventHandler> resolveHandler, ImageList[] imageLists)
        {
            var definition = NativeMainMenuCommandCatalog.Find(key);
            if (definition == null)
                throw new InvalidOperationException("No legacy menu command definition exists for toolbar dropdown item " + key + ".");

            var handler = resolveHandler(definition.HandlerName);
            if (handler == null)
                throw new InvalidOperationException("No native toolbar handler was resolved for " + definition.HandlerName + ".");

            var item = new ToolStripMenuItem(definition.Text)
            {
                Name = key,
                Image = GetImage(key, imageLists),
                ToolTipText = definition.Text
            };
            item.Click += handler;
            return item;
        }

        private static Image GetImage(string key, ImageList[] imageLists)
        {
            var listIndex = -1;
            var imageIndex = -1;

            switch (key)
            {
                case "biNewProject": listIndex = 0; imageIndex = 0; break;
                case "biOpen":
                case "biOpenLocalProject": listIndex = 0; imageIndex = 1; break;
                case "biSaveProject": listIndex = 0; imageIndex = 3; break;
                case "biCut": listIndex = 1; imageIndex = 1; break;
                case "biCopy": listIndex = 1; imageIndex = 0; break;
                case "biPaste": listIndex = 1; imageIndex = 2; break;
                case "biDelete": listIndex = 1; imageIndex = 6; break;
                case "biFind": listIndex = 1; imageIndex = 4; break;
                case "biUndo": listIndex = 1; imageIndex = 5; break;
                case "biRedo": listIndex = 1; imageIndex = 3; break;
                case "biSelectPointer": listIndex = 1; imageIndex = 8; break;
                case "biSelectArea": listIndex = 1; imageIndex = 9; break;
                case "biCheckPage": listIndex = 2; imageIndex = 1; break;
                case "biBuildProject": listIndex = 2; imageIndex = 0; break;
                case "biRebuildProject": listIndex = 2; imageIndex = 3; break;
                case "biZoomout": listIndex = 3; imageIndex = 0; break;
                case "biZoomin": listIndex = 3; imageIndex = 1; break;
                case "biViewOutput": listIndex = 4; imageIndex = 4; break;
                case "biViewProjectExplorer": listIndex = 4; imageIndex = 5; break;
                case "biViewPropertyGrid": listIndex = 4; imageIndex = 6; break;
                case "biViewToolbox": listIndex = 4; imageIndex = 8; break;
                case "biViewErrorlist": listIndex = 4; imageIndex = 3; break;
                case "biHelp": listIndex = 5; imageIndex = 0; break;
            }

            if (listIndex < 0 || imageLists == null || listIndex >= imageLists.Length ||
                imageLists[listIndex] == null || imageIndex < 0 || imageIndex >= imageLists[listIndex].Images.Count)
                return null;

            return imageLists[listIndex].Images[imageIndex];
        }
    }
}
