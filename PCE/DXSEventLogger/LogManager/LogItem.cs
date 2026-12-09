using System;
using System.ComponentModel;
using System.Xml;
using XmlHandling;

namespace DXS.EventLogger.LogManager
{
    internal interface ILogItem
    {
        string Username { get; set; }
        string ProjectName { get; set; }
        LogType LogType { get; set; }
        string Text { get; }
        XmlNode GetLogXmlNode(XmlDocument xmlDoc);
    }

    internal interface IGridLogItem
    {
        string Text { get; }
    }

    public class LogTimeItem : ILogItem
    {
        public LogType LogType { get; set; }
        public string Username { get; set; }
        public string ProjectName { get; set; }
        public string ActionName { get; set; }
        public string MoreInformation { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string ActionTime
        {
            get { return EndTime.Subtract(StartTime).ToString(); }
        }

        [Browsable(false)]
        public string Text
        {
            get
            {
                return ActionName + "\t" + MoreInformation + "\t" + StartTime.ToString() + "\t" + EndTime.ToString() + "\t" + ActionTime;
            }
        }

        [Browsable(false)]
        public static string TextInfo
        {
            get
            {
                var res = "ActionName\tMoreInformation\tStartTime\tEndTime\tActionTime";
                res += Environment.NewLine;
                res += "---------\t---------\t---------\t---------\t---------";
                return res;
            }
        }



        public LogTimeItem(string acionName, string moreInformation = "")
        {
            LogType = LogType.Info;
            ActionName = acionName;
            MoreInformation = moreInformation;
            StartTime = DateTime.Now;
        }

        public LogTimeItem(string acionName, string moreInformation, DateTime sTime, DateTime eTime, string projectName, string userName )
        {
            LogType = LogType.Info;
            ActionName = acionName;
            MoreInformation = moreInformation;
            StartTime = sTime;
            EndTime = eTime;
            ProjectName = projectName;
            Username = userName;
        }

        public void SetEndTime()
        {
            EndTime = DateTime.Now;
        }


        public XmlNode GetLogXmlNode(XmlDocument xmlDocument)
        {
            try
            {
                var node = xmlDocument.CreateElement("LogTime");
                XmlHandler.AddAttribute(xmlDocument, node, "Username", Username);
                XmlHandler.AddAttribute(xmlDocument, node, "ProjectName", ProjectName);
                XmlHandler.AddAttribute(xmlDocument, node, "ActionName", ActionName);
                XmlHandler.AddAttribute(xmlDocument, node, "MoreInformation", MoreInformation);
                XmlHandler.AddAttribute(xmlDocument, node, "StartTime", StartTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt"));
                XmlHandler.AddAttribute(xmlDocument, node, "EndTime", EndTime.ToString("MM/dd/yyyy hh:mm:ss.fff tt"));
                return node;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }

        public void DoWriteOnEventLogger(string username, string projectName, string categoryName, string appName)
        {
            Username = username;
            ProjectName = projectName;
            if(EventLoggerIntrface.Instance.Applications.ContainsKey(appName))
                EventLoggerIntrface.Instance.Applications[appName].AddNewLogItem(this, categoryName);
        }

        public static LogTimeItem GetLogItem(XmlNode xmlNode)
        {
            try
            {
                var userNameAtt = xmlNode.Attributes.GetNamedItem("Username");
                var projectNameAtt = xmlNode.Attributes.GetNamedItem("ProjectName");
                var actionAtt = xmlNode.Attributes.GetNamedItem("ActionName");
                var moreInformationAtt = xmlNode.Attributes.GetNamedItem("MoreInformation");
                var startTimeAtt = xmlNode.Attributes.GetNamedItem("StartTime");
                var endTimeAtt = xmlNode.Attributes.GetNamedItem("EndTime");
                
                var actionName = (actionAtt != null ? actionAtt.Value : "");
                var userName = (userNameAtt != null ? userNameAtt.Value : "N/A");
                var projectName = (projectNameAtt != null ? projectNameAtt.Value : "N/A");
                var moreInfo = (moreInformationAtt != null ? moreInformationAtt.Value : "N/A");
                var sTime = (startTimeAtt != null ? DateTime.Parse(startTimeAtt.Value) : DateTime.Now);
                var eTime = (endTimeAtt != null ? DateTime.Parse(endTimeAtt.Value) : DateTime.Now);
                var logTimeItem = new LogTimeItem(actionName, moreInfo, sTime, eTime, projectName, userName);
                return logTimeItem;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }
    }

    internal class LogItem: ILogItem
    {
        public int ErrorCode {get; set;}

        public LogType LogType {get ; set ; }

        public DateTime Date { get ; set ; }

        public string Message { get ; set ; }

        public string Username { get; set; }

        public string ActionType { get; set; }

        public string ProjectName { get; set; }

        public float PrivateMemorySize { get; set; }
        public float VirtualMemorySize { get; set; }

        public string Text
        {
            get
            {
                var text = LogType + ";\t";
                text += Date + ";\t";
                text += Message + ";\t";
                text += ActionType + ";\t";
                text += PrivateMemorySize + "\t";
                text += VirtualMemorySize + "\t";
                text = text.Replace("\r", " ").Replace("\n", " ");
                return text;
            }
        }

        //public bool UnreadItem { get; set; }

        public LogItem()
        {
            
        }

        public LogItem(LogQueueObject logQueueObject, string projectName, string userName)
        {

            LogType = logQueueObject.LogType;
            VirtualMemorySize = logQueueObject.VirtualMemorySize;
            PrivateMemorySize = logQueueObject.PrivateMemorySize;
            ActionType = logQueueObject.ActionName;
            Date = logQueueObject.DateTime;
            Message = logQueueObject.Text;
            if (logQueueObject.Exception != null)
            {
                Message = logQueueObject.Exception.Message + "\r\n\r\n Stack \r\n " + logQueueObject.Exception.StackTrace + "\r\nSender:" + logQueueObject.Exception.Source;
            }

            ProjectName = projectName;
            Username = userName;
        }

        public LogItem(int errorCode, LogType logType, DateTime dateTime, string message, string userName, string actionName, string projectName)
        {
            ErrorCode = errorCode;
            LogType = logType;
            Date = dateTime;
            Message = message;
            Username = userName;
            ActionType = actionName;
            ProjectName = projectName;
         
        }

        public LogItem(int errorCode, LogType logType, DateTime dateTime, string message, string userName, string actionName)
        {
            ErrorCode = errorCode;
            LogType = logType;
            Date = dateTime;
            Message = message;
            Username = userName;
            ActionType = actionName;
            //UnreadItem = true;
        }


        public LogItem(int errorCode, LogType logType, DateTime dateTime, string message, string userName)
        {
            ErrorCode = errorCode;
            LogType = logType;
            Date = dateTime;
            Message = message;
            Username = userName;
            ActionType = "General";
            //UnreadItem = true;
        }

        public LogItem(LogType logType, DateTime dateTime, string message)
        {
            ErrorCode = 0;
            LogType = logType;
            Date = dateTime;
            Message = message;
            Username = "N/A";
            ActionType = "General";
            //UnreadItem = true;
        }

        public LogItem(LogType logType, string message)
        {
            ErrorCode = 0;
            LogType = logType;
            Date = DateTime.Now;
            Message = message;
            Username = "N/A";
            ActionType = "General";
            // UnreadItem = true;
        }

        public XmlNode GetLogXmlNode(XmlDocument xmlDocument)
        {            
            try
            {
                var node = xmlDocument.CreateElement("Log");
                XmlHandler.AddAttribute(xmlDocument, node, "ErrorCode", ErrorCode.ToString());
                XmlHandler.AddAttribute(xmlDocument, node, "LogType", LogType.ToString());
                XmlHandler.AddAttribute(xmlDocument, node, "DateTime", Date.ToString());
                XmlHandler.AddAttribute(xmlDocument, node, "Message", Message);
                XmlHandler.AddAttribute(xmlDocument, node, "Username", Username);
                XmlHandler.AddAttribute(xmlDocument, node, "ActionType", ActionType);
                XmlHandler.AddAttribute(xmlDocument, node, "ProjectName", ProjectName);
                XmlHandler.AddAttribute(xmlDocument, node, "PrivateMemorySize", PrivateMemorySize.ToString());
                XmlHandler.AddAttribute(xmlDocument, node, "VirtualMemorySize", VirtualMemorySize.ToString());
                //XmlHandler.AddAttribute(xmlDocument, node, "UnreadItem", UnreadItem.ToString());
                return node;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }

        public static ILogItem GetLogItem(XmlNode xmlNode)
        {
            try
            {
                var errorCodeAtt = xmlNode.Attributes.GetNamedItem("ErrorCode");
                var logTypeAtt = xmlNode.Attributes.GetNamedItem("LogType");
                var dateAtt = xmlNode.Attributes.GetNamedItem("DateTime");
                var messageAtt = xmlNode.Attributes.GetNamedItem("Message");
                var userNameAtt = xmlNode.Attributes.GetNamedItem("Username");
                var actionAtt = xmlNode.Attributes.GetNamedItem("ActionType");
                var projectNameAtt = xmlNode.Attributes.GetNamedItem("ProjectName");
                var privateMemorySizeAtt = xmlNode.Attributes.GetNamedItem("PrivateMemorySize");
                var virtualMemorySizeAtt = xmlNode.Attributes.GetNamedItem("VirtualMemorySize");
                

                var errorCode = (errorCodeAtt != null ? int.Parse(errorCodeAtt.Value) : 0);
                var logType = (logTypeAtt != null ? GetLogType(logTypeAtt.Value) : LogType.Info);
                var date = (dateAtt != null ? DateTime.Parse(dateAtt.Value) : DateTime.Now);
                var message = (messageAtt != null ? messageAtt.Value : "");
                var userName = (userNameAtt != null ? userNameAtt.Value : "N/A");
                var actionName = (actionAtt != null ? actionAtt.Value : "General");
                var projectName = (projectNameAtt != null ? projectNameAtt.Value : "N/A");
                var logItem = new LogItem(errorCode, logType, date, message, userName, actionName, projectName);
                if (privateMemorySizeAtt != null)
                    logItem.PrivateMemorySize = float.Parse(privateMemorySizeAtt.Value);
                if (virtualMemorySizeAtt != null)
                    logItem.VirtualMemorySize = float.Parse(virtualMemorySizeAtt.Value);
                //logItem.UnreadItem = (unreadAtt != null ? bool.Parse(unreadAtt.Value) : true);
                return logItem;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }

        public static ILogItem GetOldLogItem(XmlNode xmlNode)
        {
            try
            {
                var errorCodeNode = xmlNode.SelectSingleNode("errorcode");
                var logTypeNode = xmlNode.SelectSingleNode("type");
                var dateNode = xmlNode.SelectSingleNode("date");
                var messageNode = xmlNode.SelectSingleNode("source");
                var userNameNode = xmlNode.SelectSingleNode("username");

                int errorCode;
                int.TryParse(errorCodeNode.InnerText, out errorCode);
                DateTime date;
                DateTime.TryParse(dateNode.InnerText, out date);
                var logType = (logTypeNode != null ? GetLogType(logTypeNode.InnerText) : LogType.Info);                
                var message = (messageNode != null ? messageNode.InnerText : "");
                var userName = (userNameNode != null ? userNameNode.InnerText : "N/A");
                var logItem = new LogItem(errorCode, logType, date, message, userName);
                return logItem;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return null;
        }

        private static LogType GetLogType(string logType)
        {
            try
            {
                logType = logType.ToLower().Trim();
                switch (logType)
                {
                    case "info":
                        return LogType.Info;
                    case "warning":
                        return LogType.Warning;
                    case "error":
                        return LogType.Error;
                    case "success":
                        return LogType.Success;
                    case "monitoringlog":
                        return LogType.MonitoringLog;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return LogType.Info;
        }

    }

    public enum LogType
    {
        Info = 1,
        Warning = 2,
        Error = 3,
        Success = 4,
        MonitoringLog = 5,
    }

    internal class GridLogItem : IGridLogItem
    {
    
        public string LType { get; set; }

        [Browsable(false)]
        public LogType LogType { get; set; }

        public string ProjectName { get; set; }

        public string DateTime { get; set; }

        public string Date { get; set; }

        public string Time { get; set; }

        public string ActionType { get; set; }

        public int ErrorCode { get; set; }

        public string UserName { get; set; }        

        public string Message { get; set; }

        public float PrivateMemorySize { get; set; }
        
        public float VirtualMemorySize { get; set; }

        [Browsable(false)]
        public string Text
        {
            get
            {
                var txt = "";
                try
                {
                    txt += "Log Type: " + LogType + Environment.NewLine;
                    txt += "Project Name: " + ProjectName + Environment.NewLine;
                    txt += "DateTime: " + DateTime + Environment.NewLine;
                    // txt += "Time: " + Time + Environment.NewLine;
                    txt += "Action Type: " + ActionType + Environment.NewLine;
                    txt += "Error Code: " + ErrorCode + Environment.NewLine;
                    txt += "User Name: " + UserName + Environment.NewLine;
                    txt += Message;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return txt;
            }
        }


        public GridLogItem(LogItem logItem)
        {
          
            LType = logItem.LogType.ToString();
            LogType = logItem.LogType;
            ProjectName = logItem.ProjectName;
            try
            {
                DateTime = logItem.Date.ToString("MM/dd/yyyy hh:mm:ss tt").Trim();
            }
            catch (Exception e)
            {
                DateTime = logItem.Date.ToString();
            }
            try
            {
                Date = logItem.Date.ToString("MM/dd/yyyy").Trim();
            }
            catch (Exception e)
            {
                Date = logItem.Date.ToShortDateString();
            }
            try
            {
                Time = logItem.Date.ToString("hh:mm:ss tt").Trim();
            }
            catch (Exception e)
            {
                Time = logItem.Date.ToLongTimeString();
            }
            ActionType = logItem.ActionType;
            ErrorCode = logItem.ErrorCode;
            UserName = logItem.Username;
            Message = logItem.Message;
            PrivateMemorySize = logItem.PrivateMemorySize;
            VirtualMemorySize = logItem.VirtualMemorySize;

        }
    }

    internal class GridLogTimeItem : IGridLogItem
    {
        public string LType { get; set; }
        public string Username { get; set; }
        public string ProjectName { get; set; }
        public string ActionName { get; set; }
        public string MoreInformation { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ActionTime{ get; set; }
        

        public GridLogTimeItem(LogTimeItem logTimeItem)
        {
            LType = LogType.Info.ToString();
            Username = logTimeItem.Username;
            ProjectName = logTimeItem.ProjectName;
            ActionName = logTimeItem.ActionName;
            MoreInformation = logTimeItem.MoreInformation;
            StartTime = logTimeItem.StartTime.ToString();
            EndTime = logTimeItem.EndTime.ToString();
            ActionTime = logTimeItem.ActionTime;
        }

        [Browsable(false)]
        public string Text
        {
            get
            {
                var txt = "";
                try
                {
                    txt += "Log Type: " + LType + Environment.NewLine;
                    txt += "Project Name: " + ProjectName + Environment.NewLine;
                    txt += "Start Time: " + StartTime + Environment.NewLine;
                    txt += "End Time: " + EndTime + Environment.NewLine;
                    txt += "Action Time: " + ActionTime + Environment.NewLine;
                    txt += "Action Name: " + ActionName + Environment.NewLine;
                    txt += "More Information: " + MoreInformation + Environment.NewLine;
                    txt += "User Name: " + Username + Environment.NewLine;
                    
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return txt;
            }
        }
     
    }

    internal class GridProjectServerLogItem : IGridLogItem
    {
        public string LType { get; set; }
        public Guid ItemGuid { get; set; }
        public string ItemId { get; set; }
        public string ItemType { get; set; }
        public string ActionName { get; set; }

        public string Username { get; set; }
        public string ProjectName { get; set; }        
        public string DateTime { get; set; }        
        public string Info { get; set; }
        public bool Result { get; set; }
        public string StackTrace { get; set; }
        public int StatusCode { get; set; }

        [Browsable(false)]
        public string Text
        {
            get
            {
                var txt = "";
                try
                {
                    txt += "Log Type: " + LType + Environment.NewLine;
                    txt += "ItemGuid: " + ItemGuid + Environment.NewLine;
                    txt += "ItemId: " + ItemId + Environment.NewLine;
                    txt += "ItemType: " + ItemType + Environment.NewLine;
                    txt += "Action Name: " + ActionName + Environment.NewLine;
                    txt += "Project Name: " + ProjectName + Environment.NewLine;
                    txt += "User Name: " + Username + Environment.NewLine;
                    txt += "DateTime: " + DateTime + Environment.NewLine;
                    txt += "Info: " + Info + Environment.NewLine;
                    txt += "Result: " + Result + Environment.NewLine;
                    txt += "StackTrace: " + Environment.NewLine + StackTrace + Environment.NewLine;
                    txt += "StatusCode: " + StatusCode + Environment.NewLine;
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
                return txt;
            }
        }

        public GridProjectServerLogItem(ProjectServerLogItem logItem)
        {
            Username = logItem.Username;
            ProjectName = logItem.ProjectName;
            LType = logItem.LogType.ToString();
            ItemGuid = logItem.ItemGuid;
            ItemId = logItem.ItemId;
            ItemType = logItem.ItemType;
            DateTime = logItem.DateTime.ToString("MM/dd/yyyy hh:mm:ss tt");
            ActionName = logItem.ActionName;
            Info = logItem.Info;
            Result = logItem.Result;
            StackTrace = logItem.StackTrace;
            StatusCode = logItem.StatusCode;
        }


    }
}