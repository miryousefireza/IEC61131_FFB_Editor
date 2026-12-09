using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.SFC;
using DXS.PCE.VariableManagement;
using DXS.PCE.Components;

namespace DXS.FBBindIO
{
    public class TdlgFBBindIO : Form
    {
        public BlockDepository BlockDepository
        {
            get
            {
                if (variableManager == null)
                    return null;
                return BlockDepository;
                ;
            }
        }

        private Graphics localGraphics = null;

        public Graphics graphics
        {
            get
            {
                if (localGraphics == null)
                    localGraphics = this.CreateGraphics();
                return localGraphics;
            }
            set { localGraphics = value; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            graphics = e.Graphics;
        }

        public FBInvocationStatus FBInvocationStatus
        {
            get { return FFBInvocationStatus; }
            set { FFBInvocationStatus = value; }
        }

        private FBInvocationStatus FFBInvocationStatus = null;
        public ArrayList InputComboList = null;
        public ArrayList OutputComboList = null;
        public string FFBName = null;
        public Label lActionBlockName;
        public Button bCancel;
        public Button bOk;
        public Panel ScrollBox1;
        public TFBVisualizer fbVisualizer1;

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        private VariableManager variableManager;
        private EventHandler LeaveEvent;
        private System.Windows.Forms.Label label1;
        private EventHandler ChangeEvent;
        //private bool LeaveEventEnable = false;
        public void cbInputOutput_Leave(object sender, System.EventArgs e)
        {
            RefreshBtnOkEnable();
        }

        public void cbInputOutput_Change(object sender, System.EventArgs e)
        {
            RefreshBtnOkEnable();
        }


        public void ConfigFBBindIO(VariableManager pVariableManager, ref FBInvocationStatus pFBInvocationStatus,
                                   string FBType)
        {
            VariableManager = pVariableManager;
            fbVisualizer1.VariableManager = pVariableManager;
            FBInvocationStatus = new FBInvocationStatus();
            FBInvocationStatus.Import(pFBInvocationStatus);
            lActionBlockName.Text = FBInvocationStatus.FBName;

            ComboBox tmpCombo = null;
            PouBase FB = null;
            int i = 0;
            int MarginWidth = 0;
            int ComboWidth = 0;
            //fbVisualizer1.graphics = this.graphics;
            fbVisualizer1.FunctionBlockDepository = BlockDepository.FunctionBlockDepository;
            fbVisualizer1.FBName = FBType;
            fbVisualizer1.BackColor = this.BackColor;
            FB = BlockDepository.FunctionBlockDepository[FBType];
            ComboWidth = (int) (TextWidth("B")*15);
            MarginWidth = (int) (TextWidth("B")*2);
            if (fbVisualizer1.Height <= 400)
            {
                ScrollBox1.Height = fbVisualizer1.Height;
                ScrollBox1.Width = (MarginWidth + ComboWidth)*2 + fbVisualizer1.Width;
            }
            else
            {
                ScrollBox1.Height = 400;
                ScrollBox1.Width = (MarginWidth + ComboWidth)*2 + fbVisualizer1.Width;
            }
            //            this.ClientSize.Height = lActionBlockName.Height + ScrollBox1.Height + bOk.Height + MarginWidth * 4;
            //            this.ClientSize.Width = ScrollBox1.Width;
            this.ClientSize = new Size(ScrollBox1.Width,
                                       lActionBlockName.Height + ScrollBox1.Height + bOk.Height + MarginWidth*4);
            //ke            this.Top = Math.Max(2, this.Top - (this.ClientSize.Height - 150) / 2);
            InputComboList = new ArrayList();
            OutputComboList = new ArrayList();
            LeaveEvent = new EventHandler(cbInputOutput_Leave);
            ChangeEvent = new EventHandler(cbInputOutput_Change);
            for (i = 0; i <= FB.InputCount - 1; i ++)
            {
                tmpCombo = new ComboBox();
                tmpCombo.Parent = ScrollBox1;
                tmpCombo.Width = ComboWidth;
                tmpCombo.Left = MarginWidth;
                tmpCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                tmpCombo.Items.AddRange(
                    VariableManager.GetVariables(Constants.vcReadable, FB.getInputPinType(i)).ToArray());
                tmpCombo.SelectedIndex = tmpCombo.Items.IndexOf(FBInvocationStatus.getInputVariableName(i));
                if (i == FB.EnableInputIndex)
                {
                    tmpCombo.Top = fbVisualizer1.getPinPosition(0) - tmpCombo.Height/2 + 1;
                }
                else
                {
                    if ((FB.EnableInputIndex == -1) || (i < FB.EnableInputIndex))
                    {
                        tmpCombo.Top = fbVisualizer1.getPinPosition(i + 1) - tmpCombo.Height/2 + 1;
                    }
                    else
                    {
                        tmpCombo.Top = fbVisualizer1.getPinPosition(i) - tmpCombo.Height/2 + 1;
                    }
                }
                tmpCombo.SelectedIndexChanged += ChangeEvent;
                InputComboList.Add(tmpCombo);
            }
            if (FB.EnableInputIndex == -1)
            {
                tmpCombo = new ComboBox();
                tmpCombo.Parent = ScrollBox1;
                tmpCombo.Width = ComboWidth;
                tmpCombo.Left = MarginWidth;
                tmpCombo.Top = fbVisualizer1.getPinPosition(0) - tmpCombo.Height/2 + 1;
                tmpCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                tmpCombo.Items.AddRange(variableManager.GetVariables(Constants.vcReadable, "BOOL").ToArray());
                tmpCombo.SelectedIndex = tmpCombo.Items.IndexOf(FBInvocationStatus.getInputVariableName(FB.InputCount));
                tmpCombo.SelectedIndexChanged += ChangeEvent;
                InputComboList.Add(tmpCombo);
            }
            fbVisualizer1.Left = tmpCombo.Left + tmpCombo.Width;
            fbVisualizer1.Top = 0;
            for (i = 0; i <= FB.OutputCount - 1; i ++)
            {
                tmpCombo = new ComboBox();
                tmpCombo.Parent = ScrollBox1;
                tmpCombo.Width = ComboWidth;
                tmpCombo.Left = fbVisualizer1.Left + fbVisualizer1.Width;
                tmpCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                tmpCombo.Items.AddRange(
                    VariableManager.GetVariables(Constants.vcWritable, FB.getOutputPinType(i)).ToArray());
                tmpCombo.SelectedIndex = tmpCombo.Items.IndexOf(FBInvocationStatus.getOutputVariableName(i));
                tmpCombo.SelectedIndexChanged += ChangeEvent;
                if (i == FB.EnableOutputIndex)
                {
                    tmpCombo.Top = fbVisualizer1.getPinPosition(0) - tmpCombo.Height/2 + 1;
                }
                else
                {
                    if ((FB.EnableOutputIndex == -1) || (i < FB.EnableOutputIndex))
                    {
                        tmpCombo.Top = fbVisualizer1.getPinPosition(i + 1) - tmpCombo.Height/2 + 1;
                    }
                    else
                    {
                        tmpCombo.Top = fbVisualizer1.getPinPosition(i) - tmpCombo.Height/2 + 1;
                    }
                }
                OutputComboList.Add(tmpCombo);
            }
            if (FB.EnableOutputIndex == -1)
            {
                tmpCombo = new ComboBox();
                tmpCombo.Parent = ScrollBox1;
                tmpCombo.Width = ComboWidth;
                tmpCombo.Left = fbVisualizer1.Left + fbVisualizer1.Width;
                tmpCombo.Top = fbVisualizer1.getPinPosition(0) - tmpCombo.Height/2 + 1;
                tmpCombo.DropDownStyle = ComboBoxStyle.DropDownList;
                tmpCombo.Items.AddRange(VariableManager.GetVariables(Constants.vcWritable, "BOOL").ToArray());
                tmpCombo.SelectedIndex =
                    tmpCombo.Items.IndexOf(FBInvocationStatus.getOutputVariableName(FB.OutputCount));
                tmpCombo.SelectedIndexChanged += ChangeEvent;
                OutputComboList.Add(tmpCombo);
            }
            lActionBlockName.Top = MarginWidth;
            lActionBlockName.Left = 0;
            lActionBlockName.Width = this.ClientSize.Width;
            ScrollBox1.Left = 0;
            ScrollBox1.Top = lActionBlockName.Height + MarginWidth*2;
            ScrollBox1.Visible = true;
            bCancel.Top = lActionBlockName.Height + ScrollBox1.Height + MarginWidth*3;
            bCancel.Left = this.ClientSize.Width - bCancel.Width - MarginWidth;
            bCancel.Visible = true;
            bOk.Top = bCancel.Top;
            bOk.Left = bCancel.Left - bOk.Width - MarginWidth;
            bOk.Visible = true;
            //			fbVisualizer1.currentFont = new Font();
            fbVisualizer1.Refresh();
            fbVisualizer1.Show();
//when Ok


//ke			FBInvocationStatus.InputVariableNames.Clear();
//ke			FBInvocationStatus.OutputVariableNames.Clear();
            fbVisualizer1.ComputeSize();
            RefreshBtnOkEnable();
            if (this.ShowDialog() == DialogResult.OK)
            {
                pFBInvocationStatus.Import(FBInvocationStatus);
            }
        }

        public TdlgFBBindIO(VariableManager manager)
        {
            this.VariableManager = manager;
//			graphics = this.CreateGraphics();
            InitializeComponent();
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lActionBlockName = new System.Windows.Forms.Label();
            this.bCancel = new System.Windows.Forms.Button();
            this.bOk = new System.Windows.Forms.Button();
            this.ScrollBox1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.fbVisualizer1 = new TFBVisualizer(VariableManager);
            this.ScrollBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lActionBlockName
            // 
            this.lActionBlockName.Font =
                new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lActionBlockName.Location = new System.Drawing.Point(176, 8);
            this.lActionBlockName.Name = "lActionBlockName";
            this.lActionBlockName.Size = new System.Drawing.Size(120, 16);
            this.lActionBlockName.TabIndex = 4;
            this.lActionBlockName.Text = "lActionBlockName";
            this.lActionBlockName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // bCancel
            // 
            this.bCancel.BackColor = System.Drawing.SystemColors.Control;
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(352, 152);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(75, 25);
            this.bCancel.TabIndex = 3;
            this.bCancel.Text = "Cancel";
            this.bCancel.Visible = false;
            // 
            // bOk
            // 
            this.bOk.BackColor = System.Drawing.SystemColors.Control;
            this.bOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bOk.Location = new System.Drawing.Point(272, 152);
            this.bOk.Name = "bOk";
            this.bOk.Size = new System.Drawing.Size(75, 25);
            this.bOk.TabIndex = 5;
            this.bOk.Text = "OK";
            this.bOk.Visible = false;
            this.bOk.Click += new System.EventHandler(this.bOk_Click);
            // 
            // ScrollBox1
            // 
            this.ScrollBox1.Controls.Add(this.label1);
            this.ScrollBox1.Controls.Add(this.fbVisualizer1);
            this.ScrollBox1.Location = new System.Drawing.Point(32, 64);
            this.ScrollBox1.Name = "ScrollBox1";
            this.ScrollBox1.Size = new System.Drawing.Size(392, 64);
            this.ScrollBox1.TabIndex = 6;
            this.ScrollBox1.Visible = true;
            // 
            // FBVisualizer1
            // 
            this.fbVisualizer1.Location = new System.Drawing.Point(144, 8);
            this.fbVisualizer1.Name = "label1";
            this.fbVisualizer1.TabIndex = 0;
            this.fbVisualizer1.Text = "label1";
            this.fbVisualizer1.Visible = true;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(144, 8);
            this.label1.Name = "label1";
            this.label1.TabIndex = 0;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // TdlgFBBindIO
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(442, 184);
            this.Controls.Add(this.lActionBlockName);
            this.Controls.Add(this.bCancel);
            this.Controls.Add(this.bOk);
            this.Controls.Add(this.ScrollBox1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Location = new System.Drawing.Point(381, 269);
            this.Name = "TdlgFBBindIO";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Bind FB Variables";
            this.Activated += new System.EventHandler(this.FormActivate);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.TdlgFBBindIO_Paint);
            this.ScrollBox1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        public void FormActivate(Object Sender, EventArgs _e1)
        {
            /*	POU FB = null;
			int i = 0;
			int MarginWidth = 0;
			int ComboWidth = 0;
			fbVisualizer1.graphics = this.graphics;
			fbVisualizer1.FunctionBlockDepository = BlockDepository.FunctionBlockDepository;
			fbVisualizer1.FBName = "test1";
			FB = BlockDepository.FunctionBlockDepository.getFB(BlockDepository.FunctionBlockDepository.IndexOf(FBName));
			fbVisualizer1.Left = 100;
			fbVisualizer1.Top = 0;
			//			fbVisualizer1.currentFont = new Font();
			fbVisualizer1.Show();*/
        }

        public void bOkClick(Object Sender, EventArgs _e1)
        {
        }

        public void SetFBName(string Value)
        {
            FFBName = Value;
        }

        public SizeF TextSize(string str)
        {
            try
            {
                return graphics.MeasureString(str, this.Font);
            }
            catch
            {
                localGraphics = null;
                return graphics.MeasureString(str, this.Font);
            }
        }

        public float TextWidth(string str)
        {
            return TextSize(str).Width;
        }

        public float TextHeight(string str)
        {
            return TextSize(str).Height;
        }

        private void TdlgFBBindIO_Paint(object sender, PaintEventArgs e)
        {
            fbVisualizer1.Draw();
        }

        private void RefreshBtnOkEnable()
        {
            bool enable = true;
            for (int i = 0; i <= InputComboList.Count - 1; i ++)
            {
                ComboBox combo = (ComboBox) (InputComboList[i]);
                if (combo.Items.Count == 0 || combo.SelectedIndex < 0)
                {
                    enable = false;
                    combo.Leave -= LeaveEvent;
                    combo.Leave += LeaveEvent;
                }
            }
            for (int i = 0; i <= OutputComboList.Count - 1; i ++)
            {
                ComboBox combo = (ComboBox) (OutputComboList[i]);
                if (combo.Items.Count == 0 || combo.SelectedIndex < 0)
                {
                    enable = false;
                    combo.Leave -= LeaveEvent;
                    combo.Leave += LeaveEvent;
                }
            }
            bOk.Enabled = enable;
        }

        private void bOk_Click(object sender, EventArgs e)
        {
/*			for (i = 0; i <= InputComboList.Count - 1; i ++ )
			{
				string str = ((ComboBox)(InputComboList[i])).Text;
				FBInvocationStatus.InputVariableNames.Add(str);
			}
			for (i = 0; i <= OutputComboList.Count - 1; i ++ )
			{
				string str = ((ComboBox)(OutputComboList[i])).Text;
				FBInvocationStatus.OutputVariableNames.Add(str);
			}
*/
            FBInvocationStatus.InputVariableNames.Clear();
            FBInvocationStatus.OutputVariableNames.Clear();
            for (int i = 0; i <= InputComboList.Count - 1; i++)
            {
                ComboBox combo = (ComboBox) InputComboList[i];
                FBInvocationStatus.InputVariableNames.Add(combo.SelectedItem.ToString());
            }
            for (int i = 0; i <= OutputComboList.Count - 1; i++)
            {
                ComboBox combo = (ComboBox) OutputComboList[i];
                FBInvocationStatus.OutputVariableNames.Add(combo.SelectedItem.ToString());
            }
            this.DialogResult = DialogResult.OK;
        }
    } // end TdlgFBBindIO
}