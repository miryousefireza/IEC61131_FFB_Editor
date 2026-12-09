using System.Collections.Generic;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;

#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.VariableTree;
using Northwoods.Go;

namespace DXS.PCE.UndoRedo.Editor
{
    internal class EditorDeleteDeployedFbdAction : EditorDeleteFbdAction, IForceRefreshScheduleAction
    {
        public EditorDeleteDeployedFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, List<GoObject> deletedFbds)
            : base(stack, owner, body, deletedFbds)
        {
        }

        public EditorDeleteDeployedFbdAction(IUndoable owner, BodyFbd body, List<GoObject> deletedFbds)
            : base(owner, body, deletedFbds)
        {
        }
    }

    internal class EditorDeleteFbdAction : SingleUndoRedoAction, ILogicalAction, IVariableAction
    {
        private List<GoObject>  _deletedObjects = new List<GoObject>();

        protected List<EditorAddFbdAction> addFbdActions;

        public List<EditorAddFbdAction> DeletedFbdInstances
        {
            get { return addFbdActions; }
        }

        public EditorDeleteFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, List<GoObject> deletedFbds)
            : base(stack, owner)
        {
            _deletedObjects.AddRange(deletedFbds);
            addFbdActions = new List<EditorAddFbdAction>();
            foreach (GoObject element in deletedFbds)
                AddAction(element, body);
        }

        public EditorDeleteFbdAction(IUndoable owner, BodyFbd body, List<GoObject> deletedFbds)
            : base(owner)
        {
            _deletedObjects.AddRange(deletedFbds);
            addFbdActions = new List<EditorAddFbdAction>();
            foreach (GoObject element in deletedFbds)
                AddAction(element, body);
        }

        private void AddAction(GoObject element, BodyFbd body)
        {
            if (element is GoFbdElement || element is GoFbdLink)
            {
                if (element is GoFunctionBlock)
                {
                    var block = (FbdFunctionBlock)((GoFunctionBlock)element).FbdElement;
                    if (block.DeployedOnDevice != null)
                        addFbdActions.Add(new EditorAddDeployedFbdAction(body.UndoManager , owner, body, element, false));
                    else
                        addFbdActions.Add(new EditorAddFbdAction(body.UndoManager, owner, body, element, false));
                }
                else
                    addFbdActions.Add(new EditorAddFbdAction(body.UndoManager, owner, body, element, false));
            }
        }

        public override string Description
        {
            get { return "Delete FBD"; }
        }

        public override void Undo()
        {
            foreach (EditorAddFbdAction action in addFbdActions)
            {
                action.Redo();
            }
        }

        public override void Redo()
        {
            foreach (EditorAddFbdAction action in addFbdActions)
            {
                action.Undo();
            }
        }

        public override void finalize()
        {
        }
#if TestScript

        public override List<ScriptObject> GetScriptObjs()
        {
            var res = new List<ScriptObject>();
            foreach (var addedFbdObject in _deletedObjects)
            {
                ScriptObject scriptObject = null;
                if (addedFbdObject is GoFbdElement)
                {
                    var goElem = addedFbdObject as GoFbdElement;
                    var fbdElem = goElem.FbdElement;
                    if (fbdElem is FbdFunctionBlock)
                    {
                        var fbdFunctionBlock = fbdElem as FbdFunctionBlock;
                        scriptObject = new FunctionBlockScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.DeleteFB;
                    }
                    else if (fbdElem is FBDFunction)
                    {
                        var fbdFunctionBlock = fbdElem as FBDFunction;
                        scriptObject = new FunctionBlockScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.DeleteFB;
                    }
                    else if (fbdElem is FBDVariable)
                    {
                        var fbdFunctionBlock = fbdElem as FBDVariable;
                        scriptObject = new FBDVariableScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.DeleteVariable;
                   
                    }
                    else if (fbdElem is FBDExpression)
                    {
                        var fbdFunctionBlock = fbdElem as FBDExpression;
                        scriptObject = new ExperssionScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.DeleteExperssion;
                    }
                }
                else if (addedFbdObject is GoFbdLink)
                {
                    var link = (addedFbdObject as GoFbdLink).FbdLink;
                    scriptObject = new LinkScriptObject(link);
                    scriptObject.ScriptActionType = ScriptActionType.DeleteLink;
                }
                if(scriptObject != null)
                    res.Add(scriptObject);
            }
            return res;
        }
#endif
    }
}