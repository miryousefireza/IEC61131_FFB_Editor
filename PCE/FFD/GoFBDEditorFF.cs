using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Preferences;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
using DXS.PCE.VariableManagement;
using Northwoods.Go;
using System.IO;

namespace DXS.PCE.FFD
{
    public class GoFBDEditorFF : GoFbdEditorBase
    {
        public GoFBDEditorFF(BodyFbd body, VariableManager variableManager)
            : base(body, variableManager)
        {
            
        }
        public GoFBDEditorFF(BodyFbd pbody, VariableManager pVariableManager, bool AttachToFbdElements, bool pReadOnly):base(pbody,pVariableManager,AttachToFbdElements,pReadOnly)
        {
        }

        protected override GoFbdElement CreateBlockInteractive(string manIdDevId, DeviceFarinehType deviceFarinehType,
                                                    FbdElementType elemType, string blockName, bool doInitialize, CompositeUndoRedoAction action)
        {
            if (elemType == FbdElementType.FunctionBlock || FbdElement.isVar(elemType) ||
                elemType == FbdElementType.Function || elemType == FbdElementType.CompositBlock || elemType == FbdElementType.InputExpression|| elemType == FbdElementType.OutputExpression|| elemType == FbdElementType.Label  ||elemType == FbdElementType.Text)
            {
                return base.CreateBlockInteractive(manIdDevId, deviceFarinehType, elemType, blockName, doInitialize, action);
            }
            return null;
        }

        protected override bool BadObjectDropped(GoInputEventArgs evt)
        {
            if (base.BadObjectDropped(evt))
                return true;

            if (evt.DragEventArgs.Data.GetDataPresent(typeof(GoSelection).FullName))
            {
                var selection = (GoSelection)evt.DragEventArgs.Data.GetData(typeof(GoSelection).FullName);
                if (!IsInternalDragDrop(null))
                {
                    string names = "";
                    foreach (var goObject in selection)
                        if (IsBadCopy(goObject, new List<GoObject>(), ref names))
                        {
                            deleteConfirmation = false;
                            invalidElementDeleted = true;
                            return true;
                        }
                }
            }
            return false;
        }

        protected override bool IsBadCopy(GoObject goObject, ICollection<GoObject> badCopies, ref string badCopiesNames)
        {
            if (!base.IsBadCopy(goObject, badCopies, ref badCopiesNames))
            {
                if (goObject is GoFunction)
                {
                    var goFun = (GoFunction)goObject;
                    badCopies.Add(goObject);
                    badCopiesNames += "\n Function: " + goFun.FBDFunction.Name;
                    return true;
                }

                if ((goObject is GoExpression && ((GoExpression)goObject).FBDExpression is FBDOutputExpression))
                {
                    var goExpression = (GoExpression)goObject;
                    badCopies.Add(goObject);
                    badCopiesNames += "\n Expression: " + goExpression.FBDExpression.Expression;
                    return true;
                }

                if (goObject is GoFunctionBlock)
                {
                    var goBlock = (GoFunctionBlock)goObject;
                    var fbdFunctionBlock = ((FbdFunctionBlock)goBlock.FbdElement);
                    if (fbdFunctionBlock.Pou != null && fbdFunctionBlock.Pou.BlockPouType == BlockPouTypeEnum.Standard1131Pou)
                    {
                        badCopies.Add(goObject);
                        badCopiesNames += "\n FunctionBlock: " + goBlock.FBDFunctionFunctionBlockBase.Name;
                        return true;
                    }

                    return false;
                }
                return false;
            }
            return true;
        }

