using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.Debugging
{
    public partial class DebuggingFbdInstanceWindow : UserControl
    {
        public DebuggingFbdInstanceWindow()
        {
            InitializeComponent();
            items = new Dictionary<FbdFunctionBlock, ListViewItem>();
        }

        private readonly Dictionary<FbdFunctionBlock, ListViewItem> items;
        
        public void AddFbdInstance(FbdFunctionBlock instance)
        {
            ListViewItem newItem = listView1.Items.Add(instance.DisplayTypeName, 0);
            newItem.Tag = instance;
            items.Add(instance , newItem);
        }
        public void RemoveFbdInstance(FbdFunctionBlock instance)
        {
            ListViewItem removeItem = items[instance];
            listView1.Items.Remove(removeItem);

            items.Remove(instance);
        }

        public void SetActiveFbdInstance(FbdFunctionBlock currentInstance)
        {
            if (activatedInstance != null) 
                items[activatedInstance].ImageIndex = 0;

            if (currentInstance != null)
            {
                items[currentInstance].ImageIndex = 1;
                activatedInstance = currentInstance;
            }
        }


        private FbdFunctionBlock activatedInstance;
        private void listView1_ItemActivate(object sender, System.EventArgs e)
        {
            FbdFunctionBlock selectedItem = listView1.SelectedItems[0].Tag 
                as FbdFunctionBlock;

            if (selectedItem != null)
                DebuggerDesignEngine.Instance.ActiveFBDInstance(selectedItem);
        }


        public void Clear()
        {
            this.items.Clear();
            listView1.Items.Clear();
            listView1.SelectedItems.Clear();
            activatedInstance = null;
        }
    }
}
