using System;
using System.Windows.Forms;
using DXS.EventLogger.LogManager;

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
            FillComboWithEnumValues(cboGridlines, typeof(NativeGridLines));
            FillComboWithEnumValues(cboGridlineStyle, typeof(NativeGridLineStyle));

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

                cboGridlines.SelectedItem = CategoryConfig.GridLines;
                cboGridlineStyle.SelectedItem = CategoryConfig.GridLineStyle;


                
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
                chkShowPrivateSize.Checked = true;
                chkVirtualSize.Checked = true;
                maxNumericUpDown.Value = 10000;
                showNumberNumericUpDown.Value = 10000;

                chkRowHeaders.Checked = false;
                chkVisualStyles.Checked = false;
                chkAlternatingRows.Checked = false;
                chkGroupByBox.Checked = true;
                chkOffice2003.Checked = false;
                chkRecordNavigator.Checked = false;

                cboGridlines.SelectedItem = NativeGridLines.Default;
                cboGridlineStyle.SelectedItem = NativeGridLineStyle.Default;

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
            category.ShowPrivateSize = chkShowPrivateSize.Checked;
            category.ShowVirtualSize = chkVirtualSize.Checked;

            category.AlternatingRows = chkAlternatingRows.Checked;
            category.GroupByBox = chkGroupByBox.Checked;
            category.RecordNavigator = chkRecordNavigator.Checked;
            category.RowHeaders = chkRowHeaders.Checked;
            category.UseXpVisualStyles = chkVisualStyles.Checked;
            category.VisualStyleOffice2003 = chkOffice2003.Checked;
            
            category.GridLines = (NativeGridLines)Enum.Parse(typeof(NativeGridLines), cboGridlines.SelectedItem.ToString());
            category.GridLineStyle = (NativeGridLineStyle)Enum.Parse(typeof(NativeGridLineStyle), cboGridlineStyle.SelectedItem.ToString());
           


            return category;
        }

        #region Customize Appearance

        private NativeLogGrid _grid;
        public NativeLogGrid Grid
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
                if (_grid.ThemedAreas == NativeThemedArea.None)
                {
                    chkVisualStyles.Checked = false;
                }
                else
                {
                    chkVisualStyles.Checked = true;
                }
                if (_grid.VisualStyle == NativeVisualStyle.Office2003)
                {
                    chkOffice2003.Checked = true;
                }
                else
                {
                    chkOffice2003.Checked = false;
                }
                if (_grid.RowHeaders == NativeInheritableBoolean.True)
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
            if (_grid == null) return;
            //You can use themes only in some areas of the control
            //but in this sample we use just all or none
            if (chkVisualStyles.Checked)
            {
                _grid.ThemedAreas = NativeThemedArea.All;
            }
            else
            {
                _grid.ThemedAreas = NativeThemedArea.None;
            }
        }

        private void chkGroupByBox_CheckedChanged(object sender, EventArgs e)
        {
            if (_grid == null) return;
            _grid.GroupByBoxVisible = chkGroupByBox.Checked;       
        }

        private void chkAlternatingRows_CheckedChanged(object sender, EventArgs e)
        {
            if (_grid == null) return;
            _grid.AlternatingColors = chkAlternatingRows.Checked;     
        }

        private void chkRowHeaders_CheckedChanged(object sender, EventArgs e)
        {
            if (_grid == null) return;

            if (chkRowHeaders.Checked)
            {
                _grid.RowHeaders = NativeInheritableBoolean.True;
            }
            else
            {
                _grid.RowHeaders = NativeInheritableBoolean.False;
            }
        }

        private void chkOffice2003_CheckedChanged(object sender, EventArgs e)
        {
            if (_grid == null) return;
            if (chkOffice2003.Checked)
            {
                _grid.VisualStyle = NativeVisualStyle.Office2003;
            }
            else
            {
                _grid.VisualStyle = NativeVisualStyle.Standard;
            }
        }

        private void chkRecordNavigator_CheckedChanged(object sender, EventArgs e)
        {
            if (_grid == null) return;
            _grid.RecordNavigator = chkRecordNavigator.Checked;    
        }

        private void cboGridlines_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_grid == null || cboGridlines.SelectedItem == null) return;
            _grid.GridLines = (NativeGridLines)cboGridlines.SelectedItem;    
        }

        private void cboGridlineStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_grid == null || cboGridlineStyle.SelectedItem == null) return;
            _grid.GridLineStyle = (NativeGridLineStyle)cboGridlineStyle.SelectedItem;   
        }

    }
}