using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer.Save;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.UndoRedo;
using SFCAction = DXS.PCE.DataTypes.SFCAction;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal abstract class Standard1131BodyFarinehType : FarinehType
    {
        private readonly bool isAction;
        protected SFCAction actionBody;
        protected Transition transitionBody;

        public Standard1131BodyFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
                isAction = node.Parent.Tag is ActionList;
        }

        public Transition TransitionBody
        {
            get { return transitionBody; }
        }

        public SFCAction ActionBody
        {
            get { return actionBody; }
        }

        public PouFarinehType ContainerFarinehType
        {
            get
            {
                PouFarinehType res = null;
                try
                {
                    if (Node != null && Node.Parent != null && Node.Parent.Parent != null)
                        res = (PouFarinehType)Node.Parent.Parent.Tag;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }
        }

        protected Body Body
        {
            get
            {
                if (IsAction() && actionBody != null)
                    return actionBody.Body;
                if (IsTransition() && transitionBody != null)
                    return transitionBody.Body;
                return null;
            }
        }

        public bool IsTransition()
        {
            if (node == null || node.Parent == null || node.Parent.Tag == null)
                return false;

            return node.Parent.Tag is TransitionList;
        }

        public bool IsAction()
        {
            return isAction;
        }

        public PouBase GetContainerPou()
        {
            return ((SfcUnit)node.Parent.Parent.Tag).Pou;
        }

        public override void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeAdd(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
                if (args.Action == XmlTreeViewActionType.AddDragDropCopy
                    || args.Action == XmlTreeViewActionType.AddDragDropMove)
                {
                    if (((Standard1131BodyFarinehType)args.DraggedNode.Tag).IsAction()
                        && args.TargetNode.Tag is TransitionList)
                    {
                        DialogManager.ShowError("Actions of an SFCUnit cannot be dragged on its transitions.");
                        args.Cancel = true;
                        return;
                    }
                    else if (((Standard1131BodyFarinehType)args.DraggedNode.Tag).IsTransition()
                             && args.TargetNode.Tag is ActionList)
                    {
                        DialogManager.ShowError("Transitions of an SFCUnit cannot be dragged on its actions.");
                        args.Cancel = true;
                        return;
                    }
                }
                if (args.Action == XmlTreeViewActionType.AddInteractive
                    || args.Action == XmlTreeViewActionType.AddDragDropCopy)
                {
                    PouBase containerPou = ((PouFarinehType)args.ParentNode.Parent.Tag).Pou;
                    if (args.ParentNode.Tag is TransitionList)
                    {
                        foreach (Transition transition in containerPou.Transitions)
                        {
                            if (transition.Name == args.NameOfNodeToBeAdded)
                            {
                                DialogManager.ShowError(
                                    string.Format(
                                        "A transition with name '{0}' already exists in transition list of '{1}'.",
                                        args.NewLabel, ((FarinehType)node.Parent.Parent.Tag).NodeName));
                                args.Cancel = true;
                                return;
                            }
                        }
                    }
                    else if (args.ParentNode.Tag is ActionList)
                    {
                        foreach (SFCAction action in containerPou.Actions)
                        {
                            if (action.Name == args.NameOfNodeToBeAdded)
                            {
                                DialogManager.ShowError(
                                    string.Format("An action with name '{0}' already exists in action list of '{1}'.",
                                                  args.NewLabel, ((FarinehType)node.Parent.Parent.Tag).NodeName));
                                args.Cancel = true;
                                return;
                            }
                        }
                    }
                }
                if (args.Action == XmlTreeViewActionType.AddInteractive)
                {
                    //bool success = ((PouFarinehType)args.ParentNode.Parent.Tag).PouVCItem.LockItem(LockType.Edit);
                    //if (!success)
                    //{
                    //    args.Cancel = true;
                    //    return;
                    //}
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    PouBase containerPou = GetContainerPou();
                    if (IsTransition())
                    {
                        if (transitionBody == null)
                        {
                            string transitionName = containerPou.GetTransitionName("Transition");
                            var transition = new Transition(transitionName, null, containerPou.VariableManager);
                            transition.Body = Body.CreateBody(transition, GetBodyType(), transition.VariableManager);
                            containerPou.Transitions.Add(transition);
                            transitionBody = transition;

                            //var relatedVar = transition.VariableManager.FindVariable(transition.Name);
                            //if (relatedVar != null)
                            //    relatedVar.Browsable = false;

                            NameAndNodeText = transitionName;
                        }
                        else if (!containerPou.Transitions.Contains(transitionBody))
                        {
                            containerPou.Transitions.Add(transitionBody);
                        }
                        MainManager.Instance.RefreshVariableBrowser();
                    }
                    else if (IsAction())
                    {
                        if (actionBody == null)
                        {
                            string actionName = containerPou.GetActionName("Action");
                            var action = new SFCAction(actionName, null, containerPou);
                            action.Body = Body.CreateBody(action, GetBodyType(), action.VariableManager);
                            //Omitting this setter prevents the related variable to be added to localVars
                            action.Name = action.Name;

                            var relatedVar = action.VariableManager.FindVariable(action.Name);
                            if (relatedVar != null)
                                relatedVar.Browsable = false;

                            containerPou.Actions.Add(action);
                            //VarCollection varList = action.VariableManager.LocalVars;
                            //Variable var = new Variable(varList, action.Name, "__Action");
                            //action.VariableManager.LocalVars.Add(var);
                            actionBody = action;
                            NameAndNodeText = actionName;
                        }
                        else if (!containerPou.Actions.Contains(actionBody))
                        {
                            containerPou.Actions.Add(actionBody);
                        }
                        MainManager.Instance.RefreshVariableBrowser();
                    }
                }
                else if (args.ActionType == XmlTreeViewActionType.AddExternal
                         || args.ActionType == XmlTreeViewActionType.AddDragDropCopy)
                {
                    PouBase containerPou = GetContainerPou();
                    if (IsTransition())
                    {
                        transitionBody = containerPou.Transitions.getTransitionByName(node.Text);
                    }
                    else if (IsAction())
                    {
                        actionBody = containerPou.Actions.getActionByName(node.Text);
                    }
                }
                //if (args.Action == XmlTreeViewAction.AddInteractive && MainManager.FileAccessor != null)
                //{
                //    //ContainerFarinehType.PouVCItem.CheckOut(true, true);
                //}
                if (args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    var pouEditSaveAction = new PouEditSaveAction((PouFarinehType)Node.Parent.Parent.Tag);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(pouEditSaveAction);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                PouBase containerPou = GetContainerPou();
                if (!NodeNameIsValid(args))
                {
                    DialogManager.ShowError(
                        string.Format("'{0}' is not a valid name.", args.NewLabel));
                    args.Cancel = true;
                    return;
                }

                if (IsTransition())
                {
                    if (transitionBody.Name != args.NewLabel)
                    {
                        if (containerPou.VariableManager.getVariableByName(args.NewLabel) != null ||
                            containerPou.Body.IdentifierExists(args.NewLabel))
                        {
                            DialogManager.ShowError(
                                string.Format(
                                    "A transition with name '{0}' already exists in transition list of '{1}'.",
                                    args.NewLabel, ((FarinehType)node.Parent.Parent.Tag).NodeName));
                            args.Cancel = true;
                            return;
                        }
                    }
                }
                else if (IsAction())
                {
                    if (actionBody.Name != args.NewLabel)
                    {
                        if (containerPou.VariableManager.getVariableByName(args.NewLabel) != null ||
                            containerPou.Body.IdentifierExists(args.NewLabel))
                        {
                            DialogManager.ShowError(
                                string.Format("An action with name '{0}' already exists in action list of '{1}'.",
                                              args.NewLabel, ((FarinehType)node.Parent.Parent.Tag).NodeName));
                            args.Cancel = true;
                            return;
                        }
                    }
                }
                //bool success = ContainerFarinehType.PouVCItem.LockItem(LockType.Edit);
                //if (!success)
                //{
                //    args.Cancel = true;
                //    return;
                //}
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
     
        private bool NodeNameIsValid(XmlTreeViewBeforeDoAction args)
        {
            string additionalInfo = "";
            var isValidUnreservedName = NameValidityChecker.IsValidUnreservedName(args.NewLabel, null, StructureType.TreeNode,out additionalInfo);
            var alreadyInTree = MainManager.Instance.ProjectExplorerTree.XmlTreeView.NameManager.ElementNameExists(
                NamingElementType.TreeNode, args.NewLabel);

            var pou = GetContainerPou();
            var isVariableName = false;
            if (pou.NameManager is FFBNameManager)
            {
                var found = pou.NameManager.GetElement(args.NewLabel);
                if (found != null && found is Variable)
                    isVariableName = true;

            }
            //todo: No sfc element name
            return isValidUnreservedName || alreadyInTree || isVariableName;
        }

        public override void DoAfterRename(XmlTreeViewAfterDoAction args)
        {
            try
            {
                if (IsTransition())
                {
                    transitionBody.Name = node.Text;
                    foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                    {
                        if (pou.Body != null && pou.Body is BodySFC)
                        {
                            ((BodySFC)pou.Body).RenameTransitionInstances(args.PreviousLabel, args.RenamedNode.Text);
                        }
                    }
                }
                else if (IsAction())
                {
                    actionBody.Name = node.Text;
                    foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                    {
                        if (pou.Body != null && pou.Body is BodySFC)
                        {
                            ((BodySFC)pou.Body).RenameActionInstances(args.PreviousLabel, args.RenamedNode.Text);
                        }
                    }
                }
                //if (MainManager.FileAccessor != null)
                //{
                //    ContainerFarinehType.PouVCItem.CheckOut(true, true);
                //}
                var pouEditSaveAction = new PouEditSaveAction((PouFarinehType)Node.Parent.Parent.Tag);
                MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(pouEditSaveAction);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeDelete(args);
            var pou = GetContainerPou();
            if (IsTransition() && pou != null)
            {
                Transition transition = pou.Transitions.getTransitionByName(node.Text);
                transition.Name = null;
                if (args.CompositeAction != null)
                    args.CompositeAction.AddAction(new PropertyChangedAction(null, "Condition", node.Text, "true"));
            }
            else if (IsAction() && pou != null)
            {
                SFCAction action = pou.Actions.getActionByName(node.Text);
                action.Name = null;
            }

            try
            {
                if (args.Cancel)
                {
                    return;
                }              
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterDelete( XmlTreeViewAfterDoAction args)
        {
            try
            {
                PouBase containerPou = ((SfcUnit)args.ParentBeforeDelete.Parent.Tag).Pou;
                if (args.ParentBeforeDelete.Tag is TransitionList)
                {
                    transitionBody.RemoveVariableLocalVars();
                    transitionBody.RemoveVersionVariableLocalVars(transitionBody.VersionVarName);
                    containerPou.Transitions.Remove(transitionBody);
                    foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                    {
                        if (pou.Body != null && pou.Body is BodySFC)
                        {
                            ((BodySFC)pou.Body).DeleteTransitionInstances(transitionBody.Name);
                        }
                    }
                    MainManager.Instance.RefreshVariableBrowser();
                }
                else if (args.ParentBeforeDelete.Tag is ActionList)
                {
                    actionBody.RemoveVariableLocalVars();
                    actionBody.RemoveVersionVariableLocalVars(actionBody.VersionVarName);
                    containerPou.Actions.Remove(actionBody);
                    foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
                    {
                        if (pou.Body != null && pou.Body is BodySFC)
                        {
                            ((BodySFC)pou.Body).DeleteActionInstances(actionBody.Name);
                        }
                    }
                    MainManager.Instance.RefreshVariableBrowser();
                }
                //if (MainManager.FileAccessor != null)
                //{
                //    ((PouFarinehType)args.ParentBeforeDelete.Parent.Tag).PouVCItem.CheckOut(true, true);
                //}
                var pouEditSaveAction =
                    new PouEditSaveAction((PouFarinehType)args.ParentBeforeDelete.Parent.Tag);
                MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(pouEditSaveAction);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public static string GetStandard1131BodyTypeName(BodyTypeEnum bodyType)
        {
            switch (bodyType)
            {
                case BodyTypeEnum.ST:
                    return "ST-body";
                case BodyTypeEnum.Ladder:
                    return "LD-body";
                case BodyTypeEnum.IL:
                    return "IL-body";
                case BodyTypeEnum.FBD:
                    return "FBD-body";
                default:
                    throw new DataException("Body name is not supported.");
            }
        }

        protected abstract BodyTypeEnum GetBodyType();

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                return new List<FarinehType> { this };
            }
        }

        public override Page GetPage()
        {
            if (Body == null)
                return null;

            return Body.GetPage();
        }


    }
}
