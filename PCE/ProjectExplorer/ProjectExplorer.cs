using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
//using DXS.PCE.HSENetwork;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.ProjectExplorer.NewVersionControl;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;

using DXS.PCE.Versioning.Propagator;

using FileProvider;
using DXS.PCE.Main.Migrate;
using Type = System.Type;
using OnlineBrowserClasses;



namespace DXS.PCE.ProjectExplorer
{
    public partial class ProjectExplorer : UserControl
    {
        private static ProjectExplorer instance;
        public static ProjectExplorer Instance
        {
            get
            { return instance; }
            set
            { instance = value; }
        }
        private readonly ActionQueue saveActionQueue;

        public ActionQueue SaveActionQueue
        {
            get { return saveActionQueue; }
        }
        public TreeNode FindNode(string nodeName)
        {
            return xmlTreeView.GetChildInWholeTree(nodeName, null);
        }

        public TreeNode FindNode(Guid nodeGuid)
        {
            return xmlTreeView.GetChildInWholeTree(nodeGuid, null);
        }

        public static void PushForceSaveAction()
        {
            Instance.XmlTreeView.PushAction(new ForceSaveAction(Instance.XmlTreeView));
        }

        private ToolTip treeViewToolTip = new ToolTip();
        public ToolTip TreeViewToolTip
        {
            get
            {
                return treeViewToolTip;
            }
            set
            {
                treeViewToolTip = value;
            }
        }

        private XmlTreeNode mouseHoveringNode;

        public ProjectExplorer()
        {
            InitializeComponent();
            Enter += Entered;
            saveActionQueue = new ActionQueue();
            instance = this;
        }

        private void Entered(object sender, EventArgs e)
        {
            //Handle selection after being focused
            if (MainManager.PropertyGrid != null && xmlTreeView.SelectedNode != null)
            {
                OnAfterSelect(null);
            }
        }

        public virtual XmlTreeNode GetNodeByText(string text)
        {
            // Hack : Original Code was the one that commented below
            // that just gives the node in the first breath,new code
            // just searches the tree in the whole tree and returns 
            // ****FIRST*** node that it matches with specified name 
            if (XmlTreeView.Nodes.Count == 0)
                return null;
            var q = new LinkedList<XmlTreeNode>();
            foreach (XmlTreeNode treeNode in xmlTreeView.Nodes[0].Nodes)
                q.AddFirst(treeNode);
            while (q.Count != 0)
            {
                XmlTreeNode node = q.Last.Value;
                if (node.Text == text)
                    return node;
                if (node.Nodes.Count != 0)
                    foreach (XmlTreeNode treeNode in node.Nodes)
                        q.AddFirst(treeNode);
                q.RemoveLast();
            }

            /*foreach (XmlTreeNode treeNode in xmlTreeView.TreeView.Nodes[0].Nodes)
            { 
                if (treeNode.Text == text)
                {
                    return treeNode;
                }
                return null;
            }*/
            return null;
        }

       

        private TreeNode GetTreeNode(IDataObject data)
        {
            return data.GetData(typeof(TreeNode)) as TreeNode;
        }


