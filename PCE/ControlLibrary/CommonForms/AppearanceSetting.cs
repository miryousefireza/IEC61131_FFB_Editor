using System;
using System.Drawing;
using System.Windows.Forms;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    /// <summary>Native WinForms appearance editor for IEC language views.</summary>
    public partial class AppearanceSetting : Form
    {
        public sealed class AppearanceOptions
        {
            public Color Foreground { get; set; }
            public Color Background { get; set; }
            public string FontFamily { get; set; }
            public float FontSize { get; set; }
            public bool Bold { get; set; }
        }

        public AppearanceOptions SelectedOptions { get; private set; }

        public AppearanceSetting()
        {
            InitializeComponent();
            SelectedOptions = new AppearanceOptions
            {
                Foreground = previewLabel.ForeColor,
                Background = previewLabel.BackColor,
                FontFamily = previewLabel.Font.FontFamily.Name,
                FontSize = previewLabel.Font.Size,
                Bold = previewLabel.Font.Bold
            };
            categoryTree.SelectedNode = categoryTree.Nodes[0];
            UpdatePreview();
        }

        private void CategoryTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Text = "Appearance settings — " + e.Node.Text;
        }

        private void ForegroundButton_Click(object sender, EventArgs e)
        {
            colorDialog.Color = previewLabel.ForeColor;
            if (colorDialog.ShowDialog(this) == DialogResult.OK) previewLabel.ForeColor = colorDialog.Color;
        }

        private void BackgroundButton_Click(object sender, EventArgs e)
        {
            colorDialog.Color = previewLabel.BackColor;
            if (colorDialog.ShowDialog(this) == DialogResult.OK) previewLabel.BackColor = colorDialog.Color;
        }

        private void TypographyChanged(object sender, EventArgs e) { UpdatePreview(); }

        private void UpdatePreview()
        {
            if (fontComboBox.SelectedItem == null || fontSizeBox.Value <= 0) return;
            FontStyle style = boldCheckBox.Checked ? FontStyle.Bold : FontStyle.Regular;
            previewLabel.Font = new Font(fontComboBox.SelectedItem.ToString(), (float)fontSizeBox.Value, style);
        }

        private void ApplyButton_Click(object sender, EventArgs e)
        {
            SelectedOptions = new AppearanceOptions
            {
                Foreground = previewLabel.ForeColor,
                Background = previewLabel.BackColor,
                FontFamily = previewLabel.Font.FontFamily.Name,
                FontSize = previewLabel.Font.Size,
                Bold = previewLabel.Font.Bold
            };
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
