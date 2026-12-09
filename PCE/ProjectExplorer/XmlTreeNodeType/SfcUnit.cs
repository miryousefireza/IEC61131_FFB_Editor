using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main.Find;
using DXS.PCE.ProjectExplorer.Searcher;
//using DXS.PCE.ProjectExplorer.VersionControl;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class SfcUnit : Standard1131PouFarinehType
    {
        public SfcUnit(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                //if (pouVCItem != null)
                //{
                //    pouVCItem.Dispose();
                //}
                //pouVCItem = new SfcVCItem(this);
            }
        }

        public override List<FindOption> FindOptions
        {
            get
            {
                return GetActionTransitionFindOptions();
            }
        }

        public static List<FindOption> GetActionTransitionFindOptions()
        {
            var result = new List<FindOption>
                             {
                                 new FindOption(TreeSearchItems.FBD.ToString(), new[] {"FBD-unit", "FBD-body"}),
                                 new FindOption(TreeSearchItems.ST.ToString(), new[] {"ST-unit", "ST-body"}),
                                 new FindOption(TreeSearchItems.IL.ToString(), new[] {"IL-unit", "IL-body"}),
                                 new FindOption(TreeSearchItems.Ladder.ToString(), new[] {"Ladder-unit",  "LD-body"}),
                             };
            result.AddRange(FbdUnit.GetFbdFindOptions());
            return result;
        }    

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            if ((args.ActionType == XmlTreeViewActionType.AddInteractive) && node.Nodes.Count == 0)
            {
                XmlTreeView.Instance.AddNonInteractiveToTreeNode("action-list", "Action List", "", null, node, false, true);
                XmlTreeView.Instance.AddNonInteractiveToTreeNode("transition-list", "Transition List", "", null, node, false, true);
            }
            else if (args.ActionType == XmlTreeViewActionType.AddXml)
            {
                XmlTreeView.Instance.AddNonInteractiveToTreeNode("action-list", "Action List", "", null, node, false, true);
                XmlTreeView.Instance.AddNonInteractiveToTreeNode("transition-list", "Transition List", "", null, node, false, true);
            }
        }

        protected override PouBase CreatePou()
        {
            string pouName = treeView.NewNodeName("SFC", PouRoot(node.Parent), true);
            return (PouBase) BodySFC.CreateNewSFCBlock(pouName).Parent;
        }

        public override List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {
            List<SearchedProjectItem> result = new List<SearchedProjectItem>();
            foreach (SFCElement elem in ((BodySFC) Pou.Body).SFC.Elements)
                SearchUtil.AddUnexisting(result, elem.Find(txt, type, devClass, arg, Node));
            return result;
        }

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType>{this};
                foreach (FarinehType farinehType in Children)
                {
                    res.AddRange(farinehType.RecursiveProjectServerItems);
                }
                return res;
            }
        }
        public override void ClearOnClose()
        {
        }
    }
}