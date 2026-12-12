using System;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Windows.Forms;

namespace DXS.PCE.Main.Toolbox
{
    /// <summary>
    /// Native WinForms list control implementing the subset of grouped item behavior used by
    /// the FBD, Ladder and SFC tool palettes.
    /// </summary>
    public class GroupView : ListView
    {
        private readonly GroupViewItemCollection items;
        private int selectedItem = -1;

        public GroupView()
        {
            items = new GroupViewItemCollection(this);
            View = System.Windows.Forms.View.LargeIcon;
            MultiSelect = false;
            HideSelection = false;
            FullRowSelect = true;
            BorderStyle = BorderStyle.None;
            ShowItemToolTips = true;
            SelectedItemColor = SystemColors.Highlight;
            SelectedIndexChanged += HandleSelectedIndexChanged;
        }

        public GroupViewItemCollection GroupViewItems { get { return items; } }
        public event EventHandler GroupViewItemSelected;
        public int SelectedItem
        {
            get { return SelectedIndices.Count == 0 ? -1 : SelectedIndices[0]; }
            set
            {
                selectedItem = value;
                BeginUpdate();
                foreach (ListViewItem item in Items) item.Selected = false;
                if (value >= 0 && value < Items.Count)
                {
                    Items[value].Selected = true;
                    Items[value].Focused = true;
                    EnsureVisible(value);
                }
                EndUpdate();
            }
        }

        public Color SelectedItemColor { get; set; }
        public Color HighlightItemColor { get; set; }
        public Color SelectedHighlightItemColor { get; set; }
        public bool ButtonView { get; set; }
        public bool FlowView { get; set; }
        public bool FlatLook { get; set; }
        public bool ThemesEnabled { get; set; }
        public bool IntegratedScrolling { get; set; }
        public bool ShowFlowViewItemText { get; set; }
        public bool SmallImageView
        {
            get { return View == System.Windows.Forms.View.List || View == System.Windows.Forms.View.SmallIcon; }
            set { View = value ? System.Windows.Forms.View.List : System.Windows.Forms.View.LargeIcon; }
        }
        public bool HighlightText { get; set; }
        public bool ClipSelectionBounds { get; set; }
        public bool HighlightImage { get; set; }
        public bool TextUnderline { get; set; }
        public bool TextWrap { get; set; }
        public int ImageSpacing { get; set; }
        public int ItemXSpacing { get; set; }
        public int ItemYSpacing { get; set; }
        public Point HighlightImageOffset { get; set; }
        public Point SelectingImageOffset { get; set; }
        public Point SelectingTextOffset { get; set; }
        public Color HighlightTextColor { get; set; }
        public Color SelectingItemColor { get; set; }
        public Color SelectingTextColor { get; set; }
        public Color SelectedTextColor { get; set; }
        public Color SelectedHighlightTextColor { get; set; }
        public void BringItemIntoView(int index)
        {
            if (index >= 0 && index < Items.Count) EnsureVisible(index);
        }

        private void HandleSelectedIndexChanged(object sender, EventArgs e)
        {
            selectedItem = SelectedIndices.Count == 0 ? -1 : SelectedIndices[0];
            var handler = GroupViewItemSelected;
            if (handler != null && selectedItem >= 0) handler(this, EventArgs.Empty);
        }

        public sealed class GroupViewItemCollection : Collection<GroupViewItem>
        {
            private readonly GroupView owner;
            internal GroupViewItemCollection(GroupView owner) { this.owner = owner; }
            protected override void InsertItem(int index, GroupViewItem item)
            {
                base.InsertItem(index, item);
                item.GroupView = owner;
                owner.Items.Insert(index, item);
            }
            protected override void SetItem(int index, GroupViewItem item)
            {
                owner.Items.RemoveAt(index);
                base.SetItem(index, item);
                item.GroupView = owner;
                owner.Items.Insert(index, item);
            }
            protected override void RemoveItem(int index)
            {
                owner.Items.RemoveAt(index);
                base.RemoveItem(index);
            }
            protected override void ClearItems()
            {
                owner.Items.Clear();
                base.ClearItems();
            }
            public void AddRange(GroupViewItem[] values)
            {
                if (values == null) return;
                foreach (GroupViewItem value in values) Add(value);
            }
        }
    }

    public class GroupViewItem : ListViewItem
    {
        private bool visible = true;
        public GroupView GroupView { get; internal set; }
        public GroupViewItem() { }
        public GroupViewItem(string text, int imageIndex) : base(text, imageIndex) { }
        public GroupViewItem(string text, int imageIndex, bool visible, object image, string toolTipText)
            : base(text, imageIndex)
        {
            Visible = visible;
            ToolTipText = toolTipText;
            // In the legacy GroupView, string image metadata was also the toolbox
            // command identifier consumed by MainToolBoxManager. Preserve that contract
            // explicitly; image resources (used by Pointer entries) remain null Tags.
            Tag = image as string;
        }
        public bool Visible
        {
            get { return visible; }
            set { visible = value; }
        }
    }
}
