using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class FbdErrorItem : ErrorListItem
    {

        public FbdFunctionBlock FbdFunctionBlock { get; set; }

        public override void ShowError()
        {
            base.ShowError();
            DesktopManager.Instance.OpenEditor(null , "", null);
        }
    }
}