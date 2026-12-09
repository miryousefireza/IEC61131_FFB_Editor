using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.UndoRedo.VariableTree;
using DXS.PCE.Versioning;

namespace DXS.PCE.UndoRedo
{
    public abstract class UndoRedoStack : IUndoRedoStack
    {
        #region Fields

        protected List<IUndoRedoAction> actions;
        protected bool active;
        protected int current;
        protected bool enable;
        protected string ownerName;
      
        protected int lastSaveIndex;
        private readonly Hashtable appliedChangePoints;
        private const int maxItemNum = 20;

        public event HandleUndoStackChanged UndoStackChangedEvent;

        #endregion

        #region Delegates

        public delegate void HandleUndoStackChanged(object sender, EventArgs args);

        #endregion

        #region Methods

        protected UndoRedoStack(string ownerName)
        {
            actions = new List<IUndoRedoAction>();
            current = -1;
            lastSaveIndex = -1;
            active = false;
            enable = true;
            this.ownerName = ownerName;
           // ChangeRegistry.Instance.RegisterUndoManager(this);
            appliedChangePoints = new Hashtable();
        }

        #region Properties

        public bool Active
        {
            get { return active; }
            set { active = value; }
        }

        public bool Enable
        {
            get { return enable; }
            set { enable = value; }
        }

        public string OwnerName
        {
            get { return ownerName; }
            set { ownerName = value; }
        }

        public IUndoRedoAction Peek()
        {
            if (IsEmpty())
                return null;
            return actions[current];
        }

        public virtual void PushAction(IUndoRedoAction undoRedoAction)
        {
            if (enable == false)
                return;
            if (undoRedoAction == null)
            {
                return;
            }

            current++;
            RemoveTail(current);
            actions.Add(undoRedoAction);
            OnUndoStackChanged();
        }

        public bool CanUndoRedo
        {
            get
            {
                if(current < 0 || current > actions.Count -1 )
                    return true;
                //if (actions[current] is SingleUndoRedoAction)
                //{
                    if (actions[current] is SingleUndoRedoAction)
                    {
                        var singleAction = actions[current] as SingleUndoRedoAction;
                        if (singleAction != null && !singleAction.CanUndoRedoAction)
                        {
                            WriteUndoRedoInfo(singleAction);
                            return false;
                        }
                    }
                    else if (actions[current] is CompositeUndoRedoAction)
                    {
                        var comAction = actions[current] as CompositeUndoRedoAction;
                        if (comAction != null && !comAction.CanUndoRedoAction)
                        {
                            WriteUndoRedoInfo(comAction);
                            return false;
                        }
                    }
               // }
                return true;
            }
        }

        public bool CanDiscardChanges
        {
            get
            {
                if(lastSaveIndex == current)
                    return true;
                var res = true;
                for (int i = lastSaveIndex + 1; i <= current; i++)
                    res &= !(actions[i].IsDependent);
                return res;
            }
        }
        public bool ContainsDependentAction
        {
            get
            {
                if (lastSaveIndex == current)
                    return false;
                var res = false;
                for (int i = lastSaveIndex + 1; i <= current; i++)
                {
                    if (actions[i] is CompositeUndoRedoAction)
                        res |= ((CompositeUndoRedoAction) actions[i]).ContainsIsDependentAction;
                    else if (actions[i] is DependentUndoRedoAction)
                        return true;
                }
                return res;
            }
        }

        public string LastDependentActionEditorName
        {
            get
            {
                var res = "";
                if (lastSaveIndex == current)
                    return res;
                for (int j = current; j > lastSaveIndex; j--)
                {
                    if (actions[j] != null && actions[j] is SingleUndoRedoAction && actions[j].IsDependent)
                    {
                        res = ((SingleUndoRedoAction) actions[j]).EditorName;
                        break;
                    }
                }
                return res;
            }
        }

        private void WriteUndoRedoInfo(IUndoRedoAction action)
        {
            string writeInfo = string.Format(
                "Can not undo, becuse last change '{0}' is from another editor", action.Description);

            if (action is SingleUndoRedoAction)
            {
                string ownerEditorName = (action as SingleUndoRedoAction).EditorName;
                if (!string.IsNullOrEmpty(ownerEditorName))
                    writeInfo += " with name: " + ownerEditorName;
            }
            MainManager.WriteInfo(writeInfo);
        }
        public virtual void Undo()
        {
            if (current == -1)
            {
                return;
            }
            try
            {
                if (!CanUndoRedo)
                    return;

                //performing undo on action
                actions[current].Undo();
            }
            catch (UndoRedoException exp)
            {
                DialogManager.ShowError(exp.Message);
                return;
            }
            current--;
            OnUndoStackChanged();
        }

