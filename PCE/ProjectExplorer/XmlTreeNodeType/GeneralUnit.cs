using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;


namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class GeneralUnit : Standard1131PouFarinehType
    {
        public GeneralUnit(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            Pou = (PouBase)extraObject;
        }
    
        public override void DoAfterAdd( XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
        }

        protected override PouBase CreatePou()
        {
            throw new System.NotImplementedException();
        }

        public override void ClearOnClose()
        {
        }
    }
}