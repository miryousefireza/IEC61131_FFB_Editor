using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Main.Property;
using DXS.PCE.Printing;
using DXS.PCE.Printing.UI;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.FBD;

namespace DXS.PCE.FFB.SFCLD
{
    public abstract class SFCLDEditorBase : UserControl, IGraphicalEditor, IPrintable
    {
        protected string clickPath;
        protected SolidBrush activeBrush; // = (SolidBrush) SystemBrushes.ActiveCaptionText;
        protected Font activeFont;
        protected Pen activePen = SystemPens.ActiveCaptionText;
        /// <summary>
        /// The brush that is being used to draw Background(Background of outside the ladder)
        /// </summary>
        protected SolidBrush backGround = (SolidBrush) SystemBrushes.Control;

        protected MenuItem cmnuCopy;
        protected MenuItem cmnuCut;
        protected MenuItem cmnuDelete;
        protected MenuItem cmnuPaste;
        protected SolidBrush errorBrush;
        protected Font errorFont;
        protected Pen errorPen = new Pen(Color.Black);
        protected SolidBrush highlightBrush; // = (SolidBrush) SystemBrushes.HighlightText;
        protected Pen highlighterrorPen;
        protected Font highlightFont;
        protected Pen highlightPen;
        protected SolidBrush normalBrush; // = (SolidBrush) SystemBrushes.WindowText;
        protected Font normalFont;
        protected Pen normalPen = SystemPens.WindowText;
        protected SolidBrush outlineBrush; // = (SolidBrush) SystemBrushes.HighlightText;
        protected Font outlineFont;
        protected Pen outlinePen;
        protected SolidBrush shadowNormalBrush;
        protected SolidBrush shadowOutlineBrush;
        protected IContainer components;
        protected ContextMenu contextMenu1;
        protected TDrawMode currentDrawMode = TDrawMode.Normal;
        protected Graphics localGraphics;
        protected bool ShouldComputeSize = true;
        protected bool checkState = true;
        public Color ContentBrushColor = Color.White;
        internal ScrollBar horzScrollBar;
        internal int powerLineStartPos;
        internal int savedX;
        internal int savedY;
        internal int selectEndX;
        internal int selectEndY;
        internal int selectStartX;
        internal int selectStartY;
        internal bool showValues;
        internal GraphicalEditorState FState;
        protected ScrollBar FVertScrollBar;
        internal int xOffset;
        internal int yOffset;
        internal Point MouseDownPos;
        protected bool readOnly;
        protected SizeF roundness = new SizeF(10, 10);
        protected SizeF shadowSize = new SizeF(4, 4);
        protected VariableManager variableManager;
        protected Hashtable holdingKeys;
        protected FBInstance blockInstance;
        protected PCEPropertyGrid propertyGrid = new PCEPropertyGrid();
        protected Rectangle partToSelect;
        protected ClipboardElementType clipboardElementType = ClipboardElementType.None;
        //public CustomPrintPreview PrintMan
        public EditorPrintManager PrintManager
        {
            get; set;
        }

        public ClipboardElementType ClipboardElementType
        {
            get { return clipboardElementType; }
            set { clipboardElementType = value; }
        }
        
        public Rectangle VisibleArea
        {
            get { return new Rectangle(); }
        }

        public Rectangle PartToSelect
        {
            get { return partToSelect; }
            set
            {
                 partToSelect = value;
            }
        }

        public bool LastClipboardActionIsCopy
        {
            get { return lastClipboardActionIsCopy; }
        }

        protected bool lastClipboardActionIsCopy = true;

        protected SFCLDEditorBase()
        {
            FVertScrollBar = null;
            showValues = false;
            powerLineStartPos = 0;
            horzScrollBar = null;
            localGraphics = null;
            PrintManager = new EditorPrintManager(this);//CustomPrintPreview(this, new Bitmap(10, 10));
        }


        public abstract bool CanRefresh { set; get; }
        public abstract SFCLDElementCollection Selection{ get; }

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

        public string ClickPath
        {
            get { return clickPath; } 
            set { clickPath = value; }
        }

        public abstract TDrawMode DrawMode { get; set; }

        public abstract Color HighlightErrorPenColor { get; set; }
        [Browsable(false)]
        
        public abstract BodySFCLD Body { get; set; }

        [Category("Normal Mode")]
        public Color NormalPenColor
        {
            set
            {
                normalPen = new Pen(value);
                Refresh();
            }
            get { return normalPen.Color; }
        }

        [Category("Normal Mode")]
        public Color ShadowBrushColor
        {
            set
            {
                if (shadowNormalBrush == null)
                    shadowNormalBrush = new SolidBrush(value);
                else
                    shadowNormalBrush.Color = value;
                if (shadowOutlineBrush == null)
                    shadowOutlineBrush = new SolidBrush(value);
                else
                    shadowNormalBrush.Color = Color.FromArgb(shadowOutlineBrush.Color.A, value);
                
                Refresh();
            }
            get
            {
                if (DrawMode == TDrawMode.Outline)
                    return shadowOutlineBrush.Color;
                return shadowNormalBrush.Color;
            }
        }

