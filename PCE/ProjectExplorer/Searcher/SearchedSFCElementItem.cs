using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchedSFCElementItem : SearchedProjectItem
    {
        private readonly SFCElement sfcElement;

        public SearchedSFCElementItem(SFCElement sfcElement, XmlTreeNode relatedNode)
            : base(relatedNode, sfcElement.Name)
        {
            this.sfcElement = sfcElement;
        }

        public SFCElement SfcElement
        {
            get { return sfcElement; }
        }

        public override void showSelf()
        {
            try
            {
                MainManager.Instance.OpenNodeInEditor(relatedNode);
                SFCEditor sfcEditor = sfcElement.SFCEditor;
                sfcEditor.BodySFC.DeselectAll();
                sfcEditor.Current = sfcElement;
                sfcElement.Select();
                sfcEditor.Focus();
                sfcEditor.RefreshSFC(sfcEditor);
            }
            catch{return;}
        }

        public override bool Equals(object obj)
        {
            if (!(obj is SearchedSFCElementItem))
                return false;

            return ((SearchedSFCElementItem) obj).sfcElement.Equals(sfcElement);
        }
    }
}