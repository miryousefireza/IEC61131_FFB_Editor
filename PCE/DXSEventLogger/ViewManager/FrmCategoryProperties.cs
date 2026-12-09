using System;
using System.Windows.Forms;
using DXS.EventLogger.LogManager;
using Janus.Windows.GridEX;

namespace DXS.EventLogger.ViewManager
{
    internal partial class FrmCategoryProperties : Form
    {
        public bool AutoRefresh
        {
            get { return chkAutoRefresh.Checked; }
            set { chkAutoRefresh.Checked = value;}
        }

        private string _selectedCategory;

        public CategoryConfig CategoryConfig { get; set; }

        public string SelectedCategory
        {
            get { return _selectedCategory; }
            set
            {
                _selectedCategory = value;
                lblSelectedCategory.Text = "Selected Category: " + _selectedCategory;                
            }
        }

        public FrmCategoryProperties()
        {
            InitializeComponent();
            FillComboWithEnumValues(cboGridlines, typeof(GridLines));
            FillComboWithEnumValues(cboGridlineStyle, typeof(GridLineStyle));

        }

        public void LoadCategory()
        {
            if(CategoryConfig != null)
            {
                chkShowActionType.Checked = CategoryConfig.ShowActionType;
                chkShowDateTime.Checked = CategoryConfig.ShowDateTime;
                chkShowErrorCode.Checked = CategoryConfig.ShowErrorCode;
                chkSowUserName.Checked = CategoryConfig.ShowUserName;
                chkShowTime.Checked = CategoryConfig.ShowTime;
                chkShowDate.Checked = CategoryConfig.ShowDate;
                chkShowProjectName.Checked = CategoryConfig.ShowProjectName;
                chkShowPrivateSize.Checked = CategoryConfig.ShowPrivateSize;
                chkVirtualSize.Checked = CategoryConfig.ShowVirtualSize;
                maxNumericUpDown.Value = CategoryConfig.MaxLogNumber;
                showNumberNumericUpDown.Value = CategoryConfig.ShowLogNumber;

                chkRowHeaders.Checked = CategoryConfig.RowHeaders;
                chkVisualStyles.Checked = CategoryConfig.UseXpVisualStyles;
                chkAlternatingRows.Checked = CategoryConfig.AlternatingRows;
                chkGroupByBox.Checked = CategoryConfig.GroupByBox;
                chkOffice2003.Checked = CategoryConfig.VisualStyleOffice2003;
                chkRecordNavigator.Checked = CategoryConfig.RecordNavigator;

                cboGridlines.SelectedText = CategoryConfig.GridLines.ToString();
                cboGridlineStyle.SelectedText = CategoryConfig.GridLineStyle.ToString();


                
            }
            else
            {
                chkShowActionType.Checked = true;
                chkShowDateTime.Checked = true;
                chkShowErrorCode.Checked = true;
                chkSowUserName.Checked = true;
                chkShowTime.Checked = true;
                chkShowDate.Checked = true;
                chkShowProjectName.Checked = true;
                maxNumericUpDown.Value = 10000;
                showNumberNumericUpDown.Value = 10000;

                chkRowHeaders.Checked = false;
                chkVisualStyles.Checked = false;
                chkAlternatingRows.Checked = false;
                chkGroupByBox.Checked = true;
                chkOffice2003.Checked = false;
                chkRecordNavigator.Checked = false;

                cboGridlines.SelectedText = GridLines.Default.ToString();
                cboGridlineStyle.SelectedText = GridLineStyle.Default.ToString();

            }
        }

