using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Properties;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class GlobalFfbLibrary : FunctionBlockFolder
    {
        public GlobalFfbLibrary(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
            //if (folderVCItem != null)
            //{
            //    folderVCItem.Dispose();
            //    folderVCItem = null;
            //}
        }

        [Browsable(false)] 
        public override string NodePath
        {
            get { return Configs.GlobalLibraryPath; }
        }

        public override TreeNode PouRoot(TreeNode parentNode)
        {
            return node;
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            if (args.ActionType == XmlTreeViewActionType.AddXml)
            {
                foreach (string dirName in Directory.GetDirectories(NodePath))
                {
                    MakeFolderStructureFromDisk(dirName, node);
                }
            }
        }

        void MakeFolderStructureFromDisk(string folderName, XmlTreeNode currentNode)
        {
            // Adding the subfolder trees to the tree 
            string[] splitedFolderName = folderName.Split(new char[] {'\\'});
            string pureFilename = splitedFolderName[splitedFolderName.Length - 1];
            XmlTreeNode newNode = treeView.AddNonInteractiveToTreeNode("function-block-folder",pureFilename , "", null, currentNode, false, false);
            foreach (string dirName in Directory.GetDirectories(folderName))
            {
                MakeFolderStructureFromDisk(dirName, newNode);
            }
            // Adding the files in the folder to the tree 
            foreach(string fileName in Directory.GetFiles(folderName))
            {
                string[] splitedFileName = fileName.Split((new char[]{'\\'}));
                string pureFilename2 = splitedFileName[splitedFileName.Length - 1];
                if (pureFilename2.ToLower().EndsWith(Resources.PCE_FileExtenstions_Pou.ToLower()))
                {
                    treeView.AddNonInteractiveToTreeNode("general-unit", pureFilename2, "", null, newNode, false, false);
                }    
            }   
        }
    }
}
