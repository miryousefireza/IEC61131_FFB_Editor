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

        public void LoadConfigFromXmlNode(XmlNode xmlNode)
        {
            if(xmlNode == null)
                return;
            var itemNums = xmlNode.SelectSingleNode("ItemNumbers");
            var columnsShow = xmlNode.SelectSingleNode("ColumnsShow");
            var customizeAppearance = xmlNode.SelectSingleNode("CustomizeAppearance");


            var logNumberAtt = itemNums.Attributes.GetNamedItem("MaxLogNumber");

            var showLogNumAtt = itemNums.Attributes.GetNamedItem("ShowLogNumber");
            var showProjectNameAtt = columnsShow.Attributes.GetNamedItem("ShowProjectName");
            var showActionTypeAtt = columnsShow.Attributes.GetNamedItem("ShowActionType");
            var showDateTimeAtt = columnsShow.Attributes.GetNamedItem("ShowDateTime");
            var showDateAtt = columnsShow.Attributes.GetNamedItem("ShowDate");
            var showTimeAtt = columnsShow.Attributes.GetNamedItem("ShowTime");
            var showErrorCodeAtt = columnsShow.Attributes.GetNamedItem("ShowErrorCode");
            var showUserNameAtt = columnsShow.Attributes.GetNamedItem("ShowUserName");
            var showPrivateSizeAtt = columnsShow.Attributes.GetNamedItem("ShowPrivateSize");
            var showVirtualAtt = columnsShow.Attributes.GetNamedItem("ShowVirtualSize");

            var useXpVisualStylesAtt = customizeAppearance.Attributes.GetNamedItem("UseXpVisualStyles");
            var groupByBoxAtt = customizeAppearance.Attributes.GetNamedItem("GroupByBox");
            var rowHeadersAtt = customizeAppearance.Attributes.GetNamedItem("RowHeaders");
            var visualStyleOffice2003Att = customizeAppearance.Attributes.GetNamedItem("VisualStyleOffice2003");
            var alternatingRowsAtt = customizeAppearance.Attributes.GetNamedItem("AlternatingRows");
            var recordNavigatorAtt = customizeAppearance.Attributes.GetNamedItem("RecordNavigator");

            var gridLinesAtt = customizeAppearance.Attributes.GetNamedItem("GridLines");
            var gridLineStyleAtt = customizeAppearance.Attributes.GetNamedItem("GridLineStyle");



            MaxLogNumber = (logNumberAtt != null &&
                            !string.IsNullOrEmpty(logNumberAtt.Value)
                                ? int.Parse(logNumberAtt.Value)
                                : 10000);
            ShowLogNumber = (showLogNumAtt != null &&
                             !string.IsNullOrEmpty(showLogNumAtt.Value)
                                 ? int.Parse(showLogNumAtt.Value)
                                 : 10000);
            ShowProjectName = (showProjectNameAtt != null
                                   ? bool.Parse(showProjectNameAtt.Value)
                                   : true);
            ShowActionType = (showActionTypeAtt != null
                                  ? bool.Parse(showActionTypeAtt.Value)
                                  : true);
            ShowDateTime = (showDateTimeAtt != null
                                ? bool.Parse(showDateTimeAtt.Value)
                                : true);
            ShowDate = (showDateAtt != null ? bool.Parse(showDateAtt.Value) : true);
            ShowTime = (showTimeAtt != null ? bool.Parse(showTimeAtt.Value) : true);
            ShowErrorCode = (showErrorCodeAtt != null
                                 ? bool.Parse(showErrorCodeAtt.Value)
                                 : true);
            ShowUserName = (showUserNameAtt != null
                                ? bool.Parse(showUserNameAtt.Value)
                                : true);

            UseXpVisualStyles = useXpVisualStylesAtt != null
                                    ? bool.Parse(useXpVisualStylesAtt.Value)
                                    : false;
            GroupByBox = groupByBoxAtt != null
                             ? bool.Parse(groupByBoxAtt.Value)
                             : true;
            RowHeaders = rowHeadersAtt != null
                             ? bool.Parse(rowHeadersAtt.Value)
                             : false;
            VisualStyleOffice2003 = visualStyleOffice2003Att != null
                                        ? bool.Parse(visualStyleOffice2003Att.Value)
                                        : false;
            AlternatingRows = alternatingRowsAtt != null
                                  ? bool.Parse(alternatingRowsAtt.Value)
                                  : false;
            RecordNavigator = recordNavigatorAtt != null
                                  ? bool.Parse(recordNavigatorAtt.Value)
                                  : false;

            GridLines = ParseGridLines(gridLinesAtt == null ? null : gridLinesAtt.Value);
            GridLineStyle = ParseGridLineStyle(gridLineStyleAtt == null ? null : gridLineStyleAtt.Value);

            ShowPrivateSize = showPrivateSizeAtt != null
                             ? bool.Parse(showPrivateSizeAtt.Value)
                             : true;
            ShowVirtualSize = showVirtualAtt != null
                           ? bool.Parse(showVirtualAtt.Value)
                           : true;
      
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
        Solid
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