using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DXS.EventLogger.FileManager;
using DXS.EventLogger.ViewManager;

namespace DXS.EventLogger.LogManager
{
    internal class LogManager
    {
        
        //private static LogManager _instance;
        //public static LogManager Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //            _instance = new LogManager();
        //        return _instance;
        //    }
        //}

        private readonly Dictionary<string, CategoryItem> _categoryItems = new Dictionary<string, CategoryItem>();
        private readonly List<string> _forceSaveCategories = new List<string>();

        public Dictionary<string, CategoryItem> CategoryItems { get { return _categoryItems; } }
        public List<string> ForceSaveCategories { get { return _forceSaveCategories; } }

        public string ApplicationName { get; set; }
        public string RootLogsDir { get; set; }
        public string LogConfigPath { get; private set; }
        public CategoryConfig AllCategoryConfig { get; set; }

        private object _lockObject = new object();  


        public static LogManager InitilizeApplication(string rootLogsDir, string applicationName)
        {
            var logManager = new LogManager();
            logManager.ApplicationName = applicationName;
            logManager.RootLogsDir = rootLogsDir;
            logManager.ClearAll();
            var dirLog = Path.Combine(logManager.RootLogsDir, logManager.ApplicationName);
            if (!Directory.Exists(dirLog))
                Directory.CreateDirectory(dirLog);
            return logManager;

            //lock (logManager._lockObject)
            //{
            //    Instance.ApplicationName = applicationName;
            //    Instance.RootLogsDir = rootLogsDir;
            //    Instance.ClearAll();
            //    var dir = Path.Combine(Instance.RootLogsDir, Instance.ApplicationName);
            //    if (!Directory.Exists(dir))
            //        Directory.CreateDirectory(dir);                
            //}
        }

        private void ClearAll()
        {
            CategoryItems.Clear();
            ForceSaveCategories.Clear();

        }

        public void ClearCatogory(string categoryName)
        {
            lock (_lockObject)
            {
                if (CategoryItems.ContainsKey(categoryName))
                {
                    CategoryItems[categoryName].ClearCategory();
                    AddForceSaveCatogories(categoryName);
                }
            }
        }

        public void AddCatagory(string categoryName)
        {
            lock (_lockObject)
            {
                if(string.IsNullOrEmpty(categoryName))
                    return;
                var dir = Path.Combine(RootLogsDir, ApplicationName);
                //var catagoryPath = Path.Combine(dir, categoryName + ".log");
                CategoryItem categoryItem;
                if (CategoryItems.ContainsKey(categoryName))
                {
                    categoryItem = CategoryItems[categoryName];
                    categoryItem.RootLogDirPath = dir;
                }
                else
                {
                    categoryItem = new CategoryItem(dir);
                    if(categoryName.StartsWith("Download_"))
                        categoryItem.CategoryParentFolderType = CategoryParentFolderType.Downloads;
                    if (categoryName.StartsWith("PS_"))
                        categoryItem.CategoryParentFolderType = CategoryParentFolderType.PS;
                    if (categoryName.StartsWith("Script_"))
                        categoryItem.CategoryParentFolderType = CategoryParentFolderType.Sctipts;
                    categoryItem.CatagoryName = categoryName;
                    CategoryItems.Add(categoryName, categoryItem);
                    //LogFileManager.LoadCatagory(categoryItem);
                }
              
                //catagoryItem.LoadCatagory();                
            }
        }

        public void AddForceSaveCatogories(string categoryName)
        {
            if(!ForceSaveCategories.Contains(categoryName))
                ForceSaveCategories.Add(categoryName);
        }

        public void AddNewLogItem(ILogItem logItem, string categoryName)
        {
            lock (_lockObject)
            {
                if (!CategoryItems.ContainsKey(categoryName))
                {
                    AddCatagory(categoryName);
                    if (!File.Exists(LogConfigPath))
                        SaveLoggingConfig();
                }
                AddForceSaveCatogories(categoryName);                  
                CategoryItems[categoryName].AddLog(logItem);
            }
        }


        public void AddNewLogItem(List<ILogItem> logItems, string categoryName)
        {
            lock (_lockObject)
            {
                if (!CategoryItems.ContainsKey(categoryName))
                {
                    AddCatagory(categoryName);
                    if (!File.Exists(LogConfigPath))
                        SaveLoggingConfig();
                }
                AddForceSaveCatogories(categoryName);
                CategoryItems[categoryName].AddLog(logItems);
            }
        }