        private void ProjectExplorer_DragOver(object sender, DragEventArgs e)
        {
            try
            {
                var point = xmlTreeView.PointToClient(new Point(e.X, e.Y));
                var targetNode = (XmlTreeNode)xmlTreeView.GetNodeAt(point);
                if (targetNode == null)
                    return;
                var draggedNode = GetTreeNode(e.Data);
                if (draggedNode == null)
                    return;
               
                {
                    switch (targetNode.Type.Name)
                    {
                        case "general-HSE-device-ppc":
                         e.Effect = DragDropEffects.Copy;
                            break;
                        default:
                            e.Effect = DragDropEffects.None;
                            break;
                    }
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private static void AddSFCFixedVariablesToPous()
        {
            foreach (PouBase ffb in BlockDepository.Instance.UserDefinedPous)
            {
                if (ffb.Body is BodySFC)
                {
                    ffb.VariableManager.UpdateFixedVariables();
                }
            }
        }

        public void OpenProject(string fileName)
        {
            MainManager.WriteInfo("OpenProject start");
            try
            {
                try
                {
                    BlockDepository.Instance.ClearUserDefinedPous();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                xmlTreeView.LoadTreeNodes(fileName);
                var loadtreedone = "Load Tree Nodes :" + fileName+ " Done!";
                MainManager.WriteInfo(loadtreedone);

                try
                {
                    if (MainManager.ShouldCancelLoad)
                        return;
                    StaticNums.ProjectTree = xmlTreeView;
                    DebuggerDesignEngine.Instance.Load();
                    ProjectTreeSynchronizer.synchronize();
                    MainManager.WriteInfo("OpenProject Done!");
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void CloseProject()
        {
           

            MainManager.PropertyGrid.SelectedObject = null;
            xmlTreeView.ResetTree();
            //            MainManager.MainPage.searchResultList.Clear();
            MainManager.Instance.ProjectExplorerTree.xmlTreeView.SelectedNode = null;

            DebuggerDesignEngine.Instance.Detach();
            DebuggerDesignEngine.Instance.Save();

            //BlockDepository.Instance.FunctionBlockDepository.CleanUpFarinehFFBs();
            StaticNums.ProjectTree = null;
            MainManager.WriteInfo("CloseProject Done!");

#if TestScript
            UndoRedo.ScriptEditor.EditorScriptManager.ClearOnClose();
#endif
        }

        internal void SaveProject(string fileName)
        {
            var SaveActionSucceded =SaveActionQueue.CheckIn();
            if (!SaveActionSucceded)
            {
                MainManager.WriteError("Save Project Failed.");
                DialogManager.ShowError("Save Project Failed.");
                return;
            }
            DesktopManager.Instance.UpdateProjectVersion();
            DesktopManager.Instance.SaveAllOpenEditors();
            UndoRedoCommandManager.Instance.SaveAllChangeds();
            if (xmlTreeView.Nodes.Count > 0)
            {
                xmlTreeView.SaveTreeNodes(fileName);
            }
            XmlTreeView.UndoManager.MarkAsSaved(null);
            if (!SaveActionSucceded)
            {
                DialogManager.ShowInfo("Save Project Succeeded.");
                MainManager.WriteInfo("Save Project Succeeded.");
                return;
            }
        }

       


        private void xmlTreeView_DoubleClick(object sender, EventArgs e)
        {
            MainManager.Instance.ProjectBrowser_Tree_DoubleClick(sender, e);
        }

        public XmlTreeView XmlTreeView
        {
            get { return xmlTreeView; }
        }

        public HseNetwork GetHSENetworkRoot()
        {
            XmlTreeNode node = HseNetwork.Instance.Node;
            if (node != null)
                return (HseNetwork)node.Tag;
            return null;
        }

        private void toolBar1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
        {

            if (e.Button == ShowAllFileButton)
            {
                if ( MainManager.CurrentProject == null)
                    return;
                if (e.Button.Pushed)
                {
                    var root = xmlTreeView.GetNodeAt(0, 0) as XmlTreeNode;
                    var queue = new Queue<XmlTreeNode>();
                    queue.Enqueue(root);

                    while (queue.Count > 0)
                    {
                        XmlTreeNode head = queue.Dequeue();
                        if (head == null)
                            continue;

                        if (head.Tag is ShadedNode)
                            xmlTreeView.ExcludedNodes.Insert(xmlTreeView.ExcludedNodes.Count, new XmlTreeView.ShowHideDataType(head, head.Parent as XmlTreeNode));

                        var node = (XmlTreeNode)head.FirstNode;
                        while (node != null)
                        {
                            queue.Enqueue(node);
                            node = (XmlTreeNode)node.NextNode;
                        }
                    }


                    for (int i = 0; i < xmlTreeView.ExcludedNodes.Count; i++)
                    {
                        XmlTreeNode node = ((XmlTreeView.ShowHideDataType)xmlTreeView.ExcludedNodes[i]).Node;
                        xmlTreeView.DeleteTreeNode(node);
                    }
                }
                else
                {
                    if (xmlTreeView.ExcludedNodes.Count == 0)
                        return;

                    for (int i = xmlTreeView.ExcludedNodes.Count - 1; i >= 0; i--)
                    {
                        XmlTreeNode node = ((XmlTreeView.ShowHideDataType)xmlTreeView.ExcludedNodes[i]).Node;
                        XmlTreeNode parent = ((XmlTreeView.ShowHideDataType)xmlTreeView.ExcludedNodes[i]).Parent;

                        XmlTreeView.AddNonInteractiveToTreeNode(node, parent, XmlTreeViewActionType.AddExternal);
                        xmlTreeView.ExcludedNodes.RemoveAt(i);
                    }
                }
                xmlTreeView.Refresh();
            }
            else if (e.Button != null)
            //      if (e.Button != NavigateButton)
            {
                ProjectTreeSynchronizer.synchronize();
            }
        }


      

        public HseNetwork HSENetwork
        {
            get
            {
                XmlTreeNode hseNetNode;
                     hseNetNode = MainManager.Instance.ProjectExplorerTree.GetNodeByText("HSE Network");
                return hseNetNode != null ? hseNetNode.Tag as HseNetwork : null;
            }
        }

        public List<GeneralHseDevice> HSEDevices
        {
            get
            {
                var res = new List<GeneralHseDevice>();
               
                return res;
            }
        }
       

        public List<DeviceFarinehType> Devices
        {
            get
            {
                var res = new List<DeviceFarinehType>();
                if (HSENetwork != null)
                    res = HSENetwork.Devices;
                return res;
            }
        }

     

        private void TreeViewEventHandler(object sender, TreeViewEventArgs e)
        {
        }

        private void xmlTreeView_NodeMouseHover(object sender, TreeNodeMouseHoverEventArgs e)
        {
            try
            {
                if (MainManager.LoadingByNewThread)
                    return;
                mouseHoveringNode = e.Node as XmlTreeNode;
                treeViewToolTip.AutoPopDelay = 10000;
                treeViewToolTip.InitialDelay = 100;
                treeViewToolTip.ReshowDelay = 500;
                treeViewToolTip.ShowAlways = true;
                if (mouseHoveringNode != null)
                {
                    var FarinehType = (FarinehType)mouseHoveringNode.Tag;
                    if (FarinehType != null)
                        treeViewToolTip.SetToolTip(xmlTreeView, FarinehType.GetTooltip());
                    treeViewToolTip.IsBalloon = false;
                    //treeViewToolTip.
                }
                else
                {
                    treeViewToolTip.RemoveAll();
                }
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
        }

        private void xmlTreeView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && (e.KeyCode.Equals(Keys.Up)|| e.KeyCode.Equals(Keys.Down)))
            {
                var selectedNode = xmlTreeView.SelectedNode;
                if (selectedNode.Tag is Standard1131PouFarinehType )
                {
                    var diskFT = selectedNode.Tag as DiskFarinehType;
                    if (e.KeyCode.Equals(Keys.Down))
                    diskFT.MoveDown();
                    else if (e.KeyCode.Equals(Keys.Up))
                        diskFT.MoveUp();
                    XmlTreeView.SelectedNode = diskFT.Node;
                }
            }
        }

       


        #region Refactoring

        public FarinehType GetFarinehType(XmlTreeViewAfterDoAction args)
        {
            FarinehType farinehType = null;
            try
            {
                if (args.AddedNode.Tag != null && args.AddedNode.Tag is FarinehType)
                {
                    farinehType = (FarinehType)args.AddedNode.Tag;
                }
                else
                {
                    string className = args.AddedNode.Type.ClassName;
                    if (className == null)
                    {
                        return farinehType;
                    }

                    var constructorInfo = Type.GetType(className) != null ? Type.GetType(className).GetConstructor(
                                                                                           new[] { typeof(XmlTreeNode), typeof(object), typeof(XmlTreeView) }) : null;
                   
                    if (constructorInfo != null)
                        try
                        {
                            var addedNode = args.AddedNode;
                            var newNodeTag = args.AddedNode.Tag;
                            farinehType = (FarinehType)constructorInfo.Invoke(new[] { addedNode, newNodeTag, xmlTreeView });
                           
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return farinehType;
        }


        public void OnBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                if (args.Action == XmlTreeViewActionType.AddXml)
                {

                    return;
                }
                //if((args.Action == XmlTreeViewActionType.AddInteractive || args.Action == XmlTreeViewActionType.AddExternal) && MainManager.Loading && MainManager.NewThread)
                //{
                //    MessageBox.Show("Cannot add any item to project while load not completed", "Error on add",
                //                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                //    args.Cancel = true;
                //    return;
                //}
                string className = args.TypeOfNodeToBeAdded.ClassName;
                if (className == null)
                {
                    return;
                }
                var constructorInfo = Type.GetType(className).GetConstructor(new[] { typeof(XmlTreeNode), typeof(object), typeof(XmlTreeView) });
                var farinehType = (FarinehType)constructorInfo.Invoke(new object[] { null, null, xmlTreeView });
                farinehType.DoBeforeAdd(args);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        public void OnAfterAdd(XmlTreeViewAfterDoAction args)
        {
            var farinehType = GetFarinehType(args);
            try
            {
                if (farinehType != null)
                {
                    if (MainManager.Loading && (farinehType is PouFarinehType ))
                    {
                        MainManager.OnLoadingFarinehTypes.Add(farinehType, args);
                    }
                    else
                    {
                        farinehType.DoAfterAdd(args);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        public void OnBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                //if(args.Action == XmlTreeViewActionType.DeleteInteractive && MainManager.Loading && MainManager.NewThread)
                //{
                //    MessageBox.Show("Cannot delete any item from project while load not completed", "Error on delete",
                //MessageBoxButtons.OK, MessageBoxIcon.Error);

                //    args.Cancel = true;
                //    return;

                //}
                var farinehType = (FarinehType)args.NodeToBeDeleted.Tag;
                if (farinehType != null)
                {
                    farinehType.DoBeforeDelete(args);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void OnAfterDelete(XmlTreeViewAfterDoAction args)
        {
            var type = args.DeletedNode.Tag as FarinehType;
            if (type != null)
            {
                type.DoAfterDelete(args);
            }
        }

        public void OnBeforeRename(XmlTreeViewBeforeDoAction args)
        {
            var type = args.NodeToBeRenamed.Tag as FarinehType;
            if (type != null)
            {
                type.DoBeforeRename(args);
            }
        }

        public void OnAfterRename(XmlTreeViewAfterDoAction args)
        {
            var type = args.RenamedNode.Tag as FarinehType;
            if (type != null)
            {
                type.DoAfterRename(args);
            }
        }

        public void OnAfterSave(XmlTreeViewAfterDoAction args)
        {
            var farinehType = args.SavedNode.Tag as FarinehType;
            if (farinehType != null)
            {
                farinehType.DoAfterSave(args);
            }
        }

        public void OnAfterSelect(XmlTreeViewAfterDoAction args)
        {
            var sel = new List<object>();
            var selectedNodes = xmlTreeView.SelectedNodes;
            bool shouldDisablePGEditing = true;
            foreach (XmlTreeNode nod in selectedNodes)
                if (nod.Tag is FarinehType)
                {
                    var ob = ((FarinehType)nod.Tag).GetPropertyObject();
                    if (ob != null)
                        sel.Add(ob);
                 
                }
            //            MainManager.PropertyGrid.SelectedObjects = sel.ToArray();
            var tag = xmlTreeView.SelectedNode.Tag as FarinehType;
            if (tag != null)
            {
                MainManager.PropertyGrid.SelectedObjects = sel.ToArray(); // tag.GetPropertyObject();
                //MainManager.PropertyGrid.Enabled = xmlTreeView.TreeEnabled &&
                //                                            !MonitorManager.MonitoringActive;
                MainManager.PropertyGrid.ReadOnly = (!(xmlTreeView.TreeEnabled ));
                MainManager.PropertyGrid.ReadOnly |= !MainManager.TreeEditEnabled;
                MainManager.PropertyGrid.ReadOnly |= !MainManager.LogicEditEnabled;
            }
            else
                MainManager.PropertyGrid.SelectedObject = null;
        }



        #endregion
    }


}

