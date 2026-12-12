namespace DXS.PCE.Main.Output
{
    partial class OutputView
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OutputView));
            this.errorlistToolBar = new System.Windows.Forms.ToolStrip();
            this.saveBarItem = new System.Windows.Forms.ToolStripButton();
            this.imgList = new System.Windows.Forms.ImageList(this.components);
            this.textBoxBarItem1 = new System.Windows.Forms.ToolStripTextBox();
            this.findBarItem = new System.Windows.Forms.ToolStripButton();
            this.textOutput = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // Native WinForms toolbar
            this.errorlistToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.errorlistToolBar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.errorlistToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.errorlistToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.saveBarItem,
                this.textBoxBarItem1,
                this.findBarItem});
            this.errorlistToolBar.Name = "errorlistToolBar";
            this.errorlistToolBar.Size = new System.Drawing.Size(680, 25);
            this.errorlistToolBar.TabIndex = 2;
            // imgList must be populated before accessing its Images collection.
            this.imgList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imgList.ImageStream")));
            this.imgList.TransparentColor = System.Drawing.Color.Transparent;
            this.imgList.Images.SetKeyName(0, "Save.ico");
            this.imgList.Images.SetKeyName(1, "Search.ico");
            // 
            // save action
            this.saveBarItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.saveBarItem.Image = this.imgList.Images[0];
            this.saveBarItem.Text = "Save Log";
            this.saveBarItem.Click += new System.EventHandler(this.saveBarItem_Click);
            // 
            // textBoxBarItem1
            // 
            this.textBoxBarItem1.AutoSize = false;
            this.textBoxBarItem1.Width = 200;
            this.textBoxBarItem1.ToolTipText = "Find text in output";
            // 
            // findBarItem
            // 
            this.findBarItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.ImageAndText;
            this.findBarItem.Image = this.imgList.Images[1];
            this.findBarItem.Text = "Find";
            this.findBarItem.Click += new System.EventHandler(this.findBarItem_Click);
            // 
            // textOutput
            // 
            this.textOutput.BackColor = System.Drawing.Color.White;
            this.textOutput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textOutput.Location = new System.Drawing.Point(0, 25);
            this.textOutput.Name = "textOutput";
            this.textOutput.ReadOnly = true;
            this.textOutput.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.textOutput.Size = new System.Drawing.Size(680, 165);
            this.textOutput.TabIndex = 3;
            this.textOutput.Text = global::DXS.PCE.Properties.Resources.PCE_ProjectExplorer_NodeTypes_FunctionBlockFolder;
            this.textOutput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textOutput_KeyDown);
            // 
            // OutputView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.textOutput);
            this.Controls.Add(this.errorlistToolBar);
            this.Name = "OutputView";
            this.Size = new System.Drawing.Size(680, 190);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ToolStrip errorlistToolBar;
        private System.Windows.Forms.ToolStripButton saveBarItem;
        private System.Windows.Forms.ToolStripTextBox textBoxBarItem1;
        private System.Windows.Forms.ToolStripButton findBarItem;
        private System.Windows.Forms.RichTextBox textOutput;
        internal System.Windows.Forms.ImageList imgList;
    }
}