        public void ForceSaveAllCategories()
        {
            lock (_lockObject)
            {
                foreach (string forceSaveCategory in ForceSaveCategories)
                {
                    if (CategoryItems.ContainsKey(forceSaveCategory))
                    {
                        LogFileManager.SaveCategory(CategoryItems[forceSaveCategory]);               
                    }
                }
                ForceSaveCategories.Clear();
            }
        }

        public void SaveCategory(string categoryName)
        {
            lock (_lockObject)
            {
                if (CategoryItems.ContainsKey(categoryName))
                {
                    LogFileManager.SaveCategory(CategoryItems[categoryName]);
                    if (ForceSaveCategories.Contains(categoryName))
                        ForceSaveCategories.Remove(categoryName);
                }
            }
        }
  
        public void LoadLogConfig(string logConfigPath)
        {
            lock (_lockObject)
            {
                LogConfigPath = logConfigPath;
                var doc = new XmlDocument();
                if (File.Exists(LogConfigPath))
                {
                    doc.Load(LogConfigPath);
                    var applicationNodes = doc.DocumentElement.SelectNodes("/applications/application");
                    foreach (XmlNode applicationNode in applicationNodes)
                    {
                        var appNameAtt = applicationNode.Attributes.GetNamedItem("name");
                        if (appNameAtt != null && appNameAtt.Value.ToLower() == ApplicationName.ToLower())
                        {
                            AllCategoryConfig = new CategoryConfig();
                            var allCategiryNode = applicationNode.SelectSingleNode("CategoryProperties");
                            AllCategoryConfig.LoadConfigFromXmlNode(allCategiryNode);

                            var catList = applicationNode.SelectNodes("categories/category");
                            if (catList != null)
                                foreach (XmlNode nodeList in catList)
                                {
                                    AddCatagory(nodeList.InnerText);
                                }
                        }
                    }
                }
                var dir = Path.Combine(RootLogsDir, ApplicationName);
                var dlFiles = Directory.GetFiles(dir);
                var dlFolders = Directory.GetDirectories(dir);
                var dlNames = new List<string>();
                foreach (var dlFile in dlFiles)
                {
                    var fileName = Path.GetFileName(dlFile);
                    if (!string.IsNullOrEmpty(fileName) && (fileName.StartsWith("Download_")|| fileName.StartsWith("PS_")))
                    {
                        var catName = fileName.Replace(".log", "");
                        dlNames.Add(catName);
                    }
                }
                foreach (string dlFolder in dlFolders)
                {
                    var catName = Path.GetFileNameWithoutExtension(dlFolder);
                    dlNames.Add(catName);
                }
                dlNames.Sort();
                foreach (var catName in dlNames)
                {
                    if (!string.IsNullOrEmpty(catName) && catName.StartsWith("Download_"))
                    {                        
                        AddCatagory(catName);
                        if(CategoryItems.ContainsKey(catName))
                            CategoryItems[catName].CategoryParentFolderType = CategoryParentFolderType.Downloads;
                    }
                    else if (!string.IsNullOrEmpty(catName) && catName.StartsWith("PS_"))
                    {                        
                        AddCatagory(catName);
                        if(CategoryItems.ContainsKey(catName))
                            CategoryItems[catName].CategoryParentFolderType = CategoryParentFolderType.PS;
                    }
                    else if (!string.IsNullOrEmpty(catName) && catName.StartsWith("Script_"))
                    {                        
                        AddCatagory(catName);
                        if(CategoryItems.ContainsKey(catName))
                            CategoryItems[catName].CategoryParentFolderType = CategoryParentFolderType.Sctipts;
                    }
                }

            }
        }


