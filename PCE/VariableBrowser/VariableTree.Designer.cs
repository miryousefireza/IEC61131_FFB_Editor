using DXS.PCE.Versioning;

namespace DXS.PCE.VariableBrowser
{
    partial class VariableTree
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VariableTree));
            this.variablesTree = new DXS.PCE.VariableBrowser.MultiSelectVariableTree();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // variablesTree
            // 
            this.variablesTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.variablesTree.ImageIndex = 0;
            this.variablesTree.ImageList = this.imageList1;
            this.variablesTree.Location = new System.Drawing.Point(0, 0);
            this.variablesTree.Name = "variablesTree";
            this.variablesTree.SelectedImageIndex = 0;
            this.variablesTree.SelectedNode = null;
            this.variablesTree.Size = new System.Drawing.Size(150, 150);
            this.variablesTree.TabIndex = 0;
            this.variablesTree.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.variablesTree_AfterLabelEdit);
            this.variablesTree.ItemDrag += new System.Windows.Forms.ItemDragEventHandler(this.variablesTree_ItemDrag);
            this.variablesTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.variablesTree_AfterSelect);
            this.variablesTree.KeyDown += new System.Windows.Forms.KeyEventHandler(this.variablesTree_KeyDown);
            this.variablesTree.MouseDown += new System.Windows.Forms.MouseEventHandler(this.variablesTree_MouseDown);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "variables.ico");
            this.imageList1.Images.SetKeyName(1, "input.ico");
            this.imageList1.Images.SetKeyName(2, "output.ico");
            this.imageList1.Images.SetKeyName(3, "inout.ico");
            this.imageList1.Images.SetKeyName(4, "local.ico");
            this.imageList1.Images.SetKeyName(5, "external.ico");
            this.imageList1.Images.SetKeyName(6, "Access.jpg");
            this.imageList1.Images.SetKeyName(7, "variable.ico");
            this.imageList1.Images.SetKeyName(8, "temp.ico");
            this.imageList1.Images.SetKeyName(9, "G.bmp");
            this.imageList1.Images.SetKeyName(10, "field.ico");
            // 
            // VariableTree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.variablesTree);
            this.Name = "VariableTree";
            this.Enter += new System.EventHandler(this.VariableTree_Enter);
            this.Leave += new System.EventHandler(this.VariableTree_Leave);
            this.ResumeLayout(false);

        }

        #endregion

        private MultiSelectVariableTree variablesTree;
        private System.Windows.Forms.ImageList imageList1;

        public void ResetVersion(IVersion version)
        {
            //todo check it
            return;
        }
      
        public IVersion GetInitialVersion()
        {
            //todo check it
            return null;
        }

    }
}