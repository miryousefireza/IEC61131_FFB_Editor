using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DXS.EventLogger.LogManager;
using DXS.EventLogger.ViewManager;
using Hmi.EventLoging;
using System.Diagnostics;
using Timer = System.Threading.Timer;

namespace DXS.EventLogger
{
    public class EventLoggerIntrface
    {
        private readonly Dictionary<string, LogManager.LogManager> _applications = new Dictionary<string, LogManager.LogManager>();

        internal Dictionary<string, LogManager.LogManager> Applications { get { return _applications; } }

        public static FrmLogControl FrmLogControl { get; set; }

        private static EventLoggerIntrface _instance;
        public static EventLoggerIntrface Instance
        {
            get
            {
                if(_instance == null)
                    _instance = new EventLoggerIntrface();
                return _instance;
            }
        }


        #region Methods

        public static void InitilizeLogger(string applicationName, string cfgPath)
        {
            var loggingPath = Path.Combine(PathAppProvider.PathAppProvider.PhysicalPath, "logs");
            LogManager.LogManager.InitilizeApplication(loggingPath, applicationName);
            if (File.Exists(cfgPath))
                Instance.LoadLogConfig(cfgPath);
        }

        public static void InitilizeApplication(string applicationName)
        {
            if (Instance.Applications.ContainsKey(applicationName))
                Instance.Applications.Remove(applicationName);
            var loggingPath = Path.Combine(PathAppProvider.PathAppProvider.PhysicalPath, "logs");
            var  logManager = LogManager.LogManager.InitilizeApplication(loggingPath, applicationName);
            var logConfigFile = Path.Combine(PathAppProvider.PathAppProvider.PhysicalPath, "LogConfig.xml");
            if (File.Exists(logConfigFile))
                logManager.LoadLogConfig(logConfigFile);
            Instance.Applications.Add(applicationName, logManager);
        }
        public static void InitilizeApplication(string rootLogsDir, string applicationName)
        {
            try
            {
                if (Instance.Applications.ContainsKey(applicationName))
                    Instance.Applications.Remove(applicationName);
                var logManager = LogManager.LogManager.InitilizeApplication(rootLogsDir, applicationName);                
                Instance.Applications.Add(applicationName, logManager);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void LoadLogConfig(string logConfigPath, string appName = "")
        {
            try
            {               
                if(Applications.ContainsKey(appName))
                    Applications[appName].LoadLogConfig(logConfigPath);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void AddCatagory(string categoryName, string appName)
        {
            try
            {
                Instance.Applications[appName].AddCatagory(categoryName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public event ShowDownloadSummeryEvent ShowDownloadSummeryHandler;
        public void RaiseShowDownloadSummery(object sender, string downloadSummuryFilePath)
        {
            if (ShowDownloadSummeryHandler != null)
                ShowDownloadSummeryHandler(sender, downloadSummuryFilePath);
        }


        public void ShowEventLogDialog(IWin32Window owner, string appName)
        {
            Show(owner, appName);
        }
        public void Show(IWin32Window owner, string appName)
        {
            try
            {
                if (FrmLogControl == null)
                {
                    FrmLogControl = new FrmLogControl(appName);
                    FrmLogControl.Text = "Log Control";
                    if (!string.IsNullOrEmpty(appName))
                        FrmLogControl.Text += " (" + appName + ")";
                    FrmLogControl.Show(owner);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void SaveCategory(string categoryName, string appName)
        {
            try
            {
                Instance.Applications[appName].SaveCategory(categoryName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void ForceSaveAllCategories(string applicationName  = "")
        {
            try
            {
                if (string.IsNullOrEmpty(applicationName))
                {
                    foreach (var application in Applications)
                    {
                        application.Value.ForceSaveAllCategories();
                    }
                }
                else if(Applications.ContainsKey(applicationName))
                    Applications[applicationName].ForceSaveAllCategories();
                //LogManager.LogManager.Instance.ForceSaveAllCategories();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private void AddNewLogItem(LogItem logItem, string categoryName, string appName)
        {
            Instance.Applications[appName].AddNewLogItem(logItem, categoryName);
            if (FrmLogControl != null)
                FrmLogControl.DoAutoRefresh();
        }

        public void AddNewLogItem(LogQueueObject logQueueObject, string projectName, string userName, string categoryName, string appName)
        {
            var logItem = new LogItem(logQueueObject, projectName, userName);

            Instance.Applications[appName].AddNewLogItem(logItem, categoryName);
            if (FrmLogControl != null)
                FrmLogControl.DoAutoRefresh();
        }

        private void AddNewLogItem(List<ILogItem> logItems, string categoryName, string appName)
        {
            Instance.Applications[appName].AddNewLogItem(logItems, categoryName);
            if (FrmLogControl != null)
                FrmLogControl.DoAutoRefresh();
        }

        public void AddNewLogItem(List<LogQueueObject> logQueueObjects, string projectName, string userName, string categoryName, string appName)
        {
            var logItems = new List<ILogItem>();
            foreach(var logQueue in logQueueObjects)
                logItems.Add(new LogItem(logQueue, projectName, userName));
            Instance.Applications[appName].AddNewLogItem(logItems, categoryName);
            if (FrmLogControl != null)
                FrmLogControl.DoAutoRefresh();
        }


        #endregion

        #region ErrorMethods

        public void WriteError(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, float privateMemorySize, float virtualMemorySize, string appName)
        {
            try
            {
                var logItem = new LogItem(errorCode, LogType.Error, dateTime, message, userName, actionName, projectName);
                logItem.PrivateMemorySize = privateMemorySize;
                logItem.VirtualMemorySize = virtualMemorySize;
                AddNewLogItem(logItem, categoryName, appName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void WriteError(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string appName)
        {
            WriteError(projectName, categoryName, errorCode, dateTime, message, userName, "General", 0 , 0, appName);
        }

        //public void WriteError(string projectName, string categoryName, int errorCode, DateTime dateTime, string message)
        //{
        //    WriteError(projectName, categoryName, errorCode, dateTime, message, "N/A", "General");
        //}

        public void WriteError(string projectName, string categoryName, int errorCode, string message, string appName)
        {
            WriteError(projectName, categoryName, errorCode, DateTime.Now, message, "N/A", "General", 0, 0, appName);
        }

        //public void WriteError(string projectName, string categoryName, string message)
        //{
        //    WriteError(projectName, categoryName, 0, DateTime.Now, message, "N/A", "General");
        //}

        public void WriteError(string projectName, string categoryName, DateTime dateTime, string message, string userName, string appName, string actionType = "General", float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            WriteError(projectName, categoryName, 0, dateTime, message, userName, actionType, privateMemorySize,
                       virtualMemorySize, appName);
        }

        //public void WriteError(string projectName, string categoryName, string message, string userName, string actionType = "General")
        //{
        //    WriteError(projectName, categoryName, 0, DateTime.Now, message, userName, actionType);
        //}

        //public void WriteError(string projectName, string categoryName, DateTime dateTime, string message)
        //{
        //    WriteError(projectName, categoryName, 0, dateTime, message, "N/A", "General");
        //}       

        #endregion

        #region InfoMethods

        public void WriteInfo(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            try
            {
                var logItem = new LogItem(errorCode, LogType.Info, dateTime, message, userName, actionName, projectName);
                logItem.PrivateMemorySize = privateMemorySize;
                logItem.VirtualMemorySize = virtualMemorySize;
                AddNewLogItem(logItem, categoryName, appName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void WriteInfo(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string appName)
        {
            WriteInfo(projectName, categoryName, errorCode, dateTime, message, userName, "General",appName);
        }

        public void WriteInfo(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string appName)
        {
            WriteInfo(projectName, categoryName, errorCode, dateTime, message, "N/A", "General", appName);
        }

        public void WriteInfo(string projectName, string categoryName, int errorCode, string message, string appName)
        {
            WriteInfo(projectName, categoryName, errorCode, DateTime.Now, message, "N/A", "General",appName);
        }

        public void WriteInfo(string projectName, string categoryName, string message, string appName)
        {
            WriteInfo(projectName, categoryName, 0, DateTime.Now, message, "N/A", "General",appName);
        }

        public void WriteInfo(string projectName, string categoryName, DateTime dateTime, string message, string userName, string appName)
        {
            WriteInfo(projectName, categoryName, 0, dateTime, message, userName, "General",appName);
        }

        public void WriteInfo(string projectName, string categoryName, string message, string userName, string appName)
        {
            WriteInfo(projectName, categoryName, 0, DateTime.Now, message, userName, "General",appName);
        }

        //public void WriteInfo(string projectName, string categoryName, string message, string userName, string actionType)
        //{
        //    WriteInfo(projectName, categoryName, 0, DateTime.Now, message, userName, actionType);
        //}

        public void WriteInfo(string projectName, string categoryName, string message, string userName, string actionType, DateTime dateTime, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            WriteInfo(projectName, categoryName, 0, dateTime, message, userName, actionType, appName,privateMemorySize, virtualMemorySize);
        }

        //public void WriteInfo(string projectName, string categoryName, DateTime dateTime, string message)
        //{
        //    WriteInfo(projectName, categoryName, 0, dateTime, message, "N/A", "General");
        //}

        public void WriteEntry(string categoryName, string message, EventLogEntryType eventLogEntryType, string appName)
        {
            WriteEntry(categoryName, message, eventLogEntryType, 0,appName);
        }
        public void WriteEntry(string categoryName, string message, EventLogEntryType eventLogEntryType,int errorCode, string appName)
        {
            switch (eventLogEntryType)
            {
                case EventLogEntryType.Error:
                    WriteError("", categoryName, errorCode, message, appName);
                    break;
                case EventLogEntryType.Warning:
                    WriteWarning("", categoryName, errorCode, message, appName);
                    break;
                case EventLogEntryType.Information:
                    WriteInfo("", categoryName, errorCode, message, appName);
                    break;
            }
            SaveCategory(categoryName, appName);
            if (FrmLogControl != null)
                FrmLogControl.DoAutoRefresh();
        }
     
        
        #endregion

        #region WarningMethods

        public void WriteWarning(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            try
            {
                var logItem = new LogItem(errorCode, LogType.Warning, dateTime, message, userName, actionName, projectName);
                logItem.PrivateMemorySize = privateMemorySize;
                logItem.VirtualMemorySize = virtualMemorySize;
                AddNewLogItem(logItem, categoryName, appName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void WriteWarning(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string appName)
        {
            WriteWarning(projectName, categoryName, errorCode, dateTime, message, userName, "General", appName);
        }

        public void WriteWarning(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string appName)
        {
            WriteWarning(projectName, categoryName, errorCode, dateTime, message, "N/A", "General",appName);
        }

        public void WriteWarning(string projectName, string categoryName, int errorCode, string message, string appName)
        {
            WriteWarning(projectName, categoryName, errorCode, DateTime.Now, message, "N/A", "General", appName);
        }

        public void WriteWarning(string projectName, string categoryName, string message, string appName)
        {
            WriteWarning(projectName, categoryName, 0, DateTime.Now, message, "N/A", "General", appName);
        }

        public void WriteWarning(string projectName, string categoryName, DateTime dateTime, string message, string userName, string appName)
        {
            WriteWarning(projectName, categoryName, 0, dateTime, message, userName, "General", appName);
        }

        public void WriteWarning(string projectName, string categoryName, string message, string userName, string appName)
        {
            WriteWarning(projectName, categoryName, 0, DateTime.Now, message, userName, "General", appName);
        }

        public void WriteWarning(string projectName, string categoryName, DateTime dateTime, string message, string appName)
        {
            WriteWarning(projectName, categoryName, 0, dateTime, message, "N/A", "General", appName);
        }

        #endregion

        #region WriteMonitoringLog

        public void WriteMonitoringLog(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            try
            {
                var logItem = new LogItem(errorCode, LogType.Warning, dateTime, message, userName, actionName, projectName);
                logItem.PrivateMemorySize = privateMemorySize;
                logItem.VirtualMemorySize = virtualMemorySize;
                AddNewLogItem(logItem, categoryName, appName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void WriteMonitoringLog(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            WriteMonitoringLog(projectName, categoryName, errorCode, dateTime, message, userName, "General", appName);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, int errorCode, DateTime dateTime, string message, string appName)
        {
            WriteMonitoringLog(projectName, categoryName, errorCode, dateTime, message, "N/A", "General", appName);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, int errorCode, string message, string appName)
        {
            WriteMonitoringLog(projectName, categoryName, errorCode, DateTime.Now, message, "N/A", "General", appName);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, string message, string appName)
        {
            WriteMonitoringLog(projectName, categoryName, 0, DateTime.Now, message, "N/A", "General", appName);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, DateTime dateTime, string message, string userName, string appName, float privateMemorySize = 0, float virtualMemorySize = 0)
        {
            WriteMonitoringLog(projectName, categoryName, 0, dateTime, message, userName, "General", appName, privateMemorySize, virtualMemorySize);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, string message, string userName, string appName)
        {
            WriteMonitoringLog(projectName, categoryName, 0, DateTime.Now, message, userName, "General", appName);
        }

        public void WriteMonitoringLog(string projectName, string categoryName, DateTime dateTime, string message, string appName)
        {
            WriteMonitoringLog(projectName, categoryName, 0, dateTime, message, "N/A", "General",appName);
        }

        #endregion

        public void WriteLog(LOG_TYPE logType, string categoryName, int errCode, string message, string userName)
        {
            //WriteLog(logType, categoryName, errCode, DateTime.Now, message, userName, "General", "N/A");
        }

        public void WriteLog(LOG_TYPE logType, string categoryName, int errCode, string message, string userName, string projectName)
        {
            //WriteLog(logType, categoryName, errCode, DateTime.Now, message, userName, "General", projectName);
        }


        public void WriteLog(LOG_TYPE logType, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, string projectName, string appName)
        {
            try
            {
                LogType currentLogType = LogType.Info;
                switch (logType)
                {
                    case LOG_TYPE.ERROR:
                        currentLogType = LogType.Error;
                        break;
                    case LOG_TYPE.INFO:
                        currentLogType = LogType.Info;
                        break;
                    case LOG_TYPE.MonitoringLog:
                        currentLogType = LogType.MonitoringLog;
                        break;
                    case LOG_TYPE.SUCCESS:
                        currentLogType = LogType.Success;
                        break;
                    case LOG_TYPE.WARNING:
                        currentLogType = LogType.Warning;
                        break;
                }

                var logItem = new LogItem(errorCode, currentLogType, dateTime, message, userName, actionName, projectName);
                AddNewLogItem(logItem, categoryName, appName);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void SetectTreeNode(string nodeName)
        {
            FrmLogControl.SetectTreeNode(nodeName);
        }

    }

    public class LogQueueObject
    {
        public Exception Exception { get; set; }
        public string CategoryName { get; set; }
        public string ActionName { get; set; }
        public LogType LogType { get; set; }
        public string Text { get; set; }
        public Color Color { get; set; }
        public DateTime DateTime { get; set; }

        public float PrivateMemorySize { get; set; }
        public float VirtualMemorySize { get; set; }
        public object Source { get; set; }
        public TargetOfLogItem TargetOfLogItem { get; set; }

        public string TextForOutput
        {
            get { return LogType.ToString().ToUpper() + ":\t" + DateTime + " " + Text; }
        }

        public LogQueueObject(string text, Color color, string categoryName, string actionName, LogType logType, Exception exception, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
        {
            Text = text;
            this.Color = color;
            CategoryName = categoryName;
            ActionName = actionName;
            LogType = logType;
            Exception = exception;
            DateTime = DateTime.Now;
            TargetOfLogItem = targetOfLogItem;
        }

        public LogQueueObject(string text, Color color, string categoryName, string actionName, LogType logType, Exception exception, DateTime dateTime, TargetOfLogItem targetOfLogItem = TargetOfLogItem.EventLoggerAndOutput)
            : this(text, color, categoryName, actionName, logType, exception, targetOfLogItem)
        {
            DateTime = dateTime;
        }

        public void DoWriteOnEventLogger(string userName, string projectName, string appName)
        {
            EventLoggerIntrface.Instance.AddNewLogItem(this, projectName, userName, CategoryName, appName);
        }
    }

    public enum TargetOfLogItem
    {
        EventLoggerAndOutput,
        EventLogger,
        Output,
        None
    }
}