using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFD;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Progress;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer.Save;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.Properties;
using DXS.PCE.UndoRedo;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.UndoRedo.Tree;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public abstract class PouFarinehType : DiskFarinehType
    {
#region Fields

        protected PouBase pou;
       // protected PouVCItem pouVCItem;
        protected string parentPathAfterLatestSave;
        protected bool excluded;
        protected ShadedNode excludedNode;
#if TestScript
        private EditorScriptManager _editorScriptManager;
#endif
#endregion

#region Properties


#if TestScript
        [Browsable(false)]
        public EditorScriptManager EditorScriptManager
        {
            get
            {
                if (_editorScriptManager == null)
                    _editorScriptManager = new EditorScriptManager();
                return _editorScriptManager;
            }
        }
#endif
        //[Browsable(false)]
        //public PouVCItem PouVCItem
        //{
        //    get { return pouVCItem; }
        //}

        [Browsable(false)]
        public BodyFbd BodyFBD
        {
            get
            {
                if (pou != null && pou.Body != null && pou.Body is BodyFbd)
                    return pou.Body as BodyFbd;
                return null;
            }
        }

        [Browsable(false)]
        public bool PouLoaded
        {
            get
            {
                return pou != null;
            }
        }

        [Browsable(false)]
        public XmlDocument XmlDocument
        {
            get; set;
        }

        [Browsable(false)]
        public List<string> DependentPous
        {
            get
            {
                if(XmlDocument==null)
                    return new List<string>();
                var res = PouBase.GetDependentPous(XmlDocument.DocumentElement);
                return res;
            }
        }

        [Browsable(false)]
        public List<string> DependentUnloadedPous
        {
            get
            {
                var depPous = DependentPous;
                var res = new List<string>();
                var availableBlocks = DataTypes.Depository.BlockDepository.Instance.UserDefinedPous.Names;
                foreach (string depPou in depPous)
                {
                    if (availableBlocks.IndexOf(depPou)<0)
                        res.Add(depPou);
                }
                return res;
            }
        }

        private bool loadPouEnebled = true;
        [Browsable(false)]
        public bool LoadPouEnabled
        {
            get
            {
                //return true;
                return loadPouEnebled;
            }
            set
            {
                loadPouEnebled = value;
            }
        }

        internal void LoadPou(bool addToDepository=true)
        {
            if (LoadPouEnabled)
            {
                pou = PouBase.LoadPouFrom(PouName, PouFilePath, null);
                Node.Text = NodeName ;
                {
                    pou.PouFarinehType = this;
                    if (addToDepository)
                        AddPouToDepository();
                }
            }
        }

        private void AddPouToDepository()
        {
            if (  BlockDepository.Instance.FunctionBlockDepository.GetBlock(
                    FunctionBlockDepository.DefaultManIdDevId, pou.Name) == null)
                BlockDepository.Instance.FunctionBlockDepository.AddFB(pou,
                                                                       FunctionBlockDepository.
                                                                           DefaultManIdDevId);
            
        }

        [Browsable(false)]
        public PouBase Pou
        {
            get
            {
                if (pou == null)
                {
                    //                    if (BlockDepository.Instance[pou.Body])
                    if (LoadPouEnabled)
                    {
                        var oldVal = LoadPouEnabled;
                        LoadPouEnabled = false;
                        if (!File.Exists(PouFilePath))
                        {
                            MainManager.WriteError("File \""+PouFilePath+"\" is missing, Failed to load \""+Path.GetFileName(PouFilePath)+"\"");
                            return null;
                        }
                        pou = PouBase.LoadPouFrom(PouName, PouFilePath, null);
                        LoadPouEnabled = oldVal;
                    }
                }
                return pou;
            }
            set
            {
                pou = value;
            }
        }

        [Browsable(false)]
        public string PouName
        {
            get
            {
                return NodeName;
            }
        }

        [Browsable(false)]
        public string PouFileName
        {
            get
            {
                if (!NodeName.ToLower().EndsWith(".pou"))
                    return NodeName + ".pou";
                return NodeName;
            }
        }

        [Browsable(false)]
        public string PouFilePath
        {
            get { return Append(ParentPath, PouFileName); }
        }

        [Browsable(false)]
        public bool Encrypted
        {
            get { return pou!=null? pou.isEncrypted:false; }
            set
            {
                if (value)
                {
                    DialogResult result = DialogManager.Show("If you choose to encrypt a function block, you will not be" +
                                                          " able to edit it again.\nAre you sure you want to encrypt it?",
                                                          "Confirm Encryption",
                                                          MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning,
                                                          MessageBoxDefaultButton.Button1);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes &&pou!=null)
                    {
                        pou.isEncrypted = true;
                        CloseEncryptedEditors();
                    }
                }
                else
                {
                    if (pou.isEncrypted)
                    {
                        DialogManager.Show("You are not permitted to decrypt an encrypted function block.",
                                        "Action Forbidden", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }
                    pou.isEncrypted = false;
                }
            }
        }

        [Browsable(false)]
        public string ParentPathAfterLatestSave
        {
            get { return parentPathAfterLatestSave; }
            set { parentPathAfterLatestSave = value; }
        }

        [Browsable(false)]
        public bool Excluded
        {
            get { return excluded; }
        }

        [Browsable(false)]
        public ShadedNode ExcludedNode
        {
            get { return excludedNode; }
        }

        internal float ExpectedExternalCodeVersion
        { get; set; }

        [DisplayName("Expected Code Version")]
        public float ExpectedExternalCodeVersionInteractive
        {
            get
            {
                return ExpectedExternalCodeVersion;
            }
            set { ExpectedExternalCodeVersion = value; }
        }

      /*  [Browsable(false)]
        public string Password
        {
            get
            {
                if (Pou == null)
                    return "";
                return Pou.Password;
            }
            set 
            {
                if (Pou == null)
                    return ;
                Pou.Password = value;
            }
        }

        public bool PasswordUnlocked
        {
            get
            {
                if (Pou == null)
                    return false;
                return Pou.PasswordUnlocked;
            }
            set {
                if (Pou==null)
                    return; 
            }
        }

        
        public string PasswordForPropertyGrid
        {
            get
            {
                if (Pou == null)
                    return "";
                return Pou.PasswordForPropertyGrid;
            }
            set
            {
                if (Pou == null)
                    return;
                Pou.PasswordForPropertyGrid = value;
            }
        }
        */

#endregion

#region Methods

        public PouFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView): base(node, extraObject, treeView)
        {
            if (node != null)
            {
                //pouVCItem = new PouVCItem(this);
                if (extraObject is PouBase)
                {
                    Pou = (PouBase)extraObject;
                }
            }
        }

        private static void CloseEncryptedEditors()
        {
            // it should close the Editors and make them unedittable from now on if they belong
            // to this POU.
            //// if the POU being encrypted is SFC, it should also close the 
            /// transitions and actions related to it :
            foreach (Page p in DesktopManager.Instance.Pages)
            {
                if (p.Editor != null && p.Editor.BodyBase != null)
                {
                    if (p.Editor.BodyBase.PouBase.isEncrypted)
                        p.Dispose();
                }
            }
        }

        public override string PhysicalPath
        {
            get { return this.NodePath + ".pou"; }
        }

        protected override bool NewCopyNodeNameIsRequired()
        {
            return true;
        }
      
        private static bool IsActionDragDropFromLibraryToGlobalLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddDragDropCopy
                   && args.ParentNode.Tag is FfbFolder
                   && args.TargetNode.Tag is FunctionBlockFolder;
        }

        private static bool IsActionLoadGlobalLibrary(XmlTreeViewBeforeDoAction args)
        {
            return args.Action == XmlTreeViewActionType.AddExternal
                   && args.ParentNode.Tag is FunctionBlockFolder;
        }

        public override void DoBeforeAdd(XmlTreeViewBeforeDoAction args)
        {
            try
            {
                if (args.Action != XmlTreeViewActionType.AddExternal)
                {
                    base.DoBeforeAdd(args);
                    if (args.Cancel)
                    {
                        return;
                    }
                }
                // Checking that the name of the node to be added is unique through the tree
                // TODO: Change this policy
                if (!IsActionDragDropFromLibraryToGlobalLibrary(args)
                    && !IsActionLoadGlobalLibrary(args)
                    && args.Action != XmlTreeViewActionType.AddDragDropMove)
                {
                    if (!treeView.IsNodeNameNew(args.NameOfNodeToBeAdded, PouRoot(args.ParentNode), true))
                    {
                        DialogManager.ShowError(
                            string.Format("A node with name '{0}' already exists in tree.", args.NameOfNodeToBeAdded));
                        args.Cancel = true;
                        return;
                    }
                }
                //Added By Alireza for the sake of Connectivity with HPI
                return;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
           
        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            try
            {
                base.DoAfterAdd(args);
                if (args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    if (pou == null)
                    {
                        Pou = CreatePou();
                        if (args.AddedNode.Text != "Nothing" && args.AddedNode.Text != Pou.Name)                        
                        {   
                            Pou.Name = args.AddedNode.Name;
                            Pou.PouFileName = Pou.Name;
                        }
                        NameAndNodeText = Pou.Name;
                        Pou.DDItemID = 0;
                        Pou.PouFarinehType = this;
                    }
                    else
                    {
                        BlockDepository.Instance.AddPou(pou /*, FunctionBlockDepository.DefaultManIdDevId*/);
                    }
                    if (Pou != null)
                        NameAndNodeText = GetLastToken(Pou.Name);
                    
                    var addFileSaveAction = new AddFileSaveAction(PouFilePath, this);
                    //Alireza
                    string projectFullPath = MainManager.CurrentProject.FullPath;
                    string temp = projectFullPath.Replace(MainManager.CurrentProject.Name + "\\", "");
                   


                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFileSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddXml)//Variable 
                {
                    try
                    {
                        long t1 = DateTime.Now.Ticks;
                        if (File.Exists(PouFilePath)) //ke900206
                        {
                            if (LoadPouEnabled)
                                Pou = PouBase.LoadPouFrom(GetFullyQuilifiedName(GetLastToken(NodePath)), PouFilePath, this);
                            else
                            {
                                Node.Text = NodeName + " (Loading...)";
                                MainManager.WriteInfo("Suspending load " + this.Name + "....");

                                XmlDocument = new XmlDocument();
                                try
                                {
                                    XmlDocument.Load(PouFilePath);
                                }
                                catch (Exception e)
                                {
                                    Main.Migrate.MainManager.WriteError(e);
                                    throw;
                                }
                            }
                        }
                        else if (Pou == null ||!LoadPouEnabled) //ke900206
                        {
                            var parent = (XmlTreeNode) args.AddedNode.Parent;

                            XmlTreeView.Instance.DeleteTreeNode(args.AddedNode);

                            var treeNodeType =
                                (ControlLibrary.XmlTreeView.XmlTreeNodeType) treeView.TreeNodeTypes["corrupted-file"];

                            var childTreeNode = new XmlTreeNode(args.AddedNode.Name, treeNodeType);
                            childTreeNode.Name = args.AddedNode.Name;
                            childTreeNode.PrimaryImageKey = treeNodeType.Icon;
                            childTreeNode.Tag = new CorruptedFile(PouFilePath, childTreeNode);

                            if (parent != null)
                                //parent.Nodes.Add(childTreeNode);
                                XmlTreeView.Instance.AddChildToParentNode(parent, childTreeNode);
                            UpdateMainPageProgressBar();
                            return;

                        }
                        long t2 = DateTime.Now.Ticks;
                        //  pou.DDItemID = 0;
                        if (pou != null) //ke800207
                        {
                            pou.PouFarinehType = this;
                           //ke900821 AddPouToDepository2();

                            pou.loadTime = t2 - t1;
                        }
                    }
                    catch (Exception e)
                    {
                        throw new DataException(string.Format("Unable to load Pou file '{0}'."+e.Message, PouFilePath));
                    }
                    if (pou!=null)
                        NameAndNodeText = GetLastToken(pou.Name);
                    parentPathAfterLatestSave = ParentPath;
                }
                else if (args.ActionType == XmlTreeViewActionType.AddExternal)
                {
                    if (Pou == null)
                    {
                        Pou = PouBase.LoadPouFrom(GetFullyQuilifiedName(GetLastToken(NodePath)), PouFilePath, this);
                    }
                    pou.PouFarinehType = this;
                    if ( pou.PouType == PouType.FunctionBlock)
                        BlockDepository.Instance.FunctionBlockDepository.AddFB(pou, FunctionBlockDepository.DefaultManIdDevId);
                    NameAndNodeText = GetLastToken(pou.Name);
                    var addFileSaveAction = new AddFileSaveAction(PouFilePath, this);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFileSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropCopy)
                {
                    NameAndNodeText =
                        treeView.NewCopyNodeName(node.Text,
                                                 MainManager.Instance.ProjectExplorerTree.GetHSENetworkRoot().Node,
                                                 true);
                    Pou = ((PouFarinehType)args.DraggedNode.Tag).pou.Clone("dummy");
                    pou.DDItemID = 0;
                    pou.PouFarinehType = this;
                    pou.Name = node.Text;
                    //if (MainManager.FileAccessor != null)
                    //{
                    //    PouVCItem.SetAsAdded();
                    //}
                    var addFileSaveAction = new AddFileSaveAction(PouFilePath, this);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFileSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropMove)
                {
                    //if (MainManager.FileAccessor != null)
                    //{
                    //    PouVCItem.SetAsMoved(args.ParentBeforeDrag);
                    //}
                    string from = ((DiskFarinehType)args.ParentBeforeDrag.Tag).NodePath + "\\" + NodeName + ".pou";
                    var moveFileSaveAction = new MoveFileSaveAction(from, PouFilePath);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(moveFileSaveAction);
                }
                // If the pou does not have a DDItemID and it is not a control strategy,
                // then assign a DDItemID that is above 2000 to it.
                if (Pou != null)
                    if (Pou.DDItemID == 0 && !(Pou.Body is BodyFFD))
                    {
                        uint dditemid = BlockDepository.Instance.FunctionBlockDepository.GetNewDDItemID();
                        Pou.DDItemID = dditemid;
                    }
            }
            catch (Exception e)
            {
                UpdateMainPageProgressBar();
                MainManager.WriteError(e);
                throw;
            }
            UpdateMainPageProgressBar();
        }

        internal void AddPouToDepository2()
        {
            if (   BlockDepository.Instance.FunctionBlockDepository.GetBlock(
                    FunctionBlockDepository.DefaultManIdDevId, pou.Name) == null)
                BlockDepository.Instance.FunctionBlockDepository.AddFB(pou,
                                                                       FunctionBlockDepository.
                                                                           DefaultManIdDevId);           
        }


        private static void UpdateMainPageProgressBar()
        {
            ProgressBarManager.Instance.itemProgressBarAdd(1);
            if (ProgressBarManager.Instance.itemProgressBarGetValue() == ProgressBarManager.Instance.itemProgressBarGetMax())
            {
                Thread.Sleep(500);
                ProgressBarManager.Instance.itemProgressBarSetVisibility(false);
                ProgressBarManager.Instance.itemProgressBarSetValue(0);

            }
            Application.DoEvents();

        }

        public override void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
            var shouldReturn = false;
            var message = "";
            var additionalInfo = "";
            if (!treeView.IsNodeNameNew(args.NewLabel, PouRoot(node.Parent), true))
            {
                shouldReturn = true;
                message = "A node with name " + args.NewLabel + " already exists in tree.";
            }
            else if (!NameValidityChecker.IsValidUnreservedName(args.NewLabel, null, StructureType.Pou,out additionalInfo))
            {
                shouldReturn = true;
                message = args.NewLabel + " is an invalid name.";
            }
            if (shouldReturn)
            {
                DialogManager.ShowInfo(message);
                args.Cancel = true;
                return;
            }
            base.DoBeforeRename(args);
            try
            {
                if (Pou != null && (Pou.UserDefined && BlockDepository.Instance.UserDefinedPous[args.NewLabel] != null && BlockDepository.Instance.UserDefinedPous[args.NewLabel] != Pou)
                    || Pou.IdentifierExists(args.NewLabel))
                    args.Cancel = true;

                if (args.Cancel)
                {
                    return;
                }
                if (args.NodeToBeRenamed.Text.ToLower().Trim() == args.NewLabel.ToLower().Trim())
                    return;
                if (!treeView.IsNodeNameNew(args.NewLabel, PouRoot(node.Parent), true))
                {
                    DialogManager.ShowError(string.Format("A node with name '{0}' already exists in tree.", args.NewLabel));
                    args.Cancel = true;
                }
                //bool success = PouVCItem.LockItem(LockType.Rename);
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

        public override void DoAfterRename(XmlTreeViewAfterDoAction args)
        {
            try
            {
                if (pou != null)
                {
                    pou.Name = GetFullyQuilifiedName(node.Text);
                }
                if (node.Tag is FarinehType)
                {
                    Page page = GetPage();
                    if (page != null)
                    {
                        page.Text = Pou.Name;
                        page.Name = Pou.Name;
                    }
                }

                MainManager.PropertyGrid.Refresh();

                //if (MainManager.FileAccessor != null)
                //{
                //    pouVCItem.SetAsRenamed(args.PreviousLabel);
                //}
                var renameFileSaveAction = new RenameFarinehTypeSaveAction(this,PouFilePath, args.PreviousLabel);
                if (args.ActionType!=XmlTreeViewActionType.GetRenameFromPS)
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(renameFileSaveAction);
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
                pou.DoBeforeDelete();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            try
            {
                ClearUndoManager();
                RemoveAndDisposePage();
                //MainManager.MainPage.watchContainer.Visible = false; // TODO: delete watch KAROO?
                if (pou != null)
                {
                    BlockDepository.Instance.Remove(pou);
                    if (pou.Category == "User Defined")
                        BlockDepository.PropagateRemovePouToBlocks(pou.Name);
                }
                MainManager.Instance.InitializeToolbars(true);

                try
                {
                    //if (MainManager.FileAccessor != null)
                    //{
                    //    pouVCItem.SetAsDeleted(args.ParentBeforeDelete);
                    //}
                    //else
                    //{
                    //    pouVCItem.UnsetEvents(((FarinehType)args.ParentBeforeDelete.Tag).VCItem);
                    //}
                }
                catch (Exception e)
                {

                    MainManager.WriteError(e);
                }

                if (args.ActionType == XmlTreeViewActionType.DeleteInteractive)
                {
                    var deleteFileSaveAction = new DeleteFileSaveAction(PouFilePath);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(deleteFileSaveAction);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void DoAfterSave( XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave( args);
            try
            {
                UpdateMainPageProgressBar();
                parentPathAfterLatestSave = ParentPath;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override bool DoAfterPropertyChanged()
        {
            if (MainManager.FileAccessor != null)
            {
                //Added by Alireza fpr the sake of PCE HPI communication 
                bool success = true;
                // bool success = PouVCItem.LockItem(LockType.Edit);
                if (!success)
                {
                    DialogManager.ShowError(string.Format("Unable to lock '{0}'. Property change failed.", NodeName));
                    return false;
                }
                //PouVCItem.CheckOut(true, true);
                return true;
            }
            return true;
        }

        protected override bool Exists(string path)
        {
            return Directory.Exists(path + ".pou") || File.Exists(path + ".pou");
        }

        protected abstract PouBase CreatePou();

        //protected abstract BlockStandardTypeEnum GetBlockStandardType();

        public string GetRelativePath()
        {
            string relativePath = ParentPath;
            if (relativePath.StartsWith(ProjectRootPath))
            {
                relativePath = relativePath.Remove(0, ProjectRootPath.Length);
                if (relativePath.StartsWith("\\"))
                {
                    relativePath = relativePath.Remove(0, 1);
                }
            }
            return relativePath;
        }

        public string GetFullyQuilifiedName(string name)
        {
            //            return GetRelativePath() + "\\" + name;
            return name;
        }

        private void ShowRelativeIndexes(Object sender ,EventArgs eventArgs)
        {
            var res = "";
            foreach (VariableBase variableBase in Pou.VariableManager.LinearVariableListByRelativeIndex)
            {
                res += ((!string.IsNullOrEmpty(res)) ? ", " : "") + variableBase.Name + " = " + variableBase.RelativeIndex;
            }
            var f = new Form();
            //var l = new Label();
            RichTextBox richTextBox = new RichTextBox();
            richTextBox.Text = pou.Name + "\r\n" + res;
            f.Controls.Add(richTextBox);
            richTextBox.AutoSize = true;
            richTextBox.Multiline = true;
            richTextBox.Dock = DockStyle.Fill;
            
            f.ShowDialog();

        }
        public override ContextMenuStrip GetContextMenuStrip()
        {
            ContextMenuStrip menuStrip = base.GetContextMenuStrip();
            
            if (!MainManager.TreeEditEnabled)
                return menuStrip;
            if ( !(node.Tag is GeneralUnit) && File.Exists(PouFilePath) && MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes.Count == 1)
            {
                var exculde = new ToolStripMenuItem("Exclude From Project");
                menuStrip.Items.Add(new ToolStripSeparator());
                menuStrip.Items.Add(exculde);
                exculde.Click += ExcludeClicked;

            }
        

            var viewRelIndexes = new ToolStripMenuItem("Show Relative Indexes");
            menuStrip.Items.Add(viewRelIndexes);
            viewRelIndexes.Click += ShowRelativeIndexes;

            var saveShowHidExecOrder = new ToolStripMenuItem((Pou.ShowExecOrder?"Hide":"Show")+ " Execution Order");
            menuStrip.Items.Add(saveShowHidExecOrder);
            saveShowHidExecOrder.Enabled = Pou.Body != null && Pou.Body.EditorBase != null;
            saveShowHidExecOrder.Click += new EventHandler((sender,eventargs)=>{
                Pou.ShowExecOrderForPropertyGrid = !Pou.ShowExecOrderForPropertyGrid;
            });
        
            return menuStrip;
        }

        private void SaveUnEncyptedClicked(object sender, EventArgs e)
        {
            SaveFileDialog sd = new SaveFileDialog();
            var dr = sd.ShowDialog();
            if (dr==DialogResult.OK || dr==DialogResult.Yes)
            {
                var destFile = sd.FileName;
                Pou.StoreTo(false, destFile);
            }
        }

        private void ExcludeClicked(object sender, EventArgs e)
        {
            var excludeConfirmation = DialogManager.ShowQuestion3Button("Are you sure you want to exclude \"" + this.PouName + "\"?",
                                               "Exclude Confirmation");
            if (excludeConfirmation!=DialogResult.Yes)
                return;
            
            foreach (XmlTreeNode xmlTreeNode in MainManager.Instance.ProjectExplorerTree.XmlTreeView.SelectedNodes)
            {
                if (xmlTreeNode.Tag is PouFarinehType)
                {
                    var pouFarinehType = (xmlTreeNode.Tag as PouFarinehType);
                    pouFarinehType.ExcludeFromProject(true);
                }
            }             
        //    ExcludeFromProject(true);
        }

        public ShadedNode ExcludeFromProject()
        {
            if (Excluded)
                if (ExcludedNode != null)
                    return ExcludedNode;
                else
                    return new ShadedFile(null, null, null);
            excluded = true;
            if (Pou.Body.Page != null)
            {
                Pou.Body.Page.Close();
            }
            /*              
            foreach (XmlTreeNode treeNode in treeView.SelectedNodes)
            {
                if (treeNode.Tag is DiskFarinehType && treeNode.Tag != this)
                {
                    DiskFarinehType cNode = (DiskFarinehType) treeNode.Tag;
                    cNode.ExcludeFromProject(addUndoRedoAction);                    
                }
                else
                    continue;
                
            }*/

            try
            {

                if (Node.Parent.Nodes.ContainsKey(Node.Text + ".Pou") ||
                    Node.Parent.Nodes.ContainsKey(Node.Text + ".POU"))
                {
                    DialogManager.ShowError("A node with same name already exists!", "Error");
                    excluded = false;
                    return null;
                }
            }
            catch (Exception e)
            {

                MainManager.WriteError(e);
            }
            pou.StoreTo(ParentPath, ActionSaveMode.Replace);
            pou.DoBeforeExclude();
            string shadedFilename = Resources.PCE_ProjectExplorer_NodeTypes_ShadedFile;
            string pouExtention = Resources.PCE_FileExtenstions_Pou;


            XmlTreeNode parentBeforeDelete =
                treeView.DeleteNonInteractive(Node, false);

            if (parentBeforeDelete == null)
            {
                excluded = false;
                return null;
            }

            XmlNode xmlNode = ((FarinehType)node.Tag).GetXmlNodeWithGuid();
            XmlTreeNode temp =
                treeView.AddNonInteractiveToTreeNode(shadedFilename, node.Text + pouExtention, "", "", parentBeforeDelete,
                false, false, xmlNode as XmlElement);
            temp.Name = temp.Text;
            node = temp;
            return temp.Tag as ShadedNode;
        }


        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction)
        {
            if (BodyFBD != null && BodyFBD.Elements != null)
            {
                var comAction = new CompositeUndoRedoAction();
                foreach (var elem in BodyFBD.Elements)
                {
                    var block = elem as FFB.FBD.Control.FbdFunctionBlock;
                                 }
            }
            
            excludedNode = ExcludeFromProject();
            if (addUndoRedoAction)
            {
                TreeExcludeAction treeExcludeAction = new TreeExcludeAction(excludedNode, TreeView.UndoManager, TreeView);
                TreeView.PushAction(treeExcludeAction);
            }
            return excludedNode;
        } 
        
        public override ShadedNode ExcludeFromProject(bool addUndoRedoAction, CompositeUndoRedoAction compositeUndoRedoAction)
        {
            excludedNode = ExcludeFromProject();
            if (addUndoRedoAction && compositeUndoRedoAction != null)
            {
                TreeExcludeAction treeExcludeAction = new TreeExcludeAction(excludedNode, TreeView.UndoManager, TreeView);
                compositeUndoRedoAction.AddAction(treeExcludeAction);
            }
            return excludedNode;
        }

        public override Page GetPage()
        {
            if ((Pou == null || Pou.Body == null) && MainManager.LoadingByNewThread)
            {
                DialogManager.ShowError(string.Format("Pou '{0}' is not Loaded due to Errors in Load, So it can not be opened.", Node != null ? Node.Text : ""),
                                "Project Not Load Complete");
                return null;
            }
            if (Pou == null || Pou.Body == null)
            {
                return null;
            }
            Page page = Pou.Body.GetPage();
            return page;
        }

        public void ReloadPou()
        {
            MainManager.Loading = true;
            if (ParentPathAfterLatestSave != null)
            {
               // BlockDepository.Instance.FunctionBlockDepository.RemoveFB(pou,FunctionBlockDepository.DefaultManIdDevId);
                Pou = PouBase.LoadPouFrom(pou, ParentPathAfterLatestSave + "\\" + pou.Name + ".pou", this);
               // BlockDepository.Instance.FunctionBlockDepository.AddFB(pou, FunctionBlockDepository.DefaultManIdDevId);
                if (pou != null)
                    pou.PouFarinehType = this;
            }
            else
            {
                BlockDepository.Instance.FunctionBlockDepository.RemoveFB(pou, FunctionBlockDepository.DefaultManIdDevId);
                Pou = CreatePou();
                pou.PouFarinehType = this;
                pou.Name = NodeName;
            }
            MainManager.Loading = false;
        }

        public bool SavePouToDisk()
        {
            if (ParentPathAfterLatestSave == null)
            {
                if (!Directory.Exists(ParentPath))
                {
                    Directory.CreateDirectory(ParentPath);
                    ParentPathAfterLatestSave = ParentPath;
                }
                return Pou.StoreTo(ParentPath, ActionSaveMode.Insert);
            }
            else
            {
                return Pou.StoreTo(ParentPathAfterLatestSave, ActionSaveMode.Replace);
            }
        }

        protected void FindUsageItem_Click(object sender, EventArgs e)
        {
            var result = ProjectSearcher.Search(SearchArg.Tag, null, "", Pou.DisplayName, "");
            SearchResultControl.showResults(result, 0);
        }

        public void AddForceSaveAction()
        {
            var page = Pou.Body.GetPage();
            try
            {
                DesktopManager.Instance.OpenEditor(page, "", null);
                DesktopManager.ShowEditor(page);
                page.Editor.UndoManager.PushAction(new ForceSaveAction(MainManager.Instance.ProjectExplorerTree.XmlTreeView));
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        
#endregion

     
    }
}
