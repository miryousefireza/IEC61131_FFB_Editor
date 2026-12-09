namespace DXS.PCE.Main.CheckProject
{
    partial class FrmProjectProgress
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
            this.lblMainPercent = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.prgMainTask = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.lblTaskName = new System.Windows.Forms.Label();
            this.btnCansel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMainPercent
            // 
            this.lblMainPercent.AutoSize = true;
            this.lblMainPercent.Location = new System.Drawing.Point(439, 47);
            this.lblMainPercent.Name = "lblMainPercent";
            this.lblMainPercent.Size = new System.Drawing.Size(24, 13);
            this.lblMainPercent.TabIndex = 4;
            this.lblMainPercent.Text = "0 %";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.prgMainTask);
            this.groupBox1.Controls.Add(this.lblMainPercent);
            this.groupBox1.Controls.Add(this.lblTaskName);
            this.groupBox1.Location = new System.Drawing.Point(8, 8);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(478, 81);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Main Tasks";
            // 
            // prgMainTask
            // 
            this.prgMainTask.Location = new System.Drawing.Point(8, 42);
            this.prgMainTask.Name = "prgMainTask";
            this.prgMainTask.Size = new System.Drawing.Size(425, 24);
            this.prgMainTask.TabIndex = 6;
            this.prgMainTask.Text = "progressBarX1";
            // 
            // lblTaskName
            // 
            this.lblTaskName.AutoSize = true;
            this.lblTaskName.Location = new System.Drawing.Point(19, 21);
            this.lblTaskName.Name = "lblTaskName";
            this.lblTaskName.Size = new System.Drawing.Size(69, 13);
            this.lblTaskName.TabIndex = 3;
            this.lblTaskName.Text = "lblTaskName";
            // 
            // btnCansel
            // 
            this.btnCansel.Location = new System.Drawing.Point(192, 106);
            this.btnCansel.Name = "btnCansel";
            this.btnCansel.Size = new System.Drawing.Size(75, 23);
            this.btnCansel.TabIndex = 5;
            this.btnCansel.Text = "Cancel";
            this.btnCansel.UseVisualStyleBackColor = true;
            this.btnCansel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FrmProjectProgress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 152);
            this.ControlBox = false;
            this.Controls.Add(this.btnCansel);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximumSize = new System.Drawing.Size(500, 180);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(500, 180);
            this.Name = "FrmProjectProgress";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Project Progress";
            this.TopMost = true;
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblMainPercent;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lblTaskName;
        private System.Windows.Forms.Button btnCansel;
        private DevComponents.DotNetBar.Controls.ProgressBarX prgMainTask;
    }
}