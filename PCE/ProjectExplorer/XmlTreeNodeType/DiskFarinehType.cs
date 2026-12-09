using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public abstract class DiskFarinehType : FarinehType
    {
        private TreeNode parentNode;

       
        [Browsable(false)]
        public string ProjectRootPath
        {
            get { return Path.GetDirectoryName(MainManager.CurrentProject.PCEPath); }
        }

        [Browsable(false)]
        public abstract string PhysicalPath
        {
            get;
        }

        [Browsable(false)]
        public string ParentPath
        {
            get
            {
                if (node == null)
                {
                    throw new DataException(
                        string.Format("Exception in get method of property 'ParentPath' in class '{0}'",
                                      GetType().FullName));
                }
                if (parentNode == null)
                    return null;

                return (/*parentNode!=null &&*/parentNode.Tag is DiskFarinehType) ? ((DiskFarinehType)parentNode.Tag).NodePath : NodeName;
            }
        }

        [Browsable(false)]
        public virtual string NodePath
        {
            get
            {
                return Append(ParentPath, NodeName);
            }
        }

        public virtual TreeNode PouRoot(TreeNode parentNode1)
        {
            if (parentNode1 != null && parentNode1.Tag is DiskFarinehType)
            {
                var res = ((DiskFarinehType) parentNode1.Tag).PouRoot(parentNode1.Parent);
                return res;
            }
            return node;
        }

        public DiskFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
        }

        private static bool HasChild(TreeNode parent, string name)
        {
            foreach (TreeNode child in parent.Nodes)
            {
                if (child.Text.Trim() == name.Trim())
                {
                    return true;
                }
            }
            return false;
        }

        protected abstract bool NewCopyNodeNameIsRequired();

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType> { this };
                foreach (FarinehType childFarinehType in Children)
                {
                    var v = childFarinehType.RecursiveProjectServerItems;
                    res.AddRange(v);
                }
                return res;
            }
        }

        public override void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                string nameOfNodeToBeAdded = args.NameOfNodeToBeAdded;
                bool exists = false;
                string parentName = "";

                if (args.Action == XmlTreeViewActionType.AddXml
                    || args.Action == XmlTreeViewActionType.AddExternal)
                {
                    exists = HasChild(args.ParentNode, nameOfNodeToBeAdded);
                    var parentFarinehType = (FarinehType)args.ParentNode.Tag;
                    parentName = parentFarinehType.Name;// args.ParentNode.Text;
                }
                else if (args.Action == XmlTreeViewActionType.AddDragDropCopy)
                {
                    if (NewCopyNodeNameIsRequired())
                    {
                        args.NameOfNodeToBeAdded = nameOfNodeToBeAdded =
                                                   treeView.NewCopyNodeName(nameOfNodeToBeAdded, PouRoot(args.ParentNode), true);
                    }
                    exists = HasChild(args.TargetNode, nameOfNodeToBeAdded);
                    var targetFarinehType = (FarinehType)args.TargetNode.Tag;
                    parentName =targetFarinehType.Name;//args.TargetNode.Text;
                }
                else if (args.Action == XmlTreeViewActionType.AddDragDropMove)
                {
                    exists = HasChild(args.TargetNode, nameOfNodeToBeAdded);
                    var targetFarinehType = (FarinehType)args.TargetNode.Tag;

                    parentName =targetFarinehType.Name;//args.TargetNode.Text;
                }

                if (exists)
                {
                    DialogManager.ShowError(
                        string.Format("A node with name '{0}' already exists under parent '{1}'", nameOfNodeToBeAdded,
                                      parentName));
                    args.Cancel = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                parentNode = node.Parent;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

        }

        public override void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                var isPou = this is PouFarinehType;
                string additionalInfo = "";
                if ((!isPou && !NameValidityChecker.IsValidUnreservedName(args.NewLabel, null, StructureType.TreeNode, out additionalInfo))
                    || (isPou && !NameValidityChecker.IsValidUnreservedName(args.NewLabel, ((PouFarinehType)this).Pou, StructureType.Pou, out additionalInfo)))
                    args.Cancel = true;

                if (HasChild(parentNode, args.NewLabel))
                {
                    DialogManager.ShowError(
                        string.Format("A node with name '{0}' already exists under '{1}' "+additionalInfo, args.NewLabel, parentNode.Text));
                    args.Cancel = true;
                }

               
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterSave(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave(args);
            try
            {
                // args.XmlElement.SetAttribute("guid", Guid.ToString());
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        protected abstract bool Exists(string path);

        protected static void CopyDirectory(string sourcePath, string destPath)
        {
            if (!Directory.Exists(destPath))
                Directory.CreateDirectory(destPath);
            foreach (string filePath in Directory.GetFiles(sourcePath))
            {
                string lastToken = GetLastToken(filePath);
                File.Copy(Append(sourcePath, lastToken), Append(destPath, lastToken));
            }
            foreach (string directoryPath in Directory.GetDirectories(sourcePath))
            {
                string lastToken = GetLastToken(directoryPath);
                CopyDirectory(Append(sourcePath, lastToken), Append(destPath, lastToken));
            }
        }

        protected static string GetLastToken(string path)
        {
            string[] tokens = path.Split(new char[] { '\\' });
            return tokens[tokens.Length - 1];
        }

        protected static string GetLastTokenWithoutDot(string path)
        {
            string lastToken = GetLastToken(path);
            if (lastToken.Contains("."))
            {
                return lastToken.Substring(0, lastToken.IndexOf('.'));
            }
            return lastToken;
        }

        protected static string Append(string subpath1, string subpath2)
        {
            return subpath1 + @"\" + subpath2;
        }

        public abstract ShadedNode ExcludeFromProject(bool addUndoRedoAction);

        public abstract ShadedNode ExcludeFromProject(bool addUndoRedoAction,
                                                      CompositeUndoRedoAction compositeUndoRedoAction);
      

        protected static string Append(string directory, string fileName, string extention)
        {
            return directory + @"\" + fileName + extention;
        }

        public static DiskFarinehType FindDiskElementByGuid(string guid)
        {
            TreeNode root = MainManager.Instance.ProjectExplorerTree.XmlTreeView.Nodes[0];
            foreach (TreeNode child in root.Nodes)
            {
                if (!(child.Tag is DiskFarinehType))
                {
                    continue;
                }
                DiskFarinehType diskFarinehType = RecursiveFindDiskElementByGuid((DiskFarinehType)child.Tag, guid);
                if (diskFarinehType != null)
                {
                    return diskFarinehType;
                }
            }
            return null;
        }

        private static DiskFarinehType RecursiveFindDiskElementByGuid(DiskFarinehType diskElement, string guid)
        {
            if (diskElement.Guid.ToString() == guid)
            {
                return diskElement;
            }
            foreach (TreeNode node in diskElement.Node.Nodes)
            {
                if (node.Tag is DiskFarinehType || node.Tag is PouFarinehType)
                {
                    DiskFarinehType diskFarinehType = RecursiveFindDiskElementByGuid((DiskFarinehType)node.Tag, guid);
                    if (diskFarinehType != null)
                    {
                        return diskFarinehType;
                    }
                }
            }
            return null;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var res = base.GetContextMenuStrip();
            if (!MainManager.TreeEditEnabled)
                return res;
            if(Node != null && Node.Parent != null && Node.Parent == XmlTreeView.Instance.Nodes[0])
                return res;
            var moveFirst = new ToolStripMenuItem("Move First");
            var moveUp = new ToolStripMenuItem("Move Up");
            var moveDown = new ToolStripMenuItem("Move Down");            
            var moveEnd = new ToolStripMenuItem("Move End");
            if (Node != null && this.Node.Parent != null && Node.Parent.FirstNode == Node)
            {
                moveFirst.Enabled = false;
                moveUp.Enabled = false;
            }
            if (Node != null && Node.Parent != null && Node.Parent.LastNode == Node)
            {
                moveEnd.Enabled = false;
                moveDown.Enabled = false;
            }
            //if (Main.Migrate.MainManager.CurrentProject is DXS.PCE.Project.ProjectEmbed)
            //{
            //    moveFirst.Visible = false;
            //    moveUp.Visible = false;
            //    moveEnd.Visible = false;
            //    moveDown.Visible = false;
            //}

            moveUp.Click += MoveUpClick;
            moveDown.Click += MoveDownClick;
            moveFirst.Click += MoveFirstClick;
            moveEnd.Click += MoveEndClick;
            res.Items.Add(new ToolStripSeparator());
            res.Items.Add(moveFirst);            
            res.Items.Add(moveUp);
            res.Items.Add(moveDown);
            res.Items.Add(moveEnd);            
            return res;
        }

        public void MoveFirst()
        {
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(Node, null);
        }
        private void MoveFirstClick(object sender, EventArgs args)
        {
            MoveFirst();
        }

        public void MoveUp()
        {
            var preNode = Node.PrevNode;
            if (preNode != null)
                preNode = preNode.PrevNode;
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(Node, preNode);
        }
        private void MoveUpClick(object sender, EventArgs args)
        {
            MoveUp();
        }

        public void MoveDown()
        {
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(Node, Node.NextNode);
        }
        private void MoveDownClick(object sender, EventArgs args)
        {
            MoveDown();
        }

        public void MoveEnd()
        {
            TreeNode lastNode = Node.NextNode;
            while (lastNode.NextNode != null)
            {
                lastNode = lastNode.NextNode;
            }
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(Node, lastNode);
        }
        private void MoveEndClick(object sender, EventArgs args)
        {
            MoveEnd();
        }

    }
}
