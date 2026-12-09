using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;
using DXS.PCE.VariableBrowser.VariableType;
using DXS.PCE.VariableManagement;
using DXS.PCE.ControlLibrary.XmlTreeView;

namespace DXS.PCE.VariableBrowser
{
    public partial class VariableTree : UserControl, IUndoable
    {
        private IUndoable curRelatedEditor;
        private TreeNode editingNode;
        private VariableManager variableManager;
        private List<VariableTreeNode> copiedVariables;

        private ToolTip treeViewToolTip = new ToolTip();

        public ToolTip TreeViewToolTip
        {
            get
            {
                return treeViewToolTip;
            }
            set
            {
                treeViewToolTip = value;
            }
        }

        public VariableTree()
        {
            InitializeComponent();
            Enter += FocusEnterd;
            Leave += FocusLeft;
        }

        public bool HasPasteElements
        {
            get
            {
                return copiedVariables != null && copiedVariables.Count > 0;
            }
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public DXS.PCE.ControlLibrary.XmlTreeView.MultiSelectTreeview TreeView
        {
            get { return variablesTree; }
        }

        public bool RelatedEditorReadOnly
        {
            get
            {
                try
                {
                    if (variableManager != null && variableManager.Pou != null && variableManager.Pou.PouFarinehType != null)
                        return (false);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return false;
            }
        }

        #region UndoRedo

        public bool Active
        {
            get { return UndoManager != null ? UndoManager.Active : false; }
            set
            {
                if (UndoManager != null)
                    UndoManager.Active = value;
            }
        }

        public void Undo()
        {
            NextUndo();
        }

        public void Redo()
        {
            NextRedo();
        }

        public void NextUndo()
        {
            UndoManager.Undo();
        }

        public void NextRedo()
        {
            UndoManager.Redo();
        }

        #endregion

        #region IUndoable Members

        public IUndoRedoStack UndoManager
        {
            get
            {
                if (curRelatedEditor != null)
                    return curRelatedEditor.UndoManager;
                return null;
            }
            set { }
        }

        public XmlTreeSelectedNodeCollection SelectedNodes
        {
            get { return variablesTree.SelectedNodes; }
        }

        public void PushAction(IUndoRedoAction action)
        {
            if (UndoManager != null)
            {
                UndoManager.PushAction(action);
#if TestScript
                UndoRedo.ScriptEditor.EditorScriptManager.Instance.AddScriptObject(action, this);
#endif
            }
        }

        #endregion

        private void FocusEnterd(object sender, EventArgs e)
        {
            if (VariableManager != null && VariableManager.Pou != null)
            {
                PouBase relatedPou = VariableManager.Pou;
                if (relatedPou.Body.GetPage().Editor != null)
                {
                    var relatedEditor = VariableManager.Pou.Body.GetPage().Editor;
                    if (relatedEditor != null)
                    {
                        MainManager.Instance.SetCurFocusedUndoableTo(relatedEditor);
                        curRelatedEditor = relatedEditor;
                    }
                }
            }
        }

        private static void FocusLeft(object sender, EventArgs e)
        {
            MainManager.Instance.ClearCurFocusedUndoable();
        }

        public void ShowVariable(Variable var)
        {
            //foreach(VariableTreeNode varTreeNode in 
        }
        public VariableTreeNode InputVariables
        {
            get;
            private set;
        }
        public VariableTreeNode LocalVariables
        {
            get;
            private set;
        }
        public VariableTreeNode OutputVariables
        {
            get;
            private set;
        }
        public VariableTreeNode DataVariables
        {
            get;
            private set;
        }
        public VariableTreeNode ExternalVariables
        {
            get;
            private set;
        }

        public void FillTree(VariableManager varManager, bool allow)
        {
            variablesTree.Nodes.Clear();
            if (allow)
            {
                var readOnlyVariablesForPS = RelatedEditorReadOnly;

                variablesTree.BeginUpdate();

                var variables = AddVariableTreeNode(VariableTreeActions.AddLoad,
                                                                 "DXS.PCE.VariableBrowser.VariableType.Variables",
                                                                 "Variables", 0, null, null, false, false, false);
                InputVariables =
                    AddVariableTreeNode(VariableTreeActions.AddLoad,
                                        "DXS.PCE.VariableBrowser.VariableType.InputVariables", "Input Variables", 1,
                                        null, variables, false, false, false);
                OutputVariables =
                    AddVariableTreeNode(VariableTreeActions.AddLoad,
                                        "DXS.PCE.VariableBrowser.VariableType.OutputVariables", "Output Variables",
                                        2,
                                        null, variables, false, false, false);

                LocalVariables =
                    AddVariableTreeNode(VariableTreeActions.AddLoad,
                                        "DXS.PCE.VariableBrowser.VariableType.LocalVariables", "Local Variables", 4,
                                        null, variables, false, false, false);

               
                
                
                    ExternalVariables = AddVariableTreeNode(VariableTreeActions.AddLoad,
                                                           "DXS.PCE.VariableBrowser.VariableType.ExternalVariables", "External Variables", 5,
                                                           null, variables, false, false, false);
               
               


                foreach (VariableBase v in varManager.InputVars)
                    if (v.Browsable)
                    {
                        AddVariableTreeNode(VariableTreeActions.AddLoad,
                                            "DXS.PCE.VariableBrowser.VariableType.InputVariable",
                                            v.Name, 7, v,
                                            InputVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS),
                                            false);
                    }
                foreach (VariableBase v in varManager.OutputVars)
                    if (v.Browsable)
                    {
                        AddVariableTreeNode(VariableTreeActions.AddLoad,
                                            "DXS.PCE.VariableBrowser.VariableType.OutputVariable",
                                            v.Name, 7, v,
                                            OutputVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS), false);
                    }

                foreach (VariableBase v in varManager.LocalVars)
                    if (v.Browsable)
                    {
                        AddVariableTreeNode(VariableTreeActions.AddLoad,
                                            "DXS.PCE.VariableBrowser.VariableType.LocalVariable",
                                            v.Name, 7, v,
                                            LocalVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS), false);
                    }

                foreach (VariableBase v in varManager.ImplicitLocalVars)
                    if (v.Browsable)
                    {
                        AddVariableTreeNode(VariableTreeActions.AddLoad,
                                            "DXS.PCE.VariableBrowser.VariableType.LocalVariable",
                                            v.Name, 7, v,
                                            LocalVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS), false);
                    }

