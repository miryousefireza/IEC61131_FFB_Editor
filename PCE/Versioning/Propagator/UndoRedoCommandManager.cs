using System.Collections;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning.Propagator.Actions;

namespace DXS.PCE.Versioning.Propagator
{
    public class UndoRedoCommandManager
    {
        private static UndoRedoCommandManager instance;
        private readonly Hashtable bodyLists;
        private readonly MetaActionList treeList;
        private readonly List<Body> forceSaveList;
        private bool forceRefreshSchedule;
        
        private bool forceSaveTree;
        internal bool ForceSaveTree
        {
            get
            {
                return forceSaveTree;
            }
            set
            {
                forceSaveTree = value;
            }
        }
        private UndoRedoCommandManager()
        {
            bodyLists = new Hashtable();
            treeList = new MetaActionList();
            forceSaveList = new List<Body>();
            ForceSaveTree = false;
        }

        public static UndoRedoCommandManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new UndoRedoCommandManager();
                return instance;
            }
        }

        public void ForceSave(Body body)
        {
            if (!forceSaveList.Contains(body))
                forceSaveList.Add(body);
        }

        public void DoForceSaveTree()
        {
            ForceSaveTree = true;
        }


        public void AddBodyOnLoad(Body body)
        {
            if (bodyLists != null && bodyLists[body] == null)
            {
                var list = new MetaActionList();
                bodyLists.Add(body, list);
            }
        }

        public MetaActionList GetTreeList()
        {
            return treeList;
        }

        public MetaActionList GetList(Body body)
        {
            return (MetaActionList) bodyLists[body];
        }

        public bool TreeIsSaved
        {
            get { return !ForceSaveTree; }
        }

        public bool IsSaved(Body body)
        {
            if (forceSaveList.Contains(body))
                return false;

            if (body == null || GetList(body) == null)
                return true;
            try
            {
                return GetList(body).CheckIsSaved();
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return true;
        }

        public void PushTreeAction(PouBase parentSFC, IUndoRedoStack treeUndoMgr)
        {
            BodySourceAction initialSrc = PushActions(parentSFC.Body, parentSFC.Body.UndoManager);
            var treeSrc = new TreeSourceAction(treeUndoMgr.Peek(), initialSrc, parentSFC);
            treeList.Add(treeSrc);
        }

        public BodySourceAction PushActions(Body src, IUndoRedoStack relatedUndoMgr)
        {
            return PushActions(src, src, relatedUndoMgr, true);
        }

        public BodySourceAction PushActions(Body initialSource, Body src, IUndoRedoStack relatedUndoMgr,
                                            bool isFirstCheck)
        {
            try
            {
                if (!isFirstCheck && src == initialSource)
                    return null;

                List<Body> affecteds = src.getAffectedBodies();
                if (affecteds == null || affecteds.Count == 0)
                    return null;
                var destActions = new List<DestinationAction>();

                //cascading change to dependents
                foreach (Body dest in affecteds)
                {
                    try
                    {
                        BodySourceAction cascadedSource = PushActions(initialSource, dest, dest.UndoManager, false);
                        var act = new DestinationAction(dest, cascadedSource);
                        destActions.Add(act);
                        GetList(dest).Add(act);
                        dest.UndoManager.OnUndoStackChanged();
                    }
                    catch (System.Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                if (destActions.Count > 0)
                {
                    try
                    {
                        var srcAction = new BodySourceAction(relatedUndoMgr.Peek(), destActions, src);
                        GetList(src).Add(srcAction);
                        ((VersionedUndoManager)relatedUndoMgr).OnUndoStackChanged();
                        return srcAction;
                    }

                    catch (System.Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (System.Exception e1)
            {
                Main.Migrate.MainManager.WriteError(e1);
            }
            return null;
        }

        public void MarkForcedActionAsSaved(Body body)
        {
            forceSaveList.Remove(body);
        }

        public void MarkTreeForcedActionAsSaved()
        {
            ForceSaveTree = false;
        }

        public void SaveAllChangeds()
        {
            foreach (Body body in bodyLists.Keys)
            {
                try
                {
                    MetaActionList actionList = GetList(body);
                    if (forceSaveList.Contains(body) || (actionList!=null&&!actionList.CheckIsSaved()) || (body.UndoManager != null && !body.UndoManager.IsSaved()))
                    {
                        //saveBody
                        body.PouBase.PouFarinehType.SavePouToDisk();
                        IVersion savedVersion = body.FullVersion;
                        body.UndoManager.MarkAsSaved(savedVersion);

                        //Mark commandManager actions
                        actionList.MarkAsSaved();

                        forceSaveList.Remove(body);
                    }
                }
                catch (System.Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public void ForceRefreshSchedule()
        {
            forceRefreshSchedule = true;
        }

        public void ResetRefreshSchedule()
        {
            forceRefreshSchedule = false;
        }

        public bool ScheduleMustBeRefreshed
        {
            get
            {
                return forceRefreshSchedule;
            }
        }

        public void ClearLists()
        {
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("Starting UndoRedoCommandManager.Instance.ClearLists...");
                MainManager.WriteInfo("\tUndoRedoCommandManager.Instance.ClearLists=>bodyLists count before clear:" + bodyLists.Count);
                MainManager.WriteInfo("\tUndoRedoCommandManager.Instance.ClearLists=>forceSaveList count before clear:" + forceSaveList.Count);
            }
         
            bodyLists.Clear();
            forceSaveList.Clear();
            forceRefreshSchedule = false;

            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("\tUndoRedoCommandManager.Instance.ClearLists=>bodyLists count after clear:" + bodyLists.Count);
                MainManager.WriteInfo("\tUndoRedoCommandManager.Instance.ClearLists=>forceSaveList count after clear:" + forceSaveList.Count);
                MainManager.WriteInfo("UndoRedoCommandManager.Instance.ClearLists Done.");
            
            }
        }

        public void Undo(IUndoRedoAction last)
        {
            var treeSrc = (TreeSourceAction) treeList.GetLastSrcAction();
            if (treeSrc != null && treeSrc.ReferenceAction == last)
            {
                Undo(null, treeSrc.Parentsfc.Body, treeSrc.InitialSource);
                treeList.Remove(treeSrc);
            }
        }

        public void Undo(IUndoRedoAction last, Body body)
        {
            var act = (BodySourceAction) GetList(body).GetLastSrcAction();
            Undo(last, body, act);
        }

        private void Undo(IUndoRedoAction curUndoRedoAction, Body body, BodySourceAction mostRecentSrc)
        {
            if (mostRecentSrc != null && IsUndoPoint(curUndoRedoAction, mostRecentSrc.ReferenceAction))
            {
                //remove propageteds
                foreach (DestinationAction dest in mostRecentSrc.Dependents)
                {
                    //case: dest is in the middle of chain of propagation, action: recursively undo rest of the chain
                    if (dest.CascadedSource != null)
                    {
                        Body owner = dest.CascadedSource.Owner;
                        Undo(owner.ParentBody.UndoManager.Peek(), owner);
                    }
                    GetList(dest.Owner).Remove(dest);
                    dest.Owner.UndoManager.OnUndoStackChanged();
                }

                //remove self
                GetList(body).Remove(mostRecentSrc);
                body.UndoManager.UndoVersion();
                body.UndoManager.OnUndoStackChanged();
            }
        }

        private static bool IsUndoPoint(IUndoRedoAction curUndoRedoAction, IUndoRedoAction reference)
        {
            return curUndoRedoAction == null || curUndoRedoAction == reference;
        }

        public void MarkAsLastAppliedChangePoint()
        {
            //todo complete this
        }

        public bool HasUnappliedChanges()
        {
            //todo complete this
            return false;
        }

        public void AddUnappliedChanges(Hashtable changes)
        {
            //todo complete this
        }
    }
}