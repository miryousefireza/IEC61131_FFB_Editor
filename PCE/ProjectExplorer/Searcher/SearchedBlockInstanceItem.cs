using System;
using System.Drawing;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchedBlockInstanceItem : SearchedProjectItem
    {
        private readonly FbdFunctionFunctionBlockBase fbBase;

        public SearchedBlockInstanceItem(FbdFunctionFunctionBlockBase functionFunctionBlockBase, XmlTreeNode parentNode)
            : base(parentNode, new[] { "Tag", "Path", "Type", "Device" })
        {
            try
            {
                fbBase = functionFunctionBlockBase;
                string type = functionFunctionBlockBase.DisplayTypeName ?? "No Type";
                if (functionFunctionBlockBase is FbdFunctionBlock)
                {
                    var fb = (FbdFunctionBlock) functionFunctionBlockBase;
                    string device = (fb.DeployedOnDevice == null)
                                        ? "Not Deployed"
                                        : fb.DeployedOnDevice.NodeName ?? "Not Deployed";
                    values = new[] { fb.InstanceName, relatedNode.FullPath, type, device };
                }
                else if(functionFunctionBlockBase is FBDFunction)
                {
                    var fc = (FBDFunction)functionFunctionBlockBase;
                    values = new[] { fc.DisplayInstanceName, relatedNode.FullPath, type, "NA"};
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public SearchedBlockInstanceItem(FbdFunctionBlock fbBase, XmlTreeNode parentNode)
            : base(parentNode, new[] { "Tag", "Path", "Type", "Device" })
        {
            try
            {
                this.fbBase = fbBase;
                string type = fbBase.TypeName ?? "No Type";
                string device;
                {
                    var block = fbBase;
                    device = (block.DeployedOnDevice == null)
                                 ? "Not Deployed"
                                 : block.DeployedOnDevice.NodeName ?? "Not Deployed";
                }
                values = new[] { fbBase.BlockTag, relatedNode.FullPath, type, device };
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public FbdFunctionFunctionBlockBase FbBase
        {
            get { return fbBase; }
        }

        public override void showSelf()
        {
            if(fbBase != null) fbBase.ShowSelf();
        }
    }
}