        protected override void GoFBDEditor_DragDrop(object sender, DragEventArgs e)
        {
         

            if (e.Data.GetDataPresent("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode"))
            {
                var node = (XmlTreeNode) e.Data.GetData("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode");

                if (node.Tag is Standard1131PouFarinehType)
                {
                    var pou = ((Standard1131PouFarinehType) node.Tag).Pou;
                    if (pou.Body is BodyST ||
                        pou.Body is BodyIL ||
                        pou.Body is BodyLD ||
                        pou.Body is BodySFC ||
                        pou.Body is BodyFbd)
                    {
                        var p = new Point(e.X, e.Y);
                        p = PointToClient(p);
                        var pf = ConvertViewToDoc(p);
                        p.X = (int) pf.X;
                        p.Y = (int) pf.Y;
                        InsertElementAt(ElementEventArgs.InsertElementSource.TreeView,
                                        FunctionBlockDepository.DefaultManIdDevId, FbdElementType.FunctionBlock,
                                        pou.DisplayName, p, null);
//                        PushAction(new EditorAddFbdAction(stack, this, ParentBody, goFbdElement));
                    }
                }
                else if (node.Tag is FunctionBlock)
                {
                    var fb = node.Tag as FunctionBlock;
                    DeviceFarinehType deviceFarinehType = null;
                    if (node.Parent.Parent.Tag is DeviceFarinehType)
                    {
                        deviceFarinehType = (DeviceFarinehType)node.Parent.Parent.Tag;
                    }
                    if (fb.FBType == FunctionBlockType.ExternalPOU)
                    {
                        var destFileName = Path.Combine(DXS.PCE.Main.Configs.FfbLibraryPath, fb.Name+".Pou");
                        if (File.Exists(destFileName))
                        {
                            File.SetAttributes(destFileName, FileAttributes.Normal);
                            File.Delete(destFileName);
                        }

                        File.Copy(fb.ExternalPOUPath, destFileName);
                        CompositeUndoRedoAction action = new CompositeUndoRedoAction();
                        var p = new Point(e.X, e.Y);
                        p = PointToClient(p);
                        PointF pf = ConvertViewToDoc(p);
                        p.X = (int)pf.X;
                        p.Y = (int)pf.Y;
                        GoFunctionBlock goFbd =
                            InteractiveInsertFunctionBlockAt(ElementEventArgs.InsertElementSource.TreeView, FunctionBlockDepository.DefaultManIdDevId,
                                                  deviceFarinehType, fb.FbFactory.DdItemId, p, ((FunctionBlock)node.Tag), action);
                        if (goFbd != null)
                        {
                            // goFbd.RelatedFunctionBlock.DeployedOnDevice = deviceFarinehType;
                                goFbd.RelatedFunctionBlock.SetDeployedInteractive(deviceFarinehType, action);
                            PushAction(action);
                            goFbd.RelatedFunctionBlock.InstanceVariableManager.UpdateFixedVariables();
                            goFbd.RefreshInstanceName();
                            var fb1 = (FbdFunctionBlock)goFbd.FbdElement;
                            DeviceFarinehType dev = fb1.DeployedOnDevice;
                           
                        }

                    }
                    else
                    {
                        FBFactory fbFactory = ((FunctionBlock)node.Tag).FbFactory;
                        var p = new Point(e.X, e.Y);
                        p = PointToClient(p);
                        PointF pf = ConvertViewToDoc(p);
                        p.X = (int)pf.X;
                        p.Y = (int)pf.Y;
                        if (fbFactory.isAvailable())
                        {
                            if (fbFactory.DdItemId != 0)
                            {
                                string manIdDevId = FunctionBlockDepository.DefaultManIdDevId;
                                CompositeUndoRedoAction action = new CompositeUndoRedoAction();
                                GoFunctionBlock goFbd =
                                    InteractiveInsertFunctionBlockAt(ElementEventArgs.InsertElementSource.TreeView, manIdDevId,
                                                          deviceFarinehType, fbFactory.DdItemId, p, ((FunctionBlock)node.Tag), action);
                                if (goFbd != null)
                                {
                                    // goFbd.RelatedFunctionBlock.DeployedOnDevice = deviceFarinehType;
                                        goFbd.RelatedFunctionBlock.SetDeployedInteractive(deviceFarinehType, action);
                                    PushAction(action);
                                    goFbd.RelatedFunctionBlock.InstanceVariableManager.UpdateFixedVariables();
                                    goFbd.RefreshInstanceName();
                                    var fb1 = (FbdFunctionBlock)goFbd.FbdElement;
                                    DeviceFarinehType dev = fb1.DeployedOnDevice;
                                  
                                }
                            }
                            else
                            {
                                if (deviceFarinehType != null)
                                    InsertElementAt(ElementEventArgs.InsertElementSource.TreeView,
                                                     FunctionBlockDepository.DefaultManIdDevId, deviceFarinehType,
                                                    FbdElementType.FunctionBlock, fbFactory.fbRepositoryName, p, null);
                            }
                        }
                    }
                }
                else if (node.Tag is DeviceFarinehType)
                {
                    var composite = new CompositeUndoRedoAction();
                    var p = new Point(e.X, e.Y);
                    p = PointToClient(p);
                    PointF pf = ConvertViewToDoc(p);
                    p.X = (int) pf.X;
                    p.Y = (int) pf.Y;
                    FbdElement elem = GetFunctionBlockAt(p);
                    if (!(elem is FbdFunctionBlock) )
                        return;
                    if (Selection.Count > 0 && Selection.Contains(elem.GoFbdElement))
                    {
                        var selec = new List<GoObject>(); 
                        foreach(GoObject go in Selection)   
                        selec.Add(go) ;

                        try
                        {
                            foreach (GoObject goElement in selec)
                            {
                                if (goElement is GoFunctionBlock )
                                    try
                                    {
                                        DeployDeviceOnElement(node, ((GoFbdElement)goElement).FbdElement, composite);
                                    }
                                    catch (System.Exception e1)
                                    {
                                        Main.Migrate.MainManager.WriteError(e1);
                                    }
                            }
                        }
                        catch (System. Exception e1)
                        {
                            Main.Migrate.MainManager.WriteError(e1);
                        }
                    }
                    else
                    {
                        DeployDeviceOnElement(node, elem, composite);
                        elem.UpdateErrorStatus();
                    }
                    if(composite.Actions.Count > 0)
                        PushAction(composite);
                    return;
                }
            }
            else if (e.Data is DataObject)
            {
                var dataObj = e.Data as DataObject;
                var gs = dataObj.GetData(typeof (GoSelection));
                var goSelection = gs as GoSelection;
                if (goSelection!=null &&goSelection.View != this)
                    foreach (GoObject goObject in goSelection)
                    if (goObject is GoFbdElement)
                    {
                        var gofbe = (GoFbdElement) goObject;
                    ////    gofbe.FbdElement.AttachTo(Fbd,AttachType.Paste);
                    }
                
            }
        }

