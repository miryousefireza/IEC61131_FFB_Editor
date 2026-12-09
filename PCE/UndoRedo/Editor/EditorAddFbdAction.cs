using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.VariableTree;
using Northwoods.Go;

namespace DXS.PCE.UndoRedo.Editor
{
    public class EditorAddDeployedFbdActionPropagatingToTree : EditorAddFbdActionPropagatingToTree, IForceRefreshScheduleAction
    {
        public EditorAddDeployedFbdActionPropagatingToTree(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(stack, owner, body, addedFbdObject)
        {
        }

        public EditorAddDeployedFbdActionPropagatingToTree(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(stack, owner, body, addedFbdObject, addChanged)
        {
        }

        public EditorAddDeployedFbdActionPropagatingToTree(IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(owner, body, addedFbdObject)
        {
        }

        public EditorAddDeployedFbdActionPropagatingToTree(IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(owner, body, addedFbdObject, addChanged)
        {
        }
    }
    public class EditorAddDeployedFbdAction : EditorAddFbdAction, IForceRefreshScheduleAction
    {
        public EditorAddDeployedFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(stack, owner, body, addedFbdObject)
        {
        }

        public EditorAddDeployedFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(stack, owner, body, addedFbdObject, addChanged)
        {
        }

        public EditorAddDeployedFbdAction(IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(owner, body, addedFbdObject)
        {
        }

        public EditorAddDeployedFbdAction(IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(owner, body, addedFbdObject, addChanged)
        {
        }
    }

    public class EditorAddFbdActionPropagatingToTree : EditorAddFbdAction, IEditorPropagatingActionToTree
    {
        public EditorAddFbdActionPropagatingToTree(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(stack, owner, body, addedFbdObject)
        {
        }

        public EditorAddFbdActionPropagatingToTree(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(stack, owner, body, addedFbdObject, addChanged)
        {
        }

        public EditorAddFbdActionPropagatingToTree(IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : base(owner, body, addedFbdObject)
        {
        }

        public EditorAddFbdActionPropagatingToTree(IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(owner, body, addedFbdObject, addChanged)
        {
        }
    }

    public class EditorAddFbdAction : SingleUndoRedoAction, ILogicalAction, IVariableAction
    {
        protected BodyFbd body;
        protected GoObject addedFbdObject;

        public GoObject AddedFbdObject
        {
            get { return addedFbdObject; }
            set { addedFbdObject = value; }
        }

        public EditorAddFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : this(stack, owner, body, addedFbdObject, true)
        {
        }

        public EditorAddFbdAction(IUndoRedoStack stack, IUndoable owner, BodyFbd body, GoObject addedFbdObject,
                                  bool addChanged)
            : base(stack, owner)
        {
            this.body = body;
            this.addedFbdObject = addedFbdObject;
            if (addChanged && addedFbdObject is GoFbdElement)
            {
                FbdElement newElement = ((GoFbdElement) addedFbdObject).FbdElement;
                if (newElement != null && newElement is FbdFunctionBlock && body is BodyFFD)
                    body.AddToChangedBlocks((FbdFunctionBlock) newElement);
            }
        }

        public EditorAddFbdAction(IUndoable owner, BodyFbd body, GoObject addedFbdObject)
            : this(owner, body, addedFbdObject, true)
        {
        }

        public EditorAddFbdAction(IUndoable owner, BodyFbd body, GoObject addedFbdObject, bool addChanged)
            : base(owner)
        {
            this.body = body;
            this.addedFbdObject = addedFbdObject;
            if (addChanged)
            {
                FbdElement newElement = ((GoFbdElement)addedFbdObject).FbdElement;
                if (newElement != null && newElement is FbdFunctionBlock && body is BodyFFD)
                    body.AddToChangedBlocks((FbdFunctionBlock)newElement);
            }
        }

        public override void Undo()
        {
            if (addedFbdObject is GoFbdElement)
            {
                var fbdElement = ((GoFbdElement) addedFbdObject).FbdElement;
                body.FBD.Elements.Remove(fbdElement);
                body.PouBase.NameManager.RemoveElement(fbdElement);
                if (addedFbdObject is GoFunctionBlock)
                {
                    var blockBase = ((GoFunctionBlock) addedFbdObject).RelatedFunctionBlock;
                    blockBase.RemoveFBFromVariableManager();
                    
                }
                FbdElement newElement = ((GoFbdElement)addedFbdObject).FbdElement;
                if (newElement != null && newElement is FbdFunctionBlock && body is BodyFFD)
                    body.DeleteFromChangedBlocks((FbdFunctionBlock)newElement);
            }
            else if (addedFbdObject is GoFbdLink)
            {
                FbdLink link = ((GoFbdLink) addedFbdObject).FbdLink;
                link.Remove();
            }
            var ownerEditor = ((GoFbdEditorBase) owner);
            if(ownerEditor.Document.Contains(addedFbdObject))
                ownerEditor.Document.Remove(addedFbdObject);
            ownerEditor.RefreshTags(true);
            OnAfterUndo();
        }

        public override void Redo()
        {
            var editor = (GoFbdEditorBase) owner;
            editor.Document.Add(addedFbdObject);
            editor.RefreshTags();
            if (addedFbdObject is GoFbdElement)
            {
                var goElem = ((GoFbdElement) addedFbdObject);
                FbdElement element = goElem.FbdElement;
                body.FBD.Elements.Add(element);
                body.PouBase.NameManager.AddElement(element);
                if (addedFbdObject is GoFunctionBlock)
                {
                    var block = ((GoFunctionBlock)goElem).RelatedFunctionBlock;
                    //if (block.FBDFunctionFunctionBlockBase.ResultVariable == null)
                    //    block.FBDFunctionFunctionBlockBase.AddFbToVariableManager(ParentBody.FBD.VariableManager);
                }
                FbdElement newElement = goElem.FbdElement;
                if (newElement != null && newElement is FbdFunctionBlock && body is BodyFFD)
                    body.AddToChangedBlocks((FbdFunctionBlock)newElement);
                element.AttachTo(body.FBD, AttachType.UndoRedo);
                goElem.GoFbdEditor = editor;
            }
            else if (addedFbdObject is GoFbdLink)
            {
                FbdLink link = ((GoFbdLink) addedFbdObject).FbdLink;
                link.Relink();
                if (link.SourceConnection.Container.GoFbdElement != null)
                    link.UpdateGoLink();
            }
            OnAfterRedo();
        }

        public override void finalize()
        {
        }

        public override string Description
        {
            get { return "Add FBD"; }
        }

#if TestScript
        public override ScriptObject GetScriptObj()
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
                    scriptObject.ScriptActionType = ScriptActionType.AddFB;
                }
                else if (fbdElem is FBDFunction)
                {
                    var fbdFunctionBlock = fbdElem as FBDFunction;
                    scriptObject = new FunctionBlockScriptObject(fbdFunctionBlock);
                    scriptObject.ScriptActionType = ScriptActionType.AddFB;
                }
                else if (fbdElem is FBDVariable)
                {
                    var fbdVariable = fbdElem as FBDVariable;
                    scriptObject = new FBDVariableScriptObject(fbdVariable);
                    scriptObject.ScriptActionType = ScriptActionType.AddVariable;
                }
                else if (fbdElem is FBDExpression)
                {
                    var fbdFunctionBlock = fbdElem as FBDExpression;
                    scriptObject = new ExperssionScriptObject(fbdFunctionBlock);
                    scriptObject.ScriptActionType = ScriptActionType.AddExperssion;
                }
            }
            else if (addedFbdObject is GoFbdLink)
            {
                var link = (addedFbdObject as GoFbdLink).FbdLink;
                scriptObject = new LinkScriptObject(link);
                scriptObject.ScriptActionType = ScriptActionType.AddLink;
            }
            return scriptObject;
            return scriptObject;
           
        }

#endif

    }
}