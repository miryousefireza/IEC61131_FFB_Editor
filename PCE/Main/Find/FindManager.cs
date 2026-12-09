using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.Main.Find
{
    public class FindManager
    {
        private static FindManager instance;

        public static FindManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new FindManager();
                return instance;
            }
        }

        public static FindManager ExistingInstance
        {
            get { return instance; }
        }

        public static int Mode
        {
            get { return mode; }
            set { mode = value; }
        }

        public static FindOption[] TreeSearchItems
        {
            get { return treeSearchItems; }
            set { treeSearchItems = value; }
        }

        public static FindOption[] PageSearchItems
        {
            get { return pageSearchItems; }
        }


        private static FindOption[] treeSearchItems;
        private static readonly FindOption[] pageSearchItems;
        public static bool IsCaseSensitive;
        public static bool IsWholeWord;
        private static int mode;
        internal static List<SearchedProjectItem> result;
        internal static int index;
        private static string preTagName;

        public void SetTreeSearchItems(List<FindOption> addingItems)
        {
            if (addingItems == null)
                return;

            treeSearchItems = new FindOption[addingItems.Count + 1];
            treeSearchItems[0] = new FindOption(Find.TreeSearchItems.All.ToString(), new[] {""});

            int i = 1;
            foreach (FindOption o in addingItems)
                treeSearchItems[i++] = o;
        }

        static FindManager()
        {
            pageSearchItems = new FindOption[5];
            PageSearchItems[0] = new FindOption(Find.TreeSearchItems.All.ToString(), new[] {""});
            PageSearchItems[1] = new FindOption(Find.TreeSearchItems.Pin.ToString(), new[] {""});
            PageSearchItems[2] = new FindOption(Find.TreeSearchItems.Variable.ToString(),
                                                new[] {""});
            PageSearchItems[3] = new FindOption(Find.TreeSearchItems.BlockInstance.ToString(),
                                                new[] {""});
            PageSearchItems[4] = new FindOption(Find.TreeSearchItems.Channel.ToString(),
                                                new[] {""});
        }

       

        public List<SearchedProjectItem> Search(TreeNode root)
        {
            var searchableNode = root.Tag as ISearchable;
            if (searchableNode == null)
                return null;

            string vname = ProjectSearcher.setSearchParameter(FindDialog.Instance.varName.Text);
            string vtype = ProjectSearcher.setSearchParameter(FindDialog.Instance.varType.Text);
            string vclass = ProjectSearcher.setSearchParameter(FindDialog.Instance.classCombo.Text);

            string tname = ProjectSearcher.setSearchParameter(FindDialog.Instance.tagInstNameTxt.Text);
            string ttype = ProjectSearcher.setSearchParameter(FindDialog.Instance.typeNameTxt.Text);
            string tdevice = ProjectSearcher.setSearchParameter(FindDialog.Instance.deviceNameTxt.Text);

            var selected =
                (TreeSearchItems)
                Enum.Parse(typeof (TreeSearchItems), FindDialog.Instance.findCombo.SelectedItem.ToString());
            switch (selected)
            {
                case Find.TreeSearchItems.Pin:
                    {
                        string dev = FindDialog.Instance.classCombo.Text;
                        if (dev != null && dev.Equals("All"))
                            dev = "";
                        return ProjectSearcher.SearchNode(SearchArg.Pin, root, vname, vtype, dev);
                    }
                case Find.TreeSearchItems.Variable:
                    return
                        ProjectSearcher.SearchNode(SearchArg.Variable, root, vname, vtype, vclass);

                case Find.TreeSearchItems.BlockInstance:
                    return
                        ProjectSearcher.SearchNode(SearchArg.Tag, root, tname, ttype, tdevice);
                
                case Find.TreeSearchItems.ExecutionOrder:
                    return ProjectSearcher.SearchNode(SearchArg.ExecutionOrder, root, FindDialog.Instance.tagName.Text,
                                                        ttype, tdevice);
                case Find.TreeSearchItems.DDItemId:
                    return ProjectSearcher.SearchNode(SearchArg.DDItemId, root, FindDialog.Instance.tagName.Text,
                                                        ttype, tdevice);
                default:
                    if (FindDialog.Instance.findCombo.SelectedItem != null &&
                        FindDialog.Instance.findCombo.SelectedItem is FindOption)
                    {
                        var res = new List<SearchedProjectItem>();
                        var option = FindDialog.Instance.findCombo.SelectedItem as FindOption;

                        string tgName = ProjectSearcher.setSearchParameter(FindDialog.Instance.tagName.Text);
                        if (Mode == 0)
                            SearchUtil.AddAllUnexisting(res, searchableNode.NodeMatch(tgName, option.SearchValue));

                        SearchUtil.AddAllUnexisting(res,
                                                    searchableNode.Search(FindDialog.Instance.tagName.Text, null, null,
                                                                          TreeSearchItemToSearchArg(selected)));

                        return res;
                    }
                    break;
            }
            return null;
        }

        private static SearchArg TreeSearchItemToSearchArg(TreeSearchItems item)
        {
            try
            {
                var ret = (SearchArg) Enum.Parse(typeof (SearchArg), item.ToString());
                return ret;
            }
            catch
            {
                return SearchArg.All;
            }
        }

        public void SetLookInPath(string path)
        {
            path = path.Replace("\\", ".");
            FindDialog.Instance.lookInTxt.Text = path;
        }

        public string getLookInPath()
        {
            string path = FindDialog.Instance.lookInTxt.Text;
            return path.Replace(".", "\\");
        }

        internal static void AddToHistory(string txt)
        {
            if (!FindDialog.history.Contains(txt))
            {
                FindDialog.history.Add(txt);
            }
        }


        internal void ShowNeighbour(int i)
        {
            if (result == null || String.Compare(FindDialog.Instance.TagName.Text, preTagName, true) != 0)
            {
                preTagName = FindDialog.Instance.TagName.Text;
                IsCaseSensitive = FindDialog.Instance.matchCaseChkBox.Checked;
                IsWholeWord = FindDialog.Instance.wholeWordChkBox.Checked;
                ProjectSearcher.IsCaseSensitive = IsCaseSensitive;
                ProjectSearcher.IsWholeword = IsWholeWord;

                if (ProjectSearcher.findSearchRoot())
                {
                    index = 0;
                    result = new List<SearchedProjectItem>();
                    if (Mode == 0) //Search originated from tree
                    {
                        var allChildren = new ArrayList();
                        ProjectSearcher.listChildren(allChildren, ProjectSearcher.SearchRoot);
                        foreach (XmlTreeNode cur in allChildren)
                        {
                            SearchUtil.AddAllUnexisting(result, Search(cur));
                        }
                    }
                    else //Search originated from editor
                    {
                        SearchUtil.AddAllUnexisting(result, Search(ProjectSearcher.SearchRoot));
                    }
                }
            }
            if (result != null)
                if (index >= 0 && index < result.Count)
                {
                    result[index].showSelf();
                    if (i == 1)
                        index = (index == result.Count - 1) ? 0 : index + 1;
                    else if (i == -1)
                        index = (index == 0) ? result.Count - 1 : index - 1;
                }
        }
    }
}