using System.Collections.Generic;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Main.Find;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class STUnit : Standard1131PouFarinehType
    {

        public string FilePath
        {
            get { return PouFilePath; }
        }


        public STUnit(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
        }

        protected override PouBase CreatePou()
        {
            string pouName = treeView.NewNodeName("ST", PouRoot(node.Parent), true);
            return (PouBase)BodyST.CreateNewSTBlock(pouName).Parent;
        }

        public override List<FindOption> FindOptions
        {
            get
            {
                return GetEmptyList();
            }
        }

        public override void ClearOnClose()
        {
        }

    }
}