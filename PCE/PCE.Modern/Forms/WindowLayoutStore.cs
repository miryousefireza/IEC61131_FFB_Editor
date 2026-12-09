using System;
using System.IO;
using System.Xml.Serialization;

namespace DXS.PCE.Modern.Forms
{
    [Serializable]
    public sealed class WindowLayoutState
    {
        public int Left { get; set; } = 100;
        public int Top { get; set; } = 100;
        public int Width { get; set; } = 1480;
        public int Height { get; set; } = 920;
        public bool Maximized { get; set; }
        public bool ProjectExplorerVisible { get; set; } = true;
        public bool OutputVisible { get; set; } = true;
        public bool DarkTheme { get; set; } = true;
        public int ProjectExplorerWidth { get; set; } = 265;
    }

    internal static class WindowLayoutStore
    {
        private static readonly string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DXS", "PCE.Modern", "window-layout.xml");

        public static WindowLayoutState? Load()
        {
            if (!File.Exists(SettingsPath)) return null;
            try
            {
                using (var stream = File.OpenRead(SettingsPath))
                {
                    var serializer = new XmlSerializer(typeof(WindowLayoutState));
                    return serializer.Deserialize(stream) as WindowLayoutState;
                }
            }
            catch
            {
                // A damaged or older settings file must never prevent the editor from starting.
                return null;
            }
        }

        public static void Save(WindowLayoutState state)
        {
            var directory = Path.GetDirectoryName(SettingsPath);
            if (string.IsNullOrEmpty(directory)) return;
            Directory.CreateDirectory(directory);
            var temporaryPath = SettingsPath + ".tmp";
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    var serializer = new XmlSerializer(typeof(WindowLayoutState));
                    serializer.Serialize(stream, state);
                    stream.Flush(true);
                }

                if (File.Exists(SettingsPath))
                    File.Replace(temporaryPath, SettingsPath, null);
                else
                    File.Move(temporaryPath, SettingsPath);
            }
            finally
            {
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
            }
        }
    }
}
