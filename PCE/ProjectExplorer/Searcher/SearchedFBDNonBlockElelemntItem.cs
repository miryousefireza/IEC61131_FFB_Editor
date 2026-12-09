using System.Drawing;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    class SearchedFBDNonBlockElelemntItem:SearchedProjectItem
    {
        private readonly FBDNonBlockElelemnt element;
        public SearchedFBDNonBlockElelemntItem(XmlTreeNode relatedNode, FBDNonBlockElelemnt element) : base(relatedNode, element.Name)
        {
            columnNames = new[] { "Name", "Path" };
            this.relatedNode = relatedNode;
            this.element = element;
        }

        public override void showSelf()
        {
            if(element != null) element.ShowSelf();
        }

    }
}
