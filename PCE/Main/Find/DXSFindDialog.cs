using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;

namespace DXS.PCE.Main.Find
{
    public enum TreeSearchItems
    {
        All,
        Pin,
        Variable,
        [Description("Block Instance")] BlockInstance,
        SFC,
        FBD,
        ST,
        IL,
        Ladder,
        FFB,
        [Description("Control Strategy")] ControlStrategy,
        Device,
        Folder,
        Channel,
        ExecutionOrder,
        DDItemId
    }

    public partial class FindDialog : Form
    {
        private static FindDialog instance;

        public static FindDialog Instance
        {
            get
            {
                if (instance == null || instance.IsDisposed)
                    instance = new FindDialog();
                return instance;
            }
        }
        public void SetWholeWordCond(bool isWholeWord)
        {
            wholeWordChkBox.Checked = isWholeWord;
        }

        public void SetCaseSensitivity(bool isCaseSensitive)
        {
            matchCaseChkBox.Checked = isCaseSensitive;
        }

        public TextBox TagName
        {
            get
            {
                return tagName;
            }
        }
        private void OKBut_Click(object sender, EventArgs e)
        {
            FindManager.AddToHistory(tagName.Text);
            FindManager.IsCaseSensitive = matchCaseChkBox.Checked;
            FindManager.IsWholeWord = wholeWordChkBox.Checked;
            ProjectSearcher.IsCaseSensitive = FindManager.IsCaseSensitive;
            ProjectSearcher.IsWholeword = FindManager.IsWholeWord;

            if (FindManager.Mode == 2) //case: searching in watch
            {
                Dispose();
                return;
            }

            if (ProjectSearcher.findSearchRoot())
            {
                var searchResult = new List<SearchedProjectItem>();
                if (FindManager.Mode == 0) //Search originated from tree
                {
                    var allChildren = new ArrayList();
                    ProjectSearcher.listChildren(allChildren, ProjectSearcher.SearchRoot);
                    foreach (ControlLibrary.XmlTreeView.XmlTreeNode cur in allChildren)
                    {
                        SearchUtil.AddAllUnexisting(searchResult, FindManager.Instance.Search(cur));
                    }
                }
                else //Search originated from editor
                {
                    SearchUtil.AddAllUnexisting(searchResult, FindManager.Instance.Search(ProjectSearcher.SearchRoot));
                }

                var selected = (TreeSearchItems)Enum.Parse(typeof(TreeSearchItems), findCombo.SelectedItem.ToString());
                int showMode = (selected == TreeSearchItems.FBD||
                                selected == TreeSearchItems.SFC || selected == TreeSearchItems.Ladder ||
                                selected == TreeSearchItems.IL || selected == TreeSearchItems.ST) ? 1 : 0;
                SearchResultControl.showResults(searchResult, showMode);
                Dispose();
            }
        }

        public FindDialog()
        {
            InitializeComponent();
            InitializeFindComboBox(0);
            InitializeClassComboBox();
        }
        private void InitializeClassComboBox()
        {
            classCombo.SelectedIndex = 0;
        }

        public void InitializeFindComboBox(int m)
        {
            FindManager.Mode = m;
            findCombo.Items.Clear();
            if (FindManager.Mode == 0 && FindManager.TreeSearchItems != null)
            {
                findCombo.Items.AddRange(FindManager.TreeSearchItems);
            }
            else if (FindManager.Mode == 2)
            {
                
            }
            else
                findCombo.Items.AddRange(FindManager.PageSearchItems);

            findCombo.SelectedIndex = 0;
        }

        private void findCombo_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (FindManager.Mode == 2)
            {
                varGroupBox.Visible = false;
                fbGroupBox.Visible = false;
                allGroupBox.Visible = true;
                allGroupBox.BringToFront();
            }
            else
            {
                var selected = (TreeSearchItems)Enum.Parse(typeof(TreeSearchItems), findCombo.SelectedItem.ToString());
                switch (selected)
                {
                    case TreeSearchItems.Pin:
                    case TreeSearchItems.Variable:
                        fbGroupBox.Visible = false;
                        allGroupBox.Visible = false;
                        varGroupBox.Visible = true;
                        varGroupBox.BringToFront();
                        break;
                    case TreeSearchItems.BlockInstance:
                        varGroupBox.Visible = false;
                        allGroupBox.Visible = false;
                        fbGroupBox.Visible = true;
                        fbGroupBox.BringToFront();
                        break;
                    default:
                        varGroupBox.Visible = false;
                        fbGroupBox.Visible = false;
                        allGroupBox.Visible = true;
                        allGroupBox.BringToFront();
                        break;
                }
            }
        }

        private void FindDialog_Load(object sender, EventArgs e)
        {
            SetWholeWordCond(FindManager.IsWholeWord);
            SetCaseSensitivity(FindManager.IsCaseSensitive);
            FindManager.Instance.SetLookInPath(lookInTxt.Text);
            if (FindManager.Mode != 0)
                lookInTxt.Enabled = false;
        }

        private void CancelBut_Click(object sender, EventArgs e)
        {
            Dispose();
        }
        private void findNext_Click(object sender, EventArgs e)
        {
            FindManager.Instance.ShowNeighbour(1);
        }

        private void findPrevious_Click(object sender, EventArgs e)
        {
            FindManager.Instance.ShowNeighbour(-1);
        }

    }
}