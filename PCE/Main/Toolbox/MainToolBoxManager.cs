using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main.Migrate;


namespace DXS.PCE.Main.Toolbox
{
    public class MainToolBoxManager
    {
        protected ImageList ToolBarImages { get; set; }

        private static MainToolBoxManager instance;
        public static MainToolBoxManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new MainToolBoxManager(MainManager.ToolBox, MainManager.Instance.ToolBarImages);
                return instance;
            }
        }
        public MainToolBoxManager(PCEToolbox mainToolbox, ImageList ToolBarImages)
        {
            pceToolBox = mainToolbox;
            this.ToolBarImages = ToolBarImages;
        }

        private PCEToolbox pceToolBox;
        public PCEToolbox ToolBox
        {
            get
            {
                if (pceToolBox == null)
                    pceToolBox = MainManager.ToolBox;
                return pceToolBox;
            }
        }
        #region  FBD Editor

        public void SetEnableViewGroup(bool isEnable)
        {
            GroupViewLadderEnabled(isEnable);
            GroupViewSFCEnabled(isEnable);
            GroupViewFBDEnabled(isEnable);
            GroupViewFFDEnabled(isEnable);
            GroupView1499Enabled(isEnable);
            GroupViewECCEnabled(isEnable);
            ToolBox.Visible = isEnable;
        }

        internal void CreateTabContorlFBDCatagory()
        {
            MainManager.WindowLayoutHost.SuspendMainWindowLayout();
            ToolBox.TpFBDFunctionBlock.Controls.Clear();
            ToolBox.TpFBDFunction.Controls.Clear();
            ToolBox.TpFBDOther.Controls.Clear();
            ArrayList funccategories = BlockDepository.Instance.FunctionDepository.GetCategories();
            foreach (string category in funccategories)
            {
                AddCategoryToGroupView(ToolBox.TpFBDFunction, category);
            }

            const BlockPouTypeEnum bst = BlockPouTypeEnum.FlexibeFunctionBlock | BlockPouTypeEnum.Standard1131Pou;
            ArrayList fbCategories = BlockDepository.Instance.FunctionBlockDepository.GetCategories(bst);
            foreach (string category in fbCategories)
            {
                AddCategoryToGroupView(ToolBox.TpFBDFunctionBlock, category);
            }
            MainManager.WindowLayoutHost.ResumeMainWindowLayout(false);
        }

        private static void AddCategoryToGroupView(Control tabPageAdv, string category)
        {
            TabControl tabControl;
            var newTabPage = new TabPage();
            category = category == "" ? "Other" : category;
            newTabPage.Text = category;

            if (tabPageAdv.Controls.Count == 0)
            {
                tabControl = new TabControl();
                //tabControl.BackColor = Color.Transparent;
                //                tabControl.CanReorderTabs = true;
                tabControl.Dock = DockStyle.Fill;
                tabControl.Location = new Point(1, 1);
                //                tabControl.SelectedTabFont = new Font("Tahoma", 11F, FontStyle.Bold, GraphicsUnit.World);
                //                tabControl.SelectedTabIndex = 0;
                //                tabControl.Size = new Size(200, 164);
                //                tabControl.TabLayoutType = eTabLayoutType.FixedWithNavigationBox;
                //                tabControl.TabsVisible = true;
                //                tabControl.TabScrollAutoRepeat = true;
                //                tabControl.TabScrollRepeatInterval = 100;
                tabPageAdv.Controls.Add(tabControl);
            }
            tabControl = tabPageAdv.Controls[0] as TabControl;

            if (tabControl != null)
            {
                tabControl.TabPages.Add(newTabPage);
            }
            //            newTabPage.Controls.Add(newItemPanel);

            //            tabItem.AttachedControl = newTabPage;
            //            tabItem.Text = category;

            newTabPage.Dock = DockStyle.Fill;
            newTabPage.Location = new Point(0, 26);
            newTabPage.Padding = new Padding(1);
            newTabPage.Size = new Size(200, 138);
            /* newTabPage.Style.BackColor1.Color =
                 Color.FromArgb(142, 179, 231);
             newTabPage.Style.BackColor2.Color =
                 Color.FromArgb(223, 237, 254);
             newTabPage.Style.Border = eBorderType.SingleLine;
             newTabPage.Style.BorderColor.Color =
                 Color.FromArgb(59, 97, 156);
             newTabPage.Style.BorderSide = (eBorderSide.Left | eBorderSide.Right)
                                                   | eBorderSide.Bottom;
             newTabPage.Style.GradientAngle = 90;
             newTabPage.TabItem = tabItem;*/

            /*
                        newItemPanel.BackColor = Color.Transparent;
                        newItemPanel.BackgroundStyle.BackColor = Color.Transparent;
                        newItemPanel.AutoScroll = true;
                        newItemPanel.BackgroundStyle.BorderBottom = eStyleBorderType.Solid;
                        newItemPanel.BackgroundStyle.BorderBottomWidth = 1;
                        newItemPanel.BackgroundStyle.BorderColor =
                            Color.FromArgb(127, 157, 185);
                        newItemPanel.BackgroundStyle.BorderLeft = eStyleBorderType.Solid;
                        newItemPanel.BackgroundStyle.BorderLeftWidth = 1;
                        newItemPanel.BackgroundStyle.BorderRight = eStyleBorderType.Solid;
                        newItemPanel.BackgroundStyle.BorderRightWidth = 1;
                        newItemPanel.BackgroundStyle.BorderTop = eStyleBorderType.Solid;
                        newItemPanel.BackgroundStyle.BorderTopWidth = 1;
                        newItemPanel.BackgroundStyle.PaddingBottom = 1;
                        newItemPanel.BackgroundStyle.PaddingLeft = 1;
                        newItemPanel.BackgroundStyle.PaddingRight = 1;
                        newItemPanel.BackgroundStyle.PaddingTop = 1;
                        newItemPanel.Dock = DockStyle.Fill;
                        newItemPanel.LayoutOrientation = eOrientation.Vertical;
                        newItemPanel.Location = new Point(0, 26);
                        newItemPanel.Size = new Size(185, 274);*/
            //            groupView.GroupViewItemSelected += new EventHandler(this.grpViewFBD_GroupViewItemSelected);
        }

        internal void CreateTabContorlFFDCatagory()
        {
            MainManager.WindowLayoutHost.SuspendMainWindowLayout();
            //            fffunctionblockTabConPan.Controls.Clear();
            ToolBox.TpFFFunctionBlock.Controls.Clear();

            BlockPouTypeEnum bst = BlockPouTypeEnum.FlexibeFunctionBlock | BlockPouTypeEnum.StandardFFPou;
            ArrayList categories = BlockDepository.Instance.FunctionBlockDepository.GetCategories(bst);
            foreach (string category in categories)
            {
                AddCategoryToGroupView(ToolBox.TpFFFunctionBlock, category);
                //                AddCategoryToGroupView(fffunctionblockTabConPan, category);
            }
            MainManager.WindowLayoutHost.ResumeMainWindowLayout(false);
        }

        public void FillTabControlFBD()
        {
            MainManager.WindowLayoutHost.SuspendMainWindowLayout();

            if (BlockDepository.Instance.FunctionDepository.Functions.Count > 0)
            {
                foreach (TabPage tabPageAdv in ((TabControl)ToolBox.TpFBDFunction.Controls[0]).TabPages)
                {
                    string category = tabPageAdv.Text.ToLower() == "others" ? "" : tabPageAdv.Text;
                    if (tabPageAdv.Controls.Count == 0)
                    {
                        var gV = new GroupView();
                        InitializeGroupView(gV, ToolBarImages);
                        tabPageAdv.Controls.Add(gV);
                    }
                    var tabPageGroupView = tabPageAdv.Controls[0] as GroupView;
                    {
                        if (tabPageGroupView == null)
                            continue;

                        tabPageAdv.Tag = FunctionBlockDepository.DefaultManIdDevId;

                        ArrayList CategoryFuncs =
                            BlockDepository.Instance.FunctionDepository.GetFunctionsByCategory(category);
                        tabPageGroupView.GroupViewItemSelected += toolboxButton_Click;
                        tabPageGroupView.KeyDown += toolboxButton_KeyDown;
                        // Adding Pointer to the list
                        var pointer = new GroupViewItem("Pointer", 75);
                        tabPageGroupView.GroupViewItems.Add(pointer);
                        pointer.Tag = "";
                        foreach (PouBase function in CategoryFuncs)
                            if (function.DisplayName.ToUpper() != "UNKNOWN" &&
                                (function.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock ||
                                 function.BlockPouType == BlockPouTypeEnum.Standard1131Pou))
                            {
                                var groupViewItem = new GroupViewItem(function.DisplayName, 95);
                                //TODO: GroupViewItem does not contain the Name field --> groupViewItem.Tag = "bi" + function.DisplayName;
                                //btn.Tag = "f:" + function.DisplayName;
                                groupViewItem.Tag = FbdElementType.Function + ":" + function.DisplayName;

                                tabPageGroupView.GroupViewItems.Add(groupViewItem);
                                groupViewItem.Visible = true;
                            }
                        tabPageGroupView.Refresh();
                    }
                }
            }

            if (BlockDepository.Instance.FunctionBlockDepository != null &&
                BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks != null &&
                BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks.Count > 0)
            {
                foreach (TabPage tabPageAdv in ((TabControl)ToolBox.TpFBDFunctionBlock.Controls[0]).TabPages)
                {
                    string category;
                    category = tabPageAdv.Text.ToLower() == "others" ? "" : tabPageAdv.Text;

                    if (tabPageAdv.Controls.Count == 0)
                    {
                        var gV = new GroupView();
                        InitializeGroupView(gV,ToolBarImages);
                        tabPageAdv.Controls.Add(gV);
                    }
                    var tabPageGroupView = tabPageAdv.Controls[0] as GroupView;
                    if (tabPageGroupView == null)
                        continue;

                    tabPageGroupView.GroupViewItemSelected += toolboxButton_Click;

                    var CategoryFBs = BlockDepository.Instance.FunctionBlockDepository.GetFBsByCategory(category);
                    // Adding Pointer to the list
                    var pointer = new GroupViewItem("Pointer", 75);
                    pointer.Tag = "";
                    tabPageGroupView.GroupViewItems.Add(pointer);
                    //
                    tabPageGroupView.ShowItemToolTips = true;
                    foreach (PouBase functionBlock in CategoryFBs)
                        if (functionBlock.DisplayName.ToUpper() != "UNKNOWN" &&
                            (functionBlock.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock ||
                             functionBlock.BlockPouType == BlockPouTypeEnum.Standard1131Pou))
                        {
                            var groupViewItem = new GroupViewItem(functionBlock.DisplayName, 60);
                            //TODO: GroupViewItem does not contain the Name field --> groupViewItem.Tag = "bi" + function.DisplayName;
                            //btn.Tag = "fb:" + functionBlock.DisplayName;
                            groupViewItem.Tag = FbdElementType.FunctionBlock + ":" + functionBlock.DisplayName;
                            groupViewItem.ToolTipText = functionBlock.ToolTipText;
                            //
                            tabPageGroupView.Tag = tabPageAdv.Text.ToLower() == "user defined" ? FunctionBlockDepository.DefaultManIdDevId : FunctionBlockDepository.DefaultManIdDevId;
                            tabPageGroupView.GroupViewItems.Add(groupViewItem);
                        }
                    tabPageGroupView.Refresh();
                }
            }

            //            if (otherItemPanel.Items.Count > 0)
            {
                ToolBox.TpFBDOther.Controls.Clear();

                var othersGroupView = new GroupView();

                ToolBox.TpFBDOther.Controls.Add(othersGroupView);
                othersGroupView.GroupViewItemSelected += toolboxButton_Click;
                InitializeGroupView(othersGroupView,ToolBarImages);
                CreateFBDOthersGroupViewItems(othersGroupView);

            }
            MainManager.WindowLayoutHost.ResumeMainWindowLayout(false);
        }

        private void CreateFBDOthersGroupViewItems(GroupView othersGroupView)
        {
            string[] labels = {"Pointer", "Label",/* "Jump", "Return", */"Expression Input", "Expression Output" };
            FbdElementType[] types = {
                                         FbdElementType.None,FbdElementType.Label/*, FbdElementType.Jump, FbdElementType.Return*/,
                                         FbdElementType.InputExpression, FbdElementType.OutputExpression,
                                         FbdElementType.Text/*, FbdElementType.Jump, FbdElementType.Return*/,
                                     };
            string[] tooltips = { "Pointer",
                                    "A single line text for commenting or describing an area of Function Block Diagram",
                                    "An input expression used to connect to FunctionBlocks without wiring(Linking)",
                                    "A multi line text for commenting or describing an area of Function Block Diagram",
                                };
            othersGroupView.Visible = true;
            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                FbdElementType type = types[i];

                CreateAndAddGroupViewItem(label, type, othersGroupView, tooltips[i]);
            }
        }
        private static void CreateFFDOthersGroupViewItems(GroupView othersGroupView)
        {
            string[] labels = { "Label",/* "Jump", "Return", */"Expression Input"/*, "Expression Output"*/, "Text" };
            FbdElementType[] types = {
                                         FbdElementType.Label/*, FbdElementType.Jump, FbdElementType.Return*/,
                                         FbdElementType.InputExpression,/*, FbdElementType.OutputExpression*/
                                         FbdElementType.Text
                                     };
            string[] tooltips = {
                                    "A single line text for commenting or describing an area of Function Block Diagram",
                                    "An input expression used to connect to FunctionBlocks without wiring(Linking)",
                                    "A multi line text for commenting or describing an area of Function Block Diagram",
                                };
            othersGroupView.Visible = true;
            for (int i = 0; i < labels.Length; i++)
            {
                string label = labels[i];
                var type = types[i];

                CreateAndAddGroupViewItem(label, type, othersGroupView, tooltips[i]);
            }
        }

        private static void CreateAndAddGroupViewItem(string text, FbdElementType tag, GroupView groupView, string tooltip)
        {
            var newGroupViewItem = new GroupViewItem
                                       {
                                           Text = text,
                                           Tag = tag,
                                           Visible = true,
                                           ToolTipText = tooltip
                                       };
            groupView.GroupViewItems.Add(newGroupViewItem);
        }

        public void FillTabControlFFD()
        {
            MainManager.WindowLayoutHost.SuspendMainWindowLayout();
            if (BlockDepository.Instance.FunctionBlockDepository != null &&
                BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks != null &&
                BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks.Count > 0 &&
                ToolBox.TpFFFunctionBlock.Controls.Count != 0)
            {
                foreach (TabPage tabPageAdv in ((TabControl)ToolBox.TpFFFunctionBlock.Controls[0]).TabPages)
                {
                    string category;
                    category = tabPageAdv.Text.ToLower() == "others" ? "" : tabPageAdv.Text;

                    if (tabPageAdv.Controls.Count == 0)
                    {
                        var gV = new GroupView();
                        InitializeGroupView(gV,ToolBarImages);
                        tabPageAdv.Controls.Add(gV);
                    }
                    var groupView = tabPageAdv.Controls[0] as GroupView;
                    if (groupView == null)
                        continue;
                    groupView.Visible = true;
                    groupView.ShowItemToolTips = true;
                    groupView.Tag = tabPageAdv.Text.ToLower() == "user defined" ? FunctionBlockDepository.DefaultManIdDevId : "";
                    groupView.GroupViewItemSelected += toolboxButton_Click;
                    groupView.KeyDown += toolboxButton_KeyDown;
                    // Adding Pointer to the list
                    var pointer = new GroupViewItem("Pointer", 75);
                    pointer.Tag = "";
                    groupView.GroupViewItems.Add(pointer);
                    foreach (
                        PouBase functionBlock in
                            BlockDepository.Instance.FunctionBlockDepository.GetFBsByCategory(category)
                        )
                        if (functionBlock.DisplayName.ToUpper() != "UNKNOWN" &&
                            (functionBlock.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock ||
                             functionBlock.BlockPouType == BlockPouTypeEnum.StandardFFPou))
                        {
                            var groupViewItem = new GroupViewItem(functionBlock.DisplayName, 95);
                            groupViewItem.Tag = FbdElementType.FunctionBlock + ":" + functionBlock.DisplayName;
                            groupViewItem.ToolTipText = functionBlock.ToolTipText;
                            groupViewItem.Visible = true;
                            groupView.GroupViewItems.Add(groupViewItem);
                        }
                    groupView.Refresh();
                }
            }
            ToolBox.TpFFOther.Controls.Clear();

            var othersGroupView = new GroupView();

            ToolBox.TpFFOther.Controls.Add(othersGroupView);
            othersGroupView.GroupViewItemSelected += toolboxButton_Click;
            InitializeGroupView(othersGroupView,ToolBarImages);
            CreateFFDOthersGroupViewItems(othersGroupView);
            MainManager.WindowLayoutHost.ResumeMainWindowLayout(false);
        }

        private void InitializeGroupView(GroupView view,ImageList toolboxImageList)
        {
            view.SmallImageList = toolboxImageList;
            view.SelectedItem = -1;
            view.BorderStyle = ToolBox.gvSFC.BorderStyle;
            view.Dock = ToolBox.gvSFC.Dock;
            view.ForeColor = ToolBox.gvSFC.ForeColor;

            view.SmallImageView = ToolBox.gvSFC.SmallImageView;
            view.ButtonView = ToolBox.gvSFC.ButtonView;
            view.FlowView = ToolBox.gvSFC.FlowView;
            view.FlatLook = ToolBox.gvSFC.FlatLook;
            view.HighlightText = ToolBox.gvSFC.HighlightText;
            view.ThemesEnabled = ToolBox.gvSFC.ThemesEnabled;

            view.BackColor = ToolBox.gvSFC.BackColor;
            view.ForeColor = ToolBox.gvSFC.ForeColor;
            view.Font = ToolBox.gvSFC.Font;
            view.HighlightItemColor = ToolBox.gvSFC.HighlightItemColor;
            view.HighlightTextColor = ToolBox.gvSFC.HighlightTextColor;
            view.SelectingItemColor = ToolBox.gvSFC.SelectingItemColor;
            view.SelectingTextColor = ToolBox.gvSFC.SelectingTextColor;
            view.SelectedItemColor = ToolBox.gvSFC.SelectedItemColor;
            view.SelectedTextColor = ToolBox.gvSFC.SelectedTextColor;
            view.SelectedHighlightItemColor = ToolBox.gvSFC.SelectedHighlightItemColor;
            view.SelectedHighlightTextColor = ToolBox.gvSFC.SelectedHighlightTextColor;

            view.ImageSpacing = ToolBox.gvSFC.ImageSpacing;
            view.ItemXSpacing = ToolBox.gvSFC.ItemXSpacing;
            view.ItemYSpacing = ToolBox.gvSFC.ItemYSpacing;

            view.ClipSelectionBounds = ToolBox.gvSFC.ClipSelectionBounds;
            view.HighlightImage = ToolBox.gvSFC.HighlightImage;
            view.HighlightText = ToolBox.gvSFC.HighlightText;
            view.TextUnderline = ToolBox.gvSFC.TextUnderline;
            view.TextWrap = ToolBox.gvSFC.TextWrap;

            view.HighlightImageOffset = ToolBox.gvSFC.HighlightImageOffset;
            view.SelectingImageOffset = ToolBox.gvSFC.SelectingImageOffset;
            view.SelectingTextOffset = ToolBox.gvSFC.SelectingTextOffset;
            view.Visible = true;

        }

        internal void GroupViewFBDEnabled(bool b)
        {
            if (b)
            {
                GroupViewLadderEnabled(false);
                GroupViewSFCEnabled(false);
                GroupViewFFDEnabled(false);
                GroupView1499Enabled(false);
                GroupViewECCEnabled(false);
                ToolBox.Visible = true;
            }
            ToolBox.FBD.Visible = b;
            //            ToolBox.fbdTabItem.Visible = b;
        }

        internal void GroupViewFFDEnabled(bool b)
        {
            if (b)
            {
                GroupViewLadderEnabled(false);
                GroupViewSFCEnabled(false);
                GroupViewFBDEnabled(false);
                GroupView1499Enabled(false);
                GroupViewECCEnabled(false);
                ToolBox.Visible = true;
            }
            ToolBox.FF.Visible = b;
            //            ffdTabItem.Visible = b;
        }

        internal void GroupView1499Enabled(bool b)
        {
            if (b)
            {
                GroupViewLadderEnabled(false);
                GroupViewSFCEnabled(false);
                GroupViewFBDEnabled(false);
                GroupViewFFDEnabled(false);
                GroupViewECCEnabled(false);
                ToolBox.Visible = true;
            }
        }

        internal void GroupViewECCEnabled(bool b)
        {
            if (b)
            {
                GroupViewLadderEnabled(false);
                GroupViewSFCEnabled(false);
                GroupViewFBDEnabled(false);
                GroupViewFFDEnabled(false);
                GroupView1499Enabled(false);
                ToolBox.Visible = true;
            }
            ToolBox.ECC.Visible = b;
        }

        #region Ladder Editor

        internal void GroupViewLadderEnabled(bool b)
        {
            if (b)
            {
                GroupViewSFCEnabled(false);
                GroupViewFBDEnabled(false);
                GroupViewFFDEnabled(false);
                GroupView1499Enabled(false);
                GroupViewECCEnabled(false);
                ToolBox.Visible = true;
            }
            ToolBox.Ladder.Visible = b;
        }

        #endregion

        #region SFC Editor

        internal void GroupViewSFCEnabled(bool b)
        {
            if (b)
            {
                GroupViewLadderEnabled(false);
                GroupViewSFCEnabled(false);
                GroupViewFBDEnabled(false);
                GroupViewFFDEnabled(false);
                GroupView1499Enabled(false);
                GroupViewECCEnabled(false);
                ToolBox.Visible = true;
            }
            ToolBox.SFC.Visible = b;
            //            sfcTabItem.Visible = b;
        }

        #endregion

        #endregion
        public void toolboxButton_Click(object sender, EventArgs e)
        {
            try
            {
                var groupView = sender as GroupView;
                GroupViewItem viewItem = null;
                if (groupView != null)
                {
                    groupView.ButtonView = true;
                }

                var page = (Page)MainManager.WindowLayoutHost.GetActiveMdiChild();
                if (groupView != null)
                    viewItem = groupView.GroupViewItems[groupView.SelectedItem];
                if (viewItem != null)
                {
                    if (page != null && page.Editor != null && viewItem.Tag != null && viewItem.Tag.ToString() != "")
                    {
                        string strBlockType = viewItem.Tag.ToString().Split(':')[0];
                        string strBlockName = "";
                        if (viewItem.Tag.ToString().Split(':').Length > 1)
                            strBlockName = viewItem.Tag.ToString().Split(':')[1];
                        int blockType;
                        blockType = -1;

                        if (page.Editor is SFCEditor)
                            blockType =
                                (int)(System.Enum.Parse(typeof(SFCElementType), strBlockType));
                        else if (page.Editor is LadderEditor)
                        {
                            blockType =
                                (int)(System.Enum.Parse(typeof(LadderElementType), strBlockType));
                        }
                        else //FBD
                        {
                            blockType =
                                (int)(System.Enum.Parse(typeof(FbdElementType), strBlockType));
                        }
                        page.Editor.SetInsertElementMode(blockType, strBlockName,
                                                         viewItem.GroupView.Tag != null
                                                             ? viewItem.GroupView.Tag.ToString()
                                                             : "");
                    }
                    // Pointer items have an empty Tag. Some native toolbox items may
                    // leave Tag unset, so treat null the same way instead of calling ToString().
                    if (viewItem.Tag == null || viewItem.Tag.ToString() == "")
                        MainManager.Instance.DoPointerBarItemSelect();
                }
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
        }
        private void toolboxButton_KeyDown(object sender, KeyEventArgs e)
        {
            ToolBox.SearchItems(((GroupView)sender), e.KeyCode);
        }

        internal void InitializePanelsDock()
        {
            ToolBox.FBD.Dock = DockStyle.Fill;
            ToolBox.FF.Dock = DockStyle.Fill;
            ToolBox.SFC.Dock = DockStyle.Fill;
            ToolBox.Ladder.Dock = DockStyle.Fill;
            ToolBox.ECC.Dock = DockStyle.Fill;
        }

        internal void ClearOnClose()
        {
            pceToolBox.ClearOnClose();

   
        }
    }
}