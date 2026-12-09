using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using DXS.EventLogger;
using DXS.EventLogger.LogManager;

using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Logging
{    
    public class PCEEventLogger
    {
        private readonly string DEFAULT_LOG_NAME;        

        public static string PCE_MONITORING_LOG_NAME = "PCEMonitoring";

      
        public static BrandNameEnum BrandNameForInit{get; set;}


        private string applicationName;

        public string ApplicationName
        {
            get { return applicationName; }
        }

        public PCEEventLogger(string logName)
        {
            try
            {
                applicationName = "PCE";
                

                EventLoggerIntrface.InitilizeApplication(Path.Combine(Configs.ResourcesPath, "logs"), applicationName);
                //EventLoggerIntrface.InitilizeApplication(Path.Combine(PathAppProvider.PathAppProvider.PhysicalPath, "logs"), applicationName);
                EventLoggerIntrface.Instance.LoadLogConfig(Path.Combine(Configs.LoggingPath, "LogConfig.xml"), applicationName);
            }
            catch (Exception e1)
            {
                Console.WriteLine(e1.Message + ": " + e1.StackTrace);
            } 
            DEFAULT_LOG_NAME = logName;
            EventLoggerIntrface.Instance.AddCatagory(logName, applicationName);
        }

        public void SaveLogFile(string categoryName = "")
        {
            if(!string.IsNullOrEmpty(categoryName))
                EventLoggerIntrface.Instance.SaveCategory(categoryName, applicationName);
            EventLoggerIntrface.Instance.SaveCategory(DEFAULT_LOG_NAME, applicationName);
        }

        public void ForceSaveAllCategories()
        {
            EventLoggerIntrface.Instance.ForceSaveAllCategories();
        }

        public void DoWriteToLog(LogQueueObject logQueueObject)
        {
            if (string.IsNullOrEmpty(logQueueObject.CategoryName))
                logQueueObject.CategoryName = DEFAULT_LOG_NAME;
            logQueueObject.DoWriteOnEventLogger("1234", GetProjectName(), applicationName);
        }

        public void DoWriteToLog(List<LogQueueObject> logQueueObject, string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
                categoryName = DEFAULT_LOG_NAME;
            EventLoggerIntrface.Instance.AddNewLogItem(logQueueObject, GetProjectName(), "1234", categoryName, applicationName);
        }

        public void DoWriteToLog(LogTimeItem logTimeItem, string categoryName)
        {
            if (string.IsNullOrEmpty(categoryName))
                categoryName = DEFAULT_LOG_NAME;
            logTimeItem.DoWriteOnEventLogger("1234", GetProjectName(), categoryName, applicationName);
        }


        public void WriteInfo(object sender, string description, string categoryName = "", string actionType = "")
        {
            var logQueueObj = new LogQueueObject(description, Color.Blue, categoryName, actionType, LogType.Info, null,
                                                 DateTime.Now);
            DoWriteToLog(logQueueObj);
        }


        public void WriteWarring(object sender, string description, string categoryName = "", string actionType = "")
        {
            var logQueueObj = new LogQueueObject(description, Color.Blue, categoryName, actionType, LogType.Info, null,
                                                 DateTime.Now);
            DoWriteToLog(logQueueObj);
        }


        private string GetProjectName()
        {
            try
            {
                var projectName = MainManager.CurrentProject != null
                                      ? MainManager.CurrentProject.Name
                                      : "N/A";
                return projectName;
            }
            catch (Exception e)
            {
                return "N/A";
            }
        }
     
       

    }
}