using System.Collections.Generic;
using System.Drawing;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using Northwoods.Go;

namespace DXS.PCE.UndoRedo.Editor
{
    internal class EditorMoveFbdAction : SingleUndoRedoAction,IGraphicalAction
    {
        private readonly List<GoObject> movedFbdObjects;
        private readonly List<object> previousLocations;
        private readonly GoFbdEditorBase editor;
        private readonly BodyFbd body;

        public EditorMoveFbdAction(IUndoRedoStack stack, GoFbdEditorBase owner, BodyFbd body, List<GoObject> movedFbdObjects,
                                   List<object> previousLocations) : base(stack, owner)
        {
            this.body = body;
            this.movedFbdObjects = movedFbdObjects;
            this.previousLocations = previousLocations;

            if (movedFbdObjects.Count > 0)
            {
                if (movedFbdObjects[0] is IGoFBDVisualElement)
                {
                    editor = ((IGoFBDVisualElement)movedFbdObjects[0]).GoFbdEditor;
                }
            }
        }

        public override string Description
        {
            get { return "Move FBD"; }
        }

        public override void Undo()
        {
            if (body == null || movedFbdObjects == null)
            {
                throw new UndoRedoException("DoBiUndoClick failed: Either the control strategy or the function block is null.");
            }

            for (int i = 0; i < movedFbdObjects.Count; i++)
            {
                if (movedFbdObjects[i] is GoFbdElement)
                {
                    PointF temp = movedFbdObjects[i].Position;
                    movedFbdObjects[i].Position = (PointF) previousLocations[i];
                    previousLocations[i] = temp;
                }
                else if (movedFbdObjects[i] is GoFbdLink)
                {
                    var temp = new List<PointF>();
                    foreach (PointF p in ((GoFbdLink) movedFbdObjects[i]).FbdLink.RelativeLinkPoints)
                    {
                        temp.Add(new PointF(p.X, p.Y));
                    }
                    ((GoFbdLink) movedFbdObjects[i]).FbdLink.RelativeLinkPoints =
                        (List<PointF>) previousLocations[i];
                    ((GoFbdLink) movedFbdObjects[i]).SetPoints(((List<PointF>) previousLocations[i]).ToArray());
                    previousLocations[i] = temp;
                }
            }
            editor.Refresh();
        }

        public override void Redo()
        {
            Undo();
        }

        public override void finalize()
        {
        }

#if TestScript

        public override List<ScriptObject> GetScriptObjs()
        {
            var res = new List<ScriptObject>();
            foreach (var addedFbdObject in movedFbdObjects)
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
                        scriptObject.ScriptActionType = ScriptActionType.MoveFbdLocation;
                    }
                    else if (fbdElem is FBDFunction)
                    {
                        var fbdFunctionBlock = fbdElem as FBDFunction;
                        scriptObject = new FunctionBlockScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.MoveFbdLocation; 
                    }
                    else if (fbdElem is FBDVariable)
                    {
                        var fbdFunctionBlock = fbdElem as FBDVariable;
                        scriptObject = new FBDVariableScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.MoveFbdLocation;

                    }
                    else if (fbdElem is FBDExpression)
                    {
                        var fbdFunctionBlock = fbdElem as FBDExpression;
                        scriptObject = new ExperssionScriptObject(fbdFunctionBlock);
                        scriptObject.ScriptActionType = ScriptActionType.MoveFbdLocation;
                    }
                }
                else if (addedFbdObject is GoFbdLink)
                {
                    var link = (addedFbdObject as GoFbdLink).FbdLink;
                    scriptObject = new LinkScriptObject(link);
                    scriptObject.ScriptActionType = ScriptActionType.MoveFbdLocation;
                }
                if(scriptObject != null)
                    res.Add(scriptObject);
            }
            return res;
        }
#endif
    }
}