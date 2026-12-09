using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Find;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.ProjectExplorer
{
    public class ProjectSearcher
    {
        private static bool isCaseSensitive = false;
        private static bool isWholeword = false;
        private static FindDialog searchDialog;
        private static TreeNode searchRoot;
        private static TreeView treeView;

        public static TreeNode SearchRoot
        {
            get { return searchRoot; }
        }

        public static bool IsCaseSensitive
        {
            get { return isCaseSensitive; }
            set { isCaseSensitive = value; }
        }

        public static bool IsWholeword
        {
            get { return isWholeword; }
            set { isWholeword = value; }
        }


        public static TreeView TreeView
        {
            get { return treeView; }
        }

        public static void initiateSearch(XmlTreeView tree, int mode, List<FindOption> findOptions)
        {
            FindManager.Instance.SetTreeSearchItems(findOptions);
            initiateSearch(tree, mode);
        }

        public static void initiateSearch(XmlTreeView tree, int mode)
        {
            initiateSearch(tree, tree.SelectedNode ?? tree.TopNode, mode);
        }

     

        public static void initiateSearch(XmlTreeView tree, TreeNode sRoot, int mode)
        {
            treeView = tree;
            searchRoot = sRoot;
            if (searchRoot != null)
            {
                searchDialog = FindDialog.Instance;
                FindManager.Instance.SetLookInPath(searchRoot.FullPath);
                searchDialog.TopMost = true;
                searchDialog.Visible = false;
                FindDialog.Instance.InitializeFindComboBox(mode);
                searchDialog.ShowDialog(MainManager.MainPage);
            }
        }

        public static bool findSearchRoot()
        {
            string currentLookInPath = FindManager.Instance.getLookInPath();
            string fullPath = searchRoot != null ? searchRoot.FullPath : "Project";
            if (currentLookInPath != null && !currentLookInPath.Equals(fullPath))
            {
                searchRoot = findNewSearchRoot(currentLookInPath);
                if (searchRoot == null)
                {
                    DialogManager.ShowError(
                        "No such path found! ",
                        "Invalid Path Specified");
                    return false;
                }
            }

            return true;
        }

        public static string setSearchParameter(string field)
        {
            if (field == null)
                return field;

            field = field.Replace(".", "\\.");
            field = field.Replace("^", "\\^");
            field = field.Replace("$", "\\$");
            field = field.Replace("*", ".*");
            field = field.Replace("?", "\\S?");
            if (field == null || field.Trim().Equals(""))
                field = "\\S*";
            else if (isWholeword)
                field = "\\b" + field + "\\b";

            return field;
        }

        public static List<SearchedProjectItem> FindFBUsages(string name, XmlTreeNode relatedNode)
        {
            if(relatedNode == null)
                return new List<SearchedProjectItem>();

            return Search(SearchArg.Tag, relatedNode, "", name, "");
        }
        public static List<SearchedProjectItem> FindFBTagUsages(string blockTag, XmlTreeNode relatedNode)
        {
            if(relatedNode == null)
                return new List<SearchedProjectItem>();

            return Search(SearchArg.Tag, relatedNode, blockTag, "", "");
        }


        
        public static List<SearchedProjectItem> FindPinUsagesGlobally(FBDPin fbdPin)
        {
            var node = XmlTreeNodeType.Project.Instance.Node;
            return FindPinUsages(fbdPin, node);
        }

        public static List<SearchedProjectItem> FindPinUsagesLocally(FBDPin fbdPin)
        {
           // var node = fbdPin.RelatedTreeNode;
            var res = new List<SearchedProjectItem>();
            if (fbdPin == null || fbdPin.Container == null || fbdPin.Container.ParentBody == null || fbdPin.Container.ParentBody.PouBase==null)
                return res;
           if (fbdPin.Container.ParentBody is BodyFbd)
            {
                var bd = fbdPin.Container.ParentBody as BodyFbd;
                res.AddRange(bd.FindPinUsageInBody(fbdPin,bd.PouBase.PouFarinehType.Node));
            }
            return res;
        }

        //public static List<SearchedProjectItem> FindPinUsagesInControlStrategies(FBDPin fbdPin, XmlTreeNode node)
        public static List<SearchedProjectItem> FindPinUsages(FBDPin fbdPin, XmlTreeNode node)
        {
            var result = new List<SearchedProjectItem>();
           
            string blockTag = fbdPin.ContainerBlock.BlockTag; //fbdPin.ContainerBlock.DisplayTypeName;
            return result;
            var instances = FindFBTagUsages(blockTag, node);//FBUsages(blockTag, node);

            var pins = new List<Pair>();
            if(instances != null)
            foreach (SearchedProjectItem inst in instances)
            {
                var relatedNode = inst.RelatedNode.Tag as ISearchable;
                if (relatedNode != null)
                {
                    if (inst is SearchedBlockInstanceItem)
                    {
                        var block = inst as SearchedBlockInstanceItem;
                        FBDPin foundPin = block.FbBase.getPinByName(fbdPin.Name);
                        SearchUtil.AddUnexisting(pins, new Pair(foundPin, inst.RelatedNode));
                    }
                    else if (inst is SearchedLDElementItem)
                    {
                        var ldblock = inst as SearchedLDElementItem;
                        var ldFB = (LDFunction_FunctionBlockBase) ldblock.LdElement;
                        LDPin ldPin = ldFB.getPinByName(fbdPin.Name);
                        SearchUtil.AddUnexisting(pins, new Pair(ldPin, inst.RelatedNode));
                    }
                }
            }
            foreach (Pair pair in pins)
            {
                IPinBase relatedPin = pair.Pin;
                if (relatedPin != null)
                    foreach (FBDElementBase fbd in relatedPin.ConnectedElements)
                        SearchUtil.AddUnexisting(result, new SearchedPinUsageItem(fbd, pair.Node));
            }
            return result;
        }

        public static void listChildren(IList result, TreeNode root)
        {
            try
            {
                if (result == null)
                    result = new ArrayList();

                if (root != null && root is XmlTreeNode) 
                    SearchUtil.AddUnexisting(result, root);

                if (treeView == null)
                    treeView = MainManager.Instance.ProjectExplorerTree.XmlTreeView;
                TreeNodeCollection nodes = (root == null) ? treeView.Nodes : root.Nodes;
                foreach (XmlTreeNode cur in nodes)
                    listChildren(result, cur);

                /*          
                if (cur.Tag != null)
                {
                    SearchUtil.AddAllUnexisting(result, ((FarinehType) cur.Tag).listChildren());

                    if (cur.Nodes != null && cur.Nodes.Count > 0)
                        listChildren(result, cur);
                }
*/
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static bool isMatch(string text, string refrence)
        {
            try
            {
                if (text == null || refrence == null)
                    return true;

                if (isCaseSensitive)
                    return Regex.IsMatch(text, refrence);
                else
                    return Regex.IsMatch(text, refrence, RegexOptions.IgnoreCase);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        public static bool isExactMatch(string text, string refrence)
        {
            if (text == null || refrence == null)
                return false;

            try
            {
                if (isCaseSensitive)
                    return Equals(text, refrence);
                else
                    return string.Compare(text, refrence, true) == 0;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        public static List<SearchedProjectItem> Search(SearchArg arg, TreeNode root,
                                                       string tag, string type, string devOrClass)
        {
            tag = setSearchParameter(tag);
            type = setSearchParameter(type);
            devOrClass = setSearchParameter(devOrClass);

            var searchResult = new List<SearchedProjectItem>();

            var allChildren = new ArrayList();
            listChildren(allChildren, root);
            foreach (XmlTreeNode cur in allChildren)
            {
                SearchUtil.AddAllUnexisting(searchResult, SearchNode(arg, cur, tag, type, devOrClass));
            }
            return searchResult;
        }

        public static List<SearchedProjectItem> SearchNode(SearchArg arg, TreeNode root,
                                                           string tag, string type, string devOrClass)
        {
            ISearchable searchableNode;
            if (root == null)
                searchableNode = XmlTreeNodeType.Project.Instance;
            else
                searchableNode = root.Tag as ISearchable;

            if (searchableNode == null)
                return null;


            switch (arg)
            {
                case SearchArg.DDItemId:
                      var executionOrderResult2 = new List<SearchedProjectItem>();
                    SearchUtil.AddAllUnexisting(executionOrderResult2, searchableNode.Search(tag, null, null, arg));
                    return executionOrderResult2;
                    break;
                case SearchArg.Pin:
                case SearchArg.Variable:
                case SearchArg.Tag:
                    return searchableNode.Search(tag, type, devOrClass, arg);
                

                case SearchArg.ExecutionOrder:
                    var executionOrderResult = new List<SearchedProjectItem>();
                    SearchUtil.AddAllUnexisting(executionOrderResult, searchableNode.Search(tag, null, null, arg));
                    return executionOrderResult;

                default:
                    {
                        var res = new List<SearchedProjectItem>();
                        var s = searchableNode.Search(tag, null, null, SearchArg.All);
                        SearchUtil.AddAllUnexisting(res, s);

                        return res;
                    }
            }
        }

        #region SearchingANodeInTree

        private static TreeNode findNewSearchRoot(string flatPath)
        {
            string[] path = flatPath.Split('\\');
            if (path != null && path.Length > 0)
                foreach (TreeNode curNode in treeView.Nodes)
                {
                    if (searchLevel(curNode, 0, path) != null)
                        return searchLevel(curNode, 0, path);
                }

            return null;
        }

        private static TreeNode searchLevel(TreeNode root, int index, string[] path)
        {
            if (index < path.Length && root != null && root.Text.Equals(path[index]))
            {
                if (index + 1 == path.Length)
                    return root;

                foreach (TreeNode curRoot in root.Nodes)
                {
                    TreeNode rootTemp = searchLevel(curRoot, index + 1, path);
                    if (rootTemp != null)
                        return rootTemp;
                }
            }
            return null;
        }

        #endregion
    }

    internal class Pair
    {
        private XmlTreeNode node;
        private IPinBase pin;

        public Pair(IPinBase pinItem, XmlTreeNode node)
        {
            this.pin = pinItem;
            this.node = node;
        }

        public IPinBase Pin
        {
            get { return pin; }
            set { pin = value; }
        }

        public XmlTreeNode Node
        {
            get { return node; }
            set { node = value; }
        }


        public override bool Equals(object obj)
        {
            if (!(obj is Pair))
                return false;

            Pair newpiar = obj as Pair;

            return Equals(newpiar.Pin, pin);
        }
    }
}
