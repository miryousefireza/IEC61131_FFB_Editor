using System.Collections;
using DXS.PCE.ControlLibrary.XmlTreeView;

namespace DXS.PCE.ProjectExplorer
{
    class FolderTreeNode 
    {
        private readonly ArrayList directories = new ArrayList();
        private readonly ArrayList files = new ArrayList();
        private readonly ArrayList absoluteFiles = new ArrayList();
        private readonly string name;
        private FolderTreeNode parent;
        public XmlTreeNode relatedXMLTreeNode;
        public FolderTreeNode Parent
        {
            get { return parent; }
            set { parent = value; }
        }


        public ArrayList AbsoluteFiles
        {
            get { return absoluteFiles; }
        }

        public FolderTreeNode(string name)
        {
            this.name = name;
        }
        public FolderTreeNode(string name, XmlTreeNode relatedXMLTreeNode)
        {
            this.name = name;
            this.relatedXMLTreeNode = relatedXMLTreeNode;
        }

        public XmlTreeNode RelatedTreeNode
        {
            get
            {
                if (relatedXMLTreeNode != null)
                    return relatedXMLTreeNode;
                if (Parent != null && Parent.RelatedTreeNode!=null)
                    return (Parent.RelatedTreeNode.Nodes[Name]as XmlTreeNode);
                return null;
            }
        }

        public ArrayList Directories
        {
            get { return directories; }
        }

        public ArrayList Files
        {
            get { return files; }
        }

        public string Name
        {
            get { return name; }
        }

        public void addFile(string filename)
        {
            files.Add(filename);
        }

        public void addDirectoryNode(FolderTreeNode node)
        {
            directories.Add(node);
        }

        
    }
}
