using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Main.Find;

namespace DXS.PCE.Main.Find
{
    partial class FindDialog
    {
        internal static readonly List<string> history = new List<string>();
        internal readonly AutoCompleteMode autoCompleteOption = AutoCompleteMode.Suggest;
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
            FindManager.result = null;
            FindManager.index = -1;
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designe r support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label4 = new System.Windows.Forms.Label();
            this.lookInTxt = new System.Windows.Forms.TextBox();
            this.wholeWordChkBox = new System.Windows.Forms.CheckBox();
            this.matchCaseChkBox = new System.Windows.Forms.CheckBox();
            this.CancelBut = new System.Windows.Forms.Button();
            this.OKBut = new System.Windows.Forms.Button();
            this.findCombo = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.typeNameTxt = new System.Windows.Forms.TextBox();
            this.deviceNameTxt = new System.Windows.Forms.TextBox();
            this.tagInstNameTxt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.varGroupBox = new System.Windows.Forms.GroupBox();
            this.classCombo = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.varName = new System.Windows.Forms.TextBox();
            this.varType = new System.Windows.Forms.TextBox();
            this.fbGroupBox = new System.Windows.Forms.GroupBox();
            this.allGroupBox = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.tagName = new System.Windows.Forms.TextBox();
            this.findNext = new System.Windows.Forms.Button();
            this.findPrevious = new System.Windows.Forms.Button();
            this.varGroupBox.SuspendLayout();
            this.fbGroupBox.SuspendLayout();
            this.allGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Look in:";
            // 
            // lookInTxt
            // 
            this.lookInTxt.Location = new System.Drawing.Point(12, 169);
            this.lookInTxt.Name = "lookInTxt";
            this.lookInTxt.Size = new System.Drawing.Size(268, 20);
            this.lookInTxt.TabIndex = 5;
            // 
            // wholeWordChkBox
            // 
            this.wholeWordChkBox.AutoSize = true;
            this.wholeWordChkBox.Location = new System.Drawing.Point(12, 195);
            this.wholeWordChkBox.Name = "wholeWordChkBox";
            this.wholeWordChkBox.Size = new System.Drawing.Size(113, 17);
            this.wholeWordChkBox.TabIndex = 6;
            this.wholeWordChkBox.Text = "Match whole word";
            this.wholeWordChkBox.UseVisualStyleBackColor = true;
            // 
            // matchCaseChkBox
            // 
            this.matchCaseChkBox.AutoSize = true;
            this.matchCaseChkBox.Location = new System.Drawing.Point(198, 195);
            this.matchCaseChkBox.Name = "matchCaseChkBox";
            this.matchCaseChkBox.Size = new System.Drawing.Size(82, 17);
            this.matchCaseChkBox.TabIndex = 7;
            this.matchCaseChkBox.Text = "Match case";
            this.matchCaseChkBox.UseVisualStyleBackColor = true;
            // 
            // CancelBut
            // 
            this.CancelBut.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelBut.Location = new System.Drawing.Point(221, 231);
            this.CancelBut.Name = "CancelBut";
            this.CancelBut.Size = new System.Drawing.Size(59, 23);
            this.CancelBut.TabIndex = 8;
            this.CancelBut.Text = "Cancel";
            this.CancelBut.UseVisualStyleBackColor = true;
            this.CancelBut.Click += new System.EventHandler(this.CancelBut_Click);
            // 
            // OKBut
            // 
            this.OKBut.Location = new System.Drawing.Point(12, 231);
            this.OKBut.Name = "OKBut";
            this.OKBut.Size = new System.Drawing.Size(59, 23);
            this.OKBut.TabIndex = 9;
            this.OKBut.Text = "Find All";
            this.OKBut.UseVisualStyleBackColor = true;
            this.OKBut.Click += new System.EventHandler(this.OKBut_Click);
            // 
            // findCombo
            // 
            this.findCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.findCombo.FormattingEnabled = true;
            this.findCombo.Location = new System.Drawing.Point(129, 19);
            this.findCombo.Name = "findCombo";
            this.findCombo.Size = new System.Drawing.Size(135, 21);
            this.findCombo.TabIndex = 10;
            this.findCombo.SelectionChangeCommitted += new System.EventHandler(this.findCombo_SelectionChangeCommitted);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(19, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(30, 13);
            this.label5.TabIndex = 5;
            this.label5.Text = "Find:";
            // 
            // typeNameTxt
            // 
            this.typeNameTxt.AllowDrop = true;
            this.typeNameTxt.AutoCompleteMode = autoCompleteOption;
            this.typeNameTxt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.typeNameTxt.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.typeNameTxt.Location = new System.Drawing.Point(117, 43);
            this.typeNameTxt.Name = "typeNameTxt";
            this.typeNameTxt.Size = new System.Drawing.Size(135, 20);
            this.typeNameTxt.TabIndex = 1;
            // 
            // deviceNameTxt
            // 
            this.deviceNameTxt.AllowDrop = true;
            this.deviceNameTxt.AutoCompleteMode = autoCompleteOption;
            this.deviceNameTxt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.deviceNameTxt.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.deviceNameTxt.Location = new System.Drawing.Point(117, 67);
            this.deviceNameTxt.Name = "deviceNameTxt";
            this.deviceNameTxt.Size = new System.Drawing.Size(135, 20);
            this.deviceNameTxt.TabIndex = 2;
            // 
            // tagInstNameTxt
            // 
            this.tagInstNameTxt.AllowDrop = true;
            this.tagInstNameTxt.AutoCompleteMode = autoCompleteOption;
            this.tagInstNameTxt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tagInstNameTxt.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.tagInstNameTxt.Location = new System.Drawing.Point(117, 19);
            this.tagInstNameTxt.Name = "tagInstNameTxt";
            this.tagInstNameTxt.Size = new System.Drawing.Size(135, 20);
            this.tagInstNameTxt.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Tag/Instance Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Of Type:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(8, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Deployed on Device:";
            // 
            // varGroupBox
            // 
            this.varGroupBox.Controls.Add(this.classCombo);
            this.varGroupBox.Controls.Add(this.label6);
            this.varGroupBox.Controls.Add(this.label7);
            this.varGroupBox.Controls.Add(this.label8);
            this.varGroupBox.Controls.Add(this.varName);
            this.varGroupBox.Controls.Add(this.varType);
            this.varGroupBox.Location = new System.Drawing.Point(12, 46);
            this.varGroupBox.Name = "varGroupBox";
            this.varGroupBox.Size = new System.Drawing.Size(268, 99);
            this.varGroupBox.TabIndex = 5;
            this.varGroupBox.TabStop = false;
            this.varGroupBox.Text = "Find what:";
            this.varGroupBox.Visible = false;
            // 
            // classCombo
            // 
            this.classCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.classCombo.FormattingEnabled = true;
            this.classCombo.Items.AddRange(new object[] {
                                                            "All",
                                                            "Input",
                                                            "Output",
                                                            "Local",
                                                            "Extern",
                                                            "InOut",
                                                            "FunctionBock",
                                                            "Function",
                                                            "Temp",
                                                            "Global",
                                                            "ImplicitLocal",
                                                            "InputEvent",
                                                            "OutputEvent",
                                                            "AccessVar"});
            this.classCombo.Location = new System.Drawing.Point(117, 67);
            this.classCombo.Name = "classCombo";
            this.classCombo.Size = new System.Drawing.Size(135, 21);
            this.classCombo.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(8, 68);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(35, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Class:";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(8, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(34, 13);
            this.label7.TabIndex = 4;
            this.label7.Text = "Type:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(8, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(38, 13);
            this.label8.TabIndex = 4;
            this.label8.Text = "Name:";
            // 
            // varName
            // 
            this.varName.AllowDrop = true;
            this.varName.AutoCompleteMode = autoCompleteOption;
            this.varName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.varName.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.varName.Location = new System.Drawing.Point(117, 19);
            this.varName.Name = "varName";
            this.varName.Size = new System.Drawing.Size(135, 20);
            this.varName.TabIndex = 0;
            // 
            // varType
            // 
            this.varType.AllowDrop = true;
            this.varType.AutoCompleteMode = autoCompleteOption;
            this.varType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.varType.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.varType.Location = new System.Drawing.Point(117, 43);
            this.varType.Name = "varType";
            this.varType.Size = new System.Drawing.Size(135, 20);
            this.varType.TabIndex = 1;
            // 
            // fbGroupBox
            // 
            this.fbGroupBox.Controls.Add(this.label3);
            this.fbGroupBox.Controls.Add(this.label2);
            this.fbGroupBox.Controls.Add(this.label1);
            this.fbGroupBox.Controls.Add(this.tagInstNameTxt);
            this.fbGroupBox.Controls.Add(this.deviceNameTxt);
            this.fbGroupBox.Controls.Add(this.typeNameTxt);
            this.fbGroupBox.Location = new System.Drawing.Point(12, 46);
            this.fbGroupBox.Name = "fbGroupBox";
            this.fbGroupBox.Size = new System.Drawing.Size(268, 99);
            this.fbGroupBox.TabIndex = 3;
            this.fbGroupBox.TabStop = false;
            this.fbGroupBox.Text = "Find what:";
            this.fbGroupBox.Visible = false;
            // 
            // allGroupBox
            // 
            this.allGroupBox.Controls.Add(this.label10);
            this.allGroupBox.Controls.Add(this.tagName);
            this.allGroupBox.Location = new System.Drawing.Point(12, 46);
            this.allGroupBox.Name = "allGroupBox";
            this.allGroupBox.Size = new System.Drawing.Size(268, 99);
            this.allGroupBox.TabIndex = 5;
            this.allGroupBox.TabStop = false;
            this.allGroupBox.Text = "Find what:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(38, 13);
            this.label10.TabIndex = 4;
            this.label10.Text = "Name:";
            // 
            // tagName
            // 
            this.tagName.AllowDrop = true;
            this.tagName.AutoCompleteMode = autoCompleteOption;
            this.tagName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.tagName.AutoCompleteCustomSource.AddRange(history.ToArray());
            this.tagName.Location = new System.Drawing.Point(117, 43);
            this.tagName.Name = "tagName";
            this.tagName.Size = new System.Drawing.Size(135, 20);
            this.tagName.TabIndex = 1;
            // 
            // findNext
            // 
            this.findNext.Location = new System.Drawing.Point(148, 231);
            this.findNext.Name = "findNext";
            this.findNext.Size = new System.Drawing.Size(28, 23);
            this.findNext.TabIndex = 11;
            this.findNext.Text = ">>";
            this.findNext.UseVisualStyleBackColor = true;
            this.findNext.Click += new System.EventHandler(this.findNext_Click);
            // 
            // findPrevious
            // 
            this.findPrevious.Location = new System.Drawing.Point(114, 231);
            this.findPrevious.Name = "findPrevious";
            this.findPrevious.Size = new System.Drawing.Size(28, 23);
            this.findPrevious.TabIndex = 12;
            this.findPrevious.Text = "<<";
            this.findPrevious.UseVisualStyleBackColor = true;
            this.findPrevious.Click += new System.EventHandler(this.findPrevious_Click);
            // 
            // TTDFindDialog
            // 
            this.AcceptButton = this.OKBut;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.CancelBut;
            this.ClientSize = new System.Drawing.Size(292, 273);
            this.Controls.Add(this.findPrevious);
            this.Controls.Add(this.findNext);
            this.Controls.Add(this.allGroupBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.findCombo);
            this.Controls.Add(this.OKBut);
            this.Controls.Add(this.CancelBut);
            this.Controls.Add(this.matchCaseChkBox);
            this.Controls.Add(this.wholeWordChkBox);
            this.Controls.Add(this.varGroupBox);
            this.Controls.Add(this.lookInTxt);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.fbGroupBox);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(300, 300);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(300, 300);
            this.Name = "TTDFindDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Find";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.FindDialog_Load);
            this.varGroupBox.ResumeLayout(false);
            this.varGroupBox.PerformLayout();
            this.fbGroupBox.ResumeLayout(false);
            this.fbGroupBox.PerformLayout();
            this.allGroupBox.ResumeLayout(false);
            this.allGroupBox.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        internal System.Windows.Forms.TextBox lookInTxt;
        internal System.Windows.Forms.CheckBox wholeWordChkBox;
        internal System.Windows.Forms.CheckBox matchCaseChkBox;
        private System.Windows.Forms.Button CancelBut;
        private System.Windows.Forms.Button OKBut;
        internal System.Windows.Forms.ComboBox findCombo;
        private System.Windows.Forms.Label label5;
        internal System.Windows.Forms.TextBox typeNameTxt;
        internal System.Windows.Forms.TextBox deviceNameTxt;
        internal System.Windows.Forms.TextBox tagInstNameTxt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox varGroupBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        internal System.Windows.Forms.TextBox varName;
        internal System.Windows.Forms.TextBox varType;
        private System.Windows.Forms.GroupBox fbGroupBox;
        internal System.Windows.Forms.ComboBox classCombo;
        private GroupBox allGroupBox;
        private Label label10;
        protected internal TextBox tagName;
        private Button findNext;
        private Button findPrevious;
    }
}