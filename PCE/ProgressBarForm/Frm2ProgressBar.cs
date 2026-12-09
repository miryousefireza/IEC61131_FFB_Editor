using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.ProgressBarForm
{
    public partial class FrmTwoProgressBar : Form
    {
        public delegate void CancelDelegate();
        public event CancelDelegate canceled;
        public event EventHandler terminateTask;

        public bool OnlyShowMainProgressBar { get; set; }

        public bool CancelEnabled { set { btnCansel.Enabled = value; } }

        public bool Cancel { get; set; }

        private int _mainValue;
        private int _subTaskValue;

        #region Properties

        public string CurrentTaskName
        {
            get { return lblTaskName.Text; }
            set { SetCurrentTaskName(value); }
        }

        public string CurrentSubTaskName
        {
            get { return lblSubTaskName.Text; }
            set { SetCurrentSubTaskName(value); }
        }
      
        public int MainValue
        {
            get { return _mainValue; }
            set { SetMainValue(value); }
        }
       
        public int MainProgressMaxValue
        {
            get { return prgMainTask.Maximum; }
            set { prgMainTask.Maximum = value; }
        }
        
        public int SubTaskValue
        {
            get { return _subTaskValue; }
            set { SetSubTaskValue(value); }
        }

      
        #endregion

        public FrmTwoProgressBar(bool onlyShowMainProgressBar = false)
        {
            InitializeComponent();
            Closing += this.ClosingHandler;
            Cancel = false;
            if(onlyShowMainProgressBar)
            {
                var h = groupBox2.Height;
                groupBox2.Visible = false;
                btnCansel.Location = new Point(btnCansel.Location.X, btnCansel.Location.Y - h);
                FormBorderStyle = FormBorderStyle.Sizable;
                this.MinimumSize = new Size(Width, Height - h);                
                this.Height -= h;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                Application.DoEvents();
            }
        }

        #region Methods

        public void SetMainProgress(int max)
        {
            if (prgMainTask.InvokeRequired)
                prgMainTask.Invoke(new Action(() => SetMainProgress(max)));
            else
            {
                prgMainTask.Value = 0;
                prgMainTask.Minimum = 0;
                prgMainTask.Maximum = max;
                SetCurrentTaskName("");
                _mainValue = 0;             
            }
        }

        public void SetSubProgress(int max)
        {
            if (prgSubTask.InvokeRequired)
                prgSubTask.Invoke(new Action(() => SetSubProgress(max)));
            else
            {
                prgSubTask.Value = 0;
                prgSubTask.Minimum = 0;
                prgSubTask.Maximum = max;
                SetCurrentSubTaskName("");
                _subTaskValue = 0;
            }
        }

        private void btnCansel_Click(object sender, EventArgs e)
        {
            var msg = DialogManager.ShowQuestion("Are you sure you want to Cancel current task?",
                                      "Cancel Confirmation");
            if (msg!=DialogResult.Yes)
                return;
            Cancel = true;
            btnCansel.DialogResult = DialogResult.Cancel;
        }

        private void ClosingHandler(object sender, EventArgs e)
        {
            if (terminateTask != null)
                terminateTask(this, null);
        }

        #endregion

        #region SetByThread

        private void SetCurrentTaskName(string value)
        {
            try
            {
                if (lblTaskName.InvokeRequired)
                    lblTaskName.Invoke(new Action(() => SetCurrentTaskName(value)));
                else
                    lblTaskName.Text = value;
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void SetCurrentSubTaskName(string value)
        {
            try
            {
                if (lblSubTaskName.InvokeRequired)
                    lblSubTaskName.Invoke(new Action(() => SetCurrentSubTaskName(value)));
                else
                    lblSubTaskName.Text = value;
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void SetMainValue(int value)
        {
            try
            {
                if (prgMainTask.InvokeRequired)
                    prgMainTask.Invoke(new Action(() => SetMainValue(value)));
                else
                {

                    if (value > prgMainTask.Maximum)
                        return;
                    SubTaskValue = 0;
                    _mainValue = value;
                    prgMainTask.Value = _mainValue;
                    double p = 0;
                    if (prgMainTask.Maximum != 0)
                        p = ((_mainValue)/(double) prgMainTask.Maximum)*100;
                    lblMainPercent.Text = string.Format("{0:0}" + " %", p);
                }
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void SetSubTaskValue(int value)
        {
            try
            {
                if (prgSubTask.InvokeRequired)
                    prgSubTask.Invoke(new Action(() => SetSubTaskValue(value)));
                else
                {
                    if (value > prgSubTask.Maximum)
                        return;
                    _subTaskValue = value;
                    prgSubTask.Value = _subTaskValue;
                    double p = 0;
                    if (prgSubTask.Maximum != 0)
                        p = ((_subTaskValue)/(double) prgSubTask.Maximum)*100;
                    lblSubPersent.Text = string.Format("{0:0}" + " %", p);
                }
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        public void DoCloseForm()
        {
            try
            {
                if (InvokeRequired)
                    Invoke(new Action(DoCloseForm));
                else
                {
                    var index = 0;
                    while (!IsHandleCreated)
                    {
                        Thread.Sleep(100);
                        if (index++ > 100)
                            break;                 
                    }
                    Close();
                }
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }


        #endregion

    }

   
    
}