        public void SaveLoggingConfig()
        {
            lock (_lockObject)
            {
                if(string.IsNullOrEmpty(LogConfigPath))
                    return;
                var xmlDoc = new XmlDocument();
                if (File.Exists(LogConfigPath))
                {
                    xmlDoc.Load(LogConfigPath);
                }
                else
                {
                    var appsNode = xmlDoc.CreateElement("applications");
                    xmlDoc.AppendChild(appsNode);
                    var appNode = xmlDoc.CreateElement("application");
                    XmlHandling.XmlHandler.AddAttribute(xmlDoc, appNode, "name", ApplicationName);
                    appsNode.AppendChild(appNode);
                }
                var appList = xmlDoc.DocumentElement.SelectNodes("/applications/application");
                if (appList != null)
                    foreach (XmlNode applicationNode in appList)
                    {
                        var appName = applicationNode.Attributes.GetNamedItem("name").Value;
                        if (appName.ToLower() == ApplicationName.ToLower())
                        {
                            applicationNode.RemoveAll();
                            if (AllCategoryConfig != null)
                            {
                                var newPropNode = AllCategoryConfig.GetLogXmlNode(xmlDoc);
                                applicationNode.PrependChild(newPropNode);
                            }
                            XmlHandling.XmlHandler.AddAttribute(xmlDoc, (XmlElement) applicationNode, "name", ApplicationName);
                            var catNodes = xmlDoc.CreateElement("categories");
                            applicationNode.AppendChild(catNodes);
                            foreach (KeyValuePair<string, CategoryItem> categoryItem in _categoryItems)
                            {
                                if (categoryItem.Value.IsMustSaveOnFolder)
                                    continue;
                                var catNode = xmlDoc.CreateElement("category");
                                catNode.InnerText = categoryItem.Value.CatagoryName;
                                catNodes.AppendChild(catNode);
                            }
                            break;
                        }
                    }
                LogFileManager.SetFileReadOnlyAttributes(LogConfigPath);
                xmlDoc.Save(LogConfigPath);
            }
        }
     
        public void ExportCategory(string categoryName)
        {
            lock (_lockObject)
            {
                if(CategoryItems.ContainsKey(categoryName))
                {
                    SaveCategory(categoryName);
                    var exportPath = GetExportPath(categoryName);
                    if (!string.IsNullOrEmpty(exportPath))
                    {
                        var category = CategoryItems[categoryName];
                        if (File.Exists(category.LogFilePath))
                            File.Copy(category.LogFilePath, exportPath, true);
                        else if(Directory.Exists(category.RootLogDirPath))
                        {
                            var expPath = Path.Combine(exportPath, categoryName);
                            if(!Directory.Exists(expPath))
                                Directory.CreateDirectory(expPath);
                            var files = Directory.GetFiles(category.CategoryDirectoryPath);
                            foreach (string file in files)
                            {
                                var outPath = Path.Combine(expPath, Path.GetFileName(file));
                                File.Copy(file, outPath, true);
                            }
                        }
                        MessageBox.Show(string.Format("Export Category '{0}' Done.", categoryName), "Export",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);

                    }
                 
                }            
            }
        }
        
