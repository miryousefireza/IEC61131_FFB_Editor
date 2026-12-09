using System.Collections.Generic;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.UndoRedo
{
    public class VersionStack
    {
        private readonly List<ActionVersionPair> savedVersions;
        private int curSavedIndex;

        public VersionStack()
        {
            savedVersions = new List<ActionVersionPair>();
            curSavedIndex = -1;
        }

        public void Push(IUndoRedoAction action, IVersion ver, int actionIndexInParentUndoRedoStack)
        {
            try
            {
                if(curSavedIndex + 1 <= savedVersions.Count)
                    savedVersions.Insert(++curSavedIndex, new ActionVersionPair(action, ver, actionIndexInParentUndoRedoStack));
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public bool IsEmpty()
        {
            return savedVersions.Count == 0;
        }

        public bool UndoListIsEmpty()
        {
            return curSavedIndex == -1;
        }

        public bool CurrentActionVersionMatches(IUndoRedoAction action, IVersion version)
        {
            var res = false;
            try
            {
                if (savedVersions.Count > curSavedIndex)
                {
                    res = savedVersions[curSavedIndex].Action.Equals(action) &&
                    savedVersions[curSavedIndex].Version.Equals(version);
                }
            }
            catch(System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }

            return res;
        }

        public bool CurrentActionMatches(IUndoRedoAction action)
        {
            try
            {
                if(savedVersions.Count > curSavedIndex)
                    return savedVersions[curSavedIndex].Action.Equals(action);
                return false;
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return false;
        }

        public void Clear()
        {
            savedVersions.Clear();
            curSavedIndex = -1;
        }

        public void Undo(IUndoRedoAction action)
        {
            if (curSavedIndex >= 0)
            {
                try
                {
                    if (savedVersions.Count > curSavedIndex) 
                    { 
                        IUndoRedoAction lastSavedAction = savedVersions[curSavedIndex].Action;
                        if (lastSavedAction != null && lastSavedAction.Equals(action))
                        {
                            var pair = savedVersions[curSavedIndex];
                            curSavedIndex--;
                            pair.ToggleChangePointState();
                        }
                    }
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }

        public int getLastAppliedChangePointIndex(ChangePointType type)
        {
            for (int i = savedVersions.Count - 1; i >= 0; i--)
                try
                {
                    if (savedVersions[i].IsChangePointOfType(type))
                        return savedVersions[i].Index;
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            return -1;
        }

        public IVersion getLastVersion()
        {
            try
            {
                if(curSavedIndex < savedVersions.Count)
                    return (IVersion) (savedVersions[curSavedIndex].Version).Clone();
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return null;
        }

        public int getLastSaveIndex()
        {
            try
            {
                if (IsEmpty() || UndoListIsEmpty() || savedVersions.Count <= curSavedIndex)
                    return -1;
                return savedVersions[curSavedIndex].Index;
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            if (curSavedIndex - 1 >= 0 && curSavedIndex - 1<savedVersions.Count-1)
                return savedVersions[curSavedIndex-1].Index;
            return savedVersions.Count>0?savedVersions[savedVersions.Count - 1].Index:0;
        }

        public void Redo(IUndoRedoAction actionIn)
        {
            if (curSavedIndex < savedVersions.Count - 1)
            {
                try
                {
                    IUndoRedoAction action = savedVersions[curSavedIndex + 1].Action;
                    if (action != null && action.Equals(actionIn))
                    {
                        curSavedIndex++;
                        savedVersions[curSavedIndex].ToggleChangePointState();
                    }
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }

        public bool UpdateSavedVersions(int curActionIndexInParentStack)
        {
            int removeIndex = -1;
            for (int i = savedVersions.Count - 1; i >= 0; i--)
                try
                {
                    if (savedVersions[i].Index <= curActionIndexInParentStack)
                    {
                        removeIndex = (savedVersions[i].Index == curActionIndexInParentStack) ? i : ++i;
                        break;
                    }
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            if (removeIndex != -1)
            {
                try
                {
                    savedVersions.RemoveRange(removeIndex, savedVersions.Count - removeIndex);
                    return true;
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
            return false;
        }

        public void MarkAsAppliedChangePoint(IVersion version, ChangePointType type)
        {
            int i = savedVersions.Count - 1;
            for (; i >= 0; i--)
            {
                try
                {
                    if (savedVersions[i].Version.Equals(version))
                    {
                        savedVersions[i].MarkAsChangePoint(type);
                        break;
                    }
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
            for (i = i-1; i >= 0; i--)
            {
                try
                {
                    savedVersions[i].UnmarkAsChangePoint(type);
                }
                catch (System.Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }
    }

    public class ActionVersionPair
    {
        private List<ChangePointType> currentChangePointState;
        private List<ChangePointType> previousChangePointState;

        public ActionVersionPair(IUndoRedoAction action, IVersion version, int index)
        {
            Action = action;
            Version = version;
            Index = index;
            currentChangePointState = new List<ChangePointType>();
            previousChangePointState = new List<ChangePointType>();
        }

        public void MarkAsChangePoint(ChangePointType type)
        {
            if (!currentChangePointState.Contains(type))
            {
                previousChangePointState = new List<ChangePointType>(currentChangePointState);
                currentChangePointState.Add(type);
            }
        }

        public void ToggleChangePointState()
        {
            var before = new List<ChangePointType>(currentChangePointState);
            currentChangePointState = new List<ChangePointType>(previousChangePointState);
            previousChangePointState = new List<ChangePointType>(before);
        }

        public bool IsChangePointOfType(ChangePointType type)
        {
            return currentChangePointState.Contains(type);
        }

        public IUndoRedoAction Action { get; set; }

        public IVersion Version { get; set; }

        public int Index { get; set; }

        public void UnmarkAsChangePoint(ChangePointType type)
        {
            currentChangePointState.Remove(type);
            previousChangePointState.Remove(type);
        }
    }
}