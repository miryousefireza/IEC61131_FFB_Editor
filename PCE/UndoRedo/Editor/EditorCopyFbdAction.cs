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
    public class EditorCopyFbdAction : SingleUndoRedoAction,ILogicalAction, IVariableAction
    {
        protected List<EditorAddFbdAction> addActions;

        private List<GoObject>  _copiedElements = new List<GoObject>();

        public EditorCopyFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, IEnumerable<IGoFBDVisualElement> copiedElemensts)
            : base(stack, owner)
        {
            addActions = new List<EditorAddFbdAction>();
            foreach (IGoFBDVisualElement element in copiedElemensts)
            {
                if (element is GoFunctionBlock && ((FbdFunctionBlock)(((GoFbdElement)element).FbdElement)).DeployedOnDevice != null)
                    addActions.Add(new EditorAddDeployedFbdAction(stack, owner, body, (GoObject)element));
                else
                    addActions.Add(new EditorAddFbdAction(stack, owner, body, (GoObject) element));
            }
        }

        public override string Description
        {
            get { return "Copy FBD"; }
        }

        public override void Undo()
        {
            foreach (EditorAddFbdAction action in addActions)
            {
                action.Undo();
            }
        }

        public override void Redo()
        {
            foreach (EditorAddFbdAction action in addActions)
            {
                action.Redo();
            }
        }

        public override void finalize()
        {
        }


#if TestScript
        public override List<ScriptEditor.ScriptObject> GetScriptObjs()
        {
            var res = new List<ScriptObject>();
            foreach(var add in addActions)
            {
                var scriptObject = add.GetScriptObj();
                if (scriptObject != null)
                    res.Add(scriptObject);
            }

            //foreach (var addedFbdObject in _copiedElements)
            //{
            //    var scriptObject = GetScriptObject(addedFbdObject);
            //    if (scriptObject != null)
            //        res.Add(scriptObject);
            //}
            return res;
        }

        private  ScriptObject GetScriptObject(GoObject addedFbdObject)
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
                    scriptObject.ScriptActionType = ScriptActionType.CopyElement;
                }
                else if (fbdElem is FBDFunction)
                {
                    var fbdFunctionBlock = fbdElem as FBDFunction;
                    scriptObject = new FunctionBlockScriptObject(fbdFunctionBlock);
                    scriptObject.ScriptActionType = ScriptActionType.CopyElement;
                }
                else if (fbdElem is FBDVariable)
                {
                    var fbdFunctionBlock = fbdElem as FBDVariable;
                    scriptObject = new FBDVariableScriptObject(fbdFunctionBlock);
                    scriptObject.ScriptActionType = ScriptActionType.CopyElement;

                }
                else if (fbdElem is FBDExpression)
                {
                    var fbdFunctionBlock = fbdElem as FBDExpression;
                    scriptObject = new ExperssionScriptObject(fbdFunctionBlock);
                    scriptObject.ScriptActionType = ScriptActionType.CopyElement;
                }
            }
            else if (addedFbdObject is GoFbdLink)
            {
                var link = (addedFbdObject as GoFbdLink).FbdLink;
                scriptObject = new LinkScriptObject(link);
                scriptObject.ScriptActionType = ScriptActionType.CopyElement;
            }
            return scriptObject;
        }
#endif
    }
}