        [Category("Active Mode")]
        public Color ActivePenColor
        {
            set
            {
                activePen = new Pen(value);
                Refresh();
            }
            get { return activePen.Color; }
        }

        [Category("Outline Mode")]
        public Color OutlinePenColor
        {
            set
            {
                outlinePen = new Pen(value);
                Refresh();
            }
            get { return outlinePen.Color; }
        }

        [Category("Highlight Mode")]
        public Color HighlightPenColor
        {
            set
            {
                highlightPen = new Pen(value);
                Refresh();
            }
            get { return highlightPen.Color; }
        }

        [Category("Normal Mode")]
        public Color NormalBrushColor
        {
            set
            {
                if (normalBrush == null)
                    normalBrush = new SolidBrush(value);
                else
                    normalBrush.Color = value;
                Refresh();
            }
            get { return normalBrush.Color; }
        }

        [Category("Highlight Mode")]
        public Color HighlightBrushColor
        {
            set
            {
                if (highlightBrush == null)
                    highlightBrush = new SolidBrush(value);
                else
                    highlightBrush.Color = value;
                Refresh();
            }
            get { return highlightBrush.Color; }
        }

        [Category("Outline Mode")]
        public Color OutlineBrushColor
        {
            set
            {
                if (outlineBrush == null)
                    outlineBrush = new SolidBrush(value);
                else
                    outlineBrush.Color = Color.FromArgb(outlineBrush.Color.A, value);
                Refresh();
            }
            get { return outlineBrush.Color; }
        }

        [Category("Active Mode")]
        public Color ActiveBrushColor
        {
            set

            {
                activeBrush = activeBrush == null ? new SolidBrush(value) : new SolidBrush(value);
                Refresh();
            }
            get { return activeBrush.Color; }
        }

        [Category("Normal Mode")]
        public Font NormalFont
        {
            get { return normalFont; }
            set
            {
                normalFont = value;
                Refresh();
            }
        }

        [Category("Highlight Mode")]
        public Font HighlightFont
        {
            get { return highlightFont; }
            set
            {
                highlightFont = value;
                Refresh();
            }
        }

        [Category("Outline Mode")]
        public Font OutlineFont
        {
            get { return outlineFont; }
            set
            {
                outlineFont = value;
                Refresh();
            }
        }

        [Category("Active Mode")]
        public Font ActiveFont
        {
            get { return activeFont; }
            set
            {
                activeFont = value;
                Refresh();
            }
        }

        [Category("Outline Mode")]
        public int OutlineTransparency
        {
            set
            {
                if (outlineBrush == null)
                    outlineBrush = new SolidBrush(Color.FromArgb(value, Color.Black));
                else
                    outlineBrush.Color = Color.FromArgb(value, outlineBrush.Color);
                Refresh();
            }
            get { return outlineBrush.Color.A; }
        }

        public Color BackGroundColor
        {
            get { return backGround.Color; }
            set
            {
                backGround = new SolidBrush(value);
                Refresh();
            }
        }

