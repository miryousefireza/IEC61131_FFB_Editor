using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DXS.EventLogger.ViewManager
{
    public partial class FrmAddCategory : Form
    {
        public FrmAddCategory()
        {
            InitializeComponent();
        }

        public string CategoryName
        {
            get
            {
                return txtCategoryName.Text.Trim();
            }
        }
    }
}