        public CategoryConfig GetCurrentCategoryConfig()
        {
            var category = new CategoryConfig();
            category.MaxLogNumber = (int) maxNumericUpDown.Value;
            category.ShowLogNumber = (int) showNumberNumericUpDown.Value;
            category.ShowActionType = chkShowActionType.Checked;
            category.ShowDateTime = chkShowDateTime.Checked;
            category.ShowErrorCode = chkShowErrorCode.Checked;
            category.ShowUserName = chkSowUserName.Checked;
            category.ShowDate = chkShowDate.Checked;
            category.ShowTime = chkShowTime.Checked;
            category.ShowProjectName = chkShowProjectName.Checked;

            category.AlternatingRows = chkAlternatingRows.Checked;
            category.GroupByBox = chkGroupByBox.Checked;
            category.RecordNavigator = chkRecordNavigator.Checked;
            category.RowHeaders = chkRowHeaders.Checked;
            category.UseXpVisualStyles = chkVisualStyles.Checked;
            category.VisualStyleOffice2003 = chkOffice2003.Checked;
            
            category.GridLines = (GridLines)Enum.Parse(typeof(GridLines), cboGridlines.SelectedItem.ToString());
            category.GridLineStyle = (GridLineStyle)Enum.Parse(typeof(GridLineStyle), cboGridlineStyle.SelectedItem.ToString());
           


            return category;
        }

        #region Customize Appearance

        private GridEX _grid;
        public GridEX Grid
        {
            get
            {
                return _grid;
            }
            set
            {
                _grid = value;
                ReadGridProperties();
            }
        }

        private void FillComboWithEnumValues(ComboBox combo, Type enumType)
        {
            Array values = Enum.GetValues(enumType);
            object[] styles = new object[values.Length];
            values.CopyTo(styles, 0);
            combo.Items.AddRange(styles);
        }

      
        private void ReadGridProperties()
        {
            if (_grid != null)
            {
                if (_grid.ThemedAreas == ThemedArea.None)
                {
                    chkVisualStyles.Checked = false;
                }
                else
                {
                    chkVisualStyles.Checked = true;
                }
                if (_grid.VisualStyle == VisualStyle.Office2003)
                {
                    chkOffice2003.Checked = true;
                }
                else
                {
                    chkOffice2003.Checked = false;
                }
                if (_grid.RowHeaders == InheritableBoolean.True)
                {
                    chkRowHeaders.Checked = true;
                }
                else
                {
                    chkRowHeaders.Checked = false;
                }
                chkGroupByBox.Checked = _grid.GroupByBoxVisible;
                chkAlternatingRows.Checked = _grid.AlternatingColors;
                chkRecordNavigator.Checked = _grid.RecordNavigator;
                cboGridlines.SelectedItem = _grid.GridLines;
                cboGridlineStyle.SelectedItem = _grid.GridLineStyle;
            }
        }


        #endregion

        private void chkVisualStyles_CheckedChanged(object sender, EventArgs e)
        {
            //You can use themes only in some areas of the control
            //but in this sample we use just all or none
            if (chkVisualStyles.Checked)
            {
                _grid.ThemedAreas = ThemedArea.All;
            }
            else
            {
                _grid.ThemedAreas = ThemedArea.None;
            }
        }

        private void chkGroupByBox_CheckedChanged(object sender, EventArgs e)
        {
            _grid.GroupByBoxVisible = chkGroupByBox.Checked;       
        }

        private void chkAlternatingRows_CheckedChanged(object sender, EventArgs e)
        {
            _grid.AlternatingColors = chkAlternatingRows.Checked;     
        }

        private void chkRowHeaders_CheckedChanged(object sender, EventArgs e)
        {

            if (chkRowHeaders.Checked)
            {
                _grid.RowHeaders = InheritableBoolean.True;
            }
            else
            {
                _grid.RowHeaders = InheritableBoolean.False;
            }
        }

        private void chkOffice2003_CheckedChanged(object sender, EventArgs e)
        {
            if (chkOffice2003.Checked)
            {
                _grid.VisualStyle = VisualStyle.Office2003;
            }
            else
            {
                _grid.VisualStyle = VisualStyle.Standard;
            }
        }

        private void chkRecordNavigator_CheckedChanged(object sender, EventArgs e)
        {
            _grid.RecordNavigator = chkRecordNavigator.Checked;    
        }

        private void cboGridlines_SelectedIndexChanged(object sender, EventArgs e)
        {
            _grid.GridLines = (GridLines)cboGridlines.SelectedItem;    
        }

        private void cboGridlineStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            _grid.GridLineStyle = (GridLineStyle)cboGridlineStyle.SelectedItem;   
        }

    }
}