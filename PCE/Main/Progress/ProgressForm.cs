using System;
using System.Collections;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.Progress
{
    public partial class ProgressForm : Form
    {
        public event EventHandler terminateTask;
        private bool isEstimatingTime = true;

        public bool IsEstimatingTime
        {
            get { return isEstimatingTime; }
            set
            {
                if(!value && isEstimatingTime)
                {
                    StartNewSubtask("Just for saving the last subtask value(this text will not be used anywhere)");
                    SubTaskValue = 0;
                    TaskValue = 0;
                    subTaskTimes.RemoveAt(0);
                    ProgressBarManager.Instance.itemProgressBarAdd(0);
                }
                if (value)
                {
                    subTaskTimes.Clear();
                    TaskMax = 0;
                    SubTaskValue = 0;
                    TaskValue = 0;
                    ProgressBarManager.Instance.itemProgressBarAdd(0);
                }
                isEstimatingTime = value;
            }
        }
        public string MessageText
        {
            set
            {
                if(!IsDisposed)
                    messageText.Text = value;
            }
        }

        public Object TaskTextLock = new object();
        public string TaskText
        {
            set
            {
                lock (TaskTextLock)
                {
                    taskText.Text = value;
                }
            }
        }
        public Object SubTaskTextLock=new object();
        public string SubTaskText
        {
            set
            {
                lock (SubTaskTextLock)
                {
                    subTaskText.Text = value;
                }
            }
        }
        public int TaskValue
        {
            set
            {
                taskProgress.Value = value;
            }
            get { return taskProgress.Value; }
        }
        public int SubTaskValue
        {
            set
            {
                subTaskProgress.Value = value;
            }
            get { return subTaskProgress.Value; }
        }
        public int TaskMax
        {
            set
            {
                taskProgress.Maximum = value;
            }
            get { return taskProgress.Maximum; }
        }
        public int SubTaskMax
        {
            set
            {
                subTaskProgress.Maximum = value;
            }
        }
        public ProgressForm()
        {
            InitializeComponent();
            Closing += this.ClosingHandler;
        }

        private void ClosingHandler(object sender, EventArgs e)
        {
            if (terminateTask != null)
                terminateTask(this,null);
        }
        ArrayList subTaskTimes = new ArrayList();
        private int currentSubTaskTime;
        public void StartNewSubtask(string subtaskText)
        {
            if(isEstimatingTime)
            {
                SubTaskText = "Estimating the time";
                MainManager.Instance.labelStatusSetText("Estimating the time");
                subTaskTimes.Add(currentSubTaskTime);
                currentSubTaskTime = 0;
            }
            else
            {
                SubTaskText = subtaskText;
                try
                {
                    if (subTaskTimes.Count == 0)
                        return;
                    SubTaskMax = (int) subTaskTimes[0];
                    subTaskTimes.RemoveAt(0);
                }
                catch (Exception e)
                {
                    MainManager.WriteError("ProgressForm:",e);
                }
                SubTaskValue = 0;
            }
        }

        public void OperationStarted(string operationText)
        {
            if(isEstimatingTime)
            {
            }
            else
            {
                SubTaskText = operationText;
                ProgressBarManager.Instance.itemProgressBarSetValue((int)(TaskValue * 100.0 / TaskMax));
                MainManager.Instance.labelStatusSetText(operationText);
                Application.DoEvents();
            }
        }

        public delegate void cancelDelegate();

        public event cancelDelegate canceled;

        public void OperationCompleted(string operationText,int timeInMs)
        {
            if(isEstimatingTime)
            {
                currentSubTaskTime += timeInMs;
                TaskMax += timeInMs;
            }
            else
            {
                TaskValue += timeInMs;
                SubTaskValue += timeInMs;
                ProgressBarManager.Instance.itemProgressBarSetValue((int)(TaskValue * 100.0 / TaskMax));
                MainManager.Instance.labelStatusSetText(operationText);
                Application.DoEvents();
            }
        }

        #region Smooth Progressbar

        private Thread thread;
        private string operationText;
        private int timeInMs;
        private bool waitForDownload;

        public void OperationCompleting(string operationText, int timeInMs)
        {
            if(isEstimatingTime)
            {
                OperationCompleted(operationText,timeInMs);
                return;
            }
            this.timeInMs = timeInMs;
            this.operationText = operationText;
            if (thread != null)
            {
                waitForDownload = false;
                thread.Join();
            }
            waitForDownload = true;
            thread = new Thread(Completing);
            thread.Start();
        }

        private void Completing()
        {

            if (isEstimatingTime)
            {
                currentSubTaskTime += timeInMs;
                TaskMax += timeInMs;
            }
            else
            {
                for (int i = 0; i < timeInMs; i++)
                {
                    if(!waitForDownload)
                    {
                        TaskValue += timeInMs - i;
                        SubTaskValue += timeInMs - i;
                        break;
                    }
                    Thread.Sleep(1);
                    if (TaskMax / 80 < (TaskMax - TaskValue))
                        TaskValue += 1;
                    SubTaskValue += 1;
                    ProgressBarManager.Instance.itemProgressBarSetValue((int) (TaskValue*100.0/TaskMax));
                    MainManager.Instance.labelStatusSetText(operationText);
                    Application.DoEvents();
                }
            }
        }

        #endregion

        public void EstimationPercent(int percent)
        {
            if(!isEstimatingTime)
                return;
            SubTaskMax = 100;
            SubTaskValue = percent;
            Application.DoEvents();
        }

        private void CancelClickEventHandler(object sender, EventArgs e)
        {
            if (canceled!=null)
                canceled();
        }
    }
}