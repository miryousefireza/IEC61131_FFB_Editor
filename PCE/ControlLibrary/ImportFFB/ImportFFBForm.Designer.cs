namespace DXS.PCE.ControlLibrary.ImportFFB
{
    partial class ImportFFBForm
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
            System.Windows.Forms.TreeNode treeNode1 = new System.Windows.Forms.TreeNode("Variables");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImportFFBForm));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Import = new System.Windows.Forms.Button();
            this.FFBPath = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.varTreeView = new System.Windows.Forms.TreeView();
            this.Cancel = new System.Windows.Forms.Button();
            this.Finalize = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Import);
            this.groupBox1.Controls.Add(this.FFBPath);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(20, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(329, 90);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // Import
            // 
            this.Import.Location = new System.Drawing.Point(237, 61);
            this.Import.Name = "Import";
            this.Import.Size = new System.Drawing.Size(55, 23);
            this.Import.TabIndex = 4;
            this.Import.Text = "Import";
            this.Import.UseVisualStyleBackColor = true;
            this.Import.Click += new System.EventHandler(this.Import_Click);
            // 
            // FFBPath
            // 
            this.FFBPath.Location = new System.Drawing.Point(91, 27);
            this.FFBPath.Name = "FFBPath";
            this.FFBPath.Size = new System.Drawing.Size(171, 20);
            this.FFBPath.TabIndex = 10;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(268, 27);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(24, 20);
            this.button1.TabIndex = 9;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "FFB Path";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.varTreeView);
            this.groupBox2.Enabled = false;
            this.groupBox2.Location = new System.Drawing.Point(20, 108);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(329, 281);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // varTreeView
            // 
            this.varTreeView.CheckBoxes = true;
            this.varTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.varTreeView.Location = new System.Drawing.Point(3, 16);
            this.varTreeView.Name = "varTreeView";
            treeNode1.Name = "root";
            treeNode1.Tag = "Variables";
            treeNode1.Text = "Variables";
            this.varTreeView.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
            treeNode1});
            this.varTreeView.Size = new System.Drawing.Size(323, 262);
            this.varTreeView.TabIndex = 1;
            this.varTreeView.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.varTreeView_AfterCheck);
            // 
            // Cancel
            // 
            this.Cancel.Location = new System.Drawing.Point(291, 395);
            this.Cancel.Name = "Cancel";
            this.Cancel.Size = new System.Drawing.Size(55, 23);
            this.Cancel.TabIndex = 3;
            this.Cancel.Text = "Cancel";
            this.Cancel.UseVisualStyleBackColor = true;
            this.Cancel.Click += new System.EventHandler(this.Cancel_Click);
            // 
            // Finalize
            // 
            this.Finalize.Enabled = false;
            this.Finalize.Location = new System.Drawing.Point(230, 395);
            this.Finalize.Name = "Finalize";
            this.Finalize.Size = new System.Drawing.Size(55, 23);
            this.Finalize.TabIndex = 4;
            this.Finalize.Text = "Finalize";
            this.Finalize.UseVisualStyleBackColor = true;
            this.Finalize.Click += new System.EventHandler(this.Finalize_Click);
            // 
            // ImportFFBForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(368, 445);
            this.Controls.Add(this.Finalize);
            this.Controls.Add(this.Cancel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ImportFFBForm";
            this.Text = "Import FFB from Matlab";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox FFBPath;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button Cancel;
        private System.Windows.Forms.Button Import;
        private System.Windows.Forms.TreeView varTreeView;
        private System.Windows.Forms.Button Finalize;

    }
}