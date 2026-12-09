#region Using directives

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.Builder.Parser;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Preferences;
using DXS.PCE.Main.Property;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
using DXS.PCE.VariableBrowser;
using DXS.PCE.VariableBrowser.VariableType;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;
using Northwoods.Go;
using DXS.PCE.Printing;
using DXS.PCE.CommonForms;

#endregion

namespace DXS.PCE.FFB.FBD
{
    public class GoFbdEditorBase : GoView, IGraphicalEditor, IPrintable
    {
        
        private const float MAX_ZOOM = 8;
        private const float MIN_ZOOM = 1 / 4;
        private readonly bool canRefresh;
        private readonly GoToolZooming zoomtool;
        protected BodyFbd body;
        private bool checkState = true;
        private string clickPath = "";
        public MenuItem cmnuCopy;
        public MenuItem cmnuCut;
        public MenuItem cmnuDelete;
        public MenuItem cmnuPaste;
        public MenuItem cmnuInputExp;
        public MenuItem cmnuOutputExp;
        private GraphicalEditorState currentEditorState = GraphicalEditorState.Normal;
        private string currentElementName = "Add";
        private FbdElementType currentElementType;
        private string currentMadIdDevId = FunctionBlockDepository.DefaultManIdDevId;
        private GoFbdElement FCurrent;
        internal bool FModified;
        public ContextMenu GoFBDEditorContextMenu;
        private string lastWatchedFunctionBlock = "";
        private PCEPropertyGrid propertyGrid;
        private bool readOnly;
        private VariableManager variableManager;
        private bool watchEnabled = true;
        //private ClipboardElementType clipboardElementType = ClipboardElementType.None;
        private float minPointDistance = 5;
        private bool expDropped;
        private GoExpression expr;
        private string exprStr;
        private Point exprLocation;
        private HelpProvider goFbdHelpProvider;
        public static Color ErrorColor = Color.Red;
        //private int PrintPageCount;
        //private int CurrentPageNumber;
        //private int PageCount;
        //public GoOverview goOverview1;

        internal void UpdatePinTexts()
        {
            foreach (GoObject goObject in Document)
                if (goObject is GoFunctionBlock)
                {
                    var fb = (GoFunctionBlock)goObject;
                    fb.UpdatePinTexts();
                }
        }

#region UndoRedo

        protected static string copySourcePouName { get; set; }

        public bool Active
        {
            get { return UndoManager.Active; }
            set { UndoManager.Active = value; }
        }

        public void PushAction(IUndoRedoAction action)
        {
            var isInstanceRelatedAction = action.ContainsActionOfType(ActionType.blockInstanceEditorRelatedAction) &&
                                          BlockInstanceUndoManager != null;

            if (isInstanceRelatedAction)
                BlockInstanceUndoManager.PushAction(action);

            else if (UndoManager != null)
                UndoManager.PushAction(action);
            //body.PouBase.PouFarinehType.EditorScriptManager.AddScriptObject(action, body.PouBase.PouFarinehType.Name);
#if TestScript
    EditorScriptManager.Instance.AddScriptObject(action, this);

//            EditorScriptManager.Instance.AddScriptObject(action, this.Name);
#endif
        }

        public override void Undo()
        {
           
            UndoManager.Undo();
            DoOnBlocksChange();
        }

        //private bool CheckCanUndo()
        //{
        //    try
        //    {
        //        var undoElements = UndoManager.GetUndoElements();
        //        if (undoElements.Count > 0 && undoElements[undoElements.Count - 1] is CompositeUndoRedoAction)
        //        {
        //            var lastAction = undoElements[undoElements.Count - 1] as CompositeUndoRedoAction;
        //            foreach (IUndoRedoAction list in lastAction.Actions)
        //            {
        //                if (list is DependentUndoRedoAction)
        //                {
        //                    var currentAction = (list as DependentUndoRedoAction).Owner.UndoManager.GetCurrentAction();
        //                    if (currentAction != (list as DependentUndoRedoAction).UndoRedoAction)
        //                    {
        //                        string ownerEditorName = "";                               
        //                        if (currentAction is SingleUndoRedoAction && (currentAction as SingleUndoRedoAction).Owner is IEditor)
        //                        {
        //                            ownerEditorName =((currentAction as SingleUndoRedoAction).Owner as IEditor).ClickPath;
        //                        }
        //                        string writeInfo = string.Format("Can not undo, becuse last change '{0}' is from another editor", currentAction.Description);
        //                        if (!string.IsNullOrEmpty(ownerEditorName))
        //                            writeInfo += " with name: " + ownerEditorName;
        //                        MainManager.WriteInfo(writeInfo);
        //                        return false;
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        MainManager.WriteError("CheckCanUndo:",e);
        //    }
        //    return true;
        //}

        public override void Redo()
        {
          
            UndoManager.Redo();
            DoOnBlocksChange();
        }

        public void ResetVersion(IVersion version)
        {
            if (version is FullVersion)
                body.FullVersion = (FullVersion)version;
        }

        public IVersion GetInitialVersion()
        {
            return body.FullVersion;
        }

#endregion

        /// <summary>
        /// Old signature : public GoFBDEditorBase(BodyFbd pbody, ContainerVariableManager pVariableManager, OldProjectExplorer projectExplorer, ContainerControlStrategy pouFarinehType)
        /// but OldProjectExplorer has been expired !
        /// then we change signature to public GoFBDEditorBase(BodyFbd pbody, ContainerVariableManager pVariableManager, ControlStrategy pouFarinehType)
        /// </summary>
        /// <param name="pbody"></param>
        ///// <param name="pVariableManager"></param>
        public GoFbdEditorBase(BodyFbd pbody, VariableManager pVariableManager) : this(pbody, pVariableManager, true, false) { }
        /// <summary>
        /// Old signature : public GoFBDEditorBase(BodyFbd pbody, ContainerVariableManager pVariableManager, OldProjectExplorer projectExplorer, ContainerControlStrategy pouFarinehType)
        /// but OldProjectExplorer has been expired !
        /// then we change signature to public GoFBDEditorBase(BodyFbd pbody, ContainerVariableManager pVariableManager, ControlStrategy pouFarinehType)
        /// </summary>
        /// <param name="pbody"></param>
        /// <param name="pVariableManager"></param>
        public GoFbdEditorBase(BodyFbd pbody, VariableManager pVariableManager, bool AttachToFbdElements, bool pReadOnly)
        {
            CleanUpHandlers();
            Enter += FocusEntered;
            Leave += FocusLeft;
            variableManager = pVariableManager;
            VariableManager.OnVariableChange += OnVariableChange;
            body = pbody;
            UndoManager.Active = true;
            InitializeComponent();
        //    this.All
            if (pbody.PouBase.IsExternalSource)
            {
                this.BackColor = Color.Gray;
                var imgPath = Path.Combine(Configs.ResourcesPath, @"Configuration\Picture\FBD Images\C++\CPP1.bmp");
                if (File.Exists(imgPath))
                {
                    Image img = new Bitmap(imgPath);
                    this.BackgroundImage = img;
                }
                this.Text = pbody.PouBase.Name; 
                this.ReadOnly = true;
            }
            else
                AddElements(AttachToFbdElements);

            DragsRealtime = true;
            NewLinkClass = typeof(GoFbdLink);
            BackgroundSingleClicked += BackgroundClicked;
            ObjectGotSelection += OnSelectionChanged;
            ObjectLostSelection += OnSelectionChanged;
            DragDrop += GoFBDEditor_DragDrop;

            //            if (projectExplorer == null)
            {
                DragOver += GoFBDEditor_DragOver;
                AllowDrop = true;
            }

            ObjectGotSelection += ObjectGotSelectionHandler;
            LinkCreated += OnLinkCreated;
            SelectionDeleting += OnDeletingElement;
            SelectionDeleted += OnDeletedElement;
            SelectionCopied += OnClipboardPasted;
            SelectionMoved += OnSelectionMovedEvent;
            if (Document != null)
                Document.UndoManager = new GoUndoManager();
            zoomtool = new GoToolZooming(this);
            if (Document != null)
                Document.ValidCycle = GoDocumentValidCycle.All;
            Left -= 230;

            //help
            goFbdHelpProvider.HelpNamespace = Configs.HelpPath;
            goFbdHelpProvider.SetHelpNavigator(this, HelpNavigator.KeywordIndex);
            this.ReadOnly = pReadOnly;
            PrintManager = new EditorPrintManager(this);
            UpdatePageBreakVisibility();
        }

        public BodyFbd Body
        {
            get { return body; }
        }

        public bool CheckState
        {
            get { return checkState; }
            set { checkState = value; }
        }

        public bool CanZoomIn
        {
            get
            {
                if (ZoomScale >= MAX_ZOOM)
                    return false;
                return true;
            }
        }

        public bool CanZoomOut
        {
            get
            {
                if (ZoomScale <= MIN_ZOOM)
                    return false;
                return true;
            }
        }

        public float ZoomScale
        {
            get { return DocScale; }
            set { Zoom(value); }
        }

        public bool Modified
        {
            get { return FModified; }
            set { FModified = value; }
        }

        public List<IGoFBDVisualElement> SelectedElements
        {
            get
            {
                var result = new List<IGoFBDVisualElement>();
                foreach (GoObject obj in Selection.CopyArray())
                    if (obj is IGoFBDVisualElement)
                    {
                        var elem = obj as IGoFBDNodeElement;
                        result.Add(elem);
                    }
                return result;
            }
        }

        internal Fbd Fbd
        {
            get { return body != null ? body.FBD : null; }
        }

        public string LastWatchedFunctionBlock
        {
            get { return lastWatchedFunctionBlock; }
            set { lastWatchedFunctionBlock = value; }
        }

        public bool WatchEnabled
        {
            get { return watchEnabled; }
            set { watchEnabled = value; }
        }

        public int FBCount
        {
            get { return getFBCount(); }
        }

        public GoToolZooming Zoomtool
        {
            get { return zoomtool; }
        }

        private static GoCollection ClipBoardElement
        {
            //get
            //{
            //    IDataObject dataObj = Clipboard.GetDataObject();
            //    string format = typeof (GoCollection).FullDisplayName;
            //    if (dataObj != null)
            //        if (dataObj.GetDataPresent(format))
            //        {
            //            return dataObj.GetData(format) as GoCollection;
            //        }
            //    return null;
            //}
            set
            {
                if (value == null)
                    return;
                var mem = new MemoryStream();
                var bin = new BinaryFormatter();
                try
                {
                    bin.Serialize(mem, value);
                }
                catch (Exception ex)
                {
                    MainManager.WriteError("Your object could not be serialized." +
                                           " The reason is: " + ex);
                    return;
                }

                DataFormats.Format format = DataFormats.GetFormat(typeof(GoCollection).FullName);
                //now copy to clipboard
                IDataObject dataObj = new DataObject();
                dataObj.SetData(format.Name, false, value);
                Clipboard.SetDataObject(dataObj, true);
            }
        }

#region IGraphicalEditor Members

