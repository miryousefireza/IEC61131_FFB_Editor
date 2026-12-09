using System;
using System.Collections.Generic;
using System.Drawing;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.UndoRedo.VariableTree;
using Northwoods.Go;

namespace DXS.PCE.UndoRedo
{
    public abstract class SingleUndoRedoAction : IUndoRedoAction
    {
        public IUndoable Owner
        {
            get{ return owner;}            
        }

        public string EditorName
        {
            get
            {
                if(owner != null && owner is IEditor)
                    return (owner as IEditor).ClickPath;
                return "";
            }
        }
        //protected IUndoRedoStack stack;
        protected IUndoable owner;

        public delegate void HandleAfterUndo(object sender, EventArgs args);

        public delegate void HandleAfterRedo(object sender, EventArgs args);

        public event HandleAfterUndo AfterUndoEvent;
        public event HandleAfterRedo AfterRedoEvent;

        public bool IsDependent { get; set; }

      

        protected SingleUndoRedoAction(IUndoRedoStack stack, IUndoable owner)
        {
          //  this.stack = stack;
            this.owner = owner;
        }

        protected SingleUndoRedoAction(IUndoable owner)
        {
            this.owner = owner;
        }

        virtual public string Description
        {
            get { return "single undo redo action"; }
        }

        public virtual bool CanUndoRedoAction
        {
            get
            {
                IUndoable undoablePageOwner = null;
                if (Owner != null)
                    undoablePageOwner = MainManager.CurFocusedUndoable;
                if (IsDependent && Owner != undoablePageOwner)
                {
                    return false;
                }
                return true;
            }
        }

        public virtual bool CanDiscardChanges
        {
            get
            {
                return true;
            }
        }

        public bool IsSingleAction
        {
            get { return true; }
        }

        public virtual void SetOwnerToNull()
        {
            owner = null;
            //if(this is DependentUndoRedoAction)
            //{
            //    var depUndoRedoAction = (this as DependentUndoRedoAction);
            //    if (depUndoRedoAction != null)
            //        depUndoRedoAction.UndoRedoAction.SetOwnerToNull();

            //}
        }

        public abstract void Undo();

        public abstract void Redo();

        public abstract void finalize();
        
        public bool ContainsActionOfType(ActionType type)
        {
            switch (type)
            {
                case ActionType.globalVariableAction:
                    if (this is IGlobalVariableAction)
                        return true;
                    break;
                case ActionType.variableAction:
                    if (this is IVariableAction && !(this is IGlobalVariableAction))
                        return true;
                    break;

                case ActionType.logicalAction:
                    if (this is ILogicalAction)
                        return true;
                    break;
                case ActionType.graphicalAction:
                    if (this is IGraphicalAction)
                        return true;
                    break;
                case ActionType.forceSaveAction:
                    if (this is IForceSaveAction)//IToBeSavedAction)
                        return true;
                    break;
                case ActionType.forceRefreshScheduleAction:
                    if (this is IForceRefreshScheduleAction)
                        return true;
                    break;
                case ActionType.treepropagatingAction:
                    if (this is ITreePropagatingAction)
                        return true;
                    break;
                case ActionType.propagateEditorActionToTree:
                    if (this is IEditorPropagatingActionToTree)
                        return true;
                    break;
            }
            return false;
        }

        protected void OnAfterUndo()
        {
            if (AfterUndoEvent != null)
            {
                AfterUndoEvent(this, new EventArgs());
            }
        }

        protected void OnAfterRedo()
        {
            if (AfterRedoEvent != null)
            {
                AfterRedoEvent(this, new EventArgs());
            }
        }

#if TestScript            
		public virtual List<ScriptObject> GetScriptObjs()
        {
            return new List<ScriptObject>();
        }

        public virtual ScriptObject GetScriptObj()
        {
            return null;
        }
#endif
    
    }


    

}