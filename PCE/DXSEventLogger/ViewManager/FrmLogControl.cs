using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DXS.EventLogger.ViewManager
{
    public partial class FrmLogControl : Form
    {
        public FrmLogControl(string appName)
        {
            InitializeComponent();
            ucLogControl1.ApplicationName = appName;
            ucLogControl1.RefreshCatagories();
        }

        private void FrmLogControl_FormClosing(object sender, FormClosingEventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            ucLogControl1.ForceSaveCatgories();
            ucLogControl1.ClearAllCategoriesOnClosing();
            GC.Collect();
            Cursor = Cursors.Default;
        }

        private void FrmLogControl_FormClosed(object sender, FormClosedEventArgs e)
        {
            EventLoggerIntrface.FrmLogControl = null;
        }

        public void DoAutoRefresh()
        {
            ucLogControl1.DoAutoRefresh();
        }

        public void SetectTreeNode(string nodeName)
        {
            ucLogControl1.SetectTreeNode(nodeName);
        }
    }
}