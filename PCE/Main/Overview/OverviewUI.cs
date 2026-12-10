using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.Overview
{
    public partial class OverviewUI : UserControl
    {
        public OverviewUI()
        {
            InitializeComponent();
        }

        public void Clear()
        {
            OverviewManager.GoOverview.Observed = null;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            var curpage = (Page)MainManager.WindowLayoutHost.GetActiveMdiChild();
            OverviewManager.GoOverview.Observed = (curpage.Editor as GoFbdEditorBase);
            //this.goOverview1.Observed = (curpage.Editor as GoFbdEditorBase);
        }

        public void PreDispose()
        {
            OverviewManager.GoOverview.Observed = null;

        }
    }
}
