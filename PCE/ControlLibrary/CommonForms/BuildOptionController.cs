using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DXS.PCE.ControlLibrary.CommonForms.WPF;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    public class BuildOptionController : PceFormsManager
    {

      
        public BuildOptionController()
        {
            var form = new frmBuildOptions();
            form.BuildOptionController = this;
            var wpfCheckOption = new WpfBuildOptions();
            SetWpfForm(form, wpfCheckOption);
        }

        public bool ConfigBuildOptions()
        {
            if (Main.Migrate.MainManager.CommandLineShowDialog)
                return true;
            if (ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                   return true;
            }
            return false;
        }


    }
}
