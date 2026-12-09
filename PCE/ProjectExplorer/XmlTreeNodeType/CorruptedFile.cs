
using System;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;


namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    class CorruptedFile : DiskFarinehType
    {
        private readonly String filePath;
//        private readonly XmlTreeNode node;
//        private readonly XmlTreeView treeView;
        
        public CorruptedFile(String nodePath, XmlTreeNode node) : base(node, null, (XmlTreeView) node.TreeView)
        {
            filePath = nodePath;
            this.node = node;
            treeView = (XmlTreeView) node.TreeView;
        }

        public CorruptedFile(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
            this.node = node;
            this.treeView = (XmlTreeView) node.TreeView;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            ContextMenuStrip contextMenuStrip = new ContextMenuStrip();            
            ToolStripMenuItem item = new ToolStripMenuItem("Remove From Project");
            item.Click += removeFromProject_Click;
            contextMenuStrip.Items.Add(item);
            return contextMenuStrip;
        }

        private void removeFromProject_Click(object sender, EventArgs e)
        {
            if(File.Exists(filePath))
                File.Delete(filePath);

            treeView = (XmlTreeView) node.TreeView;
            treeView.DeleteTreeNode(node);

//            XmlTreeNode parent = (XmlTreeNode)node.Parent;
//            treeView.PushAction(new TreeDeleteAction(treeView.UndoManager, treeView, node, parent));            
            
        }

        protected static PouBase CreatePou()
        {
            throw new NotImplementedException();
        }

        //protected static BlockStandardTypeEnum GetBlockStandardType()
        //{
        //    throw new NotImplementedException();
        //}

        public override string PhysicalPath
        {
            get { return NodePath+".pou"; }
        }

        protected override bool NewCopyNodeNameIsRequired()
        {
            throw new NotImplementedException();
        }

        protected override bool Exists(string path)
        {
            throw new NotImplementedException();
        }

        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction)
        {
            throw new NotImplementedException();
        }
        
        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction, CompositeUndoRedoAction compositeUndoRedoAction)
        {
            throw new NotImplementedException();
        }

        public override void ClearOnClose()
        {
        }
    }
    
}
