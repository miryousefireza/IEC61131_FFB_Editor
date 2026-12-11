using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Preferences;
using DevComponents.DotNetBar;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL.Editor;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;
using Northwoods.Go;

namespace DXS.PCE.Main.Docking
{
    public class DesktopManager
    {
        private EditorPageCollection pages = new EditorPageCollection();
        private static DesktopManager instance;
        private readonly Hashtable undoStacksToPages = new Hashtable();
        // Keep document membership synchronized with the real legacy Page lifecycle.
        // The native host will consume this model; the current Syncfusion UI remains active until then.
        private readonly DocumentGroupLayoutModel documentLayout = new DocumentGroupLayoutModel();
        private PendingDocumentGroupLayoutRestore pendingDocumentLayoutRestore;
        private bool suppressDocumentLayoutPersistence;
        private bool documentLayoutPersistenceSuspended;

        public static DesktopManager ExistingInsance
        {
            get
            {
                return instance;
            }
        }
        public EditorPageCollection Pages
        {
            get { return pages; }
            set
            {
                if (ReferenceEquals(pages, value))
                    return;

                // Pages can be replaced by legacy callers. Reconcile model membership
                // without losing the group of Page instances retained by the new collection.
                if (pages != null)
                {
                    var previousPages = new List<Page>(pages);
                    foreach (Page previousPage in previousPages)
                    {
                        if (value == null || !value.Contains(previousPage))
                            RemoveDocumentLayoutPage(previousPage);
                    }
                }

                pages = value;

                if (pages != null)
                {
                    foreach (Page page in pages)
                        RegisterDocumentLayoutPage(page);
                }
            }
        }

        internal DocumentGroupLayoutModel DocumentLayout
        {
            get { return documentLayout; }
        }

        internal void BeginDocumentLayoutRestore(DocumentGroupLayoutState state)
        {
            documentLayoutPersistenceSuspended = false;
            suppressDocumentLayoutPersistence = true;
            try
            {
                pendingDocumentLayoutRestore = documentLayout.BeginRestore(state);
                if (pendingDocumentLayoutRestore.IsComplete)
                    pendingDocumentLayoutRestore = null;
            }
            finally
            {
                suppressDocumentLayoutPersistence = false;
            }

            if (pendingDocumentLayoutRestore == null)
                SaveDocumentLayoutState();
        }

        internal void ResetDocumentLayoutForProject()
        {
            var emptyLayout = new DocumentGroupLayoutModel().CaptureState(document => null);
            BeginDocumentLayoutRestore(emptyLayout);
        }

        internal void ResumeDocumentLayoutPersistence()
        {
            documentLayoutPersistenceSuspended = false;
        }

