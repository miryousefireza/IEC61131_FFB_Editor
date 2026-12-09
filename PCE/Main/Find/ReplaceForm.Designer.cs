namespace DXS.PCE.ControlLibrary.CommonForms
{
    partial class ReplaceForm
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
            this.oldTxt = new System.Windows.Forms.TextBox();
            this.newTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.findNextBut = new System.Windows.Forms.Button();
            this.findPreviousBut = new System.Windows.Forms.Button();
            this.replaceBut = new System.Windows.Forms.Button();
            this.replaceAllBut = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // oldTxt
            // 
            this.oldTxt.Location = new System.Drawing.Point(117, 12);
            this.oldTxt.Name = "oldTxt";
            this.oldTxt.Size = new System.Drawing.Size(163, 20);
            this.oldTxt.TabIndex = 0;
            // 
            // newTxt
            // 
            this.newTxt.Location = new System.Drawing.Point(117, 38);
            this.newTxt.Name = "newTxt";
            this.newTxt.Size = new System.Drawing.Size(163, 20);
            this.newTxt.TabIndex = 1;
            this.newTxt.Enter += new System.EventHandler(this.newTxt_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Expression to find";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Replace with";
            // 
            // findNextBut
            // 
            this.findNextBut.Location = new System.Drawing.Point(151, 74);
            this.findNextBut.Name = "findNextBut";
            this.findNextBut.Size = new System.Drawing.Size(38, 23);
            this.findNextBut.TabIndex = 4;
            this.findNextBut.Text = ">>";
            this.findNextBut.UseVisualStyleBackColor = true;
            this.findNextBut.Click += new System.EventHandler(this.findNextBut_Click);
            // 
            // findPreviousBut
            // 
            this.findPreviousBut.Location = new System.Drawing.Point(107, 74);
            this.findPreviousBut.Name = "findPreviousBut";
            this.findPreviousBut.Size = new System.Drawing.Size(38, 23);
            this.findPreviousBut.TabIndex = 5;
            this.findPreviousBut.Text = "<<";
            this.findPreviousBut.UseVisualStyleBackColor = true;
            this.findPreviousBut.Click += new System.EventHandler(this.findPreviousBut_Click);
            // 
            // replaceBut
            // 
            this.replaceBut.Location = new System.Drawing.Point(195, 74);
            this.replaceBut.Name = "replaceBut";
            this.replaceBut.Size = new System.Drawing.Size(75, 23);
            this.replaceBut.TabIndex = 6;
            this.replaceBut.Text = "Replace";
            this.replaceBut.UseVisualStyleBackColor = true;
            this.replaceBut.Click += new System.EventHandler(this.replaceBut_Click);
            // 
            // replaceAllBut
            // 
            this.replaceAllBut.Location = new System.Drawing.Point(26, 74);
            this.replaceAllBut.Name = "replaceAllBut";
            this.replaceAllBut.Size = new System.Drawing.Size(75, 23);
            this.replaceAllBut.TabIndex = 7;
            this.replaceAllBut.Text = "Replace All";
            this.replaceAllBut.UseVisualStyleBackColor = true;
            this.replaceAllBut.Click += new System.EventHandler(this.replaceAllBut_Click);
            // 
            // ReplaceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(292, 109);
            this.Controls.Add(this.replaceAllBut);
            this.Controls.Add(this.replaceBut);
            this.Controls.Add(this.findPreviousBut);
            this.Controls.Add(this.findNextBut);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.newTxt);
            this.Controls.Add(this.oldTxt);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReplaceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Find and Replace Expressions";
            this.Load += new System.EventHandler(this.ReplaceForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox oldTxt;
        private System.Windows.Forms.TextBox newTxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button findNextBut;
        private System.Windows.Forms.Button findPreviousBut;
        private System.Windows.Forms.Button replaceBut;
        private System.Windows.Forms.Button replaceAllBut;
    }
}