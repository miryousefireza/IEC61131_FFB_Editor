using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DXS.EventLogger;

namespace Hmi.EventLoging
{
    public class EventLogger
    {
        private static EventLogger instance;

        public static void Show(IWin32Window owner)
        {
           // EventLoggerIntrface.Instance.ShowEventLogDialog(owner);
        }

        public static void ShowEventLogDialog(IWin32Window owner)
        {
          //  EventLoggerIntrface.Instance.ShowEventLogDialog(owner);
        }
        public static EventLogger InitializeLogger(string applicationName)
        {
            try
            {
                if (instance == null)
                {
                    instance = new EventLogger();
                    EventLoggerIntrface.InitilizeApplication(applicationName);
                }
                return instance;
            }
            catch (Exception exception)
            {
                return null;
            }
        }

        public static EventLogger InitializeLogger(string appName, string cfgPath)
        {
            try
            {
                if (instance == null)
                {
                    instance = new EventLogger();
                    EventLoggerIntrface.InitilizeLogger(appName, cfgPath);
                }

                return instance;
            }
            catch (Exception exception)
            {

                return null;
            }
        }

        public static void WriteEntry(string projectName, string categoryName, System.Diagnostics.EventLogEntryType eventLogEntryType)
        {
           // EventLoggerIntrface.Instance.WriteEntry(projectName, categoryName, eventLogEntryType);
        }

        public static void WriteEntry(string projectName, string categoryName, System.Diagnostics.EventLogEntryType eventLogEntryType, int errorCode)
        {
           // EventLoggerIntrface.Instance.WriteEntry(projectName, categoryName, eventLogEntryType, errorCode);
        }

        public static void WriteInfo(string categoryName, string message, string userName)
        {
            WriteInfo(categoryName, message, userName, true);
        }

        public static void WriteInfo(string categoryName, string message, string userName, bool saveToFile)
        {
            WriteInfo(categoryName, message, userName, DateTime.Now, saveToFile);
        }

        public static void WriteInfo(string categoryName, string message, string userName, DateTime dateTime)
        {
            WriteInfo(categoryName, message, userName, dateTime, true);
        }

        public static void WriteInfo(string categoryName, string message, string userName, DateTime dateTime, bool saveToFile)
        {
            try
            {
                WriteInfo("N/A", categoryName, message, userName, dateTime, saveToFile);
            }
            catch (Exception e)
            {

            }
        }

        public static void WriteInfo(string projectName, string categoryName, string message, string userName, DateTime dateTime, bool saveToFile)
        {
            try
            {
                //EventLoggerIntrface.Instance.WriteInfo(projectName, categoryName, dateTime, message, userName);
            }
            catch (Exception e)
            {

            }
        }

        public static void WriteWarning(string categoryName, string message, string userName)
        {
            WriteWarning(categoryName, message, userName, true);
        }

        public static void WriteWarning(string categoryName, string message, string userName, bool saveToFile)
        {
            WriteWarning("N/A", categoryName, message, userName, saveToFile);
        }

        public static void WriteWarning(string projectName, string categoryName, string message, string userName, bool saveToFile)
        {
            try
            {
                EventLoggerIntrface.Instance.WriteWarning(projectName, categoryName, message, userName);
                //if (saveToFile)
                //    EventLoggerIntrface.Instance.SaveCategory(categoryName);
            }
            catch (Exception e)
            {

            }
        }

        public static void WriteError(string categoryName, int errorCode, string message, string userName)
        {
            WriteError(categoryName, errorCode, message, DateTime.Now, userName);
        }

        public static void WriteError(string categoryName, int errorCode, string message, DateTime timestamp, string userName)
        {
            WriteError(categoryName, errorCode, message, timestamp, userName, true);
        }

        public static void WriteError(string categoryName, int errorCode, string message, DateTime timestamp, string userName, bool saveLogFile)
        {
            WriteError("N/A", categoryName, errorCode, message, timestamp, userName, saveLogFile);
        }

        public static void WriteError(string projectName, string categoryName, int errorCode, string message, DateTime timestamp, string userName, bool saveLogFile)
        {
            try
            {
                //EventLoggerIntrface.Instance.WriteError(projectName, categoryName, errorCode, timestamp, message, userName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }

        public static void WriteMonitoringInfo(string categoryName, string message, DateTime timestamp, string userName)
        {
            try
            {
                EventLoggerIntrface.Instance.WriteMonitoringLog("N/A", categoryName, timestamp, message, userName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }

        public static void WriteMonitoringInfo(string projectName, string categoryName, string message, DateTime timestamp, string userName)
        {
            try
            {
                EventLoggerIntrface.Instance.WriteMonitoringLog(projectName, categoryName, timestamp, message, userName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }

        public static void WriteLog(LOG_TYPE logType, string categoryName, int errCode, string message, string userName)
        {
            try
            {
                EventLoggerIntrface.Instance.WriteLog(logType, categoryName, errCode, message, userName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }



        public static void WriteLog(LOG_TYPE logType, string categoryName, int errCode, string message, string userName, string projectName)
        {
            try
            {
                EventLoggerIntrface.Instance.WriteLog(logType, categoryName, errCode, message, userName, projectName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }


        public static void WriteLog(LOG_TYPE logType, string categoryName, int errorCode, DateTime dateTime, string message, string userName, string actionName, string projectName)
        {
            try
            {
                //EventLoggerIntrface.Instance.WriteLog(logType, categoryName, errorCode, dateTime, message, userName, actionName, projectName);

            }
            catch (Exception e)
            {
                MessageBox.Show("uncaught internal error, unable to log\r\n" + e.Message + "\r\n" + e.StackTrace);
            }
        }



    }

    public enum LOG_TYPE
    {
        INFO = 1,
        WARNING = 2,
        ERROR = 3,
        SUCCESS = 4,
        MonitoringLog = 5,
    }
}
