using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Save;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Tree;


namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public abstract class FolderFarinehType : DiskFarinehType
    {
        public override string PhysicalPath
        {
            get { return NodePath; }
        }

        protected override bool NewCopyNodeNameIsRequired()
        {
            return false;
        }

        protected FolderFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                //folderVCItem = new FolderVCItem(this);
            }
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddXml)
                {
                    if (!Directory.Exists(NodePath))
                    {
                        Directory.CreateDirectory(NodePath);
                        return;
                    }
                }
                else if (args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    if (node.Text == "Nothing" || Name == "Nothing")
                    {
                        NameAndNodeText= treeView.NewNodeName("NewFolder", node.Parent, false);
                    }
                    //if (MainManager.FileAccessor != null)
                    //{
                    //    folderVCItem.SetAsAdded();
                    //}

                    var addFolderSaveAction = new AddFolderSaveAction(NodePath);
                    //Alireza
                    string projectFullPath = MainManager.CurrentProject.FullPath;
                    string temp = projectFullPath.Replace(MainManager.CurrentProject.Name + "\\", "");
                    string relativePath = "";
                    if (this is FfbFolder)
                    {
                        relativePath = ((FfbFolder)(this)).FolderPath.Replace(temp, "");
                    }
                   
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFolderSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropMove)
                {
                    string from = ((DiskFarinehType)args.ParentBeforeDrag.Tag).NodePath + "\\" + NodeName;
                    var moveFolderSaveAction = new MoveFolderSaveAction(from, NodePath);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(moveFolderSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropCopy)
                {
                    var addFolderSaveAction = new AddFolderSaveAction(NodePath);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFolderSaveAction);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }


        public override void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
                 base.DoBeforeRename(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterRename(XmlTreeViewAfterDoAction args)
        {         
            base.DoAfterRename(args);
            try
            {             
                var renameFolderSaveAction = new RenameFolderSaveAction(NodePath, args.PreviousLabel);
                MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(renameFolderSaveAction);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeDelete(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }            
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
  
        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            try
            {
                string pathBeforeDelete = ((DiskFarinehType) args.ParentBeforeDelete.Tag).NodePath + "\\" + NodeName;
                if (args.ActionType != XmlTreeViewActionType.Exclude)
                {
                    var deleteFolderSaveAction = new DeleteFolderSaveAction(pathBeforeDelete);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(deleteFolderSaveAction);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override bool DoAfterPropertyChanged()
        {
            return true;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var menuStrip = base.GetContextMenuStrip();
            
            if(!MainManager.TreeEditEnabled)
                return menuStrip;
            if ((!(this is FfbRoot   || this is GlobalFfbLibrary || this is FunctionBlockFolder)) && Directory.Exists(NodePath))
            {
                var exculde = new ToolStripMenuItem("Exclude From Project");
                menuStrip.Items.Add(new ToolStripSeparator());
                menuStrip.Items.Add(exculde);
                exculde.Click += ExcludeClicked;
            }
           
                var forceSaveAllMenu = new ToolStripMenuItem("Force Save All...");
                menuStrip.Items.Add(forceSaveAllMenu);
                forceSaveAllMenu.Click += ForceSaveAllClicked;
                
         
            return menuStrip;
        }

        private void ExcludeClicked(object sender, EventArgs e)
        {
            var excludeConfirmation = DialogManager.ShowQuestion3Button("Are you sure you want to exclude folder \"" + this.Name + "\"?",
                                               "Folder Exclude Confirmation");
            if (excludeConfirmation != DialogResult.Yes)
                return;
            ExcludeFromProject(true);
        }

        private void ForceSaveAllClicked(object sender, EventArgs e)
        {
            ForceSaveAllChildren();
        }

        private void ImportAllNonSmartExportedNodesFromDalClicked(object sender, EventArgs e)
        {
        }

        public void ForceSaveAllChildren()
        {
            foreach (PouFarinehType pouFarinehType in this.SubPouFarinehTypes)
            {
                pouFarinehType.AddForceSaveAction();
                Application.DoEvents();
            }
            MainManager.SaveProject(false);
        }

        public void ImortAllChildrenNonSmartHMIExprotedFromDal()
        {
            
        }

        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction)
        {
            var theNodes = new XmlTreeNode[node.Nodes.Count];
            node.Nodes.CopyTo(theNodes, 0);
            XmlNode xmlNode = ((FarinehType)node.Tag).GetXmlNodeWithGuid();
            var xmlElementsOfFarineh = new Dictionary<string, XmlNode>();
            foreach (XmlTreeNode treenode in theNodes)
            {
                var diskFarinehType = treenode.Tag as DiskFarinehType;
                if (diskFarinehType != null)
                {
                    XmlNode temp = xmlNode.SelectSingleNode(string.Format("//tree-node [@guid= '{0}']", diskFarinehType.Guid));
                    xmlElementsOfFarineh.Add(diskFarinehType.NodeName, temp);
                    diskFarinehType.ExcludeFromProject(addUndoRedoAction);
                }
            }



            XmlTreeNode projectExNode = treeView.AddNonInteractiveToTreeNode("shaded-folder", node.Text, "", "", (XmlTreeNode)node.Parent, false, false, xmlNode as XmlElement);
            treeView.DeleteTreeNode(node, false, false          , true, null, XmlTreeViewActionType.Exclude, false);
            //return DeleteTreeNode(node       , false, recursiveDelete, true, null, XmlTreeViewActionType.DeleteNonInteractive, false);
            //ke911207 treeView.DeleteNonInteractive(node, false);
            foreach (XmlTreeNode xmlTreeNode in node.Nodes)
            {
                XmlNode xmlElement = null;
                string nodeName = xmlTreeNode.Name;
                if (nodeName.ToLower().EndsWith(".pou"))
                    nodeName = nodeName.Remove(nodeName.Length - 4);
                if (xmlElementsOfFarineh.ContainsKey(nodeName))
                    xmlElement = xmlElementsOfFarineh[nodeName];
                treeView.AddNonInteractiveToTreeNode(xmlTreeNode, projectExNode, XmlTreeViewActionType.AddExternal, xmlElement as XmlElement);
            }
            node = projectExNode;
            foreach (XmlTreeNode xmlTreeNode in node.Nodes)
            {
                Console.Out.WriteLine("xmlTreeNode.Text = {0}", xmlTreeNode.Text);
            }
            if (addUndoRedoAction)
            {
                var treeExcludeAction = new TreeExcludeAction((ShadedNode)projectExNode.Tag, TreeView.UndoManager, TreeView);
                TreeView.PushAction(treeExcludeAction);
            }
            return (ShadedNode)projectExNode.Tag;
        }

        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction, CompositeUndoRedoAction compositeUndoRedoAction)
        {
            var theNodes = new XmlTreeNode[node.Nodes.Count];
            node.Nodes.CopyTo(theNodes, 0);
            XmlNode xmlNode = ((FarinehType)node.Tag).GetXmlNodeWithGuid();
            var xmlElementsOfFarineh = new Dictionary<string, XmlNode>();
            foreach (XmlTreeNode treenode in theNodes)
            {
                var diskFarinehType = treenode.Tag as DiskFarinehType;
                if (diskFarinehType != null)
                {
                    XmlNode temp = xmlNode.SelectSingleNode(string.Format("//tree-node [@guid= '{0}']", diskFarinehType.Guid));
                    xmlElementsOfFarineh.Add(diskFarinehType.NodeName, temp);
                    diskFarinehType.ExcludeFromProject(addUndoRedoAction, compositeUndoRedoAction);
                }
            }



            XmlTreeNode projectExNode = treeView.AddNonInteractiveToTreeNode("shaded-folder", node.Text, "", "", (XmlTreeNode)node.Parent, false, false, xmlNode as XmlElement);
            treeView.DeleteTreeNode(node, false, false          , true, null, XmlTreeViewActionType.Exclude, false);
            //return DeleteTreeNode(node       , false, recursiveDelete, true, null, XmlTreeViewActionType.DeleteNonInteractive, false);
            //ke911207 treeView.DeleteNonInteractive(node, false);
            foreach (XmlTreeNode xmlTreeNode in node.Nodes)
            {
                XmlNode xmlElement = null;
                string nodeName = xmlTreeNode.Name;
                if (nodeName.ToLower().EndsWith(".pou"))
                    nodeName = nodeName.Remove(nodeName.Length - 4);
                if (xmlElementsOfFarineh.ContainsKey(nodeName))
                    xmlElement = xmlElementsOfFarineh[nodeName];
                treeView.AddNonInteractiveToTreeNode(xmlTreeNode, projectExNode, XmlTreeViewActionType.AddExternal, xmlElement as XmlElement);
            }
            node = projectExNode;
            foreach (XmlTreeNode xmlTreeNode in node.Nodes)
            {
                Console.Out.WriteLine("xmlTreeNode.Text = {0}", xmlTreeNode.Text);
            }
            if (addUndoRedoAction)
            {
                var treeExcludeAction = new TreeExcludeAction((ShadedNode)projectExNode.Tag, TreeView.UndoManager, TreeView);
                compositeUndoRedoAction.AddAction(treeExcludeAction);
            }
            return (ShadedNode)projectExNode.Tag;
        }


        protected abstract string GetInnerFileType(string filePath);

        protected override bool Exists(string path)
        {
            return Directory.Exists(path) || File.Exists(path) || File.Exists(path + ".pou");
        }
        [Browsable(false)]
        public List<PouFarinehType> SubPouFarinehTypes
        {
            get
            {
                var res = new List<PouFarinehType>();
                if (Node != null)
                    foreach (XmlTreeNode xmlTreeNode in Node.Nodes)
                    {
                        if (xmlTreeNode.Tag is PouFarinehType)
                            res.Add(xmlTreeNode.Tag as PouFarinehType);
                        if (xmlTreeNode.Tag is FolderFarinehType)
                        {
                            var folder = xmlTreeNode.Tag as FolderFarinehType;
                            if (folder != null)
                                res.AddRange(folder.SubPouFarinehTypes);
                        }
                    }
                return res;
            }
        }
        [Browsable(false)]
        public List<PouFarinehType> UnloadedPous
        {
            get
            {
                var res = new List<PouFarinehType>();
                foreach (PouFarinehType subPouFarinehType in SubPouFarinehTypes)
                {
                    if (!subPouFarinehType.PouLoaded && res.IndexOf(subPouFarinehType) < 0)
                        res.Add(subPouFarinehType);
                }
                return res;
            }
        }
    }
}
