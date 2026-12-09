using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Find;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class TransitionList : FarinehType
    {
        public TransitionList(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddExternal)
                {
                    var parent = node.Parent.Tag as SfcUnit;
                    if (parent == null) return;
                    PouBase pou = parent.Pou;
                    if (pou == null)
                    {
                        return;
                    }
                    foreach (Transition transition in pou.Transitions)
                    {
                        XmlTreeView.Instance.AddNonInteractiveToTreeNode(
                            Standard1131BodyFarinehType.GetStandard1131BodyTypeName(transition.Body.BodyType),
                            transition.Name, "",
                            null, node, false, true);
                    }
                }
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
                return SfcUnit.GetActionTransitionFindOptions();
            }
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            node.Type.Rename = "disable";
            var upper = base.GetContextMenuStrip();
            return upper;
        }

       [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType> { this };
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