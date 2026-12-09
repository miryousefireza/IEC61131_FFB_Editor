using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.Main.Find;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class FbdBody : Standard1131BodyFarinehType
    {
        public FbdBody(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
        }

        protected override BodyTypeEnum GetBodyType()
        {
            return BodyTypeEnum.FBD;
        }

        public override List<FindOption> FindOptions
        {
            get { return FbdUnit.GetFbdFindOptions(); }
        }

        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            ClearUndoManager();
            RemoveAndDisposePage();
            base.DoAfterDelete(args);
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var res = base.GetContextMenuStrip();
            var setLevelOrderIds = new ToolStripMenuItem("Set ExecutionOrderIds (Level)");
            setLevelOrderIds.Click += LevelSetExecutionIds;

            var  setClusterOrdersIds = new ToolStripMenuItem("Set ExecutionOrderIds (Cluster)");
            setClusterOrdersIds.Click += ClusterSetExecutionIds;

            var setClusterLevelOrdersIds = new ToolStripMenuItem("Set ExecutionOrderIds (ClusterLevel)");
            setClusterLevelOrdersIds.Click += ClusterLevelSetExecutionIds;

            res.Items.Add(new ToolStripSeparator());
            res.Items.Add(setLevelOrderIds);
            res.Items.Add(setClusterOrdersIds);
            res.Items.Add(setClusterLevelOrdersIds);

            return res;
        }

        private void ClusterLevelSetExecutionIds(object sender, EventArgs e)
        {
            try
            {
                BodyFbd bodyFbd = null;
              
                if (this.ActionBody != null)
                    bodyFbd = (this.ActionBody.Body as BodyFbd);
                if (bodyFbd == null)
                    bodyFbd = (this/*.ActionBody*/.Body as BodyFbd);
     
                if (bodyFbd == null)
                    return;
           
                DesktopManager.Instance.OpenEditor(Body.GetPage(), "", null);
                var sortedFunctionBlocks = FbdExecutionOrderSortManager.SortFunctionBlocksCluserLevel(bodyFbd.FBD.Blocks, "");
                SetExecutionOrderId(bodyFbd, sortedFunctionBlocks);

                (this.Body as BodyFbd).RefreshExecutionOrderVisual();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }

        }

        private void ClusterSetExecutionIds(object sender, EventArgs e)
        {

            try
            {
                BodyFbd bodyFbd = null;
                if (this.ActionBody != null)
                    bodyFbd = (this.ActionBody.Body as BodyFbd);
                if (bodyFbd == null)
                    bodyFbd = (this/*.ActionBody*/.Body as BodyFbd);
                if (bodyFbd == null)
                    return;
                
                DesktopManager.Instance.OpenEditor(Body.GetPage(), "", null);
                var sortedFunctionBlocks = FbdExecutionOrderSortManager.SortFunctionBlocksCluster(bodyFbd.FBD.FunctionBlocks, "");
                int index = 0;
                var visitedItems = new List<FbdFunctionFunctionBlockBase>();
                foreach (var functionBlock in sortedFunctionBlocks)
                {
                    MainManager.WriteInfo("Sorted FB List elem \"" + index+ "\" = " + functionBlock);
                    
                    foreach (var block in functionBlock)
                    {
                        string elemTitle = block.Name;
                        if (block is FbdFunctionBlock)
                        {
                            var fb = block as FbdFunctionBlock;
                           elemTitle = fb.InstanceName;
                        }
                  /*      else if (block is FBDFunction)
                        {
                            var fb = block as FBDFunction;
                           elemTitle = fb.ResultVariableName ;
                        }
 */                       MainManager.WriteInfo("Setting Execution order of \""+elemTitle+"\" to "+ index);
                        index = SetExecutionOredrId(block, index, visitedItems);    
                    }                    
                }
                (this.Body as BodyFbd).RefreshExecutionOrderVisual();
                var editor = bodyFbd.Page.Editor;
                var fac = new UndoRedo.ForceSaveAction(bodyFbd.EditorBase);
                editor.UndoManager.PushAction(fac);
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }

        }

        private void LevelSetExecutionIds(object sender, EventArgs e)
        {
            try
            {
                BodyFbd bodyFbd = null;
                if (this.ActionBody!=null)
                    bodyFbd = (this.ActionBody.Body as BodyFbd);
                if (bodyFbd == null)
                 bodyFbd = (this/*.ActionBody*/.Body as BodyFbd);
                if (bodyFbd == null)
                    return;            
                DesktopManager.Instance.OpenEditor(Body.GetPage(), "", null);
                var sortedFunctionBlocks = FbdExecutionOrderSortManager.SortFunctionBlocksLevel(bodyFbd.FBD.Blocks,"");
                SetExecutionOrderId(bodyFbd, sortedFunctionBlocks);

                (this.Body as BodyFbd).RefreshExecutionOrderVisual();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private void SetExecutionOrderId(BodyFbd bodyFbd, List<FbdFunctionFunctionBlockBase> sortedFunctionBlocks)
        {
            int index = 0;
            var visitedItems = new List<FbdFunctionFunctionBlockBase>();
            foreach (var functionBlock in sortedFunctionBlocks)
            {
                MainManager.WriteInfo("Sorted FB List elem \"" + index + "\" = " + functionBlock);
                index = SetExecutionOredrId(functionBlock, index, visitedItems);
            }
            var editor = bodyFbd.Page.Editor;
            var fac = new UndoRedo.ForceSaveAction(bodyFbd.EditorBase);
            editor.UndoManager.PushAction(fac);
        }

        private int SetExecutionOredrId(FbdFunctionFunctionBlockBase fbdElement, int index, List<FbdFunctionFunctionBlockBase> visitedItems)
        {
            if (visitedItems.Contains(fbdElement))
                return index;
            if (fbdElement is FbdFunctionBlock)
            {
                var fb = fbdElement as FbdFunctionBlock;
                foreach (FbdInputPin pin in fb.InputPins)
                {
                    if (pin != null && pin.ConnectedLHSPin != null && pin.ConnectedLHSPin.BlockRefrencePin != null && !(pin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase) && !visitedItems.Contains(pin.ConnectedLHSPin.BlockRefrencePin.ContainerBlock))
                    {
                        pin.ConnectedLHSPin.BlockRefrencePin.Container.ExecutionOrderId = index;
                        visitedItems.Add(pin.ConnectedLHSPin.BlockRefrencePin.ContainerBlock);
                        index++;
                    }
                }
            }
            visitedItems.Add(fbdElement);
            fbdElement.ExecutionOrderId = index;
            index++;
            return index;
        }

        public override List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {
            var result = new List<SearchedProjectItem>();

            var bodyFBD = (BodyFbd) Body;
            foreach (FbdElement elem in bodyFBD.FBD.Elements)
            {
                var s = elem.Find(txt, type, devClass, arg, Node);
                SearchUtil.AddUnexisting(result, s);
            }

            return result;
        }
      
        public override void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {           
            var instances = new List<SFCElement>();
            var bodyFBD = (BodyFbd)Body;
            SFC sfc = null;

            foreach (SFCElement elem in bodyFBD.ParentBody.PouBase.Body.Elements)
            {
                try
                {
                    {
                        if (sfc == null)
                            sfc = elem.ParentSFC;

                        if (IsTransition() && elem is SFCTransitionBlock)
                        {
                            var tran = elem as SFCTransitionBlock;
                            if (tran.Condition.Equals(node.Text, StringComparison.InvariantCultureIgnoreCase))
                                instances.Add(elem);
                        }
                        else if (IsAction() && elem is SFCActionBlock)
                        {
                            var action = elem as SFCActionBlock;
                            if (action.ActionBlock.Equals(node.Text, StringComparison.InvariantCultureIgnoreCase))
                                instances.Add(elem);
                        }
                    }
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
            if (instances.Count > 0)
            {
                var res = DialogManager.ShowQuestion(
                    "There are some instances of this action/transition used in the SFC, \n are you sure you want to delete them?",
                    "");
                if (res == DialogResult.No)
                {
                    args.Cancel = true;
                    return;
                }

                if (sfc != null)
                {
                    sfc.BodySFC.SelectedList.Clear();
                    foreach (var element in instances)
                        sfc.BodySFC.SelectedList.Add(element);
                }


                if (sfc != null)
                {
                    try
                    {
                        sfc.DeleteSelectedElements(args.CompositeAction);
                        sfc.Editor.RefreshParent();
                        sfc.Editor.ComputeSize();
                        sfc.Editor.Refresh();
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                }
            }
        }

        public override void ClearOnClose()
        {
        }
    }
}