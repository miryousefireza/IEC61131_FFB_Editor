using System.Collections.Generic;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Main.Find;
using DXS.PCE.ProjectExplorer.Searcher;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class LDUnit : Standard1131PouFarinehType
    {
        public LDUnit(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
        }

        public override List<FindOption> FindOptions
        {
            get 
            {
                return GetLDFindOptions();
            }
        }

        public static List<FindOption> GetLDFindOptions()
        {
            var result = new List<FindOption>
                             {
                                 new FindOption(TreeSearchItems.Pin.ToString(), new[] {""}),
                                 new FindOption(TreeSearchItems.Variable.ToString(), new[] {""}),
                                 new FindOption(TreeSearchItems.BlockInstance.ToString(), new[] {""}),
                             };
            return result;
        }

        protected override PouBase CreatePou()
        {
            string pouName = treeView.NewNodeName("LD", PouRoot(node.Parent), true);
            return (PouBase) BodyLD.CreateNewLDBlock(pouName).Parent;
        }

        public override List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {
            var result = new List<SearchedProjectItem>();
            foreach (LadderElement elem in ((BodyLD)Pou.Body).Ladder.Elements)
                SearchUtil.AddUnexisting(result, elem.Find(txt, type, devClass, arg, Node));

            return result;
        }

        public override void ClearOnClose()
        {
        }
    }
}