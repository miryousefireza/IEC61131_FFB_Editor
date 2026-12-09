using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.ControlLibrary.PCETreeListView.TreeListView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.VariableTree;

namespace DXS.PCE.UndoRedo
{
    public abstract class Action : SingleUndoRedoAction// IUndoRedoAction
    {
        //protected object owner;

        //protected Action(object owner)
        //{
        //    this.owner = owner;
        //}

        //#region IUndoRedoAction Members

        //public virtual string Description
        //{
        //    get { return "Unknown"; }
        //}

        //public bool IsSingleAction
        //{
        //    get { return true; }
        //}

        //public abstract void Undo();

        //public abstract void Redo();

        //public void finalize()
        //{
        //}

        //public bool ContainsActionOfType(ActionType type)
        //{
        //    switch (type)
        //    {
        //        case ActionType.blockInstanceEditorRelatedAction:
        //            if (this is IBIEditorRelatedAction)
        //                return true;
        //            break;
        //        case ActionType.globalVariableAction:
        //            if (this is IGlobalVariableAction)
        //                return true;
        //            break;
        //        case ActionType.variableAction:
        //            if (this is IVariableAction && !(this is IGlobalVariableAction))
        //                return true;
        //            break;

        //        case ActionType.logicalAction:
        //            if (this is ILogicalAction)
        //                return true;
        //            break;
        //        case ActionType.graphicalAction:
        //            if (this is IGraphicalAction)
        //                return true;
        //            break;
        //        case ActionType.forceSaveAction:
        //            if (this is IToBeSavedAction)
        //                return true;
        //            break;
        //        case ActionType.forceRefreshScheduleAction:
        //            if (this is IForceRefreshScheduleAction)
        //                return true;
        //            break;
        //        case ActionType.treepropagatingAction:
        //            if (this is ITreePropagatingAction)
        //                return true;
        //            break;
        //        case ActionType.propagateEditorActionToTree:
        //            if (this is IEditorPropagatingActionToTree)
        //                return true;
        //            break;
        //    }
        //    return false;
        //}

        //#endregion
        protected Action(IUndoRedoStack stack, IUndoable owner) : base(stack, owner)
        {
        }

        protected Action(IUndoable owner) : base(owner)
        {
        }
        public override void finalize()
        {
        }
    }

    public class PropertyChangedAction : Action
    {
        protected object newValue;
        protected object oldValue;
        protected string propertyName;
        protected object ownerObject;

        public PropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner)
        {
            this.propertyName = propertyName;
            this.oldValue = oldValue;
            this.newValue = newValue;
        }

        public PropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner)
        {
            this.propertyName = propertyName;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.ownerObject = ownerObject;
        }


        public override string Description
        {
            get
            {
                string oldValStr = "";
                string newValStr = "";
                if (oldValue != null)
                    oldValStr = oldValue.ToString();
                if (newValue != null)
                    newValStr = newValue.ToString();
                return "Property \"" + propertyName + "\" Changed: OldValue=" + oldValStr + "; NewValue=" + newValStr;
            }
        }

        public override bool Equals(object obj)
        {
            if (!(obj is PropertyChangedAction))
                return false;
            var inAction = (PropertyChangedAction)obj;
            return
                propertyName.Equals(inAction.propertyName) && oldValue.Equals(inAction.oldValue) &&
                newValue.Equals(inAction.newValue);
        }

        public override void Undo()
        {
            PropertyDescriptorCollection c = TypeDescriptor.GetProperties(ownerObject.GetType());
            PropertyDescriptor propertyDescriptor = c.Find(propertyName, false);
            propertyDescriptor.SetValue(ownerObject, oldValue);
        }

        public override void Redo()
        {
            PropertyDescriptorCollection c = TypeDescriptor.GetProperties(ownerObject.GetType());
            PropertyDescriptor propertyDescriptor = c.Find(propertyName, false);
            propertyDescriptor.SetValue(ownerObject, newValue);
        }

#if TestScript
        public override ScriptObject GetScriptObj()
        {
            //if (newValue != oldValue)
            {
                var scriptObject = new ChangePropertyScriptObject(ownerObject, newValue, propertyName);
                scriptObject.ScriptActionType = ScriptActionType.ChangeProperty;
                return scriptObject;
            }
            return null;
        }
