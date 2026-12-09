using System;
using System.Collections.Generic;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo.Tree;

namespace DXS.PCE.UndoRedo
{
    public class CompositeUndoRedoAction : IUndoRedoAction
    {
        protected List<IUndoRedoAction> actions;

        public CompositeUndoRedoAction()
        {
            actions = new List<IUndoRedoAction>();
        }

        public List<IUndoRedoAction> Actions
        {
            get { return actions; }
        }

        public bool ContainsIsDependentAction
        {
            get
            {
                var isDependent = false;
                foreach (IUndoRedoAction action in actions)
                {
                    if (action is DependentUndoRedoAction)
                        return true;
                    if (action is CompositeUndoRedoAction)
                        isDependent |= (action as CompositeUndoRedoAction).ContainsIsDependentAction;                  
                    else if (action is SingleUndoRedoAction)
                        isDependent |= (action as SingleUndoRedoAction).IsDependent;
                }
                return isDependent;
            }
        }

        public List<TreeNodeRenameAction> RenameActions
        {
            get
            {
                var res = new List<TreeNodeRenameAction>();
                foreach (IUndoRedoAction action in actions)
                {
                    if (action is TreeNodeRenameAction)
                        res.Add(action as TreeNodeRenameAction);
                    if (action is CompositeUndoRedoAction)
                        res.AddRange((action as CompositeUndoRedoAction).RenameActions);
                }
                return res;
            }
        }

        public bool IsDependent
        {
            get
            {
                var isDependent = false;
                foreach (IUndoRedoAction action in actions)
                {
                    //if (action is DependentUndoRedoAction)
                    //    return true;
                    if (action is CompositeUndoRedoAction)
                        isDependent |= (action as CompositeUndoRedoAction).IsDependent;
                    else if (action is SingleUndoRedoAction)
                        isDependent |= (action as SingleUndoRedoAction).IsDependent;
                }
                return isDependent;
            }            

        }

        public bool CanUndoRedoAction
        {
            get
            {
                bool checkCanUndo = true;
                try
                {

                    if (!ContainsIsDependentAction)
                        return true;
                    for (int j = actions.Count - 1; j >= 0; j--)
                    {
                        if (actions[j] is CompositeUndoRedoAction)
                        {
                            checkCanUndo &= ((CompositeUndoRedoAction)actions[j]).CanUndoRedoAction;
                        }
                        else if (actions[j] is DependentUndoRedoAction)
                        {
                            var depAction = actions[j] as DependentUndoRedoAction;
                            if (depAction != null && !depAction.CanUndoRedoAction)
                            {
                                return false;
                            }
                        }
                        else if (actions[j] is SingleUndoRedoAction)
                        {
                            if (!(actions[j] as SingleUndoRedoAction).CanUndoRedoAction)
                                return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError("CheckCanUndo:", e);
                }
                return checkCanUndo;
            }

        }

        public bool CanDiscardChanges
        {
            get
            {
                bool canDiscard = true;
                try
                {                 
                    for (int j = actions.Count - 1; j >= 0; j--)
                    {
                        if (actions[j] is CompositeUndoRedoAction)
                        {
                            canDiscard &= ((CompositeUndoRedoAction)actions[j]).CanDiscardChanges;
                        }
                        else if (actions[j] is DependentUndoRedoAction)
                        {
                            var depAction = actions[j] as DependentUndoRedoAction;
                            if (depAction != null && !depAction.CanDiscardChanges)
                            {
                                return false;
                            }
                        }
                        else if (actions[j] is SingleUndoRedoAction)
                        {
                            var singleAction = actions[j] as SingleUndoRedoAction;
                            if (singleAction != null &&  !singleAction.CanDiscardChanges)
                                return false;
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError("CheckCanUndo:", e);
                }
                return canDiscard;
            }
        }

        #region IUndoRedoAction Members

        public virtual string Description
        {
            get { return "composite"; }
        }

        public bool IsSingleAction
        {
            get { return actions.Count == 1; }
        }

        public void SetOwnerToNull()
        {
            foreach (var action in actions)
            {
                action.SetOwnerToNull();
            }
        }

        public virtual void Undo()
        {          
            for (int j = actions.Count - 1; j >= 0; j--)
            {
                actions[j].Undo();
            }
        }

        public virtual void Redo()
        {
            for (int j = 0; j < actions.Count; j++)
            {
                actions[j].Redo();
            }
        }
      
        public void finalize()
        {
            foreach (IUndoRedoAction action in actions)
            {
                action.finalize();
            }
        }

        #endregion

        public int GetSubActionsCount()
        {
            if (actions == null)
                return 0;
            return actions.Count;
        }

        public void AddAction(IUndoRedoAction action)
        {
            if (action != null)
            {
                actions.Add(action);
            }
        }

        public bool ContainsActionOfType(ActionType type)
        {
            for (int i = 0; i < actions.Count; i++)
                if (actions[i].ContainsActionOfType(type))
                    return true;

            return false;
        }
    }
}