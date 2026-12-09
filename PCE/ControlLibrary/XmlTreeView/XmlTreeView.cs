using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml;
using DXS.DAL;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Preferences;
using DXS.PCE.Naming;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.Versioning;
using ProjectNode = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public partial class XmlTreeView : MultiSelectTreeview, IUndoable
    {
#region Fields

        private readonly Hashtable treeNodeTypes = new Hashtable();
        private XmlTreeNodeType rootTreeNodeType;
        private DragDropEffects currentDragDropEffect = DragDropEffects.Move;
        private ProjectTreeUndoRedoStack stack;
        private ImageList primaryList;
        private ImageList secondaryList;
        private bool treeEnabled = true;
        private ArrayList excludedNodes = new ArrayList();
        private static XmlTreeView instance;
        private readonly List<XmlTreeNode> draggedItems = new List<XmlTreeNode>();
        private Boolean multiSelectSupported;

#endregion

#region Constructors

        public XmlTreeView()
        {
            instance = this;
            InitializeComponent();
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                           "Resources",
                           "ProjectExplorer",
                           "tree-types.xml");
            LoadTreeNodeTypes(path);
            stack = new ProjectTreeUndoRedoStack { Active = true };
            Enter += FocusEnterd;
            Leave += FocusLeft;
            NameManager = new ProjectTreeNameManager();
        }

        private void FocusEnterd(object sender, EventArgs e)
        {
            MainManager.Instance.SetCurFocusedUndoableTo(this);
        }

        private static void FocusLeft(object sender, EventArgs e)
        {
            MainManager.Instance.ClearCurFocusedUndoable();
        }

        public string NewCopyNodeName(string proposed, TreeNode parentNode, bool recursive)
        {
            int i = 0;
            if (!IsNodeNameNew("Copy of " + proposed, parentNode, recursive))
            {
                for (i = 2; i < 10000; i++)
                {
                    if (
                        IsNodeNameNew("Copy " + i + " of " + proposed, parentNode, recursive))
                        break;
                }
            }
            if (i == 0)
                proposed = "Copy of " + proposed;
            else
                proposed = "Copy " + i + " of " + proposed;

            return proposed;
        }

        public string NewNodeName(string proposed, TreeNode parentNode, bool recursive)
        {
            return NameManager.GetNewName(NamingElementType.TreeNode, proposed, null);
            /*for (int i = 1; i < 100000; i++)
            {
                if (IsNodeNameNew(proposed + i, parentNode, recursive))
                    return proposed + i;
            }
            return proposed;*/
        }

        public TreeNode GetChildInWholeTree(String name, TreeNode parent)
        {
            if (parent == null)
            {
                if (Nodes.Count > 0)
                    parent = Nodes[0];
                else
                    return null;
            }
            TreeNode result = null;

            foreach (TreeNode root in parent.Nodes)
            {
                int index = root.Name.IndexOf('.');

                result = root.Name.Substring(0, index > 0 ? index : root.Name.Length).ToLower().Equals(name.ToLower())
                             ? root
                             : GetChildInWholeTree(name, root);
                if (result != null)
                    return result;
            }
            return result;
        }

        public TreeNode GetChildInWholeTree(Guid guid, TreeNode parent)
        {
            if (parent == null)
                parent = ProjectExplorer.XmlTreeNodeType.Project.Instance.Node;
            TreeNode result = null;


            var ft = parent.Tag as FarinehType;
            if (ft != null && ft.Guid == guid)
                return parent;
            foreach (TreeNode node in parent.Nodes)
            {
                result = GetChildInWholeTree(guid, node);
                if (result != null)
                    return result;
            }
            return result;
        }

        public bool IsNodeNameNew(string name, TreeNode parent, bool recursive)
        {
            if (parent == null)
                return true;

            return !NameManager.ElementNameExists(name, parent);
            /*foreach (TreeNode node in parent.Nodes)
            {
                if (node.Text.Trim().Split(Convert.ToChar("."))[0].ToLower() ==
                    name.Trim().Split(Convert.ToChar("."))[0].ToLower())
                    return false;
                if (recursive && !IsNodeNameNew(name, node, true))
                    return false;
            }

            foreach (ShowHideDataType node in ExcludedNodes)
            {
                if (node.Node.Text.Trim().Split(Convert.ToChar("."))[0].ToLower() ==
                    name.Trim().Split(Convert.ToChar("."))[0].ToLower())
                    return false;
            }
            return true;*/
        }

        public ImageList PrimaryImageList
        {
            get { return primaryList; }
            set
            {
                primaryList = value;
                if (secondaryList != null && primaryList != null)
                {
                    ImageList = GetCrossProduct(secondaryList, primaryList);
                }
            }
        }

        public ImageList SecondaryImageList
        {
            get { return secondaryList; }
            set
            {
                secondaryList = value;               
                if (secondaryList != null && primaryList != null)
                {
                    ImageList = GetCrossProduct(secondaryList, primaryList);
                }
            }
        }

        public ProjectTreeNameManager NameManager { get; set; }
        private static ImageList GetCrossProduct(ImageList list1, ImageList list2)
        {
            var list = new ImageList
            {
                ImageSize =
                    new Size(list1.ImageSize.Width + list2.ImageSize.Width, list1.ImageSize.Height)
            };
            int i = 0;
            foreach (Image image1 in list1.Images)
            {
                int j = 0;
                foreach (Image image2 in list2.Images)
                {
                    list.Images.Add(MergeImages(new Bitmap(image1), new Bitmap(image2)));
                    int index = i * list2.Images.Count + j;
                    list.Images.SetKeyName(index, list1.Images.Keys[i] + "#" + list2.Images.Keys[j]);
                    j++;
                }
                i++;
            }
            return list;
        }

        private static Bitmap MergeImages(Bitmap image1, Bitmap image2)
        {
            int widthImage1 = image1.Width;
            int widthImage2 = image2.Width;
            int heightImage1 = image1.Height;
            int heightImage2 = image2.Height;
            int widthNewImage = widthImage1 + widthImage2;
            int heightNewImage = min(heightImage1, heightImage2);
            var newImage = new Bitmap(widthNewImage, heightNewImage);
            for (int i = 0; i < heightNewImage; i++)
            {
                for (int j = 0; j < widthImage1; j++)
                {
                    newImage.SetPixel(j, i, image1.GetPixel(j, i));
                }
                for (int j = widthImage1; j < widthNewImage; j++)
                {
                    newImage.SetPixel(j, i, image2.GetPixel(j - widthImage1, i));
                }
            }
            return newImage;
        }

        private static int min(int x1, int x2)
        {
            if (x1 <= x2)
            {
                return x1;
            }
            return x2;
        }

#endregion

