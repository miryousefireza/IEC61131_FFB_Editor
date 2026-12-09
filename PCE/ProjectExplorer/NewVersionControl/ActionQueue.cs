using System;
using System.Collections.Generic;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Save;

namespace DXS.PCE.ProjectExplorer.NewVersionControl
{
    public class ActionQueue
    {
        private List<Action> actions;

        public ActionQueue()
        {
            actions = new List<Action>();
        }

        public void AddAction(Action action)
        {
            actions.Add(action);
        }

        public bool CheckIn()
        {
            bool res = true;
            foreach(Action action in actions)
            {
                try
                {
                    res &= action.DoAction();
                }
                catch (Exception e)
                {
                    MainManager.WriteInfo(e.Message);
                    res = false;
                }
            }
            actions.Clear();
            return res;
        }

        
        public void UpdatePathsInActionQueue(string oldPrefix, string newPrefix)
        {
            foreach(Action action in actions)
            {
                ((SaveAction) action).UpdatePath(oldPrefix, newPrefix);
            }
        }
    }
}
