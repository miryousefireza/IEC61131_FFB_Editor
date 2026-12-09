using System.Collections.Generic;
using System.IO;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using System.ComponentModel;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class FfbFolder : FolderFarinehType
    {
        public string FolderName
        {
            get { return NodeName; }
            set { NodeName = value; }
        }

        public string FolderPath
        {
            get { return NodePath; }
        }

        public FfbFolder(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
        }

        protected string GetInnerFolderType(string folderPath)
        {
            return "ffb-folder";
        }

        protected override string GetInnerFileType(string filePath)
        {
            PouBase pou = 
                PouBase.LoadPouFrom(Path.GetFileNameWithoutExtension(filePath), filePath,
                                    /*BlockStandardTypeEnum.Standard1131, */null);
            return Standard1131PouFarinehType.GetStandard1131PouTypeName(pou.Body.BodyType);
        }

        public override void ClearOnClose()
        {
        }
        public bool IsFlexibleFolder
        {
            get
            {
                var par = this.ParentFarinehType as FfbFolder;
                if (this is FfbRoot)
                    return true;
                if (par != null)
                    return (par.IsFlexibleFolder);
                return false;
            }
        }
        public override List<Searcher.SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {
            var res = new List<Searcher.SearchedProjectItem>();            
            if (arg == SearchArg.DDItemId || arg == SearchArg.All)
            {
                foreach (var child in this.Children)
                {
                    var pouFarinehType = child as PouFarinehType;
                    if (pouFarinehType != null && pouFarinehType.Pou != null && pouFarinehType.Pou.UserDefined)
                    {
                        if (string.Equals(txt, pouFarinehType.Pou.DDItemID.ToString()))
                        {
                            var searchRes = new Searcher.SearchedProjectItem(pouFarinehType.Node,
                                                                             txt);
                            res.Add(searchRes);
                        }
                    }
                    
                    
                }

            }
            return res;
        }
    }
}