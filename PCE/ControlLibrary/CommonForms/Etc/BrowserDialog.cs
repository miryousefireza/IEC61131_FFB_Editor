using System;
using System.ComponentModel;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    public class TfrmConfigurationBrowser : Form
    {
        public GroupBox AnimatorFrame = null;
        public Button btnCancel;
        public Button btnOk;

        private IContainer components;
        public ImageList ImageList1 = null;
        public Label Label1 = null;
        private ToolTip toolTip1 = null;
        public TreeView TreeView1 = null;
        private TreeView treeView2;

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.AnimatorFrame = new System.Windows.Forms.GroupBox();
            this.treeView2 = new System.Windows.Forms.TreeView();
            this.Label1 = new System.Windows.Forms.Label();
            this.TreeView1 = new System.Windows.Forms.TreeView();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.ImageList1 = new System.Windows.Forms.ImageList(this.components);
            this.AnimatorFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // AnimatorFrame
            // 
            this.AnimatorFrame.Controls.Add(this.treeView2);
            this.AnimatorFrame.Location = new System.Drawing.Point(7, 37);
            this.AnimatorFrame.Name = "AnimatorFrame";
            this.AnimatorFrame.Size = new System.Drawing.Size(287, 323);
            this.AnimatorFrame.TabIndex = 0;
            this.AnimatorFrame.TabStop = false;
            // 
            // treeView2
            // 
            this.treeView2.ImageIndex = -1;
            this.treeView2.Location = new System.Drawing.Point(0, 6);
            this.treeView2.Name = "treeView2";
            this.treeView2.SelectedImageIndex = -1;
            this.treeView2.Size = new System.Drawing.Size(285, 315);
            this.treeView2.TabIndex = 0;
            // 
            // Label1
            // 
            this.Label1.Location = new System.Drawing.Point(10, 17);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(188, 13);
            this.Label1.TabIndex = 1;
            this.Label1.Text = "Select an instance of the function block";
            // 
            // TreeView1
            // 
            this.TreeView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TreeView1.HotTracking = true;
            this.TreeView1.ImageIndex = -1;
            this.TreeView1.Indent = 35;
            this.TreeView1.Location = new System.Drawing.Point(8, 38);
            this.TreeView1.Name = "TreeView1";
            this.TreeView1.SelectedImageIndex = -1;
            this.TreeView1.Size = new System.Drawing.Size(285, 321);
            this.TreeView1.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.SystemColors.Control;
            this.btnOk.Location = new System.Drawing.Point(131, 376);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 25);
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "&Ok";
            this.btnOk.Click += new System.EventHandler(this.Button1Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.SystemColors.Control;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(219, 376);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 25);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "&Cancel";
            // 
            // ImageList1
            // 
            this.ImageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.ImageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // TfrmConfigurationBrowser
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(298, 408);
            this.Controls.Add(this.AnimatorFrame);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.TreeView1);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.Location = new System.Drawing.Point(200, 200);
            this.Name = "TfrmConfigurationBrowser";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Function block instances";
            this.AnimatorFrame.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        public TfrmConfigurationBrowser()
        {
            InitializeComponent();
        }

        public void Button1Click(Object Sender, EventArgs _e1)
        {
            if ((TreeView1.SelectedNode.Nodes.Count != 0))
            {
                DialogManager.ShowError("A terminal node should be selected.", "Error");
            }
            else
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}