using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.UndoRedo
{
    public class VersionedUndoManager : UndoRedoStack
    {
        private readonly Body body;
        private readonly VersionStack versionStack;
        private IVersion initialVersion;
        private IVersion lastSavedVersion;


        public VersionedUndoManager(Body body) : base(body.BodyName)
        {
            this.body = body;
            versionStack = new VersionStack();
        }

        public IVersion InitialVersion
        {
            set
            {
                IVersion version = value;
                initialVersion = (IVersion) version.Clone();
                lastSavedVersion = (IVersion) version.Clone();
            }
        }

        public override void MarkAsSaved(IVersion version)
        {
            UndoRedoCommandManager.Instance.MarkForcedActionAsSaved(body);
            if (actions.Count <= 0 || current < 0)
                return;
            base.MarkAsSaved(version);
            var ver = (IVersion) version.Clone();
            versionStack.Push(actions[current], ver, current);
            lastSavedVersion = (IVersion) version.Clone();
            if (UndoRedoCommandManager.Instance.GetList(body) != null)
                UndoRedoCommandManager.Instance.GetList(body).MarkAsSaved();
            UndoRedoCommandManager.Instance.MarkForcedActionAsSaved(body);
        }

        public override void MarkAsLastAppliedChangePoint(ChangePointType type)
        {
            versionStack.MarkAsAppliedChangePoint(lastSavedVersion, type);
        }

        public override List<IUndoRedoAction> GetNotAppliedChanges(ChangePointType type)
        {
            int index = versionStack.getLastAppliedChangePointIndex(type);
            if(index == -1)
                return GetUndoElements();

            List<IUndoRedoAction> result = null;
            int copyCount;
            if ((copyCount = current - index) > 0)
            {
                var array = new IUndoRedoAction[copyCount];
                actions.CopyTo(index + 1, array, 0, copyCount);
                result = new List<IUndoRedoAction>(array);
            }
            return result;
        }

        public override bool IsSaved()
        {
            try
            {
                //Has commandManager changes
                bool hasPropagatedChange = !UndoRedoCommandManager.Instance.IsSaved(body);
                if (hasPropagatedChange)
                    return false;

                //case: main stack is empty
                if (actions.Count == 0 && current == -1)
                    return true;
                
                    //case: Every action is undone! :D
                if (actions.Count > 0 && current == -1)
                    return versionStack.IsEmpty();

                if (actions.Count > 0)
                {
                    //case: Nothing is saved yet || Everything saved is undone! as well
                    if (versionStack.IsEmpty() || versionStack.UndoListIsEmpty())
                        return false;
                    return versionStack.CurrentActionVersionMatches(actions[current], lastSavedVersion);
                }
                throw new Exception("Uncheck Condition");
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return false;
        }

       

        public override void ClearStack()
        {
            base.ClearStack();
            versionStack.Clear();
            initialVersion = (IVersion) lastSavedVersion.Clone();
            MetaActionList list = UndoRedoCommandManager.Instance.GetList(body);
            if(list != null)
                list.MarkAsSaved();
        }

        public override void PushAction(IUndoRedoAction undoRedoAction)
        {
            if (!(undoRedoAction.ContainsActionOfType(ActionType.forceSaveAction) && undoRedoAction.IsSingleAction))
                base.PushAction(undoRedoAction);

            CheckForDependencyPropagation(undoRedoAction);
            if (versionStack.UpdateSavedVersions(current))
                lastSavedVersion = (IVersion) getLastUndoSavedVersion().Clone();
        }

        protected override void CheckForDependencyPropagation(IUndoRedoAction action)
        {
            if (action.ContainsActionOfType(ActionType.variableAction) && body != null)
               UndoRedoCommandManager.Instance.PushActions(body, this);

            if (action.ContainsActionOfType(ActionType.forceSaveAction))
            {
                if(body != null)
                {
                    UndoRedoCommandManager.Instance.ForceSave(body);
                    body.UndoManager.OnUndoStackChanged();
                }
            }

            if (action.ContainsActionOfType(ActionType.forceRefreshScheduleAction))
                UndoRedoCommandManager.Instance.ForceRefreshSchedule();

            if (action.ContainsActionOfType(ActionType.propagateEditorActionToTree))
                UndoRedoCommandManager.Instance.DoForceSaveTree();
        }

        public override void Undo()
        {
            if(current < 0)
                return;

            //performing undo in savedVersionList
            versionStack.Undo(actions[current]);

            IUndoRedoAction lastUndoRedoAction = Peek();
            base.Undo();
            UndoRedoCommandManager.Instance.Undo(lastUndoRedoAction, body);

            //resetting pou version if needed
            UndoVersion();
        }

        public void UndoVersion()
        {
            if (versionStack.UndoListIsEmpty() ||
                (containsAtLeastOneUndoAction() && versionStack.CurrentActionMatches(actions[current])))
            {
                var toBeSetTo = (FullVersion) getLastUndoSavedVersion();
                body.FullVersion = toBeSetTo;
            }
        }

        public bool containsAtLeastOneUndoAction()
        {
            return current + 1 > 0;
        }

        public bool containsAtLeastOneRedoAction()
        {
            return current < actions.Count - 1 && current >= 0;
        }

        private IVersion getLastUndoSavedVersion()
        {
            if (IsEmpty() || versionStack.UndoListIsEmpty())
                return initialVersion;
            var result = versionStack.getLastVersion();
            return result ?? initialVersion;
        }

        private IVersion getLastRedoSavedVersion()
        {
            if (versionStack.UndoListIsEmpty())
                return initialVersion;

            //index incerementation is already done in DoBiRedoClicked
            var result = versionStack.getLastVersion();
            return result ?? initialVersion;
        }

        public override void Redo()
        {
            if (actions.Count == 0 || current == actions.Count - 1)
                return;
            
            //performing redo in savedVersionList
            if(containsAtLeastOneRedoAction())
                versionStack.Redo(actions[current + 1]);

            base.Redo();

            //resetting pou version if needed
            if (versionStack.UndoListIsEmpty() ||
                (current - 1 < actions.Count - 1 && versionStack.CurrentActionMatches(actions[current])))
            {
                var toBeSetTo = (FullVersion) getLastRedoSavedVersion();
                body.FullVersion = toBeSetTo;
            }
        }

        public override void ResetSaveIndex()
        {
            versionStack.Clear();
            OnUndoStackChanged();
        }

        public override bool ContainsActionOfType(ActionType type)
        {
            if (IsEmpty())
                return false;

            var acts = new List<IUndoRedoAction>();
            for (int i = versionStack.getLastSaveIndex() + 1; i <= current; i++)
                acts.Add(actions[i]);

            return ContainsActionOfType(type, acts);
        }

        public bool NeedsGraphicalVersionUpdate()
        {
            return (body != null && ContainsActionOfType(ActionType.graphicalAction));
        }
        public bool NeedsLogicalVersionUpdate()
        {
            return (body != null && ContainsActionOfType(ActionType.logicalAction) ||
                 !UndoRedoCommandManager.Instance.IsSaved(body));
        }
        public bool NeedsVariableVersionUpdate()
        {
            return (ContainsActionOfType(ActionType.variableAction) ||
                (body != null &&  !UndoRedoCommandManager.Instance.IsSaved(body)));
        }
    }
}