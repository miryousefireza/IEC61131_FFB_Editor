
using DXS.PCE.ControlLibrary.XmlTreeView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    class XMLTreeSorter: IComparer
    {
        // Compare the length of the strings, or the strings
        // themselves, if they are the same length.
        public int Compare(object x, object y)
        {
            XmlTreeNode tx = x as XmlTreeNode;
            XmlTreeNode ty = y as XmlTreeNode;
            if (tx.Parent.Tag is FolderFarinehType)
            {
                // Compare the length of the strings, returning the difference.
                if (tx.Text.Length != ty.Text.Length)
                    return tx.Text.Length - ty.Text.Length;

                // If they are the same length, call Compare.
                return string.Compare(tx.Text, ty.Text);
            }
            else
            {
                return ((TreeNode)x).Index - ((TreeNode)y).Index;
            }
        }
    }
}
