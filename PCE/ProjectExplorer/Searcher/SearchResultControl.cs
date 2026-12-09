using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    public class SearchResultControl : TabControl
    {
        private Hashtable resultLists;

        public SearchResultControl()
        {
            resultLists = new Hashtable();
            base.Dock = DockStyle.Fill;
        }

        public void addItem(SearchedProjectItem item, int all)
        {
            //if (all > 0)
                addItem(item, "All");
            
            if (item is SearchedBlockInstanceItem || item is SearchedLDFBItem)
                addItem(item, "Blocks");
            else if (item is SearchedVariableItem)
                addItem(item, "Variables");
            else if (item is SearchedPinItem)
                addItem(item, "Pins");
            else if (item is SearchedPinUsageItem)
                addItem(item, "Pin usages");
            else if (item is SearchedLDElementItem)
                addItem(item, "Ladder elements");
        }

        private void addItem(SearchedProjectItem item, string key)
        {
            SearchResultList resultList;
            if (!resultLists.ContainsKey(key))
                resultList = createResultList(key, item.ColumnNames);
            else
                resultList = (SearchResultList) resultLists[key];

            resultList.addItem(item, key);
        }

        public void addNotFoundDummy()
        {
            SearchResultList resultList = createResultList("All", new string[]{});
            resultList.Items.Add("No matching item found!");
        }

        private SearchResultList createResultList(string key, string[] columnNames)
        {
            SearchResultList resultList;
            resultList = new SearchResultList();
            foreach (string str in columnNames)
                resultList.Columns.Add(str);
            
            //resultList.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);

            if (columnNames.Length == 0 || columnNames.Length == 1)
                resultList.View = View.List;//SmallIcon; //change this, didnt know what to choose
            else
                resultList.View = View.Details;

            resultLists.Add(key, resultList);
            TabPage tabPage = new TabPage(key);
            tabPage.Controls.Add(resultList);
            Controls.Add(tabPage);
            return resultList;
        }

        public void clear()
        {
            foreach (Object o in resultLists.Values)
                ((SearchResultList) o).clear();
            resultLists.Clear();
            TabPages.Clear();
        }

        public static void showResults(List<SearchedProjectItem> resultsFromSearch, int all)
        {
            MainManager.Instance.ShowSearchResultTab();
            MainManager.Instance.DoViewSearchResultClicked();

            SearchResultControl control = MainManager.SearchResultControl;
            control.clear();

            if (resultsFromSearch == null || resultsFromSearch.Count == 0)
                control.addNotFoundDummy();
            
            if(resultsFromSearch != null)
            foreach (SearchedProjectItem item in resultsFromSearch){
                if (item is SearchedSFCElementItem)
                    all = 1;
                control.addItem(item, all);
            }
            control.refresh();
            MainManager.Instance.ShowTab(MainManager.SearchResultControl); //2 for result
        }

        private void refresh()
        {
            foreach (Object o in resultLists.Values)
            {
                var resultList = o as SearchResultList;
                if(resultList == null)
                    continue;

                for (int i = 0; i < resultList.Columns.Count;i++ )
                {
                    var column = resultList.Columns[i];
                    int preWidth = column.Width;
                    resultList.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
                    if (preWidth > column.Width)
                        resultList.Columns[i].Width = preWidth;
                }
            }
            Refresh();
        }

        public void showNextItem()
        {
            if (SelectedTab != null)
            {
                var resultList = (SearchResultList) resultLists[SelectedTab.Text];
                SearchedProjectItem item;
                if (resultList != null && !resultList.IsEmpty)
                {
                    resultList.goNext();
                    item = resultList.getItem(resultList.CurrentIndex);
                    item.showSelf();
                }
            }
        }
    }
}
