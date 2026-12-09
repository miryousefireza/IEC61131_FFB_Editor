using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace DXS.EventLogger.LogManager
{
    public class ProjectServerLogItem : ILogItem
    {
        public string Username { get; set; }
        public string ProjectName { get; set; }
        public string CategoryName { get; set; }
        public string Text { get; private set; }
        public LogType LogType { get; set; }
        public Guid ItemGuid { get; set; }
        public string ItemId { get; set; }
        public string ItemType { get; set; }
        public DateTime DateTime { get; set; }
        public string ActionName { get; set; }
        public string Info { get; set; }
        public bool Result { get; set; }
        public string StackTrace { get; set; }
        public string ApplicationName { get; set; }
        public int StatusCode { get; set; }

        public XmlNode GetLogXmlNode(XmlDocument xmlDoc)
        {
            var node = xmlDoc.CreateElement("PsLogItem");
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "Username", Username);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "ProjectName", ProjectName);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "LogType", LogType.ToString());
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "ItemGuid", ItemGuid.ToString());
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "ItemId", ItemId);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "ItemType", ItemType);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "DateTime", DateTime.ToString());
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "ActionName", ActionName);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "Info", Info);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "Result", Result.ToString());
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "StackTrace", StackTrace);
            XmlHandling.XmlHandler.AddAttribute(xmlDoc, node, "StatusCode", StatusCode.ToString());
            return node;
        }

        public ProjectServerLogItem(string projectName, string info, string actionName = "",Exception e = null, LogType logType = LogType.Info)
        {
            ProjectName = projectName;
            ActionName = actionName;
            Info = info;
            if(e!= null)
            {
                Info += " => " + e.Message + Environment.NewLine + e.StackTrace;
            }
            LogType = logType;
            DateTime = DateTime.Now;
        }

        public ProjectServerLogItem(string userId, Guid itemGuid, string itemId,
             string itemType, DateTime dateTime, string actinName, string info, bool result, LogType logType = LogType.Info)
        {
            Username = userId;
            ItemGuid = itemGuid;
            ItemId = itemId;
            ItemType = itemType;
            DateTime = dateTime;
            ActionName = actinName;
            Info = info;
            Result = result;
            LogType = logType;
        }

        public void DoAddLogItem(string categoryName, string appName)
        {            
            if (string.IsNullOrEmpty(categoryName))
                categoryName = ProjectName;
            if (!categoryName.StartsWith("PS_"))
                categoryName = "PS_" + categoryName;
            if (EventLoggerIntrface.Instance.Applications.ContainsKey(appName))
                EventLoggerIntrface.Instance.Applications[appName].AddNewLogItem(this, categoryName);
        }


        public static ProjectServerLogItem GetLogItem(XmlNode node)
        {
            var userNameAtt = node.Attributes.GetNamedItem("Username");
            var projectNameAtt = node.Attributes.GetNamedItem("ProjectName");
            var logTypeAtt = node.Attributes.GetNamedItem("LogType");
            var itemGuidAtt = node.Attributes.GetNamedItem("ItemGuid");
            var itemIdAtt = node.Attributes.GetNamedItem("ItemId");
            var itemTypeAtt = node.Attributes.GetNamedItem("ItemType");
            var dateTimeAtt = node.Attributes.GetNamedItem("DateTime");
            var actionNameAtt = node.Attributes.GetNamedItem("ActionName");
            var infoAtt = node.Attributes.GetNamedItem("Info");
            var resultAtt = node.Attributes.GetNamedItem("Result");
            var stackTraceAtt = node.Attributes.GetNamedItem("StackTrace");
            var guid = new Guid(itemGuidAtt.Value);
            var date = DateTime.Parse(dateTimeAtt.Value);
            var res = bool.Parse(resultAtt.Value);
            var type = (LogType) Enum.Parse(typeof (LogType), logTypeAtt.Value);
            var ps = new ProjectServerLogItem(userNameAtt.Value, guid, itemIdAtt.Value, itemTypeAtt.Value, date,
                                              actionNameAtt.Value, infoAtt.Value, res, type);
            ps.ProjectName = projectNameAtt.Value;
            ps.StackTrace = stackTraceAtt.Value;
            var statusAtt = node.Attributes.GetNamedItem("StatusCode");
            if (statusAtt != null)
                ps.StatusCode = int.Parse(statusAtt.Value);
            return ps;


        }
    }
}
