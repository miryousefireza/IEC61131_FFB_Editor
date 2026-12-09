using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.ProjectExplorer.Searcher;

namespace DXS.PCE.VariableBrowser
{
    public class MultiSelectVariableTree : DXS.PCE.ControlLibrary.XmlTreeView.MultiSelectTreeview
    {
        private string lastSearchedText;
        private int NodeCount
        {
            get
            {
                if (Nodes == null || Nodes.Count <= 0)
                    return 0;
                var root = Nodes[0];
                int count = 1;
                CountRecursive(root, ref count);
                return count;
            }
        }

        private static void CountRecursive(TreeNode root, ref int count)
        {
            foreach (TreeNode cur in root.Nodes)
            {
                if (cur.Nodes.Count > 0)
                    CountRecursive(cur, ref count);
                count++;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            // Assume this is a search character a-z, A-Z, 0-9, etc.
            string sSearch;
            if(e.Shift && e.KeyCode.Equals(Keys.OemMinus))
                sSearch = "_";
            else
            {
                if (e.Shift)
                    return;
                sSearch = ((char)e.KeyValue).ToString();
            }

            string searchtxt = lastSearchedText + sSearch;
            if(!SearchNode(searchtxt, true))
            {
                SearchNode(sSearch, false);
                lastSearchedText = sSearch;
            }
            else
                lastSearchedText = searchtxt;
        }

        private bool SearchNode(string sSearch, bool appended)
        {
            TreeNode ndCurrent = SelectedNode;
            int nodeCount = 2 * NodeCount + 1;  
            while (nodeCount-- > 0 && Nodes.Count > 0)
            {
                if (ndCurrent.NextVisibleNode == null)
                    ndCurrent = Nodes[0];
                if(!appended)
                    ndCurrent = ndCurrent.NextVisibleNode;

                if (SearchUtil.NodeNameStartsWith(ndCurrent, sSearch))
                {
                    SelectSingleNode(ndCurrent);
                    return true;
                }
                if (appended)
                    ndCurrent = ndCurrent.NextVisibleNode;
            }
            return false;
        }
    }
}