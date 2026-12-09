using System;
using System.Collections.Generic;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Find;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class ILBody : Standard1131BodyFarinehType
    {
        public ILBody(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
        }

        protected override BodyTypeEnum GetBodyType()
        {
            return BodyTypeEnum.IL;
        }

        public override void DoAfterDelete( XmlTreeViewAfterDoAction args)
        {
            try
            {
                ClearUndoManager();
                RemoveAndDisposePage();
                base.DoAfterDelete(args);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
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