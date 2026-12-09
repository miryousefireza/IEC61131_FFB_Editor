using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Preferences;
using DXS.PCE.Project;
using ZetaCompressionLibrary;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.Compression
{
    internal class MainCompressionManager
    {
        #region Properties && Fields
        private static MainCompressionManager instance;
        public static MainCompressionManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new MainCompressionManager();
                return instance;

            }
        }
        #endregion

        #region Constructor
        private MainCompressionManager()
        {
        }
        #endregion

        #region Methods

        /// <summary>
        /// Change Project Files Compression State If Needed
        /// </summary>
        /// <param name="optimizeProjectFiles"></param>
        /// <returns></returns>
        internal static bool ChangeProjectFilesCompressionStateIfNeeded(bool optimizeProjectFiles)
        {
            if (optimizeProjectFiles != PreferenceAppSettings.OptimizeProjectFiles)
            {
                //shows confirmation
                if (
                    DialogManager.ShowQuestion("Optimization method is different . Do you want to Change File Type ?",
                                    "Important Question") ==
                    DialogResult.Yes)
                {

                    ProjectCompressionState newCompressionState;

                    newCompressionState = PreferenceAppSettings.OptimizeProjectFiles
                                ? ProjectCompressionState.Compressed
                                : ProjectCompressionState.UnCompressed;
                    ChangeProjectFilesCompressionState(MainManager.CurrentProject.PCEPath, newCompressionState, MainManager.CurrentProject.Name);

                    return PreferenceAppSettings.OptimizeProjectFiles;
                }
                return optimizeProjectFiles;

            }
            return PreferenceAppSettings.OptimizeProjectFiles;

        }

        /// <summary>
        /// Change Project Files Compression State
        /// </summary>
        /// <param name="pcePath"></param>
        /// <param name="NewCompressionState"></param>
        /// <param name="projectName"></param>
        /// <returns></returns>
        internal static bool ChangeProjectFilesCompressionState(string pcePath, ProjectCompressionState NewCompressionState, string projectName)
        {
            //shows confirmation

            #region Change Flexible Function Blocks Files

            if (NewCompressionState == ProjectCompressionState.Compressed)
            {

                var failedList = CompressionHelper.CompressXmlFolder(pcePath +
                                                                     @"Library\Flexible Function Blocks");

                foreach (var item in failedList)
                {

                    MainManager.WriteWarning(String.Format("Can not compress {0} file . Maybe it has been compressed before", item));
                }
            }
            else
            {
                var failedList = CompressionHelper.DecompressXmlFolder(pcePath +
                                                      @"Library\Flexible Function Blocks");

                foreach (var item in failedList)
                {
                    MainManager.WriteWarning(String.Format("Can not decompress {0} file . Maybe it has been decompressed before", item));
                }
            }
            #endregion

            
           

            //update xml file
            UpdateOptimizeOptionInXMLFile(NewCompressionState, pcePath, projectName);

            return PreferenceAppSettings.OptimizeProjectFiles;

        }

        /// <summary>
        /// Update Optimize Option In Project XML File
        /// </summary>
        /// <param name="NewCompressionState"></param>
        /// <param name="projectPCEPath"></param>
        /// <param name="projectName"></param>
        public static void UpdateOptimizeOptionInXMLFile(ProjectCompressionState NewCompressionState, string projectPCEPath, string projectName)
        {
            //create path string 
            var xmlProjectPath = string.Format("{0}{1}.Tree", projectPCEPath, projectName);

            //create xml document
            var xmlFile = new XmlDocument();

            //load xml document
            xmlFile.Load(xmlProjectPath);

            //get all nodes
            var node = xmlFile.SelectSingleNode("//tree-nodes//*") as XmlElement;

            //set OptimizeProjectFiles attribute
            bool newState = NewCompressionState == ProjectCompressionState.Compressed ? true : false;
            node.SetAttribute("OptimizeProjectFiles", newState.ToString());

            //save xml 
            xmlFile.Save(xmlProjectPath);
        }

        #endregion

    }
}
