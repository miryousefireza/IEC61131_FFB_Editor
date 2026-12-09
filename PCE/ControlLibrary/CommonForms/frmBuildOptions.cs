using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.CommonForms.WPF;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    public partial class frmBuildOptions : Form
    {

        public frmBuildOptions()
        {
            InitializeComponent();
        }

        public BuildOptionController BuildOptionController { get; set; }

      

#if WPF
        private WpfBuildOptions _wpfBuildOptions;
        WpfBuildOptions WpfBuildOptions
        {
            get
            {
                if (_wpfBuildOptions == null)
                {
                    var elementHost = this.Controls[0] as System.Windows.Forms.Integration.ElementHost;
                    _wpfBuildOptions = elementHost.Child as WpfBuildOptions;
                }
                return _wpfBuildOptions;
            }
        }
#endif



        public bool ConfigBuildOptions()
        {
            if (Main.Migrate.MainManager.CommandLineShowDialog)
                return true;
            
            if (this.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                
                return true;
            }
            return false;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            BtnOkClicked();
        }

        public void BtnOkClicked()
        {
                    
                btnOk.DialogResult = DialogResult.Yes;
                DialogResult = DialogResult.OK;
          

            Close();
        }

        private void frmBuildOptions_Load(object sender, EventArgs e)
        {
           
        }
    }
}
