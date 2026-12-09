namespace DXS.PCE.Main.About
{
    partial class frmMecoAbout
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMecoAbout));
            this.okButton = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tbResourcesVersion = new System.Windows.Forms.TextBox();
            this.tbPCEVersion = new System.Windows.Forms.TextBox();
            this.tbCopyrightWarning = new System.Windows.Forms.TextBox();
            this.siteLinkLabel = new System.Windows.Forms.LinkLabel();
            this.warningLabel = new System.Windows.Forms.Label();
            this.PCEVersion = new System.Windows.Forms.Label();
            this.productLabel = new System.Windows.Forms.Label();
            this.versionLabel = new System.Windows.Forms.Label();
            this.pbFarinehPCE = new System.Windows.Forms.PictureBox();
            this.tbMAPIDE = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFarinehPCE)).BeginInit();
            this.SuspendLayout();
            // 
            // okButton
            // 
            this.okButton.BackColor = System.Drawing.Color.Transparent;
            this.okButton.Location = new System.Drawing.Point(446, 134);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(75, 23);
            this.okButton.TabIndex = 0;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = false;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tbResourcesVersion);
            this.panel1.Controls.Add(this.tbPCEVersion);
            this.panel1.Controls.Add(this.tbCopyrightWarning);
            this.panel1.Controls.Add(this.siteLinkLabel);
            this.panel1.Controls.Add(this.warningLabel);
            this.panel1.Controls.Add(this.okButton);
            this.panel1.Controls.Add(this.PCEVersion);
            this.panel1.Controls.Add(this.productLabel);
            this.panel1.Controls.Add(this.versionLabel);
            this.panel1.Location = new System.Drawing.Point(2, 386);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(524, 163);
            this.panel1.TabIndex = 1;
            // 
            // tbResourcesVersion
            // 
            this.tbResourcesVersion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbResourcesVersion.Location = new System.Drawing.Point(18, 31);
            this.tbResourcesVersion.Name = "tbResourcesVersion";
            this.tbResourcesVersion.ReadOnly = true;
            this.tbResourcesVersion.Size = new System.Drawing.Size(498, 13);
            this.tbResourcesVersion.TabIndex = 10;
            this.tbResourcesVersion.Text = "Resources Version: ";
            // 
            // tbPCEVersion
            // 
            this.tbPCEVersion.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbPCEVersion.Location = new System.Drawing.Point(18, 9);
            this.tbPCEVersion.Name = "tbPCEVersion";
            this.tbPCEVersion.ReadOnly = true;
            this.tbPCEVersion.Size = new System.Drawing.Size(501, 13);
            this.tbPCEVersion.TabIndex = 10;
            this.tbPCEVersion.Text = "Application Version: ";
            // 
            // tbCopyrightWarning
            // 
            this.tbCopyrightWarning.Location = new System.Drawing.Point(12, 53);
            this.tbCopyrightWarning.Multiline = true;
            this.tbCopyrightWarning.Name = "tbCopyrightWarning";
            this.tbCopyrightWarning.ReadOnly = true;
            this.tbCopyrightWarning.Size = new System.Drawing.Size(503, 75);
            this.tbCopyrightWarning.TabIndex = 9;
            // 
            // siteLinkLabel
            // 
            this.siteLinkLabel.AutoSize = true;
            this.siteLinkLabel.Location = new System.Drawing.Point(31, 211);
            this.siteLinkLabel.Name = "siteLinkLabel";
            this.siteLinkLabel.Size = new System.Drawing.Size(0, 13);
            this.siteLinkLabel.TabIndex = 8;
            // 
            // warningLabel
            // 
            this.warningLabel.AutoSize = true;
            this.warningLabel.Location = new System.Drawing.Point(5, 53);
            this.warningLabel.Name = "warningLabel";
            this.warningLabel.Size = new System.Drawing.Size(0, 13);
            this.warningLabel.TabIndex = 6;
            this.warningLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PCEVersion
            // 
            this.PCEVersion.AutoSize = true;
            this.PCEVersion.Location = new System.Drawing.Point(116, 13);
            this.PCEVersion.Name = "PCEVersion";
            this.PCEVersion.Size = new System.Drawing.Size(0, 13);
            this.PCEVersion.TabIndex = 4;
            // 
            // productLabel
            // 
            this.productLabel.AutoSize = true;
            this.productLabel.Location = new System.Drawing.Point(15, 188);
            this.productLabel.Name = "productLabel";
            this.productLabel.Size = new System.Drawing.Size(0, 13);
            this.productLabel.TabIndex = 2;
            // 
            // versionLabel
            // 
            this.versionLabel.AutoSize = true;
            this.versionLabel.Location = new System.Drawing.Point(73, 16);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(0, 13);
            this.versionLabel.TabIndex = 1;
           
            // 
            // pbFarinehPCE
            // 
            this.pbFarinehPCE.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pbFarinehPCE.Image = global::DXS.PCE.Properties.Resources.farine_PCE_logo;
            this.pbFarinehPCE.Location = new System.Drawing.Point(84, 6);
            this.pbFarinehPCE.Name = "pbFarinehPCE";
            this.pbFarinehPCE.Size = new System.Drawing.Size(241, 63);
            this.pbFarinehPCE.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbFarinehPCE.TabIndex = 9;
            this.pbFarinehPCE.TabStop = false;
           
            // 
            // tbMAPIDE
            // 
            this.tbMAPIDE.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tbMAPIDE.Font = new System.Drawing.Font("Gill Sans MT", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbMAPIDE.Location = new System.Drawing.Point(-1, 6);
            this.tbMAPIDE.Multiline = true;
            this.tbMAPIDE.Name = "tbMAPIDE";
            this.tbMAPIDE.ReadOnly = true;
            this.tbMAPIDE.Size = new System.Drawing.Size(519, 47);
            this.tbMAPIDE.TabIndex = 11;
            this.tbMAPIDE.Text = "MAPIDE\r\n";
            this.tbMAPIDE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Arial Narrow", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(-2, 52);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(519, 31);
            this.textBox1.TabIndex = 11;
            this.textBox1.Text = "MAPNA Integrated Development Environment";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // frmMecoAbout
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(528, 552);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.tbMAPIDE);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pbFarinehPCE);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMecoAbout";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "About";
            this.Load += new System.EventHandler(this.Aboutdlg_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbFarinehPCE)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label versionLabel;
        private System.Windows.Forms.Label productLabel;
        private System.Windows.Forms.Label PCEVersion;
        private System.Windows.Forms.Label warningLabel;
        private System.Windows.Forms.LinkLabel siteLinkLabel;
        private System.Windows.Forms.PictureBox pbFarinehPCE;
        private System.Windows.Forms.TextBox tbCopyrightWarning;
        private System.Windows.Forms.TextBox tbResourcesVersion;
        private System.Windows.Forms.TextBox tbPCEVersion;
        private System.Windows.Forms.TextBox tbMAPIDE;
        private System.Windows.Forms.TextBox textBox1;
    }
}