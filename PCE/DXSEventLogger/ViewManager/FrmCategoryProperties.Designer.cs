namespace DXS.EventLogger.ViewManager
{
    partial class FrmCategoryProperties
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCategoryProperties));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.showNumberNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.maxNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkShowProjectName = new System.Windows.Forms.CheckBox();
            this.chkShowTime = new System.Windows.Forms.CheckBox();
            this.chkShowDate = new System.Windows.Forms.CheckBox();
            this.chkShowActionType = new System.Windows.Forms.CheckBox();
            this.chkShowErrorCode = new System.Windows.Forms.CheckBox();
            this.chkSowUserName = new System.Windows.Forms.CheckBox();
            this.chkShowDateTime = new System.Windows.Forms.CheckBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.lblSelectedCategory = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cboGridlineStyle = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cboGridlines = new System.Windows.Forms.ComboBox();
            this.Gridlines = new System.Windows.Forms.Label();
            this.chkOffice2003 = new System.Windows.Forms.CheckBox();
            this.chkRecordNavigator = new System.Windows.Forms.CheckBox();
            this.chkAlternatingRows = new System.Windows.Forms.CheckBox();
            this.chkGroupByBox = new System.Windows.Forms.CheckBox();
            this.chkRowHeaders = new System.Windows.Forms.CheckBox();
            this.chkVisualStyles = new System.Windows.Forms.CheckBox();
            this.chkShowPrivateSize = new System.Windows.Forms.CheckBox();
            this.chkVirtualSize = new System.Windows.Forms.CheckBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.showNumberNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxNumericUpDown)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.showNumberNumericUpDown);
            this.groupBox1.Controls.Add(this.maxNumericUpDown);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(6, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(386, 71);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Log Item Numbers";
            // 
            // showNumberNumericUpDown
            // 
            this.showNumberNumericUpDown.Location = new System.Drawing.Point(148, 45);
            this.showNumberNumericUpDown.Maximum = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.showNumberNumericUpDown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.showNumberNumericUpDown.Name = "showNumberNumericUpDown";
            this.showNumberNumericUpDown.Size = new System.Drawing.Size(118, 20);
            this.showNumberNumericUpDown.TabIndex = 3;
            this.showNumberNumericUpDown.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // maxNumericUpDown
            // 
            this.maxNumericUpDown.Location = new System.Drawing.Point(148, 21);
            this.maxNumericUpDown.Maximum = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.maxNumericUpDown.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.maxNumericUpDown.Name = "maxNumericUpDown";
            this.maxNumericUpDown.Size = new System.Drawing.Size(118, 20);
            this.maxNumericUpDown.TabIndex = 2;
            this.maxNumericUpDown.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(13, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Number of Show Log Item:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Number of Max Log Item:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkVirtualSize);
            this.groupBox2.Controls.Add(this.chkShowPrivateSize);
            this.groupBox2.Controls.Add(this.chkShowProjectName);
            this.groupBox2.Controls.Add(this.chkShowTime);
            this.groupBox2.Controls.Add(this.chkShowDate);
            this.groupBox2.Controls.Add(this.chkShowActionType);
            this.groupBox2.Controls.Add(this.chkShowErrorCode);
            this.groupBox2.Controls.Add(this.chkSowUserName);
            this.groupBox2.Controls.Add(this.chkShowDateTime);
            this.groupBox2.Location = new System.Drawing.Point(6, 98);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(386, 90);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Columns Show";
            // 
            // chkShowProjectName
            // 
            this.chkShowProjectName.AutoSize = true;
            this.chkShowProjectName.Location = new System.Drawing.Point(13, 21);
            this.chkShowProjectName.Name = "chkShowProjectName";
            this.chkShowProjectName.Size = new System.Drawing.Size(120, 17);
            this.chkShowProjectName.TabIndex = 9;
            this.chkShowProjectName.Text = "Show Project Name";
            this.chkShowProjectName.UseVisualStyleBackColor = true;
            // 
            // chkShowTime
            // 
            this.chkShowTime.AutoSize = true;
            this.chkShowTime.Location = new System.Drawing.Point(269, 44);
            this.chkShowTime.Name = "chkShowTime";
            this.chkShowTime.Size = new System.Drawing.Size(79, 17);
            this.chkShowTime.TabIndex = 8;
            this.chkShowTime.Text = "Show Time";
            this.chkShowTime.UseVisualStyleBackColor = true;
            // 
            // chkShowDate
            // 
            this.chkShowDate.AutoSize = true;
            this.chkShowDate.Location = new System.Drawing.Point(269, 21);
            this.chkShowDate.Name = "chkShowDate";
            this.chkShowDate.Size = new System.Drawing.Size(79, 17);
            this.chkShowDate.TabIndex = 8;
            this.chkShowDate.Text = "Show Date";
            this.chkShowDate.UseVisualStyleBackColor = true;
            // 
            // chkShowActionType
            // 
            this.chkShowActionType.AutoSize = true;
            this.chkShowActionType.Location = new System.Drawing.Point(154, 44);
            this.chkShowActionType.Name = "chkShowActionType";
            this.chkShowActionType.Size = new System.Drawing.Size(113, 17);
            this.chkShowActionType.TabIndex = 7;
            this.chkShowActionType.Text = "Show Action Type";
            this.chkShowActionType.UseVisualStyleBackColor = true;
            // 
            // chkShowErrorCode
            // 
            this.chkShowErrorCode.AutoSize = true;
            this.chkShowErrorCode.Location = new System.Drawing.Point(13, 67);
            this.chkShowErrorCode.Name = "chkShowErrorCode";
            this.chkShowErrorCode.Size = new System.Drawing.Size(106, 17);
            this.chkShowErrorCode.TabIndex = 6;
            this.chkShowErrorCode.Text = "Show Error Code";
            this.chkShowErrorCode.UseVisualStyleBackColor = true;
            // 
            // chkSowUserName
            // 
            this.chkSowUserName.AutoSize = true;
            this.chkSowUserName.Location = new System.Drawing.Point(154, 21);
            this.chkSowUserName.Name = "chkSowUserName";
            this.chkSowUserName.Size = new System.Drawing.Size(109, 17);
            this.chkSowUserName.TabIndex = 5;
            this.chkSowUserName.Text = "Show User Name";
            this.chkSowUserName.UseVisualStyleBackColor = true;
            // 
            // chkShowDateTime
            // 
            this.chkShowDateTime.AutoSize = true;
            this.chkShowDateTime.Location = new System.Drawing.Point(13, 44);
            this.chkShowDateTime.Name = "chkShowDateTime";
            this.chkShowDateTime.Size = new System.Drawing.Size(126, 17);
            this.chkShowDateTime.TabIndex = 4;
            this.chkShowDateTime.Text = "Show Date and Time";
            this.chkShowDateTime.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(311, 362);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOk
            // 
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(231, 362);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            // 
            // lblSelectedCategory
            // 
            this.lblSelectedCategory.AutoSize = true;
            this.lblSelectedCategory.Location = new System.Drawing.Point(3, 9);
            this.lblSelectedCategory.Name = "lblSelectedCategory";
            this.lblSelectedCategory.Size = new System.Drawing.Size(35, 13);
            this.lblSelectedCategory.TabIndex = 3;
            this.lblSelectedCategory.Text = "label1";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.chkAutoRefresh);
            this.groupBox3.Location = new System.Drawing.Point(6, 310);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(386, 50);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "General";
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Location = new System.Drawing.Point(16, 19);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(88, 17);
            this.chkAutoRefresh.TabIndex = 0;
            this.chkAutoRefresh.Text = "Auto Refresh";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cboGridlineStyle);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Controls.Add(this.cboGridlines);
            this.groupBox4.Controls.Add(this.Gridlines);
            this.groupBox4.Controls.Add(this.chkOffice2003);
            this.groupBox4.Controls.Add(this.chkRecordNavigator);
            this.groupBox4.Controls.Add(this.chkAlternatingRows);
            this.groupBox4.Controls.Add(this.chkGroupByBox);
            this.groupBox4.Controls.Add(this.chkRowHeaders);
            this.groupBox4.Controls.Add(this.chkVisualStyles);
            this.groupBox4.Location = new System.Drawing.Point(6, 189);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(386, 119);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Customize Appearance";
            // 
            // cboGridlineStyle
            // 
            this.cboGridlineStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGridlineStyle.Location = new System.Drawing.Point(154, 93);
            this.cboGridlineStyle.Name = "cboGridlineStyle";
            this.cboGridlineStyle.Size = new System.Drawing.Size(132, 21);
            this.cboGridlineStyle.TabIndex = 49;
            this.cboGridlineStyle.SelectedIndexChanged += new System.EventHandler(this.cboGridlineStyle_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(3, 94);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(240, 20);
            this.label5.TabIndex = 48;
            this.label5.Text = "Gridline Style:";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cboGridlines
            // 
            this.cboGridlines.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGridlines.Location = new System.Drawing.Point(154, 66);
            this.cboGridlines.Name = "cboGridlines";
            this.cboGridlines.Size = new System.Drawing.Size(132, 21);
            this.cboGridlines.TabIndex = 47;
            this.cboGridlines.SelectedIndexChanged += new System.EventHandler(this.cboGridlines_SelectedIndexChanged);
            // 
            // Gridlines
            // 
            this.Gridlines.Location = new System.Drawing.Point(3, 67);
            this.Gridlines.Name = "Gridlines";
            this.Gridlines.Size = new System.Drawing.Size(240, 20);
            this.Gridlines.TabIndex = 46;
            this.Gridlines.Text = "Gridlines:";
            this.Gridlines.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkOffice2003
            // 
            this.chkOffice2003.Location = new System.Drawing.Point(13, 40);
            this.chkOffice2003.Name = "chkOffice2003";
            this.chkOffice2003.Size = new System.Drawing.Size(140, 24);
            this.chkOffice2003.TabIndex = 39;
            this.chkOffice2003.Text = "VisualStyle Office 2003";
            this.chkOffice2003.CheckedChanged += new System.EventHandler(this.chkOffice2003_CheckedChanged);
            // 
            // chkRecordNavigator
            // 
            this.chkRecordNavigator.Location = new System.Drawing.Point(269, 40);
            this.chkRecordNavigator.Name = "chkRecordNavigator";
            this.chkRecordNavigator.Size = new System.Drawing.Size(112, 24);
            this.chkRecordNavigator.TabIndex = 38;
            this.chkRecordNavigator.Text = "Record Navigator";
            this.chkRecordNavigator.CheckedChanged += new System.EventHandler(this.chkRecordNavigator_CheckedChanged);
            // 
            // chkAlternatingRows
            // 
            this.chkAlternatingRows.Location = new System.Drawing.Point(154, 40);
            this.chkAlternatingRows.Name = "chkAlternatingRows";
            this.chkAlternatingRows.Size = new System.Drawing.Size(136, 24);
            this.chkAlternatingRows.TabIndex = 37;
            this.chkAlternatingRows.Text = "Alternating Rows";
            this.chkAlternatingRows.CheckedChanged += new System.EventHandler(this.chkAlternatingRows_CheckedChanged);
            // 
            // chkGroupByBox
            // 
            this.chkGroupByBox.Location = new System.Drawing.Point(154, 19);
            this.chkGroupByBox.Name = "chkGroupByBox";
            this.chkGroupByBox.Size = new System.Drawing.Size(112, 24);
            this.chkGroupByBox.TabIndex = 36;
            this.chkGroupByBox.Text = "Group By Box";
            this.chkGroupByBox.CheckedChanged += new System.EventHandler(this.chkGroupByBox_CheckedChanged);
            // 
            // chkRowHeaders
            // 
            this.chkRowHeaders.Location = new System.Drawing.Point(269, 19);
            this.chkRowHeaders.Name = "chkRowHeaders";
            this.chkRowHeaders.Size = new System.Drawing.Size(104, 24);
            this.chkRowHeaders.TabIndex = 35;
            this.chkRowHeaders.Text = "Row Headers";
            this.chkRowHeaders.CheckedChanged += new System.EventHandler(this.chkRowHeaders_CheckedChanged);
            // 
            // chkVisualStyles
            // 
            this.chkVisualStyles.Location = new System.Drawing.Point(13, 19);
            this.chkVisualStyles.Name = "chkVisualStyles";
            this.chkVisualStyles.Size = new System.Drawing.Size(136, 24);
            this.chkVisualStyles.TabIndex = 34;
            this.chkVisualStyles.Text = "Use XP Visual Styles";
            this.chkVisualStyles.CheckedChanged += new System.EventHandler(this.chkVisualStyles_CheckedChanged);
            // 
            // chkShowPrivateSize
            // 
            this.chkShowPrivateSize.AutoSize = true;
            this.chkShowPrivateSize.Location = new System.Drawing.Point(154, 67);
            this.chkShowPrivateSize.Name = "chkShowPrivateSize";
            this.chkShowPrivateSize.Size = new System.Drawing.Size(112, 17);
            this.chkShowPrivateSize.TabIndex = 10;
            this.chkShowPrivateSize.Text = "Show Private Size";
            this.chkShowPrivateSize.UseVisualStyleBackColor = true;
            // 
            // chkVirtualSize
            // 
            this.chkVirtualSize.AutoSize = true;
            this.chkVirtualSize.Location = new System.Drawing.Point(269, 67);
            this.chkVirtualSize.Name = "chkVirtualSize";
            this.chkVirtualSize.Size = new System.Drawing.Size(108, 17);
            this.chkVirtualSize.TabIndex = 11;
            this.chkVirtualSize.Text = "Show Virtual Size";
            this.chkVirtualSize.UseVisualStyleBackColor = true;
            // 
            // FrmCategoryProperties
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 392);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.lblSelectedCategory);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(415, 430);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(415, 430);
            this.Name = "FrmCategoryProperties";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Category Properties";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.showNumberNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxNumericUpDown)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkShowActionType;
        private System.Windows.Forms.CheckBox chkShowErrorCode;
        private System.Windows.Forms.CheckBox chkSowUserName;
        private System.Windows.Forms.CheckBox chkShowDateTime;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Label lblSelectedCategory;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown showNumberNumericUpDown;
        private System.Windows.Forms.NumericUpDown maxNumericUpDown;
        private System.Windows.Forms.CheckBox chkShowDate;
        private System.Windows.Forms.CheckBox chkShowTime;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.CheckBox chkShowProjectName;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox chkOffice2003;
        private System.Windows.Forms.CheckBox chkRecordNavigator;
        private System.Windows.Forms.CheckBox chkAlternatingRows;
        private System.Windows.Forms.CheckBox chkGroupByBox;
        private System.Windows.Forms.CheckBox chkRowHeaders;
        private System.Windows.Forms.CheckBox chkVisualStyles;
        private System.Windows.Forms.ComboBox cboGridlineStyle;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboGridlines;
        private System.Windows.Forms.Label Gridlines;
        private System.Windows.Forms.CheckBox chkVirtualSize;
        private System.Windows.Forms.CheckBox chkShowPrivateSize;
    }
}