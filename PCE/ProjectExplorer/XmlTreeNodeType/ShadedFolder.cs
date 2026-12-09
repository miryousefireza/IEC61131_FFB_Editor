using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Properties;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Tree;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    class ShadedFolder : ShadedNode
    {
        public ShadedFolder(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
        }

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType>();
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
            return contextMenuStrip;
        }

        private void IncludeInProject_Click(object sender, EventArgs e)
        {
            var includeConfirmation = DialogManager.ShowQuestion3Button("Are you sure you want to include folder \"" + this.Name + "\"?", "Folder Include Confirmation");
            if (includeConfirmation != DialogResult.Yes)
                return;
            IncludeInProject(true);
        }

        public override DiskFarinehType IncludeInProject(CompositeUndoRedoAction composite)
        {
            return IncludeInProject(node.Parent, composite);
        }

        public override DiskFarinehType IncludeInProject(TreeNode parentNode, CompositeUndoRedoAction composite)
        {
            try
            {
                var projectExNode = (XmlTreeNode)parentNode;
                string folderType = Resources.PCE_ProjectExplorer_NodeTypes_FFBFolder;
                if (projectExNode != null)
                {
                    while  (!(projectExNode.Tag is FfbRoot))
                        projectExNode = (XmlTreeNode)projectExNode.Parent;

                    bool iscs = false;
                    folderType = Resources.PCE_ProjectExplorer_NodeTypes_FFBFolder;
                }
                XmlNode xmlNode = ((FarinehType)node.Tag).GetXmlNodeWithGuid();

                if (node.Nodes.Count == 0)
                {
                    XmlTreeNode temp = node;
                    node =
                        treeView.AddNonInteractiveToTreeNode(folderType, node.Text, "", "", (XmlTreeNode)node.Parent, false,
                                                     false, xmlNode as XmlElement);
                    treeView.DeleteNonInteractive(temp, false);
                    composite.AddAction(new TreeIncludeAction((DiskFarinehType)node.Tag, TreeView.UndoManager, TreeView));
                    return (DiskFarinehType)node.Tag;
                }


                XmlTreeNode parentBeforeDelete =
                    treeView.DeleteNonInteractive(node, false);
                XmlTreeNode newFolder =
                    treeView.AddNonInteractiveToTreeNode(folderType, node.Text.Split('.')[0], null, null, parentBeforeDelete,
                                                 false, false, xmlNode as XmlElement);
                foreach (XmlTreeNode treeNode in node.Nodes)
                {
                    XmlNode xmlChildNode = ((FarinehType)treeNode.Tag).GetXmlNodeWithGuid();
                    treeView.AddNonInteractiveToTreeNode(treeNode, newFolder, XmlTreeViewActionType.AddExternal, xmlChildNode as XmlElement);

                }
                foreach (XmlTreeNode treeNode in node.Nodes)
                {
                    ShadedNode shadedNode = treeNode.Tag as ShadedNode;
                    if (shadedNode != null)
                        shadedNode.IncludeInProject(composite);
                }

                composite.AddAction(new TreeIncludeAction((DiskFarinehType)newFolder.Tag, TreeView.UndoManager, TreeView));
                return (DiskFarinehType)newFolder.Tag;
            }
            catch (Exception re)
            {
                MainManager.WriteError(re);
                return null;
            }

        }

        public override void ClearOnClose()
        {
        }
    }
}
