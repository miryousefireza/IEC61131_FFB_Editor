

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    partial class XmlTreeView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private readonly System.ComponentModel.IContainer components = null;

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
            this.SuspendLayout();
             
            this.AllowDrop = true;
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Indent = 15;
            this.LabelEdit = true;
            this.Location = new System.Drawing.Point(0, 0);
            this.Name = "treeView";
            this.Size = new System.Drawing.Size(150, 150);
            this.TabIndex = 0;
            
            this.AfterLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.treeView_AfterLabelEdit);
            base.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeView_AfterSelect);
            this.BeforeLabelEdit += new System.Windows.Forms.NodeLabelEditEventHandler(this.treeView_BeforeLabelEdit);

            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.treeView_DragOver);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.treeView_DragDrop);
            this.DragOver += new System.Windows.Forms.DragEventHandler(this.treeView_DragOver);
                          
            this.Name = "XmlTreeView";
            this.Leave += new System.EventHandler(this.XmlTreeView_Leave);
            this.Enter += new System.EventHandler(this.XmlTreeView_Enter);
            this.ResumeLayout(false);

        }

        #endregion
    }
}