using System;
using System.Windows.Forms;


namespace DXS.PCE.Main.Toolbox
{
    /// <summary>
    /// Summary description for ToolBox.
    /// </summary>
    public class PCEToolbox : UserControl
    {
        private Panel panelToolBox;
        private ImageList fbdTabPagesImages;
        private ImageList dockingImageList;
        private ImageList largeImageList;
        private ImageList smallECCImages;
        private ImageList largeLadderImages;
        private ImageList smallLadderImages;
        private ImageList largeSFCImages;
        private ImageList smallSFCImages;
        public Panel Ladder;
        public DXS.PCE.Main.Toolbox.GroupView gvLadderToolbox;
        public Panel SFC;
        public DXS.PCE.Main.Toolbox.GroupView gvSFC;
        public Panel FBD;
        public TabControl tcFBD;
        private TabPage tpFBDFunctionBlock;
        private TabPage tpFBDFunction;
        private TabPage tpFBDOther;
        public Panel FF;
        public TabControl tcFF;
        private TabPage tpFFFunctionBlock;
        private TabPage tpFFOther;
        public Panel ECC;
        private System.ComponentModel.IContainer components;


        private string searchedText = "";

        public TabPage TpFBDFunction
        {
            get { return tpFBDFunction; }
        }

        public TabPage TpFBDFunctionBlock
        {
            get { return tpFBDFunctionBlock; }
        }

        public TabPage TpFBDOther
        {
            get { return tpFBDOther; }
        }

        public TabPage TpFFOther
        {
            get { return tpFFOther; }
        }

        public TabPage TpFFFunctionBlock
        {
            get { return tpFFFunctionBlock; }
        }

