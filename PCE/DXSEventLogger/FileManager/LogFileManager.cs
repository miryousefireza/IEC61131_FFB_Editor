using System;
using System.IO;
using System.Linq;
using System.Xml;
using DXS.EventLogger.LogManager;
using Janus.Windows.GridEX;
using XmlHandling;
using ZetaCompressionLibrary;

namespace DXS.EventLogger.FileManager
{
    internal class LogFileManager
    {
        public static void LoadCatagory(CategoryItem categoryItem)
        {
            try
            {
                if (categoryItem == null)
                    return;
                if (!categoryItem.IsMustSaveOnFolder)
                {
                    ForceLoadCategory(categoryItem);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public static bool ForceLoadCategory(CategoryItem categoryItem)
        {
            if (!File.Exists(categoryItem.LogFilePath))
            {
                SaveCategory(categoryItem);
                return true;
            }
            var xmlDoc = GetXmlDocumentWithCheckOptimization(categoryItem.LogFilePath);
            //var xmlDoc = new XmlDocument();
            //xmlDoc.Load(categoryItem.LogFilePath);
            if (xmlDoc.DocumentElement != null &&
                xmlDoc.DocumentElement.Attributes.GetNamedItem("NewLog") != null)
                LoadNewEventStructure(categoryItem, xmlDoc);
            else
                LoadOldEventStructure(categoryItem, xmlDoc);
            return false;
        }

        private static void LoadOldEventStructure(CategoryItem catgoryItem, XmlDocument xmlDoc)
        {
            if (xmlDoc.DocumentElement != null)
            {
                var entryNodes = xmlDoc.DocumentElement.SelectNodes("/category/entry");
                if (entryNodes != null)
                    foreach (XmlNode entryNode in entryNodes)
                    {
                        var logItem = LogItem.GetOldLogItem(entryNode);
                        if (logItem != null)
                            catgoryItem.NewLogs.Add(logItem);
                    }
            }
        }

        private static void LoadNewEventStructure(CategoryItem catgoryItem, XmlDocument xmlDoc)
        {
            if (xmlDoc.DocumentElement != null)
            {
                var catagoryNameAtt = xmlDoc.DocumentElement.Attributes.GetNamedItem("CatagoryName");
                var unreadLogAtt = xmlDoc.DocumentElement.Attributes.GetNamedItem("UnreadLogs");

                var catConfigNode = xmlDoc.DocumentElement.SelectSingleNode("CategoryProperties");
                catgoryItem.CategoryConfig.LoadConfigFromXmlNode(catConfigNode);

                catgoryItem.CatagoryName = (catagoryNameAtt != null ? catagoryNameAtt.Value : "");
                catgoryItem.UnreadLogs = (unreadLogAtt != null && !string.IsNullOrEmpty(unreadLogAtt.Value)
                                               ? int.Parse(unreadLogAtt.Value) : 0);
                //var logItems = xmlDoc.DocumentElement.SelectNodes("Log");
                //if (logItems != null)
                //    foreach (XmlNode node in logItems)
                //    {
                //        var logItem = LogItem.GetLogItem(node);
                //        if (logItem != null)
                //            catgoryItem.Logs.Add(logItem);
                //    }
            }
        }

        public static void SaveCategory(CategoryItem categoryItem)
        {
            categoryItem.SaveCategory();
        }

        public static void SetFileReadOnlyAttributes(string filePath)
        {
            if (File.Exists(filePath))
            {
                var attributes = File.GetAttributes(filePath);
                if ((attributes | FileAttributes.ReadOnly) == attributes)
                    File.SetAttributes(filePath, FileAttributes.Normal);
            }
        }

        private static XmlDocument GetXMLDoc(CategoryItem categoryItem)
        {
            return categoryItem.GetXMLDoc();
        }

        public static XmlDocument GetXmlDocumentWithCheckOptimization(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return null;
                try
                {
                    var xmlDocBytes = CompressionHelper.DecompressXmlDocumentAndReturnBytes(filePath);
                    var ms = new MemoryStream(xmlDocBytes);
                    var doc = new XmlDocument();
                    doc.Load(ms);
                    return doc;
                }
                catch (Exception e)
                {
                    var doc = new XmlDocument();
                    doc.Load(filePath);
                    return doc;
                }
            }
            catch(Exception exception)
            {
                return null;
            }
        }

        public static void SaveXmlDocumentWithCheckOptimization(XmlDocument xmlDocument, string filePath, bool optimizeLogFiles = true)
        {
            if (optimizeLogFiles)
                CompressionHelper.CompressXmlDocument(filePath, xmlDocument);
            else
                xmlDocument.Save(filePath);
        }

    }
}