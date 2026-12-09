using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Find;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Searcher;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    internal class FbdUnit : Standard1131PouFarinehType
    {
       

        #region Fields

        private const double msTos = 1000.0;
        private bool errorShow = true;
        private const int ExecutionTime = 10;
        private readonly Hashtable hash = new Hashtable();
        private readonly ToolStripItem checkUpdate;
        private readonly ToolStripItem ShowError;

        private readonly ToolStripItem setLevelOrderIds;
        private readonly ToolStripItem setClusterOrdersIds;
        private readonly ToolStripItem setClusterLevelOrdersIds;



        #endregion

        #region Constructors

        public FbdUnit(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            //          checkUpdate = new ToolStripMenuItem("Update Instances");
            ShowError = new ToolStripMenuItem("Show Errors");
            ShowError.Click += ShowError_Click;
            //            checkUpdate.Click += checkUpdate_Click;

            setLevelOrderIds = new ToolStripMenuItem("Set ExecutionOrderIds (Level)");
            setLevelOrderIds.Click += LevelSetExecutionIds;

            setClusterOrdersIds = new ToolStripMenuItem("Set ExecutionOrderIds (Cluster)");
            setClusterOrdersIds.Click += ClusterSetExecutionIds;

            setClusterLevelOrdersIds = new ToolStripMenuItem("Set ExecutionOrderIds (ClusterLevel)");
            setClusterLevelOrdersIds.Click += ClusterLevelSetExecutionIds;

        }

        #endregion

        #region Methods

       

        private bool HasError(FbdFunctionFunctionBlockBase fb)
        {
            var POUPins = new List<VariableBase>();
            bool result = false;

            #region Checking output pins

            for (int i = 0; i < fb.OutputPins.Count; i++)
            {
                FbdOutputPin fbOutPin = fb.OutputPins[i];
                bool found = false;
                for (int j = 0; j < fb.Pou.OutputPins.Count; j++)
                {
                    if (fb.Pou.OutputPins[j].DisplayName == fbOutPin.Name)
                    {
                        if (!POUPins.Contains(fb.Pou.OutputPins[j]))
                            POUPins.Add(fb.Pou.OutputPins[j]);
                        found = true;
                    }
                }
                if (!found)
                {
                    string error = "Function Block isn't Update - Output pin \'" + fbOutPin.Name +
                                   "\' does not exist in it's Flexible Function Block (see " + fb.Pou.DisplayName +
                                   " in Flexible Function Blocks in the Project Explorer tree).";
                    SetError( fb, error);
                    result = true;
                }
            }

            //check if fb has pins less that its POU
            for (int j = 0; j < fb.Pou.OutputPins.Count; j++)
            {
                if (!POUPins.Contains(fb.Pou.OutputPins[j]))
                {
                    string error = "Function Block isn't Update - Object does not have output pin \'" +
                                   fb.Pou.OutputPins[j].DisplayName + "\' (see " + fb.Pou.DisplayName +
                                   " in Flexible Function Blocks in the Project Explorer tree).";

                    SetError( fb, error);
                    result = true;
                }
            }
            POUPins.Clear();

            #endregion

            #region Checking input pins

            for (int i = 0; i < fb.InputPins.Count; i++)
            {
                FbdInputPin fbInPin = fb.InputPins[i];
                bool found = false;
                for (int j = 0; j < fb.Pou.InputPins.Count; j++)
                {
                    if (fb.Pou.InputPins[j].DisplayName == fbInPin.Name)
                    {
                        if (!POUPins.Contains(fb.Pou.InputPins[j]))
                            POUPins.Add(fb.Pou.InputPins[j]);
                        found = true;
                    }
                }
                if (!found)
                {
                    string error = "Function Block isn't Update - Input pin \'" + fbInPin.Name +
                                   "\' does not exist in it's Flexible Function Block (see " + fb.Pou.DisplayName +
                                   " in Flexible Function Blocks in the Project Explorer tree).";
                    SetError( fb, error);
                    result = true;
                }
            }

            //check if fb has pins less that its POU
            for (int j = 0; j < fb.Pou.InputPins.Count; j++)
            {
                if (!POUPins.Contains(fb.Pou.InputPins[j]))
                {
                    string error = "Function Block isn't Update - Object does not have Input pin \'" +
                                   fb.Pou.OutputPins[j].DisplayName + "\' (see " + fb.Pou.DisplayName +
                                   " in Flexible Function Blocks in the Project Explorer tree).";

                    SetError(fb, error);
                    result = true;
                }
            }

            #endregion

            return result;
        }

        private void SetError( FbdFunctionFunctionBlockBase item, string error)
        {
            if (!hash.Contains(item))
                hash.Add(item, item.Color1);
            item.Color1 = Color.DarkRed;
            FbdErrorItem fbdErrorItem = new FbdErrorItem();
            fbdErrorItem.Type = ErrorListType.Error;
            fbdErrorItem.Source = "Control Strategy: ";
            fbdErrorItem.Item = item.DisplayTypeName;
            fbdErrorItem.Description = error;
            fbdErrorItem.Owner = this;
            var fbdDeviceBlock = item as FbdDeviceBlock;
            if (fbdDeviceBlock != null && fbdDeviceBlock.DeployedOnDevice != null)
                fbdErrorItem.Device = fbdDeviceBlock.DeployedOnDevice.DeviceTag;
            MainManager.ErrorManager.Add(fbdErrorItem);
        }

        protected override PouBase CreatePou()
        {
            string pouName = treeView.NewNodeName("FBD", PouRoot(node.Parent), true);
            return (PouBase)BodyFbd.CreateNewFBDBlock(pouName).Parent;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            ContextMenuStrip currentMenu = base.GetContextMenuStrip();
            currentMenu.Items.Add(new ToolStripSeparator());
               

            if ( MainManager.TreeEditEnabled && MainManager.LogicEditEnabled)
            {
                currentMenu.Items.Add(ShowError);

                currentMenu.Items.Add(new ToolStripSeparator());
                currentMenu.Items.Add(setLevelOrderIds);
                currentMenu.Items.Add(setClusterOrdersIds);
                currentMenu.Items.Add(setClusterLevelOrdersIds);
            }
            return currentMenu;
        }

        public bool CheckError()
        {
            bool result = false;
            MainManager.ErrorManager.RemoveAll(this);
            foreach (DictionaryEntry entry in hash)
            {
                ((FbdFunctionBlock)entry.Key).Color1 = ((Color)entry.Value);
            }
            hash.Clear();
            return result;
        }

        

        #endregion

        #region Event Handlers

        private void checkUpdate_Click(object sender, EventArgs e)
        {
            CheckError();
        }

        private void newScheduling_Click(object sender, EventArgs e)
        {
            
        }

        private void ShowError_Click(object sender, EventArgs e)
        {
            if (errorShow)
                MainManager.ErrorManager.ShowType(ErrorListType.Error);
            else
                MainManager.ErrorManager.RemoveType(ErrorListType.Error);
            errorShow = !errorShow;
        }

        #endregion

        public override List<SearchedProjectItem> Search(string txt, string type, string devClass, SearchArg arg)
        {
            var result = new List<SearchedProjectItem>();
            var bodyFBD = Pou.Body as BodyFbd;

            if (txt == null || bodyFBD == null)
                return result;

            foreach (FbdElement elem in bodyFBD.Elements)
            {
                SearchUtil.AddAllUnexisting(result, elem.Find(txt, type, devClass, arg, Node));
            }
            return result;
        }

        [Browsable(false)]
        public override List<FindOption> FindOptions
        {
            get
            {
                return GetFbdFindOptions();
            }
        }

        public static List<FindOption> GetFbdFindOptions()
        {
            var result = new List<FindOption>
                             {
                                 new FindOption(TreeSearchItems.Pin.ToString(), new[] {""}),
                                 new FindOption(TreeSearchItems.Variable.ToString(), new[] {""}),
                                 new FindOption(TreeSearchItems.BlockInstance.ToString(), new[] {""}),
                                 new FindOption(TreeSearchItems.ExecutionOrder.ToString(), new[] {""}),
                             };
            return result;
        }

        public void LevelSetExecutionIds(object sender, EventArgs e)
        {
            if (BodyFBD == null)
                return;
            DesktopManager.Instance.OpenEditor(pou.Body.GetPage(), "", null);

            var nodes = new List<FbdElement>();
            //var nodes = new List<FbdFunctionFunctionBlockBase>();//FbdElement>();
           // nodes.AddRange(BodyFBD.FBD.Blocks);
            foreach(FbdElement elem in BodyFBD.Elements)
            {
             /*   if (elem is FBDVariable)
                {
                    FBDVariable fbdvar = elem as FBDVariable;
                    nodes.Add(fbdvar);
                }
                else
                if (elem is FBDExpression)
                {
                    FBDExpression fbdvar = elem as FBDExpression;
                    nodes.Add(fbdvar);
                }*/
                if (elem is FBDVariable ||
                    elem is FBDExpression ||
                    elem is FbdFunctionFunctionBlockBase)
                    nodes.Add(elem);
            }

            var sortedElements = FbdExecutionOrderSortManager.SortFunctionBlocksLevel(BodyFBD.FBD.Blocks, "");
            int index = 0;
            var visitedItems = new List<FbdElement>();
            foreach (var functionBlock in sortedElements)
            {
                index = SetExecutionOredrId(functionBlock, index, visitedItems);
            }
            var editor = pou.Body.Page.Editor;
            var fac = new UndoRedo.ForceSaveAction(pou.Body.EditorBase);
            editor.UndoManager.PushAction(fac);

        }

        public void ClusterSetExecutionIds(object sender, EventArgs e)
        {
            if (BodyFBD == null)
                return;
            DesktopManager.Instance.OpenEditor(pou.Body.GetPage(), "", null);
            var sortedFunctionBlocks = FbdExecutionOrderSortManager.SortFunctionBlocksCluster(BodyFBD.FBD.FunctionBlocks,"");
            int index = 0;
            var visitedItems = new List<FbdElement>();
            foreach (var functionBlock in sortedFunctionBlocks)
            {
                foreach (FbdFunctionFunctionBlockBase block in functionBlock)
                {
                    index = SetExecutionOredrId(block, index, visitedItems);
                }
            }
            var fac = new UndoRedo.ForceSaveAction(pou.Body.EditorBase);
            pou.Body.EditorBase.UndoManager.PushAction(fac);
        }

        public void ClusterLevelSetExecutionIds(object sender, EventArgs e)
        {
            if (BodyFBD == null)
                return;
            DesktopManager.Instance.OpenEditor(pou.Body.GetPage(), "", null);
            var sortedFunctionBlocks = FbdExecutionOrderSortManager.SortFunctionBlocksCluserLevel(BodyFBD.FBD.Blocks, "");
            int index = 0;
            var visitedItems = new List<FbdElement>();
            foreach (var functionBlock in sortedFunctionBlocks)
            {
                index = SetExecutionOredrId(functionBlock, index, visitedItems);
            }
            var fac = new UndoRedo.ForceSaveAction(pou.Body.EditorBase);
            pou.Body.EditorBase.UndoManager.PushAction(fac);
        }


        private int SetExecutionOredrId(FbdElement functionBlock, int index, List<FbdElement> visitedItems)
        {
            if(visitedItems.Contains(functionBlock))
                return index;
            if (functionBlock is FbdFunctionBlock)
            {
                var fb = functionBlock as FbdFunctionBlock;
                foreach (FbdInputPin pin in fb.InputPins)
                {
                    if (pin != null && pin.ConnectedLHSPin != null && pin.ConnectedLHSPin.BlockRefrencePin != null && !(pin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase) && !visitedItems.Contains(pin.ConnectedLHSPin.BlockRefrencePin.Container))
                    {
                        pin.ConnectedLHSPin.BlockRefrencePin.Container.ExecutionOrderId = index;
                        visitedItems.Add(pin.ConnectedLHSPin.BlockRefrencePin.Container);
                        index++;
                    }
                }
            }
            visitedItems.Add(functionBlock);
            functionBlock.ExecutionOrderId = index;
            index++;
            //foreach (FbdOutputPin pin in functionBlock.OutputPins)
            //{
            //    if (pin != null && pin.ConnectedLHSPins != null)
            //    {
            //        foreach (FbdOutputPin fbdOutputPin in pin.ConnectedLHSPins)
            //        {
            //            //if(fbdOutputPin!= null && fbdOutputPin.co)
            //        }
            //        pin.ConnectedLHSPin.BlockRefrencePin.Container.ExecutionOrderId = index;
            //        index++;
            //    }
            //}
            return index;
        }

        public override void ClearOnClose()
        {
        }

    }
}