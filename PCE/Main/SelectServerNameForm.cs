using System;
using System.Windows.Forms;

namespace DXS.PCE.Main
{
    public partial class SelectServerNameForm : Form
    {
        public SelectServerNameForm()
        {
            InitializeComponent();
        }

        public bool ConfigServer(out string serverName)
        {
            if (ShowDialog() == DialogResult.OK)
            {
                serverName = textBox1.Text;
                return true;
            }
            serverName = "";
            return false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
        }
    }
}