        public IVersion SaveEditorData()
        {
            try
            {
                var saveEnable =true;
                if (saveEnable)
                {
                    body.PouBase.PouFarinehType.SavePouToDisk();
                    if (body.PouBase.Body.EditorBase != null)
                        body.PouBase.Body.EditorBase.UndoManager.ClearStack();                    
                }
                else
                {
                    DialogManager.ShowError("Can not save \"" + body.BodyName + "\" because it is not Checked-out for editing");
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return body.FullVersion;
        }

        public virtual void DiscardChanges()
        {
            if (body.PouBase.PouFarinehType != null)
            {
                body.PouBase.PouFarinehType.ReloadPou();
            }
        }

        public string ClickPath
        {
            get
            {
                if (this is GoFBDEditorFF)
                {
                    if (Body != null && Body.PouBase != null)
                        clickPath = Body.PouBase.DisplayName /*+"."*/;
                }
                return clickPath;
            }
            set { clickPath = value; }
        }

        public FbdDeviceBlock MonitoredInstance
        {
            get
            {
                if (BlockInstance != null)
                    return BlockInstance.RelatedBlock;
                return null;
            }
            set
            {
                if (value.RelatedVariable != null)
                    BlockInstance = value.RelatedVariable;
            }
        }

        private FBInstance blockInstance;

        public FBInstance BlockInstance
        {
            get { return blockInstance; }
            set
            {
                if (value == null || Body == null || Body.PouBase == null)
                    return;
                if (!string.Equals(value.TypeName, body.PouBase.DisplayName, StringComparison.CurrentCultureIgnoreCase) &&
                    !string.Equals(value.TypeName, body.PouBase.Name, StringComparison.CurrentCultureIgnoreCase))
                    MainManager.WriteError("Error in assinging block of type \"" + value.TypeName + "\" to type \"" +
                                           body.PouBase.DisplayName);
                else
                    blockInstance = value;
            }
        }
        public bool EditEnabled
        {
            get
            {
                return (!( Selection.Count == 0 || ReadOnly) && AllowEdit)&&MainManager.Instance.AvailableMemoryCheckOk();
            }
        }
        public bool DeleteEnabled
        {
            get
            {
                return (!(Selection.Count == 0 || ReadOnly) && AllowDelete);
            }
        }
        public bool MoveEnabled
        {
            get
            {
                return (!(ReadOnly) && AllowDelete);
            }
        }
        public VariableManager BlockInstanceVM
        {
            get
            {
                //                return ActualBlockInstance != null ? ActualBlockInstance.InstanceVariableManager : variableManager;
                return BlockInstance != null ? BlockInstance.InstanceVariableManager : variableManager;
            }
        }

        //private FBInstance actualBlockInstance;
        //public FBInstance ActualBlockInstance
        //{
        //    get{ return actualBlockInstance;} 
        //    set{ actualBlockInstance = value;}
        //}

        public GraphicalEditorState State
        {
            get { return currentEditorState; }
            set { currentEditorState = value; }
        }

        public ClipboardElementType ClipboardElementType
        {
            get {
                return MainManager.ClipboardElementType;
               }
            set
            {
                MainManager.ClipboardElementType = value;
            }
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public PCEPropertyGrid PropertyGrid
        {
            get { return propertyGrid; }
            set
            {
                propertyGrid = value;
                if (propertyGrid != null)
                    propertyGrid.ReadOnly = readOnly;
                //propertyGrid.Enabled = !readOnly;
            }
        }


        public void ScrollMode()
        {
            //TODO GOFBDEditor
        }

        public void SelectRegionMode()
        {
            State = GraphicalEditorState.SelectRegion;
            //TODO GOFBDEditor
        }
       

        public void SelectRegion(float Zoomedx1, float Zoomedy1, float Zoomedx2, float Zoomedy2)
        {
            try
            {
                var x1 = (int)Zoomedx1;
                var x2 = (int)Zoomedx2;
                var y1 = (int)Zoomedy1;
                var y2 = (int) Zoomedy2;

                var goView = GetCurrentGoView();
                var box = new Rectangle(x1, y1, (x2 - x1),(y2 - y1));
                var sPosition = new PointF(x1, y1);

                var bmp = goView.GetBitmap(box,sPosition);
                Clipboard.SetImage(bmp);
               // MessageBox.Show("Selected Area Copied to Clipboard");
                State = GraphicalEditorState.Normal;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
           
        }


        public void Zoom(float pZoomScale)
        {
            if ((pZoomScale > 2.5 && pZoomScale > ZoomScale) ||
                (pZoomScale < 0.5 && pZoomScale < ZoomScale))
                return;
            DocScale = pZoomScale;

            //doc.DocScale
        }

        public void Zoom(float mulFactor, float divFactor)
        {
            Zoom(mulFactor / divFactor);
        }

        /// <summary>
        /// Pastes clipboard
        /// </summary>
        public void Paste()
        {
            if(ReadOnly)
                return;
            
            try
            {
                State = GraphicalEditorState.Pasting;
                pasteEditor = this;
                GoCopyDictionary clipboard = PasteFromClipboard();
                if (clipboard == null || clipboard.Count == 0)
                    return;
                Selection.Clear();
                UpdatePropertyGridDisabled = true;
                try
                {
                    foreach (GoObject o in clipboard.Values)
                    {
                        Selection.Add(o);
                        //if(o is GoCompositeBlock)
                        //{
                        //    var cm = o as GoCompositeBlock;
                        //    CreateAndAddCompositeInstanceToTree(cm.RelatedCompositeBlcok.CName,
                        //                                        new CompositeUndoRedoAction(), cm);
                        //}
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                var docpt = LastInput.DocPoint;
                var copybounds = GoDocument.ComputeBounds(Selection, this);
                var offset = new SizeF(docpt.X - copybounds.X, docpt.Y - copybounds.Y);
                MoveSelection(Selection, offset, true);

                OnClipboardPasted(null, null);               
                
                if (PreferenceAppSettings.AutoCheckEnabled)
                    MainManager.Instance.CheckCurrentPage();
                State = GraphicalEditorState.Normal;
            }
            finally
            {
                UpdatePropertyGridDisabled = false;              
            }

            return;
        }

        public bool Check(ErrorElementCollection ErrorsList)
        {
            CheckState = body.Check(ErrorsList);

            return CheckState;
        }

        public bool Compile(BodyContainer bodyContainer, ErrorElementCollection ErrorsList)
        {
            //          ContainerVariableManager.Clear();
            Dictionary<string, string> generatedCode;
            //   int lineNumber = 0;
            var bodyPos = new Position(0, 0, 0);
            bool CompileState = body.Compile(variableManager.Pou, ErrorsList, out generatedCode, ref bodyPos);
            return CompileState;
        }

        public void SetInsertElementMode(int elementType, string elementName, string ManIdDevId)
        {
            InsertElementMode((FbdElementType)elementType, elementName, ManIdDevId);
        }

        public void SetNormalMode()
        {
            NormalMode();
            Parent.Cursor = Cursors.Default;
        }

        public void SetScrollMode()
        {
            ScrollMode();
        }

        public Body BodyBase
        {
            get { return body; }
            set
            {
                if (value is BodyFbd)
                    body = (BodyFbd)value;
            }
        }

        public Icon Icon
        {
            get
            {
                // "DXS.PCE.Configuration.Picture.POUsImage.FBD.ico"
                return IconManager.GetIcon("POUsImage.FBD.ico");
            }
        }

        public float DivScale
        {
            get { return 1; }
        }

        public string Hint
        {
            get { return ""; }
            set { }
        }

        public ScrollBar HorzScrollBar
        {
            get { return null; }
            set { }
        }

        public float MulScale
        {
            get { return 1; }
        }

        public TNotifyEvent OnChange
        {
            get { return null; }
            set { }
        }

        public void ScrollTo(int X, int Y)
        {
        }

        public void ShowElement(FBDElementBase fbdElement)
        {
            foreach (GoObject elem in Document)
            {
                if (elem is IGoFBDVisualElement)
                {
                    var goElem = (IGoFBDVisualElement)elem;
                    if (goElem.FbdElementBase == fbdElement)
                        ShowGoElement(elem);
                }
            }
        }
        public void ShowElement(FbdElement fbdElement)
        {
            ShowGoElement(fbdElement.GoFbdElement);
        }

        private void ShowGoElement(GoObject goObject)
        {
            Selection.Clear();
            Selection.Add(goObject);
            Focus();
            ScrollRectangleToVisible(
                new RectangleF(goObject.Location,
                               goObject.Size));
            //Draw()
        }


        public void SetDrawMode(TDrawMode drawMode)
        {
        }

        public void VerticalScrollHandler(object sender, ScrollEventArgs e)
        {
        }

        public ScrollBar VertScrollBar
        {
            get { return null; }
            set { }
        }

        float IGraphicalEditor.ZoomScale
        {
            get { return DocScale; }
            set { Zoom(value); }
        }

        public bool ReadOnly
        {
            get { return readOnly || !MainManager.LogicEditEnabled; }
            set { SetReadOnly(value); }
        }

        public IUndoRedoStack BlockInstanceUndoManager
        {
            get
            {
                if (BlockInstance != null && BlockInstance.VariableManager != null)
                    return ((VariableManager)BlockInstance.VariableManager).Pou.Body.UndoManager;
                return null;
            }
            set
            {
                if (BlockInstance != null && BlockInstance.VariableManager != null)
                    ((VariableManager)BlockInstance.VariableManager).Pou.Body.UndoManager =
                        (VersionedUndoManager)value;
            }
        }

        public IUndoRedoStack UndoManager
        {
            get
            {
                if (body != null)
                    return body.UndoManager;
                return null;
            }
            set
            {
                if (body != null)
                    body.UndoManager = (VersionedUndoManager)value;
            }
        }
        public bool CanDiscardChanges
        {
            get
            {
                return UndoManager.CanDiscardChanges;
            }
        }

        public float MinPointDistance
        {
            get { return minPointDistance; }
            set { minPointDistance = value; }
        }

        public void DeleteSelectedElements()
        {
            DeleteSelectedElements(true);
        }

        public void DeleteSelectedElements(bool confirmDelete)
        {
            
            deleteConfirmation = confirmDelete;
            DeleteSelection(Selection);
        }

        public void CopySelectionToClipboard()
        {
           
            copySourcePouName = Fbd.BodyFBD.BodyName;
            RemoveInvalidObjectsFromSelection();
            //to know exception in serialization  
            ClipBoardElement = Selection;
            CopyToClipboard(Selection);
            ClipboardElementType = ClipboardElementType.Copied;
            //
            //            IDataObject dataObj = Clipboard.GetDataObject();
            //            string format = typeof (GoCollection).FullDisplayName;
            //            if (dataObj != null && dataObj.GetDataPresent(format))
            //                {
            //                    var result = dataObj.GetData(format) as GoCollection;
            //                }
        }

        private void RemoveInvalidObjectsFromSelection()
        {
            //if all of the selected objects are links, or there is just one non-link object in Selection,
            //don't copy the links

            var allLinks = false;
            GoObject singleObject = null;
            foreach (GoObject o in Selection)
                if (o is GoFbdLink)
                    allLinks |= singleObject == null;
                else if (singleObject == null)
                    singleObject = o;
                else //there is more than one non-link object in selection
                {
                    singleObject = null;
                    break;
                }

            if (singleObject != null)
            {
                Selection.Clear();
                Selection.Add(singleObject);
            }
            else if (allLinks)
                Selection.Clear();
        }

        public override void SelectAll()
        {
            ObjectGotSelection -= ObjectGotSelectionHandler;
            base.SelectAll();
            ObjectGotSelection += ObjectGotSelectionHandler;
            ObjectGotSelectionHandler(null, null);
        }

        public void RemoveDebuggingUI()
        {
            foreach (FbdElement elem in Fbd.Elements)
                elem.RemoveActive_Inacitve();
        }

#endregion

#region IVariableViewer Members
        public bool ForceReadAllVars { get; set; }

        public void refreshView()
        {
            RefreshTags();
        }

        public void StopMonitoring()
        {
            clearTags();
        }

        public ulong ReadSeqNo { get; set; }

#endregion

#region Event Fields

        public static GoFbdEditorBase pasteEditor;
        private readonly TNotifyEvent onCurrentNil;
        private readonly TNotifyEvent onCurrentSet;
        protected bool deleteConfirmation = true;
        protected bool invalidElementDeleted = false;

#endregion

        private void FocusEntered(object sender, EventArgs args)
        {
            MainManager.Instance.SetCurFocusedUndoableTo(this);
            ObjectGotSelectionHandler(sender, null);
            Active = true;
        }


        private void FocusLeft(object sender, EventArgs args)
        {
            Active = false;
            MainManager.Instance.ClearCurFocusedUndoable();
        }

        public void UndoBase()
        {
            throw new NotImplementedException();
        }

        public void RedoBase()
        {
            throw new NotImplementedException();
        }

        private void SetReadOnly(bool value)
        {
            readOnly = value;
            base.AllowEdit = !value;
            base.AllowLink = !value;
            base.AllowCopy = !value;
            base.AllowDelete = !value;            
            try
            {
                this.AllowMove = !value;
                this.AllowInsert= !value;
                //this.AllowDrop = !value;
                this.AllowDragOut = !value;
                this.AllowReshape = !value;
                this.AllowResize = !value;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            cmnuCut.Enabled = !ReadOnly;
            cmnuCopy.Enabled = !ReadOnly;
            cmnuPaste.Enabled = !ReadOnly;
            cmnuDelete.Enabled = !ReadOnly;

            if (PropertyGrid != null)
                PropertyGrid.ReadOnly = value;
            // PropertyGrid.Enabled = !value;
        }

        public event FindTagForElement FindTagForElement;
        //  public event GoFBDElementDeleted GoFBDElementDeleted;

        public void ShowFB(object tag)
        {
            foreach (FbdElement fbdElement in Fbd.Elements)
            {
                if (fbdElement.GoFbdElement.Tag == tag)
                {
                    Selection.Clear();
                    Selection.Add(fbdElement.GoFbdElement);
                    return;
                }
            }
        }

        public void ChangeGoFBDElementTag(object oldTag, object newTag)
        {
            foreach (FbdElement fbdElement in Fbd.Elements)
            {
                if (fbdElement.GoFbdElement.Tag == oldTag)
                {
                    fbdElement.GoFbdElement.FbdElement.Tag = newTag;
                    break;
                }
            }
        }

        public event InsertError AfterOccursError;
        public event RemoveError AfterRemoveError;

        private void InitializeComponent()
        {
            goFbdHelpProvider = new HelpProvider();
            SuspendLayout();
            GoFBDEditorContextMenu = new ContextMenu();
            //            cmnuWatch = new MenuItem();
            cmnuCut = new MenuItem();
            cmnuCopy = new MenuItem();
            cmnuPaste = new MenuItem();
            cmnuDelete = new MenuItem();
            cmnuOutputExp = new MenuItem();
            cmnuInputExp = new MenuItem();

            //this.cmnuWatch = new System.Windows.Forms.MenuItem();
            // 
            // GoFBDEditorContextMenu
            // 
            GoFBDEditorContextMenu.MenuItems.AddRange(new[]
                                                          {
//                                                    cmnuWatch,
                                                              cmnuCut,
                                                              cmnuCopy,
                                                              cmnuPaste,
                                                              cmnuDelete,
                                                              cmnuInputExp,
                                                              cmnuOutputExp
                                                          });
            GoFBDEditorContextMenu.Popup += GoFBDEditorContextMenu_Popup;
            // 
            // cmnuWatch
            // 
            //            cmnuWatch.Index = 0;
            //            cmnuWatch.Text = "P&arameters";
            //            cmnuWatch.Click += cmnuWatch_Click;
            // 
            // cmnuCut
            // 
            cmnuCut.Index = 0;
            cmnuCut.Text = "Cu&t";
            cmnuCut.Click += cmnuCut_Click;
            // 
            // cmnuCopy
            // 
            cmnuCopy.Index = 1;
            cmnuCopy.Text = "Cop&y";
            cmnuCopy.Click += cmnuCopy_Click;
            // 
            // cmnuPaste
            // 
            cmnuPaste.Index = 2;
            cmnuPaste.Text = "&Paste";
            cmnuPaste.Click += cmnuPaste_Click;
            // 
            // cmnuDelete
            // 
            cmnuDelete.Index = 3;
            cmnuDelete.Text = "&Delete";
            cmnuDelete.Shortcut = Shortcut.Del;
            cmnuDelete.Click += cmnuDelete_Click;

            cmnuInputExp.Index = 4;
            cmnuInputExp.Text = "Input";
            cmnuInputExp.Click += cmnuInputExp_Click;

            cmnuOutputExp.Index = 5;
            cmnuOutputExp.Text = "Output";
            cmnuOutputExp.Click += cmnuOutputExp_Click;


            //GoOverview1
            // 
            // goOverview1
            // 
            //this.goOverview1.AllowCopy = false;
            //this.goOverview1.AllowDelete = false;
            //this.goOverview1.AllowDragOut = false;
            //this.goOverview1.AllowDrop = false;
            //this.goOverview1.AllowEdit = false;
            //this.goOverview1.AllowInsert = false;
            //this.goOverview1.AllowLink = false;
            //this.goOverview1.ArrowMoveLarge = 10F;
            //this.goOverview1.ArrowMoveSmall = 1F;
            //this.goOverview1.BackColor = System.Drawing.Color.White;
            //this.goOverview1.DocScale = 0.125F;
            //this.goOverview1.DragsRealtime = true;
            //this.goOverview1.Location = new System.Drawing.Point(161, 220);
            //this.goOverview1.Name = "goOverview1";
            //this.goOverview1.ShowsNegativeCoordinates = false;
            //this.goOverview1.Size = new System.Drawing.Size(307, 164);
            //this.goOverview1.TabIndex = 3;
            //this.goOverview1.Text = "goOverview1";
            //this.goOverview1.Observed = this;

            ////GoFbdEditorBase
            //this.Controls.Add(this.goOverview1);

            Left = -230;
            ContextMenu = GoFBDEditorContextMenu;
            ResumeLayout(false);

        }

        private void cmnuInputExp_Click(object sender, EventArgs e)
        {
            expr = CreateInputExpression();
            expr.FBDExpression.Expression = exprStr;
            InsertCreatedBlockAndPushAction(expr, ElementEventArgs.InsertElementSource.TreeView, "", "", exprLocation);
            expDropped = false;
        }

        private void cmnuOutputExp_Click(object sender, EventArgs e)
        {
            expr = CreateOutputExpression();
            expr.FBDExpression.Expression = exprStr;
            InsertCreatedBlockAndPushAction(expr, ElementEventArgs.InsertElementSource.TreeView, "", "", exprLocation);
            expDropped = false;
        }

        ~GoFbdEditorBase()
        {
            if(Fbd != null)
                foreach (FbdElement elem in Fbd.Elements)
                {
                     elem.GoFbdElement = null;
                }
        }

        public void CleanUpEditor()
        {
            try
            {
                if (Fbd != null)
                {
                    Fbd.PreDispose();
                    //foreach (FBDElementBase elem in Fbd.Elements)
                    //{
                    //    elem.PreDispose();
                    //    //elem.Detach();
                    //    //elem.GoFbdElement = null;
                    //}
                    //foreach (FBDElementBase elem in Fbd.FbdLinks)
                    //{
                    //    elem.PreDispose();
                    //    //elem.Detach();
                    //    //elem.GoFbdElement = null;
                    //}
                }
                MainManager.OverviewUI.PreDispose();
                PrintManager.PreDispose();
                body.PreDispose();
                body.Editor.Dispose();
                body.Editor = null;
                CleanUpHandlers();
                variableManager = null;
                if (body.UndoManager != null)
                    body.UndoManager.ClearStack();
                body = null;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void CleanUpHandlers()
        {
            Enter -= FocusEntered;
            Leave -= FocusLeft;
            BackgroundSingleClicked -= BackgroundClicked;
            ObjectGotSelection -= OnSelectionChanged;
            ObjectLostSelection -= OnSelectionChanged;
            DragDrop -= GoFBDEditor_DragDrop;
            DragOver -= GoFBDEditor_DragOver;
            ObjectGotSelection -= ObjectGotSelectionHandler;
            LinkCreated -= OnLinkCreated;
            SelectionDeleting -= OnDeletingElement;
            SelectionDeleted -= OnDeletedElement;
            SelectionCopied -= OnClipboardPasted;
            SelectionMoved -= OnSelectionMovedEvent;
            if (VariableManager != null)
                VariableManager.OnVariableChange -= OnVariableChange;
                
            
        }

        public void OnVariableChange(object sender, VariableManagerBase.VariableChangeEventArgs e)
        {
            //TODO:
            GoFbdElement elem = getBlock(int.Parse(e.FieldName));
            if (elem == null)
                return;
            elem.FbdElement.IsActive = (bool)e.Newvalue;
        }

        public void Cut_Command(Object sender, EventArgs e)
        {
            var v = GoContextMenu.FindView(sender as MenuItem);
            if (v != null)
                v.EditCut();
        }

        private void BackgroundClicked(object sender, GoInputEventArgs e)
        {
             var p = new Point((int)e.DocPoint.X, (int)e.DocPoint.Y);
            GoFbdElement res = null;

            if (currentEditorState == GraphicalEditorState.Insert && !e.IsContextButton)
                res =
                    InsertElementAt(ElementEventArgs.InsertElementSource.Toolbox, currentMadIdDevId, currentElementType,
                                    currentElementName, p, null);

            if (res is GoFunctionBlock)
            {
                var fb = (GoFunctionBlock)res;
                //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER                 
                BlockDepository.PropagateAddVariableToBlocks(fb.TypeName, fb.RelatedFunctionBlock.BlockTag, null);
            }
            NormalMode();
            MainManager.Instance.selectPointerItemInAllTabs();
        }

        public void NormalMode()
        {
            currentEditorState = GraphicalEditorState.Normal;
            State = GraphicalEditorState.Normal;
        }

        public void InsertElementMode(FbdElementType elemType, string elementName, string manIdDevId)
        {
            currentEditorState = GraphicalEditorState.Insert;
            currentElementName = elementName;
            currentElementType = elemType;
            currentMadIdDevId = manIdDevId;
        }

        public GoFunctionBlock InteractiveInsertFunctionBlockAt(ElementEventArgs.InsertElementSource source, string manIdDevId,
                                                     DeviceFarinehType deviceFarinehType, uint ddItemId, Point position,
                                                     FunctionBlock nodeTag, CompositeUndoRedoAction action)
        {
            var pou = BlockDepository.Instance.FunctionBlockDepository.GetBlock(manIdDevId, ddItemId);
            if (pou == null)
                return null;
            var fb = (GoFunctionBlock)
                     InsertElementAt(source, manIdDevId, deviceFarinehType, FbdElementType.FunctionBlock, pou.Name,
                                     position, action, true);
            DefaultSmartInstantiation(nodeTag, (FbdFunctionBlock)fb.FbdElement);
            return fb;
        }



        protected bool DefaultSmartInstantiation(FunctionBlock currentFunctionBlock, FbdFunctionBlock fbdFunctionBlock)
        {
           
            return true;
        }

        public GoFunctionBlock InteractiveInsertFunctionBlockAt(ElementEventArgs.InsertElementSource source, string manIdDevId,
                                                     DeviceFarinehType deviceFarinehType, uint ddItemId, Point position)
        {
            var pou = BlockDepository.Instance.FunctionBlockDepository.GetBlock(manIdDevId, ddItemId);
            if (pou == null)
                return null;
            return (InsertElementAt(source, manIdDevId, deviceFarinehType, FbdElementType.FunctionBlock, pou.Name,
                                position, null)) as GoFunctionBlock;
        }

        public GoFbdElement InsertElementAt(ElementEventArgs.InsertElementSource source, string manIdDevId,
                                            DeviceFarinehType deviceFarinehType, FbdElementType elemType,
                                            string blockName, Point position, CompositeUndoRedoAction action)
        {
            return InsertElementAt(source, manIdDevId, deviceFarinehType, elemType, blockName, position, action, false);
        }

        public GoFbdElement InsertElementAt(ElementEventArgs.InsertElementSource source, string manIdDevId,
                                            DeviceFarinehType deviceFarinehType, FbdElementType elemType,
                                            string blockName, Point position, CompositeUndoRedoAction action,
                                            bool forceSaveTree)
        {
            List<GeneralErrorElement> errors;
            bool result = Builder.CodeGenerator.CodeGenerator.CheckDDItemIdUniqueness(out errors);
            if (!result)
            {
                DialogManager.ShowError(
                    "Can not add element while DDItemID conflict exists (" + errors[0].Description + "), Please resolve conflict and try again.");
                return null;
            }
            Document.SkipsUndoManager = true;
            currentEditorState = GraphicalEditorState.Normal;
            PouBase pouBase = BlockDepository.Instance.GetBlock(manIdDevId, blockName);
            if (pouBase != null && pouBase.IsDependentTo(Fbd.ParentBody.PouBase))
            {
                DialogManager.ShowError("Insertion of this block will form a cycle of dependencies!", "Error");
                return null;
            }
            //var b = pouBase.VariableManager.LinearVariableList[0].RelativeIndex;
            var dev = deviceFarinehType;
            
            var fb = CreateBlockInteractive(manIdDevId, dev, elemType, blockName, true, action);
            if (fb == null)
                return null;
            if (fb is GoFunctionFunctionBlockBase)
            {
                int BlockCount = 0;
                if (fb is GoFunction)
                {
                    BlockCount = 1;
                }
                else if (fb is GoFunctionBlock)
                {
                    var bl = (GoFunctionBlock)fb;
                    BlockCount = bl.RelatedFunctionBlock.InstanceVariableManager.FFBBaseVariableCount;
                }
               
                var newcount = variableManager.FFBBaseVariableCount + BlockCount;
             
            }
            fb.Initialize(false, true);
            if (action == null)
                return InsertCreatedBlockAndPushAction(fb, source, manIdDevId, blockName, position, forceSaveTree);
            return InsertCreatedBlock(fb, source, manIdDevId, blockName, position, action, forceSaveTree);
        }

        private GoFbdElement InsertCreatedBlockAndPushAction(GoFbdElement fb,
                                                             ElementEventArgs.InsertElementSource source,
                                                             string manIdDevId, string blockName, Point position)
        {
            return InsertCreatedBlockAndPushAction(fb, source, manIdDevId, blockName, position, false);
        }

        private GoFbdElement InsertCreatedBlockAndPushAction(GoFbdElement fb,
                                                             ElementEventArgs.InsertElementSource source,
                                                             string manIdDevId, string blockName, Point position,
                                                             bool forceSaveTree)
        {
            var action = new CompositeUndoRedoAction();
            var res = InsertCreatedBlock(fb, source, manIdDevId, blockName, position, action, forceSaveTree);
            PushAction(action);
            return res;
        }

        private GoFbdElement InsertCreatedBlock(GoFbdElement fb, ElementEventArgs.InsertElementSource source,
                                                string manIdDevId, string blockName, Point position,
                                                CompositeUndoRedoAction action)
        {
            return InsertCreatedBlock(fb, source, manIdDevId, blockName, position, action, false);
        }

        private GoFbdElement InsertCreatedBlock(GoFbdElement fb, ElementEventArgs.InsertElementSource source,
                                                string manIdDevId, string blockName, Point position,
                                                CompositeUndoRedoAction action, bool forceSaveTree)
        {
            MainManager.WriteInfo("InsertCreatedBlock()");
            Fbd.Elements.Add(fb.FbdElement);
            if (Fbd.BodyFBD.PouBase.NameManager != null)
                Fbd.BodyFBD.PouBase.NameManager.AddElement(fb.FbdElement);
            Document.Add(fb);
            if (ElementAddedEvent != null)
            {
                ElementAddedEvent(this, new ElementEventArgs(source, fb));
            }
            Document.SkipsUndoManager = false;

            MainManager.WriteInfo("Adding block \"" + blockName + "\" to FBD " +
                                                             Body.RelatedPou.Name);

            fb.Location = new PointF(position.X - fb.Width / 2, position.Y - fb.Height / 2);
            fb.FbdElement.Location = new PointF(position.X - fb.Width / 2, position.Y - fb.Height / 2);


            
                EditorAddFbdAction addAction = GetAddAction(fb, forceSaveTree);
                action.AddAction(addAction);
          
                fb.FbdElement.AttachTo(Fbd, AttachType.AddRenameInteractive);
            DoOnBlocksChange();
            if (fb is GoFunctionBlock && fb.FbdElement != null && ((GoFunctionBlock)fb).RelatedFunctionBlock.Deployed)
            {
                var fblock = ((GoFunctionBlock)fb).RelatedFunctionBlock;
                fblock.AddScheduleItem();
            }
            return fb;
        }

        private void DoOnBlocksChange()
        {
            if (variableManager.Pou.UserDefined)
                variableManager.Pou.UpdateRelativeIndexes();
        }

        private EditorAddFbdAction GetAddAction(GoFbdElement fb, bool forceSaveTree)
        {
            if (!forceSaveTree)
                return (fb.FbdElement is FbdFunctionBlock &&
                        ((FbdFunctionBlock)fb.FbdElement).DeployedOnDevice != null)
                           ? new EditorAddDeployedFbdAction(UndoManager, this, body, fb)
                           :
                               new EditorAddFbdAction(UndoManager, this, body, fb);
            return (fb.FbdElement is FbdFunctionBlock &&
                    ((FbdFunctionBlock)fb.FbdElement).DeployedOnDevice != null)
                       ? new EditorAddDeployedFbdActionPropagatingToTree(UndoManager, this, body, fb)
                       :
                           new EditorAddFbdActionPropagatingToTree(UndoManager, this, body, fb);
        }

        private EditorAddFbdAction GetAddAction(GoFbdElement fb, bool forceSaveTree, IUndoable owner, BodyFbd bodyFbd, IUndoRedoStack undoManager)
        {
            if (!forceSaveTree)
                return (fb.FbdElement is FbdFunctionBlock &&
                        ((FbdFunctionBlock)fb.FbdElement).DeployedOnDevice != null)
                           ? new EditorAddDeployedFbdAction(undoManager, owner, bodyFbd, fb)
                           :
                               new EditorAddFbdAction(undoManager, owner, bodyFbd, fb);
            return (fb.FbdElement is FbdFunctionBlock &&
                    ((FbdFunctionBlock)fb.FbdElement).DeployedOnDevice != null)
                       ? new EditorAddDeployedFbdActionPropagatingToTree(undoManager, owner, bodyFbd, fb)
                       :
                           new EditorAddFbdActionPropagatingToTree(undoManager, owner, bodyFbd, fb);
        }

        public GoFbdElement InsertElementAt(ElementEventArgs.InsertElementSource source, string manIdDevId,
                                            FbdElementType elemType, string blockName, Point position,
                                            CompositeUndoRedoAction action)
        {
            var res = InsertElementAt(source, manIdDevId, null, elemType, blockName, position, action);
            return res;
        }


        public void RefreshTags()
        {
            RefreshTags(false);
        }


        public void RefreshTags(bool isUndoRedo, bool isStartMonitoring = false)
        {
            var unsuccessReadCount = 0;
            foreach (GoObject elem in Document)
                try
                {
                    if (elem is GoFbdElement)
                    {
                        var goElem = (GoFbdElement)elem;
                        if (!ElementIsInVisibleArea(goElem))
                            continue;
                        if (elem is GoFunctionFunctionBlockBase)
                        {
                            var fb = elem as GoFunctionFunctionBlockBase;
                            var res = true;
                            fb.RefreshTags(isUndoRedo);
                            if (!res)
                                unsuccessReadCount++;
                            if (unsuccessReadCount > 5)
                            {
                                MainManager.WriteError("RefreshTags: Device seems to be inavailable, aborting...");
                                return;
                            }

                        }
                       
                           return;
                    }
                    else if (elem is GoFbdLink)
                    {
                        var link = (GoFbdLink)elem;
                        var WarningColor = Color.Yellow;

                        var linkForColor = DefaultForeColor;
                        switch (link.SourcePin.StatusError)
                        {
                            case FBDPin.StatusErrorEnum.Bad:
                                linkForColor = ErrorColor;
                                break;
                            case FBDPin.StatusErrorEnum.None:
                            case FBDPin.StatusErrorEnum.Good_Cascade:
                            case FBDPin.StatusErrorEnum.Good_NonCascade:
                                break;
                            case FBDPin.StatusErrorEnum.Uncertain:
                                linkForColor = WarningColor;
                                break;
                        }
                        link.BrushColor = linkForColor;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }            //   link.PenColor = link.SourcePin.HasError ? ErrorColor : DefaultForeColor;

        }

        private bool ElementIsInVisibleArea(GoFbdElement goElem)
        {
            Point p0 = goElem.ClientRectange.Location;
            var p1 =
                new Point(p0.X - (int)(HorizontalScrollBar.Value / ZoomScale),
                          p0.Y - (int)(VerticalScrollBar.Value / ZoomScale));
            var r = new Rectangle(p1, goElem.ClientRectange.Size);
            return DisplayRectangle.IntersectsWith(r);
        }

        public void RefreshPositions()
        {
            foreach (GoObject elem in Document)
            {
                if (elem is GoFbdElement)
                {
                    (elem as GoFbdElement).RefreshPosition();
                }
                //                f.Changed();
            }
        }

        public GoFunctionBlock CreateFunctionBlockInteractive(string manIdDevId, DeviceFarinehType deviceFarinehType, uint ddItemId)
        {
            var pouBase =
                BlockDepository.Instance.FunctionBlockDepository.GetBlock(manIdDevId, ddItemId);
            if (pouBase == null)
                return null;


            var result = new GoFunctionBlock(manIdDevId, Fbd, this, deviceFarinehType, pouBase.Name, false);
            //result.InstanceName = Fbd.GetNewBlockTag( /*manIdDevId, */pouBase.DisplayName, result.RelatedFunctionBlock);

            //result.FBDFunctionFunctionBlockBase.ClearInputs();
            //result.FBDFunctionFunctionBlockBase.ClearOutputs();
            //for (int i = 0; i < pouBase.InputCount; i++)
            //{
            //    if (pouBase.EnableInputIndex == i)
            //    {
            //        result.FBDFunctionFunctionBlockBase.AddInputEvent(pouBase.VariableManager.InputVars[i]);
            //    }
            //    else
            //    {
            //        result.FBDFunctionFunctionBlockBase.AddInputPin(pouBase.InputPins[i]);
            //    }
            //}
            //for (int i = 0; i < pouBase.OutputCount; i++)
            //{
            //    if (pouBase.EnableOutputIndex == i)
            //    {
            //        result.FBDFunctionFunctionBlockBase.AddOutputEvent(pouBase.InputPins[i]);
            //    }
            //    else
            //    {
            //        result.FBDFunctionFunctionBlockBase.AddOutputPin(pouBase.getOutputPin(i));
            //    }
            //}
            BlockDepository.PropagateAddFBToBlocks(result.RelatedFunctionBlock.RelatedVariable, VariableManager.POUName/* pouBase.Name*/);
            return result;
        }

        public GoFunctionBlock CreateFunctionBlockInteractive(string manIdDevId, DeviceFarinehType deviceFarinehType,
                                                   string blockName, FbdElementType elemType)
        {
            PouBase pouBase =
                BlockDepository.Instance.FunctionBlockDepository.GetBlock(manIdDevId, blockName);
           
            if (pouBase == null)
            {
                MainManager.WriteError("PouBase named " + blockName + " was not found");
                return null;
            }
            if (pouBase.ManIdDevIdCache != manIdDevId)
            {
                manIdDevId = pouBase.ManIdDevIdCache;
            }
            if (pouBase == null)
            {
                return null;
            }
            //foreach (VariableBase var in pouBase.VariableManager.LinearVariableList)
            //{
            //    VariableBase goFbdvar = variableManager.FindVariable(var.Name);
            //    if (goFbdvar !=null)
            //    goFbdvar.Help = var.Help;
            //}
            return CreateFunctionBlockInteractive(manIdDevId, deviceFarinehType, pouBase.DDItemID);
        }

        protected virtual GoFbdElement CreateBlockInteractive(string manIdDevId, DeviceFarinehType deviceFarinehType,
                                                   FbdElementType elemType, string blockName, bool doInitialize, CompositeUndoRedoAction action)
        {
            GoFbdElement fb = null;
            StartTransaction();
            string TransitionTitle = "";
            switch (elemType)
            {
                case FbdElementType.Function:
                    fb = CreateFunction(blockName, doInitialize);
                    TransitionTitle = "Add \"" + blockName + "\" Function";
                    break;
                case FbdElementType.FunctionBlock:
                    fb = CreateFunctionBlockInteractive(manIdDevId, deviceFarinehType, blockName, elemType);
                    var gofb = fb as GoFunctionBlock;
                    TransitionTitle = "Add \"" + blockName + "\" FunctionBlock";
                    
                    break;      
                case FbdElementType.AccessVariable:
                case FbdElementType.InputVariable:
                case FbdElementType.OutputVariable:
                case FbdElementType.LocalVariable:
                case FbdElementType.TempVariable:
                case FbdElementType.ExternalVariable:
                case FbdElementType.DataVariable:
                    fb = CreateVariable(blockName);
                    TransitionTitle = "Add \"" + blockName + "\" Variable";
                    break;
                case FbdElementType.Label:
                    fb = CreateLabel(blockName);
                    TransitionTitle = "Add \"" + blockName + "\" Label";
                    break;
                case FbdElementType.Jump:
                    fb = CreateJump();
                    TransitionTitle = "Add Jump";
                    break;
                case FbdElementType.Return:
                    TransitionTitle = "Add Return";
                    fb = CreateReturn();
                    break;
                case FbdElementType.InputExpression:
                    TransitionTitle = "Add Input Expression";
                    fb = CreateInputExpression();
                    break;
                case FbdElementType.OutputExpression:
                    TransitionTitle = "Add Output Expression";
                    fb = CreateOutputExpression();
                    break;
                case FbdElementType.Text:
                    TransitionTitle = "Add Text";
                    fb = CreateText("FBD Text");
                    break;
                default:
                    break;
            }

            FinishTransaction(TransitionTitle);
            //            fb.OnContextClick += new   
            DesktopManager.ShowEditor(this.Body.Page); 
            return fb;
        }

        private GoLabel CreateLabel(string pCaption)
        {
            var result = new GoLabel(this, pCaption);
            return result;
        }

        private GoFbdText CreateText(string pCaption)
        {
            var result = new GoFbdText(this, pCaption);
            return result;
        }

        private GoJump CreateJump()
        {
            var result = new GoJump(Fbd, this, "UnKnown");
            return result;
        }

        private GoReturn CreateReturn()
        {
            var result = new GoReturn(Fbd, this);
            return result;
        }

        private GoExpression CreateInputExpression()
        {
            var result = new GoExpression(Fbd, this, ExpressionDirection.Input);
            return result;
        }

        private GoExpression CreateOutputExpression()
        {
            var result = new GoExpression(Fbd, this, ExpressionDirection.Output);
            return result;
        }


        internal bool FBInstanceNameExists(string pFBInstanceName, FbdElement ByPassElem)
        {
            return Fbd.BlockTagExists("", pFBInstanceName, ByPassElem);
        }

        protected GoFunction CreateFunction(string functionName, bool DoInitialize)
        {
            PouBase functionProperty =
                BlockDepository.Instance.FunctionDepository[functionName];
            if (functionProperty == null)
                return null;
            var result = new GoFunction(this, functionName, DoInitialize);
            //result.FBDFunction.ResultVariableName // BlockTag = Fbd.GetNewBlockTag(functionProperty.DisplayName);
            return result;
        }

        internal virtual GoVariable CreateGoVar(string VarName)
        {
            var variable = new GoVariable(Fbd, this, true, VarName);
            if (variable.FbdElement == null)
                return null;
            return variable;
        }

        protected GoVariable CreateVariable(string variableName)
        {
            if (variableManager != null)
            {
                VariableBase currentVariable = VariableManager.getVariableByName(variableName);
                if (currentVariable != null)
                {
                    return CreateGoVar(variableName);
                }
            }
            return null;
        }

        public void SelectRight()
        {
            //TODO GOFBDEditor
        }

        public void SelectLeft()
        {
            //TODO GOFBDEditor
        }

        public void SelectUp()
        {
            //TODO GOFBDEditor
        }

        public void SelectDown()
        {
            //TODO GOFBDEditor
        }

        private static void FillPropertyGrid()
        {
        }

        internal bool FindVariable(string varName)
        {
            foreach (GoObject obj in Document)
                if (obj is GoVariable)
                {
                    var govar = (GoVariable)obj;
                    if (govar.Name.ToUpper() == varName.ToUpper())
                        return true;
                }
            return false;
        }

#region test override methods

        protected override void OnSelectionCopied(EventArgs evt)
        {
            this.ClipboardElementType = ClipboardElementType.Copied; 
            RemoveInvalidObjectsFromSelection();
            base.OnSelectionCopied(evt);
        }

#endregion

        private static void GoFBDEditor_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = e.AllowedEffect;
        }

        public FBDVariable getFBDVariable(string varName)
        {
            foreach (FbdElement e in Fbd.Elements)
                if (e is FBDVariable)
                {
                    var v = e as FBDVariable;
                    if (v.Name.ToLower().Trim() == varName.ToLower().Trim())
                        return v;
                }
            return null;
        }

        public override bool DoSelectionDropReject(GoInputEventArgs evt)
        {
            return BadObjectDropped(evt);
        }

        protected virtual bool BadObjectDropped(GoInputEventArgs evt)
        {
            if (evt.DragEventArgs.Data.GetDataPresent(typeof(GoSelection).FullName))
            {
                var selection = (GoSelection)evt.DragEventArgs.Data.GetData(typeof(GoSelection).FullName);
                if (!IsInternalDragDrop(null))
                {
                    foreach (var goObject in selection)
                    {
                        if (!(goObject is GoFbdElement || goObject is GoFbdLink))
                            return true;

                        if (goObject is GoFunctionBlock)
                        {
                            var goFb = (GoFunctionBlock)goObject;
                            var fb = (FbdFunctionBlock)goFb.FBDFunctionFunctionBlockBase;
                            if (fb.Pou != null && fb.Pou.IsDependentTo(Fbd.ParentBody.PouBase))
                            {
                                DialogManager.ShowError(
                                    "Inserting a block of type " + fb.DisplayTypeName +
                                    " will form a cycle of dependencies!",
                                    "Error");
                                deleteConfirmation = false;
                                invalidElementDeleted = true;
                                return true;
                            }

                            if (!(this is GoFBDEditorFF) && fb.Pou != null &&
                                fb.Pou.BlockPouType == BlockPouTypeEnum.StandardFFPou)
                            {
                                deleteConfirmation = false;
                                invalidElementDeleted = true;
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }

        protected virtual void GoFBDEditor_DragDrop(object sender, DragEventArgs e)
        {
           
            var p = new Point(e.X, e.Y);
            p = PointToClient(p);
            PointF pf = ConvertViewToDoc(p);
            p.X = (int)pf.X;
            p.Y = (int)pf.Y;
            var composite = new CompositeUndoRedoAction();
            if (e.Data.GetDataPresent("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeSelectedNodeCollection"))
            {
                var nodes =
                    (XmlTreeSelectedNodeCollection)
                    e.Data.GetData("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeSelectedNodeCollection");
                int counter = 0;
                foreach (XmlTreeNode node in nodes)
                    Instantiate(p, node, counter++ * 50, composite);
            }
            if (e.Data.GetDataPresent("DXS.PCE.VariableBrowser.VariableTreeNode"))
            {
                var vNode = (VariableTreeNode)e.Data.GetData("DXS.PCE.VariableBrowser.VariableTreeNode");

                Instantiate(p, vNode, 0, composite);
            }
            else if (e.Data.GetDataPresent("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode"))
            {
                var node = (XmlTreeNode)e.Data.GetData("DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode");
                Instantiate(p, node, 0, composite);
            }

            if (composite.Actions.Count > 0)
                PushAction(composite);
        }

        private void Instantiate(Point p, TreeNode node, int offset, CompositeUndoRedoAction action)
        {
            p.X = p.X + offset;
            p.Y = p.Y + offset;
            if (node.Tag is Standard1131PouFarinehType)
            {
                PouBase pou = ((Standard1131PouFarinehType)node.Tag).Pou;
                if (pou.Body is BodyST ||
                    pou.Body is BodyIL ||
                    pou.Body is BodyLD ||
                    pou.Body is BodySFC ||
                    pou.Body is BodyFbd)
                {
                    InsertElementAt(ElementEventArgs.InsertElementSource.TreeView,
                                    FunctionBlockDepository.DefaultManIdDevId, FbdElementType.FunctionBlock,
                                    pou.DisplayName, p, action);
                }
            }
            else if (node.Tag is FieldTag)
            {
                var fieldTag = ((FieldTag)node.Tag);
                var typeExpr = fieldTag.FieldData;
                string[] parts = typeExpr.Split('-');
                if (parts.Length != 2)
                    return;

                exprStr = parts[1];
                exprLocation = p;
                SetDroppedExpression(parts[0]);
            }

            else if (node.Tag is SingleVariable)
            {
                var v = ((SingleVariable)node.Tag).Variable;
                if (v == null)
                    return;

                if (v.VarClass == VariableClass.Output && getFBDVariable(v.Name) != null)
                    return;

                InsertElementAt(ElementEventArgs.InsertElementSource.Toolbox, currentMadIdDevId,
                                FbdElement.VarClass2FbdElementType(v.VarClass), v.Name, p, action);
            }
        }

        private void SetDroppedExpression(string typeStr)
        {
            if (string.Equals(typeStr, "input", StringComparison.CurrentCultureIgnoreCase))
                cmnuInputExp_Click(null, null);
            else if (string.Equals(typeStr, "output", StringComparison.CurrentCultureIgnoreCase))
                cmnuOutputExp_Click(null, null);
            else
            {
                expDropped = true;
                GoFBDEditorContextMenu.Show(this, exprLocation);
            }
        }

        protected FbdElement GetFunctionBlockAt(Point pt)
        {
            foreach (FbdElement element in Fbd.Elements)
            {
                if (element.GoFbdElement.Bounds.Contains(pt))
                {
                    if (element is FbdFunctionBlock)
                        return (element);
                }
            }
            return null;
        }

        public void SetCurrent(GoFbdElement Value)
        {
            FCurrent = Value;
            if (!canRefresh)
            {
                return;
            }
            if (FCurrent == null)
            {
                if (onCurrentNil != null)
                {
                    onCurrentNil(this);
                }
            }
            else
            {
                if (onCurrentSet != null)
                {
                    onCurrentSet(this);
                }
            }
        }

        public void CutSelectionToClipBoard()
        {
            if (ReadOnly )
                return;

            ClipboardElementType = ClipboardElementType.Cut;
            CopyToClipboard(Selection);
            foreach (GoObject goObject in Selection)
            {
                var gfb = goObject as GoFunctionBlock;
               
            }
            DeleteSelectedElements(false);
        }
        public bool UpdatePropertyGridDisabled
        { get; set; }
        public void ObjectGotSelectionHandler(object sender, GoSelectionEventArgs e)
        {
        }

        public void OnDeletedElement(object sender, EventArgs e)
        {
            DoOnBlocksChange();
            if (Fbd.Elements!=null)   //miryousefi 98/10/24
            foreach (FbdElement fbdElem in Fbd.Elements)
                if (fbdElem.GoFbdElement != null)
                    fbdElem.GoFbdElement.Refresh(); 
            //if (ScheduleCollection.Instance != null)
            //    ScheduleCollection.Instance.Refresh();
        }

        protected override void OnLinkRelinked(GoSelectionEventArgs evt)
        {
            base.OnLinkRelinked(evt);
            var goLink = (GoFbdLink)evt.GoObject;
            FbdInputPin oldDest = goLink.FbdLink.DestinationConnection;
            FbdOutputPin oldSource = goLink.FbdLink.SourceConnection;
            goLink.FbdLink.Remove();
            if (OnLinkCreatedInternal(goLink))
            {
                var action = new EditorRelinkAction(UndoManager, this, goLink, oldSource, oldDest);
                PushAction(action);
            }
            else
            {
                goLink.FbdLink.Relink();
                goLink.FbdLink.UpdateGoLink();
            }
            DesktopManager.ShowEditor(this.Body.GetPage());
        }

        private bool OnLinkCreatedInternal(GoFbdLink createdGoLink)
        {
            try
            {
                createdGoLink.GoFbdEditor = this;
                var sourcePin = createdGoLink.SourcePin;
                var destPin = createdGoLink.DestPin;

                //ke871127 if (createdGoLink.ToNode is GoVariable)
                //{
                //    destPinDataType = TypeManager.Instance.GetDataType(
                //        ((GoVariable) createdGoLink.ToNode).RelatedFBDVariable.TypeName);
                //}
                //if (createdGoLink.FromNode is GoVariable)
                //{
                //    sourcePinDataType = TypeManager.Instance.GetDataType(
                //        ((GoVariable) createdGoLink.FromNode).RelatedFBDVariable.TypeName);
                //}
                var sourcePinDataType = sourcePin.ActualStorage;
                var destPinDataType = destPin.ActualStorage;

                if (sourcePin.Container is FBDExternalVariable)
                {
                    var externVar = sourcePin.Container as FBDExternalVariable;
                    if (externVar.HasInputLink())
                    {
                        DialogManager.ShowInfo("Can not connect External Variable \"Output Pin\" while already has a \"Input Link\"", "External Variable Duplicate Linking");
                        createdGoLink.Remove();
                        return false;
                    }
                    else
                    {
                        externVar.ExternalVariable.ReadWriteType = ParamReadWriteType.Read;
                    }
                }
                if (destPin.Container is FBDExternalVariable)
                {
                    var externVar = destPin.Container as FBDExternalVariable;
                    if (externVar.HasOutputLink())
                    {
                        DialogManager.ShowInfo("Can not connect External Variable \"Input Pin\" while already has a \"Output Link\"", "External Variable Duplicate Linking");
                        createdGoLink.Remove();
                        return false;
                    }
                    else
                    {
                        externVar.ExternalVariable.ReadWriteType = ParamReadWriteType.Write;
                    }
                }
                if (destPin.Variable != null && destPin.Variable.IsGenericParameter &&
                    destPin.ContainerBlock is FBDFunction && (destPin.ContainerBlock).Pou != null &&
                    (destPin.ContainerBlock).Pou.IsOutputGenericDataType)
                {
                    var destFunc = ((FBDFunction)destPin.ContainerBlock);
                    foreach (var inputPin in destFunc.NonEIInputPins)
                        if (inputPin.Variable.IsGenericParameter && inputPin.ConnectedLHSPin != null)
                        {
                            destPinDataType = inputPin.ActualStorage;
                        }
                }
                if (sourcePinDataType != null && destPinDataType != null)
                {
                    var type1 = sourcePinDataType.GetLeafType();                    
                    if (!(type1.BaseType is GenericType) &&
                        !(TypeManager.Instance.IsSubType(sourcePinDataType.Name, destPinDataType.Name)))
                    {
                        {
                            DialogManager.ShowError("Type \"" + sourcePinDataType.Name + "\" cannot be assigned to Type \"" +
                                               destPinDataType.Name + "\"");
                            return false;
                        }
                    }
                }
                if (createdGoLink.DestPin.InputLink == null)
                    createdGoLink.DestPin.InputLink = new FbdLink(Fbd, createdGoLink);
                else
                {
                    return false;
                }

                createdGoLink.OccuranceNo = getNewLinkOccuranceNo();
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
                return false;
            }
            return true;
        }

        public void OnLinkCreated(object sender, GoSelectionEventArgs e)
        {
           

            var goLink = (GoFbdLink)e.GoObject;
            if (goLink.ToNode is GoVariable)
            {
                var destVar = goLink.ToNode as GoVariable;
                if (destVar != null)
                    if (Fbd.VariableIsAssignedElsewhere(destVar.RelatedFBDVariable))
                    {
                        DialogManager.ShowInfo("Variable \"" + destVar.RelatedFBDVariable.Name +
                                        "\" already assigned in this document");
                        goLink.Remove();
                        return;
                    }
            }

            var compositeUndoRedoAction = new CompositeUndoRedoAction();
            OnLinkCreated(goLink, compositeUndoRedoAction);
        }

        private void OnLinkCreated(GoFbdLink goLink, CompositeUndoRedoAction compositeUndoRedoAction)
        {
            try
            {
                var isLinkCreatedInternal = OnLinkCreatedInternal(goLink);
                if (isLinkCreatedInternal)
                {
                    goLink.FbdLink.LinkLocalId = goLink.FbdLink.FBD.GetLinkLocalId();
                    var action = new EditorAddFbdAction(UndoManager, this, body, goLink);
                    compositeUndoRedoAction.AddAction(action);
                    goLink.FbdLink.AddLinkInteractive(compositeUndoRedoAction);
                    PushAction(compositeUndoRedoAction);
                }
                else
                    goLink.Remove();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
     
        public void OnDeletingElement(object sender, CancelEventArgs e)
        {
            bool cancelDelete = false;
            //Skipping delete confirmation if Variable instance is deleted due to deletion of the variable itself
            if (deleteConfirmation)
            {
                cancelDelete = DialogManager.ShowQuestion("Are you sure you want to delete selected element(s)?",
                                               "Delete Confirmation") == DialogResult.No;
            }

            if (ClipboardElementType != ClipboardElementType.Cut && cancelDelete)
            {
                e.Cancel = true;
                return;
            }

            var nodesGuid = new List<string>();
            foreach (GoObject obj in Selection)
            {
                if (obj is GoFunctionBlock)
                {
                    var block = obj as GoFunctionBlock;
                    
                    if (block.FBDFunctionFunctionBlockBase is FbdFunctionBlock)
                    {
                        var fbdDeviceBlock = block.FBDFunctionFunctionBlockBase as FbdFunctionBlock;
                        
                           
                    }
                }
            }

            MemoryBoxResult messageBoxRes = MemoryBoxResult.None;

            foreach (GoObject goObject in Selection)
                if (goObject is GoFbdElement)
                {
                    var GoElem = goObject as GoFbdElement;
                    var gfb = goObject as GoFunctionBlock;

                    var fbdElem = GoElem.FbdElement;
                    if (fbdElem is FbdFunctionBlock)
                    {
                        var devBlock = fbdElem as FbdFunctionBlock;

                        bool ShouldDeleteSmartInstance;
                        if (messageBoxRes == MemoryBoxResult.None )
                            messageBoxRes = DialogManager.ShowQuestion3ButtonWithYesToAll("Delete  Instance for \"" + devBlock.BlockTag + "\"?", "Delete  Instance Confirmation");

                      
                        {
                            if (messageBoxRes == MemoryBoxResult.NoToAll || messageBoxRes == MemoryBoxResult.No)
                                ShouldDeleteSmartInstance = false;
                            else if (messageBoxRes == MemoryBoxResult.YesToAll || messageBoxRes == MemoryBoxResult.Yes)
                                ShouldDeleteSmartInstance = true;
                            else
                            {
                                var confirm = DialogManager.ShowQuestion3ButtonWithYesToAll("Delete Instance for \"" + devBlock.BlockTag + "\"?", "Delete Instance Confirmation");
                                ShouldDeleteSmartInstance = confirm == MemoryBoxResult.Yes;
                            }
                            if (ShouldDeleteSmartInstance)
                            {
                            }
                        }
                    }
                }

            //add delete action for undo redo
            var elemList = new List<GoObject>();
            var comAction = new CompositeUndoRedoAction();
            try
            {
                foreach (GoObject obj in Selection)
                {
                    if (obj is GoFunctionBlock)
                    {
                        var block = obj as GoFunctionBlock;
                        block.RelatedFunctionBlock.DoBeforeDelete();

                    }
                    if (!(obj is IGoFBDVisualElement))
                        continue;
                    try
                    {
                        if (obj is IGoFBDVisualElement)
                        {
                            var visualElem = obj as IGoFBDVisualElement;
                            visualElem.FbdElementBase.DoBeforeDelete();
                        }
                        if (obj is GoFbdLink)
                        {
                            var link = (GoFbdLink)obj;
                            link.FbdLink.RemoveLinkInteractive(comAction);
                        }
                       
                        #region Add miryousefi 99/02/24 
                        else if (obj is GoFunction)
                        {
                            var block = obj as GoFunction;
                            var tag1=block.FBDFunction.BlockTag;
                            block.FBDFunction.VariableManager.ImplicitLocalVars.Remove(tag1);
                            var elem = ((GoFbdElement)obj).FbdElement;
                            foreach (FbdLink link in elem.FbdLinks)
                            {
                                elemList.Add(link.GoFbdLink);
                                link.RemoveLinkInteractive(comAction);
                                link.Remove();
                            }
                            Fbd.Elements.Remove(elem);
                        }
                        #endregion
                      
                        else
                        {
                            var elem = ((GoFbdElement)obj).FbdElement;
                            foreach (FbdLink link in elem.FbdLinks)
                            {
                                elemList.Add(link.GoFbdLink);
                                link.RemoveLinkInteractive(comAction);
                                link.Remove();
                            }
                            Fbd.Elements.Remove(elem);
                        }


                    }
                    catch (Exception ee)
                    {
                        MainManager.WriteError(ee);
                    }

                    elemList.Add(obj);
                    if (obj is GoFbdElement && ((GoFbdElement)obj).FbdElement != null)
                        ((GoFbdElement)obj).FbdElement.Detach();
                    if (this is GoFBDEditorFF && obj is GoFunctionFunctionBlockBase)
                    {
                        UndoRedoCommandManager.Instance.ForceRefreshSchedule();
                    }
                   

                }
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
            if (!invalidElementDeleted)
            {
                var action = new EditorDeleteFbdAction(UndoManager, this, body, elemList);
                comAction.AddAction(action);
                PushAction(comAction);
            }
            invalidElementDeleted = false;
            MainManager.WriteInfo("Some elements from " + Body.PouBase.Name +
                                                             " just deleted!");

            
            DesktopManager.Instance.OpenEditor(Body.GetPage(), "", null);
        }

        internal FBDElementBase getElement(int localId, string formalParameter)
        {
            GoFbdElement elem = getBlock(localId);
            if (elem == null)
                return null;
            if (elem.FbdElement.LocalId == localId)
            {
                if (string.IsNullOrEmpty(formalParameter))
                    return elem.FbdElement;
                if (elem is GoFunctionFunctionBlockBase)
                    return ((GoFunctionFunctionBlockBase)elem).getPinByName(formalParameter);
            }
            return null;
        }

        internal GoFbdElement getBlock(int localId)
        {
            foreach (GoObject elem in Document)
                if (elem is GoFbdElement)
                    if (((GoFbdElement)elem).FbdElement.LocalId == localId)
                        return (GoFbdElement)elem;
            return null;
        }

        public void AddElements(bool setFBDElements)
        {
            foreach (FbdElement fbdelem in Fbd.Elements)
            {
                fbdelem.GoFbdElement = null;
                GoFbdElement elem = CreateElement(fbdelem, true);
                PointF pos = fbdelem.Location;
                if (setFBDElements && fbdelem.GoFbdElement == null)
                    fbdelem.GoFbdElement = elem;
                fbdelem.Location = pos;
                elem.UpdateAppearance();
            }

            foreach (FbdElement fbdelem in Fbd.Elements)
            {
                foreach (FbdLink link in fbdelem.FbdInputLinks)
                {
                    Document.Add(link.CreateGoLink(this));
                    if (link.GoFbdLink!=null)
                        link.GoFbdLink.UpdateColor();
                }
            }
            foreach (FbdElement fbdelem in Fbd.Elements)
            {
                if (fbdelem is FBDInputExpression)
                {
                    var inExp = fbdelem as FBDInputExpression;
                    inExp.UpdateDeployOnDeviceStatus();
                }
            }
            //RefreshPositions();
        }

        public GoFbdElement CreateElement(FbdElement element, bool AddToDocument)
        {
            GoFbdElement result;
            if (element is FBDFunction)
            {
                result = new GoFunction(this, element, false);
            }
            else if (element is FbdFunctionBlock)
            {
                var fb = (FbdFunctionBlock) element;
                result = new GoFunctionBlock(this, fb, false);
                //     result = new GoFunctionBlock(this.FBD, element, this, func.Type, false, true  /*ke false  851*/);
            }
            else if (element is FBDVariable)
            {
                var var = (FBDVariable) element;
                result = new GoVariable(Fbd, this, var, true);
            }
            else if (element is FBDJump)
            {
                var jump = (FBDJump) element;
                result = new GoJump(Fbd, this, jump);
            }
            else if (element is FBDReturn)
            {
                result = new GoReturn(Fbd, this);
            }
            else if (element is FBDExpression)
            {
                var exp = (FBDExpression) element;
                result = new GoExpression(Fbd, this, exp);
            }
               else if (element is FBDLabel)
            {
                var label = (FBDLabel) element;
                result = new GoLabel(this, label.Label);
            }
            else if (element is FBDText)
            {
                var fbdText = (FBDText) element;
                result = new GoFbdText(this, fbdText.Text);
            }
            else
                return null;

            result.Location = new PointF(element.Location.X, element.Location.Y);
            result.FbdElement = element;
            result.Position = new PointF(element.Left, element.Top);
            result.Initialize(false);
            result.CalculatePositions();
            if (result is GoFunctionFunctionBlockBase)
            {
                result.UpdateStatus();
            }
            if (AddToDocument)
                Document.Add(result);

            if (FindTagForElement != null && result is GoFunctionBlock)
            {
                var fb = result as GoFunctionBlock;
                fb.RelatedFunctionBlock.Tag =
                    FindTagForElement(this, ((GoFunctionBlock) result).RelatedFunctionBlock.InstanceName);
            }
            return result;
        }

        public IGoFBDNodeElement AddElement(Object obj)
        {
            //			int I = 0;
            //			int j = 0;
            //			TAction tmpAction = null;
            try
            {
                if (obj is FbdElement)
                {
                    var elem = (FbdElement)obj;
                    GoFbdElement element = CreateElement(elem, false);
                    element.Initialize(false, false);
                    Document.Add(element);
                    if (ElementAddedEvent != null)
                        ElementAddedEvent(this,
                                          new ElementEventArgs(ElementEventArgs.InsertElementSource.Toolbox, element));
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public void ClearFBD()
        {
            //			this.UndoManager.Disable();
            Selection.Clear();
            Document.Clear();
            //			ActionList.Clear();
            //			Current = SFC;
            //			this.UndoManager.Enable();
            Refresh();
        }

        internal bool LabelIsRefferedByJumps(GoLabel pLabel)
        {
            foreach (GoObject elem in Document)
                if (elem is GoJump)
                {
                    if (((GoJump)elem).RelatedFBDJump.Label == pLabel.RelatedFBDLabel.Label)
                        return true;
                }
            return false;
        }

        protected override void OnExternalObjectsDropped(GoInputEventArgs evt)
        {
            var composite = new CompositeUndoRedoAction();
            foreach (var goObject in Selection)
            {
                if (goObject is GoFbdElement)
                {
                    var goFb = (GoFbdElement)goObject;
                    AttachToThis(goFb, /*AttachType.None*/AttachType.Paste);
                    goFb.UpdateAppearance();
                    if (!IsInternalDragDrop(null))
                    {
                        if (goObject is GoFunctionBlock &&
                            ((FbdFunctionBlock)(((GoFbdElement)goObject).FbdElement)).DeployedOnDevice != null)
                            composite.AddAction(new EditorAddDeployedFbdAction(UndoManager, this, body, goObject));
                        else
                            composite.AddAction(new EditorAddFbdAction(UndoManager, this, body, goObject));
                    }
                }
            }

            if (composite.Actions.Count > 0 && !invalidElementDeleted)
                PushAction(composite);
        }

        public override void Print()
        {
            base.Print();
        }

        protected override DialogResult PrintShowDialog(PrintDocument pd)
        {
            return base.PrintShowDialog(pd);
        }

        public override void PrintPreview()
        {

            PrintManager.ShowPrintPreview();
            //  base.PrintPreview();
        }

        public override void PrintDocumentPage(object sender, PrintPageEventArgs e)
        {
            base.PrintDocumentPage(sender, e);
        }

        protected override void PrintView(Graphics g, RectangleF clipRect)
        {
            base.PrintView(g, clipRect);
        }

        protected override void PrintDecoration(Graphics g, PrintPageEventArgs e, int hpnum, int hpmax, int vpnum, int vpmax)
        {
            base.PrintDecoration(g, e, hpnum, hpmax, vpnum, vpmax);
        }

        private void AttachToThis(GoFbdElement goFb, AttachType attachType)
        {
            goFb.FbdElement.GoFbdElement = goFb;
            goFb.FbdElement.AttachTo(Fbd, attachType);
            goFb.GoFbdEditor = this;
        }

        protected virtual void OnClipboardPasted(object sender, EventArgs e)
        {
           

            var copiedElements = new List<IGoFBDVisualElement>();
            var badCopies = new List<GoObject>();
            var badCopiesNames = "";
            foreach (GoObject goObject in Selection)
            {
                if (!IsBadCopy(goObject, badCopies, ref badCopiesNames))
                    copiedElements.Add((IGoFBDVisualElement)goObject);
            }
            for (int i = copiedElements.Count - 1; i >= 0; i--)
            {
                var goObject = copiedElements[i];
                if (goObject is GoFbdLink)
                {
                    var golink = (GoFbdLink)goObject;
                    var sp = golink.SourcePin;
                    var dp = golink.DestPin;
                    if (ConnectedToABadCopy(sp, badCopies) || ConnectedToABadCopy(dp, badCopies))
                    {
                        copiedElements.Remove(goObject);
                        badCopies.Add(golink);
                    }
                }
            }
            foreach (IGoFBDVisualElement goObject in copiedElements)
            {
                if (goObject is GoFbdElement)
                {
                    AttachToThis(((GoFbdElement)goObject), AttachType.Paste);
                    var fbdElement = ((GoFbdElement)goObject).FbdElement;
                    fbdElement.Location = fbdElement.GoFbdElement.Location;
                    //fbdElement.LocalId = fbdElement.ParentFbd.getLocalId();
                    Fbd.Elements.Add(fbdElement);
                    if (Fbd.BodyFBD.PouBase.NameManager != null)
                        Fbd.BodyFBD.PouBase.NameManager.AddElement(fbdElement);
                    if (goObject is GoFunctionBlock)
                    {
                        var gofb = goObject as GoFunctionBlock;
                        if (ClipboardElementType == ClipboardElementType.Copied)
                            gofb.RelatedFunctionBlock.ChannelNo = 0;

                        //if (DefSmartPref&&string.IsNullOrEmpty(gofb.RelatedFunctionBlock.SmartObject) && gofb.RelatedFunctionBlock.Pou.DefaultSmartObject != null)
                        //    gofb.RelatedFunctionBlock.SmartObjectForPropertyGrid = gofb.RelatedFunctionBlock.Pou.DefaultSmartObject;
                    }
                }
                if (ElementAddedEvent != null)
                    ElementAddedEvent(this,
                                      new ElementEventArgs(ElementEventArgs.InsertElementSource.CopyPaste,
                                                           (IGoFBDNodeElement)goObject));
                if (goObject is GoFbdLink)
                {
                    var goFbdLink = (GoFbdLink)goObject;
                    goFbdLink.UpdateFbdLinkPoints();
                }
            }

            if (copiedElements.Count != 0)
            {
                  PushAction(new EditorCopyFbdAction(UndoManager, this, body, copiedElements));

            }
            if (badCopiesNames.IndexOf("\n") != -1)
            {
                
                if (PreferenceAppSettings.AutoCheckEnabled)
                    MainManager.Instance.CheckCurrentPage();
                DialogManager.ShowError("Could not copy the following objects:" + badCopiesNames);
            }
            foreach (GoObject copy in badCopies)
                Document.Remove(copy);
            DesktopManager.ShowEditor(this.Body.GetPage());                
            Refresh();
        }

        public List<GoFbdLink> GetAllLinks()
        {
            var result = new List<GoFbdLink>();
            foreach (GoObject elem in Document)
            {
                if (elem is GoFbdLink)
                    result.Add((GoFbdLink)elem);
            }
            return result;
        }

        protected virtual bool IsBadCopy(GoObject goObject, ICollection<GoObject> badCopies, ref string badCopiesNames)
        {
            if (!(goObject is GoFbdElement || goObject is GoFbdLink && !(goObject is GoVariable)))
            {
                badCopies.Add(goObject);
                return true;
            }

            if (goObject is GoVariable)
            {
                //don't copy outputVariables unless src and dest editors are different
                var goVar = (GoVariable)goObject;
                if (goVar.FbdElement is FBDOutputVariable &&
                    (goVar.FbdElement.ParentBody.BodyName.Equals(copySourcePouName) ||
                     ((BodyFbd)goVar.FbdElement.ParentBody).GetElementByName(goVar.Name) != null))
                {
                    badCopies.Add(goObject);
                    badCopiesNames += "\n" + goVar.Name;
                    return true;
                }
                return false;
            }
            if (goObject is GoFunctionBlock)
            {
                //case: copying objects from a project to another
                var goBlock = (GoFunctionBlock)goObject;
                var block = ((FbdFunctionBlock)goBlock.FBDFunctionFunctionBlockBase);
                if (!goBlock.FBDFunctionFunctionBlockBase.CheckForCopy())
                {
                    badCopies.Add(goObject);
                    badCopiesNames += "\n" + goBlock.FBDFunctionFunctionBlockBase.TypeName + "(" +
                                      goBlock.FBDFunctionFunctionBlockBase.Description + ")";
                    return true;
                }

                if (!(this is GoFBDEditorFF) && block.Pou != null &&
                    block.Pou.BlockPouType == BlockPouTypeEnum.StandardFFPou)
                {
                    badCopies.Add(goObject);
                    badCopiesNames += "\n" + goBlock.FBDFunctionFunctionBlockBase.TypeName + "(" +
                                      goBlock.FBDFunctionFunctionBlockBase.Description + ")";
                    return true;
                }
                return false;
            }

            if (goObject is GoFbdLink)
            {
                var golink = (GoFbdLink)goObject;
                var sp = golink.SourcePin;
                var dp = golink.DestPin;
                if (sp == null || dp == null || ConnectedToABadCopy(sp, badCopies) || ConnectedToABadCopy(dp, badCopies))
                {
                    badCopies.Add(goObject);
                    return true;
                }
                return false;
            }
            if (goObject is GoExpression)
            {
                //Note: Commented for JoharChi's bulk copy purposes :D
                /*var goExpression = (GoExpression) goObject;
                if (!goExpression.FBDExpression.CheckForCopy())
                {
                    goExpression.FBDExpression.DisconnectFromAllConnectedPins();
                    badCopies.Add(goObject);
                    badCopiesNames += "\n Expression: " + goExpression.FBDExpression.Expression;
                    return true;
                }*/
                return false;
            }
            return false;
        }

        private static bool ConnectedToABadCopy(IPinBase pin, ICollection<GoObject> badCopies)
        {
            if (pin == null || badCopies == null || badCopies.Count == 0 || pin.ConnectedElements.Count == 0)
                return false;
            foreach (GoObject goObj in badCopies)
            {
                var connectedID = ((FBDPin)pin.ConnectedElements[0]).Container.LocalId;
                if (goObj is GoFbdElement && ((GoFbdElement)goObj).FbdElement.LocalId == connectedID)
                    return true;
            }
            return false;
        }

        private static string GetHelpIndex(string pouTypeName)
        {
            if (pouTypeName.Contains("_TO_"))
            {
                return "_TO_";
            }
            switch (pouTypeName)
            {
                default:
                    return pouTypeName;
                case "MUL":
                    return "Multiply";
            }
        }

        private void UpdateHelpProviderKeyword(GoObject currentElem)
        {
            try
            {
                string helpKeyword = "";
                if (currentElem is GoFbdPin)
                {
                }
                else if (currentElem is GoFunctionFunctionBlockBase)
                {
                    var goFb = (GoFunctionFunctionBlockBase)currentElem;
                    if (goFb.FBDFunctionFunctionBlockBase.Pou != null)
                        helpKeyword = GetHelpIndex(goFb.FBDFunctionFunctionBlockBase.Pou.DisplayName);
                }
                else if (currentElem is GoVariable)
                {
                    helpKeyword = "Variable";
                }
                else if (currentElem is GoExpression)
                {
                }
                else if (currentElem is GoLabel)
                {
                }
                goFbdHelpProvider.SetHelpKeyword(this, helpKeyword);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void OnSelectionChanged(object sender, GoSelectionEventArgs e)
        {
            try
            {
                FillPropertyGrid();
                if (Selection.Count == 1)
                    if (Selection.First is GoFunctionFunctionBlockBase)
                    {
                        var block = (GoFunctionFunctionBlockBase)Selection.First;
                        if (block is GoFunctionBlock && WatchEnabled)
                        {
                            //if (lastWatchedFunctionBlock != "")
                            //    FFDAL.DisableFBRefreshGroup(LastWatchedFunctionBlock);
                            var fb = (GoFunctionBlock)block;
                            lastWatchedFunctionBlock = fb.RelatedFunctionBlock.BlockTag;
                            
                        }
                    }
                    else if (Selection.First is GoExpression || Selection.First is GoVariable)
                    {
                        string elemName = "";
                        if (Selection.First is GoExpression)
                            elemName = (Selection.First as GoExpression).Text;
                        else
                            elemName = (Selection.First as GoVariable).Text;

                       
                    }
                if (Selection.First != null)
                {
                    UpdateHelpProviderKeyword(Selection.First);
                }
                else
                {
                    goFbdHelpProvider.SetHelpKeyword(this, "Adding Function Block From Toolbox");
                }

            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }
        }

        private void OnSelectionMovedEvent(object sender, EventArgs e)
        {
            if (Selection.Count == 0)
            {
                return;
            }

            var selectedElements = new List<GoObject>();
            var previousLocations = new List<Object>();

            foreach (GoObject goelem in Selection)
            {
                if (goelem is GoFbdLink)
                {
                    var goLink = (GoFbdLink)goelem;
                    goLink.UpdateFbdLinkPoints();
                    goLink.UpdateRoute();
                    goLink.AutoRescales = true;
                    //selectedElements.Add(goelem);
                    //previousLocations.Add(goLink.FbdLink.RelativeLinkPoints);                    
                    //goLink.FbdLink.ImportSourcePath(goLink);
                }
            }
            foreach (GoObject goelem in Selection)
            {
                if (goelem is GoFbdElement)
                {
                    selectedElements.Add(goelem);
                    var goFbdElem = (GoFbdElement)goelem;
                    previousLocations.Add(goFbdElem.FbdElement.Location);
                    goFbdElem.FbdElement.Location = goelem.Location;
                }
            }
            propertyGrid.Refresh();
            var compositeAction = new CompositeUndoRedoAction();
            compositeAction.AddAction(new EditorMoveFbdAction(UndoManager, this, body, selectedElements,
                                                              previousLocations));
            PushAction(compositeAction);
           
        }

        private void GoFBDEditorContextMenu_Popup(object sender, EventArgs e)
        {
            cmnuInputExp.Visible = expDropped;
            cmnuOutputExp.Visible = expDropped;
            cmnuCopy.Visible = Selection.Count > 0 && !expDropped;
            cmnuCut.Visible = Selection.Count > 0 && !expDropped;
            cmnuDelete.Visible = Selection.Count > 0 && !expDropped;
            cmnuPaste.Visible = !expDropped;
        }

        public GoView GetCurrentGoView()
        {
            if (MainManager.Instance.ActiveMdiChild != null)
                return MainManager.Instance.ActiveMdiChild.ActiveControl as GoView;
            return null;
        }

        internal void cmnuCopy_Click(object sender, EventArgs e)
        {
            CopySelectionToClipboard();
        }


        internal void cmnuPaste_Click(object sender, EventArgs e)
        {
            Paste();
        }

        internal void cmnuCut_Click(object sender, EventArgs e)
        {
            CutSelectionToClipBoard();
        }

        internal void cmnuDelete_Click(object sender, EventArgs e)
        {
            DeleteSelectedElements();
        }

        public void cmnuWatch_Click(object sender, EventArgs e)
        {
            if (Selection.Count != 1)
                return;

            var gofb = Selection.CopyArray()[0] as GoFunctionBlock;
            if (gofb != null)
                MainManager.AddNewWatch(gofb);
        }

        public void cmnuFindGlobalPinLocalUsage_Click(object sender, EventArgs e)
        {
            if (Selection.Count != 1)
                return;

            object selected = Selection.CopyArray()[0];
            var result = new List<SearchedProjectItem>();
            if (selected is GoFbdPin)
            {
                var gofp = selected as GoFbdPin;
                result = ProjectSearcher.FindPinUsagesGlobally(gofp.FbdPin);
            }
            SearchResultControl.showResults(result, 0);
        }

        public void cmnuFindLocalUsage_Click(object sender, EventArgs e)
        {
            if (Selection.Count != 1)
            {
                return;
            }

            object selected = Selection.CopyArray()[0];
            var result = new List<SearchedProjectItem>();
            if (selected is GoFunctionFunctionBlockBase)
            {
                var gof = selected as GoFunctionFunctionBlockBase;
                result =
                    ProjectSearcher.FindFBUsages(gof.FBDFunctionFunctionBlockBase.Pou.DisplayName,
                                                 gof.FBDFunctionFunctionBlockBase.RelatedTreeNode);
            }
            else if (selected is GoFbdElement)
            {
                var elem = selected as GoFbdElement;
                result = elem.FindUsage();
            }
            else if (selected is GoFbdPin)
            {
                var gofp = selected as GoFbdPin;
                result = ProjectSearcher.FindPinUsagesLocally(gofp.FbdPin);//ProjectSearcher.FindPinUsagesLocally(gofp.FbdPin);
            }

            SearchResultControl.showResults(result, 0);
        }

        public void cmnuProperties_Click(object sender, EventArgs e)
        {
            if (Selection.Count != 1)
            {
                return;
            }
            /* if (!(Selection.CopyArray()[0] is GoFunctionBlock))
             {
                 return;
             }*/
            MainManager.Instance.ShowProperties();
        }

        public void cmnuRootMenu_Click(object sender, EventArgs e)
        {
            //            var testForm = new TestForm();
            //            testForm.Show();
        }
        public RectangleF SelectionRectange
        {
            get;            
            set;
        }
        public void UpdatePropertyGrid()
        {
            try
            {
                if (UpdatePropertyGridDisabled)
                    return;
                if (PropertyGrid != null)
                {
                    try
                    {
                        var ar = new ArrayList();
                        foreach (GoObject obj in Selection)
                        {
                            if (obj is GoFbdElement)
                                ar.Add(((GoFbdElement)obj).FbdElement);
                            else if (obj is GoFbdPin)
                                ar.Add(((GoFbdPin)obj).FbdPin);
                            //else if (obj is GoFbdLink)
                            //    ar.Add(((GoFbdLink)obj).FbdLink);
                        }
                        PropertyGrid.SelectedObjects = ar.ToArray();
                    }
                    catch (Exception e1)
                    {
                        MainManager.WriteError(e1);
                    }
                }
            }
            catch (Exception e1)
            {
                Main.Migrate.MainManager.WriteError(e1);
            }

        }
        protected override void OnMouseUp(MouseEventArgs evt)
        {
            //Allowing context menu actions to occur on multiple selected objects
            ContextClickSingleSelection = false;

            SelectionEndPoint = new PointF((evt.Location.X + HorizontalScrollBar.Value) / ZoomScale, (evt.Location.Y + VerticalScrollBar.Value) / ZoomScale);
            
            base.OnMouseUp(evt);

            bool isMovement = false;
            if (Selection != null && Selection.Count == 1 && Selection.First is GoFbdLink)
            {
                var link = Selection.First as GoFbdLink;
                if (isMovement)
                {
                    var movedLink = new List<GoObject>();
                    var previousLocation = new List<object>();
                    movedLink.Add(link);
                    previousLocation.Add(link.FbdLink.OldSourcePath);
                    PushAction(new EditorMoveFbdAction(UndoManager, this, body, movedLink, previousLocation));
                }
            }
            else if (Selection != null && Selection.Count == 1 && Selection.First is GoFbdPin)
            {
                var pin = Selection.First as GoFbdPin;
               
            }
            if (State == GraphicalEditorState.SelectRegion)
            {               
                State = GraphicalEditorState.SelectRegion;
                Selection.Clear();
                SelectRegion(Math.Min(SelectionStartPoint.X, SelectionEndPoint.X),
                             Math.Min(SelectionStartPoint.Y, SelectionEndPoint.Y),
                             Math.Max(SelectionStartPoint.X, SelectionEndPoint.X),
                             Math.Max(SelectionStartPoint.Y, SelectionEndPoint.Y));
            }
         if (evt.Button == System.Windows.Forms.MouseButtons.Left)
            UpdatePropertyGrid();
            //  SelectionRectange = new RectangleF(evt.Location);
        }

        //        protected override void OnObjectContextClicked(GoObjectEventArgs evt)
        //        {
        //        }

        //To navigate on pins whose names start with the pressed key
        protected override void OnKeyDown(KeyEventArgs e)
        {
            try
            {
                base.OnKeyDown(e);
                if (Selection.Count == 0 || Selection.First == null)
                    return;

                string inputChar;
                if (e.Shift && e.KeyCode.Equals(Keys.OemMinus))
                    inputChar = "_";
                else
                {
                    if (e.Shift || e.Control || e.Alt)
                        return;
                    inputChar = ((char)e.KeyValue).ToString();
                }
                var c = (char)e.KeyCode;

                if (e.KeyCode != Keys.F1 && (char.IsLetterOrDigit(c) || (e.Shift && e.KeyCode.Equals(Keys.OemMinus))))
                //            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || c == '-')
                {
                    GoFunctionBlock relatedBlock = null;

                    if (Selection.First is GoFbdPin)
                    {
                        var pin = Selection.First as GoFbdPin;

                        if (pin != null)
                            relatedBlock = ((GoFunctionBlock)pin.FbdPin.BlockRefrencePin.Container.GoFbdElement);
                    }

                    else if (Selection.First is GoFunctionBlock)
                    {
                        relatedBlock = Selection.First as GoFunctionBlock;
                    }

                    if (relatedBlock != null)
                    {
                        GoFbdPin pin = relatedBlock.getNextPin(inputChar);
                        if (pin != null)
                        {
                            Selection.Clear();
                            Selection.Add(pin);
                            Focus();
                            ScrollRectangleToVisible(new RectangleF(pin.Location, pin.Size));
                        }
                        else
                        {
                            //                        MessageBox.Show("No such pin found!");
                            //                      Selection.Add(relatedBlock);
                            Focus();
                            ScrollRectangleToVisible(new RectangleF(relatedBlock.Location, relatedBlock.Size));
                        }
                        return;
                    }
                }

                else if (e.KeyCode.Equals(Keys.Left) && e.Control && e.Alt && Selection.First is GoVariable)
                    FindNextVariableUsage((GoVariable)Selection.First);

                else if (e.KeyCode.Equals(Keys.Right) && e.Control && e.Alt && Selection.First is GoVariable)
                    FindPreviousVariableUsage((GoVariable)Selection.First);

                else if (e.KeyCode.Equals(Keys.Down) && Selection.First is GoFbdPin)
                    FindNextPin((GoFbdPin)Selection.First);

                else if (e.KeyCode.Equals(Keys.Up) && Selection.First is GoFbdPin)
                    FindPreviousPin((GoFbdPin)Selection.First);
            }
            catch (Exception e1)
            {
                MainManager.WriteError(e1);
            }
        }

        private void FindPreviousPin(GoFbdPin pin)
        {
            var relatedBlock = ((GoFunctionBlock)pin.FbdPin.BlockRefrencePin.Container.GoFbdElement);
            int index = relatedBlock.getPinIndex(pin);

            if (index > 0)
                ShowPin(relatedBlock.Pins[index - 1]);
        }

        private void FindNextPin(GoFbdPin pin)
        {
            var relatedBlock = ((GoFunctionBlock)pin.FbdPin.BlockRefrencePin.Container.GoFbdElement);
            int index = relatedBlock.getPinIndex(pin);

            if (index < relatedBlock.Pins.Count - 1 && index != -1)
                ShowPin(relatedBlock.Pins[index + 1]);
        }

        private void FindPreviousVariableUsage(GoVariable variable)
        {
            List<FBDVariable> vars = body.getAllFBDVariables();
            int index = vars.IndexOf((FBDVariable)variable.FbdElement);

            if (index > 0)
                for (int i = index - 1; i >= 0; i--)
                {
                    if (vars[i].Name.Equals(variable.Name))
                    {
                        ShowVariable(i);
                        break;
                    }
                }
        }

        private void FindNextVariableUsage(GoVariable variable)
        {
            List<FBDVariable> vars = body.getAllFBDVariables();
            int index = vars.IndexOf((FBDVariable)variable.FbdElement);

            if (index < vars.Count - 1)
                for (int i = index + 1; i < vars.Count; i++)
                {
                    if (vars[i].Name.Equals(variable.Name))
                    {
                        ShowVariable(i);
                        break;
                    }
                }
        }

        private void ShowPin(GoFbdPin pin)
        {
            Selection.Clear();
            Selection.Add(pin);
            Focus();
            ScrollRectangleToVisible(new RectangleF(pin.Location, pin.Size));
        }

        private void ShowVariable(int index)
        {
            var vars = body.getAllFBDVariables();
            Selection.Clear();
            Selection.Add(vars[index].GoFbdElement);
            Focus();
            ScrollRectangleToVisible(
                new RectangleF(vars[index].GoFbdElement.Location, vars[index].GoFbdElement.Size));
        }

        public PointF SelectionStartPoint { get; set; }
        public PointF SelectionEndPoint { get; set; }
      
        protected override void OnMouseDown(MouseEventArgs e)
        {
            try
            {
                if (e.Button == MouseButtons.Right)
                {
                }
                if (e.Button == MouseButtons.Left)
                    SelectionStartPoint = new PointF((e.Location.X + HorizontalScrollBar.Value)/ZoomScale,
                                                     (e.Location.Y + VerticalScrollBar.Value)/ZoomScale);
                base.OnMouseDown(e);
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (WatchEnabled && e.Button == MouseButtons.Left && Selection.Count == 1 &&
                Selection.First is GoFunctionBlock)
            {
                //   var goFB = Selection.First as GoFunctionBlock;
                //MainManager.MainPage.AddNewWatch(goFB);
                //MainManager.MainPage.ShowWatch();
            }
        }


        public string getCode()
        {
            return Fbd.getCode();
        }

        internal uint getNewLinkOccuranceNo()
        {
            var ba = new BitArray(1000);
            ba[0] = true;
            foreach (GoObject elem in Document)
                if (elem is GoFbdLink)
                {
                    ba[(int)((GoFbdLink)elem).OccuranceNo] = true;
                }
            uint w = 0;
            foreach (bool bit in ba)
            {
                if (!bit)
                    return w;
                w++;
            }
            return 1000;
        }

        private int getFBCount()
        {
            int res = 0;
            foreach (GoObject elem in Document)
                if (elem is GoFunctionBlock)
                    res++;
            return res;
        }

        //public void errorsList_AfterInsertedError(object sender, EditorErrorElementBase item)
        //{
        //    if (AfterOccursError != null)
        //        AfterOccursError(item);
        //}

        //public void errorsList_AfterRemovedError(object sender, EditorErrorElementBase item)
        //{
        //    if (AfterRemoveError != null)
        //        AfterRemoveError(item);
        //}

        public event ElementAddedEvent ElementAddedEvent;

        //public event ElementDeletingEvent ElementDeletingEvent;

        public GoPolygon getLeftArrow(bool DrawShadow, int x1, int y1, int x2, int y2)
        {
            //x1 -= this. XOffset;  // to make it synchronized with current Scroll
            //y1 -= YOffset;
            //x2 -= XOffset;
            //y2 -= YOffset;

            var rect = new RectangleF(new PointF(x1, y1), new SizeF((x2 - x1), (y2 - y1)));
            /*      5
                    |\
             0------6 \
             |         4
             1------2 /
                    |/
                    3
             */
            var p0 = new PointF(rect.Left, rect.Top + rect.Height / 4);
            var p1 = new PointF(rect.Left, rect.Top + rect.Height * 3 / 4);
            var p2 = new PointF(rect.Left + rect.Width * 3 / 4, p1.Y);
            var p3 = new PointF(p2.X, rect.Bottom);
            var p4 = new PointF(rect.Right, rect.Top + rect.Height / 2);
            var p5 = new PointF(rect.Left + rect.Width * 3 / 4, rect.Top);
            var p6 = new PointF(p5.X, rect.Top + rect.Height / 4);
            var path = new GraphicsPath();
            path.AddLine(p0, p1);
            path.AddLine(p1, p2);
            path.AddLine(p2, p3);
            path.AddLine(p3, p4);
            path.AddLine(p4, p5);
            path.AddLine(p5, p6);
            path.AddLine(p6, p0);

            new SolidBrush(Color.Black);
            //new LinearGradientBrush(new PointF(Math.Min(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale), new PointF(Math.Max(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale), currentBrush.Color, this.ContentBrushColor);
            // path.CloseAllFigures();
            var points = new PointF[7];
            points[0] = p0;
            points[1] = p1;
            points[2] = p2;
            points[3] = p3;
            points[4] = p4;
            points[5] = p5;
            points[6] = p6;
            var polygun = new GoPolygon();
            polygun.SetPoints(points);
            return polygun;
            //            graphics.FillPath(drawBrush, path);
            //            graphics.DrawEllipse(currentPen, new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale), (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
        }

        public void AddFBInstancesToNetwork()
        {
        }

        public FbdFunctionFunctionBlockBase getBlockByGeneratedCodeAdress(int generatedCodeLineNo, int generatedCodeCol)
        {
            foreach (FBDElementBase elem in Fbd.Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                {
                    var block = (FbdFunctionFunctionBlockBase)elem;
                    if (block.STCodeStartLine == generatedCodeLineNo &&
                        block.STCodeStartColumn < generatedCodeCol &&
                        block.STCodeEndColumn >= generatedCodeCol)
                        return block;
                    if (generatedCodeLineNo > block.STCodeStartLine &&
                        generatedCodeLineNo <= block.STCodeEndLine)
                        return block;
                }
            return null;
        }

        public void ClearCurrentNode()
        {
            foreach (FbdElement elem in Fbd.Elements)
                if (elem.IsActive)
                    elem.IsActive = false;
        }

        private List<FbdFunctionFunctionBlockBase> getActiveFunctionFunctionBlockBases()
        {
            var functionFunctionBlockBases = new List<FbdFunctionFunctionBlockBase>();
            if (Body != null)
                foreach (FbdElement elem in Body.FBD.Elements)
                    if (elem is FbdFunctionFunctionBlockBase)
                        functionFunctionBlockBases.Add(elem as FbdFunctionFunctionBlockBase);
            return functionFunctionBlockBases;
        }

        private void clearTags()
        {
            BeginUpdate();
            try
            {
                foreach (GoObject elem in Document)
                {
                    if (elem is GoFbdLink)
                    {
                        var goLink = (GoFbdLink)elem;
                        goLink.BrushColor = DefaultForeColor;
                    }
                    if (!(elem is GoFbdElement))
                        continue;
                    //var goelem = elem as GoFbdElement;
                    //if (!ElementIsInVisibleArea(goelem))
                    //    continue;
                    if (elem is GoFunctionFunctionBlockBase)
                        ((GoFunctionFunctionBlockBase)elem).ClearTags();
                    if (elem is GoVariable)
                        ((GoVariable)elem).ClearTags();
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            EndUpdate();
        }

        public void FindUsageOfVariable(string varName)
        {
            var page = MainManager.Instance.ActiveMdiChild as Page;
            if (page == null || page.RelatedTreeNode == null)
                return;
            var result = ProjectSearcher.Search(SearchArg.Variable, page.RelatedTreeNode, "\\b" + varName + "\\b", null,
                                                null);
            if (result != null)
                SearchResultControl.showResults(result, 0);
        }

        public void ShowBlock(FbdFunctionFunctionBlockBase fbdFunctionFunctionBlockBase)
        {
            Selection.Clear();
            Selection.Add(fbdFunctionFunctionBlockBase.RelatedGoFunctionFunctionBlock);
            Focus();
            ScrollRectangleToVisible(
                new RectangleF(fbdFunctionFunctionBlockBase.RelatedGoFunctionFunctionBlock.Location,
                               fbdFunctionFunctionBlockBase.RelatedGoFunctionFunctionBlock.Size));
        }

        public void UpdateShowOverView(bool ShowState)
        {
            if (ShowState)
            {
                //var ovrView = new GoOverview();
                //ovrView.Observed = this;
                //var page = new Page();
                //page.Controls.Add(ovrView);
                //MainManager.DesktopManager.Pages.Add(page);
                //MainManager.DesktopManager.OpenEditor(page,"",null);

            }
        }


        public EditorPrintManager PrintManager
        {
            get;
            set;
        }


        private int getIntegerAwayFromZero(double num)
        {
            if (num >= 0)
                return (int)Math.Ceiling(num);

            return (int)-Math.Ceiling(Math.Abs(num));
        }

        private Point _lastTopLeft;

        //*Importan* Every time you call this method, the printing process will restart
        public Size getWholePrintSize(float scale)
        {
            Point topLeft;
            Point bottomRight;
            getLocation(out topLeft, out bottomRight);
            _lastTopLeft = topLeft;

            return new Size(bottomRight.X - topLeft.X,bottomRight.Y - topLeft.Y);
        }

        private void ConfirmPrintPreview()
        {
            if (Selection.Count > 0)
            {
                DialogResult result =
                    DialogManager.ShowQuestionWarning("You have selected " + Selection.Count + " item(s) to preview. Are you sure do you want to continue?" +
                        "\nYes, preview selected item(s)." + "\nNo, preview all of the items.",
                        "Print Preview");
                if (result == DialogResult.No)
                    Selection.Clear();
            }
        }



        private void getLocation(GoCollection col, out PointF topLeftFloat, out PointF bottomRightFloat)
        {
/*          topLeftFloat = new PointF();
            bottomRightFloat = new PointF();

            bool isFirst = true;

            foreach (GoObject goObj in col)
            {
                if (isFirst)
                {
                    topLeftFloat = new PointF(goObj.Location.X, goObj.Location.Y);
                    bottomRightFloat = new PointF(goObj.Location.X + goObj.Size.Width, goObj.Location.Y + goObj.Size.Height);

                    isFirst = false;
                }
                else
                {
                    if (goObj.Location.X < topLeftFloat.X)
                        topLeftFloat.X = goObj.Location.X;
                    else if (goObj.Location.X + goObj.Size.Width > bottomRightFloat.X)
                        bottomRightFloat.X = goObj.Location.X + goObj.Size.Width;

                    if (goObj.Location.Y < topLeftFloat.Y)
                        topLeftFloat.Y = goObj.Location.Y;
                    else if (goObj.Location.Y + goObj.Size.Height > bottomRightFloat.Y)
                        bottomRightFloat.Y = goObj.Location.Y + goObj.Size.Height;
                    
                }
            }
*/ 
            RectangleF bound = GoDocument.ComputeBounds(col, this);
            topLeftFloat = bound.Location;
            bottomRightFloat = new PointF(bound.Location.X + bound.Size.Width, bound.Location.Y + bound.Size.Height);
        }

        public void getLocation(out Point topLeft, out Point bottomRight)
        {
            GoCollection col = new GoCollection();
            if (Selection.Count == 0)
            {
                SelectAll();
                col.AddRange(Selection);
                Selection.Clear();
            }
            else
                col.AddRange(Selection);

            PointF topLeftFloat;
            PointF bottomRightFloat;

            getLocation(col,out topLeftFloat,out bottomRightFloat);

            topLeft = new Point(getIntegerAwayFromZero(topLeftFloat.X), getIntegerAwayFromZero(topLeftFloat.Y));
            bottomRight = new Point(getIntegerAwayFromZero(bottomRightFloat.X), getIntegerAwayFromZero(bottomRightFloat.Y));

            //Round X to Width size
            if (topLeft.X < 0)
                topLeft.X = getIntegerAwayFromZero((double)topLeft.X / PrintManager.getPageWidthInScale()) * PrintManager.getPageWidthInScale();
            else
                topLeft.X = (topLeft.X / PrintManager.getPageWidthInScale()) * PrintManager.getPageWidthInScale();

            if (topLeft.Y < 0)
                topLeft.Y = getIntegerAwayFromZero((double)topLeft.Y / PrintManager.getPageHeightInScale()) * PrintManager.getPageHeightInScale();
            else
                topLeft.Y = (topLeft.Y / PrintManager.getPageHeightInScale()) * PrintManager.getPageHeightInScale();


            if (bottomRight.X < 0)
                bottomRight.X = (bottomRight.X / PrintManager.getPageWidthInScale()) * PrintManager.getPageWidthInScale();
            else
                bottomRight.X = getIntegerAwayFromZero((double)bottomRight.X / PrintManager.getPageWidthInScale()) * PrintManager.getPageWidthInScale();

            if (bottomRight.Y < 0)
                bottomRight.Y = (bottomRight.Y / PrintManager.getPageHeightInScale()) * PrintManager.getPageHeightInScale();
            else
                bottomRight.Y = getIntegerAwayFromZero((double)bottomRight.Y / PrintManager.getPageHeightInScale()) * PrintManager.getPageHeightInScale();
        }

        public override PointF PrintDocumentTopLeft
        {
            get
            {
                Point topLeft;
                Point bottomRight;
                getLocation(out topLeft, out bottomRight);
                return new PointF(topLeft.X, topLeft.Y);
            }
        }

        //******************** Reset GoView Printing Process ******************
        private void ResetGoViewPrintingProcess()
        {
            base.PrintPreview();
        }
        protected override void PrintPreviewShowDialog(PrintDocument pd)
        {
            // This method should be empty //
            // Reset printing //
        }
        //******************** ***************************** ******************

        public void BeforePrint(bool isRefresh = false)
        {
            if(!isRefresh)
                ConfirmPrintPreview();
            ResetGoViewPrintingProcess();
        }

        public void DrawPartialOn(Graphics Graphics, Rectangle rectangle, bool drawBgrRect, Point DrawingPositionTopLeft, float DrawScale)
        {
            
            try
            {
            PrintScale = DrawScale;
            PrintsViewObjects = false;
            Rectangle r = new Rectangle(DrawingPositionTopLeft.X, DrawingPositionTopLeft.Y,PrintManager.PageVisibleWidth , PrintManager.PageVisibleHeight);
            if (Selection.Count == 0)
            {
                PageSettings _pageSettings = new PageSettings();
                PrintPageEventArgs eventArgs = new PrintPageEventArgs(Graphics, r, r, _pageSettings);
                PrintDocumentPage(this, eventArgs);
            }
            else
            {
                Point realLocation = new Point(rectangle.Location.X + _lastTopLeft.X, rectangle.Location.Y + _lastTopLeft.Y);
                Rectangle rectangleWithRealLoaction = new Rectangle(realLocation, rectangle.Size);

                Bitmap image;
                GoCollection col = new GoCollection();

                col.AddRange(Selection);
                Selection.Clear();
                /* Paper size unit is (1/100 inch)
                 * 1 inch = 96 pixel
                 * 1/100 inch = 0.96 pixel
                 */
                image = GetBitmapFromCollection(col, rectangleWithRealLoaction,(float)0.96, true);
                Selection.AddRange(col);
                Bitmap ScaledImage = image;
                if (DrawScale != 1.0)
                    ScaledImage = (Bitmap)Printing.HeaderDesigner.GraphicsHelper.ResizeImage(image, (int)(image.Width * DrawScale), (int)(image.Height * DrawScale));

                Graphics.DrawImage(ScaledImage.Clone(new Rectangle(0, 0, ScaledImage.Width, ScaledImage.Height), image.PixelFormat), DrawingPositionTopLeft);

            }
//            if (drawBgrRect)
//                Graphics.DrawRectangle(new Pen(Brushes.Black), DrawingPositionTopLeft.X, DrawingPositionTopLeft.Y, rectangle.Width, rectangle.Height);
            }
            catch (Exception e)
            {
                MainManager.WriteError("Can not create a print preview for this document.");
            }
        }

        protected override void OnSelectionFinished(EventArgs evt)
        {

            SelectionRectange = SelectionEndPoint.X > SelectionStartPoint.X ? new RectangleF(SelectionStartPoint, new SizeF(SelectionEndPoint.X - SelectionStartPoint.X, SelectionEndPoint.Y - SelectionStartPoint.Y)) : new RectangleF(SelectionEndPoint, new SizeF(SelectionStartPoint.X - SelectionEndPoint.X, SelectionStartPoint.Y - SelectionEndPoint.Y));

            base.OnSelectionFinished(evt);
        }

        protected override void OnSelectionStarting(EventArgs evt)
        {
            base.OnSelectionStarting(evt);
        }

        public void UpdateBlockAccordingToPou(FbdFunctionBlock relatedFunctionBlock)
        {
            if (relatedFunctionBlock==null)
                return;
            var cmpsAction = new CompositeUndoRedoAction();
            var newBlock=CreateBlockInteractive(relatedFunctionBlock.ManIdDevId, relatedFunctionBlock.DeployedOnDevice,
                                   FbdElementType.FunctionBlock, relatedFunctionBlock.TypeName, true, cmpsAction) as GoFunctionBlock    ;
            if (newBlock == null)
                return;
            relatedFunctionBlock.CopyTo(newBlock.RelatedFunctionBlock);
            newBlock.RelatedFunctionBlock.Color1 = Color.Khaki;
            newBlock.Initialize(false, true);
//            return InsertCreatedBlock(fb, source, manIdDevId, blockName, position, action, forceSaveTree);
            InsertCreatedBlock(newBlock, ElementEventArgs.InsertElementSource.Toolbox, relatedFunctionBlock.ManIdDevId, relatedFunctionBlock.TypeName, new Point((int)relatedFunctionBlock.Location.X+200, (int)relatedFunctionBlock.Location.Y), cmpsAction);
            foreach (GoFbdPin goFbdPin in relatedFunctionBlock.GoFunctionFunctionBlockBase.InputViews)
            {
                if (goFbdPin!=null&&goFbdPin.Port!=null&&goFbdPin.Port.SourceLinksCount>0)
                {
                    var inputLink =goFbdPin.Port.SourceLinks.First;
                    inputLink.ToPort = newBlock.InputViews[goFbdPin.Name].FbdPin.GoFbdPin.Port;
                }  
            }
            foreach (GoFbdPin goFbdPin in relatedFunctionBlock.GoFunctionFunctionBlockBase.OutputViews)
            {
                if (goFbdPin != null && goFbdPin.Port != null && goFbdPin.Port.DestinationLinksCount > 0)
                {
                    foreach (IGoLink destinationLink in goFbdPin.Port.DestinationLinks)
                    {
                        var outLink = goFbdPin.Port.SourceLinks.First;
                        outLink.FromPort = newBlock.OutputViews[goFbdPin.Name].FbdPin.GoFbdPin.Port;
                    }
                }
            }
        }

        public void UpdatePageBreakVisibility()
        {
            GoGrid goGrid = BackgroundGrid;
            if (PouBase.PageBreakVisibility)
            {
                goGrid.Style = GoViewGridStyle.Line;
                goGrid.LineDashStyle = DashStyle.Dash;
                goGrid.LineColor = Color.LightGray;
                goGrid.CellSize = new SizeF(PrintManager.getPageWidthInScale(), PrintManager.getPageHeightInScale());
                goGrid.LineWidth = 1;
            }

            goGrid.Visible = PouBase.PageBreakVisibility;
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            UpdatePageBreakVisibility();
        }


    }

    public class ElementEventArgs : EventArgs
    {
#region InsertElementSource enum

        public enum InsertElementSource
        {
            TreeView,
            Toolbox,
            CopyPaste,
            ImportFromExcel
        }

#endregion

        public ElementEventArgs(InsertElementSource source, IGoFBDNodeElement pElement)
        {
            Source = source;
            Element = pElement;
        }

        public IGoFBDNodeElement Element { get; set; }

        public InsertElementSource Source { get; set; }
    }

    public delegate object FindTagForElement(object sender, string fFFBInstance);

    public delegate void ElementAddedEvent(object sender, ElementEventArgs args);

    public delegate void ElementDeletingEvent(object sender, ElementEventArgs args);

    public delegate void FunctionBlockDropHandler(object tag, Body body, string fFFBInstance);

    public delegate void GoFBDElementDeleted(object sender, object tag);

    public enum IOPinViewableText
    {
        Default,
        PhysicalAddr,
        LogicalAddr,
        TAG
    }
}
