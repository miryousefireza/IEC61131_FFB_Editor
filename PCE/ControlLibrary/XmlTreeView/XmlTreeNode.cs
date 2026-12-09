using System;
using System.Windows.Forms;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    [Serializable]
    public class XmlTreeNode : TreeNode
    {
        private XmlTreeNodeType type;
        private string primaryImageKey = "";
        private string secondaryImageKey;

        public XmlTreeNode(string text, int imgIndex, int selImgIndex) : base(text, imgIndex, selImgIndex)
        {
        }

        public XmlTreeNode(string caption, XmlTreeNodeType type) : base(caption)
        {
            this.type = type;
            secondaryImageKey = "null.bmp";
        }

        public string PrimaryImageKey
        {
            get { return primaryImageKey; }
            set
            {
                primaryImageKey = value ?? "";
                SelectedImageKey = ImageKey = secondaryImageKey + "#" + primaryImageKey;
            }
        }

        public string SecondaryImageKey
        {
            get { return secondaryImageKey; }
            set
            {
                secondaryImageKey = value ?? "NA.ico";//"null.bmp";
                SelectedImageKey = ImageKey = secondaryImageKey + "#" + primaryImageKey;
            }
        }

        public XmlTreeNodeType Type
        {
            get { return type; }
            set { type = value; }
        }

        public XmlTreeNode GetChildByName(string name)
        {
            foreach (XmlTreeNode node in Nodes)
            {
                if (node.Name == name)
                {
                    return node;
                }
            }
            return null;
        }

        public string getFullPath()
        {
            return getFullPath("");
        }

        private string getFullPath(string path)
        {
            if (Parent == null)
                return Name;
            return ((XmlTreeNode) Parent).getFullPath(path) + "\\" + Text;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is XmlTreeNode))
                return false;
            return Equals(Text, ((XmlTreeNode) obj).Text);
        }

        
    }
}