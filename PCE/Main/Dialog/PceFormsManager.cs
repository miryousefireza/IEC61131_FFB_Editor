using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Integration;
using RndLabel;

namespace DXS.PCE.Main.Dialog
{
    public class PceFormsManager
    {
        internal Form SelectedForm { get; set; }
        internal System.Windows.Controls.UserControl WpfUserControl { get; set; }

        public PceFormsManager()
        {
            
        }

        public PceFormsManager(Form form, System.Windows.Controls.UserControl wpfUserControl = null)
        {
            SelectedForm = form;
            WpfUserControl = wpfUserControl;
        }

        public void SetWpfForm(Form form, System.Windows.Controls.UserControl wpfUserControl = null)
        {
            SelectedForm = form;
            WpfUserControl = wpfUserControl;
        }

        internal virtual DialogResult ShowDialog()
        {
#if WPF
            if (WpfUserControl != null)
            {
                SelectedForm.Controls.Clear();
                ElementHost host = new ElementHost();
                host.Dock = DockStyle.Fill;
                host.Child = WpfUserControl;
                SelectedForm.Controls.Add(host);
                WpfUserControl.Tag = SelectedForm;
            }
#endif


            return SelectedForm.ShowDialog();
        }
    }
}
