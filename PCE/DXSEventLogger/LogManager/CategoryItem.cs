using System;
using System.Collections.Generic;
using System.Xml;
using XmlHandling;
using System;
using System.IO;
using System.Linq;
using System.Xml;
using DXS.EventLogger.LogManager;
using Janus.Windows.GridEX;
using XmlHandling;
using ZetaCompressionLibrary;
using DXS.EventLogger.FileManager;


namespace DXS.EventLogger.LogManager
{
    internal class CategoryItem
    {
        private const int MaxLogsForSave = 2000;

        private readonly List<ILogItem> _logs = new List<ILogItem>();

        private readonly List<ILogItem> _newLogs = new List<ILogItem>();

        private readonly List<ILogItem> _logsLoadedFromFile = new List<ILogItem>();

        private CategoryConfig _categoryConfig;
        public CategoryConfig CategoryConfig
        {
            get
            {
                if (_categoryConfig == null)
                    _categoryConfig = new CategoryConfig();
                return _categoryConfig;
            }
            set { _categoryConfig = value; }
        }

        public string CatagoryName { get; set; }

        public string RootLogDirPath { get; set; }

        public string CategoryDirectoryPath
        {
            get { return Path.Combine(RootLogDirPath, CatagoryName); }
        }

        public string LogFilePath
        {
            get             
            {
                var res = Path.Combine(RootLogDirPath, CatagoryName + ".log");
                if (!IsMustSaveOnFolder)
                    return res;
                if (File.Exists(res))
                    return res;
                return "";
            }
        }

        public int LogNumber
        {
            get
            {
                return Logs.Count;
            }
        }

        public string GetTreeNodeText
        {
            get
            {
                var res = CatagoryName;
                if (LogNumber > 0)
                    res += " [" + LogNumber + "]";
                if (UnreadLogs > 0)
                    res += " (" + UnreadLogs + ")";



                return res;
            }
        }

        public CategoryParentFolderType CategoryParentFolderType { get; set; }

        public bool IsDownloadCategory { get { return CategoryParentFolderType == CategoryParentFolderType.Downloads; } }

        public bool IsProjectServerCategory { get { return CategoryParentFolderType == CategoryParentFolderType.PS; } }

        public bool IsMustSaveOnFolder
        {
            get { return CategoryParentFolderType != CategoryParentFolderType.None; }
        }

        public int UnreadLogs { get; set; }

        public List<ILogItem> Logs { get { return _logs; } }

        public List<ILogItem> NewLogs { get { return _newLogs; } }

        public List<ILogItem> LogsLoadedFromFile { get { return _logsLoadedFromFile; } }

