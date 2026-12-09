using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.DAL;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Find;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.IconRes;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.UndoRedo;
using System.Linq;
using System.Linq.Expressions;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public abstract class FarinehType : MarshalByRefObject, ISearchable
    {
        #region Fields

        protected XmlTreeNode node;

        protected XmlTreeView treeView;

        protected Guid guid;


        private string name;

        [Browsable(false)]
        public string Name
        {
            get
            {
                if (string.IsNullOrEmpty(name)&&Node!=null)
                    name = Node.Name;
                return name;
            } 
            set
            {
                name = value;
            }
        }

        [Browsable(false)]
        public string NameAndNodeText
        {
            set
            {
                name = value;
                if (Node != null)
                {
                    Node.Text = value;
                    Node.Name = value;
                }
            }
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public Guid Guid
        {
            get { return guid; }
            set { guid = value; }
        }


        [Browsable(false)]
        public XmlTreeNode Node
        {
            get { return node; }
        }

        [Browsable(false)]
        public string NodeName
        {
            get
            {
                if (node == null)
                {
                    throw new DataException(
                        string.Format("Exception in get method of property 'NodeName' in class '{0}'.",
                                      GetType().FullName));
                }
                return Name;
            }
            set
            {
                //var cancelArgs =
                //    new XmlTreeViewCancelEventArgs(false, XmlTreeViewAction.Rename, node, value);
                //DoBeforeRename(null, cancelArgs);
                var cancelArgs =
                  new XmlTreeViewBeforeDoAction(false, XmlTreeViewActionType.Rename, node, value);

                DoBeforeRename(cancelArgs);
                if (!node.Type.RenameAllowed() || cancelArgs.Cancel)
                {
                    return;
                }
                string previousLabel = node.Text;
                NameAndNodeText = value;
                var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.Rename, node, previousLabel);
                DoAfterRename(args);
                //var args = new XmlTreeViewEventArgs(XmlTreeViewAction.Rename, node, previousLabel);
                //DoAfterRename(null, args);
            }
        }


        [Browsable(false)]
        public string NodeNameNoAction
        {
            get
            {
        return NodeName;
            }
            set
            {
                //var cancelArgs =
                //    new XmlTreeViewCancelEventArgs(false, XmlTreeViewAction.Rename, node, value);
                //DoBeforeRename(null, cancelArgs);
                var cancelArgs =
                  new XmlTreeViewBeforeDoAction(false, XmlTreeViewActionType.Rename, node, value);

                DoBeforeRename(cancelArgs);
                if (!node.Type.RenameAllowed() || cancelArgs.Cancel)
                {
                    return;
                }
                string previousLabel = node.Text;
                NameAndNodeText = value;
                var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.GetRenameFromPS, node, previousLabel);
                DoAfterRename(args);
                //var args = new XmlTreeViewEventArgs(XmlTreeViewAction.Rename, node, previousLabel);
                //DoAfterRename(null, args);
            }
        }

        [Browsable(false)]
        public XmlTreeView TreeView
        {
            get { return treeView; }
        }

       

        [Browsable(false)]
        public virtual bool SelfSavesChildren
        {
            get
            {
                return false;
            }
        }

        [Browsable(false)]
        public virtual List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType> { this };
                return res;
            }
        }

        [Browsable(false)]
        public FarinehType ParentFarinehType
        {
            get
            {
                if (Node != null && Node.Parent != null)
                    return Node.Parent.Tag as FarinehType;
                return null;
            }
        }
        #endregion

        #region Methods

        public XmlNode GetXmlNodeWithGuid()
        {
            if (string.IsNullOrEmpty(guid.ToString()))
                return null;
            string treeFilePath = MainManager.CurrentProject.PCEPath + MainManager.CurrentProject.Name + ".Tree";
            var document = new XmlDocument();
            document.Load(treeFilePath);
            return document.SelectSingleNode(string.Format("//tree-node [@guid= '{0}']", guid));
        }

        public virtual ArrayList listChildren()
        {
            var result = new ArrayList();
            foreach (XmlTreeNode treeNode in Node.Nodes)
                if (!result.Contains(treeNode))
                    result.Add(treeNode);
            return result;
        }

        public virtual XmlTreeNode GetChildByText(string text)
        {
            foreach (XmlTreeNode treeNode in node.Nodes)
            {
                if (treeNode.Text == text)
                {
                    return treeNode;
                }
            }
            return null;
        }

        public virtual object GetPropertyObject()
        {
            return this;
        }

        public virtual ContextMenuStrip GetContextMenuStrip()
        {
            var contextMenuStrip = new ContextMenuStrip();
            if (MainManager.TreeEditEnabled)
       
                {
                    // add menu item
                    var addMenuItem = new ToolStripMenuItem("Add");
                    foreach (ChildTypeSpec childTypeSpec in node.Type.ChildTypes.Values)
                    {
                        if (childTypeSpec.Add != "")
                        {
                            var item = new ToolStripMenuItem(childTypeSpec.Add);
                            item.Tag = childTypeSpec;
                            item.Click += addItem_Click;
                            addMenuItem.DropDown.Items.Add(item);
                        }
                    }
                    if (addMenuItem.DropDown.Items.Count == 0)
                    {
                        addMenuItem.Visible = false;
                    }
                    else if (addMenuItem.DropDown.Items.Count == 1)
                    {
                        var childTypeSpec = (ChildTypeSpec)addMenuItem.DropDown.Items[0].Tag;
                        contextMenuStrip.Items.Clear();
                        addMenuItem = new ToolStripMenuItem("Add " + childTypeSpec.Add) { Tag = childTypeSpec };
                        addMenuItem.Click += addItem_Click;
                    }
                    contextMenuStrip.Items.Add(addMenuItem);

                    // adding a separator
                    if (addMenuItem.Visible)
                        contextMenuStrip.Items.Add(new ToolStripSeparator());

                    // delete menu item
                    var deleteMenuItem = new ToolStripMenuItem("Delete");
                    deleteMenuItem.Image = IconResource.delete_16x.ToBitmap();
                    deleteMenuItem.Click += deleteItem_Click;
                    deleteMenuItem.Visible = node.Type.DeleteAllowed();


                    contextMenuStrip.Items.Add(deleteMenuItem);

                    // rename menu item
                    var renameMenuItem = new ToolStripMenuItem("Rename");
                    renameMenuItem.Click += renameItem_Click;
                    renameMenuItem.Visible = node.Type.RenameAllowed();
                    contextMenuStrip.Items.Add(renameMenuItem);

                    
                    // adding a separator
                    if (deleteMenuItem.Visible || renameMenuItem.Visible)
                        contextMenuStrip.Items.Add(new ToolStripSeparator());

                    // Exclude menu item
                    var exclude = new ToolStripMenuItem("Exclude From Project");
                    exclude.Click += ExcludeItem_Click;
                    contextMenuStrip.Items.Add(exclude);

                    // Exclude menu item
                    var include = new ToolStripMenuItem("Include in Project");
                    include.Click += IncludeItem_Click;
                    contextMenuStrip.Items.Add(include);

                    if (XmlTreeView.Instance.SelectedNodes.Count >= 2)
                    {
                        foreach (XmlTreeNode xmlNode in XmlTreeView.Instance.SelectedNodes)
                        {
                            var diskFarinehType = xmlNode.Tag as DiskFarinehType;
                            var pouFarinehType = xmlNode.Tag as PouFarinehType;
                            if (diskFarinehType == null ||
                                (pouFarinehType != null && !File.Exists(pouFarinehType.PouFilePath)))
                            {
                                exclude.Visible = false;
                            }
                            if (!(xmlNode.Tag is ShadedNode))
                            {
                                include.Visible = false;
                            }
                        }
                        if (include.Visible || exclude.Visible)
                            contextMenuStrip.Items.Add(new ToolStripSeparator());
                    }
                    else
                    {
                        exclude.Visible = false;
                        include.Visible = false;
                    }
                }
            // find menu item
            if (MainManager.MonitoringAndReportigEnabled)
            {
                var findMenuItem = new ToolStripMenuItem("Find...");
                findMenuItem.Click += findItem_Click;
                contextMenuStrip.Items.Add(findMenuItem);
            }
            // contextMenuStrip.Items.Add(new ToolStripSeparator());

            //Source Control Menues
           
            if (this is FolderFarinehType || this is Project)
            {
                contextMenuStrip.Items.Add(new ToolStripSeparator());
                var openInWindowsExplorer = new ToolStripMenuItem("Open Folder In Windows Explorer");
                openInWindowsExplorer.Click += OpenInWindowsExplorerClick;
                contextMenuStrip.Items.Add(openInWindowsExplorer);
            }

            contextMenuStrip.Enabled = !MainManager.LoadingByNewThread;
            

            return contextMenuStrip;
        }

       

        private void OpenInWindowsExplorerClick(object sender, EventArgs args)
        {
            string reletivePath ="";
            string path = Path.Combine(MainManager.CurrentProject.FullPath, reletivePath);
            if (Directory.Exists(path))
                System.Diagnostics.Process.Start(path);

        }

        
        public virtual Page GetPage()
        {
            return null;
        }

        public virtual bool DoAfterPropertyChanged()
        {
            return true;
        }


        #endregion

        #region Constructors

        protected FarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
        {
            this.node = node;
            if (node != null)
            {
                this.node.Tag = this;
            }
            this.treeView = treeView;
        }

        #endregion

        #region Refactoring

        public virtual void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
        }

        public virtual void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            try
            {

                if (args.ActionType == XmlTreeViewActionType.AddXml || args.ActionType == XmlTreeViewActionType.AddExternal ||
                    args.ActionType == XmlTreeViewActionType.AddDragDropMove)
                {
                    if (args.XmlElement != null && args.XmlElement.Attributes["guid"] != null)
                        guid = new Guid(args.XmlElement.GetAttribute("guid"));
                    else
                        guid = Guid.NewGuid();
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropCopy ||
                         args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    guid = Guid.NewGuid();
                }
                if (guid == Guid.Empty)
                    guid = Guid.NewGuid();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public virtual void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
        }

        public virtual void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
        }

        public virtual void DoAfterSave(XmlTreeViewAfterDoAction args)
        {
            try
            {
                args.XmlElement.SetAttribute("guid", Guid.ToString());
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public virtual void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
        }

        public virtual void DoAfterRename(XmlTreeViewAfterDoAction args)
        {
        }
       
        #endregion

        #region Event Handlers

        private void ExcludeItem_Click(object sender, EventArgs e)
        {
            var names = new List<string>();
            foreach (XmlTreeNode xmlTreeNode in MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes)
            {
                if (xmlTreeNode.Tag is DiskFarinehType)
                    names.Add((xmlTreeNode.Tag as DiskFarinehType).Name);
            }

            string message = "Are you sure to exclude the following node(s)?" + Environment.NewLine+  string.Join(", ", names);
            const string caption = "Exclude Confirmation Message";
            const MessageBoxButtons buttons = MessageBoxButtons.YesNo;

            var excludeConfirmation = DialogManager.Show(message, caption, buttons);
            if (excludeConfirmation != DialogResult.Yes)
                return;
            var comAction = new CompositeUndoRedoAction();
            foreach (XmlTreeNode xmlTreeNode in MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes)
            {
                if (xmlTreeNode.Tag is DiskFarinehType)
                {
                    var diskFarinehType = (xmlTreeNode.Tag as DiskFarinehType);
                    diskFarinehType.ExcludeFromProject(true, comAction);
                }
            }  
            TreeView.AddAction(comAction);

        }

        private void IncludeItem_Click(object sender, EventArgs e)
        {
            var names = new List<string>();
            var mustIncludedItems = new List<XmlTreeNode>();
            foreach (XmlTreeNode xmlTreeNode in MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes)
            {
                if (xmlTreeNode.Parent != null && !(xmlTreeNode.Parent.Tag is ShadedNode))
                    mustIncludedItems.Add(xmlTreeNode);
            }

            foreach (XmlTreeNode xmlTreeNode in mustIncludedItems)
            {
                if (xmlTreeNode.Tag is ShadedNode)
                    names.Add((xmlTreeNode.Tag as ShadedNode).Name);
            }

            string message = "Are you sure to include the following node(s)?" + Environment.NewLine+  string.Join(", ", names);
            const string caption = "Include Confirmation Message";
            const MessageBoxButtons buttons = MessageBoxButtons.YesNo;

            var excludeConfirmation = DialogManager.Show(message, caption, buttons);
            if (excludeConfirmation != DialogResult.Yes)
                return;
            var comAction = new CompositeUndoRedoAction();

         
            foreach (XmlTreeNode xmlTreeNode in mustIncludedItems)
            {
                if (xmlTreeNode.Tag is ShadedNode)
                {
                    var diskFarinehType = (xmlTreeNode.Tag as ShadedNode);
                    diskFarinehType.IncludeInProject(comAction);
                }
            }  
            TreeView.AddAction(comAction);

        }


         private void renameItem_Click(object sender, EventArgs e)
        {
            treeView.RenameSelectedNode();
        }

        private void deleteItem_Click(object sender, EventArgs e)
        {
            treeView.DeleteInteractiveSelectedNode();

        }

        private void addItem_Click(object sender, EventArgs e)
        {
            var childTypeSpec = (ChildTypeSpec)((ToolStripMenuItem)sender).Tag;
            treeView.Enabled = false;
            try
            {
                treeView.AddInteractiveToSelectedNode(childTypeSpec);
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }
            treeView.Enabled = true;
        }

        private void findItem_Click(object sender, EventArgs e)
        {
            ProjectSearcher.initiateSearch(treeView, 0, FindOptions);
        }


        #endregion

        #region SearchMethods
        [Browsable(false)]
        public virtual List<FindOption> FindOptions
        {
            get
            {
                var result = new List<FindOption>
                                 {
                                     new FindOption(TreeSearchItems.Pin.ToString(), new[] {""}),
                                     new FindOption(TreeSearchItems.Variable.ToString(), new[] {""}),
                                     new FindOption(TreeSearchItems.BlockInstance.ToString(), new[] {""}),
                                     new FindOption(TreeSearchItems.SFC.ToString(), new[] {"SFC-unit"}),
                                     new FindOption(TreeSearchItems.FBD.ToString(), new[] {"FBD-unit", "FBD-body"}),
                                     new FindOption(TreeSearchItems.ST.ToString(), new[] {"ST-unit", "ST-body"}),
                                     new FindOption(TreeSearchItems.IL.ToString(), new[] {"IL-unit", "IL-body"}),
                                     new FindOption(TreeSearchItems.Ladder.ToString(), new[] {"Ladder-unit"}),
                                     new FindOption(TreeSearchItems.FFB.ToString(),
                                                    new[] {"SFC-unit", "FBD-unit", "ST-unit", "IL-unit", "Ladder-unit"}),
                                              new FindOption(TreeSearchItems.Folder.ToString(), new[]
                                                                                           {
                                                                                               "function-block-folder",
                                                                                               "shaded-folder",
                                                                                               "standard-fb-folder"
                                                                                               , "ffb-folder"
                                                                                           }),
                                        new FindOption(TreeSearchItems.DDItemId.ToString(), new[] {""})
                                 };
                return result;
            }
        }

        [Browsable(false)]
        public List<FarinehType> Children
        {
            get
            {
                var res = new List<FarinehType>();
                if (Node != null)
                    foreach (XmlTreeNode treeNode in Node.Nodes)
                    {
                        if (treeNode.Tag is FarinehType)
                            res.Add((FarinehType)treeNode.Tag);
                    }
                return res;
            }

        }

        protected static List<FindOption> GetEmptyList()
        {
            return new List<FindOption>();
        }

        #region ISearchable method implementation

        public virtual List<SearchedProjectItem> NodeMatch(string tagName, string[] nodeTypes)
        {
            var res = new List<SearchedProjectItem>();
            bool b = ProjectSearcher.isMatch(node.Text, tagName);
            if (b)
            {
                foreach (string type in nodeTypes)
                    if (ProjectSearcher.isMatch(node.Type.Name, type))
                    {
                        SearchUtil.AddUnexisting(res, new SearchedProjectItem(node, node.Text));
                        return res;
                    }
            }
            return null;
        }

        public virtual List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {          
            return null;
        }

        #endregion

        #endregion

        protected void RemoveAndDisposePage()
        {
            Page page = GetPage();
            if (page != null)
            {
                page.Closing -= DesktopManager.Instance.PageClosing;
                page.Close(); //Also removes the page from desktop manager
                if (this is SfcUnit)
                {
                    var sfc = (SfcUnit)this;
                    foreach (SFCAction action in sfc.Pou.Actions)
                    {
                        Page actionPage = action.Body.GetPage();
                        if (actionPage != null)
                        {
                            DesktopManager.Instance.Pages.Remove(actionPage);
                            actionPage.Dispose();
                        }
                    }
                    foreach (Transition transition in sfc.Pou.Transitions)
                    {
                        Page transitionPage = transition.Body.GetPage();
                        if (transitionPage != null)
                        {
                            DesktopManager.Instance.Pages.Remove(transitionPage);
                            transitionPage.Dispose();
                        }
                    }
                }
                DesktopManager.Instance.Pages.Remove(page); //redundant
                page.Dispose();
            }
        }

        protected void ClearUndoManager()
        {
            Page page = GetPage();
            if (page != null && page.Editor != null)
                page.Editor.UndoManager.ClearStack();
        }

        public virtual string GetTooltip()
        {
            return "";
        }

        public virtual void SetInstanceToNull()
        {
            
        }

        public abstract void ClearOnClose();


        private string GetRootPath(FarinehType farinehType)
        {
              if (farinehType is Project)
                return "root";
            if (farinehType.ParentFarinehType != null)
                return GetRootPath(farinehType.ParentFarinehType) + "." + farinehType.NodeName;
            return farinehType.NodeName;
        }

    }
}
