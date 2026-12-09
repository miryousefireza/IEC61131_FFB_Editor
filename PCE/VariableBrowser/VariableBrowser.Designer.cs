namespace DXS.PCE.VariableBrowser
{
    partial class VariableBrowser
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
           this.variableTree = new DXS.PCE.VariableBrowser.VariableTree();
            this.SuspendLayout();
            // 
            // variableTree
            // 
            this.variableTree.Active = false;
            this.variableTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.variableTree.Location = new System.Drawing.Point(0, 0);
            this.variableTree.Name = "variableTree";
            this.variableTree.Size = new System.Drawing.Size(150, 150);
            this.variableTree.TabIndex = 0;
            this.variableTree.VariableManager = null;
            this.variableTree.BeforeDeleteEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleBeforeDelete(this.variableTree_BeforeDeleteEvent);
            this.variableTree.AfterSelectEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleAfterSelect(this.variableTree_AfterSelectEvent);
            this.variableTree.AfterRenameEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleAfterRename(this.variableTree_AfterRenameEvent);
            this.variableTree.AfterDeleteEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleAfterDelete(this.variableTree_AfterDeleteEvent);
            this.variableTree.AfterAddEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleAfterAdd(this.variableTree_AfterAddEvent);
            this.variableTree.BeforeRenameEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleBeforeRename(this.variableTree_BeforeRenameEvent);
            this.variableTree.BeforeAddEvent += new DXS.PCE.VariableBrowser.VariableTree.HandleBeforeAdd(this.variableTree_BeforeAddEvent);
            this.variableTree.Click += new System.EventHandler(this.variableTree_Click);
            // 
            // VariableBrowser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.variableTree);
            this.Name = "VariableBrowser";
            this.ResumeLayout(false);

        }

        #endregion

        private VariableTree variableTree;
    }
}