        public void ExportToTextCategory(string categoryName)
        {
            lock (_lockObject)
            {
                if(CategoryItems.ContainsKey(categoryName))
                {
                    SaveCategory(categoryName);
                    var exportPath = GetExportDestPath(false, categoryName);
                    if (!string.IsNullOrEmpty(exportPath))
                    {
                        CategoryItems[categoryName].UpdateLogs();
                        var logs = CategoryItems[categoryName].Logs;
                        var textLogs = logs.Select(k => k.Text).ToList();
                        textLogs.Reverse();
                        File.WriteAllLines(exportPath, textLogs, Encoding.UTF8);
                        MessageBox.Show(string.Format("Export Category '{0}' To Text File Done.", categoryName), "Export", MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                }
            }
        }


        public void ExportCategoryToExcel(string categoryName, NativeLogGridExporter exporter)
        {
            lock (_lockObject)
            {
                if(CategoryItems.ContainsKey(categoryName))
                {
                    SaveCategory(categoryName);
                    var exportPath = GetExportDestPath(true, categoryName, "Excel Document (*.XLS)|*.xls");
                    if (!string.IsNullOrEmpty(exportPath))
                    {
                        using (var st = new FileStream(exportPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
                            exporter.Export(st);
                        MessageBox.Show(string.Format("Export Category '{0}' To Excel File Done.", categoryName), "Export", MessageBoxButtons.OK,
                                        MessageBoxIcon.Information);
                    }
                }
            }
        }

        public void ImportCategory()
        {
            lock (_lockObject)
            {
                var importPath = GetImportSrcPath();
                if (!string.IsNullOrEmpty(importPath))
                {
                    var catName = Path.GetFileNameWithoutExtension(importPath);
                    var destFile = Path.Combine(Path.Combine(RootLogsDir, ApplicationName), Path.GetFileName(importPath));

                    if (Path.GetExtension(destFile).ToLower() != ".log")
                    {
                        MessageBox.Show("The import file isn't log file.", "Import Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (File.Exists(destFile))
                    {
                        if (DialogResult.Yes ==
                            MessageBox.Show("File with same name already exsits on logs directory. Replace it?",
                                            "Import Error", MessageBoxButtons.YesNo, MessageBoxIcon.Error))
                        {
                            LogFileManager.SetFileReadOnlyAttributes(destFile);
                            File.Delete(destFile);
                            if (CategoryItems.ContainsKey(catName))
                                CategoryItems.Remove(catName);
                        }
                        else
                            return;
                    }
                    else if (CategoryItems.ContainsKey(catName))
                    {
                         if (DialogResult.Yes == MessageBox.Show("Catagory with same name already exsits on list. Replace it?", "Import Error",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Error))
                         {
                             CategoryItems.Remove(catName);                                                 
                         }
                         else
                             return;
                    }
                    File.Copy(importPath, destFile);
                    AddCatagory(catName);
                    CategoryItems[catName].CatagoryName = catName;
                    AddForceSaveCatogories(catName);
                    SaveLoggingConfig();
                }
            }
        }

        private static string GetImportSrcPath()
        {
            try
            {
                var dialog = new OpenFileDialog();
                const string extention = "Log Document (*.LOG)|*.log";
                dialog.DereferenceLinks = true;
                dialog.FilterIndex = 0;
                dialog.RestoreDirectory = true;
                dialog.Filter = extention;
                dialog.DefaultExt = extention;
                dialog.InitialDirectory = Environment.GetEnvironmentVariable("SystemDrive") +
                                          Environment.GetEnvironmentVariable("HOMEPATH");
                if (dialog.ShowDialog() == DialogResult.OK)
                    return dialog.FileName;
                return null;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        private string GetExportPath(string categoryName)
        {
            var category = CategoryItems[categoryName];
            if (!category.IsMustSaveOnFolder)
                return GetExportDestPath(true, categoryName);
            if (category.IsMustSaveOnFolder && File.Exists(category.LogFilePath))
                return GetExportDestPath(true, categoryName);
            if (category.IsMustSaveOnFolder && Directory.Exists(category.RootLogDirPath))
            {
                var dialog = new FolderBrowserDialog();
                if(dialog.ShowDialog() == DialogResult.OK)
                {
                    return dialog.SelectedPath;
                }
            }
            return "";
        }

        private string GetExportDestPath(bool logDoc, string categoryName, string extention = "Log Document (*.LOG)|*.log")
        {
            try
            {
                var dialog = new SaveFileDialog();                
                dialog.FileName = categoryName + ".log";
                if (!logDoc)
                {
                    extention = "Text Document (*.TXT)|*.txt";
                    dialog.FileName = categoryName + ".txt";
                }
                var fileName = extention.Split('|');
                if (fileName.Length > 1)
                    dialog.FileName = categoryName + fileName[1].Replace("*", "");
                dialog.DereferenceLinks = true;
                dialog.FilterIndex = 0;
                dialog.RestoreDirectory = true;
                dialog.Filter = extention;
                dialog.DefaultExt = extention;
                dialog.InitialDirectory = Environment.GetEnvironmentVariable("SystemDrive") +
                                          Environment.GetEnvironmentVariable("HOMEPATH");                
                if (dialog.ShowDialog() == DialogResult.OK)
                    return dialog.FileName;
                return null;
            }
            catch (Exception e)
            {               
                return null;
            }
        }

        public void SetCategoryConfig(string catName, CategoryConfig categoryConfig)
        {
            if(CategoryItems.ContainsKey(catName) && categoryConfig != null)
                CategoryItems[catName].CategoryConfig = categoryConfig;
            AddForceSaveCatogories(catName);
        }

        public void DeleteCategory(string catName)
        {
            lock(_lockObject)
            {
                if(CategoryItems.ContainsKey(catName))
                {
                    CategoryItems[catName].Clear();
                    var catFile = CategoryItems[catName].LogFilePath;
                    LogFileManager.SetFileReadOnlyAttributes(catFile);                    
                    if (File.Exists(catFile))
                        File.Delete(catFile);
                    CategoryItems.Remove(catName);
                }
            }
        }

        public bool FileExists(string catName)
        {
            if(CategoryItems.ContainsKey(catName))
            {
                var path = CategoryItems[catName].LogFilePath;
                if(File.Exists(path))
                    return true;
            }
            return false;
        }
    }
}