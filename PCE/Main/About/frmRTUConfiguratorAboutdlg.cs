using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace DXS.PCE.Main.About
{
    public partial class frmRTUAboutdlg : Form
    {
        public frmRTUAboutdlg()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Aboutdlg_Load(object sender, EventArgs e)
        {
            TextReader tr1 = new StreamReader(Configs.PCEVersionInfo);
            PCEVersion.Text = tr1.ReadLine();
            TextReader tr2 = new StreamReader(Configs.ResourcesVersionInfo);
            resourcesVersion.Text = tr2.ReadLine();
            
            productLabel.Text = "Copyright 2012 Farineh Fanavar Co. All rights reserved";
            siteLinkLabel.Text = "www.Farineh.com";
            pictureBox1.Visible = false;
            pictureBox2.Visible = true;

            warningLabel.Text = "Warning: This computer program is protected by copyright law" + '\n'
                                + "and international treaties. Unauthorized reproduction or" + '\n'
                                + "distribution of this program, or any portion of it, may result" + '\n'
                                + "in severe civil and criminal penalties, and will be prosecuted" + '\n'
                                + "to the maximum extent possible under the law.";

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
