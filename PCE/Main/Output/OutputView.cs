using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.Main.Output
{
    public partial class OutputView : UserControl
    {
        public RichTextBox TextOutput
        {
            get { return textOutput; }
        }

        public OutputView()
        {
            InitializeComponent();
        }

        private void saveBarItem_Click(object sender, EventArgs e)
        {
            try
            {
                var saveDialogFile = new SaveFileDialog();
                saveDialogFile.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
                saveDialogFile.FilterIndex = 1;
                saveDialogFile.RestoreDirectory = true;
                if(saveDialogFile.ShowDialog() ==  DialogResult.OK)
                {
                    //Todo: RichText Box only works with \n
                    var txt = TextOutput.Text.Replace("\r", "");
                    File.WriteAllText(saveDialogFile.FileName, txt.Replace("\n", "\r\n"), Encoding.UTF8);
                }
            }
            catch (Exception exception)
            {
                Migrate.MainManager.WriteError(exception);
            }
        }

        private void findBarItem_Click(object sender, EventArgs e)
        {
            try
            {
                var richTextBoxFinds = RichTextBoxFinds.None;
                var sIndex = 0;
                var searchKey = textBoxBarItem1.Text.Trim();
                if(string.IsNullOrEmpty(searchKey))
                    return;
                if(TextOutput.SelectionStart < TextOutput.TextLength)
                    sIndex = TextOutput.SelectionStart;
                var sFindIndex = TextOutput.Find(searchKey, sIndex, richTextBoxFinds);
                if (TextOutput.SelectionStart == sFindIndex)
                {
                    sIndex++;
                    sFindIndex = TextOutput.Find(searchKey, sIndex, richTextBoxFinds);
                }
                if (sFindIndex == -1 && sIndex > 0)
                {
                    sIndex = 0;
                    sFindIndex = TextOutput.Find(searchKey, sIndex, richTextBoxFinds);
                }
                if(sFindIndex == -1)
                {
                    DialogManager.ShowError(string.Format("Can not find '{0}' in log text.", searchKey), "Search Error");
                    return;
                }
                TextOutput.SelectionStart = sFindIndex;
                TextOutput.SelectionLength = searchKey.Length;
                TextOutput.Select();             
            }
            catch (Exception exception)
            {
                Migrate.MainManager.WriteError(exception);
            }
        }

        private void textOutput_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Control && e.KeyCode == Keys.C && !string.IsNullOrEmpty(TextOutput.SelectedText))
                    Clipboard.SetText(TextOutput.SelectedText);
            }
            catch (Exception exception)
            {
                Migrate.MainManager.WriteError(exception);
            }

        }
    }
}
