using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace DXS.PCE.Main.Migrate
{
    /// <summary>
    /// Summary description for ObjectBrowser.
    /// </summary>
    public class ObjectBrowserView : System.Windows.Forms.UserControl
    {
        private System.Windows.Forms.Panel panel1;
        public System.Windows.Forms.ToolStrip objectBrowserToolBar;
        private System.Windows.Forms.ImageList dockingImageList;
        private System.Windows.Forms.LinkLabel llObjBrowserBottom;
        private System.ComponentModel.IContainer components;

        public ObjectBrowserView()
        {
            // This call is required by the Windows.Forms Form Designer.
            InitializeComponent();

            // TODO: Add any initialization after the InitForm call

        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose( bool disposing )
        {
            if( disposing )
            {
                if(components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose( disposing );
        }

        #region Component Designer generated code
        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ObjectBrowserView));
            this.panel1 = new System.Windows.Forms.Panel();
            this.llObjBrowserBottom = new System.Windows.Forms.LinkLabel();
            this.objectBrowserToolBar = new System.Windows.Forms.ToolStrip();
            this.dockingImageList = new System.Windows.Forms.ImageList(this.components);
            var browseComboBox = new System.Windows.Forms.ToolStripComboBox();
            var sortNameButton = new System.Windows.Forms.ToolStripButton();
            var sortTypeButton = new System.Windows.Forms.ToolStripButton();
            var backButton = new System.Windows.Forms.ToolStripButton();
            var forwardButton = new System.Windows.Forms.ToolStripButton();
            var findSymbolButton = new System.Windows.Forms.ToolStripButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel
            // 
            this.panel1.Controls.Add(this.llObjBrowserBottom);
            this.panel1.Controls.Add(this.objectBrowserToolBar);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(696, 88);
            this.panel1.TabIndex = 0;
            // 
            // llObjBrowserBottom
            // 
            this.llObjBrowserBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.llObjBrowserBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.llObjBrowserBottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.llObjBrowserBottom.LinkArea = new System.Windows.Forms.LinkArea(25, 58);
            this.llObjBrowserBottom.LinkBehavior = System.Windows.Forms.LinkBehavior.AlwaysUnderline;
            this.llObjBrowserBottom.LinkColor = System.Drawing.Color.DarkGreen;
            this.llObjBrowserBottom.Location = new System.Drawing.Point(0, 25);
            this.llObjBrowserBottom.Name = "llObjBrowserBottom";
            this.llObjBrowserBottom.Size = new System.Drawing.Size(696, 63);
            this.llObjBrowserBottom.TabIndex = 1;
            this.llObjBrowserBottom.TabStop = true;
            this.llObjBrowserBottom.Text = "public class RichTextBox: System.Windows.Forms.RichTextBox";
            this.llObjBrowserBottom.UseCompatibleTextRendering = true;
            // 
            // dockingImageList
            // 
            this.dockingImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("dockingImageList.ImageStream")));
            this.dockingImageList.TransparentColor = System.Drawing.Color.Transparent;
            this.dockingImageList.Images.SetKeyName(0, "");
            this.dockingImageList.Images.SetKeyName(1, "");
            this.dockingImageList.Images.SetKeyName(2, "");
            this.dockingImageList.Images.SetKeyName(3, "");
            this.dockingImageList.Images.SetKeyName(4, "");
            this.dockingImageList.Images.SetKeyName(5, "");
            this.dockingImageList.Images.SetKeyName(6, "");
            this.dockingImageList.Images.SetKeyName(7, "");
            this.dockingImageList.Images.SetKeyName(8, "");
            this.dockingImageList.Images.SetKeyName(9, "");
            this.dockingImageList.Images.SetKeyName(10, "");
            this.dockingImageList.Images.SetKeyName(11, "");
            this.dockingImageList.Images.SetKeyName(12, "");
            this.dockingImageList.Images.SetKeyName(13, "");
            this.dockingImageList.Images.SetKeyName(14, "");
            this.dockingImageList.Images.SetKeyName(15, "");
            this.dockingImageList.Images.SetKeyName(16, "");
            this.dockingImageList.Images.SetKeyName(17, "");
            this.dockingImageList.Images.SetKeyName(18, "");
            this.dockingImageList.Images.SetKeyName(19, "");
            this.dockingImageList.Images.SetKeyName(20, "");
            this.dockingImageList.Images.SetKeyName(21, "");
            this.dockingImageList.Images.SetKeyName(22, "");
            this.dockingImageList.Images.SetKeyName(23, "");
            this.dockingImageList.Images.SetKeyName(24, "");
            this.dockingImageList.Images.SetKeyName(25, "");
            this.dockingImageList.Images.SetKeyName(26, "");
            this.dockingImageList.Images.SetKeyName(27, "");
            this.dockingImageList.Images.SetKeyName(28, "");
            this.dockingImageList.Images.SetKeyName(29, "");
            this.dockingImageList.Images.SetKeyName(30, "");
            this.dockingImageList.Images.SetKeyName(31, "");
            this.dockingImageList.Images.SetKeyName(32, "");
            this.dockingImageList.Images.SetKeyName(33, "");
            this.dockingImageList.Images.SetKeyName(34, "");
            this.dockingImageList.Images.SetKeyName(35, "");
            this.dockingImageList.Images.SetKeyName(36, "");
            this.dockingImageList.Images.SetKeyName(37, "");
            this.dockingImageList.Images.SetKeyName(38, "");
            this.dockingImageList.Images.SetKeyName(39, "");
            this.dockingImageList.Images.SetKeyName(40, "");
            this.dockingImageList.Images.SetKeyName(41, "");
            this.dockingImageList.Images.SetKeyName(42, "");
            this.dockingImageList.Images.SetKeyName(43, "");
            this.dockingImageList.Images.SetKeyName(44, "");
            this.dockingImageList.Images.SetKeyName(45, "");
            this.dockingImageList.Images.SetKeyName(46, "");
            this.dockingImageList.Images.SetKeyName(47, "");
            this.dockingImageList.Images.SetKeyName(48, "");
            this.dockingImageList.Images.SetKeyName(49, "");
            this.dockingImageList.Images.SetKeyName(50, "");
            this.dockingImageList.Images.SetKeyName(51, "");
            this.dockingImageList.Images.SetKeyName(52, "");
            this.dockingImageList.Images.SetKeyName(53, "");
            this.dockingImageList.Images.SetKeyName(54, "");
            this.dockingImageList.Images.SetKeyName(55, "");
            this.dockingImageList.Images.SetKeyName(56, "");
            this.dockingImageList.Images.SetKeyName(57, "");
            this.dockingImageList.Images.SetKeyName(58, "");
            this.dockingImageList.Images.SetKeyName(59, "");
            this.dockingImageList.Images.SetKeyName(60, "");
            this.dockingImageList.Images.SetKeyName(61, "");
            this.dockingImageList.Images.SetKeyName(62, "");
            this.dockingImageList.Images.SetKeyName(63, "");
            this.dockingImageList.Images.SetKeyName(64, "");
            this.dockingImageList.Images.SetKeyName(65, "");
            this.dockingImageList.Images.SetKeyName(66, "");
            this.dockingImageList.Images.SetKeyName(67, "");
            this.dockingImageList.Images.SetKeyName(68, "");
            this.dockingImageList.Images.SetKeyName(69, "");
            this.dockingImageList.Images.SetKeyName(70, "");
            this.dockingImageList.Images.SetKeyName(71, "");
            this.dockingImageList.Images.SetKeyName(72, "");
            this.dockingImageList.Images.SetKeyName(73, "");
            this.dockingImageList.Images.SetKeyName(74, "");
            this.dockingImageList.Images.SetKeyName(75, "");
            this.dockingImageList.Images.SetKeyName(76, "");
            this.dockingImageList.Images.SetKeyName(77, "");
            this.dockingImageList.Images.SetKeyName(78, "");
            // Native WinForms toolbar. The legacy items did not have command handlers in this view.
            this.objectBrowserToolBar.BackColor = System.Drawing.SystemColors.Control;
            this.objectBrowserToolBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.objectBrowserToolBar.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.objectBrowserToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.objectBrowserToolBar.ImageScalingSize = new System.Drawing.Size(16, 16);
            browseComboBox.AutoSize = false;
            browseComboBox.Width = 150;
            browseComboBox.ToolTipText = "Select Component";
            browseComboBox.Text = "Select Component";
            sortNameButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            sortNameButton.Image = this.dockingImageList.Images[26];
            sortNameButton.ToolTipText = "Sort by name";
            sortTypeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            sortTypeButton.Image = this.dockingImageList.Images[36];
            sortTypeButton.ToolTipText = "Sort by type";
            backButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            backButton.Image = this.dockingImageList.Images[39];
            backButton.ToolTipText = "Back";
            forwardButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            forwardButton.Image = this.dockingImageList.Images[40];
            forwardButton.ToolTipText = "Forward";
            findSymbolButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            findSymbolButton.Image = this.dockingImageList.Images[41];
            findSymbolButton.ToolTipText = "Find symbol";
            this.objectBrowserToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                browseComboBox, new System.Windows.Forms.ToolStripSeparator(), sortNameButton,
                sortTypeButton, new System.Windows.Forms.ToolStripSeparator(), backButton,
                forwardButton, findSymbolButton });
            this.objectBrowserToolBar.Location = new System.Drawing.Point(0, 0);
            this.objectBrowserToolBar.Name = "objectBrowserToolBar";
            this.objectBrowserToolBar.Size = new System.Drawing.Size(696, 25);
            this.objectBrowserToolBar.TabIndex = 0;
            // 
            // ObjectBrowserView
            // 
            this.Controls.Add(this.panel1);
            this.Name = "ObjectBrowserView";
            this.Size = new System.Drawing.Size(696, 88);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion
    }
}