namespace DXS.EventLogger.ViewManager
{
    partial class FrmLogControl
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
            this.ucLogControl1 = new UcLogControl();
            this.SuspendLayout();
            // 
            // ucLogControl1
            // 
            this.ucLogControl1.CatagoryName = null;
            this.ucLogControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucLogControl1.Location = new System.Drawing.Point(0, 0);
            this.ucLogControl1.Name = "ucLogControl1";
            this.ucLogControl1.Size = new System.Drawing.Size(692, 516);
            this.ucLogControl1.TabIndex = 0;
            // 
            // FrmLogControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 516);
            this.Controls.Add(this.ucLogControl1);
            this.MinimumSize = new System.Drawing.Size(400, 400);
            this.Name = "FrmLogControl";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Log Control";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmLogControl_FormClosed);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmLogControl_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private UcLogControl ucLogControl1;
    }
}