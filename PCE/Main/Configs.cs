using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using Microsoft.Win32;

namespace DXS.PCE.Main
{
    public enum BrandNameEnum
    {
        Farineh,
        APAT
    }
    internal static class Configs
    {
        static Configs()
        {
           
            string res = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                       "Resources");

            ResourcesPath = res;
            if (!Directory.Exists(res))
            {
                DialogManager.ShowError("Resources path \"" + res +
                                                     "\" was not found, Please ensure that application installes properly and try again");
                Application.Exit();
            }
        }
        private const string VersionTag = "AppVersion";
        public static string ResourcesPath;

        public const string TYPES_FILE_NAME = "Types.xml";

        
        public static string ImagesFolderPath
        {
            get { return Path.Combine(ConfigurationPath, "images"); }
        }
        
        public static string IconsFolderPath
        {
            get
            {
                var res = Path.Combine(ConfigurationPath, @"Picture\Icons");
                return res;
            }
        }
 
        public static string ConfigurationPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                      "Resources",
                      "Configuration");
            }
        }
       

        //Global Flexible FB Library\HomeController
      

        public static string CompanyName
        {
            get
            {
                return "FFB Editor";
            }
        }
        public static string formCaption
        {
            get
            {
                return CompanyName;
            }
        }
        //Defining Farineh/APAT boolean variable

        private static BrandNameEnum brandNameEnum = BrandNameEnum.Farineh;
        public static BrandNameEnum BrandNameEnum
        {
            get { return brandNameEnum; }
            set
            {
                brandNameEnum = value;
                if (MainManager.Instance != null)
                    MainManager.Instance.UpdateFormCaption();
            }
        }

        public static bool IsFarineh { get { return BrandNameEnum == BrandNameEnum.Farineh; }}
        //Adding property for Help Path:
        public static string HelpPath
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                       "Resources",
                       "Configuration",
                       "Help", "Farineh.chm");
            }
        }

        public static string CompressionPath
        {
            get
            {
                return Path.Combine(ConfigurationPath, "Compression");
            }
        }
       
        public static string GlobalLibraryPath
        {
            get {

                return Path.Combine(ResourcesPath ,"Global Flexible FB Library"); }
        }

       
        public static string CommandManagementPath
        {
            get { return Path.Combine(ConfigurationPath, "CommandManagement"); }
        }

        public static string LoggingPath
        {
            get { return Path.Combine(ConfigurationPath ,"Logging"); }
        }

        public static string DeploymentPath
        {
            get { return Path.Combine(ConfigurationPath ,"Deployment"); }
        }

        public static string TemplatesPath
        {
            get { return Path.Combine(ConfigurationPath ,"Templates"); }
        }

        public static string ExportBlockInfoPath
        {
            get { return Path.Combine(ResourcesPath, "ExportBlockInfo"); }
        }

       
        public static string FfbLibraryPath
        {
            get { return Path.Combine(Path.Combine(MainManager.CurrentProject.PCEPath , "Library"),"Flexible Function Blocks"); }
        }

        public static string TempFfbLibraryPath
        {
            get
            {
                return Path.Combine(Path.Combine(MainManager.CurrentProject.PCEPath, "Dummy"), "Library\\Flexible Function Blocks");
            }
        }

        public static string LibraryPath
        {
            get { return Path.Combine(MainManager.CurrentProject.PCEPath , "Library"); }
        }
        
        public static string CurrentProjectPCEPath
        {
            get
            {
                return Path.Combine(MainManager.CurrentProject.PCEPath, "");
            }
        }

       
        public static string pouFileExtension = ".pou";
        public static string projectFileExtension = ".prj";
        public static void getSimulationInterval()
        {
            const string subkey = "SOFTWARE\\Farineh\\ProgrammingTools\\Parameters";
            RegistryKey MyReg = Registry.CurrentUser.OpenSubKey(subkey);
            if (MyReg == null || MyReg.GetValue("SimulationInterval", "-1").ToString() == "-1")
            {
                MyReg = Registry.CurrentUser.CreateSubKey(subkey);
                if (MyReg != null)
                    MyReg.SetValue("SimulationInterval", "1000");
            }
            if (MyReg != null)
                SimulationInterval = Int32.Parse((string)MyReg.GetValue("SimulationInterval", "1000"));
        }
        private static int simulationInterval = 1000;

        public static int SimulationInterval
        {
            get { return simulationInterval; }
            set { simulationInterval = value; }
        }

        private static string AppStateFilePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "farineAppConfig.xml"); }
        }

        public static void ValidatePersistedStateVersion(string curVersion)
        {
            // Read the AppVersion entry without the Syncfusion AppStateSerializer.
            string path = AppStateFilePath;
            if (!File.Exists(path))
                return;

            var document = new XmlDocument();
            document.Load(path);

            XmlNode versionNode = document.SelectSingleNode("//*[local-name()='" + VersionTag + "']");
            if (versionNode == null)
                return;

            string storedVersion = versionNode.InnerText;
            if (!string.Equals(storedVersion, curVersion, StringComparison.OrdinalIgnoreCase))
            {
                // Preserve the legacy FlushSerializer behavior: discard the persisted state on version mismatch.
                File.Delete(path);
            }
        }

        public static void StoreVersionInfo(string curVersion)
        {
            string path = AppStateFilePath;
            var document = new XmlDocument();

            if (File.Exists(path))
                document.Load(path);

            XmlElement root = document.DocumentElement;
            if (root == null)
            {
                root = document.CreateElement("AppState");
                document.AppendChild(root);
            }

            XmlElement versionNode = document.SelectSingleNode("//*[local-name()='" + VersionTag + "']") as XmlElement;
            if (versionNode == null)
            {
                versionNode = document.CreateElement(VersionTag);
                root.AppendChild(versionNode);
            }

            versionNode.InnerText = curVersion ?? string.Empty;
            document.Save(path);
        }

        public static string PCEApplicationPath
        {
            get { return Path.GetDirectoryName(Application.ExecutablePath); }
        }
        public static string PCEVersionInfo
        {
            get { return Path.Combine(PCEApplicationPath,"PCEVersionInfo.txt"); }
        }
        public static string ResourcesVersionInfo
        {
            get { return Path.Combine(ConfigurationPath, "ResourcesVersionInfo.txt"); }
        }

       
        public static string GetStr(List<string> strings)
        {
            var res = "";
            foreach (string s in strings)
            {
                res += (!String.IsNullOrEmpty(s) ? ", " : "") + s;
            }
            return res;
        }

        [Browsable(false)]
        public static bool IsEvaluationVersion
        { get{ return false;} }

        [Browsable(false)] public const int EvaluationMaxNumberOfFlexiblePous = 10;

        [Browsable(false)] public const int EvaluationMaxNumberCSBlocks = 100;

        [Browsable(false)] public const int EvaluationMaxNumberOfTotalFlexibleParameters = 100;


       
    }
}
