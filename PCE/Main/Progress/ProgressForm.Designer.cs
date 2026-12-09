using System;

namespace DXS.PCE.Main.Progress
{
    partial class ProgressForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProgressForm));
            this.subTaskProgress = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.taskProgress = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.subTaskText = new System.Windows.Forms.Label();
            this.taskText = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.messageText = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // subTaskProgress
            // 
            this.subTaskProgress.Location = new System.Drawing.Point(26, 43);
            this.subTaskProgress.Name = "subTaskProgress";
            this.subTaskProgress.Size = new System.Drawing.Size(332, 24);
            this.subTaskProgress.TabIndex = 0;
            this.subTaskProgress.Text = "progressBarX1";
            // 
            // taskProgress
            // 
            this.taskProgress.Location = new System.Drawing.Point(26, 103);
            this.taskProgress.Name = "taskProgress";
            this.taskProgress.Size = new System.Drawing.Size(332, 24);
            this.taskProgress.TabIndex = 0;
            this.taskProgress.Text = "progressBarX1";
            // 
            // subTaskText
            // 
            this.subTaskText.AutoSize = true;
            this.subTaskText.Location = new System.Drawing.Point(32, 9);
            this.subTaskText.Name = "subTaskText";
            this.subTaskText.Size = new System.Drawing.Size(95, 13);
            this.subTaskText.TabIndex = 1;
            this.subTaskText.Text = "Estimating the time";
            // 
            // taskText
            // 
            this.taskText.AutoSize = true;
            this.taskText.Location = new System.Drawing.Point(32, 82);
            this.taskText.Name = "taskText";
            this.taskText.Size = new System.Drawing.Size(74, 13);
            this.taskText.TabIndex = 1;
            this.taskText.Text = "Total progress";
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(160, 148);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.CancelClickEventHandler);
            // 
            // messageText
            // 
            this.messageText.AutoSize = true;
            this.messageText.Location = new System.Drawing.Point(32, 27);
            this.messageText.Name = "messageText";
            this.messageText.Size = new System.Drawing.Size(0, 13);
            this.messageText.TabIndex = 3;
            // 
            // ProgressForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(381, 184);
            this.Controls.Add(this.messageText);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.taskText);
            this.Controls.Add(this.subTaskText);
            this.Controls.Add(this.taskProgress);
            this.Controls.Add(this.subTaskProgress);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(387, 216);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(387, 216);
            this.Name = "ProgressForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ProgressForm";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevComponents.DotNetBar.Controls.ProgressBarX subTaskProgress;
        private DevComponents.DotNetBar.Controls.ProgressBarX taskProgress;
        private System.Windows.Forms.Label subTaskText;
        private System.Windows.Forms.Label taskText;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label messageText;
    }
}