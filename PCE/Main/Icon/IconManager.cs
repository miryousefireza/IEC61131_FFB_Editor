using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace DXS.PCE.Main
{
    internal class IconManager
    {
        private static readonly string cursorPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Picture",
                        "CURSOR");

        private static readonly string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Picture");

        public static Icon GetIcon(string resourceName)
        {
            resourceName = resourceName.Replace(".", "\\");
            int lastIndex = resourceName.LastIndexOf('\\');
            resourceName = resourceName.Remove(lastIndex, 1);
            resourceName = resourceName.Insert(lastIndex, ".");
                
            string curPath = Path.Combine(path, resourceName) ;
            Icon icon = null;
            try
            {
                var reader = new StreamReader(curPath);
                var stream = reader.BaseStream;
                icon = new Icon(stream);
            }
            catch(System.Exception e)
            {
                Migrate.MainManager.WriteError(e);
            }

            return icon;
        }

        public static Cursor GetCursor(string resourceName)
        {
            resourceName = resourceName.Replace(".", "\\");
            int lastIndex = resourceName.LastIndexOf('\\');
            resourceName = resourceName.Remove(lastIndex, 1);
            resourceName = resourceName.Insert(lastIndex, ".");

            string curPath = Path.Combine(cursorPath , resourceName);
            Cursor cursor = null;
            try
            {
                var reader = new StreamReader(curPath);
                Stream stream = reader.BaseStream;
                cursor = new Cursor(stream);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }

            return cursor;
        }

        public static Image GetImage(string resourceName, bool doTransparent=true)
        {
            resourceName = resourceName.Replace(".", "\\");
            int lastIndex = resourceName.LastIndexOf('\\');
            resourceName = resourceName.Remove(lastIndex, 1);
            resourceName = resourceName.Insert(lastIndex, ".");

            string curPath = Path.Combine(path , resourceName);
            Bitmap image = null;
            
            try
            {
                var reader = new StreamReader(curPath);
                Stream stream = reader.BaseStream;
                image = new Bitmap(stream);
                if (doTransparent)
                    image.MakeTransparent(Color.Black);
            }
            catch (System.Exception e)
            {
                Migrate.MainManager.WriteError(e);
            }

            return image;
        }
    }
}