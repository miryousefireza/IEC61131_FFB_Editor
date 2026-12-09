using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// This class is the manager of all drawing objects and functionalities for ladder
    /// It manages drawing, refreshing and editing ladder elements
    /// </summary>
    public class LadderEditor : SFCLDEditorBase, IEnumerable
    {
        #region Constructors

        public LadderEditor(Body body, VariableManager manager)
        {
            OldHitElement = null;

            VariableManager = manager;
            VariableManager.OnVariableChange += OnVariableChange;
            Body = (BodyLD) body;
            Init();
            RefreshLadder(this, true);
            RefreshLadder(this, false);
            Application.Idle += Application_Idle;
            Enter += FocusEnterd;
            Leave += FocusLeft;
            holdingKeys = new Hashtable();
        }

        public LadderEditor(VariableManager manager)
        {
            OldHitElement = null;

            VariableManager = manager;
            Init();
            RefreshLadder(this, true);
            RefreshLadder(this, false);
            Application.Idle += Application_Idle;

            holdingKeys = new Hashtable();
            cmnu_properties = new MenuItem();
        }

        private void FocusEnterd(object sender, EventArgs e)
        {
            MainManager.Instance.SetCurFocusedUndoableTo(this);
        }

        private static void FocusLeft(object sender, EventArgs e)
        {
            MainManager.Instance.ClearCurFocusedUndoable();
        }

        #endregion

        #region Fields

        private Ladder _ladder;
        private BodyLD body;
        internal LadderElementType FInsertElementType;
        internal TBindIOVariableEvent FOnBindIOVariable;
        internal object FOnHintInfo;
        internal bool FPrinting;
        private SolidBrush highlightErrorBrush;
        private SizeF internalRoundness1 = new SizeF(5, 5);
        private SizeF internalRoundness2 = new SizeF(3, 3);
        private MenuItem cmnu_properties;

        /// <summary>
        /// The brush that is being used to draw Ladder Background(Background texture of ladder)
        /// </summary>
        public SolidBrush ladderBackGround = (SolidBrush) SystemBrushes.ControlLightLight;

        private LadderElement OldHitElement;
        private float sampleTextHeight = 10;
        private ToolTip toolTip1;

        public override TDrawMode DrawMode
        {
            get { return currentDrawMode; }
            set { SetDrawMode(value); }
        }

        #endregion

        #region New Properties

        public Color LadderBackGroundColor
        {
            get { return ladderBackGround.Color; }
            set
            {
                ladderBackGround = new SolidBrush(value);
                Refresh();
            }
        }

        public override SolidBrush currentBrush
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalBrush;
                    case TDrawMode.Highlight:
                        return highlightBrush;
                    case TDrawMode.Outline:
                        return outlineBrush;
                    case TDrawMode.Active:
                        return activeBrush;
                    case TDrawMode.Error:
                        return errorBrush;
                    case TDrawMode.HighLightError:
                        return highlightErrorBrush;
                    default:
                        return null;
                }
            }
            set { }
        }

        public override SFCLDElementCollection Selection
        {
            get { return Ladder.Selection; }
        }

        public override string Hint { get; set; }

        #endregion

        #region Graphics Methods

        internal float TextWidth(string str, float fontSize)
        {
            return TextSize(str, fontSize).Width;
        }

        internal int TextWidth(string str)
        {
            return (int) TextWidth(str, currentFont.Size);
        }

        internal int BeforeZoomTextWidth(string str)
        {
            return (int) BeforeZoomTextWidth(str, currentFont.Size);
        }

        internal int TextHeight(string str, float fontSize)
        {
            return (int) TextSize(str, fontSize).Height;
        }

        internal int BeforeZoomTextHeight(string str)
        {
            return (int) BeforeZoomTextHeight(str, currentFont.Size);
        }

        public BodyLD BodyLD
        {
            get { return (BodyLD) Body; }
        }

        public override void InitializeComponent()
        {
            BodyLD.OnCreateElement += CreateElement;
            BodyLD.OnRefresh += RefreshLadder;
            BodyLD.OnClearLadder += ClearLadder;

            components = new Container();
            toolTip1 = new ToolTip(components);
            contextMenu1 = new ContextMenu();
            cmnuCut = new MenuItem();
            cmnuCopy = new MenuItem();
            cmnuPaste = new MenuItem();
            cmnuDelete = new MenuItem();
            // 
            // toolTip1
            // 
            toolTip1.AutoPopDelay = 5000;
            toolTip1.InitialDelay = 100;
            toolTip1.ReshowDelay = 0;
            // 
            // GoFBDEditorContextMenu
            // 
            contextMenu1.MenuItems.AddRange(new[]
                                                {
                                                    cmnuCut,
                                                    cmnuCopy,
                                                    cmnuPaste,
                                                    cmnuDelete
                                                });
            contextMenu1.Popup += contextMenu1_Popup;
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
            cmnuDelete.Click += cmnuDelete_Click;
            // 
            // cmnuProperties
            // 
            if (cmnu_properties == null)
                cmnu_properties = new MenuItem();
            cmnu_properties.Index = 4;
            cmnu_properties.Text = "P&roperties";
            cmnu_properties.Click += cmnuProp_Click;
            cmnu_properties.Visible = false;
            contextMenu1.MenuItems.Add(cmnu_properties);
            // 
            // TSFCEditor
            // 
            ContextMenu = contextMenu1;
            Name = "TLadderEditor";
            Size = new Size(150, 130);
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);

            graphics = CreateGraphics();
            //Ladder = CreateLadder();
            //Ladder.Father = null;
            //FSelectedList = new ArrayList();
            //FCurrent = Ladder;
            //FActionList = new ActionCollection();
            //CanRefresh = true;
            //UndoManager = new UndoManager();

            Anchor = ((AnchorStyles.Top | AnchorStyles.Bottom)
                      | AnchorStyles.Left)
                     | AnchorStyles.Right;
            //CurrentIndex = 0;
            Hint = null;
            HorzScrollBar = null;
            Location = new Point(0, 0);
            Modified = false;
            Name = "LadderEditor";
            //OnChange = null;
            //OnCurrentNil = null;
            //OnCurrentSet = null;
            //OnDeleteElement = null;
            //OnRightClick = null;
            //Body.POUName = null;

            //			PropertyGrid = null;
            TabIndex = 9;
            VertScrollBar = null;

            VertScrollBar = new VScrollBar();
            HorzScrollBar = new HScrollBar();

            // 
            // vScrollBar1
            // 
            VertScrollBar.LargeChange = 1;
            VertScrollBar.Maximum = 0;
            VertScrollBar.Name = "vScrollBar1";
            VertScrollBar.TabIndex = 7;
            VertScrollBar.Dock = DockStyle.Right;
            VertScrollBar.Dock = DockStyle.None;
            // 
            // hScrollBar1
            // 
            HorzScrollBar.LargeChange = 1;
            HorzScrollBar.Maximum = 0;
            HorzScrollBar.Name = "hScrollBar1";
            HorzScrollBar.TabIndex = 6;
            HorzScrollBar.Dock = DockStyle.Bottom;
            HorzScrollBar.Dock = DockStyle.None;
            // 
            // GraphicalEditorPage
            // 
            //ClientSize = new System.Drawing.Size(673, 432);
            //ClientSize = new Size(807, 427);
            Controls.Add(VertScrollBar);
            Controls.Add(HorzScrollBar);

            UpdateScrollBarsPosition();

            //Size = new Size(
            //    this.ClientSize.Width - VertScrollBar.Width - 1,
            //    this.ClientSize.Height - HorzScrollBar.Height - 1);
        }

        public void SetLeftMargin(int Value)
        {
            LeftMargin = Value;
        }

        public void SetTopMargin(int Value)
        {
            TopMargin = Value;
        }

        public override void InitParameters()
        {
            SmallSpace = 20;
            PowerLineStartPos = 30;
            Ladder.ZoomScale = 1;
            Ladder.SpaceBetweenRungs = 50;
        }

        public override void InitColors()
        {
            BackGroundColor = SystemColors.Control;
            ShadowBrushColor = Color.FromArgb(140, 200, 200, 200);
            LadderBackGroundColor = Color.White;
            BackGroundColor = SystemColors.Control;
            ErrorPenColor = Color.Black;

            NormalBrushColor = Color.LightBlue;
            NormalFont = new Font("Microsoft Sans Serif", 10F);
            normalPen = new Pen(SystemColors.WindowText);
            NormalPenColor = Color.Black;
            normalFont = new Font(Font.Name, 10, Font.Style);
            normalFont = new Font(Font.Name, 10, Font.Style);
            normalBrush = new SolidBrush(Color.LightBlue); //(SolidBrush)SystemBrushes.Window.Clone();

            HighlightBrushColor = Color.DeepSkyBlue;
            HighlightFont = new Font("Microsoft Sans Serif", 10F);
            HighlightPenColor = Color.Blue;
            HighlightPenColor = Color.Black;

            HighlightErrorPenColor = Color.Blue;
            HighlightBrushColor = Color.DeepSkyBlue;


            ErrorBrushColor = Color.Red;

            OutlineBrushColor = Color.FromArgb(140, 0, 191, 255);
            OutlineFont = new Font("Microsoft Sans Serif", 10F);
            OutlinePenColor = Color.Blue;
            OutlineTransparency = 140;
            OutlinePenColor = HighlightPenColor;
            OutlineBrushColor = HighlightBrushColor;
            OutlineTransparency = 140;

            ActivePenColor = Color.Red;
            ActiveBrushColor = Color.Yellow;
            ActiveFont = new Font("Microsoft Sans Serif", 10F);
            ActivePenColor = Color.Red;
            activeFont = highlightFont;
            activePen = SystemPens.ActiveCaptionText;
            activeFont = new Font(Font.Name, 10, Font.Style);


            highlightFont = normalFont;
            outlineFont = highlightFont;
            highlightPen = new Pen(SystemColors.ControlText);
            highlightFont = new Font(Font.Name, 10, Font.Style);
            highlightBrush = (SolidBrush) SystemBrushes.ControlText.Clone();
            highlightBrush.Color = Color.DeepSkyBlue;
            HighlightErrorBrushColor = Color.Yellow;
            HighlightErrorPenColor = Color.Blue;

            outlinePen = new Pen(SystemColors.ControlText);
            outlineFont = new Font(Font.Name, 10, Font.Style);
            outlineBrush = (SolidBrush) SystemBrushes.ControlText.Clone();


            ErrorPenColor = Color.Black;
            ErrorBrushColor = Color.Red;
            errorFont = HighlightFont;
            errorFont = HighlightFont;
        }

        internal int TextHeight(string str)
        {
            return TextHeight(str, currentFont.Size);
        }

        public new void DragEnter(Object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }

        #endregion

        #region Properties

        internal LadderElementType InsertElementType
        {
            get { return FInsertElementType; }
            set { SetLadderElementType(value); }
        }

        public LadderElement CurrentElement
        {
            get { return BodyLD.Current; }
        }

        public override ArrayList SelectedList
        {
            get { return body.SelectedList; }
            set { body.SelectedList = value; }
        }

        public LadderElementCollection ClipBoardElements
        {
            get
            {
                IDataObject dataObj = Clipboard.GetDataObject();
                string format = typeof (LadderElementCollection).FullName;
                LadderElementCollection result = null;
                if (dataObj != null && dataObj.GetDataPresent(format))
                {
                    result = dataObj.GetData(format) as LadderElementCollection;
                }
                return result;
            }
            set
            {
                if (value == null)
                {
                    return;
                }
                var mem = new MemoryStream();
                var bin = new BinaryFormatter();
                try
                {
                    bin.Serialize(mem, value);
                }
                catch (Exception ex)
                {
                    MainManager.WriteError(ex);
                    MessageBox.Show(ex.Message);
                }

                DataFormats.Format format = DataFormats.GetFormat(typeof (LadderElementCollection).FullName);
                //now copy to clipboard
                IDataObject dataObj = new DataObject();
                dataObj.SetData(format.Name, false, value);
                Clipboard.SetDataObject(dataObj, true);
            }
        }

        public LadderElement Current
        {
            get { return BodyLD.Current; }
            set { BodyLD.Current = value; }
        }


        internal Ladder Ladder
        {
            get { return _ladder; }
            set
            {
                if (_ladder == null)
                    _ladder = new Ladder(VariableManager, body);
                _ladder = value;
                if (_ladder != null)
                    _ladder.Father = null;
                BodyLD.Ladder = value;
                Current = _ladder;
            }
        }

        public override bool CanRefresh
        {
            get { return BodyLD.CanRefresh; }
            set { BodyLD.CanRefresh = value; }
        }

        internal int RungCount
        {
            get { return GetRungCount(); }
        }

        internal bool Eof
        {
            get { return GetEof(); }
        }

        internal bool Bof
        {
            get { return GetBof(); }
        }


        public override bool Modified
        {
            get { return BodyLD.Modified; }
            set { BodyLD.Modified = value; }
        }

        public bool ShowValues
        {
            get { return showValues; }
            set { showValues = value; }
        }

        public override BodySFCLD Body
        {
            get { return body; }
            set
            {
                if (body != value)
                {
                    body = (BodyLD) value;
                    Ladder = ((BodyLD) Body).Ladder;
                    Ladder.Editor = this;
                }
            }
        }

        public object OnHintInfo
        {
            get { return FOnHintInfo; }
            set { FOnHintInfo = value; }
        }

        public float SampleTextHeight
        {
            get { return sampleTextHeight; }
        }

        /// <summary>
        /// Represents Ladder Editor's Background Image
        /// </summary>
        [Browsable(false)]
        public override Image BackgroundImage
        {
            get { return base.BackgroundImage; }
            set { base.BackgroundImage = value; }
        }

        public override SizeF ShadowSize
        {
            get { return shadowSize; }
        }

        public TBindIOVariableEvent OnBindVariable
        {
            get { return FOnBindIOVariable; }
            set { SetOnBindIOVariable(value); }
        }

        [Category("Error Mode")]
        public override Color HighlightErrorBrushColor
        {
            set
            {
                highlightErrorBrush = highlightErrorBrush == null ? new SolidBrush(value) : new SolidBrush(value);
                Refresh();
            }
            get { return highlightErrorBrush.Color; }
        }

        public SizeF ZoomedRoundness
        {
            get { return new SizeF(roundness.Width*MulScale/DivScale, roundness.Height*MulScale/DivScale); }
        }

        public SizeF InternalRoundness1
        {
            get { return internalRoundness1; }

            set { internalRoundness1 = value; }
        }

        public SizeF ZoomedInternalRoundness1
        {
            get { return new SizeF(internalRoundness1.Width*MulScale/DivScale, internalRoundness1.Height*MulScale/DivScale); }
        }

        public SizeF InternalRoundness2
        {
            get { return internalRoundness2; }

            set { internalRoundness2 = value; }
        }

        public SizeF ZoomedInternalRoundness2
        {
            get { return new SizeF(internalRoundness2.Width*MulScale/DivScale, internalRoundness2.Height*MulScale/DivScale); }
        }

        #endregion

        private const int toSetCurrentElemLocalID = -1;
        private int CurrentElemLocalID = -1;
        private bool selectedPinIsInput;

        public bool SelectedPinIsInput
        {
            get { return selectedPinIsInput; }
        }

        #region IEnumerable Members

        public override IEnumerator GetEnumerator()
        {
            return getElements().GetEnumerator();
        }

        #endregion

        #region IGraphicalEditor Members

        public override void PasteClipBoardElement(int x, int y, CompositeSFCLDAction action)
        {
         

            LadderElement destSE = LadderHitTest(x, y);
            if ((ClipBoardElements != null) && (destSE != null))
            {
                LadderElementCollection pasteElemCollection = ClipBoardElements;
                for (int i = pasteElemCollection.Count - 1; i >= 0; i--)
                {
                    SFCLDElement pasteElement = pasteElemCollection[i];
                    pasteElement.Editor = this;
                    pasteElement.AttachTo(Ladder, new List<int>(), new List<string>());
                    AddNonBranch(new Point(x, y), destSE, pasteElement, action);
                }
            }

            NormalMode();
            return;
        }

        public override void UpdateScrollBars()
        {
            float newMax;
            if ((HorzScrollBar != null))
            {
                //change scrollbar positions based on offsets
                newMax = (float) ((LeftMargin + RightMargin)/2.0 + Ladder.ZoomedWidth - ClientRectangle.Width);
                if (Ladder.Left < 0)
                    newMax = newMax + Ladder.Left;
                if (newMax < 0)
                {
                    newMax = 0;
                }
                newMax = newMax/MulScale*DivScale;
                //    HorzScrollBar.Visible := newMax > 0;
                HorzScrollBar.Enabled = newMax > 0;
                HorzScrollBar.LargeChange = Math.Max(ClientRectangle.Width/2, 10);
                HorzScrollBar.SmallChange = Math.Max(ClientRectangle.Width/4, 5);
                HorzScrollBar.Minimum = 0;
                HorzScrollBar.Maximum = (int) (newMax + HorzScrollBar.LargeChange);
                if (XOffset > HorzScrollBar.Maximum)
                    xOffset = HorzScrollBar.Maximum;
                HorzScrollBar.Value = XOffset;
            }
            if ((VertScrollBar != null))
            {
                //	newMax = ((Ladder.Height+LadderTopMargin+LadderBottomMargin) * MulScale) / DivScale - (ClientRectangle.Height - 30)+100* MulScale / DivScale ;
                newMax = ((float) (TopMargin + BottomMargin))/2 + Ladder.ZoomedHeight -
                         (ClientRectangle.Height);
                if (Ladder.Top < 0)
                    newMax = newMax + Ladder.Top;
                if (newMax < 0)
                {
                    newMax = 0;
                }
                newMax = newMax/MulScale*DivScale;
                VertScrollBar.LargeChange = Math.Max(ClientRectangle.Height/2, 10);
                VertScrollBar.SmallChange = Math.Max(ClientRectangle.Height/4, 5);
                VertScrollBar.Enabled = newMax > 0;
                VertScrollBar.Maximum = (int) (newMax + VertScrollBar.LargeChange);
                if (YOffset > VertScrollBar.Maximum)
                    yOffset = VertScrollBar.Maximum;
                VertScrollBar.Value = YOffset;
            }
        }

        public override void ScrollMode()
        {
            //System.Reflection.Assembly oAssembly = System.Reflection.Assembly.LoadFrom(Application.ExecutablePath);
            //System.IO.Stream oStream = oAssembly.GetManifestResourceStream("DXS.PCE.Configuration.Picture.CURSOR.Toolbar.SmoothHand.cur");
            Parent.Cursor = Cursors.Hand; // new Cursor(oStream);
            State = GraphicalEditorState.Scroll;
        }

        public override void Paste()
        {
           
            //"DXS.PCE.Configuration.Picture.CURSOR.Toolbar.paste.cur"
            lastClipboardActionIsCopy = true;
            Parent.Cursor = IconManager.GetCursor("CURSOR.Toolbar.paste.cur");
            State = GraphicalEditorState.Pasting;
            PasteClipBoardElement(MouseDownPos.X, MouseDownPos.Y);
        }

        public override void SelectRegionMode()
        {
            //System.Reflection.Assembly oAssembly = System.Reflection.Assembly.LoadFrom(Application.ExecutablePath);
            //System.IO.Stream oStream = oAssembly.GetManifestResourceStream("DXS.PCE.Configuration.Picture.CURSOR.Toolbar.SmoothArrow.cur");
            Parent.Cursor = Cursors.Arrow; // new Cursor(oStream);
            State = GraphicalEditorState.SelectRegion;
        }

        public override void SetInsertElementMode(int elemType, string elementName, string manidDevId)
        {
            InsertElementMode((LadderElementType) elemType, elementName);
        }

        public override bool Check(ErrorElementCollection ErrorsList)
        {
            bool result;
            try
            {
                RefreshOff();
                result = BodyLD.LadderCompiler.CheckValidity();
                Ladder.getCheckErrorsRecursive(ErrorsList);
                if (result)
                {
                    Dictionary<string, string> generatedCode;
                    var mapping = new List<Mapping>();
                    var bodyPos = new Position(0, 0, 0);
                    BodyLD.LadderCompiler.Compile(ErrorsList, out generatedCode, mapping, ref bodyPos);
                }
            }
            finally
            {
                RefreshOn();
            }
            return result;
        }

        public override void SelectAll()
        {
            Ladder.SelectAll();
            RefreshLadder(this, false);
        }

        public override void CopySelectionToClipboard()
        {
            CopySelectionToClipBoard();
        }

        public override Body BodyBase
        {
            get { return body; }
            set
            {
                if (value is BodyLD)
                    body = (BodyLD) value;
            }
        }

        public override Icon Icon
        {
            get { return IconManager.GetIcon("POUsImage.Ladder.ico"); }
        }

        public override TNotifyEvent OnChange
        {
            get { throw new Exception("The method or operation is not implemented."); }
            set { throw new Exception("The method or operation is not implemented."); }
        }

        public override void DeleteSelectedElements()
        {
            Ladder.DeleteSelectedElements();
            body.ToBeModified();
            Modified = true;
            Current = null;
            RefreshLadder(this);
            FocusCurrentElement();
        }

        public override IVersion SaveEditorData()
        {
            body.PouBase.PouFarinehType.SavePouToDisk();
            return body.FullVersion;
        }

        public override void DiscardChanges()
        {
            body.PouBase.PouFarinehType.ReloadPou();
        }

        public override void RemoveDebuggingUI()
        {
            foreach (LadderElement le in Ladder.Elements)
                le.RemoveActive_Inacitve();
        }

        #endregion

        public void UpdateCursorInInsertMode(LadderElementType ldElemType)
        {
            switch (ldElemType)
            {
                case LadderElementType.Comment:
                    Cursor = IconManager.GetCursor("LadderEditor.comment.cur");
                    break;

                case LadderElementType.Function:
                    Cursor = IconManager.GetCursor("LadderEditor.function.cur");

                    break;

                case LadderElementType.Return:
                    Cursor = IconManager.GetCursor("LadderEditor.return.cur");

                    break;

                case LadderElementType.Jump:
                    Cursor = IconManager.GetCursor("LadderEditor.jump.cur");

                    break;

                case LadderElementType.Label:
                    Cursor = IconManager.GetCursor("LadderEditor.label.cur");

                    break;

                case LadderElementType.FunctionBlock:
                    Cursor = IconManager.GetCursor("LadderEditor.fb.cur");

                    break;

                case LadderElementType.Branch:
                    Cursor = IconManager.GetCursor("LadderEditor.branch.cur");

                    break;

                case LadderElementType.Coil:
                    Cursor = IconManager.GetCursor("LadderEditor.coil.cur");

                    break;

                case LadderElementType.Contact:

                    Cursor = IconManager.GetCursor("LadderEditor.contact.cur");

                    break;

                case LadderElementType.Rung:
                    Cursor = IconManager.GetCursor("LadderEditor.rung.cur");

                    break;

                case LadderElementType.None:
                    Cursor = Cursors.Default;
                    break;
            }
        }

        public void RedoBase()
        {
            Redo();
        }

        internal LadderElement getBlock(int localId)
        {
            foreach (LadderElement elem in Ladder.AllSubElements)
                if (elem.LocalId == localId)
                    return elem;
            return null;
        }

        public void SetCurrentNode(GraphicalElementLocation iEditorLocation)
        {
            if (iEditorLocation == null)
                return;
        }

        private void ApplyCurrentToUI(int iNewCurrentElemLocalId)
        {
            if (CurrentElemLocalID >= 1)
                getBlock(CurrentElemLocalID).DeActivate();
            LadderElement newCurrent = getBlock(iNewCurrentElemLocalId);
            if (newCurrent != null)
            {
                newCurrent.Activate();
                CurrentElemLocalID = iNewCurrentElemLocalId;
            }
            CurrentElemLocalID = iNewCurrentElemLocalId;
        }

        private void Application_Idle(object sender, EventArgs e)
        {
            try
            {
                if (toSetCurrentElemLocalID != CurrentElemLocalID)
                    ApplyCurrentToUI(toSetCurrentElemLocalID);
                //if (toSetBreakPointLineNo != -1)
                //    DebuggerAddBreakpoint_();
                //if (toResetBreakPointLineNo != -1)
                //    DebuggerRemoveBreakpoint_();
            }
            catch (Exception ee)
            {
                MainManager.WriteError(ee);
            }
        }

        public override void OnVariableChange(object sender, VariableManagerBase.VariableChangeEventArgs e)
        {
            //TODO:
            LadderElement elem = Ladder.getElement(e.FieldName);
            if (elem == null)
                return;
            if (elem is LDFunction)
            {
                var func = (LDFunction) elem;
                func.IsInactive = (bool) e.Newvalue;
            }
            else if (elem is LDFunctionBlock)
            {
                var fb = (LDFunctionBlock) elem;
                fb.IsInactive = (bool) e.Newvalue;
            }
        }

        public override void Init()
        {
            RefreshOff();
            InitializeComponent();
            InitParameters();
            InitColors();

            RefreshOff();
            Zoom(1, 1);
            if (BodyLD.Ladder.Count == 0)
            {
                ClearLadder(this);
                BodyLD.AddRung(BodyLD.Ladder, false);
            }
            FState = GraphicalEditorState.Normal;
            RefreshOn();
            AutoAdjust();

            sampleTextHeight = BeforeZoomTextHeight("SampleText");
            Loaded();
        }

        public void CopySelectionToClipBoard()
        {
            var ids = new List<int>();
            var elemCollec = new LadderElementCollection();
            if (Selection.Count > 0)
            {
                foreach (LadderElement elem in Selection)
                {
                    var copyElem = elem.CreateCopy(ids);
                    if (copyElem != null)
                    {
                        copyElem.ParentLadder = _ladder;
                        copyElem.Editor = this;
                        elemCollec.Add(copyElem);
                        ids.Add(copyElem.LocalId);
                    }
                }
                ClipBoardElements = elemCollec;
            }
        }

        public override void CutSelectionToClipBoard(CompositeSFCLDAction action, bool doRefresh)
        {
            if (ReadOnly || Selection.Count == 0)
                return;

            ClipBoardElements = (LadderElementCollection) Selection;
            foreach (SFCLDElement cur in Selection)
            {
                if ((BodyLD.OnDeleteElement != null))
                {
                    BodyLD.OnDeleteElement(cur);
                }
                BodyLD.ToBeModified();
                if (cur.Father != null)
                    (cur.Father).DeleteAt(cur.Father.IndexOf(cur), action);
            }
            if (doRefresh)
            {
                Modified = true;
                RefreshLadder(this);
            }
        }


        /// <summary>
        /// Selecting the element that position (x,y) belongs to
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public override void SelectXY(int x, int y)
        {
            LadderElement tmpLE = LadderHitTest(x, y);
            if ((tmpLE != null) && !(tmpLE is Ladder))
            {
                tmpLE.Select();
            }
        }

        /// <summary>
        /// Selects a region of laddereditor that its two point are specified 
        /// </summary>
        /// <param name="Zoomedx1"></param>
        /// <param name="Zoomedy1"></param>
        /// <param name="Zoomedx2"></param>
        /// <param name="Zoomedy2"></param>
        public override void SelectRegion(int Zoomedx1, int Zoomedy1, int Zoomedx2, int Zoomedy2)
        {
            Ladder.SelectRegion(Zoomedx1, Zoomedy1, Zoomedx2, Zoomedy2);
        }

        /// <summary>
        /// Deselect all selected elements
        /// </summary>
        public void DeselectAll()
        {
            Ladder.DeSelect();
            SelectedList.Clear();
            Current = null;
        }

        /// <summary>
        /// DeActivate all elements
        /// </summary>
        public override void DeActivateAll()
        {
            Ladder.DeActivate();
        }

        public override void SetState(GraphicalEditorState Value)
        {
            FState = Value;
        }

        internal void SetLadderElementType(LadderElementType Value)
        {
            FInsertElementType = Value;
        }

        public override bool GetBof()
        {
            bool result = Ladder.Bof;
            return result;
        }

        public override bool GetEof()
        {
            bool result = Ladder.Eof;
            return result;
        }


        public void DeselectElement(LadderElement Sender)
        {
            int Index = SelectedList.IndexOf(Sender);
            if ((Index >= 0) && (Index < SelectedList.Count))
            {
                DeleteFromSelectedList(Index);
            }
            if (PropertyGrid != null)
                PropertyGrid.SelectedObjects = SelectedList.ToArray();
        }

        public void SelectElement(LadderElement selectElement)
        {
            Ladder.SelectElement(selectElement);
            if (PropertyGrid != null)
                PropertyGrid.SelectedObjects = SelectedList.ToArray();
        }

        public override void DeleteFromSelectedList(int Index)
        {
            SelectedList.RemoveAt(Index);
            for (int i = 0; i <= SelectedList.Count - 1; i++)
            {
                if (SelectedList[i] == null)
                {
                    SelectedList.RemoveAt(i);
                }
            }
            SelectedList.Capacity = SelectedList.Count;
        }

        internal LadderElement GetSelectedElement(int Index)
        {
            LadderElement result = null;
            if (SelectedList != null)
                result = (LadderElement) SelectedList[Index];
            return result;
        }

        // (*procedure TLadderEditor.GoToFirstRung;begin{}Ladder.GotoFirst;end;procedure TLadderEditor.GoToLastRung;begin{}Ladder.GotoLast;end;{}procedure TLadderEditor.GoToNextRung;begin{}Ladder.GotoNext;end;procedure TLadderEditor.GoToPrevRung;begin{}Ladder.GotoPrev;end;{}procedure TLadderEditor.GoToRung(Index: Integer);begin{}Ladder.GotoIndex(Index);end;*)
        private int GetRungCount()
        {
            int result = Ladder.Count;
            return result;
        }

        internal static LDRung RungOf(LadderElement LE)
        {
            LDRung result;
            LadderElement Res = LE;
            while ((Res != null) && !(Res is LDRung))
            {
                Res = (LadderElement) Res.Father;
            }
            if (Res != null)
            {
                result = ((LDRung) (Res));
            }
            else
            {
                result = null;
            }
            return result;
        }

        public void SelectLeft(bool Focus)
        {
            if (Current == null)
            {
                return;
            }
            if (((Current is Ladder) || (Current is LDRung) || (Current is LDOR)) && (Current.Count != 0))
            {
                while (((Current is Ladder) || (Current is LDRung) || (Current is LDOR)) && (Current.Count != 0))
                {
                    Current = (LadderElement) Current.getElement(Current.Count - 1);
                }
                Current.Select();
                if (Focus)
                {
                    FocusCurrentElement();
                }
                return;
            }
            Current.DeSelect();
            bool EndOfRepeat = false;
            do
            {
                if (Current.Father == null)
                {
                    EndOfRepeat = true;
                }
                else
                {
                    Current.Father.GoToIndex(Current.Father.IndexOf(Current));
                    if (Current.Father.CurrentIndex > 0)
                    {
                        Current.Father.GoToPrev();
                        Current = (LadderElement) Current.Father.Current;
                        EndOfRepeat = true;
                    }
                    else
                    {
                        Current = (LadderElement) Current.Father;
                    }
                }
            } while (!(EndOfRepeat));
            while (((Current is Ladder) || (Current is LDRung) || (Current is LDOR)) && (Current.Count != 0))
            {
                Current = (LadderElement) Current.getElement(Current.Count - 1);
            }
            Current.Select();
            if (Focus)
            {
                FocusCurrentElement();
            }
        }

        public void SelectRight(bool Focus)
        {
            if (Current == null)
            {
                return;
            }
            if ((Current is Ladder) && (Current.Count != 0))
            {
                while (((Current is Ladder) || (Current is LDRung) || (Current is LDOR)) && (Current.Count != 0))
                {
                    Current = (LadderElement) Current.getElement(0);
                }
                Current.Select();
                if (Focus)
                {
                    FocusCurrentElement();
                }
                return;
            }
            Current.DeSelect();
            bool EndOfRepeat = false;
            do
            {
                if (Current.Father == null)
                {
                    EndOfRepeat = true;
                }
                else
                {
                    Current.Father.GoToIndex(Current.Father.IndexOf(Current));
                    if (Current.Father.CurrentIndex < (Current.Father.Count - 1))
                    {
                        Current.Father.GoToNext();
                        Current = (LadderElement) Current.Father.Current;
                        EndOfRepeat = true;
                    }
                    else
                    {
                        Current = (LadderElement) Current.Father;
                    }
                }
            } while (!(EndOfRepeat));
            while (((Current is Ladder) || (Current is LDRung) || (Current is LDOR)) && (Current.Count != 0))
            {
                Current = (LadderElement) Current.getElement(0);
            }
            Current.Select();
            if (Focus)
            {
                FocusCurrentElement();
            }
        }

        //public override void SelectUp()
        //{
        //    LadderElement tmpCurrent;
        //    LDRung tmpRung;
        //    int tmpIndex;
        //    if (Current == null)
        //    {
        //        return;
        //    }
        //    tmpCurrent = Current;
        //    do
        //    {
        //        tmpRung = RungOf(tmpCurrent);
        //        if ((tmpRung == null) || (tmpRung.Father == null))
        //        {
        //            return;
        //        }
        //        tmpIndex = tmpRung.Father.IndexOf(tmpRung);
        //        if (tmpIndex < 0)
        //        {
        //            return;
        //        }
        //        else
        //        {
        //            if (tmpIndex == 0)
        //            {
        //                tmpCurrent = (LadderElement) tmpRung.Father;
        //            }
        //        }
        //    } while (!(tmpIndex > 0));
        //    tmpRung = ((LDRung) (tmpRung.Father.getElement(tmpIndex - 1)));
        //    tmpCurrent =
        //        (LadderElement)
        //        tmpRung.HitTest(Current.Left + Current.Width/2, tmpRung.Top + tmpRung.Height - PowerLineStartPos);
        //    if ((tmpCurrent == null))
        //    {
        //        return;
        //    }
        //    if ((tmpCurrent is LDRung) || (tmpCurrent is LDOR) || (tmpCurrent is Ladder))
        //    {
        //        tmpCurrent = (LadderElement) tmpRung.HitTestX(Current.Left + Current.Width/2);
        //    }
        //    if (tmpCurrent != null)
        //    {
        //        if ((tmpCurrent is LDRung) && (tmpCurrent.Count != 0))
        //        {
        //            tmpCurrent = (LadderElement) tmpCurrent.getElement(0);
        //        }
        //        if ((tmpCurrent is LDOR) && (tmpCurrent.Count != 0))
        //        {
        //            tmpCurrent = (LadderElement) tmpCurrent.getElement(0);
        //        }
        //        Current.DeSelect();
        //        Current = tmpCurrent;
        //        Current.Select();
        //        FocusCurrentElement();
        //    }
        //}
        /*
        public override void SelectDown()
        {
            LadderElement tmpCurrent;
            LDRung tmpRung;
            int tmpIndex;
            if (Current == null)
            {
                return;
            }
            tmpCurrent = Current;
            do
            {
                tmpRung = RungOf(tmpCurrent);
                if ((tmpRung == null) || (tmpRung.Father == null))
                {
                    return;
                }
                tmpIndex = tmpRung.Father.IndexOf(tmpRung);
                if (tmpIndex < 0)
                {
                    return;
                }
                else
                {
                    if (tmpIndex == tmpRung.Father.Count - 1)
                    {
                        tmpCurrent = (LadderElement) tmpRung.Father;
                    }
                }
            } while (!(tmpIndex < tmpRung.Father.Count - 1));
            tmpRung = ((LDRung) (tmpRung.Father.getElement(tmpIndex + 1)));
            tmpCurrent =
                (LadderElement) tmpRung.HitTest(Current.Left + Current.Width/2, tmpRung.Top + PowerLineStartPos);
            if ((tmpCurrent != null) && !(tmpCurrent is Ladder))
            {
                if ((tmpCurrent is LDRung) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (LadderElement) tmpCurrent.getElement(0);
                }
                if ((tmpCurrent is LDOR) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (LadderElement) tmpCurrent.getElement(0);
                }
                Current.DeSelect();
                Current = tmpCurrent;
                Current.Select();
                FocusCurrentElement();
            }
        }
*/

        public new void HorizontalScroll(int NewXOffset)
        {
            ScrollTo(NewXOffset, YOffset);
        }

        public new void VerticalScroll(int NewYOffset)
        {
            ScrollTo(XOffset, NewYOffset);
        }

        public override void JumpToEnd()
        {
            ScrollTo(XOffset, (int) Ladder.ZoomedHeight);
        }

        public override void JumpToRightMargin()
        {
            ScrollTo((int) Ladder.ZoomedWidth, YOffset);
        }

        public void ClearLadder(object sender)
        {
            DeselectAll();
            Ladder.Clear();
            Current = Ladder;
            Modified = true;
            xOffset = 0;
            yOffset = 0;
            RefreshLadder(this);
        }