        public Pen currentPen
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalPen;
                    case TDrawMode.Highlight:
                        return highlightPen;
                    case TDrawMode.Outline:
                        return outlinePen;
                    case TDrawMode.Active:
                        return activePen;
                    case TDrawMode.Error:
                        return errorPen;
                    case TDrawMode.HighLightError:
                        return highlightPen;
                    default:
                        return null;
                }
            }
        }

        public Font currentFont
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return normalFont;
                    case TDrawMode.Highlight:
                        return highlightFont;
                    case TDrawMode.Outline:
                        return outlineFont;
                    case TDrawMode.Active:
                        return activeFont;
                    case TDrawMode.Error:
                        return errorFont;
                    case TDrawMode.HighLightError:
                        return highlightFont;
                    default:
                        return null;
                }
            }
        }

        internal Pen HighLightErrorPen
        {
            get { return highlighterrorPen; }
        }

        [Category("Normal Mode")]
        public SolidBrush ShadowBrush
        {
            get
            {
                switch (currentDrawMode)
                {
                    case TDrawMode.Normal:
                        return shadowNormalBrush;
                    case TDrawMode.Outline:
                        return shadowOutlineBrush;
                    default:
                        return shadowNormalBrush;
                }
            }
        }

        public abstract string Hint { set; get; }

        public abstract SolidBrush currentBrush { set; get; }

        public Graphics graphics
        {
            get
            {
                if (localGraphics == null)
                    localGraphics = CreateGraphics();
                return localGraphics;
            }
            set { localGraphics = value; }
        }

        public PCEPropertyGrid PropertyGrid
        {
            get { return propertyGrid; }
            set
            {
                propertyGrid = value;
                //                propertyGrid.PropertyValueChanged += new PropertyValueChangedEventHandler(PropertyValueChanged);
            }
        }

        public float MulScale
        {
            get { return ParentControl.MulScale; }
           set { ParentControl.MulScale = value; }
        }

        public float DivScale
        {
            get { return ParentControl.DivScale; }
            set { ParentControl.DivScale = value; }
        }

        public FBInstance BlockInstance
        {
            get { return blockInstance; }
            set
            {
                blockInstance = value;
                //if (value != null)
                //    monitoredInstance = value.RelatedBlock;
                //else
                //    monitoredInstance = null;
            }
        }
        public FBInstance ActualBlockInstance { get; set; }

        public VariableManager BlockInstanceVM
        {
            get
            {
                return ActualBlockInstance != null ? ActualBlockInstance.InstanceVariableManager : variableManager;
            }
        }

        public bool CheckState
        {
            get { return checkState; }
            set { checkState = value; }
        }

        public GraphicalEditorState State
        {
            get { return FState; }
            set { SetState(value); }
        }

        public abstract ArrayList SelectedList { get; set; }

        public int SelectedCount
        {
            get { return GetSelectedCount(); }
        }
        public abstract ISFCLDController ParentControl
        {
            get; set;
        }
        internal int SmallSpace
        {
            get { return ParentControl.SmallSpace; }
            set { ParentControl.SmallSpace = value; }
        }

        internal int PowerLineStartPos
        {
            get 
            {
                return powerLineStartPos;
            }
            set { SetPowerLineStartPos(value); }
        }

        /// <summary>
        /// This value is UnZoomed
        /// </summary>
        internal int XOffset
        {
            get { return xOffset; }
        }

        /// This value is UnZoomed
        internal int YOffset
        {
            get { return yOffset; }
        }

        public abstract SizeF ShadowSize { get; }

        public abstract Color HighlightErrorBrushColor { set; get; }
        public abstract Icon Icon { get; }
        public abstract Body BodyBase { get; set; }

        public abstract IVersion SaveEditorData();
        public abstract void RemoveDebuggingUI();
        public abstract void CreateElement(object sender);
        public abstract void cmnuDelete_Click(object sender, EventArgs e);
        public abstract void DiscardChanges();
        public abstract void NormalMode();
        public abstract void AddBranchByMouse(int X, int Y);
        public abstract void AddNonBranchByMouse(int X, int Y);
        public abstract void JumpToRightMargin();
        public abstract void JumpToEnd();
