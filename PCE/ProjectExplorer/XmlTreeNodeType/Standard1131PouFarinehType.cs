using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Printing;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using System.Xml;
using DXS.PCE.ProjectExplorer.Save;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.ChangeManagement;
using DXS.PCE.UndoRedo.Editor;
using Northwoods.Go;
using ProjectNode = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project;


namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public abstract class Standard1131PouFarinehType : PouFarinehType
    {
        [NonSerialized]
        private List<FbdFunctionBlock> renamedFbds = new List<FbdFunctionBlock>();

        public delegate void HandleAfterStandard1131Delete(object sender, EventArgs args);

        public event HandleAfterStandard1131Delete AfterStandard1131DeleteEvent;

        protected delegate void CompileHandler(object sender, EventArgs args);

        protected static event CompileHandler CompileEvent;

        internal Standard1131PouFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                CompileEvent += DoAfterCompile;
            }
        }

        private static bool IsActionMoveFromLibraryToGlobalLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddDragDropMove
                   && args.DraggedNode.Parent.Tag is FfbFolder
                   && args.TargetNode.Tag is FunctionBlockFolder;
        }

        private static bool IsActionMoveFromGlobalLibraryToLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddDragDropMove
                   && args.DraggedNode.Parent.Tag is FunctionBlockFolder
                   && args.TargetNode.Tag is FfbFolder;
        }

        private static bool IsActionCopyFromLibraryToGlobalLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddDragDropCopy
                   && args.DraggedNode.Parent.Tag is FfbFolder
                   && args.TargetNode.Tag is FunctionBlockFolder;
        }

        private static bool IsActionCopyFromGlobalLibraryToLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddDragDropCopy
                   && args.DraggedNode.Parent.Tag is FunctionBlockFolder
                   && args.TargetNode.Tag is FfbFolder;
        }
       
        public override void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                if (IsActionMoveFromGlobalLibraryToLibrary(args) || IsActionMoveFromLibraryToGlobalLibrary(args))
                {
                    DialogManager.ShowWarning(
                        "Moving Pou files between GlobalLibrary and FFBRoot is not valid. \nTo copy files press and hold Control key, then drag.",
                        "Invalid Move Operation");
                    args.Cancel = true;
                    return;
                }
                if (Configs.IsEvaluationVersion && BlockDepository.Instance.UserDefinedPous.Count>= Configs.EvaluationMaxNumberOfFlexiblePous )
                {
                    DialogManager.ShowWarning(
                        "Maximmum Number of Flexible POUs is limited In this evaluation version.",
                        "Evaluation Version Limit");
                    args.Cancel = true;
                    return;
                } 
                base.DoBeforeAdd(args);
                if (args.Cancel)
                {
                    return;
                }
                if (IsActionCopyFromLibraryToGlobalLibrary(args))
                {
                    treeView.AddNonInteractiveToTreeNode("general-unit", args.NameOfNodeToBeAdded, "",
                                                 null, args.TargetNode, true, false);
                    args.Cancel = true;
                    return;
                }
                if (IsActionCopyFromGlobalLibraryToLibrary(args))
                {
                    string pouName = args.NameOfNodeToBeAdded;
                    PouBase pouBase = ((GeneralUnit)args.DraggedNode.Tag).Pou.Clone(pouName);
                    treeView.AddNonInteractiveToTreeNode(GetStandard1131PouTypeName(pouBase.Body.BodyType),
                                                 pouBase.Name, "", pouBase, args.TargetNode, true, false);
                    args.Cancel = true;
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

          
        }

        

        public override void DoBeforeRename( XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeRename(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
                var affectedPous = new List<PouFarinehType>();
                var ffbRoot = ProjectNode.Instance?.FfbRoot;
                FillAffectedPous(affectedPous, Pou, ffbRoot);
                FillAffectedPous(affectedPous, Pou, null);
                if (affectedPous.Count > 0)
                {
                    foreach (PouFarinehType affectedPou in affectedPous)
                    {
                        SetPouInstances(affectedPou);
                    }
                }

                new DeleteFileSaveAction(PouFilePath);

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeDelete(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
                var affectedPous = new List<PouFarinehType>();
                var ffbRoot = DXS.PCE.ProjectExplorer.XmlTreeNodeType.Project.Instance?.FfbRoot;
                FillAffectedPous(affectedPous, Pou, ffbRoot);
                FillAffectedPous(affectedPous, Pou, null);
                if (affectedPous.Count > 0)
                {
                    string pouListStr = "\n";
                    foreach (PouFarinehType pou1 in affectedPous)
                    {
                        pouListStr += GetPouPath(pou1) + "\n";
                    }
                    DialogResult dialogResult = DialogManager.Show(
                        string.Format(
                            "Usages of '{0}' found in the following Pous:\n{1}\n Click 'Yes' to {2} the usages, or 'No' to cancel {2}.",
                            Node.Text, pouListStr, args.Action == XmlTreeViewActionType.Exclude ? "exclude" : "delete"),
                        "Delete Confirm", MessageBoxButtons.YesNo);
                    if (dialogResult == DialogResult.No)
                    {
                        args.Cancel = true;
                        return;
                    }

                  
                    foreach (PouFarinehType affectedPou in affectedPous)
                    {
                        if (args.Action == XmlTreeViewActionType.DeleteInteractive || args.Action == XmlTreeViewActionType.DeleteNonInteractive)
                        {
                            DeletePouInstances(affectedPou, args.CompositeAction);
                        }
                        else if (args.Action == XmlTreeViewActionType.Exclude)
                        {
                            ShadedNode excludedNode1 = affectedPou.ExcludeFromProject(true);
                            if (excludedNode1 == null)
                            {
                                args.Cancel = true;
                                return;
                            }
                        }
                    }
                }
                //  ChangeRegistry.Instance.UnregisterUndoManager(pou.UndoManager);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        private void DeletePouInstances(PouFarinehType affectedPou, CompositeUndoRedoAction composite)
        {
            if (affectedPou.Pou.Body is BodyFbd)
            {
                Page page = affectedPou.GetPage();
                Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);

                var bodyFbd = (BodyFbd)affectedPou.Pou.Body;
                var affectedFbds = new List<FbdFunctionBlock>();
                foreach (FbdElement element in bodyFbd.FBD.Elements)
                {
                    if (element is FbdFunctionBlock && ((FbdFunctionBlock)element).Pou == Pou)
                    {
                        affectedFbds.Add((FbdFunctionBlock)element);
                    }
                }
                foreach (FbdFunctionBlock fbdFunctionBlock in affectedFbds)
                {
                    bodyFbd.FBD.Elements.Remove(fbdFunctionBlock);
                    page.Editor.UndoManager.PushAction(new ForceSaveAction(page.Editor));
                    if (fbdFunctionBlock.GoFbdElement != null)
                    {
                        fbdFunctionBlock.GoFbdElement.Remove();
                         page.Editor.UndoManager.PushAction(new ForceSaveAction(page.Editor));
                        if (composite != null)
                        {
                            if (fbdFunctionBlock.DeployedOnDevice != null)
                            {
                                composite.AddAction(
                                    new EditorDeleteDeployedFbdAction(fbdFunctionBlock.GoFbdElement.GoFbdEditor,
                                                                      fbdFunctionBlock.ContainerFbd.BodyFBD,
                                                                      new List<GoObject> { fbdFunctionBlock.GoFbdElement }));
                            }
                            else
                                composite.AddAction(new EditorDeleteFbdAction(fbdFunctionBlock.GoFbdElement.GoFbdEditor,
                                                                              fbdFunctionBlock.ContainerFbd.BodyFBD,
                                                                              new List<GoObject> { fbdFunctionBlock.GoFbdElement }));
                        }
                    }
                    //ChangeRegistry.Instance.UnregisterUndoManager(fbdFunctionBlock.InstanceVariableManager.UndoManager);
                }
             
                if (page != null)
                {
                    page.Refresh();
                }
            }
        }

        private void SetPouInstances(PouFarinehType affectedPou)
        {
            if (affectedPou.Pou.Body is BodyFbd)
            {
                if (renamedFbds == null)
                    renamedFbds = new List<FbdFunctionBlock>();

                var bodyFbd = (BodyFbd)affectedPou.Pou.Body;
                foreach (FbdElement element in bodyFbd.FBD.Elements)
                {
                    if (element is FbdFunctionBlock && ((FbdFunctionBlock)element).Pou == Pou)
                    {
                        renamedFbds.Add((FbdFunctionBlock)element);
                    }
                }
            }
        }

        private static void FillAffectedPous(ICollection<PouFarinehType> list, PouBase pou, FarinehType root)
        {
            if (root == null)
            {
                var projectNode = ProjectNode.Instance?.Node;
                if (projectNode != null)
                {
                    foreach (TreeNode node in projectNode.Nodes)
                    {
                        if (node.Tag is FarinehType)
                            FillAffectedPous(list, pou, (FarinehType)node.Tag);
                    }
                }
                return;
            }

            if (root is PouFarinehType)
            {
                var pouFarinehType = (PouFarinehType)root;
                if (pouFarinehType.Pou.DependentUserDefinedPous.Contains(pou))
                {
                    list.Add((PouFarinehType)root);
                }
            }
            else if (root is FolderFarinehType)
            {
                foreach (TreeNode node in root.Node.Nodes)
                {
                    FillAffectedPous(list, pou, (FarinehType)node.Tag);
                }
            }
        }

        private static string GetPouPath(FarinehType root)
        {
            if (root.Node.Parent.Tag is FolderFarinehType)
            {
                return GetPouPath((FarinehType)root.Node.Parent.Tag) + "." + root.Node.Text;
            }
            return root.Node.Text;
        }

        public override void DoAfterRename( XmlTreeViewAfterDoAction args)
        {


            base.DoAfterRename(args);
            var newPouName = Node.Text;
            pou.Name = newPouName;
            foreach (FbdFunctionBlock fbdFunctionBlock in renamedFbds)
            {                
                    fbdFunctionBlock.TypeName = newPouName;
                    if (fbdFunctionBlock.ActualFBInstance != null)
                        fbdFunctionBlock.ActualFBInstance.TypeName = newPouName;
                    
            }


            var page = pou.PouFarinehType.GetPage();
            if (page != null)
            {
                page.Refresh();
                var editor = page.Editor;
                if (editor is ITextualEditor textualEditor)
                    textualEditor.RefreshEditorText();

            }

        }

        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            try
            {
                if (AfterStandard1131DeleteEvent != null)
                {
                    AfterStandard1131DeleteEvent(this, null);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            base.DoAfterDelete(args);
        }

        public override void DoAfterSave( XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave(args);
                   }

        public static string GetStandard1131PouTypeName(BodyTypeEnum bodyType)
        {
            switch (bodyType)
            {
                case BodyTypeEnum.ST:
                    return "ST-unit";
                case BodyTypeEnum.Ladder:
                    return "Ladder-unit";
                case BodyTypeEnum.SFC:
                    return "SFC-unit";
                case BodyTypeEnum.IL:
                    return "IL-unit";
                case BodyTypeEnum.FBD:
                    return "FBD-unit";
                default:
                    throw new DataException(
                        string.Format("Body type '{0}' is not supported in method '{1}' of class '{2}'.",
                                      new[]
                                          {
                                              bodyType.ToString(),
                                              "GetStandard1131PouTypeName(BodyTypeEnum bodyType)",
                                              typeof (Standard1131PouFarinehType).FullName
                                          }));
            }
        }

        public static void DoAfterCompile(object sender, EventArgs args)
        {
        }

        public static void OnAfterCompile(EventArgs args)
        {
            if (CompileEvent != null)
            {
                CompileEvent(null, args);
            }
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var menuStrip = base.GetContextMenuStrip();
            if ( MainManager.TreeEditEnabled && this.Pou != null)
            {
                if (this.Pou.Body is BodyFbd)
                {
                    var showPageBreakMenu = new ToolStripMenuItem("Show Page Breaks");
                    showPageBreakMenu.Click += ShowPageBreak;
                    showPageBreakMenu.Checked = PouBase.PageBreakVisibility;
                    menuStrip.Items.Add(showPageBreakMenu);
                }
                if (Pou.Body != null)
                {
                    
               
                    
                    menuStrip.Items.Add(new ToolStripSeparator());
                    var selectVarForExport = new ToolStripMenuItem("Select Variables for Export/Import to Excel");
                    selectVarForExport.Click += HandleSelectVarForExport;
                    menuStrip.Items.Add(selectVarForExport);
                }
            }
            var findMenuItem = new ToolStripMenuItem("Find Usage");
            findMenuItem.Click += FindUsageItem_Click;
            menuStrip.Items.Add(findMenuItem);

            var pageSetupItem = new ToolStripMenuItem("Page Setup...");
            pageSetupItem.Click += PageSetupClick;
            menuStrip.Items.Add(pageSetupItem);
            
            var printPreviewItem = new ToolStripMenuItem("Print Preview");
            printPreviewItem.Click += PrintPreviewClick;
            menuStrip.Items.Add(printPreviewItem);
            
         
            
            return menuStrip;
        }

        [Browsable(false)]
        public string ManIDDeviceId
        {get
        {
            string manIdDeviceId = FunctionBlockDepository.DefaultManIdDevId;
            return manIdDeviceId;
        }
        }

        private void UpdateExistingInstancesDeviceBlock_Clicked(object sender, EventArgs e)
        {
            string manIdDeviceId = ManIDDeviceId;
            string devId = manIdDeviceId.Substring(6).ToUpper();
            string manId = manIdDeviceId.Substring(0, 6).ToUpper();
            uint dditemId = Pou.DDItemID;
            string fbId = manId + "." + devId + "." + dditemId;
        }

        private void HandleSelectVarForExport(object sender, EventArgs e)
        {
            if (pou == null)
                return;
            var selectionForm = ExcelExportParameterSelectionFrom.GetInstance(pou);
            selectionForm.ShowForm();
        }

        private static void CopyAll(DirectoryInfo source, DirectoryInfo target)
        {
            // Check if the target directory exists, if not, create it.
            if (Directory.Exists(target.FullName) == false)
            {
                Directory.CreateDirectory(target.FullName);
            }

            // Copy each file into it’s new directory.
            foreach (FileInfo fi in source.GetFiles())
            {
                fi.CopyTo(Path.Combine(target.ToString(), fi.Name), true);
            }

            // Copy each subdirectory using recursion.
            foreach (DirectoryInfo diSourceSubDir in source.GetDirectories())
            {
                DirectoryInfo nextTargetSubDir =
                    target.CreateSubdirectory(diSourceSubDir.Name);
                CopyAll(diSourceSubDir, nextTargetSubDir);
            }
        }



        public override object GetPropertyObject()
        {
            return pou;
        }

        private void PageSetupClick(object sender, EventArgs e)
        {
            if (Pou.Body.EditorBase != null)
            {
                if ((Pou.Body.EditorBase is GoFbdEditorBase) &&
                    ((GoFbdEditorBase) Pou.Body.EditorBase).PrintManager != null)
                    ((GoFbdEditorBase) Pou.Body.EditorBase).PrintManager.PageSetupDialog.ShowDialog();
                else if ((Pou.Body.EditorBase is SFCLDEditorBase) &&
                         ((SFCLDEditorBase) Pou.Body.EditorBase).PrintManager != null)
                    ((SFCLDEditorBase) Pou.Body.EditorBase).PrintManager.PageSetupDialog.ShowDialog();
                else if (Pou.Body.EditorBase is IPrintable printableEditor && printableEditor.PrintManager != null)
                    printableEditor.PrintManager.PageSetupDialog.ShowDialog();
                else return;

                MainManager.Instance.UpdatePageBreakVisibility();
            }
        }

        private void PrintPreviewClick(object sender, EventArgs e)
        {
            if (Pou.Body.EditorBase == null)
                return;
            //            if (Pou.Body.EditorBase is CodeEditor&& ((FFB.ST_IL.Editor.CodeEditor)Pou.Body.EditorBase).PrintPreview();))
            ((IEditor)Pou.Body.EditorBase).PrintPreview();

            //((GoFbdEditorBase)Pou.Body.EditorBase).pri
        }

        protected void ShowPageBreak(object sender, EventArgs e)
        {
            if (this.Pou != null && this.Pou.Body is BodyFbd)
                PouBase.PageBreakVisibility = !PouBase.PageBreakVisibility;

            MainManager.Instance.UpdatePageBreakVisibility();
        }
      

       

    }
}
