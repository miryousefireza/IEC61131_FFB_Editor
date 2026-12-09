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
    public partial class FrmLogClearPassword : Form
    {
        public FrmLogClearPassword()
        {
            InitializeComponent();
        }

        public void InitForm(string message, string caption)
        {
            label1.Text = message;
            if (!string.IsNullOrEmpty(caption))
                this.Text = caption;            
        }

        public string Password
        {
            get { return txtPassword.Text; }
        }
    }
}
