using System;
using System.Collections;
using System.Windows.Forms;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class ListViewComparer : IComparer //this is a singleton class
    {
        private bool forward;
        private int col;
        private static ListViewComparer instance;

        public static ListViewComparer getInstance(int col)
        {
            if (instance == null || instance.col != col)
                instance = new ListViewComparer(col, true);
            else
                instance.forward = !instance.forward;
            return instance;
        }

        private ListViewComparer(int col, bool forward)
        {
            this.col = col;
            this.forward = forward;
        }

        public int Compare(object x, object y)
        {
            String xText = ((ListViewItem)x).SubItems[col].Text;
            String yText = ((ListViewItem)y).SubItems[col].Text;
            if (forward)
                return String.Compare(xText, yText);
            else
                return String.Compare(yText, xText);
        }
    }
}