        public virtual void Redo()
        {
            if (actions.Count == 0 || current == actions.Count - 1)
            {
                return;
            }
            try
            {
                if (!CanUndoRedo || (current + 1)<0)
                    return;

                //performing redo on action
                actions[current + 1].Redo();
            }
            catch (UndoRedoException exp)
            {
                DialogManager.ShowError(exp.Message);
                return;
            }
            current++;
            OnUndoStackChanged();
        }

        public void SetOwnerToNull()
        {
            foreach (var action in actions)
            {
                action.SetOwnerToNull();
            }
        }

        public virtual void ClearStack()
        {
            SetOwnerToNull();
            actions.Clear();
            current = -1;
            lastSaveIndex = -1;
        }

       

        public virtual void MarkAsSaved(IVersion version)
        {
            lastSaveIndex = current;
        }

        public virtual void MarkAsLastAppliedChangePoint(ChangePointType type)
        {
            if (current == -1)
                return;
            if (!appliedChangePoints.ContainsKey(type))
                appliedChangePoints.Add(type, new ActionIndexPair(actions[current], current));
            else
                appliedChangePoints[type] = new ActionIndexPair(actions[current], current);
        }

        public virtual bool IsSaved()
        {
            return lastSaveIndex == current;
        }

        public bool IsEmpty()
        {
            return current == -1;
        }

        public virtual void ResetSaveIndex()
        {
            lastSaveIndex = -2;
            OnUndoStackChanged();
        }

        public List<IUndoRedoAction> GetUndoElements()
        {
            var ret = new List<IUndoRedoAction>();
            for (int i = 0; i <= current /* && ret.Count < maxItemNum*/; i++)
            {
                ret.Add(actions[i]);
            }

            return ret;
        }

        public List<IUndoRedoAction> GetRedoElements()
        {
            var ret = new List<IUndoRedoAction>();
            //If any redoAction exists
            if (current + 1 != actions.Count)
            {
                for (int i = current + 1; i <= actions.Count - 1 && ret.Count < maxItemNum; i++)
                {
                    ret.Add(actions[i]);
                }
            }

            return ret;
        }

        public IUndoRedoAction GetCurrentAction()
        {
            if(current<0 || current>actions.Count)
                return null;
            return actions[current];
        }


        public virtual List<IUndoRedoAction> GetNotAppliedChanges(ChangePointType type)
        {
            var changes = new List<IUndoRedoAction>();
            var pair = (ActionIndexPair) appliedChangePoints[type];
            int index = -1;
            if(pair != null && pair.Index < actions.Count)
            {
                //check if the marked ActionIndexPair is valid (not replaced by any new actions)
                if (actions[pair.Index].Equals(pair.Action))
                    index = pair.Index;
                //remove invalid value
                else
                    appliedChangePoints[type] = null;
            }
            if (index > current)
                index = -1;

            for (int i = index + 1; i <= current; i++)
                changes.Add(actions[i]);
            return changes;
        }

        public bool HasUnappliedChanges(out List<IUndoRedoAction> changes, ChangePointType type)
        {
            var result = GetNotAppliedChanges(type);
            if (result != null && result.Count > 0)
            {
                changes = result;
                return true;
            }
            changes = null;
            return false;
        }


        public virtual bool ContainsActionOfType(ActionType type)
        {
            if (IsEmpty())
                return false;

            var acts = new List<IUndoRedoAction>();
            for (int i = lastSaveIndex + 1; i <= current; i++)
                acts.Add(actions[i]);

            return ContainsActionOfType(type, acts);
        }

        protected virtual bool ContainsActionOfType(ActionType type, List<IUndoRedoAction> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
                if (list[i].ContainsActionOfType(type))
                    return true;
            return false;
        }

        #endregion

        public void OnUndoStackChanged()
        {
            if (UndoStackChangedEvent != null)
            {
                UndoStackChangedEvent(this, new EventArgs());
            }
        }


        private void RemoveTail(int fromIndex)
        {
            if (fromIndex < 0 || fromIndex >= actions.Count)
            {
                return;
            }
            for (int i = actions.Count - 1; i >= fromIndex; i--)
            {
                actions[i].finalize();
            }
            actions.RemoveRange(fromIndex, actions.Count - fromIndex);
        }


        public List<IUndoRedoAction> GetAllActionsAfterLastSave()
        {
            var ret = new List<IUndoRedoAction>();
            int endIndex = (lastSaveIndex == -1) ? current : lastSaveIndex;
            for (int i = 0; i <= endIndex; i++)
            {
                ret.Add(actions[i]);
            }
            return ret;
        }

        protected virtual void CheckForDependencyPropagation(IUndoRedoAction action)
        {
        }
    }

    #endregion

    public class ActionIndexPair
    {
        public ActionIndexPair(IUndoRedoAction action, int index)
        {
            Action = action;
            Index = index;
        }

        public IUndoRedoAction Action { get; set; }
        public int Index { get; set; }
    }
}