        public PCEToolbox()
        {
            InitializeComponent();//          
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PCEToolbox));
            this.panelToolBox = new System.Windows.Forms.Panel();
            this.ECC = new System.Windows.Forms.Panel();
            this.SFC = new System.Windows.Forms.Panel();
            this.gvSFC = new DXS.PCE.Main.Toolbox.GroupView();
            this.largeSFCImages = new System.Windows.Forms.ImageList(this.components);
            this.smallSFCImages = new System.Windows.Forms.ImageList(this.components);
            this.FBD = new System.Windows.Forms.Panel();
            this.tcFBD = new System.Windows.Forms.TabControl();
            this.tpFBDFunctionBlock = new System.Windows.Forms.TabPage();
            this.tpFBDFunction = new System.Windows.Forms.TabPage();
            this.tpFBDOther = new System.Windows.Forms.TabPage();
            this.fbdTabPagesImages = new System.Windows.Forms.ImageList(this.components);
            this.Ladder = new System.Windows.Forms.Panel();
            this.gvLadderToolbox = new DXS.PCE.Main.Toolbox.GroupView();
            this.largeLadderImages = new System.Windows.Forms.ImageList(this.components);
            this.smallLadderImages = new System.Windows.Forms.ImageList(this.components);
            this.FF = new System.Windows.Forms.Panel();
            this.tcFF = new System.Windows.Forms.TabControl();
            this.tpFFFunctionBlock = new System.Windows.Forms.TabPage();
            this.tpFFOther = new System.Windows.Forms.TabPage();
            this.dockingImageList = new System.Windows.Forms.ImageList(this.components);
            this.largeImageList = new System.Windows.Forms.ImageList(this.components);
            this.smallECCImages = new System.Windows.Forms.ImageList(this.components);
            this.panelToolBox.SuspendLayout();
            this.SFC.SuspendLayout();
            this.FBD.SuspendLayout();
            this.tcFBD.SuspendLayout();
            this.Ladder.SuspendLayout();
            this.FF.SuspendLayout();
            this.tcFF.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelToolBox
            // 
            this.panelToolBox.Controls.Add(this.ECC);
            this.panelToolBox.Controls.Add(this.SFC);
            this.panelToolBox.Controls.Add(this.FBD);
            this.panelToolBox.Controls.Add(this.Ladder);
            this.panelToolBox.Controls.Add(this.FF);
            this.panelToolBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelToolBox.Location = new System.Drawing.Point(0, 0);
            this.panelToolBox.Name = "panelToolBox";
            this.panelToolBox.Size = new System.Drawing.Size(256, 335);
            this.panelToolBox.TabIndex = 0;
            // 
            // ECC
            // 
            this.ECC.AutoScroll = true;
            this.ECC.Location = new System.Drawing.Point(132, 21);
            this.ECC.Name = "ECC";
            this.ECC.Size = new System.Drawing.Size(87, 90);
            this.ECC.TabIndex = 38;
            // 
            // SFC
            // 
            this.SFC.AutoScroll = true;
            this.SFC.Controls.Add(this.gvSFC);
            this.SFC.Location = new System.Drawing.Point(132, 123);
            this.SFC.Name = "SFC";
            this.SFC.Size = new System.Drawing.Size(78, 77);
            this.SFC.TabIndex = 37;
            // 
            // gvSFC
            // 
            this.gvSFC.BackColor = System.Drawing.SystemColors.Control;
            this.gvSFC.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gvSFC.ButtonView = true;
            this.gvSFC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvSFC.Font = new System.Drawing.Font("Corbel", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvSFC.ForeColor = System.Drawing.Color.Black;
            this.gvSFC.GroupViewItems.AddRange(new DXS.PCE.Main.Toolbox.GroupViewItem[] {
            new DXS.PCE.Main.Toolbox.GroupViewItem("Pointer", 9, true, global::DXS.PCE.Properties.Resources.PCE_ProjectExplorer_NodeTypes_FunctionBlockFolder, "Pointer"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Action Block", 0, true, "ActionBlock", "Action Blocks are blocks which enable the SFC to affect the outside world"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("And Branch", 1, true, "ANDBranch", "And Branch can contain two or more branches and the final result will be True if " +
                    "and only if all of the branches result in True"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Comment", 2, true, "Comment", "Comments can be provided for complementary information."),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Jump", 3, true, "Jump", "Jump is used for ignoring one or more steps."),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Loop", 4, true, "Loop", "Loop is applicable when more than one iteration is needed for a pile of operation" +
                    "s."),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Or Branch", 6, true, "ORBranch", "Or Branch can contain two or more branches and the final result will be True if a" +
                    "nd only if one of the branches result in True"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Step", 7, true, "Step", "Use step as a state for SFC."),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Transition", 8, true, "Transition", "Transitions are conditions or arrows in Graph concept")});
            this.gvSFC.HighlightItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(238)))), ((int)(((byte)(194)))));
            this.gvSFC.IntegratedScrolling = true;
            this.gvSFC.ItemYSpacing = 1;
            this.gvSFC.LargeImageList = this.largeSFCImages;
            this.gvSFC.Location = new System.Drawing.Point(0, 0);
            this.gvSFC.Name = "gvSFC";
            this.gvSFC.SelectedHighlightItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(128)))), ((int)(((byte)(62)))));
            this.gvSFC.SelectedItem = 0;
            this.gvSFC.SelectedItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(111)))));
            this.gvSFC.ShowFlowViewItemText = true;
            this.gvSFC.ShowItemToolTips = true;
            this.gvSFC.Size = new System.Drawing.Size(78, 77);
            this.gvSFC.SmallImageList = this.smallSFCImages;
            this.gvSFC.SmallImageView = true;
            this.gvSFC.TabIndex = 41;
            this.gvSFC.Text = "SFC Group View";
            this.gvSFC.ThemesEnabled = true;
            this.gvSFC.GroupViewItemSelected += new System.EventHandler(this.gvSfc_Click);
            // 
            // largeSFCImages
            // 
            this.largeSFCImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("largeSFCImages.ImageStream")));
            this.largeSFCImages.TransparentColor = System.Drawing.Color.Transparent;
            this.largeSFCImages.Images.SetKeyName(0, "");
            this.largeSFCImages.Images.SetKeyName(1, "");
            this.largeSFCImages.Images.SetKeyName(2, "");
            this.largeSFCImages.Images.SetKeyName(3, "");
            this.largeSFCImages.Images.SetKeyName(4, "");
            this.largeSFCImages.Images.SetKeyName(5, "");
            this.largeSFCImages.Images.SetKeyName(6, "");
            this.largeSFCImages.Images.SetKeyName(7, "");
            this.largeSFCImages.Images.SetKeyName(8, "");
            this.largeSFCImages.Images.SetKeyName(9, "");
            // 
            // smallSFCImages
            // 
            this.smallSFCImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("smallSFCImages.ImageStream")));
            this.smallSFCImages.TransparentColor = System.Drawing.Color.Transparent;
            this.smallSFCImages.Images.SetKeyName(0, "");
            this.smallSFCImages.Images.SetKeyName(1, "");
            this.smallSFCImages.Images.SetKeyName(2, "");
            this.smallSFCImages.Images.SetKeyName(3, "");
            this.smallSFCImages.Images.SetKeyName(4, "");
            this.smallSFCImages.Images.SetKeyName(5, "");
            this.smallSFCImages.Images.SetKeyName(6, "");
            this.smallSFCImages.Images.SetKeyName(7, "");
            this.smallSFCImages.Images.SetKeyName(8, "");
            this.smallSFCImages.Images.SetKeyName(9, "");
            // 
            // FBD
            // 
            this.FBD.AutoScroll = true;
            this.FBD.Controls.Add(this.tcFBD);
            this.FBD.Location = new System.Drawing.Point(25, 206);
            this.FBD.Name = "FBD";
            this.FBD.Size = new System.Drawing.Size(77, 92);
            this.FBD.TabIndex = 36;
            // 
            // tcFBD
            // 
            this.tcFBD.Controls.Add(this.tpFBDFunctionBlock);
            this.tcFBD.Controls.Add(this.tpFBDFunction);
            this.tcFBD.Controls.Add(this.tpFBDOther);
            this.tcFBD.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcFBD.ImageList = this.fbdTabPagesImages;
            this.tcFBD.Location = new System.Drawing.Point(0, 0);
            this.tcFBD.Name = "tcFBD";
            this.tcFBD.Size = new System.Drawing.Size(77, 92);
            this.tcFBD.TabIndex = 1;
            // 
            // tpFBDFunctionBlock
            // 
            this.tpFBDFunctionBlock.AutoScroll = true;
            this.tpFBDFunctionBlock.Location = new System.Drawing.Point(1, 29);
            this.tpFBDFunctionBlock.Name = "tpFBDFunctionBlock";
            this.tpFBDFunctionBlock.Size = new System.Drawing.Size(74, 61);
            this.tpFBDFunctionBlock.TabIndex = 1;
            this.tpFBDFunctionBlock.Text = "FunctionBlock";
            // 
            // tpFBDFunction
            // 
            this.tpFBDFunction.AutoScroll = true;
            this.tpFBDFunction.Location = new System.Drawing.Point(1, 29);
            this.tpFBDFunction.Name = "tpFBDFunction";
            this.tpFBDFunction.Size = new System.Drawing.Size(74, 61);
            this.tpFBDFunction.TabIndex = 1;
            this.tpFBDFunction.Text = "Function";
            // 
            // tpFBDOther
            // 
            this.tpFBDOther.AutoScroll = true;
            this.tpFBDOther.Location = new System.Drawing.Point(1, 29);
            this.tpFBDOther.Name = "tpFBDOther";
            this.tpFBDOther.Size = new System.Drawing.Size(74, 61);
            this.tpFBDOther.TabIndex = 2;
            this.tpFBDOther.Text = "Other";
            // 
            // fbdTabPagesImages
            // 
            this.fbdTabPagesImages.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.fbdTabPagesImages.ImageSize = new System.Drawing.Size(16, 16);
            this.fbdTabPagesImages.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // Ladder
            // 
            this.Ladder.AutoScroll = true;
            this.Ladder.Controls.Add(this.gvLadderToolbox);
            this.Ladder.Location = new System.Drawing.Point(14, 13);
            this.Ladder.Name = "Ladder";
            this.Ladder.Size = new System.Drawing.Size(88, 83);
            this.Ladder.TabIndex = 34;
            // 
            // gvLadderToolbox
            // 
            this.gvLadderToolbox.BackColor = System.Drawing.SystemColors.Control;
            this.gvLadderToolbox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gvLadderToolbox.ButtonView = true;
            this.gvLadderToolbox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvLadderToolbox.Font = new System.Drawing.Font("Corbel", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvLadderToolbox.ForeColor = System.Drawing.Color.Black;
            this.gvLadderToolbox.GroupViewItems.AddRange(new DXS.PCE.Main.Toolbox.GroupViewItem[] {
            new DXS.PCE.Main.Toolbox.GroupViewItem("Pointer", 10, true, global::DXS.PCE.Properties.Resources.PCE_ProjectExplorer_NodeTypes_FunctionBlockFolder, "Pointer"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Branch", 0, true, "Branch", "Branch"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Coil", 1, true, "Coil", "Coil"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Comment", 2, true, "Comment", "Comment"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Contact", 3, true, "Contact", "Contact"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Function", 4, true, "Function", "Function"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("FunctionBlock", 5, true, "FunctionBlock", "FunctionBlock"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Jump", 6, true, "Jump", "Jump"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Label", 7, true, "Label", "Label"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Return", 8, true, "Return", "Return"),
            new DXS.PCE.Main.Toolbox.GroupViewItem("Rung", 9, true, "Rung", "Rung")});
            this.gvLadderToolbox.HighlightItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(238)))), ((int)(((byte)(194)))));
            this.gvLadderToolbox.HighlightText = false;
            this.gvLadderToolbox.IntegratedScrolling = true;
            this.gvLadderToolbox.ItemYSpacing = 1;
            this.gvLadderToolbox.LargeImageList = this.largeLadderImages;
            this.gvLadderToolbox.Location = new System.Drawing.Point(0, 0);
            this.gvLadderToolbox.Name = "gvLadderToolbox";
            this.gvLadderToolbox.SelectedHighlightItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(128)))), ((int)(((byte)(62)))));
            this.gvLadderToolbox.SelectedItem = 0;
            this.gvLadderToolbox.SelectedItemColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(111)))));
            this.gvLadderToolbox.Size = new System.Drawing.Size(88, 83);
            this.gvLadderToolbox.SmallImageList = this.smallLadderImages;
            this.gvLadderToolbox.SmallImageView = true;
            this.gvLadderToolbox.TabIndex = 34;
            this.gvLadderToolbox.Text = "groupViewControl1";
            this.gvLadderToolbox.ThemesEnabled = true;
            this.gvLadderToolbox.GroupViewItemSelected += new System.EventHandler(this.gvLadderToolbox_ItemSelected);
            // 
            // largeLadderImages
            // 
            this.largeLadderImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("largeLadderImages.ImageStream")));
            this.largeLadderImages.TransparentColor = System.Drawing.Color.Transparent;
            this.largeLadderImages.Images.SetKeyName(0, "");
            this.largeLadderImages.Images.SetKeyName(1, "");
            this.largeLadderImages.Images.SetKeyName(2, "");
            this.largeLadderImages.Images.SetKeyName(3, "");
            this.largeLadderImages.Images.SetKeyName(4, "");
            this.largeLadderImages.Images.SetKeyName(5, "");
            this.largeLadderImages.Images.SetKeyName(6, "");
            this.largeLadderImages.Images.SetKeyName(7, "");
            this.largeLadderImages.Images.SetKeyName(8, "");
            this.largeLadderImages.Images.SetKeyName(9, "");
            this.largeLadderImages.Images.SetKeyName(10, "");
            // 
            // smallLadderImages
            // 
            this.smallLadderImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("smallLadderImages.ImageStream")));
            this.smallLadderImages.TransparentColor = System.Drawing.Color.Transparent;
            this.smallLadderImages.Images.SetKeyName(0, "");
            this.smallLadderImages.Images.SetKeyName(1, "");
            this.smallLadderImages.Images.SetKeyName(2, "");
            this.smallLadderImages.Images.SetKeyName(3, "");
            this.smallLadderImages.Images.SetKeyName(4, "");
            this.smallLadderImages.Images.SetKeyName(5, "");
            this.smallLadderImages.Images.SetKeyName(6, "");
            this.smallLadderImages.Images.SetKeyName(7, "");
            this.smallLadderImages.Images.SetKeyName(8, "");
            this.smallLadderImages.Images.SetKeyName(9, "");
            this.smallLadderImages.Images.SetKeyName(10, "");
            // 
            // FF
            // 
            this.FF.AutoScroll = true;
            this.FF.Controls.Add(this.tcFF);
            this.FF.Location = new System.Drawing.Point(24, 102);
            this.FF.Name = "FF";
            this.FF.Size = new System.Drawing.Size(78, 98);
            this.FF.TabIndex = 35;
            // 
            // tcFF
            // 
            this.tcFF.Controls.Add(this.tpFFFunctionBlock);
            this.tcFF.Controls.Add(this.tpFFOther);
            this.tcFF.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tcFF.Location = new System.Drawing.Point(0, 0);
            this.tcFF.Name = "tcFF";
            this.tcFF.Size = new System.Drawing.Size(78, 98);
            this.tcFF.TabIndex = 1;
            // 
            // tpFFFunctionBlock
            // 
            this.tpFFFunctionBlock.AutoScroll = true;
            this.tpFFFunctionBlock.Location = new System.Drawing.Point(1, 26);
            this.tpFFFunctionBlock.Name = "tpFFFunctionBlock";
            this.tpFFFunctionBlock.Size = new System.Drawing.Size(75, 70);
            this.tpFFFunctionBlock.TabIndex = 1;
            this.tpFFFunctionBlock.Text = "FunctionBlockFF";
            // 
            // tpFFOther
            // 
            this.tpFFOther.AutoScroll = true;
            this.tpFFOther.Location = new System.Drawing.Point(1, 26);
            this.tpFFOther.Name = "tpFFOther";
            this.tpFFOther.Size = new System.Drawing.Size(75, 70);
            this.tpFFOther.TabIndex = 1;
            this.tpFFOther.Text = "Other FF";
            // 
            // dockingImageList
            // 
            this.dockingImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.dockingImageList.ImageSize = new System.Drawing.Size(16, 16);
            this.dockingImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // largeImageList
            // 
            this.largeImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.largeImageList.ImageSize = new System.Drawing.Size(16, 16);
            this.largeImageList.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // smallECCImages
            // 
            this.smallECCImages.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.smallECCImages.ImageSize = new System.Drawing.Size(16, 16);
            this.smallECCImages.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // PCEToolbox
            // 
            this.Controls.Add(this.panelToolBox);
            this.Name = "PCEToolbox";
            this.Size = new System.Drawing.Size(256, 335);
            this.panelToolBox.ResumeLayout(false);
            this.SFC.ResumeLayout(false);
            this.FBD.ResumeLayout(false);
            this.tcFBD.ResumeLayout(false);
            this.Ladder.ResumeLayout(false);
            this.FF.ResumeLayout(false);
            this.tcFF.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        private void gvSfc_Click(object sender, EventArgs e)
        {
            MainToolBoxManager.Instance.toolboxButton_Click(sender, e);
        }

        private void gvLadderToolbox_ItemSelected(object sender, EventArgs e)
        {
            MainToolBoxManager.Instance.toolboxButton_Click(sender, e);
        }

        public void ClearAll()
        {
            FF.Visible = false;
            SFC.Visible = false;
            FBD.Visible = false;
            ECC.Visible = false;
            Ladder.Visible = false;
        }

        public void SearchItems(DXS.PCE.Main.Toolbox.GroupView view, Keys code)
        {
            var appendee = (char)code;
            if (char.IsLetterOrDigit(appendee))
            {
                string txt = searchedText + appendee;

                DXS.PCE.Main.Toolbox.GroupViewItem result = FindItem(txt, view.GroupViewItems);
                if (result == null)
                {
                    txt = "" + appendee;
                    result = FindItem(txt, view.GroupViewItems);
                }
                searchedText = txt;

                if(result != null)
                {
                    var itemIndex = view.GroupViewItems.IndexOf(result);
                    view.SelectedItem = itemIndex;
                    view.BringItemIntoView(itemIndex);//note nahid
                }
            }
        }

        private static DXS.PCE.Main.Toolbox.GroupViewItem FindItem(string text, DXS.PCE.Main.Toolbox.GroupView.GroupViewItemCollection items)
        {
            foreach (DXS.PCE.Main.Toolbox.GroupViewItem item in items)
            {
                if (item.Text.ToLower().StartsWith(text.ToLower()))
                    return item;
            }
            return null;
        }

        public void ClearOnClose()
        {
            ClearTabControl(TpFBDFunction);
            ClearTabControl(TpFBDFunctionBlock);
            ClearTabControl(TpFBDOther);
            ClearTabControl(TpFFOther);
            ClearTabControl(TpFFFunctionBlock);          
        }

        private void ClearTabControl(TabPage tabPageAdv)
        {
            foreach (var control in tabPageAdv.Controls)
            {
                var tabContol = control as TabControl;
                if (tabContol != null)
                {
                    foreach (var tabPage in tabContol.TabPages)
                    {
                        if (tabPage is DXS.PCE.Main.Toolbox.GroupView)
                            (tabPage as DXS.PCE.Main.Toolbox.GroupView).Items.Clear();
                        if (tabPage is TabPage)
                            (tabPage as TabPage).Controls.Clear();
                    }
                    tabContol.TabPages.Clear();
                }
            }

            tabPageAdv.Controls.Clear();
        }
    }
}