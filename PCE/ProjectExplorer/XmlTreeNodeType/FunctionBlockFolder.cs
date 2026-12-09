using DXS.PCE.ControlLibrary.XmlTreeView;
using System.Windows.Forms;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class FunctionBlockFolder : FolderFarinehType
    {
        public string FolderName
        {
            get { return NodeName; }
            set { NodeName = value; }
        }

        public string FolderPath
        {
            get { return NodePath; }
        }

        public FunctionBlockFolder(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                FolderFarinehType parent = node.Parent.Tag as FolderFarinehType;
                if (parent == null)
                {
                    return;
                }
            }
           
        }

        protected  string GetInnerFolderType(string folderPath)
        {
            return "function-block-folder";
        }

        protected override string GetInnerFileType(string filePath)
        {
            return "general-unit";
        }

        public override void ClearOnClose()
        {
        }
    }
}