//        internal static LadderElement DoFindElement(LadderElement Father, string pName)
//        {
//            LadderElement result = null;
//            if ((Father.Variable == pName))
//            {
//                result = Father;
//            }
//            else
//            {
//                int I;
//                for (I = 0; I <= Father.Count - 1; I ++)
//                {
//                    result = DoFindElement((LadderElement) Father.getElement(I), pName);
//                    if ((result != null))
//                    {
//                        break;
//                    }
//                }
//            }
//            return result;
//        }

//        internal object FindElement(string AName)
//        {
//            LadderElement result;
//            result = DoFindElement(Ladder, AName);
//            return result;
//        }

        protected override void OnSizeChanged(EventArgs e)
        {
            UpdateScrollBarsPosition();
            // scrollbars must be adjusted such that positions does not kharaab!
            //			UpdateScrollBars();
            ScrollTo(XOffset, YOffset);
            // adjust scrollbar positions based on new size
            RefreshLadder(this, false); //ke861012
        }

        protected void OnResize()
        {
            EventArgs e = null;
            OnSizeChanged(e);
            base.OnSizeChanged(null);
        }

        public override void AddNonBranchByMouse(int X, int Y)
        {
            LadderElement tmpCurrent = LadderHitTest(X, Y);
            if (tmpCurrent != null)
            {
                LadderElement NewLE;
                switch (InsertElementType)
                {
                    case LadderElementType.Rung:
                        NewLE = BodyLD.CreateRung();
                        break;
                    case LadderElementType.Coil:
                        NewLE = BodyLD.CreateCoil();
                        break;
                    case LadderElementType.Contact:
                        NewLE = BodyLD.CreateContact();
                        break;
                    case LadderElementType.FunctionBlock:
                        NewLE = BodyLD.CreateFunctionBlock();
                        break;
                    case LadderElementType.Function:
                        NewLE = BodyLD.CreateFunction();
                        break;
                    case LadderElementType.Jump:
                        NewLE = BodyLD.CreateJump();
                        break;
                    case LadderElementType.Return:
                        NewLE = BodyLD.CreateReturn();
                        break;
                    case LadderElementType.Label:
                        NewLE = BodyLD.CreateLabel();
                        break;
                    case LadderElementType.Comment:
                        NewLE = BodyLD.CreateComment();
                        break;
                    default:
                        return;
                }

                AddNonBranch(new Point(X, Y), tmpCurrent, NewLE, true);
            }
        }

        public override void AddNonBranch(Point position, SFCLDElement destElement, SFCLDElement newElement,
                                          CompositeSFCLDAction composite)
        {
            bool added = destElement.AddChild(newElement, position, composite);
            if (added)
            {
                DeselectAll();
                newElement.Select();
                Modified = true;
                RefreshLadder(this);
            }
            AddActionForSubElems(newElement, composite);
        }

        public override void AddBranch(SFCLDElement andOr, SFCLDElement branch, Point position, SFCLDElement destElement)
        {
            bool added = destElement.AddBranchChild(andOr, branch, -1, position);
            if (added)
            {
                DeselectAll();
                andOr.Select();
                branch.Select();
                Modified = true;
                RefreshLadder(this);
            }
        }

        public override void AddBranchByMouse(int X, int Y)
        {
            LadderElement tmpCurrent = LadderHitTest(X, Y);
            if (tmpCurrent == null)
                return;

            LadderElement newBranch = BodyLD.CreateORRung();
            LadderElement newElem = BodyLD.CreateOR();

            if (newElem != null && newBranch != null)
                AddBranch(newElem, newBranch, new Point(X, Y), tmpCurrent);
        }

        public override void RefreshParent()
        {
            RefreshLadder(null);
        }

        internal void SetOnBindIOVariable(TBindIOVariableEvent Value)
        {
            FOnBindIOVariable = Value;
        }

        public void BindIOVariableEvent(Object Sender, string aFormal, string VType, VariableClass VClass,
                                        ref string panActual, ref bool panIsConstant, LDPin relatedPin)
        {
           
        }

        protected override void OnMouseDown(MouseEventArgs me)
        {
            try
            {
                //MainManager.Instance.PceEventLogger.WriteInfo(this, "Editing Ladder \"" + VariableManager.POUName + "\"");
                MouseDownPos = new Point(me.X, me.Y);
                base.OnMouseDown(me);
                bool CurrentRefresh;
                int X = me.X;
                int Y = me.Y;
                // -----------
                switch (State)
                {
                    case GraphicalEditorState.Normal:
                        {
                            if (ModifierKeys == Keys.Control)
                            {
                                LadderElement target = LadderHitTest(X, Y);
                                if (target != null)
                                {
                                    if (target.Selected)
                                    {
                                        target.DeSelect();
                                        Selection.Remove(target);
                                    }
                                    else
                                        target.Select();
                                    RefreshLadder(null);
                                }
                            }
                            else if (me.Button == MouseButtons.Left)
                            {
                                //           if (me.Button ==  MouseButtons.)
                                DeselectAll();
                                SelectXY(X, Y);
                                FocusCurrentElement();
                                savedX = X;
                                savedY = Y;
                                if (Current != null)
                                {
                                    if (Current.Father != null)
                                        if (!Current.Father.CanDelete(Current))
                                            break;
                                    ParentControl.CursorOffsetX = (int) (X + (XOffset - Current.Left)*MulScale/DivScale);
                                    ParentControl.CursorOffsetY = (int) (Y + (YOffset - Current.Top)*MulScale/DivScale);
                                }
                                if (!ReadOnly)
                                    State = GraphicalEditorState.Moving;
                                Cursor = Cursors.Hand; // crDrag
                            }
                            break;
                        }

                        // -----------
                    case GraphicalEditorState.SelectRegion:
                        {
                            State = GraphicalEditorState.SelectingRegion;
                            selectStartX = (int) ((X)*DivScale/MulScale) + XOffset;
                            selectStartY = (int) ((Y)*DivScale/MulScale) + YOffset;
                            savedX = X; //(int)((X + XOffset)* DivScale / MulScale);
                            savedY = Y; //(int)((Y + YOffset)* DivScale / MulScale);
                            selectEndX = (int) ((X)*DivScale/MulScale) + XOffset;
                            selectEndY = (int) ((Y)*DivScale/MulScale) + YOffset;
                            break;
                        }
                    case GraphicalEditorState.Scroll:
                        {
                            State = GraphicalEditorState.Scrolling;
                            savedX = X;
                            savedY = Y;
                            //TODO: DragCursor = this.Cursor;
                            Refresh();
                            break;
                        }
                        // -----------
                    case GraphicalEditorState.Scrolling:
                        {
                            break;
                        }
                        // -----------
                    case GraphicalEditorState.Insert:
                        {
                            CurrentRefresh = CanRefresh;
                            RefreshOff();
                            if (me.Button == MouseButtons.Left)
                            {
                                if (InsertElementType == LadderElementType.Branch)
                                {
                                    AddBranchByMouse(X, Y);
                                }
                                else
                                {
                                    AddNonBranchByMouse(X, Y);
                                }
                                FocusCurrentElement();
                                //NormalMode();
                                //MainManager.MainPage.selectPointerItemInAllTabs();
                            }
                            else
                            {
                                DeselectAll();
                                SelectXY(X, Y);
                                FocusCurrentElement();
                            }
                            CanRefresh = CurrentRefresh;
                            break;
                        }
                        // -----------
                    case GraphicalEditorState.Moving:
                        {
                            Cursor = Cursors.Hand; //drag;
                            RefreshLadder(this, false); //ke861012
                            break;
                        }
                        // -----------
                    case GraphicalEditorState.Pasting:
                        {
                            if (me.Button == MouseButtons.Left)
                            {
                                PasteClipBoardElement(X, Y);
                            }
                            break;
                        }
                } //case end
                if (me.Button == MouseButtons.Right)
                {
                    if (State == GraphicalEditorState.Insert)
                    {
                        SetNormalMode();
                        MainManager.Instance.selectPointerItemInAllTabs();
                        return;
                    }
                    if (ModifierKeys != Keys.Control)
                        DeselectAll();
                    SelectXY(X, Y);
                    FocusCurrentElement();
                    BlockHitTestResult FBHitTestResult;
                    string anActual;
                    bool anIsConstant;
                    cmnu_properties.Visible = !(CurrentElement == null || CurrentElement is Ladder ||
                                                CurrentElement is LDRung);

                    if (CurrentElement is LDFunctionBlock)
                    {
                        var ldFunctionBlock = CurrentElement as LDFunctionBlock;
                        if (ldFunctionBlock != null)
                        {
                            FBHitTestResult = ldFunctionBlock.BlockHitTest(
                                (int) (X*DivScale/MulScale + XOffset),
                                (int) (Y*DivScale/MulScale + YOffset));
                            switch (FBHitTestResult.HTType)
                            {
                                case BlockHitTestType.Body:
                                    {
                                        if (BodyLD.OnRightClick != null)
                                            BodyLD.OnRightClick(this);
                                        break;
                                    }
                                case BlockHitTestType.Input:
                                    {
                                        if (FOnBindIOVariable != null)
                                        {
                                            PouBase fb = ldFunctionBlock.PouBase;
                                            if (fb != null)
                                            {
                                                if (FBHitTestResult.HTPos < 0)
                                                    return;
                                                anActual =
                                                    ldFunctionBlock.Inputs[FBHitTestResult.HTPos].ConnectedTo;
                                                anIsConstant =
                                                    ldFunctionBlock.Inputs[FBHitTestResult.HTPos].IsConstant;
                                                VariableClass VClass = Constants.vcReadable;
                                                var index = FBHitTestResult.HTPos + 1;
                                                selectedPinIsInput = true;
                                                FOnBindIOVariable(this, ldFunctionBlock.Inputs[index].Name,
                                                                  fb.getInputPinType(FBHitTestResult.HTPos), VClass,
                                                                  ref anActual, ref anIsConstant,
                                                                  ldFunctionBlock.Inputs[index]);
                                                CurrentRefresh = CanRefresh;
                                                RefreshOff();
                                                Modified = true;
                                                ldFunctionBlock.Inputs[index].ConnectedTo =
                                                    anActual;
                                                ldFunctionBlock.Inputs[index].IsConstant =
                                                    anIsConstant;
                                                Modified = true;
                                                CanRefresh = CurrentRefresh;
                                            }
                                        }
                                        break;
                                    }
                                case BlockHitTestType.Output:
                                    {
                                        if (FOnBindIOVariable != null)
                                        {
                                            PouBase fb = ldFunctionBlock.PouBase;
                                            if (fb != null)
                                            {
                                                if (FBHitTestResult.HTPos < 0)
                                                    return;
                                                anActual =
                                                    ((LDFunctionBlock) CurrentElement).Outputs[FBHitTestResult.HTPos].
                                                        ConnectedTo;
                                                anIsConstant = false;
                                                int index = (FBHitTestResult.HTPos + 1 <
                                                             ((LDFunctionBlock) CurrentElement).Outputs.Count)
                                                                ? FBHitTestResult.HTPos + 1
                                                                : FBHitTestResult.HTPos;
                                                selectedPinIsInput = false;
                                                FOnBindIOVariable(this,
                                                                  ((LDFunctionBlock) CurrentElement).Outputs[
                                                                      index].Name,
                                                                  fb.getOutputPinType(index),
                                                                  Constants.vcWritable,
                                                                  ref anActual, ref anIsConstant,
                                                                  ((LDFunctionBlock) CurrentElement).Outputs[index]);
                                                CurrentRefresh = CanRefresh;
                                                RefreshOff();
                                                Modified = true;
                                                ((LDFunctionBlock) CurrentElement).Outputs[index].
                                                    ConnectedTo =
                                                    anActual;
                                                Modified = true;
                                                CanRefresh = CurrentRefresh;
                                            }
                                        }
                                        break;
                                    }
                            } //Switch Case end
                        }
                    } //if "CurrentElement is TFunctionBlock" End
                    else if (CurrentElement is LDFunction)
                    {
                        var ldFunc = (LDFunction) CurrentElement;
                        FBHitTestResult = ((LDFunction) CurrentElement).BlockHitTest(
                            (int) (X*DivScale/MulScale + XOffset),
                            (int) (Y*DivScale/MulScale + YOffset));
                        switch (FBHitTestResult.HTType)
                        {
                            case BlockHitTestType.Body:
                                {
                                    if (BodyLD.OnRightClick != null)
                                        BodyLD.OnRightClick(this);
                                    break;
                                }
                            case BlockHitTestType.Input:
                                {
                                    if (FOnBindIOVariable != null)
                                    {
                                        //Index = FunctionDepository.getFunctionIndexByName();
                                        //if (Index >=0 )
                                        {
                                            anActual = ldFunc.Inputs[FBHitTestResult.HTPos].ConnectedTo;
                                            anIsConstant =
                                                ldFunc.Inputs[FBHitTestResult.HTPos].IsConstant;
                                            string aType;
                                            selectedPinIsInput = true;
                                            if (ldFunc.PouBase.VariableInput)
                                                aType =
                                                    ldFunc.PouBase.VariableManager.NonEIInputPins[0].
                                                        TypeName;
                                            else
                                                aType =
                                                    ldFunc.PouBase.getInputPinType
                                                        (FBHitTestResult.HTPos);
                                            FOnBindIOVariable(this,
                                                              ldFunc.Inputs[FBHitTestResult.HTPos].
                                                                  Name,
                                                              aType, Constants.vcReadable,
                                                              ref anActual, ref anIsConstant,
                                                              ldFunc.Inputs[FBHitTestResult.HTPos]);
                                            CurrentRefresh = CanRefresh;
                                            RefreshOff();
                                            Modified = true;
                                            ldFunc.Inputs[FBHitTestResult.HTPos].ConnectedTo = anActual;
                                            ldFunc.Inputs[FBHitTestResult.HTPos].IsConstant =
                                                anIsConstant;
                                            Modified = true;
                                            CanRefresh = CurrentRefresh;
                                        }
                                    }
                                    break;
                                }
                            case BlockHitTestType.Output:
                                {
                                    if (FOnBindIOVariable != null)
                                    {
//								Index = FunctionDepository.getFunctionIndexByName(CurrentElement.Name);
//								if (Index >=0)
                                        {
                                            selectedPinIsInput = false;
                                            anActual = ldFunc.OutputActual;
                                            anIsConstant = false;
                                            if (ldFunc.PouType == "UNKNOWN")
                                                return;
                                            FOnBindIOVariable(this, ldFunc.PouType,
                                                              ldFunc.PouBase.OutputType, Constants.vcWritable,
                                                              ref anActual, ref anIsConstant, ldFunc.Output);
                                            CurrentRefresh = CanRefresh;
                                            RefreshOff();
                                            Modified = true;
                                            ldFunc.OutputActual = anActual;
                                            Modified = true;
                                            CanRefresh = CurrentRefresh;
                                        }
                                    }
                                    break;
                                }
                        } //Switch End
                    }
                    else if (BodyLD.FOnRightClick != null)
                        BodyLD.FOnRightClick(this);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!holdingKeys.Contains(e.KeyCode))
                holdingKeys.Add(e.KeyCode, true);

            //    e.Control 
            if (e.KeyCode.Equals(Keys.Delete))
            {
                if (ReadOnly || Selection.Count <= 0)
                    return;

                if (
                    MessageBox.Show("Are you sure you want to delete selected element(s)?", "Delete Confirmation",
                                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                Ladder.DeleteSelectedElements();
                RefreshLadder(true);
            }
            else if (e.KeyCode.Equals(Keys.X) && e.Control)
            {
                CutCurrentElementToClipBoard();
                RefreshLadder(true);
            }
            else if ((e.KeyCode.Equals(Keys.C) && e.Control) ||
                     (e.KeyCode.Equals(Keys.Insert) && e.Control))
                CopySelectionToClipBoard();
            else if ((e.KeyCode.Equals(Keys.V) && e.Control) ||
                     (e.KeyCode.Equals(Keys.Insert) && e.Shift))
            {
                PasteClipBoardElement(Cursor.Position.X, Cursor.Position.Y);
                RefreshLadder(true);
            }
            /*if (e.Control)
                pressedKeys = pressedKeys | Keys.Control;
            if (e.Shift)
                pressedKeys = pressedKeys | Keys.Shift;*/
            //RefreshLadder(true); // if not commented the cursor flickers everytime key pressed
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            holdingKeys.Remove(e.KeyCode);
            /*if (!e.Control)
                pressedKeys = pressedKeys | Keys.Control;
            if (e.Shift)
                pressedKeys = pressedKeys | Keys.Shift;*/
        }

        protected override void OnMouseMove(MouseEventArgs me)
        {
            base.OnMouseMove(me);
//			bool CurrentRefresh = false;
            int X = me.X;
            int Y = me.Y;

            switch (State)
            {
                case GraphicalEditorState.Moving:
                    {
                        CheckForScroll(X, Y);
                        Cursor = Cursors.Hand;
                        savedX = X;
                        savedY = Y;
                        if (SelectedCount > 0) //ke860806
                            RefreshLadder(this, false); //ke861012
                        break;
                    }
                case GraphicalEditorState.Scrolling:
                    {
                        ScrollTo(XOffset - (X - savedX), YOffset - (Y - savedY));
                        savedX = X;
                        savedY = Y;
                        break;
                    }
                case GraphicalEditorState.SelectingRegion:
                    {
                        CheckForScroll(X, me.Y);
                        savedX = selectEndX;
                        savedY = selectEndY;
                        selectEndX = (int) ((X)*DivScale/MulScale) + XOffset;
                        selectEndY = (int) ((Y)*DivScale/MulScale) + YOffset;
                        RefreshLadder(this, false); //ke861012
                        break;
                    }
                case GraphicalEditorState.Insert:
                    {
                        SFCLDElement dest = LadderHitTest(X, Y);
                        if (dest != null)
                        {
                            dest = dest.FindAcceptor(InsertElementType);
                            if (dest != null)
                            {
                                Ladder.DeselectAll();
                                dest.SelectAcceptorPart(InsertElementType, X, Y);
                                RefreshLadder(null);
                            }
                            else
                                ClearSelection();
                        }
                        else
                            ClearSelection();
                        break;
                    }
                default:
                    {
                        LadderElement LE = LadderHitTest(X, Y);
                        if (LE != null)
                        {
                            if (OldHitElement == LE)
                                return;

                            OldHitElement = LE;

                            if (LE is LDFunction_FunctionBlockBase)
                            {
                                var ldfb = LE as LDFunction_FunctionBlockBase;
                                Hint = ldfb.PinHint((int)(X * DivScale / MulScale + XOffset), (int)(Y * DivScale / MulScale + YOffset));
//                                BlockHitTestResult FBHitTestResult = ldfb.BlockHitTest(
//                                    (int) (X*DivScale/MulScale + XOffset),
//                                    (int) (Y*DivScale/MulScale + YOffset));
//                                switch (FBHitTestResult.HTType)
//                                {
//                                    case BlockHitTestType.Body:
//                                        Hint = LE.Hint;
//                                        break;
//                                    case BlockHitTestType.Input:
//                                        Hint = ldfb.Inputs[FBHitTestResult.HTPos].getHint();
//                                        break;
//                                    case BlockHitTestType.Output:
//                                        Hint = ldfb.Outputs[FBHitTestResult.HTPos].getHint();
//                                        break;
//                                }
                            }

                            else
                                Hint = LE.Hint;

                            string MessageToolTip = Hint;
                            if (toolTip1 != null && toolTip1.Active)
                                toolTip1.Active = false; //turn it off 
                            if (toolTip1 != null)
                            {
                                toolTip1.SetToolTip(this, MessageToolTip);
                                toolTip1.Active = true; //make it active so it can show 
                            }
                        }
                        else
                        {
                            OldHitElement = null;
                            toolTip1.Active = false;
                        }
                        break;
                    }
            } //switch case
        }

        public void ClearSelection()
        {
            if (Selection.Count > 0)
            {
                Selection.Clear();
                Ladder.DeselectAll();
                RefreshLadder(null);
            }
        }

        protected override void OnMouseUp(MouseEventArgs me)
        {
            base.OnMouseUp(me);
//			int X = me.X;
//			int Y = me.Y;
            switch (State)
            {
                case GraphicalEditorState.Moving:
                    {
                        State = GraphicalEditorState.Normal;
                        if (Math.Abs(Math.Pow(me.X - MouseDownPos.X, 2) + Math.Pow(me.Y - MouseDownPos.Y, 2)) > 5)
                            MoveElement(CurrentElement, me.X, me.Y);
                        Cursor = Cursors.Default;
                        RefreshLadder(this, false); //ke861012
                        break;
                    }
                case GraphicalEditorState.Scrolling:
                    {
                        State = GraphicalEditorState.Scroll;
                        break;
                    }
                case GraphicalEditorState.SelectingRegion:
                    {
                        State = GraphicalEditorState.SelectRegion;
                        DeselectAll();
                        SelectRegion(Math.Min(selectStartX, selectEndX),
                                     Math.Min(selectStartY, selectEndY),
                                     Math.Max(selectStartX, selectEndX),
                                     Math.Max(selectStartY, selectEndY));
                        if (CanRefresh)
                        {
                            // Select components
                            Refresh();
                        }
                        break;
                    }
            }
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            OnMouseDown((MouseEventArgs) e);
            if (CurrentElement != null && CurrentElement is LDFunction_FunctionBlockBase)
            {
                string BlockTypeName;
                LDFunction_FunctionBlockBase block = (LDFunction_FunctionBlockBase) CurrentElement;
                if (CurrentElement is LDFunction)
                    BlockTypeName = ((LDFunction) CurrentElement).PouType;
                else
                    BlockTypeName = ((LDFunctionBlock) CurrentElement).PouType;

                PouBase pou = BlockDepository[BlockTypeName];
                if (pou.Body != null)
                {
                    Page page = pou.Body.GetPage();
                    DesktopManager.Instance.OpenEditor(page, "", blockInstance);
                    if (block is LDFunctionBlock)
                    {
                        var ldFB = block as LDFunctionBlock;
                        page.Editor.BlockInstance = ldFB.RelatedFBInstance;
                    }
                }
            }
        }

        public void InsertElementMode(LadderElementType let, string ElemName)
        {
            UpdateCursorInInsertMode(let);
            State = GraphicalEditorState.Insert;
            InsertElementType = let;
        }

        public override void NormalMode()
        {
            /*Parent.*/
            Cursor = Cursors.Default;

            State = GraphicalEditorState.Normal;
//            System.Reflection.Assembly oAssembly = System.Reflection.Assembly.LoadFrom(Application.ExecutablePath);
            //          System.IO.Stream oStream = oAssembly.GetManifestResourceStream("DXS.PCE.Configuration.Picture.CURSOR.Toolbar.SmoothArrow.cur");
            Parent.Cursor = Cursors.Arrow; // new Cursor(oStream);
        }

        public override void FocusCurrentElement()
        {
            FocusElement(Current);
        }

        public void FocusElement(LadderElement elem)
        {
            var viw =
                new RectangleF((int) (xOffset*MulScale/DivScale), (int) (yOffset*MulScale/DivScale), ClientSize.Width,
                               ClientSize.Height);
            if (elem != null)
            {
                var itm =
                    new RectangleF(elem.ZoomedLeft, elem.ZoomedTop, elem.ZoomedWidth, elem.ZoomedHeight);
                if (itm.Right > viw.Right)
                {
                    viw.X = itm.Right - ClientSize.Width;
                }
                if (itm.Left < viw.Left)
                {
                    viw.X = itm.Left - SmallSpace;
                }
                if (itm.Bottom > viw.Bottom)
                {
                    viw.Y = itm.Bottom - ClientSize.Height;
                }
                if (itm.Top < viw.Top)
                {
                    viw.Y = itm.Top - SmallSpace;
                }
            }
            ScrollTo((int) (viw.Left*DivScale/MulScale), (int) (viw.Top*DivScale/MulScale));
        }

        internal void SetContactType(ContactType AType)
        {
            if (Current != null)
            {
                if (Current is LDContact)
                {
                    BodyLD.ToBeModified();
                    ((LDContact) (Current)).ContactType = AType;
                    Modified = true;
                    RefreshLadder(this, false); //ke861012
                }
            }
        }

        internal void SetContactVariable(string AVar)
        {
            if (Current != null)
            {
                if (Current is LDContact)
                {
                    BodyLD.ToBeModified();
                    ((LDContact) Current).BindVariable = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetCoilType(CoilType AType, string AVar)
        {
            if (Current != null)
            {
                if (Current is LDCoil)
                {
                    BodyLD.ToBeModified();
                    ((LDCoil) (Current)).CoilType = AType;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetCoilVariable(string AVar)
        {
            if (Current != null)
            {
                if (Current is LDCoil)
                {
                    BodyLD.ToBeModified();
                    ((LDCoil) Current).BindVariable = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetJumpTarget(string ATarget)
        {
            if (Current != null)
            {
                if (Current is LDJump)
                {
                    BodyLD.ToBeModified();
                    ((LDJump) Current).Destination = ATarget;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetLabelText(string AText)
        {
            if (Current != null)
            {
                if (Current is LDLabel)
                {
                    BodyLD.ToBeModified();
                    ((LDLabel) Current).Label = AText;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetCommentText(string AText)
        {
            if (Current != null)
            {
                if (Current is LDComment)
                {
                    BodyLD.ToBeModified();
                    Current.Comment = AText;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetFBVariable(string AVar)
        {
            if (Current != null)
            {
                if (Current is LDFunctionBlock)
                {
                    BodyLD.ToBeModified();
                    ((LDFunctionBlock) Current).InstanceName = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        internal void SetFunctionVariable(string AVar)
        {
            if (Current != null)
            {
                if (Current is LDFunction)
                {
                    BodyLD.ToBeModified();
                    ((LDFunction) Current).InstanceName = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        public void BindFBInput(int AnIndex, string AVar)
        {
            if (Current != null)
            {
                if (Current is LDFunctionBlock)
                {
                    BodyLD.ToBeModified();
                    ((LDFunctionBlock) (Current)).Inputs[AnIndex].ConnectedTo = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        public void BindFBOutput(int AnIndex, string AVar)
        {
            if (Current != null)
            {
                if (Current is LDFunctionBlock)
                {
                    BodyLD.ToBeModified();
                    ((LDFunctionBlock) (Current)).Outputs[AnIndex].ConnectedTo = AVar;
                    Modified = true;
                    RefreshLadder(this);
                }
            }
        }

        public LadderElementType GetCurrentElementType()
        {
            LadderElementType result;
            if (Current == null)
            {
                result = LadderElementType.None;
            }
            else
            {
                if (Current is Ladder)
                {
                    result = LadderElementType.Ladder;
                }
                else
                {
                    if ((Current is LDORRung) || (Current is LDOR))
                    {
                        result = LadderElementType.Branch;
                    }
                    else
                    {
                        if ((Current is LDRung))
                        {
                            result = LadderElementType.Rung;
                        }
                        else
                        {
                            if ((Current is LDContact))
                            {
                                result = LadderElementType.Contact;
                            }
                            else
                            {
                                if ((Current is LDCoil))
                                {
                                    result = LadderElementType.Coil;
                                }
                                else
                                {
                                    if ((Current is LDReturn))
                                    {
                                        result = LadderElementType.Return;
                                    }
                                    else
                                    {
                                        if ((Current is LDJump))
                                        {
                                            result = LadderElementType.Jump;
                                        }
                                        else
                                        {
                                            if ((Current is LDLabel))
                                            {
                                                result = LadderElementType.Label;
                                            }
                                            else
                                            {
                                                if ((Current is LDComment))
                                                {
                                                    result = LadderElementType.Comment;
                                                }
                                                else
                                                {
                                                    if ((Current is LDRung))
                                                    {
                                                        result = LadderElementType.Rung;
                                                    }
                                                    else
                                                    {
                                                        if ((Current is LDFunctionBlock))
                                                        {
                                                            result = LadderElementType.FunctionBlock;
                                                        }
                                                        else
                                                        {
                                                            if ((Current is LDFunction))
                                                            {
                                                                result = LadderElementType.Function;
                                                            }
                                                            else
                                                            {
                                                                result = LadderElementType.None;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return result;
        }

        //-----------------------------------
        public void FindLabelCombo(LadderElement Father, ComboBox aComboBox)
        {
            int I;
            if (Father is LDLabel)
            {
                aComboBox.Items.Add(((LDLabel) Father).Label);
            }
            for (I = 0; I <= Father.Count - 1; I ++)
            {
                FindLabelCombo((LadderElement) Father.getElement(I), aComboBox);
            }
        }

        public void FillLabelComboBox(ComboBox aComboBox)
        {
            FindLabelCombo(Ladder, aComboBox);
        }

        public void DoAddFBParams(LadderElement Node, ParamClass aParamClass, ComboBox.ObjectCollection aComboItems)
        {
            int I;
            if ((Node is LDFunctionBlock))
            {
                if ((aParamClass == ParamClass.Input))
                {
                    for (I = 0; I <= ((LDFunctionBlock) (Node)).InputCount - 1; I ++)
                    {
                        aComboItems.Add(((LDFunctionBlock) (Node)).InstanceName + '.' +
                                        ((LDFunctionBlock) (Node)).Inputs[I].Name);
                    }
                }
                else
                {
                    if ((aParamClass == ParamClass.Output))
                    {
                        for (I = 0; I <= ((LDFunctionBlock) (Node)).OutputCount - 1; I ++)
                        {
                            aComboItems.Add(((LDFunctionBlock) (Node)).InstanceName + '.' +
                                            ((LDFunctionBlock) (Node)).Outputs[I].Name);
                        }
                    }
                }
            }
            for (I = 0; I <= Node.Count - 1; I ++)
            {
                DoAddFBParams((LadderElement) Node.getElement(I), aParamClass, aComboItems);
            }
        }

        public void AddFBParamsToCombo(ComboBox.ObjectCollection aComboItems, ParamClass AParamClass, string AType)
        {
            DoAddFBParams(Ladder, AParamClass, aComboItems);
        }

        public void MoveBackward()
        {
            int Idx;
            LadderElement le;
            if ((Current == null))
            {
                return;
            }
            if ((Current.Father == null))
            {
                return;
            }
            Idx = Current.Father.IndexOf(Current);
            if ((Idx == 0))
            {
                return;
            }
            if ( /*ke (Current is TLDCoil) ||*/ (Current is LDJump) || (Current is LDReturn) || (Current is LDLabel))
            {
                return;
            }
            if ((Current.Father.getElement(Idx - 1) is LDCoil) || (Current.Father.getElement(Idx - 1) is LDJump) ||
                (Current.Father.getElement(Idx - 1) is LDReturn) || (Current.Father.getElement(Idx - 1) is LDLabel))
            {
                return;
            }
            BodyLD.ToBeModified();
            le = Current;
            Current.Father.setElement(Idx, Current.Father.getElement(Idx - 1));
            Current.Father.setElement(Idx - 1, le);
            if (CanRefresh)
            {
                Ladder.ComputeSize();
                FocusCurrentElement();
            }
            Modified = true;
        }

        public void Find(string TextToFind, bool caseSensitive, bool wholeWord, SearchDirection searchDirection,
                         SearchOrigin searchOrigin, SearchElement searchElements)
        {
            LadderElement OldCurrent;
            LadderElement FirstOccurence;
            if ((Current == null) || (searchOrigin == SearchOrigin.EntireScope))
            {
                DeselectAll();
                Current = Ladder;
            }
            if ((Current == Ladder))
            {
                SelectRight(false);
            }
            FirstOccurence = Current;
            OldCurrent = Current;
            while ((Current != null))
            {
                if (Current is LDContact && (searchElements & SearchElement.Contact) != 0 ||
                    Current is LDCoil && (searchElements & SearchElement.Coil) != 0 ||
                    Current is LDLabel && (searchElements & SearchElement.Label) != 0 ||
                    Current is LDJump && (searchElements & SearchElement.Jump) != 0 ||
                    Current is LDFunction && ((searchElements & SearchElement.Function) != 0 ||
                                              (searchElements & SearchElement.FunctionInput) != 0 ||
                                              (searchElements & SearchElement.FunctionOutput) != 0) ||
                    Current is LDFunctionBlock && ((searchElements & SearchElement.FunctionBlock) != 0 ||
                                                   (searchElements & SearchElement.FunctionBlockInput) != 0 ||
                                                   (searchElements & SearchElement.FunctionBlockOutput) != 0))
                {
                    if ((Current.Name.IndexOf(TextToFind) != 0) && (FirstOccurence != Current))
                    {
                        RefreshOff();
                        DeselectAll();
                        OldCurrent.Selected = true;
                        RefreshOn();
                        FocusCurrentElement();
                        return;
                    }
                }
                if (searchDirection == SearchDirection.Forward)
                {
                    SelectRight(false);
                }
                else
                {
                    SelectLeft(false);
                }
                if ((Current == FirstOccurence) || (OldCurrent == Current))
                {
                    MessageBox.Show("Search string \'" + TextToFind + "\' not found.", "info", MessageBoxButtons.OK);
                    return;
                }
                OldCurrent = Current;
            }
        }

        public void Replace(string TextToFind, string ReplaceWith, bool caseSensitive, bool wholeWord,
                            SearchOrigin searchOrigin, SearchElement searchElements)
        {
        }

        // TScrollThread

        /*scrollThread.scroll
		 * 			if( FScrollDirection == TScrollDirection.North)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset, FLadderEditor.YOffset - 10);
					}
					else if(FScrollDirection == TScrollDirection.South)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset, FLadderEditor.YOffset + 10);
					}
					else if(FScrollDirection == TScrollDirection.West)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset - 10, FLadderEditor.YOffset);
					}
					else if(FScrollDirection == TScrollDirection.East)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset + 10, FLadderEditor.YOffset);
					}
					else if(FScrollDirection == TScrollDirection.NorthWest)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset - 5, FLadderEditor.YOffset - 5);
					}
					else if(FScrollDirection == TScrollDirection.NorthEast)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset + 5, FLadderEditor.YOffset - 5);
					}
					else if(FScrollDirection == TScrollDirection.SouthWest)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset - 5, FLadderEditor.YOffset + 5);
					}
					else if(FScrollDirection == TScrollDirection.SouthEast)
					{
						FLadderEditor.Scroll(FLadderEditor.XOffset + 5, FLadderEditor.YOffset + 5);
					}
		*/

        public override SFCLDElement HitTest(int x, int y)
        {
            x = (int) (x*DivScale/MulScale + XOffset);
            y = (int) (y*DivScale/MulScale + YOffset);
            return Ladder.HitTest(x, y);
        }

        internal LadderElement LadderHitTest(int x, int y)
        {
            return (LadderElement) HitTest(x, y);
        }

        public void SaveFunctionInput(XmlDocument doc, XmlElement Father, LDPin pin)
        {
            XmlElement Node;

            Node = doc.CreateElement("Input");
            Node = XmlHandler.AddAttribute(doc, Node, "Name", pin.Name);
            Node = XmlHandler.AddAttribute(doc, Node, "Bind", pin.ConnectedTo);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", pin.TypeName);
            if (pin.IsConstant)
            {
                Node = XmlHandler.AddAttribute(doc, Node, "IsConstant", "True");
            }
            else
            {
                Node = XmlHandler.AddAttribute(doc, Node, "IsConstant", "False");
            }

            Father.AppendChild(Node);
        }

        protected override void cmnuCopy_Click(object sender, EventArgs e)
        {
            lastClipboardActionIsCopy = true;
            CopySelectionToClipBoard();
        }

        public override void cmnuDelete_Click(object sender, EventArgs e)
        {
            Ladder.DeleteSelectedElements();
        }

        public void cmnuProp_Click(object sender, EventArgs e)
        {
            MainManager.Instance.ShowProperties();
        }

        protected override void contextMenu1_Popup(object sender, EventArgs e)
        {
            cmnuCopy.Visible = SelectedCount > 0;
            cmnuCut.Visible = SelectedCount > 0;
            cmnuDelete.Visible = SelectedCount > 0;
            cmnuPaste.Visible = ClipBoardElements != null;
        }

        private CollectionBase getElements()
        {
            LadderElementCollection collec = new LadderElementCollection();
            Ladder.getElements();
            return collec;
        }

        public override void CreateElement(object sender)
        {
            ((LadderElement) sender).Editor = this;
        }


        public void DrawEllipse(int x1, int y1, int x2, int y2, Color c)
        {
            DrawEllipse(x1, y1, x2, y2, Color.Black);
        }

        #region UndoRedo

        public override Color HighlightErrorPenColor
        {
            get { return highlighterrorPen.Color; }
            set
            {
                highlighterrorPen = new Pen(value, 1);
                Refresh();
            }
        }

        public override IUndoRedoStack BlockInstanceUndoManager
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
                    ((VariableManager)BlockInstance.VariableManager).Pou.Body.UndoManager = (VersionedUndoManager)value;
            }
        }

        public override IUndoRedoStack UndoManager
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

        public override void Undo()
        {
            if (UndoManager != null)
            {
                RefreshOff();
                Enabled = false;
                UndoManager.Undo();
                Enabled = true;
                RefreshOn();
                RefreshLadder(this);
            }
        }

        public override void Redo()
        {
            if (UndoManager != null)
            {
                RefreshOff();
                Enabled = false;
                UndoManager.Redo();
                Enabled = true;
                RefreshOn();
                RefreshLadder(this);
            }
        }

        public override void ResetVersion(IVersion version)
        {
            if (version is FullVersion)
                body.FullVersion = (FullVersion) version;
        }

        public override IVersion GetInitialVersion()
        {
            return body.FullVersion;
        }

        public override void SetInsertElementMode(string elementName)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Graphical Methods

        public override void AutoAdjust()
        {
            SetDrawMode(TDrawMode.Normal);
            SmallSpace = BeforeZoomTextWidth("a") + 5;
//            Ladder.SpaceBetweenRungs = SmallSpace;
            Ladder.CoilCircleDiameter = BeforeZoomTextWidth("-RM-");
            Ladder.ContactRectangleWidth = BeforeZoomTextWidth("-N-")/2;
            Ladder.ContactRectangleClientHeight = 3*BeforeZoomTextHeight("-N-")/2;
            LeftMargin = BeforeZoomTextWidth("-999-");
            PowerLineStartPos =
                BeforeZoomTextHeight("A") + SmallSpace +
                Math.Max(CoilCircleDiameter, Ladder.ContactRectangleClientHeight)/2;
            LeftMargin = 50;
            TopMargin = 30;
        }

        public void RefreshLadder(object sender, bool pComputeSize)
        {
            if (CanRefresh)
            {
                if (pComputeSize)
                    Ladder.ComputeSize();
                UpdateScrollBars();
                Refresh();
            }
        }

        public void RefreshLadder(object sender)
        {
            if (CanRefresh)
            {
                Ladder.ComputeSize();
                UpdateScrollBars();
                Refresh();
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            DrawOn(pe.Graphics);
            base.OnPaint(pe);
           
        }
        private void AdjustLadderToCenter()
        {
            // if (laddersize < clientSize) Ladder should be adjusted to be located in editor CenterPosition 
            if (Ladder.ZoomedWidth < ClientSize.Width)
            {
                Ladder.Left = (int) (((ClientSize.Width - Ladder.ZoomedWidth)/2)/MulScale*DivScale);
            }
            else
            {
                Ladder.Left = (int) (-LeftMargin/2.0) + (int) (VertScrollBar.Width*DivScale/MulScale);
            }
            if ((Ladder.ZoomedHeight) < ClientSize.Height)
            {
                Ladder.Top = (int) (((ClientSize.Height - Ladder.ZoomedHeight)/2)/MulScale*DivScale);
            }
            else
            {
                Ladder.Top =
                    (int) (-(float) TopMargin/2.0 + (int) (HorzScrollBar.Height*DivScale/MulScale));
            }
        }

        private void DrawSelectRegion()
        {
            if (State == GraphicalEditorState.SelectingRegion)
            {
                var tmpbrush = new SolidBrush(Color.FromArgb(
                                                  60,
                                                  HighlightBrushColor.R,
                                                  HighlightBrushColor.G,
                                                  HighlightBrushColor.B));

                DrawRectangle(tmpbrush,
                              Math.Min(selectStartX, selectEndX),
                              Math.Min(selectStartY, selectEndY),
                              Math.Max(selectStartX, selectEndX),
                              Math.Max(selectStartY, selectEndY));
            }
        }

        private void DrawOutlineElement()
        {
            //draw outline ladder element
            if ((State == GraphicalEditorState.Moving) && (CurrentElement != null) && !(CurrentElement is Ladder))
            {
                var dif = CurrentElement.VerticalMidPoint - CurrentElement.Top;
                var rect = new Rectangle((int) ((savedX - Ladder.CursorOffsetX)*DivScale/MulScale + XOffset),
                                         (int) ((savedY - Ladder.CursorOffsetY)*DivScale/MulScale + YOffset + dif),
                                         CurrentElement.Width,
                                         CurrentElement.Height);
                CurrentElement.Draw(TDrawMode.Outline,
                                    rect);
                //width and height is not important in Draw Outline, just start point is important
                ShouldComputeSize = true;
            }
        }

        public override void DrawEllipse(int x1, int y1, int x2, int y2)
        {
            DrawEllipse(currentBrush,
                        x1, y1, x2, y2);
        }

        internal void DrawEllipse(Brush drawBrush, int x1, int y1, int x2, int y2)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            graphics.FillEllipse(drawBrush,
                                 (x1*MulScale)/DivScale,
                                 (y1*MulScale)/DivScale,
                                 ((x2 - x1)*MulScale)/DivScale,
                                 ((y2 - y1)*MulScale)/DivScale);
            graphics.DrawEllipse(currentPen,
                                 (x1*MulScale)/DivScale,
                                 (y1*MulScale)/DivScale,
                                 ((x2 - x1)*MulScale)/DivScale,
                                 ((y2 - y1)*MulScale)/DivScale);
        }

        internal void DrawFill(int x1, int y1, int x2, int y2)
        {
            DrawFill(currentBrush,
                     x1,
                     y1,
                     x2,
                     y2);
        }

        internal void DrawFill(Brush brush, RectangleF rect)
        {
            DrawFill(brush,
                     rect.Left,
                     rect.Top,
                     rect.Right,
                     rect.Bottom);
        }

        internal void DrawArc(float x1, float y1, float x2, float y2, float startAngle, float sweepAngle)
        {
            DrawArc(currentPen,
                    x1,
                    y1,
                    x2,
                    y2,
                    startAngle,
                    sweepAngle);
        }

        internal void DrawArc(Pen drawPen, float x1, float y1, float x2, float y2, float startAngle, float sweepAngle)
        {
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            graphics.DrawArc(drawPen,
                             (x1*MulScale)/DivScale,
                             (y1*MulScale)/DivScale,
                             ((x2 - x1)*MulScale)/DivScale,
                             ((y2 - y1)*MulScale)/DivScale,
                             startAngle,
                             sweepAngle);
        }

        internal void DrawLine(int x1, int y1, int x2, int y2)
        {
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            graphics.DrawLine(currentPen,
                              (x1*MulScale)/DivScale,
                              (y1*MulScale)/DivScale,
                              (x2*MulScale)/DivScale,
                              (y2*MulScale)/DivScale);
        }

        public void DrawRoundRctangle(SolidBrush brush, bool DrawShadow, float x1, float y1, float x2, float y2)
        {
            DrawRoundRectangle(roundness, brush, DrawShadow, x1, y1, x2, y2);
        }

        public void DrawRoundRctangle(SizeF pRoundNess, bool DrawShadow, float x1, float y1, float x2, float y2)
        {
            DrawRoundRectangle(pRoundNess, currentBrush, DrawShadow, x1, y1, x2, y2);
        }

        public void DrawRoundEllipse(bool DrawShadow, int x1, int y1, int x2, int y2, Color pColor)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            var drawBrush = new LinearGradientBrush(
                new PointF(Math.Min(x1, x2)*MulScale/DivScale, y1*MulScale/DivScale),
                new PointF(Math.Max(x1, x2)*MulScale/DivScale, y1*MulScale/DivScale),
                pColor, pColor);
            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSize.Width, ShadowSize.Height);
                var shadowrect =
                    new RectangleF((x1*MulScale/DivScale), (y1*MulScale/DivScale),
                                   ((x2 - x1)*MulScale/DivScale), ((y2 - y1)*MulScale/DivScale));
                graphics.FillEllipse(ShadowBrush, shadowrect); // GetShadowBrush(view), path);
                if (currentPen != null)
                {
                    //					graphics.DrawEllipse(new Pen(drawBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);
                }
                graphics.TranslateTransform(-ShadowSize.Width, -ShadowSize.Height);
            }
            graphics.FillEllipse(drawBrush,
                                 new RectangleF((x1*MulScale)/DivScale, ((y1*MulScale)/DivScale),
                                                ((x2 - x1)*MulScale/DivScale), ((y2 - y1)*MulScale/DivScale)));
            if (currentPen != null)
                graphics.DrawEllipse(currentPen,
                                     new RectangleF((x1*MulScale)/DivScale, (y1*MulScale)/DivScale,
                                                    ((x2 - x1)*MulScale/DivScale), ((y2 - y1)*MulScale/DivScale)));
        }

        public void DrawLeftArrow(bool DrawShadow, float x1, float y1, float x2, float y2, Color arrowColor)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;

            var rect =
                new RectangleF(new PointF(x1*ZoomScale/DivScale, y1*ZoomScale/DivScale),
                               new SizeF((x2 - x1)*ZoomScale/DivScale, (y2 - y1)*ZoomScale/DivScale));
            /*      5
                    |\
             0------6 \
             |         4
             1------2 /
                    |/
                    3
             */
            PointF p0 = new PointF(rect.Left, rect.Top + rect.Height/4);
            PointF p1 = new PointF(rect.Left, rect.Top + rect.Height*3/4);
            PointF p2 = new PointF(rect.Left + rect.Width*3/4, p1.Y);
            PointF p3 = new PointF(p2.X, rect.Bottom);
            PointF p4 = new PointF(rect.Right, rect.Top + rect.Height/2);
            PointF p5 = new PointF(rect.Left + rect.Width*3/4, rect.Top);
            PointF p6 = new PointF(p5.X, rect.Top + rect.Height/4);
            GraphicsPath path = new GraphicsPath();
            path.AddLine(p0, p1);
            path.AddLine(p1, p2);
            path.AddLine(p2, p3);
            path.AddLine(p3, p4);
            path.AddLine(p4, p5);
            path.AddLine(p5, p6);
            path.AddLine(p6, p0);

            Brush drawBrush = new SolidBrush(arrowColor);

            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSize.Width, ShadowSize.Height);
                graphics.TranslateTransform(-ShadowSize.Width, -ShadowSize.Height);
            }
            graphics.FillPath(drawBrush, path);
            graphics.DrawPath(new Pen(Color.Black, (float) 0.5), path);
        }

        public override void DrawRoundPolygon(int NPoints, Point[] Points)
        {
            DrawRoundPolygon(currentBrush.Color, NPoints, Points);
        }

        public override void DrawText(float x, float y, string str)
        {
            float tmpFontSize = currentFont.Size;
            FontStyle fontStyle = currentFont.Style;
            DrawText(tmpFontSize, x, y, str, fontStyle);
        }

        internal void DrawText(float x, float y, string str, FontStyle fontStyle)
        {
            float tmpFontSize = currentFont.Size;
            DrawText(tmpFontSize, x, y, str, fontStyle);
        }

        internal void DrawText(float fontSize, float x, float y, string str)
        {
            DrawText(fontSize, currentPen.Color, x, y, str);
        }

        internal void DrawText(float fontSize, float x, float y, string str, FontStyle fontStyle)
        {
            DrawText(fontSize,
                     currentPen.Color,
                     fontStyle,
                     x,
                     y,
                     str);
        }

        internal void DrawText(Color aFontColor, float x, float y, string str)
        {
            FontStyle fontStyle = currentFont.Style;
            DrawText(currentFont.Size,
                     aFontColor,
                     fontStyle,
                     x,
                     y,
                     str);
        }

        internal void DrawText(Color aFontColor, FontStyle fontStyle, float x, float y, string str)
        {
            DrawText(currentFont.Size,
                     aFontColor,
                     fontStyle,
                     x,
                     y,
                     str);
        }

        internal void DrawText(float FontSize, Color aFontColor, float x, float y, string str)
        {
            FontStyle fontStyle = currentFont.Style;
            DrawText(FontSize,
                     aFontColor,
                     fontStyle,
                     x,
                     y,
                     str);
        }

        internal void DrawText(float FontSize, Color aFontColor, FontStyle aFontStyle, float x, float y, string str)
        {
            x -= XOffset;
            y -= YOffset;
            var tmpFont = new Font(currentFont.Name,
                                   (FontSize*MulScale)/DivScale,
                                   aFontStyle);
            //			Pen tmpPen   = new Pen(aFontColor);
            graphics.DrawString(str,
                                tmpFont,
                                currentPen.Brush,
                                (x*MulScale)/DivScale,
                                (y*MulScale)/DivScale);
        }

        public override void DrawPolygon(int NPoints, Point[] Points)
        {
            int Index;
            var tmpPoints = new Point[NPoints];
            for (Index = 0; Index <= NPoints - 1; Index++)
                tmpPoints[Index] = Points[Index];

            for (Index = 0; Index <= NPoints - 1; Index++)
            {
                tmpPoints[Index].X = (int) (((tmpPoints[Index].X - XOffset)*MulScale)/DivScale);
                tmpPoints[Index].Y = (int) (((tmpPoints[Index].Y - YOffset)*MulScale)/DivScale);
            }
            var tmpPen = (Pen) currentPen.Clone();
            graphics.FillPolygon(currentBrush, tmpPoints);
            graphics.DrawPolygon(tmpPen, tmpPoints);
        }

        internal void DrawPolygon(int NPoints, PointF[] Points)
        {
            int Index;
            var tmpPoints = new PointF[NPoints];
            for (Index = 0; Index <= NPoints - 1; Index++)
                tmpPoints[Index] = Points[Index];

            for (Index = 0; Index <= NPoints - 1; Index++)
            {
                tmpPoints[Index].X = ((tmpPoints[Index].X - XOffset)*MulScale)/DivScale;
                tmpPoints[Index].Y = ((tmpPoints[Index].Y - YOffset)*MulScale)/DivScale;
            }
            var tmpPen = (Pen) currentPen.Clone();
            graphics.FillPolygon(currentBrush, tmpPoints);
            graphics.DrawPolygon(tmpPen, tmpPoints);
        }

        #endregion

        public override void Zoom(float pMS, float pDS)
        {
            var MS = pMS;
            var DS = pDS;
            if ((MS/DS) > 4)
            {
                return;
            }
            if ((MS/DS) < (1.0/8.0))
            {
                return;
            }
            RefreshOff();
            if ((MS <= 0) || (DS <= 0)) return;
            float prevMS = MulScale;
            float prevDS = DivScale;
            int BMM = ComputeBMM((int) MS, (int) DS);
            MS = MS/BMM;
            DS = DS/BMM;
            ParentControl.MulScale = MS;
            ParentControl.DivScale = DS;
            var NewXOffset = (int) ((XOffset*(MulScale*prevDS))/((prevMS*DivScale)));
            var NewYOffset = (int) ((YOffset*(MulScale*prevDS))/((prevMS*DivScale)));

            UpdateScrollBars();
            ScrollTo(NewXOffset, NewYOffset);
            Ladder.ComputeSize();
            RefreshOn();
            Refresh();
        }

        public override ISFCLDController ParentControl
        {
            get { return Ladder; }
            set
            {
                if (value is Ladder)
                    Ladder = (Ladder) value;
            }
        }

        public int CoilCircleDiameter
        {
            get { return Ladder.CoilCircleDiameter; }
        }

        public override void DrawOn(Graphics Graphics)
        {
            // Ladder Background rect being drawn by "Ladder" object
            graphics = Graphics;
            if (ShouldComputeSize)
            {
                Ladder.ComputeSize();
                ShouldComputeSize = false;
            }
            AdjustLadderToCenter();
            SetDrawMode(TDrawMode.Normal);
            Ladder.Draw();
            DrawOutlineElement();
            DrawSelectRegion();
        }

        public override Size getWholePrintSize(float scale)//this shold be implemented to enable printing ability
        {
            return new Size(2, 2);
        }
        public override void DrawPartialOn(Graphics Graphics, Rectangle rectangle, bool drawBgrRect, Point DrawingPositionTopLeft, float DrawScale)
        {
            //this shold be implemented to enable printing ability
        }

        public override void refreshView()
        {
            // throw new System.NotImplementedException();
        }

        public override void StopMonitoring()
        {
            //throw new System.NotImplementedException();
        }
    }
}