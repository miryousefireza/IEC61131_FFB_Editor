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
    public partial class frmMecoAbout : Form
    {
        public frmMecoAbout()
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
            tbPCEVersion.Text += tr1.ReadLine();
            TextReader tr2 = new StreamReader(Configs.ResourcesVersionInfo);
            tbResourcesVersion.Text += tr2.ReadLine();
            pbFarinehPCE.Visible = false;
            pbFarinehPCE.Visible = false;
           
                productLabel.Text = "Copyright 2012 Farineh Fanavar Co. All rights reserved";
                siteLinkLabel.Text = "www.Farineh.com";
                pbFarinehPCE.Visible = true;
           
           
            warningLabel.Text = "Warning: This computer program is protected by copyright law" + '\n'
                                + "and international treaties. Unauthorized reproduction or" + '\n'
                                + "distribution of this program, or any portion of it, may result" + '\n'
                                + "in severe civil and criminal penalties and will be prosecuted" + '\n'
                                + "to the maximum extent possible under the law.";
            warningLabel.Visible = false;
            tbCopyrightWarning.Text = "Warning: This computer program is protected by copyright law" +
                                 "and international treaties. Unauthorized reproduction or" + 
                                 "distribution of this program, or any portion of it, may result" + 
                                 "in severe civil and criminal penalties and will be prosecuted" + 
                                 "to the maximum extent possible under the law.";

        }

        private void pbApatLogo_Click(object sender, EventArgs e)
        {

        }

        private void pbMecoLogo_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