#endif
    }

    public class LogicalPropertyChangedAction : PropertyChangedAction, ILogicalAction
    {
        public LogicalPropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public LogicalPropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner, ownerObject, propertyName, oldValue, newValue)
        {
        }
    }

    public class GraphicalPropertyChangedAction : PropertyChangedAction, IGraphicalAction
    {
        public GraphicalPropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public GraphicalPropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner, ownerObject, propertyName, oldValue, newValue)
        {
        }
    }

    public class VariablePropertyChangedAction : PropertyChangedAction, IVariableAction
    {
        public VariablePropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public VariablePropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner, ownerObject, propertyName, oldValue, newValue)
        {
        }
    }

    public class LogicalVariablePropertyChangedAction : LogicalPropertyChangedAction, IVariableAction
    {
        public LogicalVariablePropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public LogicalVariablePropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner,ownerObject, propertyName, oldValue, newValue)
        {
        }
    }

    public class GraphicalLogicalVariablePropertyChangedAction : LogicalVariablePropertyChangedAction, IGraphicalAction
    {
        public GraphicalLogicalVariablePropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public GraphicalLogicalVariablePropertyChangedAction(IUndoable owner, object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner,ownerObject, propertyName, oldValue, newValue)
        {
        }
    }

    public class GraphicalLogicalPropertyChangedAction : LogicalVariablePropertyChangedAction, IGraphicalAction
    {
        public GraphicalLogicalPropertyChangedAction(IUndoable owner, string propertyName, object oldValue, object newValue)
            : base(owner, propertyName, oldValue, newValue)
        {
        }

        public GraphicalLogicalPropertyChangedAction(IUndoable owner,object ownerObject, string propertyName, object oldValue, object newValue)
            : base(owner,ownerObject, propertyName, oldValue, newValue)
        {
        }
    }


    public class WatchPropertyChangedAction : Action
    {
        protected TreeListViewLabelEditEventArgs eventArgs;
        //protected string fieldName;
        //protected bool isField;
        //protected string newValue;
        //protected string oldValue;
        //protected string typeName;
        //protected VariableBase variable;
        WatchChangeAction WatchChangeAction
        {
            get;
            set;

        }
        private string watchName;

        public WatchPropertyChangedAction(string watchName, WatchChangeAction v, IUndoable owner,
            /*string typeName,*/ TreeListViewLabelEditEventArgs eventArgs)
            : base(owner)
        {
            WatchChangeAction = v;
            //oldValue = v.OldValue;
            //newValue = v.newValue;
            //this.fieldName = fieldName;
            //this.typeName = typeName;
            //this.isField = isField;
            this.eventArgs = eventArgs;
            //this.variable = v.Variable;
            this.watchName = watchName;
        }

        public override string Description
        {
            get
            {
                return WatchChangeAction.Description;
            }
        }

        public override void Undo()
        {
          
        }

        public override void Redo()
        {
            
        }

        public override string ToString()
        {
            return Description;
        }

       

#if TestScript
        public override ScriptObject GetScriptObj()
        {
            var fieldName = "";
            var parameterType = WatchParameterType.Simple;
            
            if (WatchChangeAction is WatchStructVariableChangeValue)
            {
                fieldName = (WatchChangeAction as WatchStructVariableChangeValue).FieldName;
                parameterType = WatchParameterType.Struct;
            }
            if (WatchChangeAction is WatchArrayVariableChangeValue)
            {
                fieldName = (WatchChangeAction as WatchArrayVariableChangeValue).CellIndex.ToString();
                parameterType = WatchParameterType.Array;
            }
            FbdFunctionFunctionBlockBase obj = null;
            if (WatchChangeAction.Variable != null && WatchChangeAction.Variable.VariableManager != null && WatchChangeAction.Variable.VariableManager.ContainerFBInstance != null)
                obj = WatchChangeAction.Variable.VariableManager.ContainerFBInstance.RootFB;

            var scriptObject = new WatchPropertyScriptObject(obj, WatchChangeAction.NewValue, WatchChangeAction.Variable.Name, fieldName);
            scriptObject.WatchParameterType = parameterType;
            scriptObject.ScriptActionType = ScriptActionType.ChangeWatchProperty;
            return scriptObject;

        }
#endif
        
    }


    /// <summary>
    /// 
    /// </summary>
    public class GoChangedAction : Action, ILogicalAction, IVariableAction, IGraphicalAction
    {
        private string propertyName;

        public GoChangedAction(IUndoable owner, string propertyName)
            : base(owner)
        {
            this.propertyName = propertyName;
        }

        public override string Description
        {
            get { return "Property \"" + propertyName + "\" Changed"; }
        }

        public override void Undo()
        {
            owner.Undo();
            //((IPage)owner).UndoBase();
        }

        public override void Redo()
        {
            owner.Redo();
            //((IPage)owner).RedoBase();
        }
    }

    public class GoInsertElementAction : Action, ILogicalAction, IVariableAction
    {
        private GoFbdElement addedElement;
        private int index;

        public GoInsertElementAction(GoFbdEditorBase owner, GoFbdElement addedElement, int index)
            : base(owner)
        {
            this.addedElement = addedElement;
            this.index = index;
        }

        public override string Description
        {
            get { return "Element " + addedElement.FbdElement.TypeName + " Inserted"; }
        }

        public override void Undo()
        {
            addedElement.RemoveAt(index);
        }

        public override void Redo()
        {
            addedElement.GoFbdEditor.AddElement(addedElement);
        }
    }

    public class GoFBDDeleteElementAction : Action, ILogicalAction, IVariableAction
    {
        private GoFbdElement deletedElement;

        public GoFBDDeleteElementAction(GoFbdEditorBase owner, GoFbdElement deletedElement)
            : base(owner)
        {
            this.deletedElement = deletedElement;
        }

        public override string Description
        {
            get { return "Element " + deletedElement.FbdElement.TypeName + "Deleted"; }
        }

        public override void Undo()
        {
            deletedElement.GoFbdEditor.AddElement(deletedElement);
        }

        public override void Redo()
        {
            deletedElement.Remove();
        }
    }



    public class DependentUndoRedoAction : SingleUndoRedoAction
    {

       
        public IUndoable RelatedEditor;
        public IUndoRedoAction UndoRedoAction;
        public DependentUndoRedoAction(IUndoable owner, IUndoable relatedEditor, IUndoRedoAction undoRedoAction)
            : base(owner)
        {
            RelatedEditor = relatedEditor;
            UndoRedoAction = undoRedoAction;
        }

        public override void SetOwnerToNull()
        {
            RelatedEditor = null;
            base.SetOwnerToNull();
        }

        //public override bool IsDependent
        //{
        //    get
        //    {
        //        if (UndoRedoAction is SingleUndoRedoAction)
        //            return (UndoRedoAction as SingleUndoRedoAction).IsDependent;
        //        return base.IsDependent;
        //    }
        //}

        public override string Description
        {
            get
            {
                return string.Format("'Dependent UndoRedo Action ==> {0}'", UndoRedoAction.Description);
            }
        }
     
        public override bool CanUndoRedoAction
        {
            get
            {
                if (RelatedEditor != null && RelatedEditor.UndoManager != null)
                {
                    var lastAction = RelatedEditor.UndoManager.GetCurrentAction();
                    if (/*lastAction != null &&*/ UndoRedoAction != lastAction)
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        public override bool CanDiscardChanges
        {
            get
            {
                if(RelatedEditor != owner)
                    return false;
                return true;
            }
        }


       

        public override void Undo()
        {
            try
            {
                RelatedEditor.UndoManager.Undo();
                if (owner != null)
                    MainManager.Instance.SetCurFocusedUndoableTo(owner); 
                if(RelatedEditor is GoFbdEditorBase)
                {
                    var rEditorPou = (RelatedEditor as GoFbdEditorBase).Body.PouBase.PouFarinehType;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("Undo Dependent Action:", e);
            }
        }

        public override void Redo()
        {
            try
            {
                RelatedEditor.UndoManager.Redo();
                if (owner != null)
                    MainManager.Instance.SetCurFocusedUndoableTo(owner);
                if (RelatedEditor is GoFbdEditorBase)
                {
                    var rEditorPou = (RelatedEditor as GoFbdEditorBase).Body.PouBase.PouFarinehType;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("Redo Dependent Action:", e);
            }
        }

        public override void finalize()
        {
        }

     
    }

  
    public class DeviceDeleteAction: SingleUndoRedoAction , ILogicalAction
    {
        DeviceFarinehType DeviceFarinehType { get; set; }
        private List<FbdFunctionBlock> _fbdFunctionBlocks;
        public DeviceDeleteAction (IUndoable owner, DeviceFarinehType deviceScheduleControl):base(owner)
        {
            _fbdFunctionBlocks = new List<FbdFunctionBlock>();
            DeviceFarinehType = deviceScheduleControl;
        }

        public void AddUnDeployedFbdFunctionBlock(FbdFunctionBlock fbdFunctionBlock)
        {
            _fbdFunctionBlocks.Add(fbdFunctionBlock);
        }

        public override void Undo()
        {
            foreach (FbdFunctionBlock fbdFunctionBlock in _fbdFunctionBlocks)
            {
                fbdFunctionBlock.DeployedOnDeviceInteractive = DeviceFarinehType;
            }
           
        }
        public override void Redo()
        {
            foreach (FbdFunctionBlock fbdFunctionBlock in _fbdFunctionBlocks)
            {
                fbdFunctionBlock.DeployedOnDeviceInteractive = null;
            }
           
        }

        public override void finalize()
        {
        }

    }


    //public class AddVersionVariableAction : VariableAction
    //{
    //    private SFCAction action;
    //    public AddVersionVariableAction(object owner, SFCAction action)
    //        : base(owner)
    //    {
    //        this.action = action;
    //    }

    //    public override string Description
    //    {
    //        get { return "Version variable added"; }
    //    }

    //    public override void Undo()
    //    {
    //        ((ActionCollection)owner).Remove(action, false);
    //    }

    //    public override void Redo()
    //    {
    //        ((ActionCollection)owner).Add(action, false);
    //    }

    //    public override void finalize()
    //    {
    //    }
    //}

    //public class RemoveVersionVariableAction : VariableAction
    //{
    //    private SFCAction action;
    //    public RemoveVersionVariableAction(object owner, SFCAction action)
    //        : base(owner)
    //    {
    //        this.action = action;
    //    }

    //    public override string Description
    //    {
    //        get { return "Version variable removed"; }
    //    }

    //    public override void Undo()
    //    {
    //        ((ActionCollection)owner).Add(action, false);
    //    }

    //    public override void Redo()
    //    {
    //        ((ActionCollection)owner).Remove(action, false);
    //    }

    //    public override void finalize()
    //    {
    //    }
    //}

}