#region Methods

        public void NextUndo()
        {
            stack.Undo();
        }

        public void NextRedo()
        {
            stack.Redo();
        }

        public void AddAction(IUndoRedoAction undoRedoAction)
        {
            stack.PushAction(undoRedoAction);
#if TestScript
            EditorScriptManager.Instance.AddScriptObject(undoRedoAction, this);
#endif
        }

        public void ResetStack()
        {
            stack.ClearStack();
        }

        public Hashtable TreeNodeTypes
        {
            get { return treeNodeTypes; }
        }

        public bool Active
        {
            get { return stack.Active; }
            set { stack.Active = value; }
        }

        public TreeNode LastRenamedNode { get; set; }
        private static XmlReader GetDtdEnabledXmlReader(string filePath)
        {
            var settings = new XmlReaderSettings { ProhibitDtd = false, ValidationType = ValidationType.None };
            return XmlReader.Create(filePath, settings);
        }

        private void SetTagsToNull(TreeNode node)
        {
            foreach (TreeNode treeNode in node.Nodes)
            {
                SetTagsToNull(treeNode);
            }
            if(node.Tag is FarinehType)
                MainManager.FarinehInstances.Add(node.Tag as FarinehType);
            node.Tag = null;
        }


        public void ResetTree()
        {
            MainManager.FarinehInstances.Clear();
            if (Nodes.Count > 0)
                SetTagsToNull(Nodes[0]);
            Nodes.Clear();
            ResetStack();
            NameManager.ClearAll();
        }

        public void LoadTreeNodeTypes(string xmlFilePath)
        {
            treeNodeTypes.Clear();
            XmlReader reader = GetDtdEnabledXmlReader(xmlFilePath);
            var document = new XmlDocument();

            document.Load(reader);
            reader.Close();
            LoadTreeNodeTypes(document, xmlFilePath);
        }

        private void LoadTreeNodeTypes(XmlDocument document, string filePath)
        {
            var types = document.GetElementsByTagName("tree-node-types")[0];
            foreach (XmlElement type in types)
            {
                string typeName = type.GetAttribute("name");

                if (treeNodeTypes[typeName] != null) // type already exists 
                {
                    throw new DataException(
                        string.Format("Multiple tree-node-type elements with name '{0}' in file '{1}'.",
                                      typeName, filePath));
                }

                var xmlTreeNodeType = new XmlTreeNodeType(typeName)
                {
                    Icon = type.GetAttribute("icon"),
                    Delete = type.GetAttribute("delete"),
                    Save = type.GetAttribute("save"),
                    Rename = type.GetAttribute("rename"),
                    OnDelete = type.GetAttribute("OnDelete")
                };
                var elements = type.GetElementsByTagName("class");
                if (elements.Count != 0)
                {
                    xmlTreeNodeType.ClassName = elements[0].InnerText;
                }

                var childTypes = type.GetElementsByTagName("child-type");
                foreach (XmlElement childType in childTypes)
                {
                    string childTypeName = childType.InnerText.Trim();
                    var childTypeSpec = new ChildTypeSpec(childTypeName)
                    {
                        Drop = childType.GetAttribute("drop"),
                        Add = childType.GetAttribute("add"),
                        Availability = childType.GetAttribute("availability")
                    };
                    if (xmlTreeNodeType.ChildTypes[childTypeName] != null)
                    {
                        throw new DataException(
                            string.Format(
                                "Multiple child-type elements with name '{0}' in tree-node-type named '{1}' of file '{2}'.",
                                childTypeName, typeName, filePath));
                    }
                    xmlTreeNodeType.ChildTypes[childTypeName] = childTypeSpec;
                }

                treeNodeTypes[typeName] = xmlTreeNodeType;
                if (typeName == "root")
                {
                    rootTreeNodeType = xmlTreeNodeType;
                }
            }
        }
        public void ReloadNode(XmlTreeNode node)
        {

        }

        public void ClearOnCloseProject()
        {
            MainManager.WriteInfo("GuidOnDal_FarinehTypes.Count = " + GuidOnDal_FarinehTypes.Count);
            MainManager.WriteInfo("GuidOnDal_BNodes.Count = " + GuidOnDal_FarinehTypes.Count);
            GuidOnDal_FarinehTypes.Clear();
            draggedItems.Clear();
            this.Nodes.Clear();
        }

        internal Dictionary<string, FarinehType> GuidOnDal_FarinehTypes = new Dictionary<string, FarinehType>();




        public XmlTreeNode FindNodeByType(string typeName, TreeNode parent = null)
        {
            if (parent == null)
            {
                if (Nodes.Count == 0) return null;
                parent = Nodes[0];
            }

            if (parent is XmlTreeNode xmlNode && xmlNode.Type?.Name == typeName)
                return xmlNode;

            foreach (TreeNode child in parent.Nodes)
            {
                var result = FindNodeByType(typeName, child);
                if (result != null) return result;
            }
            return null;
        }



        public void LoadTreeNodes(string path)
        {
            MainManager.WriteInfo("LoadTreeNodes Start:");

            try
            {
                XmlTreeView.Instance.GuidOnDal_FarinehTypes = new Dictionary<string, FarinehType>();
                var reader = GetDtdEnabledXmlReader(path);
                var document = new XmlDocument();
                document.Load(reader);
                reader.Close();
                ResetTree();
                var nodes = document.GetElementsByTagName("tree-nodes")[0];
                MainManager.IsLargeProject = false;

                GetSkipLoadZones(nodes);
                GetSkipLoadFiles(nodes);
                if(MainManager.ShouldCancelLoad)
                    return;
                foreach (XmlElement node in nodes)
                {
                    AddNonInteractiveToTreeNode(node, null, true);
                    Application.DoEvents();
                }
                var projectNode = FindNodeByType("Project");
                if (projectNode != null && projectNode.Tag is ProjectNode)
                {
                    ProjectNode.Instance = (ProjectNode)projectNode.Tag;
                }
                MainManager.WriteInfo("LoadTreeNodes Done!");

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private static void GetSkipLoadZones(XmlNode nodes)
        {
#if !Debug
            return;
#endif
            MainManager.SkipLoadZones.Clear();
            MainManager.SkipLoadList.Clear();
            var frmUserSelectLoad = new FrmUserSelectLoad();
            frmUserSelectLoad.FillTreeViewLoadZone(nodes);
            if (frmUserSelectLoad.TotalZoneCount > 1 /*&& frmUserSelectLoad.ShowDialog() == DialogResult.OK*/)
            {
                frmUserSelectLoad.ShowDialog();
                if (MainManager.ShouldCancelLoad)
                    return;
                MainManager.SkipLoadZones.AddRange(frmUserSelectLoad.SkipNodeNames);
                foreach (var skip in MainManager.SkipLoadZones)
                {
                    MainManager.SkipLoadList.Add(@"Control Strategies\" + skip);
                }
                foreach (var skipSchedule in frmUserSelectLoad.SkipSchedules)
                {
                    MainManager.SkipLoadList.Add(@"Schedules\" + skipSchedule);
                }
            }
        }

        private static void GetSkipLoadFiles(XmlNode nodes)
        {
#if !Debug
            return;
#endif
            return;
            MainManager.SkipLoadList.Clear();
            var csFolderPath = Path.Combine(MainManager.CurrentProject.PCEPath, "Control Strategies");
            if(!Directory.Exists(csFolderPath))
                return;
            var allFiles = Directory.GetFiles(csFolderPath, "*.pou", SearchOption.AllDirectories);
            double size = 0;
            foreach (string allFile in allFiles)
            {
                var fileInfo = new FileInfo(allFile);
                size += fileInfo.Length;
            }
            //Size in KB
            size /= 1024;

            //Size in MB
            size /= 1024;
            if (PreferenceAppSettings.OptimizeProjectFiles)
                size *= 10;
            if (size > 60)
            {
                var frmUserSelectLoad = new FrmUserSelectLoad();
                frmUserSelectLoad.FillTreeViewLoadList(nodes);

#if Farineh
                if (frmUserSelectLoad.TotalNodesCount > 5 && frmUserSelectLoad.ShowDialog() == DialogResult.OK)
                {
                    MainManager.SkipLoadList.AddRange(frmUserSelectLoad.SkipNodeNames);
                }
#endif
                MainManager.IsLargeProject = true;
            }
        }

        public XmlTreeNode AddNonInteractiveToTreeNode(XmlTreeNode child, XmlTreeNode parent, XmlTreeViewActionType action, XmlElement xmlElement)
        {
            try
            {
                var cancelArgs =
                    new XmlTreeViewBeforeDoAction(false, action, child.Type, child.Text, parent, (XmlTreeNode)child.Parent,
                                                   parent, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
                parent.Nodes.Add(child);
                var args = new XmlTreeViewAfterDoAction(action, child, (XmlTreeNode)child.Parent);
                if (args.XmlElement == null)
                    args.XmlElement = xmlElement;
                OnAfterAdd(args);
                NameManager.AddElement(child);
                return parent;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }


        public XmlTreeNode AddNonInteractiveToTreeNode(XmlTreeNode child, XmlTreeNode parent, XmlTreeViewActionType action)
        {
            try
            {
                var cancelArgs =
                    new XmlTreeViewBeforeDoAction(false, action, child.Type, child.Text, parent, (XmlTreeNode)child.Parent,
                                                   parent, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
                parent.Nodes.Add(child);
                var args = new XmlTreeViewAfterDoAction(action, child, (XmlTreeNode)child.Parent);
                OnAfterAdd(args);
                NameManager.AddElement(child);
                return parent;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public XmlTreeNode AddNonInteractiveToTreeNode(XmlElement element, XmlTreeNode parent, bool recursiveAdd)
        {
            string typeName = element.GetAttribute("type");
            var c = element.GetAttribute("caption");
            string caption =c;

          
            string icon = element.GetAttribute("icon");

            var cancelArgs =
                new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddXml,
                     (XmlTreeNodeType)treeNodeTypes[typeName], caption,
                     parent, null, null, element);
            OnBeforeAdd(cancelArgs);
            if (cancelArgs.Cancel)
            {
                return null;
            }

            var node = AddTreeNode(typeName, caption, icon, null, parent);
            if (node == null)
            {
                MainManager.WriteError("Failed to add node of type \"" + typeName + "\" (Caption=" + caption + "\"");
            }     

            var args =
                new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddXml, node, element, element.OwnerDocument);
            try
            {
                //    if (node.Parent!=null) //KE880614
                OnAfterAdd(args);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            var path = "";
            if(node.Parent != null)
                path = node.FullPath.Replace("Project\\", "");
            

            if (recursiveAdd)
            {
                foreach (XmlElement childElement in element.ChildNodes)
                {
                    try
                    {
                        if (childElement.Name.Equals("tree-node"))
                        {
                            AddNonInteractiveToTreeNode(childElement, node, recursiveAdd);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }

            return node;
        }

        private XmlTreeNode AddTreeNode(string typeName, string caption, string icon, Object tag, XmlTreeNode parent)
        {
            XmlTreeNode childTreeNode = null;
            try
            {
                if (treeNodeTypes.Count == 0) // type consistency checking = off
                {
                    childTreeNode = new XmlTreeNode(caption, null) { Name = caption, PrimaryImageKey = icon, Tag = tag };
                    if (parent == null)
                        Nodes.Add(childTreeNode);
                    else
                        parent.Nodes.Add(childTreeNode);
                }
                else // type consistency checking = on
                {
                    var treeNodeType = (XmlTreeNodeType)treeNodeTypes[typeName];
                    if (treeNodeType == null) // type of the node is not defined
                    {
                        throw new DataException(
                            string.Format("Undefined tree node type '{0}'.", typeName));
                    }
                    var ico = ((string.IsNullOrEmpty(icon)) ? treeNodeType.Icon : icon);
                    childTreeNode = new XmlTreeNode(caption, treeNodeType)
                    {
                        Name = caption,
                        PrimaryImageKey = ico,
                        Tag = tag
                    };
                    if (parent == null) // child node should be added to the root of the TreeView 
                    {
                        if (rootTreeNodeType == null)
                        {
                            throw new DataException("Tree node type 'root' is not defined.");
                        }
                        if (rootTreeNodeType.ChildTypes[typeName] == null)
                        {
                            throw new DataException(
                                string.Format("A node of type '{0}' cannot be a child of type 'root'.", typeName));
                        }
                        Nodes.Add(childTreeNode);
                    }
                    else // child node should be added to children list of its parent
                    {
                        if (parent.Type.ChildTypes[typeName] == null)
                        {
                            throw new DataException(
                                string.Format("A node of type '{0}' cannot be a child of type '{1}'.", typeName,
                                              parent.Type.Name));
                        }
                        AddChildToParentNode(parent, childTreeNode);
                        //    childTreeNode.Parent = parent;
                    }
                }
                NameManager.AddElement(childTreeNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError("AddTreeNode: ParentNode=\"" + (parent != null ? parent.Text : "") + "\", ChildNode= \" " + caption + "\"", e);
            }
            return childTreeNode;
        }

        public void AddChildToParentNode(XmlTreeNode parent, XmlTreeNode childTreeNode)
        {
            if (MainManager.NewThread || MainManager.MainPage.InvokeRequired)
            {
                Invoke(new AddNewTheread(AddChildToParent),
                       new object[] {parent, childTreeNode});
            }
            else
                parent.Nodes.Add(childTreeNode);
        }

        private delegate void AddNewTheread(TreeNode parent,TreeNode child);
        private void AddChildToParent(TreeNode parent,TreeNode child)
        {
            parent.Nodes.Add(child);
        }

        public XmlTreeNode AddTreeNode(XmlTreeNode previousNode, XmlTreeNode parent, bool duplicate,
                                       XmlTreeViewActionType action, bool undoRedoOption)
        {
            XmlTreeViewAfterDoAction args;

            if (!duplicate)
            {
                XmlTreeNode previousParent = null;
                if (parent == null)
                {
                    Nodes.Add(previousNode);
                }
                else
                {
                    previousParent = (XmlTreeNode)previousNode.Parent;
                    previousNode.Remove();
                    parent.Nodes.Add(previousNode);
                }

                if (undoRedoOption)
                {
                    AddAction(CreateUndoRedoAction(action, previousNode, previousParent, null));
                }

                args = new XmlTreeViewAfterDoAction(action, previousNode, previousParent);
                if (action == XmlTreeViewActionType.AddDragDropMove)
                {
                    XmlNode element = GetXmlElementFromFarinehType(previousNode);
                    if (element != null)
                        args.XmlElement = element as XmlElement;
                }
                OnAfterAdd(args);

                NameManager.AddElement(previousNode);
                return previousNode;
            }

            var duplicatedNode =
                AddTreeNode(previousNode.Type.Name, previousNode.Text, previousNode.Type.Icon, null, parent);

            if (undoRedoOption)
            {
                AddAction(CreateUndoRedoAction(action, duplicatedNode, null, null));
            }

            args = new XmlTreeViewAfterDoAction(action, duplicatedNode, (XmlTreeNode)previousNode.Parent);
            if (action == XmlTreeViewActionType.AddDragDropCopy)
            {
                args.DraggedNode = previousNode;
            }
            OnAfterAdd(args);

            foreach (XmlTreeNode child in previousNode.Nodes)
            {
                var cancelArgs =
                    new XmlTreeViewBeforeDoAction(false, action, child.Type, child.Text,
                                                   (XmlTreeNode)child.Parent, child, duplicatedNode, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    continue;
                }

                AddTreeNode(child, duplicatedNode, duplicate, action, false);
            }

            return duplicatedNode;
        }

        private XmlNode GetXmlElementFromFarinehType(XmlTreeNode previousNode)
        {
            if (previousNode.Tag == null)
                return null;
            return ((FarinehType)previousNode.Tag).GetXmlNodeWithGuid();

            //string treeFilePath = MainManager.CurrentProject.PCEPath +  MainManager.CurrentProject.Name + ".Tree";
            //var document = new XmlDocument();
            //document.Load(treeFilePath);
            //string guid = (previousNode.Tag as FarinehType).Guid.ToString();

            //return document.SelectSingleNode(string.Format("//tree-node [@guid= '{0}']",guid));
        }


        private IUndoRedoAction CreateUndoRedoAction(XmlTreeViewActionType action, XmlTreeNode node, XmlTreeNode moveSource,
                                                     string previousName)
        {
            return CreateUndoRedoAction(action, node, moveSource, previousName, this);
        }


        private IUndoRedoAction CreateUndoRedoAction(XmlTreeViewActionType action, XmlTreeNode node, XmlTreeNode moveSource,
                                                     string previousName, IUndoable ownerEditor)
        {
            switch (action)
            {
                case XmlTreeViewActionType.AddInteractive:
                case XmlTreeViewActionType.AddDragDropCopy:
                case XmlTreeViewActionType.AddExternal:
                    return new TreeAddAction(stack, ownerEditor, this, node, (XmlTreeNode) node.Parent);
                case XmlTreeViewActionType.AddDragDropMove:
                    return new TreeMoveAction(stack, this, node, moveSource);

                case XmlTreeViewActionType.DeleteInteractive:
                    return new TreeDeleteAction(stack,ownerEditor, this, node, (XmlTreeNode)node.Parent);

                case XmlTreeViewActionType.Rename:
                    return new TreeNodeRenameAction(stack, this, node, previousName);

                default:
                    return null;
            }
        }


        public XmlTreeNode AddNonInteractiveToTreeNode(string type, string caption, string icon, object tag, XmlTreeNode parent,
                                           bool undoRedoOption, bool callBeforeAdd, CompositeUndoRedoAction compositeUndoRedoAction)
        {
            if (callBeforeAdd)
            {
                var cancelArgs = new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddExternal,
                     (XmlTreeNodeType)treeNodeTypes[type], caption,
                     parent, null, null, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
            }

            var addedNode = AddTreeNode(type, caption, icon, tag, parent);
            if (undoRedoOption)
            {
                var action = CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, addedNode, null, null);
                compositeUndoRedoAction.AddAction(action);
                AddAction(compositeUndoRedoAction);
            }

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddExternal, addedNode);
            args.UndoRedoAction = compositeUndoRedoAction;
            OnAfterAdd(args);

            return addedNode;
        }

        public XmlTreeNode AddNonInteractiveToTreeNode(string type, string caption, string icon, object tag, XmlTreeNode parent,
                                               bool undoRedoOption, bool callBeforeAdd)
        {
            if (callBeforeAdd)
            {
                var cancelArgs = new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddExternal,
                     (XmlTreeNodeType)treeNodeTypes[type], caption,
                     parent, null, null, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
            }

            var addedNode = AddTreeNode(type, caption, icon, tag, parent);
            if (undoRedoOption)
            {
                AddAction(CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, addedNode, null, null));
            }

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddExternal, addedNode);
            OnAfterAdd(args);

            return addedNode;
        }

        public XmlTreeNode AddInteractiveToTreeNode(string type, string caption, string icon, object tag, XmlTreeNode parent,
                                      bool undoRedoOption, bool callBeforeAdd)
        {
            return AddInteractiveToTreeNode(type, caption, icon, tag, parent,
                                            undoRedoOption, callBeforeAdd, null, null);
        }

        public XmlTreeNode AddInteractiveToTreeNode(string type, string caption, string icon, object tag, XmlTreeNode parent,
                                              bool undoRedoOption, bool callBeforeAdd, CompositeUndoRedoAction compositeUndoRedoAction, IUndoable ownerEditor )
        {
            if (callBeforeAdd)
            {
                var cancelArgs = new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddXml,
                     (XmlTreeNodeType)treeNodeTypes[type], caption,
                     parent, null, null, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
            }

            var addedNode = AddTreeNode(type, caption, icon, tag, parent);
            if (undoRedoOption)
            {
                
                if(compositeUndoRedoAction != null && ownerEditor != null)
                {
                    var action = CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, addedNode, null, null, ownerEditor);
                    var dependentAction = new DependentUndoRedoAction(ownerEditor, this, action);
                    if (action is SingleUndoRedoAction)
                        (action as SingleUndoRedoAction).IsDependent = true;
                    compositeUndoRedoAction.AddAction(dependentAction);
                    AddAction(action);
                }
                else
                    AddAction(CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, addedNode, null, null));
            }

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddInteractive, addedNode);
            OnAfterAdd(args);

            return addedNode;
        }


        public XmlTreeNode AddNonInteractiveToTreeNode(string type, string caption, string icon, object tag, XmlTreeNode parent,
                                               bool undoRedoOption, bool callBeforeAdd, XmlElement xmlElement)
        {
            if (callBeforeAdd)
            {
                var cancelArgs = new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddExternal,
                     (XmlTreeNodeType)treeNodeTypes[type], caption,
                     parent, null, null, null);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }
            }

            var addedNode = AddTreeNode(type, caption, icon, tag, parent);
            if (undoRedoOption)
            {
                AddAction(CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, addedNode, null, null));
            }

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddExternal, addedNode);
            if (xmlElement != null)
                args.XmlElement = xmlElement;
            OnAfterAdd(args);

            return addedNode;
        }

        public XmlTreeNode DeleteTreeNode(TreeNode node)
        {
            if (node == null)
            {
                throw new DataException("Parameter of method DeleteTreeNode(XmlTreeNode node) is null.");
            }
            if (node.Parent == null)
            {
                Nodes.Remove(node);
                return null;
            }
            var parent = (XmlTreeNode)node.Parent;
            node.Remove();
            NameManager.RemoveElement(node);
            return parent;
        }

        //public XmlTreeNode DeleteNonInteractive1(XmlTreeNode node, bool undoRedoOption, bool recursiveDelete, XmlTreeViewActionType action)
        //{
        //    return DeleteNonInteractive(node, undoRedoOption, recursiveDelete);
        //}
        //public void ExternalDeleteTreeNode(XmlTreeNode node, bool undoRedoOption, bool recursiveDelete, TreeCompositeUndoRedoAction compositeDeleteAction, XmlTreeViewActionType action)
        //{
        //    return DeleteTreeNode(node, undoRedoOption, recursiveDelete, false, compositeDeleteAction, action, false);
        //}

        public XmlTreeNode DeleteInteractive(XmlTreeNode node, bool recursiveDelete,  TreeCompositeUndoRedoAction compositeDeleteAction)
        {
            return DeleteTreeNode(node, true, recursiveDelete, true, compositeDeleteAction, XmlTreeViewActionType.DeleteInteractive, false);
        }

        public XmlTreeNode DeleteNonInteractive(XmlTreeNode node, bool recursiveDelete)
        {
            return DeleteTreeNode(node, false, recursiveDelete, true, null, XmlTreeViewActionType.DeleteNonInteractive, false);
        }
    
        internal XmlTreeNode DeleteTreeNode(XmlTreeNode node, bool isInteractive, bool recursiveDelete,
                                                   bool rootCall, TreeCompositeUndoRedoAction compositeDeleteAction,
                                                   XmlTreeViewActionType action, bool showConfirmation)
        {
            try
            {
                addEvent2EwsLogger(this, node.Type.Name, node.Text, false);
                
                var cancelArgs = new XmlTreeViewBeforeDoAction(false, action, node, compositeDeleteAction) { ShowConfirmation = showConfirmation };
                OnBeforeDelete(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }

                if (recursiveDelete && node.Type.PropagateOnDelete())
                {
                    var children = new List<TreeNode>();
                    foreach (TreeNode child in node.Nodes)
                    {
                        children.Add(child);
                    }
                    foreach (XmlTreeNode child in children)
                    {
                        DeleteTreeNode(child, isInteractive, recursiveDelete, false, compositeDeleteAction, action, false);
                    }
                }

                if (isInteractive && compositeDeleteAction != null)
                {
                    compositeDeleteAction.AddAction(CreateUndoRedoAction(XmlTreeViewActionType.DeleteInteractive, node,
                                                                         null, null));
                    if (rootCall)
                    {
                        AddAction(compositeDeleteAction);
                    }
                }

                var parentBeforeDelete = DeleteTreeNode(node);
                var args = new XmlTreeViewAfterDoAction(action, node, parentBeforeDelete);
                args.UndoRedoAction = compositeDeleteAction;
                OnAfterDelete(args);
                NameManager.RemoveElement(node);
                return parentBeforeDelete;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return null;
            }
        }

        public bool ExternalRenameTreeNode(XmlTreeNode node, string newCaption, TreeCompositeUndoRedoAction compositeUndoRedoAction)
        {

#region Amin

            var farinehType = node.Tag as FarinehType;
            string oldRelativePath = node.Text;
            string newRelativePath = newCaption;

#endregion

            var cancelArgs =
                new XmlTreeViewBeforeDoAction(false, XmlTreeViewActionType.Rename, node, newCaption);
            OnBeforeRename(cancelArgs);
            if (cancelArgs.Cancel)
            {
                return false;
            }

            string previousLabel = node.Text;
            farinehType.NameAndNodeText = newCaption;

            var action = CreateUndoRedoAction(XmlTreeViewActionType.Rename, node, null, previousLabel);
            compositeUndoRedoAction.AddAction(action);

            
            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.Rename, node, previousLabel);
            args.UndoRedoAction = compositeUndoRedoAction;
            OnAfterRename(args);

       

            NameManager.RenameElement(NamingElementType.TreeNode, previousLabel, newCaption, node);
            return true;
        }

        public bool ExternalRenameTreeNode(XmlTreeNode node, string newCaption, bool undoRedoOption)
        {

#region Amin

            var farinehType = node.Tag as FarinehType;
           
            string oldRelativePath = node.Text;
            string newRelativePath = newCaption;

#endregion

            var cancelArgs =
                new XmlTreeViewBeforeDoAction(false, XmlTreeViewActionType.Rename, node, newCaption);
            OnBeforeRename(cancelArgs);
            if (cancelArgs.Cancel)
            {
                return false;
            }

            string previousLabel = node.Text;
            farinehType.NameAndNodeText = newCaption;

            if (undoRedoOption)
            {
                AddAction(CreateUndoRedoAction(XmlTreeViewActionType.Rename, node, null, previousLabel));
            }

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.Rename, node, previousLabel);
            OnAfterRename(args);


            NameManager.RenameElement(NamingElementType.TreeNode, previousLabel, newCaption, node);
            return true;
        }

        public void SaveTreeNodes(string fileName)
        {
            if (Nodes.Count == 0)
            {
                return;
            }

            const string dtdFilePath = "tree-nodes.dtd";
            if (UndoManager.ContainsActionOfType(ActionType.logicalAction) ||
                UndoManager.ContainsActionOfType(ActionType.forceSaveAction) || !((ProjectTreeUndoRedoStack)UndoManager).IsSaved())
                SaveTreeNodes(fileName, dtdFilePath, "1.0", "utf-8");
        }

        public void SaveTreeNodes(string outFilePath, string dtdPath, string xmlVersion, string encoding)
        {
            try
            {
                var document = CreateXmlDocumentFromTreeView(xmlVersion, encoding);
                var attributes = File.GetAttributes(outFilePath);
                if ((attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    File.SetAttributes(outFilePath, FileAttributes.Normal);
                document.Save(outFilePath);
                var treeUndoManager = (ProjectTreeUndoRedoStack)UndoManager;
                for (int i = 0; i < treeUndoManager.renameActions.Count; i++)
                {
                    var action = treeUndoManager.renameActions[i];
                    var pou = action.Pou;
                    if (pou != null) //KE
                        pou.RenamePou(((PouFarinehType)action.RenamedNode.Tag).ParentPathAfterLatestSave);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void ClearUndoRedoList()
        {
            UndoManager.ClearStack();
        }

        private XmlDocument CreateXmlDocumentFromTreeView(string xmlVersion, string encoding)
        {
            var document = new XmlDocument();
            try
            {
                var declaration = document.CreateXmlDeclaration(xmlVersion, encoding, null);
                document.AppendChild(declaration);

                var docType = document.CreateDocumentType("tree-nodes", null, null /*dtdPath*/, null);
                document.AppendChild(docType);

                var treeNodesRoot = document.CreateElement("tree-nodes");
                document.AppendChild(treeNodesRoot);

                foreach (XmlTreeNode node in Nodes)
                {
                    try
                    {
                        var xmlElement = CreateXmlElement(document, node);
                        if (node.Type.SaveAllowed())
                            treeNodesRoot.AppendChild(xmlElement);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                //                XmlElement smartObjectsRoot = document.CreateElement("smartObjects");
                //                foreach(string manIdDevId in BlockDepository.Instance.ManIdDevIdToFBList.Keys)
                //                {
                //                    POUCollection blocks = (POUCollection)BlockDepository.Instance.ManIdDevIdToFBList[manIdDevId];
                //                    foreach(PouBase pouBase in blocks)
                //                        if (!string.IsNullOrEmpty(pouBase.SmartGuidOnDal))
                //                        {
                //                            XmlElement smartObjectNode = document.CreateElement("smartObject");
                //                            XmlHandler.AddAttribute(document, smartObjectNode, "ManIdDevId", manIdDevId);
                //                            XmlHandler.AddAttribute(document, smartObjectNode, "DDItemId", pouBase.DDItemID.ToString());
                //                            XmlHandler.AddAttribute(document, smartObjectNode, "SmartGuildOnDal", pouBase.SmartGuidOnDal);
                // 
                //                            smartObjectsRoot.AppendChild(smartObjectNode);
                //                        }
                //                }
                //                treeNodesRoot.AppendChild(smartObjectsRoot);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return document;
        }

        private XmlElement CreateXmlElement(XmlDocument document, XmlTreeNode xmlTreeNode)
        {
            var beforeSaveEventargs =
                new XmlTreeViewBeforeDoAction(false, XmlTreeViewActionType.Save, xmlTreeNode, new TreeCompositeUndoRedoAction());
            OnBeforeSave(beforeSaveEventargs);
            if (beforeSaveEventargs.Cancel)
                return null;

            const string name = "tree-node";
            string caption = xmlTreeNode.Text;
            string type = xmlTreeNode.Type.Name;

            var xmlRoot = document.CreateElement(name);
            xmlRoot.SetAttribute("caption", caption);
            xmlRoot.SetAttribute("type", type);

            var afterSaveEventArgs =
                new XmlTreeViewAfterDoAction((XmlTreeViewActionType.Save), xmlTreeNode, xmlRoot, document);
            OnAfterSave(afterSaveEventArgs);

            //            if (!(xmlTreeNode.Tag is PouFarinehType) || !((PouFarinehType)xmlTreeNode.Tag).SelfSavesChildren)
            foreach (XmlTreeNode child in xmlTreeNode.Nodes)
            {
                XmlElement xmlChild = CreateXmlElement(document, child);
                if (xmlChild != null && child.Type.SaveAllowed())
                {
                    xmlRoot.AppendChild(xmlChild);
                }
            }

            return xmlRoot;
        }

        public bool IsAddPossible(XmlTreeNode child, XmlTreeNode parent)
        {
            string typeName = child.Type.Name;
            var treeNodeType = (XmlTreeNodeType)treeNodeTypes[typeName];
            if (treeNodeType == null) // child type is not defined
                return false;

            if (parent == null)
            {
                if (rootTreeNodeType == null)
                {
                    return false;
                }
                if (rootTreeNodeType.ChildTypes[typeName] == null)
                {
                    return false;
                }
            }
            else
            {
                if (parent.Type.ChildTypes[typeName] == null)
                {
                    return false;
                }
            }
            return true;
        }

        private static bool IsGrandChild(TreeNode node, TreeNode parent)
        {
            if (parent == node)
            {
                return true;
            }
            foreach (TreeNode child in parent.Nodes)
            {
                if (IsGrandChild(node, child))
                {
                    return true;
                }
            }
            return false;
        }       

        private void DragScroll()
        {
            // Set a constant to define the autoscroll region
            const Single scrollRegion = 20;

            const int WM_HSCROLL = 0x114;
            const int WM_VSCROLL = 0x115; // vertical scroll
            const int SB_LINEUP = 1; // scroll up
            const int SB_LINEDOWN = 0; // scroll down
            const int SB_LINERIGHT = 1; // scroll right
            const int SB_LINELEFT = 0; // scroll left

            // See where the cursor is
            Point point = PointToClient(Cursor.Position);

            // See if we need to scroll up or down
            if ((point.Y + scrollRegion) > Height)
            {
                // Call the API to scroll down
                SendMessage(Handle, WM_VSCROLL, SB_LINEUP, 0);
            }
            else if (point.Y < (Top + scrollRegion))
            {
                // Call the API to scroll up
                SendMessage(Handle, WM_VSCROLL, SB_LINEDOWN, 0);
            }

            // See if we need to scroll right or left
            if (point.X + scrollRegion > Width)
            {
                // Call the API to scroll right
                SendMessage(Handle, WM_HSCROLL, SB_LINERIGHT, 0);
            }
            else if (point.X < Top + scrollRegion)
            {
                // Call the API to scroll left
                SendMessage(Handle, WM_HSCROLL, SB_LINELEFT, 0);
            }
        }

        public TreeNode GetChild(TreeNode parent, string name)
        {
            if (parent != null)
            {
                foreach (TreeNode child in parent.Nodes)
                {
                    if (child.Text == name)
                    {
                        return child;
                    }
                }
            }
            else
            {
                foreach (TreeNode child in Nodes)
                {
                    if (child.Text == name)
                    {
                        return child;
                    }
                }
            }
            return null;
        }

#endregion

#region Event Handlers

        private void treeView_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label == null || e.Label.Trim() == "" || SelectedNode.Text.Trim() == e.Label.Trim())
            {
                e.CancelEdit = true;
                return;
            }
            TreeCompositeUndoRedoAction treeCompositeUndoRedoAction = new TreeCompositeUndoRedoAction();
            string oldName = SelectedNode.Text;
            bool success = ExternalRenameTreeNode(SelectedNode, e.Label, treeCompositeUndoRedoAction);
            //if(success)
            //{
            //    if (SelectedNode.Tag is DeviceFarinehType)
            //    {
            //    }
            //    else if (SelectedNode.Tag is ControlStrategy)
            //    {
            //       // ScheduleCollection.Instance.RenameCsSchedule(oldName, e.Label, treeCompositeUndoRedoAction);
            //    }
            //    //else if (SelectedNode.Tag is Standard1131PouFarinehType)
            //    //{
            //    //    ScheduleCollection.Instance.RenameScheduleItem(oldName, e.Label);
            //    //}
            //}

            if (!success)
            {
                e.CancelEdit = true;
               
            }
            if(treeCompositeUndoRedoAction.Actions.Count> 0 )
                AddAction(treeCompositeUndoRedoAction);
        }

        private void treeView_BeforeLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (!treeEnabled || !SelectedNode.Type.RenameAllowed())
            {
                e.CancelEdit = true;
            }
        }

        private void treeView_DragDrop(object sender, DragEventArgs e)
        {
            currentDragDropEffect = (e.KeyState & 4) == 4 ? DragDropEffects.Copy : DragDropEffects.Move;
            Point targetPoint = PointToClient(new Point(e.X, e.Y));
            var targetNode = (XmlTreeNode)GetNodeAt(targetPoint);

            if (!multiSelectSupported)
            {
                var draggedNode = (TreeNode)e.Data.GetData(typeof(TreeNode));
                draggedItems.Add(draggedNode as XmlTreeNode);
            }


            foreach (XmlTreeNode draggedNode in draggedItems)
            {
                if (draggedNode != null && !draggedNode.Equals(targetNode))
                {
                    if (currentDragDropEffect == DragDropEffects.Move && !draggedNode.Parent.Equals(targetNode))
                    {
                        var cancelArgs =
                            new XmlTreeViewBeforeDoAction
                                (false, XmlTreeViewActionType.AddDragDropMove,
                                 draggedNode.Type, draggedNode.Text,
                                 (XmlTreeNode)draggedNode.Parent,
                                 draggedNode, targetNode, null);
                        OnBeforeAdd(cancelArgs);
                        if (cancelArgs.Cancel)
                        {
                            return;
                        }

                        AddTreeNode(draggedNode, targetNode, false, XmlTreeViewActionType.AddDragDropMove, true);
                    }
                    else if (currentDragDropEffect == DragDropEffects.Copy)
                    {
                        var cancelArgs =
                            new XmlTreeViewBeforeDoAction
                                (false, XmlTreeViewActionType.AddDragDropCopy,
                                 draggedNode.Type, draggedNode.Text,
                                 (XmlTreeNode)draggedNode.Parent,
                                 draggedNode, targetNode, null);
                        OnBeforeAdd(cancelArgs);
                        if (cancelArgs.Cancel)
                        {
                            return;
                        }

                        AddTreeNode(draggedNode, targetNode, true, XmlTreeViewActionType.AddDragDropCopy, true);
                    }
                }
            }
            targetNode.Expand();
            draggedItems.Clear();
        }

        private void treeView_DragOver(object sender, DragEventArgs e)
        {
            Point targetPoint = PointToClient(new Point(e.X, e.Y));
            var targetNode = (XmlTreeNode)GetNodeAt(targetPoint);
            var draggedNode = (XmlTreeNode)e.Data.GetData(typeof(XmlTreeNode));
            //note: commented inorder not to change the selection after dragging,
            //note: for the purpose of multiple pou instantiation originated from tree (plz contact Nahid before making any changes)
            if (SelectedNodes.Count == 1)
                SelectedNode = targetNode;
            Focus();
            if (draggedNode != null && !draggedNode.Equals(targetNode) &&
                !IsGrandChild(targetNode, draggedNode)
                && IsAddPossible(draggedNode, targetNode))
            {
                e.Effect = e.AllowedEffect;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
            //            OnDragOver(e);
            DragScroll();
        }

        protected override void OnItemDrag(ItemDragEventArgs e)
        {
            base.OnItemDrag(e);

            multiSelectSupported = true;

            draggedItems.AddRange(SelectedNodes.ToList);
            var selectedObj = SelectedNodes != null && SelectedNodes.Count > 1 ? SelectedNodes : e.Item;
            DoDragDrop(selectedObj, currentDragDropEffect);
            draggedItems.Clear();

            multiSelectSupported = false;
        }

        public void OnDeleteKeyDown()
        {
            if (LastRenamedNode != null) return;
            var e = new KeyEventArgs(Keys.Delete);
            OnKeyDown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            {
                //    MainManager.WriteInfo("key code " + e.KeyCode);
                if (e.KeyCode.Equals(Keys.Delete))
                {
                    if (SelectedNode.Type.DeleteAllowed())
                    {
                        DeleteInteractiveSelectedNode();
                    }
                }
                else if (e.KeyCode.Equals(Keys.F2))
                {
                    RenameSelectedNode();
                }
                else if (e.KeyCode.Equals(Keys.Z) && e.Control)
                {
                    NextUndo();
                }
                else if (e.KeyCode.Equals(Keys.Y) && e.Control)
                {
                    NextRedo();
                }
            }
            base.OnKeyDown(e);
            FindDeviceByText(e);
        }

        private static void FindDeviceByText(KeyEventArgs e)
        {
            try
            {
                var c = (char)e.KeyCode;
                if ((char.IsLetterOrDigit(c) || c == ' ' || (e.Shift && e.KeyCode.Equals(Keys.OemMinus)))
                    && (HseNetwork.Instance != null && instance != null))
                {
                    TreeNode result = HseNetwork.Instance.FindBlockByText(c, instance.SelectedNode);
                    instance.SelectAndShowNode(result);
                }
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Right)
            {
                return;
            }
            if (Nodes.Count == 0)
                return;
            //            TreeNode node = GetNodeAt(e.X, e.Y);
            //            if (node == null)
            //            {
            //                return;
            //            }
            //            SelectedNode = (XmlTreeNode) node;

            if (treeEnabled && SelectedNode != null && SelectedNode.Tag != null)
            {
                if (SelectedNode.Tag is CorruptedFile)
                    ContextMenuStrip = ((CorruptedFile)SelectedNode.Tag).GetContextMenuStrip();
                else
                    ContextMenuStrip = ((FarinehType)SelectedNode.Tag).GetContextMenuStrip();
            }
            else
            {
                ContextMenuStrip = null;
            }
        }

        public bool TreeEnabled
        {
            get { return treeEnabled; }
            set { treeEnabled = value; }
        }


        public XmlTreeNode AddInteractiveToSelectedNode(ChildTypeSpec childTypeSpec)
        {
            if (MainManager.LoadingByNewThread)
                return null;
            var farinehType = SelectedNode.Tag as FarinehType;
            var mustCheckFarinehType = farinehType;
            if (farinehType.ParentFarinehType is SfcUnit)
            {
                mustCheckFarinehType = farinehType.ParentFarinehType;
                var page = mustCheckFarinehType.GetPage();
                MainManager.DesktopManager.OpenEditor(page, "", null);
                page.Editor.PushAction(new ForceSaveAction(page.Editor));
            }
            try
            {
                    XmlTreeNode addedNode = AddToSelectedNode(childTypeSpec, true);
                    return addedNode; 
            }
            catch (Exception e)
            {
                MainManager.WriteError("Project Add: ", e);
            }
            return null;
        }



        public XmlTreeNode AddToSelectedNode(ChildTypeSpec childTypeSpec, bool addAction)
        {
            var nodeType = (XmlTreeNodeType)treeNodeTypes[childTypeSpec.TypeName];

            const string nameOfNodeToBeAdded = "Nothing";

            var cancelArgs =
                new XmlTreeViewBeforeDoAction
                    (false, XmlTreeViewActionType.AddInteractive, nodeType,
                     nameOfNodeToBeAdded, SelectedNode, null, null, null);


            OnBeforeAdd(cancelArgs);
            if (cancelArgs.Cancel)
            {
                return null;
            }
            XmlTreeNode newNode =
                AddTreeNode(childTypeSpec.TypeName, nameOfNodeToBeAdded, nodeType.Icon, null, SelectedNode);
            if (addAction)
                AddAction(CreateUndoRedoAction(XmlTreeViewActionType.AddInteractive, newNode, null, null));

            var args = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.AddInteractive, newNode);
            OnAfterAdd(args);
            NameManager.AddElement(newNode);
            if (newNode != null)
            {
                SelectedNode = newNode;
                //add event to ews event logger
                addEvent2EwsLogger(this, newNode.Type.Name, newNode.Text, true);
            }
            return newNode;
        }

        public void DeleteInteractiveSelectedNode()
        {
            

            var selectedNodeCollection = new XmlTreeSelectedNodeCollection(SelectedNodes.ToList);
            DeleteInteractive(selectedNodeCollection, true);
        }
        public void DeleteInteractive(XmlTreeNode xmlTreeNode, bool validateUser)
        {
            var list = new XmlTreeSelectedNodeCollection() {xmlTreeNode};
            DeleteInteractive(list, validateUser);
        }
        public void DeleteInteractive(XmlTreeSelectedNodeCollection xmlTreeNodes, bool validateUser)
        {
            if (xmlTreeNodes == null || xmlTreeNodes.Count == 0)
                return;
            if (validateUser && !validateUserEntry(xmlTreeNodes))
                return;
            var compositeAction = new TreeCompositeUndoRedoAction();

            foreach (XmlTreeNode node in xmlTreeNodes)
            {
                if (node == null) continue;

                if (!node.Type.DeleteAllowed())
                {
                    DialogManager.ShowInfo($"Node '{node.Text}' cannot be deleted.");
                    continue;
                }

                bool recursive = node.Type.PropagateOnDelete();

                DeleteTreeNode(node, true, recursive, true, compositeAction, XmlTreeViewActionType.DeleteInteractive, false);
               

            }
            if (compositeAction.Actions.Count > 0)
                AddAction(compositeAction);
            Refresh();

            SelectedNodes = xmlTreeNodes;
            FarinehType farinehType = null;
            if (xmlTreeNodes[0]!=null)
                farinehType = xmlTreeNodes[0].Tag as FarinehType;
            string parentPath = "";
            FarinehType sfcFarinehType = null;
            if (farinehType != null && farinehType.ParentFarinehType != null && farinehType.ParentFarinehType.ParentFarinehType is SfcUnit)
                sfcFarinehType = farinehType.ParentFarinehType.ParentFarinehType;
            
    //        MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes = xmlTreeNodes;
            string currentSelectedPath = "";
       
            if(sfcFarinehType != null)
            {
                var page = sfcFarinehType.GetPage();
                MainManager.DesktopManager.OpenEditor(page, "", null);
                page.Editor.PushAction(new ForceSaveAction(page.Editor));
            }
        }

        private static bool validateUserEntry(XmlTreeSelectedNodeCollection nodes)
        {
            var names = "";
            foreach (TreeNode node in nodes)
                names += "\n" + node.Text;

            string message = "Are you sure to delete the following node(s)?" + names;
            const string caption = "Delete Confirmation";
            const MessageBoxButtons buttons = MessageBoxButtons.YesNo;

            DialogResult result = DialogManager.Show(message, caption, buttons);

            return result == DialogResult.Yes;
        }
        /*
        private static bool validateUserEntry(TreeNode node)
        {
            string message = "Are you sure to delete " + node.Text + " ?";
            const string caption = "Delete Confirmation Message";
            const MessageBoxButtons buttons = MessageBoxButtons.YesNo;

            DialogResult result = MessageBox.Show(message, caption, buttons);

            return result == DialogResult.Yes;
        }
        */
        /*
         * TODO : Check weather the replaced code do the same
         * private void CloseRackViewIfRackModelClosed()
        {
            object deletedTab = null;
            foreach (object tab in MainManager.MainPage.tabStrip1.Tabs)
            {
                if (((TabItem) tab).AttachedControl.Controls[0] is Rack.RackView &&
                    (SelectedNode.Tag as RackConfiguration) != null)
                {
                    if (((TabItem) tab).AttachedControl.Controls[0] == ((RackConfiguration) SelectedNode.Tag).RackView)
                    {
                        deletedTab = tab;
                        ((TabItem) tab).AttachedControl.Controls.Clear();
                        break;
                    }
                }
            }
            if (deletedTab != null)
            {
                MainManager.MainPage.tabStrip1.Tabs.Remove((TabItem) deletedTab);
                MainManager.MainPage.tabStrip1.Invalidate();
            }
        }
         */


        public void RenameSelectedNode()
        {
            if (treeEnabled && SelectedNode.Type.RenameAllowed())
            {
                LastRenamedNode = SelectedNode;
                SelectedNode.BeginEdit();

            }
        }

        //private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        //{
        //    var newEvent = new XmlTreeViewEventArgs(XmlTreeViewAction.Select, SelectedNode);
        //    if (XmlTreeViewAfterSelect != null)
        //        XmlTreeViewAfterSelect(sender, newEvent);
        //}
        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {            
            var newEvent = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.Select, SelectedNode);
            MainManager.Instance.ProjectExplorerTree.OnAfterSelect(newEvent);
        }



        private void XmlTreeView_Enter(object sender, EventArgs e)
        {
            Active = true;
        }

        private void XmlTreeView_Leave(object sender, EventArgs e)
        {
            Active = false;
        }

#region EwsLogger

        private static void addEvent2EwsLogger(object sender, string type, string input, bool add_remove)
        {
            if (type.Contains("FBD"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New FBD with name : \"" + input + "\" just created!");
                else
                    MainManager.WriteWarning("A FBD with name : \"" + input + "\" just removed!");
                return;
            }
            if (type.Contains("SFC"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New SFC with name : \"" + input + "\" just created!");
                else
                    MainManager.WriteWarning("A SFC with name : \"" + input + "\" just removed!");
                return;
            }
            if (type.Contains("IL"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New IL with name : \"" + input + "\" just created!");
                else
                    MainManager.WriteWarning("An IL with name : \"" + input + "\" just removed!");
                return;
            }
            if (type.Contains("ST"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New ST with name : \"" + input + "\" just created!");
                else
                    MainManager.WriteWarning("A ST with name : \"" + input + "\" just removed!");
                return;
            }
            if (type.Contains("LD"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New LD with name : \"" + input + "\" just created!");
                else
                    MainManager.WriteWarning("A LD with name : \"" + input + "\" just removed!");
                return;
            }
            if (type.Contains("control"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New ContainerControlStrategy with name : \"" + input +
                                                                  "\" just created!");
                else
                    MainManager.WriteWarning("A ControlStrategy with name : \"" + input +
                                                                     "\" just removed!");
                return;
            }
            if (type.Contains("composed"))
            {
                if (add_remove)
                    MainManager.WriteInfo("New CompositeBlock with name : \"" + input +
                                                                  "\" just created!");
                else
                    MainManager.WriteWarning("A CompositeBlock with name : \"" + input +
                                                                     "\" just removed!");
                return;
            }
        }

#endregion

#endregion

#region Properties

        [Editor(typeof(XmlFilePathEditor), typeof(UITypeEditor))]
        public string TypesFileName { get; set; }

        [EditorAttribute(typeof(XmlFilePathEditor), typeof(UITypeEditor))]
        public string NodesFileName { get; set; }


        public ArrayList ExcludedNodes
        {
            get { return excludedNodes; }
            set { excludedNodes = value; }
        }


        public XmlTreeNodeType RootTreeNodeType
        {
            get { return rootTreeNodeType; }
        }

        //        public ImageList ImageList
        //        {
        //            set { ImageList = value; }
        //            get { return ImageList; }
        //        }

        //        public new XmlTreeNode SelectedNode
        //        {
        //            set { base.SelectedNode = value; }
        //            get { return (XmlTreeNode)base.SelectedNode; }
        //        }                

        public IUndoRedoStack UndoManager
        {
            get { return stack; }
            set { stack = (ProjectTreeUndoRedoStack)value; }
        }

        public static XmlTreeView Instance
        {
            get { return instance; }
        }

        public void PushAction(IUndoRedoAction action)
        {
            if (UndoManager != null)
            {
                ((UndoRedoStack)UndoManager).PushAction(action);
            }
        }

        public void Undo()
        {
            NextUndo();
        }

        public void Redo()
        {
            NextRedo();
        }

        public void ResetVersion(IVersion version)
        {
            //todo: check it
            return;
        }

        public IVersion GetInitialVersion()
        {
            //todo check it
            return null;
        }

#endregion
      

#region Utilities

        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);

        public void listChildrenNames(ArrayList result, TreeNode root)
        {
            if (result == null)
                result = new ArrayList();

            if (!result.Contains(root.Text))
                result.Add(root.Text);

            foreach (TreeNode cur in root.Nodes)
            {
                if (!result.Contains(cur.Text))
                    result.Add(cur.Text);
                if (cur.Nodes != null)
                    listChildrenNames(result, cur);
            }
        }

#endregion

        public class ShowHideDataType
        {
            public ShowHideDataType(XmlTreeNode node, XmlTreeNode parent)
            {
                this.Node = node;
                this.Parent = parent;
            }


            public XmlTreeNode Node { get; set; }

            public XmlTreeNode Parent { get; set; }
        }


        public void SelectAndShowNode(TreeNode relatedNode)
        {
            if (relatedNode == null)
                return;
            SelectedNodes.Clear();
            SelectedNode = (XmlTreeNode)relatedNode;
            TreeNode parent = SelectedNode.Parent;
            while (parent != null)
            {
                parent.Expand();
                parent = parent.Parent;
            }
            Refresh();
            SelectedNode.EnsureVisible();
        }



#region Refactoring

        private void OnAfterAdd(XmlTreeViewAfterDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnAfterAdd(args);           
        }

        private void OnBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnBeforeAdd(args);           
        }


        private void OnAfterDelete(XmlTreeViewAfterDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnAfterDelete(args);
        }

        private void OnBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnBeforeDelete(args);
        }

        private void OnAfterRename(XmlTreeViewAfterDoAction args)
        {
            LastRenamedNode = null;
            MainManager.Instance.ProjectExplorerTree.OnAfterRename(args);          

        }

        private void OnBeforeRename(XmlTreeViewBeforeDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnBeforeRename(args);
        }

        private void OnAfterSave(XmlTreeViewAfterDoAction args)
        {
            MainManager.Instance.ProjectExplorerTree.OnAfterSave(args);
        }

        private void OnBeforeSave(XmlTreeViewBeforeDoAction args)
        {
            //            if (BeforeSave != null)
            //            {
            //                BeforeSave(this, args);
            //            }
        }

        private void OnAfterSelect(XmlTreeViewAfterDoAction args)
        {
            var newEvent = new XmlTreeViewAfterDoAction(XmlTreeViewActionType.Select, SelectedNode);
            MainManager.Instance.ProjectExplorerTree.OnAfterSelect(newEvent);
        }

#endregion


        /// <summary>
        /// Change Child Order of one parent
        /// </summary>
        /// <param name="movedNode">The node that must be moved</param>
        /// <param name="previusOfMovedNode">moved node after this parameter, null if moved node must be first child</param>
        public void ChangeChildOrederOfOneParent(TreeNode movedNode, TreeNode previusOfMovedNode = null)
        {
            try
            {
                if(movedNode == null)
                    return;
                if(previusOfMovedNode!= null && movedNode.Parent != previusOfMovedNode.Parent )
                {
                    MainManager.WriteError("Parent of two nodes must be same.");
                    return;
                }
                var parent = movedNode.Parent;
                var newOrder = new List<TreeNode>();
                if (previusOfMovedNode == null)
                    newOrder.Add(movedNode);
                foreach (TreeNode treeNode in parent.Nodes)
                {
                    if (!newOrder.Contains(treeNode) && treeNode != movedNode)
                        newOrder.Add(treeNode);
                    if(treeNode == previusOfMovedNode)
                        newOrder.Add(movedNode);
                }
                if (parent.Nodes.Count != newOrder.Count)
                {
                    MainManager.WriteError("System cannot moving nodes, because of nodes count difference.");
                    return;
                }
                parent.Nodes.Clear();
                foreach (TreeNode treeNode in newOrder)
                {
                    parent.Nodes.Add(treeNode);
                }
                Instance.AddAction(new ForceSaveAction(Instance));
                this.SelectedNodes.Clear();
//                previusOfMovedNode.sel
                SelectedNode = movedNode as XmlTreeNode;
                Application.DoEvents();
        
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
    }
}
