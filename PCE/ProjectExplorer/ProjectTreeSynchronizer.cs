using System;
using System.Collections;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Properties;

namespace DXS.PCE.ProjectExplorer
{
    public class ProjectTreeSynchronizer
    {
        private static ProjectExplorer projectTree;
        private static readonly string TempFolder = Resources.PCE_Project_TemporaryFolder;

        public static void synchronize()
        {
            try
            {
                if (MainManager.CurrentProject == null ||  MainManager.ShouldCancelLoad)
                    return;
                projectTree = MainManager.Instance.ProjectExplorerTree;
                compareLiberaries();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private static void compareLiberaries()
        {
            try
            {
                var fromTreeRootNode = FfbRoot.Instance.Node;
                var fromDiskRootNode = readLibraryFolder();
                string nodetype = Resources.PCE_ProjectExplorer_NodeTypes_FFBFolder;
                checkCompatibility(fromTreeRootNode, fromDiskRootNode, nodetype);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        private static void checkCompatibility(TreeNode treeNode, FolderTreeNode fromFolder, string nodetype)
        {
            try
            {
                // This tables contains nodes in childs of node that are of Folder Type or file Type
                var treeFolders = new Hashtable();
                var treeFiles = new Hashtable();
                var treeFilesToLower = new Hashtable();
            /* This loops partitions the child nodes of the tree into files and folders
             * we need to partition the nodes into folders and non-folders because we
             * have to create diffrent nodes (icons,Type, ...) for them. but this loop will
             * just partition the first layer , the recursive call of function will do the
             * job for whole tree ;)
            */
                var shadedFolderType = Resources.PCE_ProjectExplorer_NodeTypes_ShadedFolder;
                var zoneFolder = Resources.PCE_ProjectExplorer_NodeTypes_Zone;
                foreach (XmlTreeNode node in treeNode.Nodes)
                    try
                    {
                      
                        if ((node.Type.Name.Equals(nodetype) || node.Type.Name.Equals(shadedFolderType) || node.Type.Name.Equals(zoneFolder)) && !treeFolders.ContainsKey(node.Text.ToLower())) 
                            //A node on a ree is of desired type or shadedfolder and does not exist on the existing tree folders
                            treeFolders.Add(node.Text, node);
                        else
                        {
                            string pouEx = Resources.PCE_FileExtenstions_Pou;
                            var farinehType = (FarinehType)node.Tag;
                            if (farinehType.Name.ToLower().EndsWith(pouEx.ToLower()) && !treeFilesToLower.ContainsKey(farinehType.Name.ToLower()))
                            {
                                treeFiles.Add(farinehType.Name/*.ToLower()*/, node);
                                treeFilesToLower.Add(farinehType.Name.ToLower(), node);
                            }
                            else if (!treeFilesToLower.ContainsKey((farinehType.Name + pouEx).ToLower()))
                            {
                                treeFiles.Add((farinehType.Name+ pouEx)/*.ToLower()*/, node);
                                treeFilesToLower.Add(farinehType.Name.ToLower() + pouEx.ToLower(), node);
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e); 
                    }
            
                // Comparing FOLDERS of tree and disk

                for (int i = 0; i < fromFolder.Files.Count; i++)
                {
                    try
                    {
                        var file = (string)fromFolder.Files[i];
                        var absolute = (string)fromFolder.AbsoluteFiles[i];
                        var pouExtention = Resources.PCE_FileExtenstions_Pou;
                        if (!treeFilesToLower.Contains(file.ToLower()) && file.ToLower().EndsWith(pouExtention.ToLower()))//Excluded Pou File Exists
                        {
                            //var node = projectTree.GetNodeByText(fromFolder.Name);
                            var node = fromFolder.RelatedTreeNode;
                            string shadedFileName = Resources.PCE_ProjectExplorer_NodeTypes_ShadedFile;
                            var shadednode = projectTree.XmlTreeView.AddNonInteractiveToTreeNode(shadedFileName, file, "", "", node, false, false);
                            ((ShadedFile)(shadednode.Tag)).FileAddress = absolute;

                        }
                        treeFiles.Remove(file.ToLower());
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            
                foreach (XmlTreeNode childNode in treeNode.Nodes) 
                {
                    try
                    {
                        if (childNode != null && childNode.Tag is ShadedFile && treeFiles.ContainsKey(childNode.Text))
                            childNode.Remove();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

           //Add folder node to tree
                foreach (FolderTreeNode folder in fromFolder.Directories)
                {
                    try
                    {
                        if (folder.RelatedTreeNode != null)
                        {
                            var path = folder.RelatedTreeNode.FullPath.Replace("Project\\", "");
                            if (MainManager.SkipLoadList.Contains(path))
                                continue;
                        }
                        if (treeFolders.Contains(folder.Name))
                        {
                            checkCompatibility((TreeNode)(treeFolders[folder.Name]), folder, nodetype);
                            treeFolders.Remove(folder.Name);
                        }
                        else
                        {
                            var node = folder.Parent.RelatedTreeNode; ;//projectTree.GetNodeByText(folder.Parent.Name);
                            addWholeSubtree(folder, node, nodetype);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                //remove existingtree nodes
                foreach (XmlTreeNode childNode in treeNode.Nodes)
                {
                    try
                    {
                        if (childNode.Tag is ShadedFolder && treeFolders.ContainsKey(childNode.Text))
                            childNode.Remove();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                // comparing the FILES in the folder fromFolder
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private static void addWholeSubtree(FolderTreeNode folder, XmlTreeNode node,string nodetype)
        {
            try
            {
                var shadedFolderName = Resources.PCE_ProjectExplorer_NodeTypes_ShadedFolder;
                var treeNode = projectTree.XmlTreeView.AddNonInteractiveToTreeNode(shadedFolderName, folder.Name, "", "", node, false, false);
                ((ShadedFolder) treeNode.Tag).Nodetype = nodetype;
                foreach (FolderTreeNode directory in folder.Directories)
                    addWholeSubtree(directory,treeNode,nodetype);

                for (int i = 0; i < folder.Files.Count; i++)
                {
                    var file = (string)folder.Files[i];
                    var absolute = (string)folder.AbsoluteFiles[i];
                    var pouExtention = Resources.PCE_FileExtenstions_Pou;
                    if (!file.ToLower().EndsWith(pouExtention.ToLower())) continue;
                    var shadedFileName = Resources.PCE_ProjectExplorer_NodeTypes_ShadedFile;
                    var shadednode = projectTree.XmlTreeView.AddNonInteractiveToTreeNode(shadedFileName, file, "", "", treeNode, false, false);
                    ((ShadedFile)(shadednode.Tag)).FileAddress = absolute;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private static FolderTreeNode readLibraryFolder()
        {
            try
            {
                var root = new FolderTreeNode(Resources.PCE_ProjectExplorer_NodeLabels_FlexibleFunctionBlocks, FfbRoot.Instance.Node);
                var libraryFolder = MainManager.CurrentProject.FullPath + Resources.PCE_Project_FFBFolderName;
                MakeFolderStructureFromDisk(libraryFolder, root);
                return root;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return null;
            }
        }

                
         
        /// <summary>
        /// This method traverses the tree structure of the  project and 
        /// makes the tree from folders and files of a specified folder 
        /// </summary>
        /// <param name="name"></param>
        /// <param name="node"></param>
        private static void MakeFolderStructureFromDisk(string name, FolderTreeNode node)
        {
            try
            {
                string[] directories = Directory.GetDirectories(name);
                string[] files = Directory.GetFiles(name);
                foreach (string file in files)
                {
                    string[] parts = file.Split('\\');
                    string purefileName = parts[parts.Length - 1];
                    node.addFile(purefileName/*.ToLower()*/);
                    node.AbsoluteFiles.Add(file/*.ToLower()*/);
                }
                foreach (string dirName in directories)
                {
                    string[] parts = dirName.Split('\\');
                    string pureDireName = parts[parts.Length - 1];
                    var folder = new FolderTreeNode(pureDireName) { Parent = node };
                    node.addDirectoryNode(folder);
                    MakeFolderStructureFromDisk(dirName, folder);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

     

        /*
         * This Recursive method is called for making the folder structure of
         * shaded nodes from synchronizeShadedNodes
         */
        private static void synchronizeShadedNode(TreeNode root, string path)
        {
            foreach (XmlTreeNode child in root.Nodes)
            {
                if(child.Tag is ShadedFile)
                {
                    var shadedFile = (ShadedFile) child.Tag;
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    string[] splited = shadedFile.FileAddress.Split('\\');
                    string pureFileName = splited[splited.Length - 1];
                    File.Copy(shadedFile.FileAddress, path + '\\' + pureFileName);
                }
                else if(child.Tag is ShadedFolder || child.Tag is FfbFolder)
                {
                    synchronizeShadedNode(child, path + '\\' + child.Text);
                }
            }
        }

        /*
         * This method deletes the previous save folder structure
         * and copies the folder structure from temporary directory
         * the made from shaded nodes.
         */

        private static void DeleteProjectFolders()
        {
            string projectPath = MainManager.CurrentProject.FullPath;
            string ffbFolderName = Resources.PCE_Project_FFBFolderName;
            FileUtils.DeleteRecursiveDirectory(projectPath + ffbFolderName);
            Directory.Move(projectPath + TempFolder+ ffbFolderName , projectPath + ffbFolderName);
            FileUtils.DeleteRecursiveDirectory(projectPath + TempFolder);
        }

        /*
         * This Method deletes all the files and folders of a folder recursively
         * current API Directory.Delete(DirName) do not allow to remove a dir
         * when it is not empty and the is no other method ...
         */
    }
}
