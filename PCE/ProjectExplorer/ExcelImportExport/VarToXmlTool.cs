using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.DataTypes;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public class VarToXmlTool
    {
        private static XmlDocument doc;
        private readonly string filePath;
        private readonly string pouName;
        private Hashtable selectedVarNames;

        public Hashtable SelectedVarNames
        {
            get { return selectedVarNames; }
        }

        private const string fileName = "ExportData.xml";

        public VarToXmlTool(string pouName, string fileAdrs)
        {
            this.pouName = pouName;
            if (!fileAdrs.Contains(fileName))
                fileAdrs = fileAdrs + "//" + fileName;
            filePath = fileAdrs;
        }

        public VarToXmlTool(string pouName, Hashtable selectedVarNames, string fileAdrs)
            : this(pouName, fileAdrs)
        {
            this.selectedVarNames = selectedVarNames;
        }

        public void LoadOrCreateFile()
        {
            doc = new XmlDocument();

            if (!File.Exists(filePath))
            {
                CreateDirectories(filePath);

                doc.Load(filePath);
//                FileStream f = File.Create(filePath);
  //              f.Close();
                XmlElement pous =  doc.CreateElement("POUS");
                doc.AppendChild(pous);
                AddPouElement(doc,pous);
                doc.Save(filePath);
                return;
            }
            doc.Load(filePath);
        }

        private static void CreateDirectories(string path)
        {
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path.Substring(0, path.LastIndexOfAny(new[] {'/', '\\'}) - 1));
        }

        public XmlElement AddPouElement(XmlDocument doc, XmlElement pous)
        {
            XmlElement pouNode = doc.CreateElement("POU", "Name", pouName);
            pous.AppendChild(pouNode);
            XmlElement input = doc.CreateElement("input");
            pouNode.AppendChild(input);
            XmlElement output = doc.CreateElement("output");
            pouNode.AppendChild(output);
            XmlElement inout = doc.CreateElement("inout");
            pouNode.AppendChild(inout);
            XmlElement local = doc.CreateElement("local");
            pouNode.AppendChild(local);
            return pouNode;
        }

        public XmlElement Input
        {
            get
            {
                return PouElement.GetElementsByTagName("input") [0] as XmlElement; 
                
            }
        }

        public XmlElement Output
        {
            get
            {
                return PouElement.GetElementsByTagName("output")[0] as XmlElement; 

            }
        }

        public XmlElement Inout
        {
            get
            {
                return PouElement.GetElementsByTagName("inout")[0] as XmlElement;
            }
        }

        public XmlElement Local
        {
            get
            {
                return PouElement.GetElementsByTagName("local")[0] as XmlElement;
            }
        }

        public XmlElement PouElement
        {
            get
            {
                XmlElement pous = doc.GetElementsByTagName( "POUS")[0] as XmlElement;
                XmlElement pou = pous.GetElementsByTagName( "Name", pouName)[0] as XmlElement??
                                 AddPouElement(doc,pous);
                return pou;
            }
        }

        public void Close()
        {
            doc.Save(filePath);
        }

        public void WriteExportVars()
        {
            LoadOrCreateFile();
            XmlElement pou = PouElement;
            WriteVars((List<string>)selectedVarNames["input"], pou.GetElementsByTagName("input")[0] as XmlElement);
            WriteVars((List<string>)selectedVarNames["output"], pou.GetElementsByTagName("output")[0] as XmlElement);
            WriteVars((List<string>) selectedVarNames["inout"], pou.GetElementsByTagName("inout")[0] as XmlElement);
            WriteVars((List<string>) selectedVarNames["local"], pou.GetElementsByTagName("local")[0] as XmlElement);
            Close();
        }

        private static void WriteVars(ICollection<string> selVarNames, XmlElement element)
        {
            for (int i = element.ChildNodes.Count - 1; i >= 0; i--)
            {
                try
                {
                    var var = (XmlElement)element.ChildNodes[i];
                    //                string varName = XMLReader.GetValueByTagName(var, "varName");
                    var varName = "";
                    if (var.Name == "varName")
                        varName = var.InnerText;
                    else
                        varName = var.GetElementsByTagName("varName")[0].ChildNodes[0].Value;
                    if (!string.IsNullOrEmpty(varName))
                    {
                        if (!selVarNames.Contains(varName))
                            element.RemoveChild(var);
                        else
                            selVarNames.Remove(varName);
                    }
                }
                catch (Exception ex)
                {
                    MainManager.WriteError(ex);
                }
            }
            foreach (string newVar in selVarNames)
            {
                AddProperty(doc, element, "varName", newVar);
            }
        }

        private static XmlElement AddProperty(XmlDocument doc, XmlElement parentNode, string propName, string propValue)
        {
            XmlElement tag = doc.CreateElement(propName);
            XmlText text = doc.CreateTextNode(propValue);
            tag.AppendChild(text);
            parentNode.AppendChild(tag);

            return parentNode;
        }

        private void ResetSelectedVarNames()
        {
            if (selectedVarNames == null)
                selectedVarNames = new Hashtable();
            selectedVarNames.Clear();

            if (!selectedVarNames.ContainsKey("input"))
                selectedVarNames.Add("input", new List<string>());
            if (!selectedVarNames.ContainsKey("output"))
                selectedVarNames.Add("output", new List<string>());
            if (!selectedVarNames.ContainsKey("inout"))
                selectedVarNames.Add("inout", new List<string>());
            if (!selectedVarNames.ContainsKey("local"))
                selectedVarNames.Add("local", new List<string>());
        }

        public void ReloadChecks(TreeNode node)
        {
            LoadOrCreateFile();
            ResetSelectedVarNames();
            node.Checked = false;
            LoadVarCategory(node, Input.ChildNodes);
            LoadVarCategory(node, Output.ChildNodes);
            LoadVarCategory(node, Inout.ChildNodes);
            LoadVarCategory(node, Local.ChildNodes);
        }

        public Hashtable LoadVarNames()
        {
            LoadOrCreateFile();
            ResetSelectedVarNames();
            LoadVarNames(Input.ChildNodes);
            LoadVarNames(Output.ChildNodes);
            LoadVarNames(Inout.ChildNodes);
            LoadVarNames(Local.ChildNodes);
            return selectedVarNames;
        }

        private void LoadVarNames(XmlNodeList children)
        {
            foreach (XmlElement var in children)
            {
                string path = var.InnerXml;
                string[] splittedPath = path.Split(new[] {'.'}, StringSplitOptions.RemoveEmptyEntries);
                if (splittedPath.Length > 1)
                    ((List<string>) selectedVarNames[splittedPath[0]]).Add(path);
            }
        }

        private void LoadVarCategory(TreeNode node, XmlNodeList children)
        {
            foreach (XmlElement var in children)
            {
                string path = var.InnerXml;
                string[] splittedPath = path.Split(new[] {'.'}, StringSplitOptions.RemoveEmptyEntries);
                TreeNode found = FindTreeNodeByTag(node, path);
                if (found != null)
                    found.Checked = true;

                if (splittedPath.Length > 1)
                    ((List<string>) selectedVarNames[splittedPath[0]]).Add(path);
            }
        }

        private static TreeNode FindTreeNodeByTag(TreeNode root, string tag)
        {
            if (root.Tag != null && root.Tag.Equals(tag))
                return root;

            foreach (TreeNode child in root.Nodes)
            {
                TreeNode found = FindTreeNodeByTag(child, tag);
                if (found != null)
                    return found;
            }
            return null;
        }
    }

    public class SelectedExportParameter
    {
        public string PouName { get; set; }
        public string ParameterType { get; set; }
        public string VariableName { get; set; }
        public string FieldName { get; set; }

        public string Key
        {
            get { return (ParameterType + "." + VariableName + "." + FieldName).Trim('.').ToLower(); }
        }
    }

    public class ExportDataParameters
    {
        private readonly Dictionary<string, List<SelectedExportParameter>> _selectedVarNames = new Dictionary<string, List<SelectedExportParameter>>();
        public Dictionary<string, List<SelectedExportParameter>> SelectedVarNames { get { return _selectedVarNames; } }

        public void LoadData()
        {
            //return;
            try
            {
                string filePath = Path.Combine(Configs.ResourcesPath, "ExportData.xml");
                SelectedVarNames.Clear();
                var doc = new XmlDocument();
                if(!File.Exists(filePath))
                {
                    var errText = "File not found: " + filePath + ".\tPlease select your parameter for create this file.";
                    MainManager.WriteError(errText);
                    return;
                }
                doc.Load(filePath);
                //var pous = doc.SelectNodes("/POUS/POU");
                var pous = doc.DocumentElement.ChildNodes;
                foreach (XmlNode xmlPou in pous)
                {
                    var pouAtt = xmlPou.Attributes.GetNamedItem("Name");
                    if(pouAtt == null)
                        pouAtt = xmlPou.Attributes.GetNamedItem("xmlns:POU");
                    var pouName = pouAtt.Value;
                    if(!SelectedVarNames.ContainsKey(pouName))
                        SelectedVarNames.Add(pouName, new List<SelectedExportParameter>());
                    foreach (XmlNode variableNodes in xmlPou.ChildNodes)
                    {
                        var list = GetSelectedExportData(variableNodes, pouName);
                        SelectedVarNames[pouName].AddRange(list);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        private List<SelectedExportParameter> GetSelectedExportData(XmlNode xmlNode, string pouName)
        {
            var res = new List<SelectedExportParameter>();
            if(xmlNode == null)
                return res;
            foreach (XmlNode variableNode in xmlNode.ChildNodes)
            {
                var parts = variableNode.InnerText.Split('.');
                var exportParameter = new SelectedExportParameter();
                exportParameter.PouName = pouName;
                if (parts.Length > 0)
                    exportParameter.ParameterType = parts[0];
                if (parts.Length > 1)
                    exportParameter.VariableName = parts[1];
                if (parts.Length > 2)
                    exportParameter.FieldName = parts[2];
                res.Add(exportParameter);
            }

            return res;
        }

    }   
}
