using System;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.ProgressBarForm
{
    public class TwoProgressBarManager
    {
        private static object _lockProgress = new object();

        private FrmTwoProgressBar _frmProgressBar;
        public FrmTwoProgressBar FrmProgressBar
        {
            get
            {
                if (_frmProgressBar == null || _frmProgressBar.IsDisposed)
                {
                    _frmProgressBar = new FrmTwoProgressBar();
                }
                return _frmProgressBar;
            }
        }

        public TwoProgressBarManager()
        {

        }

        public int MainValue
        {
            get
            {
                if (_frmProgressBar != null && !_frmProgressBar.IsDisposed)
                    return _frmProgressBar.MainValue;
                return 0;
            }
            set
            {
                if (_frmProgressBar != null && !_frmProgressBar.IsDisposed)
                    _frmProgressBar.MainValue = value;
            }
        }
        public int MainProgressBarMaxValue
        {
            get
            {
                try
                {
                    if (_frmProgressBar != null)
                        return _frmProgressBar.MainProgressMaxValue;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return 0;
            }
            set
            {
                try
                {
                    if (_frmProgressBar != null)
                        _frmProgressBar.MainProgressMaxValue = value;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }
        public bool Cancel
        {
            get
            {
                if (FrmProgressBar != null)
                    return FrmProgressBar.Cancel;
                return false;
            }
        }

        public int SubTaskValue
        {
            get
            {
                if (_frmProgressBar != null)
                    return _frmProgressBar.SubTaskValue;
                return 0;
            }
            set
            {
                if (_frmProgressBar != null)
                    _frmProgressBar.SubTaskValue = value;
            }
        }

        public string SubTaskName
        {
            get
            {
                if (_frmProgressBar != null)
                    return _frmProgressBar.CurrentSubTaskName;
                return "";
            }
            set
            {
                if (_frmProgressBar != null)
                    _frmProgressBar.CurrentSubTaskName = value;
            }
        }

        public string MainTaskName
        {
            get
            {
                try
                {
                    if (_frmProgressBar != null)
                        return _frmProgressBar.CurrentTaskName;
                    return "";
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                return "";
            }
            set
            {
                try
                {
                    if (_frmProgressBar != null)
                        _frmProgressBar.CurrentTaskName = value;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }

        public void SetMainProgress(int max)
        {
            if (_frmProgressBar != null)
                _frmProgressBar.SetMainProgress(max);
        }
        public void SetSubProgress(int max)
        {
            if (_frmProgressBar != null)
                _frmProgressBar.SetSubProgress(max);
        }

        public void Refresh()
        {
            if (_frmProgressBar != null)
                _frmProgressBar.Refresh();
        }

        public void Close()
        {
            lock (_lockProgress)
            {
                if (_frmProgressBar != null)
                {
                    _frmProgressBar.DoCloseForm();
                    _frmProgressBar = null;
                }

                Main.Migrate.MainManager.SetPceWindowActive();
                
            }
        }

        static bool topLevelState;
        static bool frmDownloadVisibility;

        internal void HideProgressForm()
        {
            if (_frmProgressBar != null)
            {
                if (_frmProgressBar.InvokeRequired)
                    _frmProgressBar.Invoke(new Action(HideProgressForm));
                else
                {
                    topLevelState = _frmProgressBar.TopLevel;
                    frmDownloadVisibility = _frmProgressBar.Visible;
                    _frmProgressBar.TopLevel = false;
                    _frmProgressBar.Hide();
                }
            }
        }

        internal void RestoreProgressForm()
        {
            if (_frmProgressBar != null)
            {
                if (_frmProgressBar.InvokeRequired)
                    _frmProgressBar.Invoke(new Action(RestoreProgressForm));
                else
                {
                    _frmProgressBar.TopLevel = topLevelState;
                    _frmProgressBar.Visible = frmDownloadVisibility;
                }
            }
        }


        public DialogResult ShowMessageBox(string message, string caption, MessageBoxButtons messageBoxButtons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            HideProgressForm();
            var res = DialogManager.Show(message, caption, messageBoxButtons, icon);
            RestoreProgressForm();
            return res;
        }

        public void Show()
        {
            FrmProgressBar.Show();
        }

        public void ShowDialog()
        {
            //if (FrmProgressBar.IsDisposed)
            //{
            //    _frmProgressBar = new FrmTwoProgressBar();
            //}
            FrmProgressBar.ShowDialog();
        }

        public void GetProgressInstanceAndShowIt(string formText = "Project Progress", bool cancelEnabled = true, bool onlyShowMainProgressBar = false)
        {
            //Main.Migrate.MainManager.WriteInfo("GetProgressInstanceAndShowIt");
            lock (_lockProgress)
            {
                _frmProgressBar = new FrmTwoProgressBar(onlyShowMainProgressBar);
                _frmProgressBar.Text = formText;
                _frmProgressBar.CancelEnabled = cancelEnabled;
                var progressFormThread = new Thread(() => ShowProjectProgressManager());
                progressFormThread.Start();
            }
        }

        private void ShowProjectProgressManager()
        {
            _frmProgressBar.StartPosition = FormStartPosition.CenterParent;
            _frmProgressBar.TopMost = true;
            ShowDialog();
        }
    }
}
