using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Properties;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class ShadedFile : ShadedNode
    {
        string fileAddress;

        public string FileAddress
        {
            get { return fileAddress; }
            set { fileAddress = value; }
        }

        public ShadedFile(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                string projectpath = MainManager.CurrentProject.FullPath;
                // TODO: When a project whish has exluded nodes in project explorer is being loaded; shaded files has no parents in TreeView.
                // and it causes exception when its fullpath is needed.
                if (node.Parent == null)
                    return;
                int start = node.FullPath.IndexOf('\\');
                fileAddress = projectpath + "PCE" + node.FullPath.Substring(start, node.FullPath.Length - start);
            }
        }

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType>();
                foreach (FarinehType farinehType in Children)
                {
                    res.AddRange(farinehType.RecursiveProjectServerItems);
                }
                return res;
            }
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            if (TreeView.SelectedNodes.Count >= 2)
                return base.GetContextMenuStrip();
            var contextMenuStrip = new ContextMenuStrip();
            if ( !MainManager.TreeEditEnabled)
                return contextMenuStrip;
            string label = Resources.PCE_ProjectExplorer_ContextMenu_IncludeInProject;
            var item = new ToolStripMenuItem(label);
            item.Click += IncludeInProject_Click;
            contextMenuStrip.Items.Add(item);
            //if (DXS.PCE.Project.ProjectEmbed.Instance != null)
              //  item.Visible = false;
            return contextMenuStrip;
        }

        private void IncludeInProject_Click(object sender, EventArgs e)
        {
            var includeConfirmation = DialogManager.ShowQuestion3Button("Are you sure you want to include \"" + this.Name + "\"?",
                                               "Include Confirmation");
            if (includeConfirmation != DialogResult.Yes)
                return;
            IncludeInProject(true);
        }

        private static XmlTreeNode GetUnShadedNodeWithName(string name, TreeNode node)
        {
            foreach (XmlTreeNode treeNode in node.Nodes)
            {
                if (treeNode.Text.Equals(name))
                    return treeNode;
            }
            return null;
        }

        private string GetPouNameAndRenameFileIfNeeded()
        {
            string pureName = Node.Text.Split('.')[0];
            try
            {

                var doc = MainManager.GetXmlDocumentWithCheckOptimization(fileAddress);
                if (doc.DocumentElement != null && doc.DocumentElement.Attributes.GetNamedItem("name") != null)
                {
                    pureName = doc.DocumentElement.Attributes.GetNamedItem("name").Value;
                }
                else if (doc.DocumentElement != null && doc.DocumentElement.Attributes.GetNamedItem("Name") != null)
                {
                    pureName = doc.DocumentElement.Attributes.GetNamedItem("Name").Value;
                }
                var fileName = Path.GetFileNameWithoutExtension(fileAddress);
                if(fileName != pureName)
                {
                    var newFileAddress = Path.Combine(Path.GetDirectoryName(fileAddress),
                                                      pureName + Path.GetExtension(fileAddress));
                    File.Move(fileAddress, newFileAddress);
                    fileAddress = newFileAddress;
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return pureName;
        }


        /*
         *      This method includes a file from project structure to the porject
         *  from the node clicked to the root of the project tree it includes
         *  every folder the is ancestor the included node.
         *  
         */
        public override DiskFarinehType IncludeInProject(CompositeUndoRedoAction composite)
        {
            return IncludeInProject(node.Parent, composite);
        }

        public override DiskFarinehType IncludeInProject(TreeNode parentNode, CompositeUndoRedoAction composite)
        {

            // Error checking for the existance of a node 
            // with name of the node to be added                                                      

            if (parentNode == null)
                return null;

            string pureName = GetPouNameAndRenameFileIfNeeded();// Node.Text.Split('.')[0];
            if (parentNode.Nodes.ContainsKey(pureName))
            {
                //MessageBox.Show("A node with same name already exists!", "Error");
                return null;
            }

            // Replacing the shaded file with appropriate unshaded file
            string nodecap = pureName;// node.Text.Split('.')[0];
            PouBase pouBase = null;
            try
            {
                pouBase = PouBase.LoadPouFrom(nodecap, fileAddress, null);
                if (pouBase.Body==null)
                {
                    MainManager.WriteError("Include: Pou \"" + pouBase.Name + "\" body load failed");
                    return null;
                }
                var avldditems = FunctionBlockDepository.GetAvailableDDItemIds(pouBase.DDItemID);
                if (avldditems.Count==0)
                {
                    MainManager.WriteError("There is no available DDItemID while POU DDItemID conflicts current DDItemIDs, Aborting include...");
                    return null;
                }
                var usedDDItems = FunctionBlockDepository.GetUsedDDItemIds();
                if (usedDDItems.IndexOf(pouBase.DDItemID)>=0)//Including block DDItemId conflicts existing DDItemIDs
                {
                    if (DialogManager.Show(pouBase.Name + ": DDItem (" + pouBase.DDItemID + ") already exists, Autochange DDItemID to avoid conflict?", "DDItemID Change confirmation", MessageBoxButtons.YesNoCancel) == DialogResult.Yes)
                    {
                        var oldDDItemID = pouBase.DDItemID;
                        pouBase.DDItemID = avldditems[0];
                        UndoRedoCommandManager.Instance.ForceSave(pouBase.Body);
                        DialogManager.Show(pouBase.Name + ": DDItem changed from " + oldDDItemID + " to "+pouBase.DDItemID, "DDItemID Change confirmation", MessageBoxButtons.YesNoCancel) ;
                    }
                    else
                        return null;
                }
                var p = pouBase.Body.GetPage();
                DesktopManager.Instance.OpenEditor(p, "", null);
                pouBase.Body.UndoManager.PushAction(new ForceSaveAction(pouBase.Body.EditorBase));
                //pouBase.LogicallyModified = true;
                if (pouBase!=null &&Builder.CodeGenerator.CodeGenerator.UsedDDItemIDs.IndexOf(pouBase.DDItemID) >= 0)
                    pouBase.DDItemID = BlockDepository.Instance.FunctionBlockDepository.GetNewDDItemID();
                var errorElementCollection = new DataTypes.ErrorElements.ErrorElementCollection();
                if (!pouBase.Check(ref errorElementCollection,false))
                {
                    if (DialogManager.ShowQuestion3Button(" Following error exists in including file \"" + pouBase.DisplayName + "\" :" + errorElementCollection[0].Description + ", Continue anyway?", "Include Confirmation") != DialogResult.Yes)
                    {
                        BlockDepository.Instance.Remove(pouBase);
                        return null;
                    }
                }

            }
            catch (Exception e)
            {
                DialogManager.ShowError("Some error occured during loading the file and it can not be included");
                return null;
            }

            if (pouBase == null)
            {
                DialogManager.ShowError("Can not Include the file " + fileAddress + " in the project\n Error while loading the Pou file!", "Error");
                return null;
            }
            var stack = new LinkedList<XmlTreeNode>();
            var projectExNode = parentNode as XmlTreeNode;
            if (projectExNode == null)
            {
                MainManager.WriteError("Parent is Null");
                return null;
            }

            // Pushing the ancestor of the Shaded File in the stack till reaching 
            // an unshaded folder, This is because we must create unshaded folder
            // type with the same name

            while (projectExNode != null && projectExNode.Tag is ShadedFolder)
            {
                stack.AddFirst(projectExNode);
                projectExNode = (XmlTreeNode)projectExNode.Parent;
            }
            if (projectExNode == null)
                return null;

            bool iscs =  false;
            string folderType = Resources.PCE_ProjectExplorer_NodeTypes_FFBFolder;

            // Replacing Shaded Folders from first unshaded folder to shaded file
            // with Unshaded (Control Strategy Folder or Function Block Folder) 
            XmlNode xmlNode = ((FarinehType)node.Tag).GetXmlNodeWithGuid();

            while (stack.Count != 0)
            {
                XmlTreeNode treeNode = stack.First.Value;
                stack.RemoveFirst();
                if (treeNode.Tag is ShadedFolder)
                {

                    projectExNode = treeView.AddNonInteractiveToTreeNode(folderType, treeNode.Text, "", "", projectExNode, false, false, xmlNode as XmlElement);
                    treeView.DeleteNonInteractive(treeNode, false);
                    foreach (XmlTreeNode xmlTreeNode in treeNode.Nodes)
                    {
                        XmlNode xmlChildNode = ((FarinehType)xmlTreeNode.Tag).GetXmlNodeWithGuid();
                        treeView.AddNonInteractiveToTreeNode(xmlTreeNode, projectExNode, XmlTreeViewActionType.AddExternal, xmlChildNode as XmlElement);
                    }
                }
                else
                    projectExNode = GetUnShadedNodeWithName(treeNode.Text, projectExNode);

            }



            string type = (iscs) ?
                Resources.PCE_ProjectExplorer_NodeTypes_ControlStrategy
                :
                pouBase.Body.BodyType + "-unit";

            treeView.DeleteNonInteractive(node, false);

            var newNode = projectExplorer.XmlTreeView.AddNonInteractiveToTreeNode(type, nodecap, "", pouBase, projectExNode, false, false, xmlNode as XmlElement);
            NameAndNodeText = nodecap;

            var pouFarinehType = (PouFarinehType)newNode.Tag;
           
            pouFarinehType.ParentPathAfterLatestSave = pouFarinehType.ParentPath;

            pouFarinehType.Pou.DDItemID = BlockDepository.Instance.FunctionBlockDepository.GetNewDDItemID();
            if (type == "SFC-unit")
            {
                projectExplorer.XmlTreeView.AddNonInteractiveToTreeNode("action-list", "Action List", "", null, newNode, false, true);
                projectExplorer.XmlTreeView.AddNonInteractiveToTreeNode("transition-list", "Transition List", "", null, newNode, false, true);
            }

            /* foreach (XmlTreeNode treeNode in treeView.SelectedNodes)
             {
                 if (treeNode.Tag != this && treeNode.Tag is ShadedNode)
                 {
                     ShadedNode cNode = (ShadedNode)treeNode.Tag;
                     cNode.IncludeInProject();
                 }
                 else
                     continue;
             }*/
            var action = new UndoRedo.Tree.TreeIncludeAction(pouFarinehType, TreeView.UndoManager, TreeView);
            composite.AddAction(action);
            if (pouFarinehType.BodyFBD != null)
            {
                foreach (var elem in pouFarinehType.BodyFBD.Elements)
                {
                    var block = elem as FbdFunctionBlock;
                   

                }
            }

            return pouFarinehType;
        }

        private readonly static Dictionary<Guid, DeviceFarinehType> _deviceFarinehTypesPerGuid = new Dictionary<Guid, DeviceFarinehType>();
        private readonly static Dictionary<Guid, List<string>> _deployedBlocksTagsPerGuid = new Dictionary<Guid, List<string>>();
        private readonly static Dictionary<Guid, List<string>> _deployedBlocksManIdDevIdPerGuid = new Dictionary<Guid, List<string>>();


        public static Dictionary<Guid, DeviceFarinehType> DeviceFarinehTypesPerGuid {get { return _deviceFarinehTypesPerGuid; }}
        public static Dictionary<Guid, List<string>> DeployedBlocksTagsPerGuid { get { return _deployedBlocksTagsPerGuid; } }
        public static Dictionary<Guid, List<string>> DeployedBlocksManIdDevIdPerGuid { get { return _deployedBlocksManIdDevIdPerGuid; } }


        public override void ClearOnClose()
        {
        }

        public static void ClearDeviceList()
        {
            DeployedBlocksTagsPerGuid.Clear();
            DeviceFarinehTypesPerGuid.Clear();
            DeployedBlocksManIdDevIdPerGuid.Clear();
        }

       
    }
}