//        public abstract void SelectDown();
        //public abstract void SelectUp();
        public abstract void DeleteSelectedElements();
        public abstract void DeleteFromSelectedList(int Index);
        public abstract bool GetEof();
        public abstract bool GetBof();
        public abstract void SetState(GraphicalEditorState Value);
        public abstract void DeActivateAll();
        public abstract void SelectRegion(int Zoomedx1, int Zoomedy1, int Zoomedx2, int Zoomedy2);
        public abstract void SelectXY(int x, int y);
        public abstract void Init();
        public abstract void OnVariableChange(object sender, VariableManagerBase.VariableChangeEventArgs e);
        public abstract void DrawPolygon(int NPoints, Point[] Points);
        public abstract void DrawText(float x, float y, string str);
        public abstract void DrawRoundPolygon(int NPoints, Point[] Points);
        public abstract void DrawEllipse(int x1, int y1, int x2, int y2);
        public abstract void AutoAdjust();
        public abstract void CopySelectionToClipboard();
        public abstract void SelectAll();
        public abstract bool Check(ErrorElementCollection ErrorsList);
        public abstract void SetInsertElementMode(string elementName);
        public abstract void SelectRegionMode();
        public abstract void Paste();
        public abstract void ScrollMode();
        public abstract void UpdateScrollBars();
        public abstract SFCLDElement HitTest(int x, int y);
        public abstract IEnumerator GetEnumerator();
        public abstract void CutSelectionToClipBoard(CompositeSFCLDAction action, bool doRefresh);
        public abstract void PasteClipBoardElement(int x, int y, CompositeSFCLDAction action);
        public abstract void AddBranch(SFCLDElement andOr, SFCLDElement branch, Point position, SFCLDElement destElement);
        public abstract void AddNonBranch(Point position, SFCLDElement destElement, SFCLDElement newElement,
                                          CompositeSFCLDAction composite);

        public abstract void RefreshParent();

        public void AddNonBranch(Point position, SFCLDElement destElement, SFCLDElement newElement, bool pushToStack)
        {
            var action = new CompositeSFCLDAction();
            AddNonBranch(position, destElement, newElement, action);
            if (pushToStack)
                PushAction(action);
        }

        protected static void AddActionForSubElems(SFCLDElement newElement, CompositeSFCLDAction action)
        {
            for (int i = 0; i < newElement.SubElements.Count; i++)
            {
                SFCLDElement cur = newElement.SubElements[i];
                action.AddAction(new InsertElementAction(newElement, cur, newElement.IndexOf(cur)));
                AddActionForSubElems(cur, action);
            }
        }

        public FunctionBlockDepository FunctionBlockDepository
        {
            get
            {
                if (BlockDepository == null)
                    return null;
                return BlockDepository.FunctionBlockDepository;
            }
        }

        public FunctionDepository FunctionDepository
        {
            get
            {
                if (BlockDepository == null)
                    return null;
                return BlockDepository.FunctionDepository;
            }
        }

        public bool CanZoomIn
        {
            get
            {
                if (ZoomScale >= ParentControl.MAX_ZOOM)
                    return false;
                return true;
            }
        }

        public bool CanZoomOut
        {
            get
            {
                if (ZoomScale <= ParentControl.MIN_ZOOM)
                    return false;
                return true;
            }
        }

        [Category("Error Mode")]
        public Color ErrorBrushColor
        {
            set
            {
                if (errorBrush == null)
                    errorBrush = new SolidBrush(value);
                else
                    errorBrush.Color = value;
                Refresh();
            }
            get { return activeBrush.Color; }
        }

        [Category("Error Mode")]
        public Color ErrorPenColor
        {
            set
            {
                errorPen = new Pen(value);
                Refresh();
            }
            get { return errorPen.Color; }
        }

        public SizeF Roundness
        {
            get { return roundness; }
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        /// <summary>
        /// Related BlockDepository obejects
        /// It obtains from POU
        /// </summary>
        public BlockDepository BlockDepository
        {
            get
            {
                if (variableManager == null)
                    return null;
                return BlockDepository.Instance;
            }
        }

        public ScrollBar HorzScrollBar
        {
            get { return horzScrollBar; }
            set { SetHorzScrollBar(value); }
        }

        public ScrollBar VertScrollBar
        {
            get { return FVertScrollBar; }
            set { SetVertScrollBar(value); }
        }


        public abstract TNotifyEvent OnChange { get; set; }


        public bool ReadOnly
        {
            get { return readOnly || !MainManager.LogicEditEnabled; }
            set { readOnly = value; }
        }

        public abstract IUndoRedoStack UndoManager { get; set; }
        public abstract IUndoRedoStack BlockInstanceUndoManager { get; set; }

        public bool CanDiscardChanges
        {
            get
            {
                return UndoManager.CanDiscardChanges;
            }
        }

        internal int LeftMargin
        {
            get { return ParentControl.LeftMargin; }
            set { ParentControl.LeftMargin = value; }
        }

        internal int RightMargin
        {
            get { return ParentControl.LeftMargin; }
        }

        internal int TopMargin
        {
            get { return ParentControl.TopMargin; }
            set { ParentControl.TopMargin = value; }
        }

        internal int BottomMargin
        {
            get { return ParentControl.BottomMargin; }
        }

        public abstract bool Modified
        {
            get; set;
        }

        internal int GetSelectedCount()
        {
            int result = SelectedList.Count;
            return result;
        }


        public void SetDrawMode(TDrawMode drawMode)
        {
            currentDrawMode = drawMode;
        }

        /// <summary>
        /// Computes size of all internal ladder elements such as rungs,branches,...
        /// Due to size of internal elements, size of each aggregator element sets
        /// Size of each container element depends the number and size of internal elements
        /// </summary>
        public void ComputeSize()
        {
            ShouldComputeSize = true;
        }

        internal SizeF TextSize(string str, float fontSize)
        {
            var font = new Font(currentFont.Name, (fontSize*MulScale)/DivScale, currentFont.Style);
            try
            {
                return graphics.MeasureString(str, font);
            }

            catch
            {
                localGraphics = null;
                return graphics.MeasureString(str, font);
            }
        }

        internal SizeF TextSize(string str)
        {
            return TextSize(str, currentFont.Size);
        }

        internal float BeforeZoomTextWidth(string str, float fontSize)
        {
            return TextSize(str, fontSize/MulScale*DivScale).Width;
        }

        internal float BeforeZoomTextWidth(string str)
        {
            return BeforeZoomTextWidth(str, currentFont.Size);
        }

        internal float BeforeZoomTextHeight(string str, float fontSize)
        {
            return TextSize(str, fontSize/MulScale*DivScale).Height;
        }

        internal float BeforeZoomTextHeight(string str)
        {
            return BeforeZoomTextHeight(str, currentFont.Size);
        }

        public abstract void InitializeComponent();
        public abstract void InitParameters();
        public abstract void InitColors();

        protected void UpdateScrollBarsPosition()
        {
            if (VertScrollBar != null)
            {
                VertScrollBar.Size = new Size(17, ClientSize.Height);
                VertScrollBar.Location = new Point(ClientSize.Width - VertScrollBar.Width, 0);
            }
            if (HorzScrollBar != null && VertScrollBar!=null)
            {
                HorzScrollBar.Size = new Size(ClientSize.Width - VertScrollBar.Width, 17);
                HorzScrollBar.Location = new Point(0, ClientSize.Height - HorzScrollBar.Height);
            }
        }

        public void ScrollTo(int X, int Y)
        {
            if (CanRefresh)
            {
                //scroll ladder and update scrollbars
                InternalScroll(X, Y);
                UpdateScrollBars();
                Refresh();
            }
        }

        public void VerticalScrollHandler(object sender, ScrollEventArgs e)
        {
            InternalScroll(XOffset, e.NewValue);
            Refresh();
        }

        public bool Compile(BodyContainer bodyContainer, ErrorElementCollection ErrorsList)
        {
            bool result = Check(ErrorsList);
            return result;
        }

        public void SetScrollMode()
        {
            ScrollMode();
        }

        public abstract void SetInsertElementMode(int elemType, string elementName, string manidDevId);

        public void SetNormalMode()
        {
            NormalMode();
        }

        internal void DrawFill(Rectangle rect)
        {
            DrawFill(
                currentBrush,
                rect.Left,
                rect.Top,
                rect.Right,
                rect.Bottom);
        }

        internal void DrawFill(Brush brush, float x1, float y1, float x2, float y2)
        {
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            graphics.FillRectangle(brush,
                                   (x1*MulScale)/DivScale,
                                   (y1*MulScale)/DivScale,
                                   ((x2 - x1)*MulScale)/DivScale,
                                   ((y2 - y1)*MulScale)/DivScale);
        }

        internal void DrawLine(float x1, float y1, float x2, float y2)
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

        public void DrawRoundRectangle(SizeF pRoundNess, bool DrawShadow, RectangleF rect)
        {
            DrawRoundRectangle(pRoundNess, currentBrush, DrawShadow, rect.Left, rect.Top, rect.Right, rect.Bottom);
        }

        public void DrawRoundRectangle(SizeF pRoundNess, bool DrawShadow, float x1, float y1, float x2, float y2)
        {
            DrawRoundRectangle(pRoundNess, currentBrush, DrawShadow, x1, y1, x2, y2);
        }

        public void DrawRoundRectangle(SolidBrush brush, bool DrawShadow, float x1, float y1, float x2, float y2)
        {
            DrawRoundRectangle(roundness, brush, DrawShadow, x1, y1, x2, y2);
        }

        public void DrawRectangle(float x1, float y1, float x2, float y2)
        {
            DrawRectangle(currentBrush, x1, y1, x2, y2);
        }

        protected static GraphicsPath getPath(SizeF pRoundness, float px1, float px2, float py1, float py2)
        {
            var path = new GraphicsPath(FillMode.Winding);
            var r =
                new RectangleF(Math.Min(px1, px2), Math.Min(py1, py2), Math.Max(px1, px2) - Math.Min(px1, px2),
                               Math.Max(py1, py2) - Math.Min(py1, py2));
            /*
                   -1-------------------8-
                 /                         \
                |                           |
                2                           7
                |                           |
                3                           6
                |                           |
                 \                         /
                   -4-------------------5-
                */

            float y1 = r.Y;
            float y2 = y1 + pRoundness.Height;
            float y4 = r.Bottom;
            float y3 = y4 - pRoundness.Height;

            float x2 = r.X;
            float x1 = x2 + pRoundness.Width;
            float x6 = r.Right;
            float x5 = x6 - pRoundness.Width;

            path.AddLine(x1, y1, x5, y1);
            path.AddArc(x5 - pRoundness.Width, y1, pRoundness.Width*2, pRoundness.Height*2, -90, 90);
            path.AddLine(x6, y2, x6, y3);
            path.AddArc(x5 - pRoundness.Width, y3 - pRoundness.Height, pRoundness.Width*2, pRoundness.Height*2, 0, 90);
            path.AddLine(x5, y4, x1, y4);
            path.AddArc(x2, y3 - pRoundness.Height, pRoundness.Width*2, pRoundness.Height*2, 90, 90);
            path.AddLine(x2, y3, x2, y2);
            path.AddArc(x2, y1, pRoundness.Width*2, pRoundness.Height*2, 180, 90);
            path.CloseAllFigures();
            return path;
        }

        public void DrawRoundPolygon(int NPoints, PointF[] Points)
        {
            DrawRoundPolygon(currentBrush.Color, NPoints, Points);
        }

        public static int ComputeBMM(int m, int n)
        {
            int a = Math.Max(m, n);
            int b = Math.Min(m, n);
            while (b > 0)
            {
                int temp = a%b;
                a = b;
                b = temp;
            }
            return a;
        }

        public void SetPowerLineStartPos(int Value)
        {
            powerLineStartPos = Value;
        }

        public void SetHorzScrollBar(ScrollBar Value)
        {
            horzScrollBar = Value;
            if (horzScrollBar != null)
            {
                horzScrollBar.Scroll += HorizontalScrollHandler;
            }
        }

        public void SetVertScrollBar(ScrollBar Value)
        {
            FVertScrollBar = Value;
            if (FVertScrollBar != null)
            {
                FVertScrollBar.Scroll += VerticalScrollHandler;
            }
        }

        public void Loaded()
        {
            VertScrollBar.Scroll += VerticalScrollHandler;
            HorzScrollBar.Scroll += HorizontalScrollHandler;
            RefreshOn();
        }

        public new void VerticalScroll(int NewYOffset)
        {
            ScrollTo(XOffset, NewYOffset);
        }

        public void JumpToHome()
        {
            ScrollTo(XOffset, 0);
        }

        public void JumpToLeftMargin()
        {
            ScrollTo(0, YOffset);
        }

        public void JumpToPageUp()
        {
            ScrollTo(XOffset, YOffset - ClientRectangle.Height*4/5);
        }

        public void JumpToPageDown()
        {
            ScrollTo(XOffset, YOffset + ClientRectangle.Height*4/5);
        }

        public void InternalScroll(int X, int Y)
        {
            //change offsets
            xOffset = X;
            yOffset = Y;
            //check if out of range
//ke			if (FXOffset > Ladder.ZoomedWidth - ClientRectangle.Width+LadderLeftMargin)
//ke			{
//ke				FXOffset = Ladder.ZoomedWidth- ClientRectangle.Width;
//ke			}
            if (HorzScrollBar != null)
                if (xOffset > HorzScrollBar.Maximum - HorzScrollBar.LargeChange)
                {
                    xOffset = HorzScrollBar.Maximum - HorzScrollBar.LargeChange;
                }
            //ke			if (FYOffset > Ladder.ZoomedHeight - ClientRectangle.Height)
            //ke			{
            //ke				FYOffset = Ladder.ZoomedHeight - ClientRectangle.Height;
            //ke			}
            if (VertScrollBar != null)
                if (yOffset > VertScrollBar.Maximum - VertScrollBar.LargeChange)
                {
                    yOffset = VertScrollBar.Maximum - VertScrollBar.LargeChange;
                }
            if (xOffset < 0)
            {
                xOffset = 0;
            }
            if (yOffset < 0)
            {
                yOffset = 0;
            }
        }

        public void RefreshOff()
        {
            CanRefresh = false;
        }

        public void RefreshOn()
        {
            CanRefresh = true;
        }

        public abstract void FocusCurrentElement();

        public void SaveAsBitmap(Bitmap bitmap)
        {
            /*			Rectangle drawingArea = new Rectangle(0, 0, SFC.Width, SFC.Height);
						Ladder.Draw(bitmap.Canvas, new Rectangle(ldBegin.X, ldBegin.X, ldEnd.X, ldEnd.X));*/
        }

        public void CheckForScroll(int X, int Y)
        {
            TScrollDirection CurrentDirection;
            if ((Y < 25) && (X < 25))
            {
                CurrentDirection = TScrollDirection.NorthWest;
            }
            else if ((Y < 25) && (X > Width - 25))
            {
                CurrentDirection = TScrollDirection.NorthEast;
            }
            else if ((Y > ClientRectangle.Height - 25) && (X < 25))
            {
                CurrentDirection = TScrollDirection.SouthWest;
            }
            else if ((Y > ClientRectangle.Height - 25) && (X > Width - 25))
            {
                CurrentDirection = TScrollDirection.SouthEast;
            }
            else if ((Y < 25))
            {
                CurrentDirection = TScrollDirection.North;
            }
            else if ((Y > ClientRectangle.Height - 25))
            {
                CurrentDirection = TScrollDirection.South;
            }
            else if ((X < 25))
            {
                CurrentDirection = TScrollDirection.West;
            }
            else CurrentDirection = (X > Width - 25) ? TScrollDirection.East : TScrollDirection.None;
            if (CurrentDirection == TScrollDirection.None)
            {
                /*				if (FScrollThread != null)
								{
									FScrollThread.Terminate;
									FScrollThread.Sleep();
									FScrollThread=null;
									FScrollThread = null;
								}
								else
								{
								}*/
            }
        }

        public void HorizontalScrollHandler(object sender, ScrollEventArgs e)
        {
            InternalScroll(e.NewValue, YOffset);
            Refresh();
        }

        protected void cmnuCut_Click(object sender, EventArgs e)
        {
            lastClipboardActionIsCopy = false;
            CutCurrentElementToClipBoard();
        }

        protected abstract void cmnuCopy_Click(object sender, EventArgs e);


        protected void cmnuPaste_Click(object sender, EventArgs e)
        {
            lastClipboardActionIsCopy = true;
            PasteClipBoardElement(MouseDownPos.X, MouseDownPos.Y);
        }

        protected abstract void contextMenu1_Popup(object sender, EventArgs e);


        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (holdingKeys.Contains(Keys.ControlKey))
                Zoom(ZoomScale*(float) ((e.Delta > 0) ? 1.1 : 0.9));
            else
                VerticalScroll(YOffset - e.Delta);
        }

        public void PushAction(IUndoRedoAction action)
        {
            var isInstanceRelatedAction = action.ContainsActionOfType(ActionType.blockInstanceEditorRelatedAction) &&
                              BlockInstanceUndoManager != null;

            if (isInstanceRelatedAction)
                BlockInstanceUndoManager.PushAction(action);

            else if (UndoManager != null)
            {
                if (!UndoManager.IsEmpty() && action.Equals(UndoManager.Peek()))
                    return;
                if (action is CompositeUndoRedoAction && ((CompositeUndoRedoAction)action).Actions.Count == 0)
                    return;
                UndoManager.PushAction(action);
            }
        }

        public abstract void Undo();

        public abstract void Redo();
        public abstract void ResetVersion(IVersion version);
        public abstract IVersion GetInitialVersion();


        public void DrawRoundRectangle(SizeF pRoundNess, SolidBrush brush, bool DrawShadow, float x1, float y1, float x2,
                                       float y2)
        {
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;

            x1 = (x1*MulScale)/DivScale;
            y1 = (y1*MulScale)/DivScale;
            x2 = (x2*MulScale)/DivScale;
            y2 = (y2*MulScale)/DivScale;

            var pRoundNessZoomed =
                new SizeF((pRoundNess.Width*MulScale)/DivScale, (pRoundNess.Height*MulScale)/DivScale);
            var ShadowSizeZoomed =
                new SizeF((shadowSize.Width*MulScale)/DivScale, (shadowSize.Height*MulScale)/DivScale);
            Brush drawBrush;
            if (x1 == x2)
                drawBrush = brush;
            else
                drawBrush =
                    new LinearGradientBrush(new PointF(Math.Min(x1, x2), y1), new PointF(Math.Max(x1, x2), y1),
                                            brush.Color, ContentBrushColor);
            GraphicsPath path = getPath(pRoundNessZoomed, x1, x2, y1, y2);
            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSizeZoomed.Width, ShadowSizeZoomed.Height);
                if (drawBrush != null)
                {
                    graphics.FillPath(ShadowBrush, path); // GetShadowBrush(view), path);
                }
                if (currentPen != null)
                {
                    graphics.DrawPath(new Pen(ShadowBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);
                }
                graphics.TranslateTransform(-ShadowSizeZoomed.Width, -ShadowSizeZoomed.Height);
            }
            if (drawBrush != null)
            {
                graphics.FillPath(drawBrush, path);
            }
            if (currentPen != null)
            {
                graphics.DrawPath(currentPen, path);
            }
        }

        public void DrawRectangle(Brush brush, float x1, float y1, float x2, float y2)
        {
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            var tmpPen = (Pen) currentPen.Clone();
            var x1val = (x1*MulScale)/DivScale;
            var y1val = (y1*MulScale)/DivScale;
            var x2val = ((x2 - x1)*MulScale)/DivScale;
            var y2val = ((y2 - y1)*MulScale)/DivScale;
            graphics.FillRectangle(brush,
                                   x1val,
                                   y1val,
                                   x2val,
                                   y2val);

            graphics.DrawRectangle(tmpPen, (x1*MulScale)/DivScale, (y1*MulScale)/DivScale,
                                   ((x2 - x1)*MulScale)/DivScale, ((y2 - y1)*MulScale)/DivScale);
            //			Console.Out.WriteLine("DrawRect (" + (x1 * MulScale) / DivScale + "," + (y1 * MulScale) / DivScale + "," + 
            //				((x2-x1) * MulScale) / DivScale	+ "," + ((y2-y1) * MulScale) / DivScale+ ")" );
        }

        public void DrawRoundPolygon(Color brushColor, int NPoints, Point[] Points)
        {
            var points = new PointF[Points.GetLength(0)];
            int w = 0;
            foreach (Point p in Points)
            {
                points[w] = new PointF(p.X, p.Y);
                w++;
            }
            DrawRoundPolygon(brushColor, NPoints, points);
        }

        public void FindUsageOfVariable(string varName)
        {
            List<SearchedProjectItem> result = ProjectSearcher.Search(SearchArg.Variable,
                                                                      Body.PouBase.PouFarinehType.Node,
                                                                      "\\b" + varName + "\\b", null, null);
            SearchResultControl.showResults(result, 1);
        }

        public void DrawRoundPolygon(Color brushColor, int NPoints, PointF[] Points)
        {
            float minX = Points[0].X;
            float minY = Points[0].Y;
            float maxX = Points[0].X;
            float maxY = Points[0].Y;
            var tmpPoints = new PointF[NPoints];
            for (int Index = 0; Index <= NPoints - 1; Index++)
                tmpPoints[Index] = Points[Index];
            foreach (PointF p in tmpPoints)
            {
                if (p.X < minX)
                    minX = p.X;
                if (p.Y < minY)
                    minY = p.Y;
                if (p.X > maxX)
                    maxX = p.X;
                if (p.Y > maxY)
                    maxY = p.Y;
            }
            minX = ((minX - XOffset)*MulScale)/DivScale;
            minY = ((minY - XOffset)*MulScale)/DivScale;
            maxX = ((maxX - XOffset)*MulScale)/DivScale;
            Brush drawBrush =
                new LinearGradientBrush(new PointF(minX, minY), new PointF(maxX, minY), brushColor, ContentBrushColor);
            for (int Index = 0; Index <= NPoints - 1; Index++)
            {
                tmpPoints[Index].X = (int) (((tmpPoints[Index].X - XOffset)*MulScale)/DivScale);
                tmpPoints[Index].Y = (int) (((tmpPoints[Index].Y - YOffset)*MulScale)/DivScale);
            }

            //			///GraphicsPath path = getPath(x1,x2,y1,y2);
            //			//if (this.Shadowed)
            //		{
            //			SizeF shadowSize = new SizeF(6,6);// this.GetShadowOffset(view);
            //			graphics.TranslateTransform(shadowSize.Width, shadowSize.Height);
            //			if (drawBrush != null)
            //			{
            //				graphics.FillPath(new SolidBrush(Color.LightGray), path);// GetShadowBrush(view), path);
            //			}
            //			if (this.currentPen != null)
            //			{
            //				graphics.DrawPath(new Pen(drawBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);
            //			}
            //			graphics.TranslateTransform(-shadowSize.Width, -shadowSize.Height);
            //		}
            graphics.FillPolygon(drawBrush, tmpPoints);
            graphics.DrawPolygon(currentPen, tmpPoints);
        }


        public void CutCurrentElementToClipBoard()
        {
            var action = new CompositeSFCLDAction();
            CutSelectionToClipBoard(action, true);
            PushAction(action);
        }

        public void PasteClipBoardElement(int x, int y, bool pushToStack)
        {
           
            var action = new CompositeSFCLDAction();
            PasteClipBoardElement(x, y, action);
            if (pushToStack)
                PushAction(action);
        }

        public void PasteClipBoardElement(int x, int y)
        {
            PasteClipBoardElement(x, y, true);
        }

        protected static void FindAcceptor(SFCLDElement AElement, SFCLDElement StartNode, out SFCLDElement Acceptor,
                                         out SFCLDElement LastChild)
        {
            LastChild = null;
            Acceptor = null;
            while ((!StartNode.Accepts(AElement)) && (StartNode.Father != null))
            {
                LastChild = StartNode;
                StartNode = StartNode.Father;
            }
            if (StartNode.Accepts(AElement))
            {
                Acceptor = StartNode;
            }
        }

        public  void MoveElement(SFCLDElement srcSE, int x, int y)
        {
            if (Selection.Count <= 0)
                return;

            SFCLDElement Acceptor;
            SFCLDElement destSE = HitTest(x, y);
            var action = new CompositeSFCLDAction();
            if ((srcSE != null) && (destSE != null) && (srcSE != destSE) && (!destSE.Selected))
            {
                SFCLDElement parentElement =  Selection[0];
                var preX = (int) parentElement.Location.X;
                var preY = (int) parentElement.Location.Y;
                try
                {
                    SFCLDElement AcceptorChild;
                    FindAcceptor(srcSE, destSE, out Acceptor, out AcceptorChild);
                    if (Acceptor != null && Acceptor.Accepts(parentElement))
                    {
                        CutSelectionToClipBoard(action, false);
                        PasteClipBoardElement(x, y, action);
                    }
                    Modified = true;
                    PushAction(action);
                }
                catch (Exception)
                {
                    //todo: to be checked
                    PasteClipBoardElement(preX, preY, action);
                }
                RefreshParent();
            }
        }

        public virtual void Zoom(float pMS, float pDS)
        {
            float MS = pMS;
            float DS = pDS;
            if ((MS / DS) > 4)
            {
                return;
            }
            if ((MS / DS) < (1.0 / 8.0))
            {
                return;
            }
            RefreshOff();
            if ((MS > 0) && (DS > 0))
            {
                float prevMS = MulScale;
                float prevDS = DivScale;
                int BMM = ComputeBMM((int)MS, (int)DS);
                MS = MS / BMM;
                DS = DS / BMM;
                MulScale = MS;
                DivScale = DS;
                var NewXOffset = (int)((XOffset * (MulScale * prevDS)) / ((prevMS * DivScale)));
                var NewYOffset = (int)((YOffset * (MulScale * prevDS)) / ((prevMS * DivScale)));
                UpdateScrollBars(); 
                ScrollTo(NewXOffset, NewYOffset);
                ComputeSize();
                RefreshOn();
                Refresh();
            }
        }
        public void Zoom(float zoomScale)
        {
            //     ZoomScale = zoomScale;
            Zoom(zoomScale, 1);
        }

        public float ZoomScale
        {
            get { return ParentControl.ZoomScale; }
            set { ParentControl.ZoomScale = value; }
        }

        public delegate void OnPaintDelegate(PaintEventArgs e);
        public void PrintPreview()
        {
            PrintManager.ShowPrintPreview();
        }

        public void CleanUpEditor()
        {
            
        }

        public abstract void DrawOn(Graphics Graphics);
        public abstract Size getWholePrintSize(float scale);
        public virtual void BeforePrint(bool isRefresh = false)
        {/* You can implement if you need */}

        public abstract void DrawPartialOn(Graphics Graphics, Rectangle rectangle, bool drawBgrRect, Point DrawingPositionTopLeft, float DrawScale);

        

        public abstract void refreshView();

        public abstract void StopMonitoring();
        public ulong ReadSeqNo { get; set; }

       
    }
}