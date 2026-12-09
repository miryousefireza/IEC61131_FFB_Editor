using System.Collections.Generic;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Find;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class LDBody : Standard1131BodyFarinehType
    {
        public LDBody(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
        }

        protected override BodyTypeEnum GetBodyType()
        {
            return BodyTypeEnum.Ladder;
        }

        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            ClearUndoManager();
            RemoveAndDisposePage();
            base.DoAfterDelete(args);
        }


        public override List<FindOption> FindOptions
        {
            get
            {
                return LDUnit.GetLDFindOptions();
            }
        }

        public override void ClearOnClose()
        {
        }

    }
}
