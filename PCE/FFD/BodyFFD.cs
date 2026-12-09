using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.FFD
{
    [Serializable]
    public class BodyFFD : BodyFbd
    {
        private PartialVersion deploymentVersion = new PartialVersion();
        public BodyFFD(BodyContainer bodyContainer, XmlNode node, VariableManager vm, PouBase pouBase)
            : base(node, vm, bodyContainer, pouBase)
        {
            UndoRedoCommandManager.Instance.AddBodyOnLoad(this);
        }

        public BodyFFD(BodyContainer bodyContainer, VariableManager variableManager)
            : base(bodyContainer, variableManager)
        {
            SetLoadedVersion(new FullVersion());
            UndoRedoCommandManager.Instance.AddBodyOnLoad(this);
        }

        public static BodyFFD CreateNewFFDBody(string name)
        {
            PouBase pou = new PouFF(name, PouType.Program, BlockPouTypeEnum.None);
            pou.Category = "User Defined";
            pou.Body = new BodyFFD(pou, pou.VariableManager);
            pou.DDItemID = 0;
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodyFFD;
        }

        protected override string getBodyName()
        {
            return "FFD";
        }

        public override Page GetPage()
        {
            try
            {
                if (Page != null && !Page.IsDisposed)
                {
                    return Page;
                }
                Page = new Page();
                var gofbEditor = new GoFBDEditorFF(this, PouBase.VariableManager);
                Page.Editor = gofbEditor;
                if (Page.Editor!=null)
                    Page.Editor.PropertyGrid = MainManager.PropertyGrid;
                //gofbEditor.Left -= 250;
                //gofbEditor.Width += 250;
                EditorBase = Page.Editor;
                if (Page.Editor != null)
                    Page.Text = Page.Editor.BodyBase.BodyName;
                return Page;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return page;
        }

        public override FullVersion FullVersion
        {
            get
            {
                return new FullVersion(GraphicalVersion, bodyVersion, deploymentVersion);
            }
            set
            {
                GraphicalVersion.Value = value.Graphical.Value;
                Bodyversion.Value = value.Logical.Value;
                deploymentVersion.Value = value.VariableRelated.Value;
            }
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            if ((UndoManager != null && UndoManager.NeedsVariableVersionUpdate()))
                deploymentVersion.Update();
        }

        public List<FbdFunctionBlock> ChangedBlocks
        {
            get
            {
                var res = new List<FbdFunctionBlock>();
                foreach (var changedBlock in changedBlocks.Keys)
                {
                    var fb = (FbdFunctionBlock )changedBlocks[changedBlock];
                    res.Add(fb);
                }
                foreach (FBDElementBase element in Elements)
                    if (element is FbdFunctionBlock )
                {
                    var fb = (FbdFunctionBlock) element;
                    if (fb.RelatedVariable.PouVersion != null)
                        if (fb.RelatedVariable.PouVersion!=fb.Pou.Version)
                            res.Add(fb);//fb.Pou.Body.EditorBase.UndoManager
                }
                return res;
            }
            set
            {
                try
                {
                    changedBlocks.Clear();
                    foreach (FbdFunctionBlock block in value)
                        if (block.BlockTag!=null)
                        changedBlocks.Add(block.BlockTag, block);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

    }
}