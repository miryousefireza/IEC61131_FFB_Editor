using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main;
using DXS.PCE.Main.Find;
using DXS.PCE.ControlLibrary.ImportFFB;
using DXS.PCE.DataTypes;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class FfbRoot : FfbFolder
    {
        private static FfbRoot instance;
        private ToolStripMenuItem ImportExternal;


        public static FfbRoot Instance
        {
            get { return instance; }
        }

        public FfbRoot(XmlTreeNode node, object extraObject, XmlTreeView treeView) : base(node, extraObject, treeView)
        {
            instance = this;
        }

        public override List<FindOption> FindOptions
        {
            get
            {
                return FfbRoot.GetLibraryFindOptions();
            }
        }

     //   public override string NodePath
     //   {
     //       get { return Configs.LibraryPath; }
       // }


        public static List<FindOption> GetLibraryFindOptions()
        {
            return new List<FindOption>
                       {
                           new FindOption(TreeSearchItems.Pin.ToString(), new[] {""}),
                           new FindOption(TreeSearchItems.Variable.ToString(), new[] {""}),
                           new FindOption(TreeSearchItems.BlockInstance.ToString(), new[] {""}),
                           new FindOption(TreeSearchItems.SFC.ToString(), new[] {"SFC-unit"}),
                           new FindOption(TreeSearchItems.FBD.ToString(), new[] {"FBD-unit", "FBD-body"}),
                           new FindOption(TreeSearchItems.ST.ToString(), new[] {"ST-unit", "ST-body"}),
                           new FindOption(TreeSearchItems.IL.ToString(), new[] {"IL-unit", "IL-body"}),
                           new FindOption(TreeSearchItems.Ladder.ToString(), new[] {"Ladder-unit"}),
                           new FindOption(TreeSearchItems.FFB.ToString(),
                           new[] {"SFC-unit", "FBD-unit", "ST-unit", "IL-unit", "Ladder-unit"}),
                           new FindOption(TreeSearchItems.Folder.ToString(), new[]
                                                                                 {
                                                                                     "function-block-folder",
                                                                                     "shaded-folder",
                                                                                     "standard-fb-folder"
                                                                                     , "ffb-folder"
                                                                                 }),
                           new FindOption(TreeSearchItems.DDItemId.ToString(), new[] {""})
                       };
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddXml)
                {
                    if (!Directory.Exists(NodePath))
                    {
                        Directory.CreateDirectory(NodePath);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        [Browsable(false)]
        public override string NodePath
        {
            get { return Configs.FfbLibraryPath; }
        }

        public override TreeNode PouRoot(TreeNode parentNode)
        {
            if (parentNode == null)
                return Project.Instance.Node;
            var current = parentNode;
            while (current != null && !(current.Tag is Project))
                current = current.Parent;

            return current ?? Project.Instance.Node;
        }
       

        public override void SetInstanceToNull()
        {
            instance = null;
        }

        public List<PouBase> FlexiblePous
        {
            get
            {
                var res = new List<PouBase>();
                foreach (PouFarinehType pouFarinehType in SubPouFarinehTypes)
                    res.Add(pouFarinehType.Pou);
                return res;
            }
        }
    }
}