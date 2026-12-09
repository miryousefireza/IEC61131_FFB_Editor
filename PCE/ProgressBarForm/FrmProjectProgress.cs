using System;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.CheckProject
{
    public partial class FrmProjectProgress : Form
    {
        public bool CancelCheck { get; set; }

        public delegate void CancelDelegate();

        public event CancelDelegate canceled;
        public event EventHandler terminateTask;

        private int _currentValue;
      
        #region Properties

        public string CurrentTaskName
        {
            get { return lblTaskName.Text; }
            set { SetTaskName(value); }
        }      

        public int CurrentValue
        {
            get { return _currentValue; }
            set { SetCurrentValue(value); }
        }     

        #endregion

        public FrmProjectProgress()
        {
            InitializeComponent();
            Closing += this.ClosingHandler;
            CancelCheck = false;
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
                SetTaskName("");
                _currentValue = 0;
            }
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Hide();
            var msg = DialogManager.ShowQuestion("Are you sure you want to cancel current task?",
                                      "Cancel Confirmation");
            this.Show();
            if (msg != DialogResult.Yes)
                return;
            MainManager.WriteInfo("Task Canceled By User....");
            CancelCheck = true;
        }

        private void ClosingHandler(object sender, EventArgs e)
        {
            if (terminateTask != null)
                terminateTask(this, null);
        }

        public void FinishTaskProgress()
        {
            prgMainTask.Value = prgMainTask.Maximum;
        }

        #endregion

        #region SetByThread

        private void SetCurrentValue(int value)
        {
            try
            {
                if (prgMainTask.InvokeRequired)
                    prgMainTask.Invoke(new Action(() => SetCurrentValue(value)));
                else
                {
                    if (value > prgMainTask.Maximum)
                        return;
                    _currentValue = value;
                    prgMainTask.Value = _currentValue;
                    double p = 0;
                    if (prgMainTask.Maximum != 0)
                        p = ((_currentValue)/(double) prgMainTask.Maximum)*100;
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

        private void SetTaskName(string text)
        {
            try
            {
                if (lblTaskName.InvokeRequired)
                    lblTaskName.Invoke(new Action(() => SetTaskName(text)));
                else
                    lblTaskName.Text = text;
            }
            catch (ObjectDisposedException e)
            {
                Console.WriteLine(e);
            }
            catch(Exception exception)
            {
                MainManager.WriteError(exception);
            }

        }

        #endregion

    }

}
