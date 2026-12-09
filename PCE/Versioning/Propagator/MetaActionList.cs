using System.Collections;
using System.Collections.Generic;
using DXS.PCE.Versioning.Propagator.Actions;

namespace DXS.PCE.Versioning.Propagator
{
    public class MetaActionList
    {
        protected List<CommandManagerAction> actions;
        protected Hashtable savedActions;

        public MetaActionList()
        {
            actions = new List<CommandManagerAction>();
            savedActions = new Hashtable();
        }

        public void Add(CommandManagerAction action)
        {
            actions.Add(action);
        }

        public void Remove(CommandManagerAction action)
        {
            actions.Remove(action);
        }

        public void MarkAsSaved()
        {
            if(actions == null || actions.Count == 0)
                return;

            foreach (CommandManagerAction action in actions)
                if (action is DestinationAction && !action.IsSaved)
                    action.IsSaved = true;
            savedActions.Clear();
            foreach (CommandManagerAction action in actions)
            {
                savedActions.Add(action, null);
            }
        }

        public SourceAction GetLastSrcAction()
        {
            for (int i = actions.Count - 1; i >= 0; i--)
            {
                if (actions[i] is SourceAction)
                    return (SourceAction) actions[i];
            }
            return null;
        }

        public bool CheckIsSaved()
        {
            if (actions.Count != savedActions.Count)
                return false;
            foreach (CommandManagerAction action in actions)
                if (!savedActions.ContainsKey(action))
                    return false;
            return true;
        }
    }
}