        private void DeployDeviceOnElement(TreeNode node, FbdElement elem, CompositeUndoRedoAction composite)
        {
            try
            {
                if (elem is FbdFunctionBlock)
                {
                    var fb = (FbdFunctionBlock)elem;
                    var device = (node.Tag as DeviceFarinehType);
                    if (device == null)
                    {
                        return;
                    }
                    
                    bool noConflict = false;
                    
                    if (fb.Pou!=null&& fb.Pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock &&
                        (device is GeneralHseDevice ) && device.ISFarinehDevice)
                    {
                        noConflict = true;
                    }
                    if (noConflict)
                    {
                        var prevDevice = fb.DeployedOnDevice;
                        
                        fb.SetDeployedInteractive(device, composite);
                        //fb.DeployedOnDevice = device;
                        fb.InstanceVariableManager.UpdateFixedVariables();
                        fb.RelatedGoFunctionBlock.RefreshInstanceName();
                        
                        composite.AddAction(new EditorAssignDeviceAction(UndoManager, this, fb, prevDevice));
                    }
                    else
                    {
                        return;
                    }
                }                
            }
            catch (System. Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public override void DiscardChanges()
        {
            foreach (FBDElementBase elem in Fbd.Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                    body.PouBase.NameManager.RemoveElement(elem);

            base.DiscardChanges();
        }

    }
}
