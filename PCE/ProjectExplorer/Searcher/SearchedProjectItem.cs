using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchedProjectItem
    {
        protected XmlTreeNode relatedNode;
        protected string[] columnNames;
        protected string[] values;

        protected SearchedProjectItem(XmlTreeNode relatedNode, string[] columnNames)
        {
            this.columnNames = columnNames;
            this.relatedNode = relatedNode;
        }

        public SearchedProjectItem(XmlTreeNode relatedNode, string value)
        {
            columnNames = new[]{"Name", "Path"};
            values = new[]{value, relatedNode.getFullPath()};
            this.relatedNode = relatedNode;
        }

        public virtual string getValue(int index)
        {
            if (index < values.Length)
                return values[index];
            return "";
        }

        public string getColumnName(int index)
        {
            if (index < columnNames.Length)
                return columnNames[index];
            return null;
        }

        public virtual FBDNonBlockElelemnt FbdVariable
        {
            get{ return null;}
        }

        public int ColumnCount()
        {
            if (columnNames != null)
                return columnNames.Length;
            return 0;
        }

        public string[] ColumnNames
        {
            get { return columnNames; }
        }

        public string[] Values
        {
            get { return values; }
        }

        public XmlTreeNode RelatedNode
        {
            get { return relatedNode; }
        }

        public virtual void showSelf()
        {
            try
            {
                var treeView = (XmlTreeView) relatedNode.TreeView;
                treeView.SelectAndShowNode(relatedNode);
                MainManager.Instance.OpenNodeInEditor(relatedNode);
            }
            catch{return;}
        }
    }
}
