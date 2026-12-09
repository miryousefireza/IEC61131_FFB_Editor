using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.Builder.CodeGenerator;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.Project
{
    public enum ProjectCompressionState
    {
        UnCompressed,
        Compressed
    }

    public abstract class Project : IProject
    {
        //private NewMainPage mainPage;

        #region [ Variables ]

        private string fileName = "";
        private string fullPath = "";

        private string name = "";
        public Types types;
        private float defaultPinSpacing = 3;

        private Color defUndeployedColor1 = Color.FromArgb(0xA8, 0xB8, 0xDA);
        private Color defDeployedColor1 = Color.MistyRose;
        private Color defUndeployedColor2 = Color.White;
        private Color defDeployedColor2 = Color.White;
        private ProjectVersion _projectVersion = new ProjectVersion();
      

        public float DefaultPinSpacing
        {
            get
            {
                return defaultPinSpacing;
            }
            set
            {
                if (value > 1 && value < 10)
                    defaultPinSpacing = value;
            }
        }

        public int LinkCount
        {
            get
            {
                var res = 0;                
                return res;
            }
        }

        public string PCEPath
        {
            get { return FullPath; }
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

      
        public string FileName
        {
            get { return fileName; }
            set { fileName = value; }
        }

       
        public string FullPath
        {
            get { return fullPath; }
            set
            {
                fullPath = value;
            }
        }

        public string ExternalFfbPath
        {
            get
            {
                string externalPath = Path.Combine(fullPath, "External");
                return Directory.Exists(externalPath) ? externalPath : Directory.CreateDirectory(externalPath).FullName;

            }
        }

        public string OutputPath
        {
            get
            {
                if (fullPath != "" && fullPath.Substring(fullPath.Length - 1, 1) != @"\")
                    return fullPath + @"\output\";
                return fullPath + @"output\";
            }
        }

        public string OutputPathCS
        {
            get { return OutputPath + @"cs"; }
        }

        public string OutputPathCPP
        {
            get { return OutputPath + @"cpp"; }
        }

        public string OutputPathCommon
        {
            get { return OutputPathCPP + @"\Common"; }
        }

        
        public event TNotifyEvent OnChange;

        #endregion

       

        public static bool UseCache
        {
            get { return useCache; }
            set { useCache = value; }
        }

        public Color DefUndeployedColor1
        {
            get { return defUndeployedColor1; }
            set { defUndeployedColor1 = value; }
        }

        public Color DefDeployedColor1
        {
            get { return defDeployedColor1; }
            set { defDeployedColor1 = value; }
        }

        private bool showExecutionOrder;
        public bool ShowExecutionOrder
        {
            get
            {
                return showExecutionOrder;
            }
            set
            {
                    showExecutionOrder = value;

            }
        }
        public Color DefUndeployedColor2
        {
            get
            {
                return Color.White;
                //return defUndeployedColor2;
            }
            set { defUndeployedColor2 = value; }
        }

        public Color DefDeployedColor2
        {
            get { return defDeployedColor2; }
            set { defDeployedColor2 = value; }
        }

        public ProjectVersion ProjectVersion
        {
            get { return _projectVersion; }
            set { _projectVersion = value; }
        }

        [Browsable(false)]
        public int TotalCSFunctionBlockCount
        {
            get
            {
                var res = 0;
               
                return res;
            }
        }

        [Browsable(false)]
        public int TotalFlexibleParameterCount
        {
            get
            {
                var res = 0;
                foreach (PouBase pouBase in BlockDepository.Instance.UserDefinedPous)
                {
                    res += pouBase.VariableManager.Count;
                }
                return res;
            }
        }
        [Browsable(false)]
        public bool ExceedsEvaluationLimits
        {
            get
            {
                return Configs.IsEvaluationVersion && (TotalCSFunctionBlockCount >= Configs.EvaluationMaxNumberCSBlocks ||
                       TotalFlexibleParameterCount >= Configs.EvaluationMaxNumberOfTotalFlexibleParameters ||
                       BlockDepository.Instance.UserDefinedPous.Count >= Configs.EvaluationMaxNumberOfFlexiblePous);
            }
        }


        public virtual void Close()
        {
            try
            {
                
                MainManager.AutoCorrectOutCast = RepeatConfirmationType.No;
                InstanceVariablesId instanceVariablesId = InstanceVariablesId.Instance;
                if (instanceVariablesId != null)
                    instanceVariablesId.close();
                DesktopManager.Instance.CloseAll();
                UndoRedoCommandManager.Instance.ClearLists();
                //mainPage.ClearOutputPanel();
                MainManager.Instance.ClearCurFocusedUndoable();
                FunctionBlockDepository.Instance.CleanUpFarinehFFBs();
                FunctionBlockDepository.Instance.ClearOnClose();
               
                if (BlockDepository.Instance != null)
                    BlockDepository.Instance.ClearOnClose();
                if (FunctionDepository.Instance != null)
                    FunctionDepository.Instance.ClearOnClose();
                //            MainManager.ErrorManager.Clear();
                MainManager.ErrorManager.RemoveAll(MainManager.ErrorManager);
                MainManager.variableBrowser1.ClearOnClose();
                if (MainManager.ExpressionParser != null)
                    MainManager.ExpressionParser.ClearOnClose();
                if (MainManager.Instance.ILParser != null)
                    MainManager.Instance.ILParser.ClearOnClose();
                if (MainManager.Instance.STParser != null)
                    MainManager.Instance.STParser.ClearOnClose();
                if (MainManager.LightSTParser != null)
                    MainManager.LightSTParser.ClearOnClose();

             
                
                fileName = "";
                fullPath = "";
                name = "";
                CodeGenerator.ClearBuildData();
                //try
                //{
                //    ChangeRegistry.Instance.UnregisterAll();
                //}
                //catch (Exception e)
                //{
                //    MainManager.WriteError("Project.Close():ChangeRegistry.Instance.UnregisterAll()",e);
                //}
                foreach (var farinehInstance in MainManager.FarinehInstances)
                {
                    farinehInstance.ClearOnClose();
                    farinehInstance.SetInstanceToNull();
                }
                MainManager.FarinehInstances.Clear();
               
                XmlTreeView.Instance.ClearOnCloseProject();
                

                DXS.PCE.Main.Toolbox.MainToolBoxManager.Instance.ClearOnClose();
                MainManager.CollectGC();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void LoadProject(string file, XmlDocument doc)
        {
            var root = doc.FirstChild;
            if (root.Attributes.GetNamedItem("defaultPinSpacing") != null)
            {
                DefaultPinSpacing = float.Parse(root.Attributes.GetNamedItem("defaultPinSpacing").Value);
            }
            if (root.Attributes.GetNamedItem("defUndeployedColor1") != null)
            {
                DefUndeployedColor1 = Color.FromArgb(int.Parse(root.Attributes.GetNamedItem("defUndeployedColor1").Value));
            }
            if (root.Attributes.GetNamedItem("defUndeployedColor2") != null)
            {
                DefUndeployedColor2 = Color.FromArgb(int.Parse(root.Attributes.GetNamedItem("defUndeployedColor2").Value));
            }
            if (root.Attributes.GetNamedItem("defDeployedColor1") != null)
            {
                DefDeployedColor1 = Color.FromArgb(int.Parse(root.Attributes.GetNamedItem("defDeployedColor1").Value));
            }
            if (root.Attributes.GetNamedItem("defDeployedColor2") != null)
            {
                DefDeployedColor2 = Color.FromArgb(int.Parse(root.Attributes.GetNamedItem("defDeployedColor2").Value));
            }
            //if (root.Attributes.GetNamedItem("ProjectType") != null)
            //{
            //    ProjectType = (ProjectType)System.Enum.Parse(typeof(ProjectType), root.Attributes.GetNamedItem("ProjectType").Value));
            //}

            foreach (XmlElement chld in root.ChildNodes)
            {
                if (chld.Name == "GlobalVariableManager")
                {
                    BlockDepository.Instance.GlobalVariableManager = new GlobalVariableManager();
                    BlockDepository.Instance.GlobalVariableManager.LoadFrom(chld);
                    //Global variable manager differs from other variable Managers, so it shoud save its version itself
                    try
                    {
                        XmlNode attr = chld.Attributes.GetNamedItem("Version");
                        if (attr != null)
                            BlockDepository.Instance.GlobalVariableManager.Version = new PartialVersion(attr.Value);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                if (chld.Name == "PCEProjectVersion")
                {
                    ProjectVersion = new ProjectVersion(chld);
                }
            }
            if (file == null) throw new ArgumentNullException("file");
            try
            {
                FullPath = Path.GetDirectoryName(file) + @"\";
                FileName = file;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

     

        public void SaveProject(string file)
        {
            try
            {
                var doc = new XmlDocument();
                doc.RemoveAll();
                bool res = true;
               
                var root = doc.CreateElement("project");
                XmlHandler.AddAttribute(doc, root, "defaultPinSpacing", DefaultPinSpacing.ToString());
                XmlHandler.AddAttribute(doc, root, "defUndeployedColor1", DefUndeployedColor1.ToArgb().ToString());
                XmlHandler.AddAttribute(doc, root, "defUndeployedColor2", DefUndeployedColor2.ToArgb().ToString());
                XmlHandler.AddAttribute(doc, root, "defDeployedColor1", DefDeployedColor1.ToArgb().ToString());
                XmlHandler.AddAttribute(doc, root, "defDeployedColor2", DefDeployedColor2.ToArgb().ToString());
                XmlHandler.AddAttribute(doc, root, "ProjectType", MainManager.CurrentProject.ProjectType.ToString());


                //saving interface (VariableManager) to pou
                XmlElement gvNode = doc.CreateElement("GlobalVariableManager");
                BlockDepository.Instance.GlobalVariableManager.StoreTo(doc, gvNode);
                XmlAttribute newAttribute = doc.CreateAttribute("Version");
                newAttribute.Value = BlockDepository.Instance.GlobalVariableManager.Version.ToString();
                gvNode.Attributes.Append(newAttribute);
                root.AppendChild(gvNode);
                doc.AppendChild(root);
                var versionNode = ProjectVersion.GetXmlNode(doc);
                root.AppendChild(versionNode);

                try
                {
                    if (File.Exists(file))
                    {
                        File.Delete(file);
                    }
                    doc.Save(file);
                }
                catch (Exception e)
                {
                    DialogManager.ShowError("Error in Saving document: " + e.Message, "Error in saving project");
                }
                FileName = file;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void OnChangeProject(object Sender)
        {
            if (OnChange != null)
                OnChange(this);
        }

        public event OccurError OccurError;

        public void Pou_AfterOccursError(OccurErrorArgs args)
        {
            if (OccurError != null)
            {
                OccurError(args);
            }
        }

        public virtual void InitializeNewProject()
        {
            
                       
            if (!Directory.Exists(PCEPath))
                Directory.CreateDirectory(PCEPath);

            try
            {

                var destFilePath = PCEPath + name + ".tree";
                if (File.Exists(destFilePath))
                {
                    File.SetAttributes(destFilePath, FileAttributes.Normal);
                    File.Delete(destFilePath);
                }
                string SourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "NEWLoad",
                        "NewProject.tree");

                File.Copy(SourcePath, destFilePath);
            }
            catch (Exception e)
            {
                MainManager.WriteError("Enter Copy folder for  Project ", e.Message);
            }
            try
            {
                string dtdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                          "Resources",
                          "ProjectExplorer",
                          "tree-nodes.dtd");

                File.Copy(dtdPath, PCEPath + "tree-nodes.dtd");
            }
            catch
            {
            }
        }

        public static string GetNewProjectName(string pParentDirectory, ProjectType projectTypeEnum)
        {
            string projectName = "New" + projectTypeEnum.ToString();
            var NewProjectName = projectName;
            int projNo = 0;
            var NewProjectFullPath = Path.Combine(pParentDirectory, projectName);
            while (Directory.Exists(NewProjectFullPath))
            {
                NewProjectName = projectName + projNo;
                projNo++;
                NewProjectFullPath = Path.Combine(pParentDirectory, NewProjectName);
            }
            return NewProjectName;
        }
        private static bool useCache = false;
        #region < Constractor >

        /// <summary>
        /// Initializes a new instance of the ProjectPage class.
        /// </summary>
        protected Project()
        {
            MainManager.Instance.RefreshViews();
            types = new Types();
            ProgrammingToolsElement.resetMaxGlobalId();
        }

       
        #endregion

        public ProjectExplorer.XmlTreeNodeType.Project ProjectNode
        {
            get
            {
                return ProjectExplorer.XmlTreeNodeType.Project.Instance;
            }
        }


        public void LoadUnloadedPous()
        {
            var ffbRoot = FindFfbRoot();
            if (ffbRoot != null)
            { 
            while (true)
            {
                var UnloadedPous = new List<PouFarinehType>();
                foreach (PouFarinehType pouFarinehType in ffbRoot.UnloadedPous)
                {
                    UnloadedPous.Add(pouFarinehType);
                }

                if (UnloadedPous.Count == 0)
                    break;
                foreach (PouFarinehType pouFarinehType in UnloadedPous)
                {
                    if (pouFarinehType.DependentUnloadedPous.Count == 0)//if its dependencies are loaded
                    {
                        pouFarinehType.LoadPouEnabled = true;
                        pouFarinehType.LoadPou(false);
                    }
                }
            }
             }
            while (true)
            {
                var UnloadedControlStrategies = new List<PouFarinehType>();
                if (UnloadedControlStrategies.Count == 0)
                    break;
                foreach (PouFarinehType cs in UnloadedControlStrategies)
                {
                    if (cs.DependentUnloadedPous.Count == 0)//if its dependencies are loaded
                    {
                        cs.LoadPouEnabled = true;
                        cs.LoadPou();
                    }
                }
            }
        }


        private FfbRoot FindFfbRoot()
        {
            
            if (ProjectNode != null)
            {
                return ProjectNode.FfbRoot;
            }
            var ffbRootNode = XmlTreeView.Instance.FindNodeByType("ffb-root");
            if (ffbRootNode != null && ffbRootNode.Tag is FfbRoot)
                return (FfbRoot)ffbRootNode.Tag;

            var ffbRootNodeCaption = XmlTreeView.Instance.GetChildInWholeTree("Flexible Function Blocks", null);
            if (ffbRootNodeCaption != null && ffbRootNodeCaption.Tag is FfbRoot)
                return (FfbRoot)ffbRootNodeCaption.Tag;

            return null;
        }

 

        public virtual void DoAfterAddNewProject(string filePath)
        {

        }         


        public abstract ProjectType ProjectType
        {
            get;
        }

      
    }

    public class ProjectVersion
    {
        private readonly Dictionary<Guid, KeyValuePair<string, FullVersion>> _deviceVersions = new Dictionary<Guid, KeyValuePair<string, FullVersion>>();
        private readonly Dictionary<Guid, KeyValuePair<string, FullVersion>> _scheduleVersions = new Dictionary<Guid, KeyValuePair<string, FullVersion>>();

        public string ProjectName { get; private set; }
        public SaveProjectVersion SaveProjectVersion { get; set; }
        public FullVersion ControlStrategiesVersion { get; set; }
        public FullVersion FlexibesVersion { get; set; }
        public Dictionary<Guid, KeyValuePair<string, FullVersion>> DeviceVersions { get { return _deviceVersions; } }
        public Dictionary<Guid, KeyValuePair<string, FullVersion>> ScheduleVersions { get { return _scheduleVersions; } }

        public string PceApplicationLastBuildVersion { get; private set; }
        public string PceResourcesLastBuildVersion { get; private set; }

        public ProjectVersion()
        {
            ControlStrategiesVersion = new FullVersion();
            FlexibesVersion = new FullVersion();
          
        }

        public ProjectVersion(XmlNode xmlNode)
        {
            ControlStrategiesVersion = new FullVersion();
            FlexibesVersion = new FullVersion();
            LoadProjectVersion(xmlNode);
            UpdatePceApplicationResourcesLastBuildVersion();
        }     

        public void UpdatePceApplicationResourcesLastBuildVersion()
        {
            UpdatePceApplicationLastBuildVersion();
            UpdatePceResourcesLastBuildVersion();
        }

        public void UpdatePceApplicationLastBuildVersion()
        {
            if (File.Exists(Configs.PCEVersionInfo))
                PceApplicationLastBuildVersion = File.ReadAllText(Configs.PCEVersionInfo).Trim();
        }

        public void UpdatePceResourcesLastBuildVersion()
        {
            if (File.Exists(Configs.ResourcesVersionInfo))
                PceResourcesLastBuildVersion = File.ReadAllText(Configs.ResourcesVersionInfo).Trim();            
        }

        public void UpdateControlStrategyVersion(bool graphicalVerionChange, bool logicalVersionChange, bool variableVersinChange)
        {
            if (graphicalVerionChange)
                ControlStrategiesVersion.Graphical.Update();
            if (logicalVersionChange)
                ControlStrategiesVersion.Logical.Update();
            if (variableVersinChange)
                ControlStrategiesVersion.VariableRelated.Update();
        }

        public void UpdateFlexibeVersion(bool graphicalVerionChange, bool logicalVersionChange, bool variableVersinChange)
        {
            if(graphicalVerionChange)
                FlexibesVersion.Graphical.Update();
            if(logicalVersionChange)
                FlexibesVersion.Logical.Update();
            if(variableVersinChange)
                FlexibesVersion.VariableRelated.Update();
        }

        public void LoadProjectVersion(XmlNode xmlNode)
        {
            try
            {
                DeviceVersions.Clear();
                ScheduleVersions.Clear();
                var projectNameAtt = xmlNode.Attributes.GetNamedItem("ProjectName");
                var saveProjectAtt = xmlNode.Attributes.GetNamedItem("SaveProjectVersion");
                var csAtt = xmlNode.Attributes.GetNamedItem("ControlStrategies");
                var flexibeAtt = xmlNode.Attributes.GetNamedItem("Flexibes");
                var resourceAtt = xmlNode.Attributes.GetNamedItem("PceResourcesLastBuildVersion");
                var appAtt = xmlNode.Attributes.GetNamedItem("PceApplicationLastBuildVersion");

                if(resourceAtt != null)
                    PceResourcesLastBuildVersion = resourceAtt.Value;
                if (appAtt != null)
                    PceApplicationLastBuildVersion = appAtt.Value;


                if(projectNameAtt != null)
                    ProjectName = projectNameAtt.Value;
                if (saveProjectAtt != null)
                    SaveProjectVersion =
                        (SaveProjectVersion) (System.Enum.Parse(typeof (SaveProjectVersion), saveProjectAtt.Value));
                else
                    SaveProjectVersion = SaveProjectVersion.PCE;
                if (csAtt != null)
                    ControlStrategiesVersion = new FullVersion(csAtt.Value);
                if (flexibeAtt != null)
                    FlexibesVersion = new FullVersion(flexibeAtt.Value);

                var deviceNode = xmlNode.SelectSingleNode("DeviceVersions");
                var scheduleNode = xmlNode.SelectSingleNode("ScheduleVersions");
                if(deviceNode != null)
                {
                    foreach (XmlNode devNode in deviceNode.ChildNodes)
                    {
                        var guid = new Guid(devNode.Attributes.GetNamedItem("Guid").Value);
                        var devName = devNode.Attributes.GetNamedItem("DeviceTag").Value;
                        var devVersion = new FullVersion(devNode.Attributes.GetNamedItem("DeviceVersion").Value);
                        if(!DeviceVersions.ContainsKey(guid))
                            DeviceVersions.Add(guid, new KeyValuePair<string, FullVersion>(devName, devVersion));
                    }
                }
                if (scheduleNode != null)
                {
                    foreach (XmlNode devNode in scheduleNode.ChildNodes)
                    {
                        var guid = new Guid(devNode.Attributes.GetNamedItem("Guid").Value);
                        var scheduleName = devNode.Attributes.GetNamedItem("ScheduleTag").Value;
                        var scheduleVersion = new FullVersion(devNode.Attributes.GetNamedItem("ScheduleVersion").Value);
                        if (!ScheduleVersions.ContainsKey(guid))
                            ScheduleVersions.Add(guid, new KeyValuePair<string, FullVersion>(scheduleName, scheduleVersion));
                    }
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError("Error on LoadProjectVersion:", e);
            }
        }

               
        public XmlNode GetXmlNode(XmlDocument xmlDocument)
        {
            var versionNode = xmlDocument.CreateElement("PCEProjectVersion");
            XmlHandler.AddAttribute(xmlDocument, versionNode, "ProjectName", MainManager.CurrentProject.Name);
            XmlHandler.AddAttribute(xmlDocument, versionNode, "ControlStrategies", ControlStrategiesVersion.ToString());
            XmlHandler.AddAttribute(xmlDocument, versionNode, "Flexibes", FlexibesVersion.ToString());
            XmlHandler.AddAttribute(xmlDocument, versionNode, "SaveProjectVersion", SaveProjectVersion.ToString());
            XmlHandler.AddAttribute(xmlDocument, versionNode, "PceApplicationLastBuildVersion", PceApplicationLastBuildVersion);
            XmlHandler.AddAttribute(xmlDocument, versionNode, "PceResourcesLastBuildVersion", PceResourcesLastBuildVersion);
            var deviceVersions = xmlDocument.CreateElement("DeviceVersions");
            if (HseNetwork.Instance!=null)
            foreach (var device in HseNetwork.Instance.Devices)
            {
                var deviceNode = xmlDocument.CreateElement("DeviceVersion");
                XmlHandler.AddAttribute(xmlDocument, deviceNode, "Guid", device.Guid.ToString());
                XmlHandler.AddAttribute(xmlDocument, deviceNode, "DeviceTag", device.DeviceTag);
                XmlHandler.AddAttribute(xmlDocument, deviceNode, "DeviceVersion", device.DeviceVersion.ToString());
                deviceVersions.AppendChild(deviceNode);
            }
            
            versionNode.AppendChild(deviceVersions);
            return versionNode;
        }

        public string GetVersionInformation()
        {
            var res = "Project Name: " + ProjectName + Environment.NewLine;
            res += "ControlStrategy Version: " + ControlStrategiesVersion + Environment.NewLine;
            res += "Flexibe Version: " + FlexibesVersion + Environment.NewLine;
            res += "PCE Application Last Build Version: " + PceApplicationLastBuildVersion + Environment.NewLine;
            res += "PCE Resources Last Build Version: " + PceResourcesLastBuildVersion + Environment.NewLine;
            foreach (var deviceVersion in DeviceVersions.Values)
            {
                res +="Device '"+ deviceVersion.Key + "' Version: " + deviceVersion.Value + Environment.NewLine;
            }
            return res.Trim();
        }

        public override string ToString()
        {
            var res = "";
            res += "ControlStrategy: " + ControlStrategiesVersion + Environment.NewLine;
            res += "Flexibe: " + FlexibesVersion + Environment.NewLine;
            res += "PCE Application Last Build Version: " + PceApplicationLastBuildVersion + Environment.NewLine;
            res += "PCE Resources Last Build Version: " + PceResourcesLastBuildVersion + Environment.NewLine;
         
            //res += "HseNetwork: " + HseNetwork + Environment.NewLine;
            //res += "Schedule: " + Schedule;
            return res.Trim();
        }

    }  

    public  enum SaveProjectVersion
    {
        PCE, HIST
    }
}