        public CategoryItem(string rootLogDirPath)
        {
            try
            {
                RootLogDirPath = rootLogDirPath;

                CategoryConfig.MaxLogNumber = 50000;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void AddLog(ILogItem logItem)
        {
            try
            {
                RemoveLastLog();
                NewLogs.Insert(0, logItem);
                UnreadLogs++;
                if (UnreadLogs > CategoryConfig.MaxLogNumber)
                    UnreadLogs = CategoryConfig.MaxLogNumber;
                SaveDownloadCategoryWithCheck();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        public void AddLog(List<ILogItem> logItems)
        {
            try
            {
                RemoveLastLog();
                NewLogs.InsertRange(0, logItems);
                UnreadLogs += logItems.Count;
                if (UnreadLogs > CategoryConfig.MaxLogNumber)
                    UnreadLogs = CategoryConfig.MaxLogNumber;
                SaveDownloadCategoryWithCheck();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private void RemoveLastLog()
        {
            try
            {
                if (IsMustSaveOnFolder)
                    return;
                if (NewLogs.Count < CategoryConfig.MaxLogNumber)
                    return;
                NewLogs.RemoveAt(NewLogs.Count - 1);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public void ClearCategory()
        {
            NewLogs.Clear();
            LogsLoadedFromFile.Clear();
            Logs.Clear();
            _logs.Clear();
            UnreadLogs = 0;
        }


        public XmlDocument GetXMLDoc()
        {
            var xmlDoc = XmlHandler.SetUpXMLFileFirstTime("CatagoryLog");
            XmlHandler.AddAttribute(xmlDoc, xmlDoc.DocumentElement, "CatagoryName", CatagoryName);
            XmlHandler.AddAttribute(xmlDoc, xmlDoc.DocumentElement, "UnreadLogs", UnreadLogs.ToString());
            XmlHandler.AddAttribute(xmlDoc, xmlDoc.DocumentElement, "NewLog", "True");

            var catConfigNode = CategoryConfig.GetLogXmlNode(xmlDoc);
            xmlDoc.DocumentElement.AppendChild(catConfigNode);

            return xmlDoc;
        }

        public void SaveDownloadCategoryWithCheck()
        {
            if (NewLogs.Count > MaxLogsForSave)
                SaveCategory();
        }

        public void SaveCategory()
        {
            try
            {
                
                XmlDocument xmlDoc = null;

                if (File.Exists(LogFilePath) && !IsMustSaveOnFolder)
                {
                    xmlDoc = LogFileManager.GetXmlDocumentWithCheckOptimization(LogFilePath);
                    if(xmlDoc == null)
                        xmlDoc = GetXMLDoc();
                    var unReadAtt = xmlDoc.DocumentElement.Attributes.GetNamedItem("UnreadLogs");
                    if (unReadAtt != null)
                        unReadAtt.Value = UnreadLogs.ToString();
                }
                else
                {
                    if(NewLogs.Count == 0)
                        return;
                    xmlDoc = GetXMLDoc();
                }
                for (int i = NewLogs.Count - 1; i >= 0; i--)
                {
                    var node = NewLogs[i].GetLogXmlNode(xmlDoc);
                    if (node != null && xmlDoc.DocumentElement != null)
                        xmlDoc.DocumentElement.InsertAfter(node, xmlDoc.DocumentElement.FirstChild);
                }
                if (!IsMustSaveOnFolder)
                    for (int i = xmlDoc.DocumentElement.ChildNodes.Count - 1; i > CategoryConfig.MaxLogNumber; i--)
                    {
                        xmlDoc.DocumentElement.RemoveChild(xmlDoc.DocumentElement.ChildNodes[i]);
                    }                
                SaveCategoryToFile(xmlDoc);
                NewLogs.Clear();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private void SaveCategoryToFile(XmlDocument xmlDocument)
        {
            var categoryFilePath = LogFilePath;
            if (IsMustSaveOnFolder)
            {                
                if (!Directory.Exists(CategoryDirectoryPath))
                    Directory.CreateDirectory(CategoryDirectoryPath);
                var files = Directory.GetFiles(CategoryDirectoryPath);
                var fileNames = new List<string>();
                foreach (string file in files)
                {
                    fileNames .Add(Path.GetFileNameWithoutExtension(file));
                }
                var newFileName = 0;
                var dlLogFileName = "";
                while (true)
                {
                    dlLogFileName = newFileName.ToString("0000");
                    if (!fileNames.Contains(dlLogFileName))
                        break;
                    newFileName++;
                }
                categoryFilePath = Path.Combine(CategoryDirectoryPath, dlLogFileName + ".log");
            }
            LogFileManager.SetFileReadOnlyAttributes(categoryFilePath);
            bool optimize = !IsProjectServerCategory;
            LogFileManager.SaveXmlDocumentWithCheckOptimization(xmlDocument, categoryFilePath, optimize);
        }

        private void LoadCategoryLogsFromXml()
        {            
            LogsLoadedFromFile.Clear();
            if (File.Exists(LogFilePath))
            {
                LoadLogsFromFile(LogFilePath);
                return;
            }

            if (Directory.Exists(CategoryDirectoryPath))
            {
                var files = Directory.GetFiles(CategoryDirectoryPath);
                for (int i = files.Length - 1; i >= 0; i--)
                    LoadLogsFromFile(files[i]);
            }
        }

        private void LoadLogsFromFile(string logFilePath)
        {
            var xmlDoc = LogFileManager.GetXmlDocumentWithCheckOptimization(logFilePath);
            if (xmlDoc != null && xmlDoc.DocumentElement != null)
            {
                var logItems = xmlDoc.DocumentElement.SelectNodes("Log");
                if (logItems != null)
                    foreach (XmlNode node in logItems)
                    {
                        var logItem = LogItem.GetLogItem(node);
                        if (logItem != null)
                            LogsLoadedFromFile.Add(logItem);
                    }
                var logTimeItems = xmlDoc.DocumentElement.SelectNodes("LogTime");
                if (logTimeItems != null)
                    foreach (XmlNode node in logTimeItems)
                    {
                        var logItem = LogTimeItem.GetLogItem(node);
                        if (logItem != null)
                            LogsLoadedFromFile.Add(logItem);
                    }
                var psItems = xmlDoc.DocumentElement.SelectNodes("PsLogItem");
                if (psItems != null)
                    foreach (XmlNode node in psItems)
                    {
                        var logItem = ProjectServerLogItem.GetLogItem(node);
                        if (logItem != null)
                            LogsLoadedFromFile.Add(logItem);
                    }
            }
        }

        public void UpdateLogs()
        {            
            LoadCategoryLogsFromXml();           
            _logs.Clear();
            var temps = new List<ILogItem>();
            temps.AddRange(NewLogs);
            temps.AddRange(LogsLoadedFromFile);
            var count = Math.Min(temps.Count, CategoryConfig.MaxLogNumber);
            if (IsMustSaveOnFolder)
                _logs.AddRange(temps);
            else
                _logs.AddRange(temps.GetRange(0, count));
           temps.Clear();
        }

        public void Clear()
        {
            NewLogs.Clear();
            LogsLoadedFromFile.Clear();
            _logs.Clear();
        }
    }

    internal enum CategoryParentFolderType
    {
        None=0,
        Downloads = 1,
        PS = 2,
        Sctipts = 3
    }
}