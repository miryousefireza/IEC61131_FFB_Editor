using System;
using System.Xml;
using XmlHandling;

namespace DXS.EventLogger.LogManager
{
    internal class CategoryConfig
    {
        public bool ShowDateTime { get; set; }
        public bool ShowDate { get; set; }
        public bool ShowTime { get; set; }
        public bool ShowActionType { get; set; }
        public bool ShowErrorCode { get; set; }
        public bool ShowUserName { get; set; }
        public bool ShowProjectName { get; set; }
        public int MaxLogNumber { get; set; }       
        public int ShowLogNumber { get; set; }
        public bool ShowPrivateSize { get; set; }
        public bool ShowVirtualSize { get; set; }

        public bool UseXpVisualStyles { get; set; }
        public bool GroupByBox { get; set; }
        public bool RowHeaders { get; set; }
        public bool VisualStyleOffice2003 { get; set; }
        public bool AlternatingRows { get; set; }
        public bool RecordNavigator { get; set; }

        public NativeGridLines GridLines { get; set; }
        public NativeGridLineStyle GridLineStyle { get; set; }

       
       
        public CategoryConfig()
        {
            MaxLogNumber = 50000;
            ShowLogNumber = 10000;
            ShowDateTime = true;
            ShowActionType = true;
            ShowErrorCode = true;
            ShowUserName = true;
            ShowDate = true;
            ShowTime = true;
            ShowProjectName = true;
            ShowPrivateSize = true;
            ShowVirtualSize = true;

            UseXpVisualStyles = false;
            GroupByBox = true;
            RowHeaders = false;
            VisualStyleOffice2003 = false;
            AlternatingRows = false;
            RecordNavigator = false;

            GridLines = NativeGridLines.Default;
            GridLineStyle = NativeGridLineStyle.Default;

        }

        private static NativeGridLines ParseGridLines(string value)
        {
            NativeGridLines parsed;
            return Enum.TryParse(value, true, out parsed) ? parsed : NativeGridLines.Default;
        }

        private static NativeGridLineStyle ParseGridLineStyle(string value)
        {
            NativeGridLineStyle parsed;
            return Enum.TryParse(value, true, out parsed) ? parsed : NativeGridLineStyle.Default;
        }

        public XmlNode GetLogXmlNode(XmlDocument xmlDocument)
        {
            try
            {
                var node = xmlDocument.CreateElement("CategoryProperties");
                var itemNums = xmlDocument.CreateElement("ItemNumbers");
                var columnsShow = xmlDocument.CreateElement("ColumnsShow");
                var customizeAppearance = xmlDocument.CreateElement("CustomizeAppearance");
                XmlHandler.AddAttribute(xmlDocument, itemNums, "MaxLogNumber", MaxLogNumber.ToString());
                XmlHandler.AddAttribute(xmlDocument, itemNums, "ShowLogNumber", ShowLogNumber.ToString());

                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowDateTime", ShowDateTime.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowActionType", ShowActionType.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowErrorCode", ShowErrorCode.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowUserName", ShowUserName.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowDate", ShowDate.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowTime", ShowTime.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowProjectName", ShowProjectName.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowPrivateSize", ShowPrivateSize.ToString());
                XmlHandler.AddAttribute(xmlDocument, columnsShow, "ShowVirtualSize", ShowVirtualSize.ToString());

                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "UseXpVisualStyles", UseXpVisualStyles.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "GroupByBox", GroupByBox.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "RowHeaders", RowHeaders.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "VisualStyleOffice2003", VisualStyleOffice2003.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "AlternatingRows", AlternatingRows.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "RecordNavigator", RecordNavigator.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "GridLines", GridLines.ToString());
                XmlHandler.AddAttribute(xmlDocument, customizeAppearance, "GridLineStyle", GridLineStyle.ToString());

                node.AppendChild(itemNums);
                node.AppendChild(columnsShow);
                node.AppendChild(customizeAppearance);
                return node;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }

        private static string GetAttributeValue(XmlNode node, string attributeName)
        {
            if (node == null || node.Attributes == null)
                return null;
            var attribute = node.Attributes.GetNamedItem(attributeName);
            return attribute == null ? null : attribute.Value;
        }

        private static bool ParseBoolean(XmlNode node, string attributeName, bool defaultValue)
        {
            bool value;
            var rawValue = GetAttributeValue(node, attributeName);
            return bool.TryParse(rawValue, out value) ? value : defaultValue;
        }

        private static int ParseInteger(XmlNode node, string attributeName, int defaultValue)
        {
            int value;
            var rawValue = GetAttributeValue(node, attributeName);
            return int.TryParse(rawValue, out value) ? value : defaultValue;
        }

        public void LoadConfigFromXmlNode(XmlNode xmlNode)
        {
            if (xmlNode == null)
                return;

            var itemNums = xmlNode.SelectSingleNode("ItemNumbers");
            var columnsShow = xmlNode.SelectSingleNode("ColumnsShow");
            var customizeAppearance = xmlNode.SelectSingleNode("CustomizeAppearance");

            MaxLogNumber = ParseInteger(itemNums, "MaxLogNumber", 10000);
            ShowLogNumber = ParseInteger(itemNums, "ShowLogNumber", 10000);

            ShowProjectName = ParseBoolean(columnsShow, "ShowProjectName", true);
            ShowActionType = ParseBoolean(columnsShow, "ShowActionType", true);
            ShowDateTime = ParseBoolean(columnsShow, "ShowDateTime", true);
            ShowDate = ParseBoolean(columnsShow, "ShowDate", true);
            ShowTime = ParseBoolean(columnsShow, "ShowTime", true);
            ShowErrorCode = ParseBoolean(columnsShow, "ShowErrorCode", true);
            ShowUserName = ParseBoolean(columnsShow, "ShowUserName", true);
            ShowPrivateSize = ParseBoolean(columnsShow, "ShowPrivateSize", true);
            ShowVirtualSize = ParseBoolean(columnsShow, "ShowVirtualSize", true);

            UseXpVisualStyles = ParseBoolean(customizeAppearance, "UseXpVisualStyles", false);
            GroupByBox = ParseBoolean(customizeAppearance, "GroupByBox", true);
            RowHeaders = ParseBoolean(customizeAppearance, "RowHeaders", false);
            VisualStyleOffice2003 = ParseBoolean(customizeAppearance, "VisualStyleOffice2003", false);
            AlternatingRows = ParseBoolean(customizeAppearance, "AlternatingRows", false);
            RecordNavigator = ParseBoolean(customizeAppearance, "RecordNavigator", false);

            GridLines = ParseGridLines(GetAttributeValue(customizeAppearance, "GridLines"));
            GridLineStyle = ParseGridLineStyle(GetAttributeValue(customizeAppearance, "GridLineStyle"));
        }

    }

    internal enum NativeGridLines
    {
        Default,
        None,
        Horizontal,
        Vertical,
        Both
    }

    internal enum NativeGridLineStyle
    {
        Default,
        None,
        Solid,
        Dotted
    }

    internal enum NativeInheritableBoolean
    {
        Default,
        False,
        True
    }

    internal enum NativeVisualStyle
    {
        Standard,
        Office2003
    }

    [Flags]
    internal enum NativeThemedArea
    {
        None = 0,
        All = 1
    }

    internal enum NativeColumnType
    {
        Text,
        Image
    }

    internal enum NativeRowType
    {
        Record,
        GroupHeader
    }
}