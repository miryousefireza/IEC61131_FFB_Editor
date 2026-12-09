using DXS.PCE.FFB.FBD;
using Northwoods.Go;

namespace DXS.PCE.Main.Overview
{
    public static class OverviewManager
    {
        public static OverviewUI OverviewUI
        {
            get
            {
                return Main.Migrate.MainManager.OverviewUI;
            }
        }
        public static GoOverview GoOverview
        {
            get
            {
                return OverviewUI.GoOverview;
            }
        }


        internal static GoFbdEditorBase CurrentEditor { get; set; }
        public static void ShowPage(Page page)
        {
            if (page.Editor is GoFbdEditorBase)
            {
                //GoOverview.AllowCopy = false;
                //GoOverview.AllowDelete = false;
                //GoOverview.AllowDragOut = false;
                //GoOverview.AllowDrop = false;
                //GoOverview.AllowEdit = false;
                //GoOverview.AllowInsert = false;
                //GoOverview.AllowLink = false;
                //GoOverview.ArrowMoveLarge = 10F;
                //GoOverview.ArrowMoveSmall = 1F;
                //GoOverview.BackColor = System.Drawing.Color.White;
                //GoOverview.DocScale = 0.125F;
                //GoOverview.DragsRealtime = true;
                //GoOverview.Location = new System.Drawing.Point(161, 220);
                ////GoOverview.Name = "goOverview1";
                //GoOverview.ShowsNegativeCoordinates = false;
                //GoOverview.Size = new System.Drawing.Size(307, 164);
                //GoOverview.TabIndex = 3;
                ////GoOverview.Text = "goOverview1";

                
                //CurrentEditor = page.Editor as GoFbdEditorBase;
                //GoOverview.Observed = CurrentEditor;
                GoOverview.Observed = page.Editor as GoFbdEditorBase;
                
            }
        }
    }
}
