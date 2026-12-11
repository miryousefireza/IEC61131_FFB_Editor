using System;
using Syncfusion.Windows.Forms.Tools.XPMenus;

namespace DXS.PCE.Main.Migrate
{
    public partial class MainFormNew
    {
        private IMdiDocumentHostAdapter CreateMdiDocumentHostAdapter()
        {
            return new LegacySyncfusionMdiAdapter(
                this,
                tabbedMDIManager,
                mainFrameBarManager1,
                new[] { bar1, barZoom, barFile, barBuild, barEdit, barViewToolboxes, barHelp, tbSelect },
                pbiIOPinsView,
                () => MainManager.CurrentTheme);
        }
    }
}