        internal void SaveDocumentLayoutState()
        {
            if (documentLayoutPersistenceSuspended || pendingDocumentLayoutRestore != null ||
                MainManager.CurrentProject == null ||
                String.IsNullOrWhiteSpace(MainManager.CurrentProject.FileName))
                return;

            DocumentGroupLayoutState state;
            try
            {
                state = documentLayout.CaptureState(document =>
                {
                    string key;
                    return TryGetDocumentLayoutKey(document as Page, out key) ? key : null;
                });
            }
            catch (InvalidOperationException)
            {
                // Do not replace a previously valid layout if a live Page has no
                // stable identity yet or two Pages expose the same persisted key.
                return;
            }

            try
            {
                DocumentGroupLayoutStore.Save(MainManager.CurrentProject.FileName, state);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal void SuspendDocumentLayoutPersistence()
        {
            documentLayoutPersistenceSuspended = true;
        }

        internal void RestorePendingDocumentPages()
        {
            PendingDocumentGroupLayoutRestore pending = pendingDocumentLayoutRestore;
            if (pending == null || MainManager.CurrentProject == null)
                return;

            var containersByKey = new Dictionary<string, BodyContainer>(StringComparer.Ordinal);
            var ambiguousKeys = new HashSet<string>(StringComparer.Ordinal);
            Action<BodyContainer> registerContainer = container =>
            {
                if (container == null || String.IsNullOrWhiteSpace(container.ExistingUId))
                    return;

                string key = "body-container:" + container.ExistingUId;
                if (containersByKey.ContainsKey(key))
                    ambiguousKeys.Add(key);
                else
                    containersByKey.Add(key, container);
            };

            foreach (PouBase pou in BlockDepository.Instance.DefaultDevicePous)
            {
                registerContainer(pou);
                if (pou.Actions != null)
                    foreach (SFCAction action in pou.Actions)
                        registerContainer(action);
                if (pou.Transitions != null)
                    foreach (Transition transition in pou.Transitions)
                        registerContainer(transition);
            }

            foreach (string key in pending.GetRemainingDocumentKeys())
            {
                if (ambiguousKeys.Contains(key))
                    continue;

                BodyContainer container;
                if (!containersByKey.TryGetValue(key, out container) || container.Body == null)
                    continue;

                try
                {
                    Page page = container.Body.GetPage();
                    if (page != null)
                        OpenEditor(page, String.Empty, null);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }

                if (pendingDocumentLayoutRestore == null)
                    break;
            }

            if (pendingDocumentLayoutRestore != null)
            {
                int skipped = documentLayout.CompleteRestoreSkippingMissing(pendingDocumentLayoutRestore);
                pendingDocumentLayoutRestore = null;
                if (skipped > 0)
                    MainManager.WriteInfo("Skipped " + skipped + " saved document(s) that no longer exist in the loaded project.");
                SaveDocumentLayoutState();
            }

            Page activePage = documentLayout.ActiveDocument as Page;
            if (activePage != null)
                MainManager.WindowLayoutHost?.SelectMdiChildTab(activePage);
        }

        private void OnDocumentLayoutChanged(object sender, EventArgs e)
        {
            if (suppressDocumentLayoutPersistence || documentLayoutPersistenceSuspended ||
                pendingDocumentLayoutRestore != null)
                return;

            SaveDocumentLayoutState();
        }

        private void RegisterDocumentLayoutPage(Page page)
        {
            if (page == null)
                return;

            // A persisted layout may be loaded before its Page forms exist. Resolve
            // the saved stable key as each real Page is opened after project load.
            string documentKey;
            if (pendingDocumentLayoutRestore != null &&
                TryGetDocumentLayoutKey(page, out documentKey) &&
                documentLayout.TryRegisterRestoredDocument(pendingDocumentLayoutRestore, documentKey, page))
            {
                if (pendingDocumentLayoutRestore.IsComplete)
                {
                    pendingDocumentLayoutRestore = null;
                    SaveDocumentLayoutState();
                }
                return;
            }

            // Pages not present in the saved layout, or Pages opened without a
            // pending restore, retain the legacy behavior of joining the active group.
            if (!documentLayout.ActivateDocument(page))
                documentLayout.AddDocument(page, documentLayout.ActiveGroupId);
        }

        private void RemoveDocumentLayoutPage(Page page)
        {
            if (page != null)
                documentLayout.RemoveDocument(page);
        }

        internal void ActivateDocumentLayoutPage(Page page)
        {
            if (page != null)
                documentLayout.ActivateDocument(page);
        }

        public bool EditEnabled
        {
            get { return EditorAuthorized && EditAllowed&MainManager.Instance.AvailableMemoryCheckOk(); }
        }


        private int _maxEditorCounts = -1;
        public int MaxEditorCounts
        {
            get
            {
                if (_maxEditorCounts <= 0)
                {
                  
                        _maxEditorCounts = PreferenceAppSettings.MaxEditorCount;
                   
                }
                return _maxEditorCounts;
            }
            set { _maxEditorCounts = value; }
        }


        public void UpdateReadOnlyOfPages()
        {
            try
            {
                Instance.EditAllowed = (!MainManager.BuildInProgress) && ( MainManager.Instance.AvailableMemoryCheckOk());
                foreach (Page p in Pages)
                {
                    UpdateReadonlyOfPage(p);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void UpdateReadonlyOfPage(Page p)
        {
            if (p != null && p.Editor != null && p.Editor.BodyBase != null)
            {
                var edEnabled = false; //= EditEnabled;
               
               
                p.Editor.ReadOnly = !(!edEnabled && EditEnabled);
            }
        }

        private DesktopManager()
        {
            documentLayout.ActiveGroupChanged += OnDocumentLayoutChanged;
            documentLayout.ActiveDocumentChanged += OnDocumentLayoutChanged;
            documentLayout.DocumentMembershipChanged += OnDocumentLayoutChanged;
            documentLayout.SplitRatioChanged += OnDocumentLayoutChanged;
            Debugging.DebuggerDesignEngine.Instance.UpdateUI += RemoveDebuggingUI;
        }

        public static DesktopManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new DesktopManager();
                return instance;
            }
        }

        private bool EditorAuthorized { get; set; }

        public bool EditAllowed { get; set; }

        public void CodeEditorUpdate(Body body)
        {
            foreach (Page page in Pages)
                if (page.Editor != null && page.Editor.BodyBase == body && page.Editor is ITextualEditor textualEditor)
                    textualEditor.RefreshDiagnostics();
        }

        public void ApplyTextualDiagnostic(Body body, ErrorElementBase error)
        {
            foreach (Page page in Pages)
                if (page.Editor != null && page.Editor.BodyBase == body && page.Editor is ITextualEditor textualEditor)
                    textualEditor.ApplyDiagnostic(error);
        }

        public void RefreshTags()
        {
            // Hack: opening new page in UI modify Pages and it leads to exception in foreach.
            try
            {
                foreach (Page p in Pages)
                {
                    if (p.Editor != null && p.Editor is GoFbdEditorBase)
                    {
                        ((GoFbdEditorBase) p.Editor).RefreshTags();
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RemoveDebuggingUI(Debugging.DebuggerState state)
        {
            if (state == Debugging.DebuggerState.Detached)
            {
                foreach (Page p in pages)
                {
                    if (p.Editor != null)
                    {
                        p.Editor.RemoveDebuggingUI();
                    }
                }
            }
        }

        public void CloseAll()
        {
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("DesktopManager.CloseAll=>Pages count before:" + pages.Count);
                MainManager.WriteInfo("DesktopManager.CloseAll=>undoStacksToPages count before:" + undoStacksToPages.Count);
            }
            // Cleanup can release editor-owned model state. Work from a stable snapshot
            // and detach optional Undo/page links before the editor cleanup clears them.
            var pagesToClose = new List<Page>(pages);
            foreach (Page page in pagesToClose)
            {
                if (page == null)
                    continue;

                if (MainManager.LogOnClose)
                    MainManager.WriteInfo("\\tclosing page: " + page.Name);

                IEditor editor = page.Editor;
                IUndoable undoable = editor;
                if (undoable != null && undoable.UndoManager != null)
                {
                    RemoveEditorChangedListener(editor);
                    undoStacksToPages.Remove(undoable.UndoManager);
                }

                page.Closing -= PageClosing;
                page.Closed -= PageClosed;

                if (editor != null && editor.BodyBase != null && editor.BodyBase.Page == page)
                    editor.BodyBase.Page = null;

                RemoveDocumentLayoutPage(page);

                if (editor != null)
                {
                    try
                    {
                        editor.CleanUpEditor();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                    try
                    {
                        editor.Dispose();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

                page.SetEditorToNull();
                try
                {
                    page.Dispose();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            pages.Clear();
            undoStacksToPages.Clear();
            if (MainManager.LogOnClose)
            {
                MainManager.WriteInfo("DesktopManager.CloseAll Done=>Pages count after:" + pages.Count);
                MainManager.WriteInfo("DesktopManager.CloseAll Done=>undoStacksToPages count after:" + undoStacksToPages.Count);
            }
        }

        public void ClosePage(Page page)
        {
            if (page == null)
                return;

            IEditor editor = page.Editor;
            IUndoable undoable = editor;

            // ClosePage is also used for temporary import/save pages and by the
            // editor-count limit. Those pages may not have an UndoManager.
            if (undoable != null && undoable.UndoManager != null)
            {
                RemoveEditorChangedListener(editor);
                undoStacksToPages.Remove(undoable.UndoManager);
            }

            page.Closing -= PageClosing;
            page.Closed -= PageClosed;

            if (editor != null && editor.BodyBase != null && editor.BodyBase.Page == page)
                editor.BodyBase.Page = null;

            RemoveDocumentLayoutPage(page);

            try
            {
                if (pages.Contains(page))
                    pages.Remove(page);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            try
            {
                page.Dispose();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private delegate void DoSetMdiPageDelegate(Page editorPage, Form mainPage);
       
        private static void ShowEditor(Page editorPage, Form mainPage)
        {
            try
            {
                if (editorPage.IsDisposed)
                {
                }
                var windowHost = MainManager.WindowLayoutHost;
                if (windowHost != null && windowHost.IsNativeDocumentHostActive)
                {
                    // HostMdiChild is idempotent for an already hosted Page and also
                    // migrates a visible legacy MDI child into the native tab surface.
                    windowHost.HostMdiChild(editorPage);
                }
                else
                {
                    editorPage.TopLevel = false;
                    editorPage.MdiParent = mainPage;
                    if (editorPage.Visible)
                    {
                        foreach (Form form in (MainManager.WindowLayoutHost?.GetMdiChildren() ?? mainPage.MdiChildren))
                        {
                            if (form == editorPage)
                            {
                                try
                                {
                                    form.Activate();
                                    form.BringToFront();
                                    MainManager.WindowLayoutHost?.SelectMdiChildTab(form);
                                }
                                catch (Exception e)
                                {
                                    MainManager.WriteError(e);
                                }
                            }
                        }
                    }
                    else
                    {
                        // editorPage.WindowState = FormWindowState.Maximized;
                        editorPage.Show();
                        editorPage.Activate();
                    }
                }

                //  todo uncomment security
                if (editorPage.Editor != null)
                {
                    editorPage.Editor.ReadOnly |= !Instance.EditEnabled;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        internal static void ShowEditor(Page editorPage)
        {
            Instance.EditorAuthorized = true;
            Instance.EditAllowed =true;
            if (editorPage != null)
            {
                try
                {
                    var windowHost = MainManager.WindowLayoutHost;
                    if (windowHost.IsMainWindowInvokeRequired())
                    {
                        windowHost.BeginInvokeOnMainWindow(new DoSetMdiPageDelegate(ShowEditor),
                            new object[] { editorPage, windowHost.GetMainWindowForm() });
                    }
                    else
                        ShowEditor(editorPage, windowHost.GetMainWindowForm());
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        // Stable identity for document-layout persistence. Never use the visible caption:
        // Page.Text and BodyName can change while the underlying BodyContainer remains the same.
        internal static bool TryGetDocumentLayoutKey(Page page, out string key)
        {
            key = null;
            if (page == null || page.Editor == null || page.Editor.BodyBase == null ||
                page.Editor.BodyBase.Parent == null)
                return false;

            // Do not call the lazy-creating UId getter while persisting layout.
            // A newly generated UID is not durable until the project itself is saved;
            // writing it to the layout first could leave an orphaned document key.
            var uid = page.Editor.BodyBase.Parent.ExistingUId;
            if (string.IsNullOrWhiteSpace(uid))
                return false;

            key = "body-container:" + uid;
            return true;
        }

        public void OpenEditor(Page page, string newClickedPath, FBInstance parentFB)
        {
            if (page == null)
            {
                return;
            }
            if (parentFB != null &&
                parentFB.POU != null)
            {
                if (parentFB.POU.Locked)
                    return;
            }
            else ;//if (pa
            string text = page.Text;
            if (page.Editor != null && page.Editor.BodyBase != null /*&& parentFB != null*/)
            {
                text = page.Editor.BodyBase.BodyName;
                //    page.Editor.BlockInstance = parentFB;
            }


            #region Get Page ReadOnly Property
            var pageReadOnly = (page.Editor == null || ((page.Editor.BodyBase == null ||
                         page.Editor.BodyBase.PouBase == null ||
                         page.Editor.BodyBase.PouBase.PouFarinehType == null))); 
            #endregion

                       //    else return;
            // save click path
            if (page.Editor!=null)
                page.Editor.ReadOnly = pageReadOnly;
            if (page.Editor is GoFbdEditorBase || page.Editor is SFCEditor) //KAROO TODO:Why?!!! ezzati
            {
                page.Editor.ClickPath = newClickedPath;
            }

            //text += openedFrom == null ? "" : " (" + openedFrom.FffbInstance.Name + "_" + newClickedPath + ")";
            text += /*parentFB == null */string.IsNullOrEmpty(newClickedPath) || (!string.IsNullOrEmpty(newClickedPath)&& !newClickedPath.Contains("."))? "" : " (" + newClickedPath + ")";
            
            if (page.Text.EndsWith("*") && !text.EndsWith("*"))
                text += '*';
            
            page.Text = text;


            if (page.Editor != null && page.Editor.BodyBase != null && !page.Editor.BodyBase.PouBase.isEncrypted)
            {
                PouFarinehType pouFarinehType = page.Editor.BodyBase.PouBase.PouFarinehType;
                string transitionName = null;
                string actionName = null;

                try
                {
                    foreach (SFCAction action in page.Editor.BodyBase.PouBase.Actions)
                    {
                        if (action.Body == page.Editor.BodyBase)
                        {
                            actionName = action.Name;
                        }
                    }
                }
                catch(Exception e)
                {
                    MainManager.WriteError(e);
                }
                // Following lines (commented)seem to be useless and troublemaking, 
                // if u ever thought of using them call KAROO immediatley
                //if (transitionName != null)
                //{
                //    page = pouFarinehType.Pou.Transitions[transitionName].Body.GetPage();
                //}
                //else if (actionName != null)
                //{
                //    page = pouFarinehType.Pou.Actions[actionName].Body.GetPage();
                //}
                //else
                //{
                //    page = pouFarinehType.GetPage();
                //}
            }

            if (page.Editor != null && page.Editor.BodyBase != null && page.Editor.BodyBase.PouBase.isEncrypted)
            {
//                MainManager.WriteInfo("This block is encrypted. You are not permitted to edit it.");//,
                //                "Action Forbidden", MessageBoxButtons.OK, MessageBoxIcon.Stop);
           //     return;
            }

            
            if (!Pages.Contains(page))
            {
                Pages.Add(page);
                page.Closing += PageClosing;
                page.Closed += PageClosed;
                if (page.Editor != null && page.Editor.UndoManager!=null)
                {
                    undoStacksToPages[page.Editor.UndoManager] = page;
                    SetEditorChangedListener(page.Editor);
                }
            }

            RegisterDocumentLayoutPage(page);

            if (Pages.Count > MaxEditorCounts)
            {
                var savePages = new List<Page>();
                foreach (var p in Pages)
                {
                    if (p != page && p.Editor != null && p.Editor.UndoManager != null && p.Editor.UndoManager.IsSaved())
                        savePages.Add(p);
                    if (savePages.Count + MaxEditorCounts >= Pages.Count)
                        break;
                }
                foreach (var savePage in savePages)
                {
                    if (Pages.Count <= MaxEditorCounts)
                        break;
                    ClosePage(savePage);
                }
            }


            if (page.Editor is ITextualEditor textualEditor)
            {
                textualEditor.RefreshDiagnostics();
            }
            ShowEditor(page);
            if (page.Editor != null && ((UndoRedoStack)page.Editor.UndoManager)!=null)
                //To open an SFCEditor in dirty mode, when an Action or Transition is changed while editor is closed
                ((UndoRedoStack)page.Editor.UndoManager).OnUndoStackChanged();
            return;
        }

        public void PageClosing(object sender, CancelEventArgs e)
        {
            try
            {
                var mdiReason = ((FormClosingEventArgs)(e)).CloseReason;
                if (mdiReason == CloseReason.MdiFormClosing ||
                    (MainManager.WindowLayoutHost != null &&
                     MainManager.WindowLayoutHost.IsClosingDocumentsForMainWindowShutdown))
                {
                    return;
                }
                var page = (Page) sender;
                if (page.Editor != null)
                {
                    if (page.Editor.BodyBase != null)
                    {
                        var checkDestinationActionIsSaved =
                            UndoRedoCommandManager.Instance.GetList(page.Editor.BodyBase).CheckIsSaved();
                        if (!checkDestinationActionIsSaved)
                        {
                            string infoText =
                                string.Format(
                                    "Current Editor contains dependent changes. Project must be save before closing this editor. Do you want to save project?");
                            DialogResult saveProject = DialogManager.ShowQuestion(infoText, "Cannot Discard Changes");
                            if (saveProject == DialogResult.Yes)
                            {
                                MainManager.SaveProject(false);
                            }
                            else
                            {
                                e.Cancel = true;
                                var undoManager = ProjectExplorer.ProjectExplorer.Instance.XmlTreeView.UndoManager;
                                //var ac = undoManager.GetCurrentAction();
                                var undoList = undoManager.GetUndoElements();
                                foreach ( IUndoRedoAction undoable in undoList)
                                if(undoable is DXS.PCE.UndoRedo.Tree.TreeAddAction)
                                {
                                    var treeAddAction = undoable as DXS.PCE.UndoRedo.Tree.TreeAddAction;
                                    var currentPou = page.Editor.BodyBase.PouBase;
                                    if (treeAddAction.AddedNode!=null && treeAddAction.AddedNode.Parent!=null&&
                                        treeAddAction.AddedNode.Parent.Parent == currentPou.PouFarinehType.Node)
                                    {
                                            undoable.Undo();
                                    }
                                    //if (treeAddAction.EditorName)
                                                                    }
                                    return;
                            }
                        }
                    }

                    if (page.Editor.UndoManager != null && !page.Editor.CanDiscardChanges && !page.Editor.UndoManager.IsSaved())
                    {
                        var dependentEditorName = page.Editor.UndoManager.LastDependentActionEditorName;
                        string infoText = string.Format("Current Editor contains dependent changes of '{0}'. Project must be save before closing this editor. Do you want to save project?", dependentEditorName);
                        DialogResult saveProject = DialogManager.ShowQuestion(infoText, "Cannot Discard Changes");
                        if (saveProject == DialogResult.Yes)
                        {
                            MainManager.SaveProject(false);
                        }
                        else
                        {
                            e.Cancel = true;
                            return;
                        }
                    }
                    else if (page.Editor.UndoManager!=null&&page.Editor.UndoManager.ContainsDependentAction)
                    {
                        DialogResult saveProject = DialogManager.ShowQuestion(
                            "Editor has been changed since it has been openned and contains dependent action. Project must be save before closing this editor. Do you want to save project?", "Save Changes");
                        if (saveProject == DialogResult.Yes)
                        {
                            MainManager.SaveProject(false);
                        }
                        else
                        {
                            e.Cancel = true;
                        }
                    }
                    if (!e.Cancel)
                    {
                        MainManager.OverviewUI.GoOverview.Observed = null;
                    }
                }
            }
            catch (Exception exception)
            {
                MainManager.WriteError("Page Closing:", exception);
            }            
        }

        private void PageClosed(object sender, EventArgs e)
        {
            var page = (Page) sender;
            var dialogResult = DialogResult.No;
            if (page.Editor != null)
            {
                IUndoable undoable =  page.Editor;
                var shouldSave = false;
                if (undoable.UndoManager!=null&&!undoable.UndoManager.IsSaved())
                {
                    shouldSave = true;
                    dialogResult = DialogManager.ShowQuestion(
                        "Project has been changed since it has been openned. Do you want to save Project before close?",
                        "Save Project");
                    shouldSave = dialogResult == DialogResult.Yes;
                }           
                if (shouldSave)
                    MainManager.SaveProject(true);
                
                RemovePage(page, /*dialogResult == DialogResult.Yes*/false, false);

                if (undoable.UndoManager!=null)
                    undoable.UndoManager.ClearStack();
            }
            else
            {
                RemoveDocumentLayoutPage(page);
                pages.Remove(page);
            }
           
        }

        public static void TestShowBlock()
        {

        }

        public void UpdateProjectVersion()
        {
            var flexibleGraphicalVerionChange = false;
            var flexibleLogicalVersionChange = false;
            var flexibleVariableVersinChange = false;
            var csGraphicalVerionChange = false;
            var csLogicalVersionChange = false;
            var csVariableVersinChange = false;
          
            foreach (Page page in Pages)
            {
                try
                {
                    if (page.Editor == null || page.Editor.BodyBase == null)
                        continue;
                    if (page.Editor.BodyBase.PouBase != null)
                    {
                       if (page.Editor.BodyBase.PouBase.UserDefined)
                        {
                            flexibleGraphicalVerionChange =
                                page.Editor.UndoManager.ContainsActionOfType(ActionType.graphicalAction);
                            flexibleLogicalVersionChange =
                                page.Editor.UndoManager.ContainsActionOfType(ActionType.logicalAction);
                            flexibleVariableVersinChange =
                                page.Editor.UndoManager.ContainsActionOfType(ActionType.variableAction);
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            MainManager.CurrentProject.ProjectVersion.UpdateControlStrategyVersion(csGraphicalVerionChange, csLogicalVersionChange, csVariableVersinChange);
            MainManager.CurrentProject.ProjectVersion.UpdateFlexibeVersion(flexibleGraphicalVerionChange, flexibleLogicalVersionChange, flexibleVariableVersinChange);
        }

        public void SaveAllOpenEditors()
        {
            foreach (Page page in Pages)
            {
                try
                {
                    if (page.Editor == null)
                        continue;
                    
                    if (!page.Editor.UndoManager.IsSaved())
                    {
                        string bodyName = page.Editor.Name;
                        if (string.IsNullOrEmpty(bodyName)&&page.Editor.BodyBase!=null)
                            bodyName = page.Editor.BodyBase.BodyName;
                        if (string.IsNullOrEmpty(bodyName))
                            bodyName = page.Text.Trim('*');
                        MainManager.WriteInfo("Saving \"" + bodyName + "\"...");
                        IVersion version = page.Editor.SaveEditorData();
                        SetPageNameClean(page);
                        Application.DoEvents();
                        page.Editor.UndoManager.MarkAsSaved(version);
                        MainManager.WriteInfo("\"" + bodyName + "\" Saved successfully ...");
#if Debug
                        if (!page.Editor.UndoManager.IsSaved() )
                        {
                            MainManager.WriteError(string.Format("Editor '{0}' is saved, but page.Editor.UndoManager.IsSaved() return false and it means editor is not saved.", bodyName));
                        }
#endif
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public void SaveAndClosePage(Page page)
        {
            RemovePage(page, true, true);
        }

        private void RemovePage(Page page, bool save, bool closeHostedChild)
        {
            if (page == null)
                return;

            IEditor editor = page.Editor;
            IUndoable undoable = editor;
            var undoManager = undoable == null ? null : undoable.UndoManager;

            if (editor != null && undoManager != null && !undoManager.IsSaved())
            {
                if (save)
                {
                    IVersion version = editor.SaveEditorData();
                    undoManager.MarkAsSaved(version);
                }
                else
                {
                    editor.DiscardChanges();
                }
            }

            page.Closing -= PageClosing;
            page.Closed -= PageClosed;

            if (undoManager != null)
            {
                undoStacksToPages.Remove(undoManager);
                RemoveEditorChangedListener(editor);
            }

            if (editor != null && editor.BodyBase != null && editor.BodyBase.Page == page)
                editor.BodyBase.Page = null;

            RemoveDocumentLayoutPage(page);

            //if (page.Tag is Schedule)
            //{
            //    ((Schedule) page.Tag).ScheduleEditorPage = null;
            //    ((Schedule) page.Tag).ScheduleEditor = null;
            //}
            page.Controls.Clear();
            try
            {
                if (Pages.Contains(page))
                    Pages.Remove(page);
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }

            // PageClosed is raised after the user close has already completed.
            // Only explicit SaveAndClosePage requests should ask the host to close
            // the form; repeating Form.Close from the post-close callback is redundant.
            if (closeHostedChild)
            {
                try
                {
                    if (MainManager.WindowLayoutHost != null)
                        MainManager.WindowLayoutHost.CloseMdiChild(page);
                }
                catch (Exception ee)
                {
                    MainManager.WriteError(ee);
                }
            }

            try
            {
                page.Dispose();
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }
        }

        private void SetEditorChangedListener(IEditor editor)
        {
            IUndoable undoable =  editor;
            if (undoable.UndoManager is UndoRedoStack)
            {
                ((UndoRedoStack) undoable.UndoManager).UndoStackChangedEvent += EditorChanged;
            }
        }

        private void RemoveEditorChangedListener(IEditor editor)
        {
            IUndoable undoable =  editor;
            if (undoable.UndoManager is UndoRedoStack)
            {
                ((UndoRedoStack) undoable.UndoManager).UndoStackChangedEvent -= EditorChanged;
            }
        }

        private void EditorChanged(object sender, EventArgs args)
        {
            try
            {
                var relatedPage = (Page) undoStacksToPages[sender];
                if (relatedPage==null)
                    return;
                
                var undoRedoStack = (IUndoRedoStack) sender;
                if (undoRedoStack.IsSaved())
                {
                    SetPageNameClean(relatedPage);
                }
                else
                {
                    MarkPageNameAsDirty(relatedPage);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal static void MarkPageNameAsDirty(Page page)
        {
            if (page == null)
                return;
            if (!page.Text.Trim().EndsWith("*"))
            {
                page.Text += "*";
            }
        }

        private static void SetPageNameClean(Page page)
        {
            if (page == null)
                return;
            if (page.Text.Trim().EndsWith("*"))
            {
                page.Text = page.Text.Trim().Substring(0, page.Text.Trim().Length - 1);
            }
        }
    }
}
