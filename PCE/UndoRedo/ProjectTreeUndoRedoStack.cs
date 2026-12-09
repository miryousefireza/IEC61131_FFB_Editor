using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.UndoRedo
{
    public class ProjectTreeUndoRedoStack : UndoRedoStack
    {
        public ProjectTreeUndoRedoStack() : base("projectTree")
        {
        }

        public override void Undo()
        {
            IUndoRedoAction last = Peek();
            base.Undo();
            UndoRedoCommandManager.Instance.Undo(last);
        }

        public override void PushAction(IUndoRedoAction undoRedoAction)
        {
            if (!(undoRedoAction.ContainsActionOfType(ActionType.forceSaveAction) && undoRedoAction.IsSingleAction))
                base.PushAction(undoRedoAction);

            CheckForDependencyPropagation(undoRedoAction);
        }

        public override bool IsSaved()
        {
            if(!UndoRedoCommandManager.Instance.TreeIsSaved)
                return false;
            return base.IsSaved();
        }

        public List<TreeNodeRenameAction> renameActions
        {
            get
            {
                var res = new List<TreeNodeRenameAction>();
                for (int i = lastSaveIndex + 1; i <= current; i++)
                {
                    if (actions[i] is TreeNodeRenameAction)
                        res.Add((TreeNodeRenameAction) actions[i]);
                    if ((actions[i] is CompositeUndoRedoAction))
                    {
                        var comAction = actions[i] as CompositeUndoRedoAction;
                        res.AddRange(comAction.RenameActions);
                    }
                }
                return res;
            }
        }

        public override void MarkAsSaved(Versioning.IVersion version)
        {
            base.MarkAsSaved(version);
            UndoRedoCommandManager.Instance.MarkTreeForcedActionAsSaved();
        }

        protected override void CheckForDependencyPropagation(IUndoRedoAction action)
        {
            if (action.ContainsActionOfType(ActionType.treepropagatingAction))
            {
                ITreePropagatingAction cur = null;
                if(action is ITreePropagatingAction)
                    cur = action as ITreePropagatingAction;
                else if (action is CompositeUndoRedoAction) 
                {
                    var composite = action as CompositeUndoRedoAction;
                    for (int j = composite.Actions.Count - 1; j >= 0; j--)
                        if (composite.Actions[j] is ITreePropagatingAction)
                        {
                            cur = composite.Actions[j] as ITreePropagatingAction;
                            break;
                        }
                }

                if (cur != null && cur.isPropagatable())
                {
                    PouBase pou = cur.GetContainerPou();
                    if (pou != null)
                        UndoRedoCommandManager.Instance.PushTreeAction(pou, this);
                }
            }
            if (action.ContainsActionOfType(ActionType.forceSaveAction))
                UndoRedoCommandManager.Instance.DoForceSaveTree();

            if (action.ContainsActionOfType(ActionType.forceRefreshScheduleAction))
                UndoRedoCommandManager.Instance.ForceRefreshSchedule();
        }
    }
}