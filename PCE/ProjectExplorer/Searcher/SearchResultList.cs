using System;
using System.Collections;
using System.Windows.Forms;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchResultList : ListView
    {
        private Hashtable items;
        private int currentIndex; // used for f3 to iterate through results
        private bool isEmpty;

        public SearchResultList()
        {
            items = new Hashtable();
            currentIndex = -1;
            isEmpty = true;
            base.Dock = DockStyle.Fill;
            base.Cursor = Cursors.Hand;
            ColumnClick += listView_ColumnClick;
            Click += listView_DoubleClick;
        }

        public void addItem(SearchedProjectItem spItem)
        {
            addItem(spItem, "");
        }

        public void addItem(SearchedProjectItem spItem, string key)
        {
            var item = new ListViewItem(spItem.Values);
//            int counter = -1;
//            for (int i = 0; i < spItem.ColumnNames.Length; i++ )
//            {
//                string name = spItem.ColumnNames[i];
//                if (name.Equals("Path", StringComparison.OrdinalIgnoreCase))
//                {
//                    counter = i;
//                    break;
//                }
//            }
//            if (key != null && key.Equals("All") && counter != -1 )
//            {
//                item.SubItems[counter].Text = spItem.Values[spItem.Values.Length - 1];
//                if(counter != 1)
//                    item.SubItems[1].Text = "";
//            }
            Items.Add(item);
            items.Add(item, spItem);
            isEmpty = false;
        }

        public void clear()
        {
            items.Clear();
            Clear();
            ListViewItemSorter = null; //dont delete this line : prevents an exception
            currentIndex = -1;
            isEmpty = true;
        }

        public void addNotFoundDummy()
        {
            Items.Add("No matching item found!");
        }

        public void goNext()
        {
            if (items.Count > 0)
                currentIndex = (currentIndex + 1) % items.Count;
        }

        public SearchedProjectItem getItem(int index)
        {
            if (index < items.Count)
                return getItem(Items[index]);
            return null;
        }

        public SearchedProjectItem getItem(ListViewItem listViewItem)
        {
            if (items.ContainsKey(listViewItem))
                return (SearchedProjectItem)items[listViewItem];
            return null;
        }

        public int CurrentIndex
        {
            get { return currentIndex; }
        }

        public bool IsEmpty
        {
            get { return isEmpty; }
        }

        private void listView_DoubleClick(object sender, EventArgs e)
        {
            SelectedListViewItemCollection selItems = SelectedItems;
            if (selItems.Count > 0)
            {
                ListViewItem selItem = selItems[selItems.Count - 1];
                SearchedProjectItem selected = getItem(selItem);
                if (selected != null)
                    selected.showSelf();
            }
        }

        private void listView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            ListViewItemSorter = ListViewComparer.getInstance(e.Column);
            Sort();
        }
    }
}
