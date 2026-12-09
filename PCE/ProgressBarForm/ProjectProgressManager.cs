using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.CheckProject
{
    public interface IWorkItem
    {
        bool Start(object state);
        event EventHandler Progress;
    }

    public class ProjectProgressManager
    {
        private FrmProjectProgress _frmSmartDownloadProgress;
        public  FrmProjectProgress FrmSmartDownloadProgress
        {
            get
            {
                if (_frmSmartDownloadProgress == null || _frmSmartDownloadProgress.IsDisposed)
                {
                    _frmSmartDownloadProgress = new FrmProjectProgress();
                }
                return _frmSmartDownloadProgress;
            }
        }

        public void InitFrmProjectProgress()
        {
            _frmSmartDownloadProgress = new FrmProjectProgress();
        }

        public static void HideProgressForm()
        {
            if (Instance.FrmSmartDownloadProgress!=null)
                Instance.FrmSmartDownloadProgress.Hide();
        }
        public static void RestoreProgressForm()
        {
            if (Instance.FrmSmartDownloadProgress!=null)
                Instance.FrmSmartDownloadProgress.Show();
        }
        public static bool IsCheckProgressVisisble
        {
            get { return Instance.FrmSmartDownloadProgress != null && Instance.FrmSmartDownloadProgress.Visible; }
        }

        private ProjectProgressManager()
        {
            var icon = new Icon(Path.Combine(Configs.ResourcesPath, @"Configuration\Picture\Icons\Download.ico"));
            FrmSmartDownloadProgress.Icon = icon;
        }

        private static ProjectProgressManager _instance;
        public static ProjectProgressManager Instance
        {
            get
            {
                if(_instance==null)
                    _instance = new ProjectProgressManager();
                return _instance;
            }
        }

        public int CurrentValue
        {
            get { return FrmSmartDownloadProgress.CurrentValue; }
            set
            {
                FrmSmartDownloadProgress.CurrentValue = value;
            }
        }

        public string CurrentTaskName
        {
            get { return FrmSmartDownloadProgress.CurrentTaskName; }
            set { FrmSmartDownloadProgress.CurrentTaskName = value; }
        }

        public void SetMainProgress(int max)
        {
            FrmSmartDownloadProgress.SetMainProgress(max);
        }

        public void Refresh()
        {
            if (_frmSmartDownloadProgress != null)
                _frmSmartDownloadProgress.Refresh();
        }

        public void Close()
        {
            if (_frmSmartDownloadProgress != null)
            {
                _frmSmartDownloadProgress.Close();
                _frmSmartDownloadProgress = null;
            }
            MainManager.SetPceWindowActive();
        }

        public bool CancelCheck
        {
            get
            {
                if(_frmSmartDownloadProgress != null)
                    return _frmSmartDownloadProgress.CancelCheck;
                return false;
            }

        }

        public void FinishTaskProgress()
        {
            _frmSmartDownloadProgress.FinishTaskProgress();
        }


        public void SetProgressTitle(string title)
        {
            FrmSmartDownloadProgress.Text = title;
            Application.DoEvents();
        }


        public void Show()
        {            
            FrmSmartDownloadProgress.Show();
        }

        public void ShowDialog()
        {
            FrmSmartDownloadProgress.ShowDialog();
        }

        public void GetProgressInstanceAndShowIt(int progressCount)
        {
            _frmSmartDownloadProgress = new FrmProjectProgress();
            var progressFormThread = new Thread(() => ShowProjectProgressManager(progressCount));
            progressFormThread.Start();
        }

        private void ShowProjectProgressManager(int progressCount)
        {
            FrmSmartDownloadProgress.StartPosition = FormStartPosition.CenterParent;       
            _frmSmartDownloadProgress.TopMost = true;
            SetMainProgress(progressCount);
            CurrentValue = 0;
            ShowDialog();            
        }

    }
}