                foreach (VariableBase v in varManager.ExternalVars)
                    if (v.Browsable)
                    {
                        AddVariableTreeNode(VariableTreeActions.AddLoad,
                                            "DXS.PCE.VariableBrowser.VariableType.ExternalVariable",
                                            v.Name, 7, v,
                                            ExternalVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS), false);
                    }

                if (DataVariables != null)
                    foreach (VariableBase v in varManager.DataVars)
                        if (v.Browsable)
                        {
                            AddVariableTreeNode(VariableTreeActions.AddLoad,
                                                "DXS.PCE.VariableBrowser.VariableType.DataVariable",
                                                v.Name, 7, v,
                                               DataVariables, (v.Editable && !readOnlyVariablesForPS), (v.Editable && !readOnlyVariablesForPS), false);
                        }

                //foreach (VariableBase v in varManager.TempVars)
                //{
                //    AddVariableTreeNode(VariableTreeActions.AddLoad,
                //                        "DXS.PCE.VariableBrowser.VariableType.TempVariable",
                //                        v.Name, 7, v,
                //                        tempVariables, v.Editable, v.Editable, false);
                //}

                //foreach (VariableBase v in varManager.GlobalVars)
                //{
                //    AddVariableTreeNode(VariableTreeActions.AddLoad,
                //                        "DXS.PCE.VariableBrowser.VariableType.GlobalVariable",
                //                        v.Name, 7, v,
                //                        globalVariables, v.Editable, v.Editable, false);
                //}
                //for (int varIndex = 0; varIndex < GlobalVariableManager varManager.GVars.Count; varIndex++)
                //{
                //    AddVariableTreeNode(VariableTreeActions.AddLoad,
                //                        "DXS.PCE.VariableBrowser.VariableType.LocalVariable",
                //                        varManager.LocalVars[varIndex].Name, 7, varManager.LocalVars[varIndex],
                //                        localVariables, true, false);
                //}
                //for (int varIndex = 0; varIndex < varManager.ExternalVars.Count; varIndex++)
                //{
                //    AddVariableTreeNode(VariableTreeActions.AddLoad,
                //                        "DXS.PCE.VariableBrowser.VariableType.ExternalVariable",
                //                        varManager.ExternalVars[varIndex].Name, 7, varManager.ExternalVars[varIndex],
                //                        externalVariables, true, false);
                //}
                //for (int varIndex = 0; varIndex < varManager.AccessVars.Count; varIndex++)
                //{
                //    AddVariableTreeNode(VariableTreeActions.AddLoad,
                //                        "DXS.PCE.VariableBrowser.VariableType.AccessVariable",
                //                        varManager.AccessVars[varIndex].Name, 7, varManager.AccessVars[varIndex],
                //                        accessVariables, true, false);
                //}

