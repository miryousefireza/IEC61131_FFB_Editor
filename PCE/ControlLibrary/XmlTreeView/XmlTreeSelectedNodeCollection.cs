using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public class XmlTreeSelectedNodeCollection : CollectionBase
    {
        public XmlTreeSelectedNodeCollection()
        {
        }

        public XmlTreeSelectedNodeCollection(IEnumerable<XmlTreeNode> collection)
        {
            foreach (XmlTreeNode node in collection)
                Add(node);
        }

        public List<XmlTreeNode> ToList
        {
            get
            {
                var res = new List<XmlTreeNode>();
                foreach (XmlTreeNode node in InnerList)
                    res.Add(node);
                return res;
            }
        }

        public bool Contains(object o)
        {
            return InnerList.Contains(o);
        }

        public void Add(TreeNode node)
        {
            if (!Contains(node))
                InnerList.Add(node);
        }

        public void Remove(TreeNode node)
        {
            InnerList.Remove(node);
        }
        public XmlTreeNode this[int idx]
        {
            get
            {
                return (XmlTreeNode) InnerList[idx];
            }
        }

        public new void Clear()
        {
            try
            {
                foreach (XmlTreeNode node in InnerList)
                {
                    if (node!=null && node.TreeView != null)
                    {
                        node.BackColor = node.TreeView.BackColor;
                        node.ForeColor = node.TreeView.ForeColor;
                    }
                }
            }
            finally
            {
                InnerList.Clear();
            }
        }
    }
}