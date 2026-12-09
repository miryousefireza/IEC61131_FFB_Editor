using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DXS.PCE.ControlLibrary.CommonForms.WPF
{
    /// <summary>
    /// Interaction logic for WpfBuildOptions.xaml
    /// </summary>
    public partial class WpfBuildOptions : UserControl
    {
        public frmBuildOptions FrmBuildOptions
        {
            get { return Tag as frmBuildOptions; }
        }


        public WpfBuildOptions()
        {
            InitializeComponent();
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            FrmBuildOptions.BtnOkClicked();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            FrmBuildOptions.Close();
        }


    }
}
