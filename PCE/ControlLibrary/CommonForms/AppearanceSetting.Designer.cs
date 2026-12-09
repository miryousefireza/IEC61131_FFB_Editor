namespace DXS.PCE.ControlLibrary.CommonForms
{
    partial class AppearanceSetting
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.TreeView categoryTree;
        private System.Windows.Forms.TabControl settingsTabs;
        private System.Windows.Forms.TabPage colorsPage;
        private System.Windows.Forms.TabPage typographyPage;
        private System.Windows.Forms.Label foregroundLabel;
        private System.Windows.Forms.Label backgroundLabel;
        private System.Windows.Forms.Button foregroundButton;
        private System.Windows.Forms.Button backgroundButton;
        private System.Windows.Forms.Label fontLabel;
        private System.Windows.Forms.ComboBox fontComboBox;
        private System.Windows.Forms.NumericUpDown fontSizeBox;
        private System.Windows.Forms.CheckBox boldCheckBox;
        private System.Windows.Forms.Panel previewPanel;
        private System.Windows.Forms.Label previewLabel;
        private System.Windows.Forms.FlowLayoutPanel actionPanel;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.ColorDialog colorDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitContainer = new System.Windows.Forms.SplitContainer();
            categoryTree = new System.Windows.Forms.TreeView();
            settingsTabs = new System.Windows.Forms.TabControl();
            colorsPage = new System.Windows.Forms.TabPage();
            typographyPage = new System.Windows.Forms.TabPage();
            foregroundLabel = new System.Windows.Forms.Label();
            backgroundLabel = new System.Windows.Forms.Label();
            foregroundButton = new System.Windows.Forms.Button();
            backgroundButton = new System.Windows.Forms.Button();
            fontLabel = new System.Windows.Forms.Label();
            fontComboBox = new System.Windows.Forms.ComboBox();
            fontSizeBox = new System.Windows.Forms.NumericUpDown();
            boldCheckBox = new System.Windows.Forms.CheckBox();
            previewPanel = new System.Windows.Forms.Panel();
            previewLabel = new System.Windows.Forms.Label();
            actionPanel = new System.Windows.Forms.FlowLayoutPanel();
            applyButton = new System.Windows.Forms.Button();
            cancelButton = new System.Windows.Forms.Button();
            colorDialog = new System.Windows.Forms.ColorDialog();
            ((System.ComponentModel.ISupportInitialize)(splitContainer)).BeginInit();
            splitContainer.Panel1.SuspendLayout(); splitContainer.Panel2.SuspendLayout(); splitContainer.SuspendLayout();
            settingsTabs.SuspendLayout(); colorsPage.SuspendLayout(); typographyPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(fontSizeBox)).BeginInit();
            previewPanel.SuspendLayout(); actionPanel.SuspendLayout(); SuspendLayout();
            // Form
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 470);
            MinimumSize = new System.Drawing.Size(640, 420);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Appearance settings";
            Font = new System.Drawing.Font("Segoe UI", 9F);
            // Split layout
            splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            splitContainer.IsSplitterFixed = false;
            splitContainer.Panel1MinSize = 150;
            splitContainer.SplitterDistance = 190;
            splitContainer.Panel1.Padding = new System.Windows.Forms.Padding(10);
            splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(12);
            categoryTree.Dock = System.Windows.Forms.DockStyle.Fill;
            categoryTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            categoryTree.HideSelection = false;
            categoryTree.FullRowSelect = true;
            categoryTree.Nodes.AddRange(new System.Windows.Forms.TreeNode[] {
                new System.Windows.Forms.TreeNode("FBD"), new System.Windows.Forms.TreeNode("SFC"),
                new System.Windows.Forms.TreeNode("Ladder"), new System.Windows.Forms.TreeNode("Structured Text (ST)"),
                new System.Windows.Forms.TreeNode("Instruction List (IL)") });
            categoryTree.AfterSelect += CategoryTree_AfterSelect;
            splitContainer.Panel1.Controls.Add(categoryTree);
            // Tabs
            settingsTabs.Dock = System.Windows.Forms.DockStyle.Fill;
            settingsTabs.Controls.Add(colorsPage); settingsTabs.Controls.Add(typographyPage);
            colorsPage.Text = "Colors"; colorsPage.Padding = new System.Windows.Forms.Padding(16);
            foregroundLabel.AutoSize = true; foregroundLabel.Location = new System.Drawing.Point(18, 22); foregroundLabel.Text = "Text color";
            foregroundButton.Location = new System.Drawing.Point(150, 16); foregroundButton.Size = new System.Drawing.Size(130, 30); foregroundButton.Text = "Choose color"; foregroundButton.Click += ForegroundButton_Click;
            backgroundLabel.AutoSize = true; backgroundLabel.Location = new System.Drawing.Point(18, 68); backgroundLabel.Text = "Background color";
            backgroundButton.Location = new System.Drawing.Point(150, 62); backgroundButton.Size = new System.Drawing.Size(130, 30); backgroundButton.Text = "Choose color"; backgroundButton.Click += BackgroundButton_Click;
            previewPanel.Location = new System.Drawing.Point(18, 120); previewPanel.Size = new System.Drawing.Size(360, 120); previewPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            previewLabel.Dock = System.Windows.Forms.DockStyle.Fill; previewLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; previewLabel.Text = "Preview · PROGRAM Main\r\n    Motor := TRUE;"; previewLabel.Font = new System.Drawing.Font("Consolas", 11F);
            previewPanel.Controls.Add(previewLabel);
            colorsPage.Controls.Add(foregroundLabel); colorsPage.Controls.Add(foregroundButton); colorsPage.Controls.Add(backgroundLabel); colorsPage.Controls.Add(backgroundButton); colorsPage.Controls.Add(previewPanel);
            typographyPage.Text = "Typography"; typographyPage.Padding = new System.Windows.Forms.Padding(16);
            fontLabel.AutoSize = true; fontLabel.Location = new System.Drawing.Point(18, 22); fontLabel.Text = "Font family";
            fontComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; fontComboBox.Location = new System.Drawing.Point(150, 18); fontComboBox.Size = new System.Drawing.Size(220, 25);
            foreach (System.Drawing.FontFamily family in System.Drawing.FontFamily.Families) fontComboBox.Items.Add(family.Name);
            fontComboBox.SelectedItem = "Consolas"; if (fontComboBox.SelectedIndex < 0 && fontComboBox.Items.Count > 0) fontComboBox.SelectedIndex = 0;
            fontComboBox.SelectedIndexChanged += TypographyChanged;
            fontSizeBox.Location = new System.Drawing.Point(150, 62); fontSizeBox.Minimum = 7; fontSizeBox.Maximum = 32; fontSizeBox.Value = 11; fontSizeBox.ValueChanged += TypographyChanged;
            boldCheckBox.Location = new System.Drawing.Point(150, 104); boldCheckBox.AutoSize = true; boldCheckBox.Text = "Bold"; boldCheckBox.CheckedChanged += TypographyChanged;
            typographyPage.Controls.Add(fontLabel); typographyPage.Controls.Add(fontComboBox); typographyPage.Controls.Add(fontSizeBox); typographyPage.Controls.Add(boldCheckBox);
            splitContainer.Panel2.Controls.Add(settingsTabs);
            // Bottom actions
            actionPanel.Dock = System.Windows.Forms.DockStyle.Bottom; actionPanel.Height = 52; actionPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft; actionPanel.Padding = new System.Windows.Forms.Padding(8); actionPanel.WrapContents = false;
            applyButton.Text = "Apply"; applyButton.Width = 100; applyButton.Height = 30; applyButton.Click += ApplyButton_Click;
            cancelButton.Text = "Close"; cancelButton.Width = 100; cancelButton.Height = 30; cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            actionPanel.Controls.Add(cancelButton); actionPanel.Controls.Add(applyButton);
            Controls.Add(splitContainer); Controls.Add(actionPanel); CancelButton = cancelButton;
            ((System.ComponentModel.ISupportInitialize)(splitContainer)).EndInit(); splitContainer.Panel1.ResumeLayout(false); splitContainer.Panel2.ResumeLayout(false); splitContainer.ResumeLayout(false);
            settingsTabs.ResumeLayout(false); colorsPage.ResumeLayout(false); colorsPage.PerformLayout(); typographyPage.ResumeLayout(false); typographyPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(fontSizeBox)).EndInit(); previewPanel.ResumeLayout(false); actionPanel.ResumeLayout(false); ResumeLayout(false);
        }
    }
}