                //Expanding all nodes but struct variables
                if (variablesTree.Nodes.Count > 0)
                {
                    variablesTree.Nodes[0].Expand();
                    foreach (TreeNode node in variablesTree.Nodes[0].Nodes)
                        node.Expand();
                }
                variablesTree.EndUpdate();
            }
        }

        public VariableTreeNode AddVariableTreeNode(VariableTreeActions action, string type, string text,
                                                    int imageIndex, object tag, VariableTreeNode parent, bool editable,
                                                    bool deletable,
                                                    bool undoRedoOption)
        {
            VariableTreeNode retVal = null;
            try
            {
                var compositeAction = new AddVariableCompositeAction();
                retVal = AddVariableTreeNode(action, type, text, imageIndex, tag, parent,
                                             editable, deletable, compositeAction);
                if (undoRedoOption)
                    PushAction(compositeAction);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return retVal;
        }

        public VariableTreeNode AddVariableTreeNode(VariableTreeActions action, string type, string text,
                                                    int imageIndex, object tag, VariableTreeNode parent, bool editable,
                                                    bool deletable,
                                                    AddVariableCompositeAction compositeAction)
        {
            VariableTreeNode addedNode = null;
            try
            {
                var cancelArgs = new VariableTreeCancelEventArgs(false, action, text, type, parent);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return null;
                }

                addedNode = new VariableTreeNode(type, text, imageIndex, editable, deletable) { Tag = tag };
                if (parent != null)
                {
                    parent.Nodes.Add(addedNode);
                }
                else
                {
                    variablesTree.Nodes.Add(addedNode);
                }

                if (tag is Variable)
                    RefreshNode((Variable)tag, addedNode);


                var args = new VariableTreeEventArgs(action, addedNode);


                VariableTreeAddAction addAction = (isGlobalVarRoot(parent))
                                                      ?
                                                          new GlobalVariableTreeAddAction(UndoManager, this, addedNode,
                                                                                          parent)
                                                      :
                                                          new VariableTreeAddAction(UndoManager, this, addedNode, parent);
                compositeAction.AddAction(addAction);
                OnAfterAdd(args, compositeAction);

                AddVariableToNameManager(args.AddedNode);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            return addedNode;
        }

        private void AddVariableToNameManager(TreeNode addedNode)
        {
            try
            {
                var varMgr = VariableManager;
                if (varMgr != null && varMgr.Pou != null && addedNode != null && addedNode.Tag is SingleVariable)
                {
                    var singleVar = (SingleVariable)addedNode.Tag;
                    varMgr.Pou.NameManager.AddElement(singleVar.Variable);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RefreshNode(VariableBase variable, VariableTreeNode relatedNode)
        {
            try
            {
                if (variable != null && variable.Type.SourceDT != null && variable.Type.SourceDT.GetLeafType().BaseType is Struct)
                {
                    var s = variable.Type.SourceDT.BaseType as Struct;
                    if (s != null)
                    {
                        relatedNode.Nodes.Clear();

                        foreach (VariableBase field in s.Fields)
                        {
                            string fieldData = BaseTypes.VariableClassToString(variable.VarClass) + "-" + relatedNode.Text + "." + field.Name;
                            const string fieldTypeStr = "DXS.PCE.VariableBrowser.VariableType.Field";
                            var fieldNode = new VariableTreeNode(fieldTypeStr, field.Name,
                                                                 10, relatedNode.Editable,
                                                                 relatedNode.Deletable);
                            if (relatedNode.TreeView == null)
                                return;

                            object svi = null;

#if !HISTT//2
                            var sv = variable.InitialValueObj as StructValue;
                            if (sv == null)
                            {
                                if (s.StructInitialization != null)
                                    variable.InitialValueObj = s.StructInitialization.Clone();
                                else
                                    variable.InitialValueObj = new StructValue(s);
                                sv = variable.InitialValueObj as StructValue;
                            }
                            svi = sv.StructValues[field.Name];
#endif
                            var fieldTag = new FieldTag(fieldData, new Field((VariableTree)relatedNode.TreeView.Parent, fieldNode, svi));

                            fieldNode.Tag = fieldTag;
                            relatedNode.Nodes.Add(fieldNode);
                            //todo
                        }
                    }
                }
                else
                {
                    relatedNode.Nodes.Clear();
                }
                if (relatedNode.TreeView != null)
                    relatedNode.TreeView.Refresh();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private IUndoRedoAction CreateUndoRedoAction(VariableTreeActions action, VariableTreeNode node,
                                                     VariableTreeNode moveSource, string previousName)
        {
            var parent = (VariableTreeNode)node.Parent;
            switch (action)
            {
                case VariableTreeActions.AddInteractive:
                case VariableTreeActions.AddDragDropCopy:
                case VariableTreeActions.AddExternal:
                    return (isGlobalVarRoot(parent))
                               ?
                                   new GlobalVariableTreeAddAction(UndoManager, this, node,
                                                                   (VariableTreeNode)node.Parent)
                               :
                                   new VariableTreeAddAction(UndoManager, this, node,
                                                             (VariableTreeNode)node.Parent);

                case VariableTreeActions.AddDragDropMove:
                    return
                        (isGlobalVarRoot(parent))
                            ? new GlobalVariableTreeMoveAction(UndoManager, this, node, moveSource)
                            : new VariableTreeMoveAction(UndoManager, this, node, moveSource);

                case VariableTreeActions.Delete:
                    return (isGlobalVarRoot(parent))
                               ?
                                   new GlobalVariableTreeDeleteAction(UndoManager, this, node,
                                                                      (VariableTreeNode)node.Parent)
                               :
                                   new VariableTreeDeleteAction(UndoManager, this, node,
                                                                (VariableTreeNode)node.Parent);

                case VariableTreeActions.Rename:
                    return
                        (isGlobalVarRoot(parent))
                            ? new GlobalVariableTreeRenameAction(UndoManager, this, node, previousName)
                            : new VariableTreeRenameAction(UndoManager, this, node, previousName);

                default:
                    return null;
            }
        }

        public void AddVariableTreeNode(VariableTreeNode child, VariableTreeNode parent, VariableTreeActions action,
                                        bool invokeBeforeAddListeners, bool undoRedoOption)
        {
            var compositeAction = new AddVariableCompositeAction();
            AddVariableTreeNode(child, parent, action, invokeBeforeAddListeners, compositeAction);
            if (undoRedoOption)
                PushAction(compositeAction);
        }

        public void AddVariableTreeNode(VariableTreeNode child, VariableTreeNode parent, VariableTreeActions action,
                                        bool invokeBeforeAddListeners, AddVariableCompositeAction composite)
        {
            if (child == null)
            {
                return;
            }

            if (invokeBeforeAddListeners)
            {
                var cancelArgs =
                    new VariableTreeCancelEventArgs(false, action, child.Text, child.ClassTypeName, parent);
                OnBeforeAdd(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return;
                }
            }

            if (parent == null)
            {
                variablesTree.Nodes.Add(child);
            }
            else
            {
                //don't replace it with parent.Nodes.Add(child), it will make some visual bugs for treeNodes
                var toBeAddedParent = getNodeByText(parent);
                if (toBeAddedParent != null)
                    toBeAddedParent.Nodes.Add(child);
            }

            var args = new VariableTreeEventArgs(action, child);

            OnAfterAdd(args, composite);
            VariableTreeAddAction addAction = (isGlobalVarRoot(parent))
                                                      ?
                                                          new GlobalVariableTreeAddAction(UndoManager, this, child,
                                                                                          parent)
                                                      :
                                                          new VariableTreeAddAction(UndoManager, this, child, parent);
            composite.AddAction(addAction);
            AddVariableToNameManager(child);
        }

        public void DeleteVariableTreeNodes(XmlTreeSelectedNodeCollection nodes, bool invokeBeforeDeleteListeners,
                                            bool undoRedoOption)
        {
            if (undoRedoOption)
            {
                string varNames = "\n";
                foreach (VariableTreeNode node in nodes)
                    if (node.Deletable)
                        varNames += node.Text + "\n";
                if (!string.IsNullOrEmpty(varNames.Trim()) &&
                    DialogManager.ShowQuestion("Are you sure you want to delete Variable(s): " + varNames, "Delete Confirmation") != DialogResult.Yes)
                    return;
            }
            var action = new DeleteVariableCompositeAction();
            foreach (VariableTreeNode node in nodes)
            {
                var tag = node.Tag;
                if (tag is SingleVariable && ((SingleVariable)tag).Variable.ReadOnly)
                    continue;

                if (node.Deletable)
                    DeleteVariableTreeNode(node, invokeBeforeDeleteListeners, undoRedoOption, action);
            }
            if (undoRedoOption)
                PushAction(action);
        }

        public void DeleteVariableTreeNode(VariableTreeNode node, bool invokeBeforeDeleteListeners, bool undoRedoOption, bool updateInternalProgress = true)
        {
              var action = new DeleteVariableCompositeAction();
            DeleteVariableTreeNode(node, invokeBeforeDeleteListeners, undoRedoOption, action, updateInternalProgress);
            if (undoRedoOption)
                PushAction(action);
        }
        public bool updateInternalProgress =true;
        public bool UpdateInternalProgress
        {
            get
            {
                return updateInternalProgress;
            }
            set
            {
                updateInternalProgress = value;
            }
        }
            
        public void DeleteVariableTreeNode(VariableTreeNode node, bool invokeBeforeDeleteListeners,
                                           bool undoRedoOption, DeleteVariableCompositeAction composite, bool updateInternalProgress = true)
        {
            if (node == null)
            {
                return;
            }
            if (!node.Deletable || node.Parent == null || node.Parent.Parent == null)
                return;

            var tag = node.Tag;
            if (tag is SingleVariable && ((SingleVariable)tag).Variable.ReadOnly)
                return;

            var parent = (VariableTreeNode)node.Parent;
            if (invokeBeforeDeleteListeners)
            {
                var cancelArgs =
                    new VariableTreeCancelEventArgs(false, VariableTreeActions.Delete, node);
                OnBeforeDelete(cancelArgs);
                if (cancelArgs.Cancel)
                {
                    return;
                }
            }

            var parentBeforeDelete = (VariableTreeNode)node.Parent;

            if (node.Parent == null)
            {
                variablesTree.Nodes.Remove(node);
            }
            else
            {
                //don't replace it with node.remove(), it will make some visual bugs for treeNodes
                var toBeRemoved = getNodeByText(node);
                if (toBeRemoved != null)
                    toBeRemoved.Remove();
            }

            var args = new VariableTreeEventArgs(VariableTreeActions.Delete, node);


            VariableTreeDeleteAction action = isGlobalVarRoot(parent)
                                                  ? new GlobalVariableTreeDeleteAction(UndoManager, this, node,
                                                                                       parentBeforeDelete)
                                                  : new VariableTreeDeleteAction(UndoManager, this, node,
                                                                                 parentBeforeDelete);

            composite.AddAction(action);
            if (args.Action == VariableTreeActions.Delete)
            {
                string newVarName = args.DeletedNode.Text;

                BlockDepository.PropagateRemoveVariableToBlocks(variableManager.Pou.Name, newVarName, composite,updateInternalProgress);
            }
            OnAfterDelete(args, composite);

            DeleteVariableFromNameManager(args.DeletedNode);
        }

        private void DeleteVariableFromNameManager(TreeNode deletedNode)
        {
            try
            {
                var varMgr = VariableManager;
                if (varMgr != null && varMgr.Pou != null && deletedNode != null &&
                    deletedNode.Tag is SingleVariable)
                {
                    var singleVar = (SingleVariable)deletedNode.Tag;
                    varMgr.Pou.NameManager.RemoveElement(singleVar.Variable);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private VariableTreeNode getNodeByText(TreeNode facsimile)
        {
            if (facsimile == null || variablesTree == null || variablesTree.Nodes.Count <= 0)
                return null;
            var path = new string[facsimile.Level + 1];
            var backwardCounter = path.Length - 1;
            path[backwardCounter--] = facsimile.Text;
            var dad = facsimile.Parent;
            while (dad != null && backwardCounter >= 0)
            {
                path[backwardCounter--] = dad.Text;
                dad = dad.Parent;
            }

            var root = variablesTree.Nodes[0];
            var i = 1;
            while (root != null && i < path.Length)
                root = getImmediateChildWithText(root, path[i++]);

            return (VariableTreeNode)root;
        }

        private VariableTreeNode getImmediateChildWithText(TreeNode parent, string childName)
        {
            if (parent == null)
                return null;

            foreach (VariableTreeNode child in parent.Nodes)
                if (string.Equals(child.Text, childName))
                    return child;
            return null;
        }

        public bool RenameVariableTreeNode(VariableTreeNode node, string newLabel, bool undoRedoOption)
        {
            if (!node.Editable)
                return false;

            var tag = node.Tag;
            if (tag is SingleVariable && ((SingleVariable)tag).Variable.ReadOnly)
                return false;

            var cancelEventArgs =
                new VariableTreeCancelEventArgs(false, VariableTreeActions.Rename,
                                                (VariableTreeNode)variablesTree.SelectedNode, newLabel);
            OnBeforeRename(cancelEventArgs);
            if (cancelEventArgs.Cancel)
            {
                return false;
            }
            string previousLabel = node.Text;
            node.Text = newLabel;
            var args = new VariableTreeEventArgs(VariableTreeActions.Rename, node, previousLabel);


            OnAfterRename(args);
            if (tag is SingleVariable)
                RefreshNode(((SingleVariable)tag).Variable, node);

            if (undoRedoOption)
            {
                IUndoRedoAction action = CreateUndoRedoAction(VariableTreeActions.Rename, node, null, previousLabel);
                //VariableTreeRenameAction action = new VariableTreeRenameAction(UndoManager, this, node, previousLabel);
                var compAction = new RenameVariableCompositeAction();
                compAction.AddAction(action); //    variableTreeNodeType.DoAfterAdd(sender, args);
                if (args.Action == VariableTreeActions.Rename)
                {
                    string newVarName = newLabel;
                    BlockDepository.PropagateRenameVariableToBlocks(variableManager.Pou.Name, previousLabel, newVarName,
                                                                    compAction);
                    PushAction(compAction);
                }
            }
            RenameTreeNodeInNameManager(args.RenamedNode, previousLabel);
            return true;
        }

        private void RenameTreeNodeInNameManager(TreeNode node, string oldName)
        {
            try
            {
                var varMgr = VariableManager;
                if (varMgr != null && varMgr.Pou != null && node != null && node.Tag is SingleVariable)
                {
                    var singleVar = (SingleVariable)node.Tag;
                    varMgr.Pou.NameManager.RenameElement(Naming.NamingElementType.Variable, oldName, node.Text, singleVar.Variable);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void OnBeforeAdd(VariableTreeCancelEventArgs args)
        {
            if (BeforeAddEvent != null)
            {
                BeforeAddEvent(this, args);
            }
        }

        private void OnAfterAdd(VariableTreeEventArgs args, CompositeUndoRedoAction compAction)
        {
            if (AfterAddEvent != null)
            {
                AfterAddEvent(this, args, compAction);
            }
        }

        private void OnBeforeDelete(VariableTreeCancelEventArgs args)
        {
            if (BeforeDeleteEvent != null)
            {
                BeforeDeleteEvent(this, args);
            }
        }

        private void OnAfterDelete(VariableTreeEventArgs args, CompositeUndoRedoAction compAction)
        {
            if (AfterDeleteEvent != null)
            {
                AfterDeleteEvent(this, args, compAction);
            }
        }

        public void OnBeforeRename(VariableTreeCancelEventArgs args)
        {
            if (BeforeRenameEvent != null)
            {
                BeforeRenameEvent(this, args);
            }
        }

        private void OnAfterRename(VariableTreeEventArgs args)
        {
            if (AfterRenameEvent != null)
            {
                AfterRenameEvent(this, args);
            }
        }

        private void OnAfterSelect(VariableTreeEventArgs args)
        {
            if (AfterSelectEvent != null)
            {
                AfterSelectEvent(this, args);
            }
        }

        public void Clear()
        {
            variablesTree.Nodes.Clear();
        }

        private static bool isGlobalVarRoot(TreeNode node)
        {
            return node != null && node.Text != null && node.Text.Equals("Global Variables");
        }

        #region Events

        #region Delegates

        public delegate void HandleAfterAdd(
            object sender, VariableTreeEventArgs args, CompositeUndoRedoAction compAction);

        public delegate void HandleAfterDelete(
            object sender, VariableTreeEventArgs args, CompositeUndoRedoAction compAction);

        public delegate void HandleAfterRename(object sender, VariableTreeEventArgs args);

        public delegate void HandleAfterSelect(object sender, VariableTreeEventArgs args);

        public delegate void HandleBeforeAdd(object sender, VariableTreeCancelEventArgs args);

        public delegate void HandleBeforeDelete(object sender, VariableTreeCancelEventArgs args);

        public delegate void HandleBeforeRename(object sender, VariableTreeCancelEventArgs args);

        #endregion

        public event HandleBeforeAdd BeforeAddEvent;

        public event HandleAfterAdd AfterAddEvent;

        public event HandleBeforeRename BeforeRenameEvent;

        public event HandleAfterRename AfterRenameEvent;

        public event HandleBeforeDelete BeforeDeleteEvent;

        public event HandleAfterDelete AfterDeleteEvent;

        public event HandleAfterSelect AfterSelectEvent;

        #endregion

        #region EventHandlers

        private bool firstSelect;

        private void variablesTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var node = (VariableTreeNode)e.Node;
            if (node != null)
            {
                if (node.Tag is SingleVariable)
                {
                    var args = new VariableTreeEventArgs(VariableTreeActions.Select, node);
                    OnAfterSelect(args);
                }
                else if (node.Tag is FieldTag)
                {
                    var fieldTag = node.Tag as FieldTag;
                    var fd = fieldTag.FieldData;
                    var args = new VariableTreeEventArgs(VariableTreeActions.Select, node);
                    OnAfterSelect(args);
                    //     MainManager.PropertyGrid.SelectedObject = null;
                }
            }
        }

        private void variablesTree_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (string.IsNullOrEmpty(e.Label) || e.Label.Trim() == variablesTree.SelectedNode.Text.Trim())
            {
                e.CancelEdit = true;
                variablesTree.LabelEdit = false;
                return;
            }
            bool success = RenameVariableTreeNode((VariableTreeNode)editingNode, e.Label, true);
            editingNode = null;
            variablesTree.LabelEdit = false;
            if (!success)
            {
                e.CancelEdit = true;
            }
        }

        private void variablesTree_MouseDown(object sender, MouseEventArgs e)
        {
            var node = (VariableTreeNode)variablesTree.GetNodeAt(e.X, e.Y);
            if (node == null)
                return;

            firstSelect = (node == variablesTree.SelectedNode) ? false : true;
            //variablesTree.SelectedNode = node;
            if (e.Button == MouseButtons.Left && !firstSelect && node.Editable)
            {
                variablesTree.LabelEdit = true;
                editingNode = variablesTree.SelectedNode;
            }
            if (e.Button == MouseButtons.Right)
            {
                {
                    VariableTreeNodeType tag = null;
                    if (node.Tag is VariableTreeNodeType)
                        tag = (VariableTreeNodeType)node.Tag;
                    else if (node.Tag is FieldTag)
                        tag = ((FieldTag)node.Tag).ParentNodeType;
                    if (tag != null)
                        ContextMenuStrip = tag.GetContextMenuStrip();
                    //todo
                }
            }
        }

        private void variablesTree_KeyDown(object sender, KeyEventArgs e)
        {
           

            if (e.KeyCode == Keys.Delete && variablesTree.SelectedNodes.Count > 0)
            {
                DeleteVariableTreeNodes(variablesTree.SelectedNodes, true, true);
            }
            else if (e.KeyCode == Keys.F2 && variablesTree.SelectedNode != null &&
                     ((VariableTreeNode)variablesTree.SelectedNode).Editable)
            {
                variablesTree.LabelEdit = true;
                variablesTree.SelectedNode.BeginEdit();
                editingNode = variablesTree.SelectedNode;
            }
            else if (e.KeyCode == Keys.Z && e.Control)
            {
                NextUndo();
            }
            else if (e.KeyCode == Keys.Y && e.Control)
            {
                NextRedo();
            }
        }

        private void variablesTree_ItemDrag(object sender, ItemDragEventArgs e)
        {
            if (SelectedNodes.Count > 1)
                DoDragDrop(SelectedNodes, DragDropEffects.Move);

            else if (e.Item is VariableTreeNode)
                DoDragDrop((e.Item as VariableTreeNode), DragDropEffects.Move);

            variablesTree.LabelEdit = false;
        }

        public void InputVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.InputVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //     DoOnChangeVariables();
        }
        private void DoOnChangeVariables()
        {
            VariableManager.Pou.UpdateRelativeIndexes();
        }

        public void OutputVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.OutputVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //    DoOnChangeVariables();
        }

        public void InoutVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.InoutVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //    DoOnChangeVariables();
        }

        public void LocalVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.LocalVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //   DoOnChangeVariables();
        }

        public void ExternalVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.ExternalVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //    DoOnChangeVariables();
        }

        public void DataVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.DataVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
            //    DoOnChangeVariables();
        }

        public void AccessVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.AccessVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
        }

        public void TempVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.TempVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
        }

        public void GlobalVariableAdd(object sender, EventArgs args)
        {
            AddVariableTreeNode(VariableTreeActions.AddInteractive,
                                "DXS.PCE.VariableBrowser.VariableType.GlobalVariable", "", 7, null,
                                (VariableTreeNode)variablesTree.SelectedNode, true, true, true);
        }

        public void VariableRename(object sender, EventArgs args)
        {
            if (variablesTree.SelectedNode != null)
            {
                variablesTree.LabelEdit = true;
                variablesTree.SelectedNode.BeginEdit();
                editingNode = variablesTree.SelectedNode;
            }
            //     DoOnChangeVariables();
        }

        public void VariableDelete(object sender, EventArgs args)
        {
            if (variablesTree.SelectedNodes.Count > 0)
            {
                if (DialogManager.ShowQuestion(this.variableManager.POUName+": Are you sure you want to delete "+ variablesTree.SelectedNodes.Count + " Variable(s)?" , "Delete Variables Confirmation") != DialogResult.Yes)
                    return;

                UpdateInternalProgress = false;
                var count = BlockDepository.Instance.UserDefinedPous.Count;
              
                count *= variablesTree.SelectedNodes.Count;
                BlockDepository.PropagateProgressManager.SetMainProgress(count);
                foreach (VariableTreeNode vtn in variablesTree.SelectedNodes)
                {
                    DeleteVariableTreeNode(vtn, true, true,false);
                }
                UpdateInternalProgress = false;
                BlockDepository.SetProgressManagerToNull();
            }
        }

        public void PasteVariable(object sender, EventArgs e)
        {
            var composite = new AddVariableCompositeAction();
            foreach (var node in copiedVariables)
            {
                var parent = ((VariableTreeNode)variablesTree.SelectedNode);
                string formalType = parent.ClassTypeName.Substring(0, parent.ClassTypeName.Length - 1);
                VariableTreeNode newNode;
                string newName = GetCopiedNodeName(node.Text);
                if (node.ClassTypeName.Equals(formalType))
                {
                    newNode = (VariableTreeNode)node.Clone();
                    newNode.Text = newName;
                    AddVariableTreeNode(newNode, parent, VariableTreeActions.Copy, true, composite);
                    ((SingleVariable)newNode.Tag).Variable.TypeName = ((SingleVariable)node.Tag).Variable.TypeName;
                }
                else
                {
                    string actualType = node.ClassTypeName;
                    string acType = actualType.Substring(actualType.LastIndexOf(".") + 1);
                    string foType = formalType.Substring(formalType.LastIndexOf(".") + 1) + "s";
                    MainManager.WriteError(@"Variable of type: " + acType + " can not be copied in: " + foType);
                }

            }
            PushAction(composite);
        }

        private string GetCopiedNodeName(string nodeName)
        {
            int i = 0;
            nodeName = Regex.Replace(nodeName, @"_Copy[0-9]", "");
            while (variableManager.FindVariable(nodeName + "_Copy" + i) != null)
                i++;
            return nodeName + "_Copy" + i;
        }

        public void CopyVariable(object sender, EventArgs e)
        {
            copiedVariables = new List<VariableTreeNode>();
            foreach (VariableTreeNode cur in variablesTree.SelectedNodes)
            {
                var copy = new VariableTreeNode(cur.ClassTypeName, cur.Text, cur.ImageIndex,
                                                cur.Editable, cur.Deletable) { Tag = cur.Tag };
                if (!copiedVariables.Contains(copy))
                    copiedVariables.Add(copy);
            }
        }

        public void VariableFindUsage(object sender, EventArgs args)
        {
            if (variablesTree.SelectedNode != null)
            {
                Page page;
                if ((page = (Page)MainManager.Instance.ActiveMdiChild) != null)
                {
                    if (page.Editor is GoFbdEditorBase)
                    {
                        var parentNode = variablesTree.SelectedNode.Parent;
                        var searchText = parentNode.Tag is SingleVariable
                                             ? parentNode.Text + "." + variablesTree.SelectedNode.Text
                                             : variablesTree.SelectedNode.Text;
                        ((GoFbdEditorBase)page.Editor).FindUsageOfVariable(searchText);
                    }
                    if (page.Editor is SFCLDEditorBase)
                        ((SFCLDEditorBase)page.Editor).FindUsageOfVariable(variablesTree.SelectedNode.Text);
                }
            }
        }

        private void VariableTree_Enter(object sender, EventArgs e)
        {
            Active = true;
        }

        private void VariableTree_Leave(object sender, EventArgs e)
        {
            Active = false;
        }

        #endregion

        public VariableTreeNode FindNode(string text)
        {
            return FindNode(text, variablesTree.Nodes);
        }

        private static VariableTreeNode FindNode(string text, TreeNodeCollection nodes)
        {
            try
            {
                foreach (TreeNode node in nodes)
                {
                    if (string.Equals(node.Text, text))
                        return (VariableTreeNode)node;
                    VariableTreeNode found;
                    if ((found = FindNode(text, node.Nodes)) != null)
                        return found;
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return null;
        }

        private void ShowToolTip(string message, string title, ToolTipIcon toolTipIcon, Point location)
        {
            var currentToolTipTitle = treeViewToolTip.ToolTipTitle;
            var currentToolTipText = treeViewToolTip.GetToolTip(this);
            if (message != currentToolTipText || title != currentToolTipTitle || toolTipIcon != treeViewToolTip.ToolTipIcon)
            {
                treeViewToolTip.ToolTipIcon = toolTipIcon;
                treeViewToolTip.ToolTipTitle = title;

                treeViewToolTip.Show(message, this, location);
                //      treeViewToolTip.Show(message, this, location);
                //toolTip1.Show(message, this, location);
            }
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            var overingNode = TreeView.GetNodeAt(e.Location);
            if (!(overingNode is VariableTreeNode))
                return;
            var varNode = overingNode as VariableTreeNode;
            var relatedVar = varNode.Tag as Variable;
            if (relatedVar == null)
                return;

            var tooltip = relatedVar.GetTooltip();
            ShowToolTip(tooltip, relatedVar.Name, ToolTipIcon.Info, e.Location);
            base.OnMouseMove(e);
        }
        public void ChangeChildOrederOfOneParent(TreeNode movedNode, TreeNode previusOfMovedNode = null)
        {
            try
            {
                if (movedNode == null)
                    return;
                if (previusOfMovedNode != null && movedNode.Parent != previusOfMovedNode.Parent)
                {
                    MainManager.WriteError("Parent of two nodes must be same.");
                    return;
                }
                var relatedVar = variableManager.FindVariable(movedNode.Text);
                var parent = movedNode.Parent;
                var newOrder = new List<TreeNode>();
                if (previusOfMovedNode == null)
                    newOrder.Add(movedNode);
                foreach (TreeNode treeNode in parent.Nodes)
                {
                    if (!newOrder.Contains(treeNode) && treeNode != movedNode)
                        newOrder.Add(treeNode);
                    if (treeNode == previusOfMovedNode)
                        newOrder.Add(movedNode);
                }
                var vc = variableManager.getVarCollection(relatedVar.VarClass);
                VarCollection vcNewOrder = new VarCollection(vc.Parent, relatedVar.VarClass);
                foreach(TreeNode newOrderNode in newOrder)
                {
                    var v1 = variableManager.FindVariable(newOrderNode.Text);
                    vcNewOrder.Add(v1);
                }
                vc.Clear();
                foreach (Variable varNewOrder in vcNewOrder)
                {
                    vc.Add(varNewOrder);
                }
                
                if (parent.Nodes.Count != newOrder.Count)
                {
                    MainManager.WriteError("System cannot moving nodes, because of nodes count difference.");
                    return;
                }
                parent.Nodes.Clear();
                foreach (TreeNode treeNode in newOrder)
                {
                    parent.Nodes.Add(treeNode);
                }
                this.curRelatedEditor.UndoManager.PushAction(new ForceSaveAction(this.curRelatedEditor));
                Application.DoEvents();

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        private void MoveFirstClick(object sender, EventArgs args)
        {
            if (this.SelectedNodes.Count == 0)
                return;
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(this.SelectedNodes[0], null);
            this.VariableManager.Pou.Body.UndoManager.PushAction(new ForceSaveAction(this));
        }

        private void MoveUpClick(object sender, EventArgs args)
        {
            if (this.SelectedNodes.Count == 0)
                return;
            var preNode = this.SelectedNodes[0].PrevNode;
            if (preNode != null)
                preNode = preNode.PrevNode;
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(this.SelectedNodes[0], preNode);
            this.VariableManager.Pou.Body.UndoManager.PushAction(new ForceSaveAction(this));
        }

        private void MoveDownClick(object sender, EventArgs args)
        {
            if (this.SelectedNodes.Count == 0)
                return;
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(this.SelectedNodes[0], this.SelectedNodes[0].NextNode);
            this.VariableManager.Pou.Body.UndoManager.PushAction(new ForceSaveAction(this));
        }

        private void MoveEndClick(object sender, EventArgs args)
        {
            if (this.SelectedNodes.Count == 0)
                return;
            TreeNode lastNode = this.SelectedNodes[0].NextNode;
            while (lastNode.NextNode != null)
            {
                lastNode = lastNode.NextNode;
            }
            XmlTreeView.Instance.ChangeChildOrederOfOneParent(this.SelectedNodes[0], lastNode);
            this.VariableManager.Pou.Body.UndoManager.PushAction(new ForceSaveAction(this));
        }


    }

}
