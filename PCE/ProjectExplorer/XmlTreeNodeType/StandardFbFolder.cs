using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.ControlLibrary.XmlTreeView;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class StandardFbFolder : FarinehType
    {
        public StandardFbFolder(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
        }

      
        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
        }

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                return new List<FarinehType> { this };
            }
        }
        public override void ClearOnClose()
        {
        }
    }
}