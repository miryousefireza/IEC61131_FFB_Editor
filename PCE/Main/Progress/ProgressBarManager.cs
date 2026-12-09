using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main.Progress
{
    public class ProgressBarManager
    {
        private ToolStripProgressBar _itemProgressBar;
        protected ToolStripProgressBar itemProgressBar
        {
            get
            {
                if (_itemProgressBar == null)
                    _itemProgressBar = MainManager.ProgressBar;
                return _itemProgressBar;
            }
        }


        //TaskTitle , List<SubTasks>
        public Dictionary<string, List<string>> Tasks { get; set; }
        public string CurrentTask { get; set; }
        public string currentSubTask { get; set; }
        private static ProgressBarManager instance;
        public static ProgressBarManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new ProgressBarManager(MainManager.ProgressBar);
                return instance;
            }
        }
        public ProgressBarManager(ToolStripProgressBar itemProgressBar)
        {
            _itemProgressBar = itemProgressBar;
            Tasks = new Dictionary<string, List<string>>();
        }

        internal bool itemProgressBarGetVisibility()
        {
            return itemProgressBar.Visible;
        }

        internal void itemProgressBarSetVisibility(bool input)
        {
            itemProgressBar.Visible = input;
        }

        internal void itemProgressBarAdd(int value)
        {
            itemProgressBar.Value += value;
        }

        internal void itemProgressBarSetValue(int value)
        {
            itemProgressBar.Value = value;
        }

        internal void itemProgressBarSetMax(int value)
        {
            itemProgressBar.Maximum = value;
        }

        internal int itemProgressBarGetMax()
        {
            return itemProgressBar.Maximum;
        }

        internal int itemProgressBarGetValue()
        {
            return itemProgressBar.Value;
        }
        public void AddTask(string taskName)
        {
            AddTask(taskName, 0);
        }
        public void AddTask(string taskName,int SubtaskItemCount)
        {
            try
            {
                if (!Tasks.ContainsKey(taskName))
                {
                    Tasks.Add(taskName, new List<string>(SubtaskItemCount));
                }
                else
                {
                    Tasks[taskName]=new List<string>(SubtaskItemCount);
                }
            }
            catch (System.Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public void SetTaskSubItemCount(string taskName,int SubtaskItemCount)
        {
            try
            {
                if (!Tasks.ContainsKey(taskName))
                {
                    Tasks.Add(taskName, new List<string>(SubtaskItemCount));
                }
                else
                {
                    Tasks[taskName]=new List<string>(SubtaskItemCount);
                }
            }
            catch (System.Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public void ShowMessageBox(string message)
        {
            try
            {
                var vis = itemProgressBar.Visible;
                itemProgressBar.Visible = false;
                DialogManager.ShowInfo(message);
                if (vis)
                    itemProgressBar.Visible = true;
            }
            catch (System.Exception e)
            {
                MainManager.WriteError(e);
            }
        }
    }
}