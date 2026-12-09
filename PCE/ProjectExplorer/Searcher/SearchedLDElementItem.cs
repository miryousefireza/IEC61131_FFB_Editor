using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchedLDElementItem : SearchedProjectItem
    {
        public LadderElement LdElement
        {
            get { return ldElement; }
        }

        private readonly LadderElement ldElement;

        public SearchedLDElementItem(LadderElement ldElement, XmlTreeNode relatedNode)
            : base(relatedNode, (ldElement.Name == null || ldElement.Name.Equals("")) ? ldElement.ElemTypeName : ldElement.Name)
        {
            this.ldElement = ldElement;
        }

        public override void showSelf()
        {
            try
            {
                MainManager.Instance.OpenNodeInEditor(relatedNode);
                var ladderEditor = (LadderEditor) ldElement.Editor;
                ladderEditor.BodyLD.DeselectAll();
                ldElement.Select();
                ladderEditor.Focus();
                ladderEditor.RefreshLadder(ladderEditor);
            }
            catch {return; }
        }
    } 
    
    public class SearchedLDFBItem : SearchedProjectItem
    {
        private readonly LDFunction_FunctionBlockBase ldfb;

        public SearchedLDFBItem(LDFunction_FunctionBlockBase ldfb, XmlTreeNode relatedNode)
            : base(relatedNode, new[] { "Tag", "Path", "Type" })
        {
            this.ldfb = ldfb;
            values = new[] { ldfb.InstanceName, relatedNode.FullPath, ldfb.PouType };
        }

        public override void showSelf()
        {
            try
            {
                MainManager.Instance.OpenNodeInEditor(relatedNode);
                var ladderEditor = (LadderEditor) ldfb.Editor;
                ladderEditor.BodyLD.DeselectAll();
                ldfb.Select();
                ladderEditor.Focus();
                ladderEditor.RefreshLadder(ladderEditor);
            }
            catch {return;}
        }
    }
}
