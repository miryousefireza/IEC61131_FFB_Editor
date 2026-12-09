using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser
{
    /// <summary>
    /// Summary description for ConfigFile.
    /// </summary>
    public class ConfigFile
    {
        public const int INDENT_SIZE = 4;
        private static int FIndentCount = 0;

        private ConfigFile()
        {
            //
            // TODO: Add constructor logic here
            //
        }

        public static void ClearIndent()
        {
            FIndentCount = 0;
        }

        public static void IncIndent(int i)
        {
            FIndentCount = INDENT_SIZE*i + FIndentCount;
        }

        public static void IncIndent()
        {
            IncIndent(1);
        }

        public static void DecIndent(int i)
        {
            FIndentCount = -INDENT_SIZE*i + FIndentCount;
            if (FIndentCount < 0)
            {
                FIndentCount = 0;
            }
        }

        public static void DecIndent()
        {
            DecIndent(1);
        }

        public static string InsertTab(int i)
        {
            IncIndent(i);
            return Blanks();
        }

        public static string getTabs(int count)
        {
            string tabs = "";
            for (int i = 0; i < count; i++)
            {
                tabs += "\t";
            }
            return tabs;
        }

        public static string InsertTabs(int count, string target)
        {
            StringList lines = new StringList();
            lines.Text = target;
            string tabs = getTabs(count);

            for (int i = 0; i < lines.Count; i++)
            {
                lines[i] = tabs + (string) lines[i];
            }

            return lines.Text.Replace("\n\r", "\r\n");
        }

        public static string InsertTab()
        {
            return InsertTab(1);
        }

        public static string RemoveTab(int i)
        {
            DecIndent(i);
            return Blanks();
        }

        public static string RemoveTab()
        {
            return RemoveTab(1);
        }

        public static string Blanks()
        {
            string result = null;
            int j = 0;
            result = "";
            for (j = 1; j <= FIndentCount; j++)
            {
                result = result + ' ';
            }
            return result;
        }

        public static string GoToNextLine()
        {
            return "\r\n" + Blanks();
        }

        public static string InsertEndLine()
        {
            return /*ke @ */ "\r\n";
        }
    }
}