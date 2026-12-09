using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.SFC
{
    [Synchronization]
    public class SFCEditor : SFCLDEditorBase
    {
        private readonly object ElementActiveStatusChangeLocker = new Object();
        private BodySFC body;
        protected MenuItem cmnuForceTransitionToBeTrue;
        protected MenuItem cmnuForceTransitionToPreviousCondition;
        protected MenuItem cmnuStepRunSwitch;

        public SFCEditor(Body body, VariableManager manager)
        {
            hint = null;
            FTransitionLineWidth = 0;
            FStepRectangleWidth = 0;
            FStepRectangleHeight = 0;
            FSpaceBetweenBranches = 0;
            FMacroStepRectangleWidth = 0;
            FMacroStepRectangleHeight = 0;
            actionBlockRectangleWidth = 0;
            actionBlockRectangleHeight = 0;
            CanRefresh = false;
            VariableManager = manager;
            variableManager.OnVariableChange +=
                OnVariableChange;
            Body = (BodySFC)body;
            BodySFC.SetEditor(this);
            Init();
            RefreshSFC(this, true);
            Enter += FocusEnterd;
            Leave += FocusLeft;

            holdingKeys = new Hashtable();
        }

        public SFCEditor(VariableManager manager)
        {
            hint = null;
            FTransitionLineWidth = 0;
            FStepRectangleWidth = 0;
            FStepRectangleHeight = 0;
            FSpaceBetweenBranches = 0;
            FMacroStepRectangleWidth = 0;
            FMacroStepRectangleHeight = 0;
            actionBlockRectangleWidth = 0;
            actionBlockRectangleHeight = 0;
            CanRefresh = false;
            VariableManager = manager;
            variableManager.OnVariableChange +=
                OnVariableChange;
            //SFC.SetElementsEditor(this);
            Init();
            RefreshSFC(this, true);
            Enter += FocusEnterd;
            Leave += FocusLeft;

            holdingKeys = new Hashtable();
        }

        public BodySFC BodySFC
        {
            get { return (BodySFC)Body; }
        }

        public override BodySFCLD Body
        {
            get { return body; }
            set
            {
                if (body != value)
                {
                    body = (BodySFC)value;
                    SFC = ((BodySFC)Body).SFC;
                    SFC.Editor = this;
                }
            }
        }

        public VariableManager ActualVariableManager
        {
            get
            {
                if (blockInstance != null)
                    return blockInstance.InstanceVariableManager;
                return VariableManager;
            }
        }

        public override SFCLDElementCollection Selection
        {
            get
            {
                var result = new SFCElementCollection();
                foreach (SFCElement elem in SFC.Elements)
                    if (elem.Selected && !(result.ElementExitsRecuresively(elem)))
                    {
                        result.Add(elem);
                    }
                return result;
            }
        }

        #region IGraphicalEditor Members

        public override void CopySelectionToClipboard()
        {
            //to clear clipboard before copying selection
            ClipBoardElement = new SFCElementCollection();
            var elemCollec = new SFCElementCollection();
            if (Selection.Count > 0)
            {
                var existings = new SFCLDElementCollection();
                var ids = new List<int>();
                foreach (SFCElement elem in Selection)
                {
                    if (elem.IsStartOrEndStep())
                        continue;

                    SFCElement copyElem = elem.CreateCopy(ids, false);
                    copyElem.Detach();
                    copyElem.Editor = this;
                    elemCollec.Add(copyElem);
                    existings.Add(copyElem);
                    ids.Add(copyElem.LocalId);
                }
                if (elemCollec.Count > 0)
                    ClipBoardElement = elemCollec;
            }
        }

        public override void UpdateScrollBars()
        {
            float newMax;
            if ((HorzScrollBar != null))
            {
                //change scrollbar positions based on offsets
                newMax = (LeftMargin + RightMargin) / 2 + SFC.ZoomedWidth - ClientRectangle.Width;
                if (SFC.Left < 0)
                    newMax = newMax + SFC.Left;
                if (newMax < 0)
                {
                    //	newMax = 0;
                }
                newMax = newMax / MulScale * DivScale;
                //    HorzScrollBar.Visible := newMax > 0;
                HorzScrollBar.Enabled = newMax > 0;
                HorzScrollBar.LargeChange = Math.Max(ClientRectangle.Width / 2, 10);
                HorzScrollBar.SmallChange = Math.Max(ClientRectangle.Width / 4, 5);
                HorzScrollBar.Minimum = 0;
                var HScrollMax = (int)(newMax + HorzScrollBar.LargeChange);
                HorzScrollBar.Maximum = Math.Abs(HScrollMax);
                if (XOffset > HorzScrollBar.Maximum)
                    xOffset = HorzScrollBar.Maximum;
                HorzScrollBar.Value = XOffset;
            }
            if ((VertScrollBar != null))
            {
                //	newMax = ((Ladder.Height+LadderTopMargin+LadderBottomMargin) * MulScale) / DivScale - (ClientRectangle.Height - 30)+100* MulScale / DivScale ;
                newMax = ((float)(TopMargin + BottomMargin)) / 2 + SFC.ZoomedHeight - (ClientRectangle.Height);
                if (SFC.Top < 0)
                    newMax = newMax + SFC.Top;
                if (newMax < 0)
                {
                    newMax = 0;
                }
                newMax = newMax / MulScale * DivScale;
                VertScrollBar.LargeChange = Math.Max(ClientRectangle.Height / 2, 10);
                VertScrollBar.SmallChange = Math.Max(ClientRectangle.Height / 4, 5);
                VertScrollBar.Enabled = newMax > 0;
                VertScrollBar.Maximum = (int)(newMax + VertScrollBar.LargeChange);
                if (YOffset > VertScrollBar.Maximum)
                    yOffset = VertScrollBar.Maximum;
                VertScrollBar.Value = YOffset;
            }
        }


        public override void DeleteSelectedElements()
        {
            SFC.DeleteSelectedElements();
            Modified = true;
            Current = null;
            RefreshSFC(this);
            FocusCurrentElement();
        }

        public override void ScrollMode()
        {
            State = GraphicalEditorState.Scroll;
        }

        public override void Paste()
        {
           
            lastClipboardActionIsCopy = true;
            State = GraphicalEditorState.Pasting;
            PasteClipBoardElement(MouseDownPos.X, MouseDownPos.Y);
        }

        public override void SelectRegionMode()
        {
            State = GraphicalEditorState.SelectRegion;
        }

        public override string Hint
        {
            get { return hint; }
            set { hint = value; }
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

        public override void SetInsertElementMode(int elemType, string elementName, string ManIdDevId)
        {
            InsertElementMode((SFCElementType)elemType);
        }

        public override bool Check(ErrorElementCollection ErrorsList)
        {
            bool result;
            RefreshOff();
            try
            {
                result = Body.Check(ErrorsList);
                //checks if there are some unused variables in this pou
                //CheckUnusedVariables(ErrorsList);
                if (result)
                {
                    Dictionary<string, string> generatedCode;
                    var SFCBody = new Position(0, 0, 0);
                    Body.Compile(variableManager.Pou, null, out generatedCode, ref SFCBody);
                }
            }
            finally
            {
                RefreshOn();
            }
            CheckState = result;
            return result;
        }

        private void CheckUnusedVariables(ErrorElementCollection list)
        {
            List<VariableBase> varList = variableManager.GetInputOutputVars();
            List<VariableBase> localVars = variableManager.GetVariablesList(VariableClass.Local, "");

            AddLocalVariablesToList(localVars, varList);
            string relatedPouName = Body.BodyName;
            foreach (VariableBase variableBase in varList)
            {
                try
                {
                    if ((variableBase.Name != "ENO") && (variableBase.Name != "ENI"))
                    {
                        bool isUsed;
                        isUsed = SearchCurrentPou(variableBase, relatedPouName);
                        if (!isUsed)
                        {
                            string errorMessage = variableBase.VarClass + " variable " + variableBase.Name + " has not been used in " + relatedPouName;
                            var er = new GraphicalErrorElement(errorMessage, Body);
                            //er.ErrorWarningType = ErrorWarningTypeEnum.Error;
                            er.ErrorWarningType = ErrorWarningTypeEnum.Warning;
                            er.Description = errorMessage;
                            list.Add(er);
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        private bool SearchCurrentPou(VariableBase variableBase, string relatedFBDName)
        {
            bool isUsed = false;
            List<SearchedProjectItem> newList =
                ProjectSearcher.Search(SearchArg.Variable, ProjectExplorer.XmlTreeNodeType.Project.Instance.Node,
                                       "\\b" + variableBase.Name + "\\b", null, null);
            foreach (SearchedProjectItem item in newList)
            {
                if (item.RelatedNode.Text == relatedFBDName)
                    isUsed = true;
            }
            return isUsed;
        }

        public override void SelectAll()
        {
            for (int Index = 0; Index <= SFC.Count - 1; Index++)
            {
                SFCLDElement le = SFC.SubElements[Index];
                if (le != null)
                    le.Select();
            }

            RefreshSFC(this, true);
        }

        public override Body BodyBase
        {
            get { return body; }
            set
            {
                if (value is BodySFC)
                    body = (BodySFC)value;
            }
        }

        public override Icon Icon
        {
            get { return IconManager.GetIcon("POUsImage.SFC.ico"); }
        }

        public override void RemoveDebuggingUI()
        {
            foreach (SFCElement element in SFC.Elements)
            {
                element.RemoveActive_Inacitve();
            }
        }

        #endregion

        #region IVariableViewer Members


        public override void refreshView()
        {
            UpdateMonitoring();
        }

        public override void StopMonitoring() //clear tags
        {
            foreach (var e in SFC.Elements)
                e.DeactivateAll();
            Refresh();
        }

        #region UserControl Area

        #endregion

        #endregion

        public override void PasteClipBoardElement(int x, int y, CompositeSFCLDAction action)
        {
            SFCElement destSE = SFCHitTest(x, y);
            if ((ClipBoardElement != null) && (destSE != null))
            {
                SFCElementCollection pasteElemCollection = ClipBoardElement;
                foreach (SFCElement pasteElement in pasteElemCollection)
                {
                    pasteElement.Editor = this;
                    pasteElement.AttachTo(_sfc, new List<int>(), new List<string>());
                    AddNonBranch(new Point(x, y), destSE, pasteElement, action);
                }
            }
        }

        private void FocusEnterd(object sender, EventArgs e)
        {
            MainManager.Instance.SetCurFocusedUndoableTo(this);
            List<VariableBase> varList = variableManager.GetInputOutputVars();
        }


        private static void AddLocalVariablesToList(IEnumerable<VariableBase> LocalVars, ICollection<VariableBase> varList)
        {
            foreach (VariableBase locVar in LocalVars)
            {
                varList.Add(locVar);
            }
        }

        /// <summary>
        /// checks if transitions use the variable
        /// </summary>
        /// <param name="variableBase"></param>
        /// <returns></returns>
        private bool SearchInTransitions(VariableBase variableBase)
        {
            bool isUsed = false;
            foreach (SFCElement elem in Body.Elements)
            {
                if (elem is SFCTransitionBlock)
                {
                    var trans = elem as SFCTransitionBlock;
                    if ((trans.Condition == variableBase.Name) || (variableBase.Name == trans.ForceVariableName))
                        isUsed = true;
                }
            }
            return isUsed;
        }

        private bool SearchVariableInThisEditor(VariableBase variableBase, string relatedSFCBodyName)
        {
            bool isUsed = false;
            List<SearchedProjectItem> newList =
                ProjectSearcher.Search(SearchArg.Variable, ProjectExplorer.XmlTreeNodeType.Project.Instance.Node,
                                       "\\b" + variableBase.Name + "\\b", null, null);
            foreach (SearchedProjectItem item in newList)
            {
                if (item.RelatedNode.Text == relatedSFCBodyName)
                {
                    isUsed = true;
                }
            }
            return isUsed;
        }

        private static void FocusLeft(object sender, EventArgs e)
        {
            MainManager.Instance.ClearCurFocusedUndoable();
        }

        public SFCElement getSFCElement(string pName)
        {
            foreach (SFCElement elem in getElements())
                if (elem.Name != null && elem.Name.ToUpper() == pName.ToUpper())
                    return elem;
            return null;
        }

        public override void OnVariableChange(object sender, VariableManagerBase.VariableChangeEventArgs e)
        {
            //TODO:
            SFCElement elem = getSFCElement(e.FieldName);
            if (elem == null)
                return;
            elem.Active = (bool)e.Newvalue;
        }

        public void UpdateMonitoring()
        {
            try
            {
                foreach (VariableBase v in blockInstance.InstanceVariableManager.ImplicitLocalVars)
                    if (v.MonitoringValue != null && v.MonitoringValueObj is StructValue)
                    {
                        var value = v.MonitoringValueObj as StructValue;
                        var activableElem = SFC.getSFCElement(v.Name) as SFCActivable;

                        if (activableElem != null && value != null)
                        {
                            activableElem.Update(value);
                            Refresh();
                        }
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void UpdateMonitoring_BACKUP()
        {
            try
            {
                foreach (VariableBase v in blockInstance.InstanceVariableManager.LinearVariables)
                    if (v.InitialValue != null && v.InitialValueObj is SimpleValue)
                    {
                        SimpleValue b = v.InitialValueObj as SimpleValue;
                        SFCElement elem;
                        elem = SFC.getSFCElement(v.Name);

                        if (elem != null && b != null)
                        {
                            bool activeStatus;
                            if (b.FValue == "0" || b.ToString().ToLower() == "false")
                                activeStatus = false;
                            else activeStatus = true;

                            ElementActiveStatusChange(v.Name, activeStatus);
                        }
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void ElementActiveStatusChange(string StepName, bool pActive)
        {
            lock (ElementActiveStatusChangeLocker)
            {
                //TODO:            
                SFCElement elem = getSFCElement(StepName);
                if (elem != null)
                {
                    elem.Active = pActive;
                }
                Refresh();
            }
        }

        public override void Init()
        {
            OldHitElement = null;
            RefreshOff();
            InitializeComponent();
            InitParameters();
            InitColors();

            RefreshOff();
            Zoom(1, 1);
            //            ((UndoManager)this.UndoManager).Disable();
            FState = GraphicalEditorState.Normal;
            //            ((UndoManager)this.UndoManager).Enable();
            RefreshOn();
            AutoAdjust();

            Loaded();
        }

        public override bool Modified
        {
            get;
            set;
        }

        public override void InitializeComponent()
        {
            BodySFC.OnRefresh += RefreshSFC;
            BodySFC.OnCreateElement += CreateElement;
            BodySFC.OnCreateStep += CreateStep;

            components = new Container();
            toolTip1 = new ToolTip(components);
            contextMenu1 = new ContextMenu();
            cmnuCut = new MenuItem();
            cmnuCopy = new MenuItem();
            cmnuPaste = new MenuItem();
            cmnuDelete = new MenuItem();
            cmnuForceTransitionToBeTrue = new MenuItem();
            cmnuForceTransitionToPreviousCondition = new MenuItem();
            cmnuStepRunSwitch = new MenuItem();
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
                                                    cmnuDelete,
                                                    cmnuForceTransitionToBeTrue,
                                                    cmnuForceTransitionToPreviousCondition,
                                                    cmnuStepRunSwitch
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
            //cmnuForceTransitionToBeTrue
            //
            cmnuForceTransitionToBeTrue.Index = 4;
            cmnuForceTransitionToBeTrue.Text = "Force to be True";
            cmnuForceTransitionToBeTrue.Click += cmnuForceTransitionToBeTrue_Click;
            //
            //cmnuForceTransitionToPreviousCondition
            //
            cmnuForceTransitionToPreviousCondition.Index = 5;
            cmnuForceTransitionToPreviousCondition.Text = "Remove Transition Force";
            cmnuForceTransitionToPreviousCondition.Click += cmnuForceTransitionToPreviousCondition_Click;
            //
            //cmnuStepRunSwitch
            //
            cmnuStepRunSwitch.Index = 6;
            cmnuStepRunSwitch.Text = "Run Step";
            cmnuStepRunSwitch.Click += cmnuStepRunSwitch_Click;

            graphics = CreateGraphics();


            SelectedList = new ArrayList();
            //ActionList = new ActionCollection();
            //SfcCompiler = new TSFCCompiler(this);


            // 
            // TSFCEditor
            // 
            ContextMenu = contextMenu1;
            Name = "TSFCEditor";
            Size = new Size(150, 130);
            SetStyle(ControlStyles.DoubleBuffer, true);
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true);


            Anchor = ((AnchorStyles.Top | AnchorStyles.Bottom)
                      | AnchorStyles.Left)
                     | AnchorStyles.Right;
            CurrentIndex = 0;
            Hint = null;
            HorzScrollBar = null;
            Location = new Point(0, 0);
            Modified = false;
            Name = "SFCEditor";
            OnChange = null;
            OnCurrentNil = null;
            OnCurrentSet = null;
            OnDeleteElement = null;
            OnRightClick = null;
            //POUName = null;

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

        public override void InitParameters()
        {
            SmallSpace = 20;
            SpaceBetweenBranches = 10;
            TransitionLineWidth = 20;
            StepRectangleWidth = 15;
            StepRectangleHeight = 25;
            MacroStepRectangleWidth = 25;
            MacroStepRectangleHeight = 35;
            PowerLineStartPos = 30;
        }

        public override void InitColors()
        {
            BackGroundColor = SystemColors.Control;
            ActiveBrushColor = Color.Yellow;
            ActiveFont = new Font("Microsoft Sans Serif", 10F);
            ActivePenColor = Color.Red;
            HighlightBrushColor = Color.DeepSkyBlue;
            HighlightFont = new Font("Microsoft Sans Serif", 10F);
            HighlightPenColor = Color.Blue;
            NormalBrushColor = Color.LightBlue;
            NormalFont = new Font("Microsoft Sans Serif", 10F);
            NormalPenColor = Color.Black;
            OutlineBrushColor = Color.FromArgb(140, 0, 191, 255);
            OutlineFont = new Font("Microsoft Sans Serif", 10F);
            OutlinePenColor = Color.Blue;
            OutlineTransparency = 140;
            ShadowBrushColor = Color.FromArgb(140, 200, 200, 200);
            SFCBackGroundColor = Color.White;


            NormalPenColor = Color.Black;
            HighlightPenColor = Color.Black;
            OutlinePenColor = HighlightPenColor;
            ActivePenColor = Color.Red;
            ErrorPenColor = Color.Black;
            HighlightErrorPenColor = Color.Blue;

            NormalBrushColor = Color.LightBlue;
            HighlightBrushColor = Color.DeepSkyBlue;
            OutlineBrushColor = HighlightBrushColor;
            ActiveBrushColor = Color.Yellow;
            SFCBackGroundColor = Color.White;
            BackGroundColor = SystemColors.Control;
            ErrorBrushColor = Color.Red;
            HighlightErrorBrushColor = Color.Yellow;

            OutlineTransparency = 140;

            normalFont = new Font(Font.Name, 10, Font.Style);
            highlightFont = normalFont;
            outlineFont = highlightFont;
            activeFont = highlightFont;
            errorFont = HighlightFont;
        }


        public override void CutSelectionToClipBoard(CompositeSFCLDAction action, bool doRefresh)
        {
            ClipBoardElement = new SFCElementCollection();
            if (ReadOnly || Selection.Count == 0)
                return;

            var copied = new SFCElementCollection();
            for (int i = Selection.Count - 1; i >= 0; i--)
            {
                var sfcElement = (SFCElement)Selection[i];
                if (sfcElement.IsStartOrEndStep())
                    continue;
                copied.Add(sfcElement.DoCreateExactCopy());

                if ((sfcElement.Father != null) && (sfcElement.Father.CanDelete(sfcElement)))
                {
                    if (OnDeleteElement != null)
                    {
                        OnDeleteElement(this, sfcElement);
                    }
                    sfcElement.Father.DeleteAt(sfcElement.Father.IndexOf(sfcElement), action);
                    if (doRefresh)
                    {
                        Modified = true;
                        RefreshSFC(this);
                    }
                }
            }
            ClipBoardElement = copied;

        }


        public override void AutoAdjust()
        {
            SetDrawMode(TDrawMode.Normal);
            SmallSpace = (int)(BeforeZoomTextWidth("---") / 2 * 2);
            SpaceBetweenBranches = (int)(BeforeZoomTextWidth("--") / 2 * 2);
            TransitionLineWidth = (int)(BeforeZoomTextWidth("----") / 2 * 2);
            StepRectangleWidth = (int)(BeforeZoomTextWidth("--------") / 2 * 2);
            StepRectangleHeight = (int)(2 * BeforeZoomTextHeight("|"));
            ActionBlockRectangleWidth = (int)(BeforeZoomTextWidth("------------") / 2 * 2);
            ActionBlockRectangleHeight = (int)(BeforeZoomTextHeight("|"));
            MacroStepRectangleWidth = (int)(BeforeZoomTextWidth("-------------") / 2 * 2);
            MacroStepRectangleHeight = (int)(4 * BeforeZoomTextHeight("|"));
            LeftMargin = 10;
            /*SFCTopMargin      = (int)(TextWidth("----") / 2 * 2);
            SFCBottomMargin   = SFCTopMargin;*/
            PowerLineStartPos =
                (int)(BeforeZoomTextHeight("A") + SmallSpace + Math.Max(TransitionLineWidth, StepRectangleHeight) / 2);
            LeftMargin = 50;
            TopMargin = 50; // ke
            Zoom(1, 1);
        }

        public void RefreshSFC(object sender, bool pComputeSize)
        {
            if (CanRefresh)
            {
                if (pComputeSize)
                    SFC.ComputeSize();
                UpdateScrollBars();
                Refresh();
            }
        }

        public void RefreshSFC()
        {
            RefreshSFC(null);
        }

        public void RefreshSFC(object sender)
        {
            if (CanRefresh)
            {
                try
                {
                    SFC.ComputeSize();
                    UpdateScrollBars();
                    Refresh();
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
        }

        public override SFCLDElement HitTest(int x, int y)
        {
            x = (int)((x) * DivScale / MulScale + XOffset);
            y = (int)((y) * DivScale / MulScale + YOffset);
            return SFC.HitTest(x, y);
        }

        internal SFCElement SFCHitTest(int x, int y)
        {
            return (SFCElement)HitTest(x, y);
        }

        public override void SelectXY(int x, int y)
        {
            SFCElement tmpLE = SFCHitTest(x, y);
            if (tmpLE != null)
            {
                tmpLE.Select();
            }
        }

        public override void SelectRegion(int Zoomedx1, int Zoomedy1, int Zoomedx2, int Zoomedy2)
        {
            SFC.SelectRegion(Zoomedx1, Zoomedy1, Zoomedx2, Zoomedy2);
        }


        public void ElementWasDeSelected(SFCElement Sender)
        {
            int Index = SelectedList.IndexOf(Sender);
            if ((Index >= 0) && (Index < SelectedList.Count))
            {
                DeleteFromSelectedList(Index);
            }
            if (PropertyGrid != null)
                PropertyGrid.SelectedObjects = SelectedList.ToArray();
        }

        public void ElementWasSelected(SFCElement Sender)
        {
            SelectedList.Add(Sender);
            Current = SelectedCount > 1 ? null : Sender;
            base.Refresh();
            //RefreshSFC(this);
            if (PropertyGrid != null)
                PropertyGrid.SelectedObjects = SelectedList.ToArray();
        }

        public override void DeleteFromSelectedList(int Index)
        {
            SelectedList.RemoveAt(Index);
            //FSelectedList.Pack;
            //FSelectedList.Capacity = FSelectedList.Count;
        }

        public void GotoDown()
        {
            if (Current != null)
                if (Current.Count > 0)
                {
                    Current = (SFCElement)Current.Current;
                }
        }

        public void GoToNext()
        {
            if (Current != null)
                if (Current.Father != null)
                {
                    Current.Father.GoToIndex(Current.Father.IndexOf(Current));
                    Current.Father.GoToNext();
                    Current = (SFCElement)Current.Father.Current;
                }
        }

        public void GotoPrev()
        {
            if (Current != null)
                if (Current.Father != null)
                {
                    Current.Father.GoToIndex(Current.Father.IndexOf(Current));
                    Current.Father.GoToPrev();
                    Current = (SFCElement)Current.Father.Current;
                }
        }

        public void GotoUp()
        {
            if (Current != null)
                if (Current.Father != null)
                {
                    Current = (SFCElement)Current.Father;
                }
        }

        public SFCBranch BranchOf(SFCElement SFCE)
        {
            var Result = SFCE;
            while ((Result != null) && !(Result is SFCBranch))
            {
                Result = (SFCElement)Result.Father;
            }
            return Result != null ? (SFCBranch)Result : null;
        }

        public void SelectLeft()
        {
            SFCElement tmpCurrent;
            SFCBranch tmpBranch = null;
            if (Current == null)
            {
                return;
            }
            if (Current is SFCActionBlock)
            {
                tmpCurrent = (SFCElement)Current.Father;
            }
            else
            {
                tmpCurrent = Current;
                int tmpIndex;
                do
                {
                    tmpBranch = BranchOf(tmpCurrent);
                    if ((tmpBranch == null) || (tmpBranch.Father == null))
                    {
                        return;
                    }
                    tmpIndex = tmpBranch.Father.IndexOf(tmpBranch);
                    if (tmpIndex < 0)
                    {
                        return;
                    }
                    if (tmpIndex == 0)
                    {
                        tmpCurrent = (SFCElement)tmpBranch.Father;
                    }
                } while (!(tmpIndex > 0));
                tmpBranch = ((SFCBranch)tmpBranch.Father.SubElements[tmpIndex - 1]);
                tmpCurrent =
                    (SFCElement)tmpBranch.HitTest(tmpBranch.Left + tmpBranch.Width - PowerLineStartPos,
                                                   Current.Top + Current.Height / 2);
            }
            if (tmpCurrent != null)
            {
                if ((tmpCurrent is SFC) || (tmpCurrent is SFCBranch) || (tmpCurrent is SFCOR) ||
                    (tmpCurrent is SFCAND))
                {
                    if (tmpBranch != null) tmpCurrent = tmpBranch.HitTestY(Current.Top + Current.Height / 2);
                }
                if ((tmpCurrent is SFCBranch) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (SFCElement)tmpCurrent.SubElements[0];
                }
                if (((tmpCurrent is SFCOR) || (tmpCurrent is SFCOR)) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (SFCElement)tmpCurrent.SubElements[0];
                }
                BodySFC.DeselectAll();
                Current = tmpCurrent;
                Current.Select();
                FocusCurrentElement();
            }
        }

        public void SelectRight()
        {
            SFCBranch tmpBranch;
            int tmpIndex;
            if (Current == null)
            {
                return;
            }
            SFCElement tmpCurrent = Current;
            do
            {
                tmpBranch = BranchOf(tmpCurrent);
                if ((tmpBranch == null) || (tmpBranch.Father == null))
                {
                    return;
                }
                tmpIndex = tmpBranch.Father.IndexOf(tmpBranch);
                if (tmpIndex < 0)
                {
                    return;
                }
                if (tmpIndex == tmpBranch.Father.Count - 1)
                {
                    tmpCurrent = (SFCElement)tmpBranch.Father;
                }
            } while (!(tmpIndex < tmpBranch.Father.Count - 1));
            tmpBranch = ((SFCBranch)tmpBranch.Father.SubElements[tmpIndex + 1]);
            tmpCurrent =
                (SFCElement)tmpBranch.HitTest(tmpBranch.Left + tmpBranch.Width - PowerLineStartPos, Current.Top + Current.Height / 2);
            if (tmpCurrent != null)
            {
                if ((tmpCurrent is SFC) || (tmpCurrent is SFCBranch) || (tmpCurrent is SFCOR) ||
                    (tmpCurrent is SFCAND))
                {
                    tmpCurrent = tmpBranch.HitTestY(Current.Top + Current.Height / 2);
                }
                if ((tmpCurrent is SFCBranch) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (SFCElement)tmpCurrent.SubElements[0];
                }
                if (((tmpCurrent is SFCOR) || (tmpCurrent is SFCOR)) && (tmpCurrent.Count != 0))
                {
                    tmpCurrent = (SFCElement)tmpCurrent.SubElements[0];
                }
                BodySFC.DeselectAll();
                Current = tmpCurrent;
                Current.Select();
                FocusCurrentElement();
            }
        }

        public void ScrollHorizontal(int NewXOffset)
        {
            ScrollTo(NewXOffset, YOffset);
        }

        public new void VerticalScroll(int NewYOffset)
        {
            ScrollTo(XOffset, NewYOffset);
        }


        public override void JumpToEnd()
        {
            ScrollTo(XOffset, (int)(SFC.Height * MulScale / DivScale));
        }

        public override void JumpToRightMargin()
        {
            ScrollTo((int)(SFC.Width * MulScale / DivScale), YOffset);
        }

        public void NewSFC()
        {
            BodySFC.DeselectAll();
            SFC.Editor = this;
            RefreshOn();
            RefreshSFC(this);
        }

        public override void AddNonBranchByMouse(int X, int Y)
        {
            SFCElement NewElement;
            var tmpCurrent = SFCHitTest(X, Y);
            if (tmpCurrent == null)
                return;
            switch (InsertElementType)
            {
                case SFCElementType.Transition:
                    NewElement = BodySFC.CreateTransition();
                    break;
                case SFCElementType.Step:
                    NewElement = BodySFC.CreateStep(TStepType.MedianStep);
                    break;
                case SFCElementType.ActionBlock:
                    NewElement = BodySFC.CreateActionBlock();
                    break;
                case SFCElementType.MacroStep:
                    NewElement = BodySFC.CreateMacroStep();
                    break;
                case SFCElementType.Jump:
                    NewElement = BodySFC.CreateJump();
                    var aTrans = BodySFC.CreateTransition();
                    NewElement.Add(aTrans, false);
                    aTrans = BodySFC.CreateTransition();
                    NewElement.Add(aTrans, false);
                    break;
                case SFCElementType.Loop:
                    NewElement = BodySFC.CreateLoop();
                    var aBranch = BodySFC.CreateBranch();
                    NewElement.Add(aBranch, false);
                    aTrans = BodySFC.CreateTransition();
                    aTrans.Variable = "T1";
                    NewElement.Add(aTrans, false);
                    aTrans = BodySFC.CreateTransition();
                    aTrans.Variable = "T2";
                    NewElement.Add(aTrans, false);
                    break;
                case SFCElementType.Comment:
                    NewElement = BodySFC.CreateComment();
                    break;
                default:
                    return;
            }
            AddNonBranch(new Point(X, Y), tmpCurrent, NewElement, true);
            NewElement.AttachTo(SFC, AttachType.None);
            //if(NewElement is SFCTransitionBlock)
            //{
            //    BodySFC.CreateRelatedLocalVariable(NewElement as SFCTransitionBlock);
            //}
        }

        public override void AddNonBranch(Point position, SFCLDElement destElement, SFCLDElement newElement,
                                CompositeSFCLDAction composite)
        {
            bool added = destElement.AddChild(newElement, position, composite);
            if (added)
            {
                BodySFC.DeselectAll();
                newElement.Select();
                RefreshSFC();
            }
            AddActionForSubElems(newElement, composite);
        }

        public override void AddBranchByMouse(int X, int Y)
        {
            SFCElement tmpCurrent = SFCHitTest(X, Y);
            if (tmpCurrent == null)
                return;
            SFCElement newElem = null;
            SFCElement newBranch = null;
            if (InsertElementType == SFCElementType.ORBranch)
            {
                newBranch = BodySFC.CreateORBranch();
                newElem = body.CreateOR();
            }
            else if (InsertElementType == SFCElementType.ANDBranch)
            {
                newBranch = BodySFC.CreateANDBranch();
                newElem = BodySFC.CreateAND();
            }
            if (newElem != null && newBranch != null)
                AddBranch(newElem, newBranch, new Point(X, Y), tmpCurrent);
        }

        public override void AddBranch(SFCLDElement andOr, SFCLDElement branch, Point position, SFCLDElement destElement)
        {
            bool added = destElement.AddBranchChild(andOr, branch, -1, position);
            if (added)
            {
                BodySFC.DeselectAll();
                andOr.Select();
                branch.Select();
                RefreshSFC();
            }
        }

        public override void RefreshParent()
        {
            RefreshSFC(this);
        }

        internal static string ArrangeLines(string AString)
        {
            return AString != "" ? "\r\n" + AString : "";
        }

        public void InsertElementMode(SFCElementType let)
        {
            UpdateCursorInInsertMode(let);
            InsertElementType = let;
            State = GraphicalEditorState.Insert;
        }

        public override void NormalMode()
        {
            /*this.Parent.*/
            Cursor = Cursors.Default;
            State = GraphicalEditorState.Normal;
        }

        public override void FocusCurrentElement()
        {
            var viw =
                new Rectangle((int)(xOffset * MulScale / DivScale), (int)(yOffset * MulScale / DivScale),
                              ClientSize.Width, ClientSize.Height);
            if (Current != null)
            {
                var itm =
                    new Rectangle(Current.ZoomedLeft, Current.ZoomedTop, Current.ZoomedWidth, Current.ZoomedHeight);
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
            ScrollTo((int)(viw.Left * DivScale / MulScale), (int)(viw.Top * DivScale / MulScale));
        }

        public void AddAttribute(
            /*ke temp TXMLDocumentManager XMLDocumentManager, IXMLDOMElement Father, TSFCElement Element, string Attribute, string AttributeValue, string Name, string Text */)
        {
            /*ke temp            IXMLDOMElement Node = null;
                        int I = 0;
                        XMLDocumentManager.AddAttribute(Node, Attribute, AttributeValue);
            ke temp*/
        }

        private static void FindStepsIn(SFCElement Father, ArrayList Items)
        {
            if (Father is SFCStep)
            {
                Items.Add(Father.Variable);
            }
            for (int I = 0; I <= Father.Count - 1; I++)
            {
                FindStepsIn((SFCElement)Father.SubElements[I], Items);
            }
        }

        public void FillStepComboBox(ComboBox AComboBox)
        {
            var ar = new ArrayList();
            for (int i = 0; i <= AComboBox.Items.Count; i++)
            {
                ar.Add(AComboBox.Items[i]);
            }
            FindStepsIn(SFC, ar);
        }

        public void FillStepStringList(ArrayList AStringList)
        {
            FindStepsIn(SFC, AStringList);
        }

        public override void DeActivateAll()
        {
            throw new NotImplementedException();
        }

        public void DeactivateAll()
        {
            SFC.DeActivate();
        }


        public void sizeChanged()
        {
            ScrollTo(XOffset, YOffset); //adjust scrollbar positions based on new size
        }


        protected override void cmnuCopy_Click(object sender, EventArgs e)
        {
            lastClipboardActionIsCopy = true;
            CopySelectionToClipboard();
        }


        public override void cmnuDelete_Click(object sender, EventArgs e)
        {
            DeleteSelectedElements();
        }

        public void cmnuForceTransitionToBeTrue_Click(object sender, EventArgs e)
        {
            try
            {
                if ((SelectedList.Count != 1) ||
                    (SelectedList.Count != 0 && !(SelectedList[0] is SFCTransitionBlock)))
                    return;
                //if only one transition is selected
                //sets the value of corresponding local variable
                VariableBase var = ActualVariableManager.ImplicitLocalVars.GetVar(((SFCTransitionBlock)SelectedList[0]).
                                                                                      ForceVariableName);
                string newVal = "True";
                lock (var)
                {
                    var.InitialValue = newVal;
                    var.Modified = true;
                    //var.VariableManager.Container = BlockInstance;
                    //MonitorManager.Instance.WriteVariable(var, newVal, BlockInstance.RelatedBlock);
                    var.InitialValue = newVal;
                    var err = "";
                   
                }
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
            }
        }

        public void cmnuForceTransitionToPreviousCondition_Click(object sender, EventArgs e)
        {
            string newVal = "False";
            try
            {
                if ((SelectedList.Count != 1) ||
                    (SelectedList.Count != 0 && !(SelectedList[0] is SFCTransitionBlock)))
                    return;
                //if only one transition is selected
                //resets the value of corresponding local variable
                VariableBase var = ActualVariableManager.ImplicitLocalVars.GetVar(((SFCTransitionBlock)SelectedList[0]).ForceVariableName);
                lock (var)
                {
                    var.InitialValue = newVal;
                    var.Modified = true;
                    //var.VariableManager.Container = BlockInstance;
                    //MonitorManager.Instance.WriteVariable(var, newVal, BlockInstance.RelatedBlock);
                    var.InitialValue = newVal;
                    var err = "";
                   
                }
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
            }
        }

        public void cmnuStepRunSwitch_Click(object sender, EventArgs e)
        {
            try
            {
                VariableBase var = ActualVariableManager.ImplicitLocalVars.GetVar("STEP_RUN_SWITCH");

                string newVal = "True";
                //if only one step is selected
                //sets the value of related local variable
                lock (var)
                {
                    var.InitialValue = newVal;
                    var.Modified = true;
                    //var.VariableManager.Container = BlockInstance;
                    //MonitorManager.Instance.WriteVariable(var, newVal, BlockInstance.RelatedBlock);
                    var.InitialValue = newVal;
                    var err = "";
                    
                }
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
            }
        }

        protected override void contextMenu1_Popup(object sender, EventArgs e)
        {

           
                cmnuForceTransitionToPreviousCondition.Visible = false;
           
            
            
                cmnuForceTransitionToBeTrue.Visible = false;
            
            
                cmnuStepRunSwitch.Visible = false;
           
            cmnuCopy.Visible = SelectedCount > 0;
            cmnuCut.Visible = SelectedCount > 0;
            cmnuDelete.Visible = SelectedCount > 0;
            cmnuPaste.Visible = ClipBoardElement != null;
        }


        public void UpdateCursorInInsertMode(SFCElementType sfcElemType)
        {
            switch (sfcElemType)
            {
                case SFCElementType.Comment:
                    Cursor = IconManager.GetCursor("SFCEditor.comment.cur");

                    break;

                case SFCElementType.Step:
                    Cursor = IconManager.GetCursor("SFCEditor.step.cur");
                    break;

                case SFCElementType.Loop:
                    Cursor = IconManager.GetCursor("SFCEditor.Loop.cur");
                    break;

                case SFCElementType.Jump:
                    Cursor = IconManager.GetCursor("SFCEditor.jump_new.cur");
                    break;

                case SFCElementType.ANDBranch:
                    Cursor = IconManager.GetCursor("SFCEditor.and.cur");
                    break;

                case SFCElementType.ActionBlock:

                    Cursor = IconManager.GetCursor("SFCEditor.actionBlock.cur");

                    break;

                case SFCElementType.ORBranch:
                    Cursor = IconManager.GetCursor("SFCEditor.or.cur");

                    break;

                case SFCElementType.Transition:
                    Cursor = IconManager.GetCursor("SFCEditor.transition.cur");

                    break;

                case SFCElementType.MacroStep:
                    Cursor = IconManager.GetCursor("SFCEditor.macrostep.cur");
                    break;

                case SFCElementType.None:
                    Cursor = Cursors.Default;
                    break;
            }
        }

        public override void SetInsertElementMode(string elementName)
        {
            throw new NotImplementedException();
        }

        public override void CreateElement(object sender)
        {
            ((SFCElement)sender).Editor = this;
        }

        public void CreateStep(object sender)
        {
        }

        private List<SFCElement> getElements()
        {
            List<SFCElement> collec;
            collec = SFC.getElements();
            return collec;
        }

        public override IEnumerator GetEnumerator()
        {
            return getElements().GetEnumerator();
        }

        public SFCElement getElement(SourceCodeLocation generatedCodeSTLocation)
        {
            //foreach (TSFCElement sfcElem in this)
            //    if (sfcElem.GeneratedSTCodeLocation.IsInside(generatedCodeSTLocation))
            //    {
            //        return fbdElem;
            //    }
            return null;
        }

        public void SetCurrentNode(GraphicalElementLocation generatedCodeLocation)
        {
            //SourceCodeLocation stCodeLoc = this.BodyBase.GeneratedCodeLocation2EditorCodeLocation(generatedCodeLocation);
            //TSFCElement elem = getElement(stCodeLoc);
            //toSetCurrentNodeID = elem.LocalId;
        }

        #region UndoRedo

        public override void Undo()
        {
            if (UndoManager != null)
            {
                RefreshOff();
                Enabled = false;
                ((UndoRedoStack)UndoManager).Undo();
                Enabled = true;
                RefreshOn();
                RefreshSFC(this);
                ComputeSize();
                Refresh();
            }
        }

        public override void Redo()
        {
            if (UndoManager != null)
            {
                RefreshOff();
                Enabled = false;
                ((UndoRedoStack)UndoManager).Redo();
                Enabled = true;
                RefreshOn();
                RefreshSFC(this);
                ComputeSize();
                Refresh();
            }
        }

        public override void ResetVersion(IVersion version)
        {
            if (version is FullVersion)
                body.FullVersion = (FullVersion)version;
        }

        public override IVersion GetInitialVersion()
        {
            return body.FullVersion;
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

        #endregion

        #region Graphics Methods

        private SizeF _ShadowSize = new SizeF(3, 3);

        public override SizeF ShadowSize
        {
            get { return new SizeF(_ShadowSize.Width * MulScale / DivScale, _ShadowSize.Height * MulScale / DivScale); }
        }

        public override void DrawEllipse(int x1, int y1, int x2, int y2)
        {
            DrawEllipse(x1, y1, x2, y2, currentBrush.Color);
        }

        public void DrawEllipse(int x1, int y1, int x2, int y2, Color drawColor)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            Brush drawBrush;
            drawBrush = new SolidBrush(drawColor);
            graphics.FillEllipse(drawBrush,
                                 new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale),
                                               (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
            graphics.DrawEllipse(currentPen,
                                 new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale),
                                               (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
        }

        public void DrawRoundEllipse(int x1, int y1, int x2, int y2)
        {
            DrawRoundEllipse(false, x1, y1, x2, y2);
        }

        public void DrawRoundEllipse(bool DrawShadow, int x1, int y1, int x2, int y2)
        {
            DrawRoundEllipse(DrawShadow, x1, y1, x2, y2, currentBrush.Color);
        }

        public void DrawRoundEllipse(bool DrawShadow, int x1, int y1, int x2, int y2, Color drawColor)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;
            Brush drawBrush;
            drawBrush =
                new LinearGradientBrush(new PointF(Math.Min(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale),
                                        new PointF(Math.Max(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale),
                                        drawColor, ContentBrushColor);
            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSize.Width, ShadowSize.Height);
                Rectangle shadowrect =
                    new Rectangle((int)(x1 * MulScale / DivScale), (int)(y1 * MulScale / DivScale),
                                  (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale));
                graphics.FillEllipse(ShadowBrush, shadowrect); // GetShadowBrush(view), path);
                //graphics.DrawEllipse(new Pen(drawBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);

                graphics.TranslateTransform(-ShadowSize.Width, -ShadowSize.Height);
            }
            graphics.FillEllipse(drawBrush,
                                 new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale),
                                               (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
            graphics.DrawEllipse(currentPen,
                                 new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale),
                                               (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
        }

        public void DrawLeftArrow(bool DrawShadow, int x1, int y1, int x2, int y2)
        {
            DrawLeftArrow(DrawShadow, x1, y1, x2, y2, currentBrush.Color);
        }

        public void DrawLeftArrow(bool DrawShadow, int x1, int y1, int x2, int y2, Color drawColor)
        {
            x1 -= XOffset; // to make it synchronized with current Scroll
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;

            RectangleF rect =
                new RectangleF(new PointF(x1 * ZoomScale / DivScale, y1 * ZoomScale / DivScale),
                               new SizeF((x2 - x1) * ZoomScale / DivScale, (y2 - y1) * ZoomScale / DivScale));
            Brush drawBrush;
            /*      5
                    |\
             0------6 \
             |         4
             1------2 /
                    |/
                    3
             */
            PointF p0 = new PointF(rect.Left, rect.Top + rect.Height / 4);
            PointF p1 = new PointF(rect.Left, rect.Top + rect.Height * 3 / 4);
            PointF p2 = new PointF(rect.Left + rect.Width * 3 / 4, p1.Y);
            PointF p3 = new PointF(p2.X, rect.Bottom);
            PointF p4 = new PointF(rect.Right, rect.Top + rect.Height / 2);
            PointF p5 = new PointF(rect.Left + rect.Width * 3 / 4, rect.Top);
            PointF p6 = new PointF(p5.X, rect.Top + rect.Height / 4);
            GraphicsPath path = new GraphicsPath();
            path.AddLine(p0, p1);
            path.AddLine(p1, p2);
            path.AddLine(p2, p3);
            path.AddLine(p3, p4);
            path.AddLine(p4, p5);
            path.AddLine(p5, p6);
            path.AddLine(p6, p0);

            drawBrush = new SolidBrush(drawColor);
            //new LinearGradientBrush(new PointF(Math.Min(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale), new PointF(Math.Max(x1, x2) * MulScale / DivScale, y1 * MulScale / DivScale), currentBrush.Color, this.ContentBrushColor);
            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSize.Width, ShadowSize.Height);
                if (currentPen != null)
                {
                    //					graphics.DrawEllipse(new Pen(drawBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);
                }
                graphics.TranslateTransform(-ShadowSize.Width, -ShadowSize.Height);
            }
            // path.CloseAllFigures();
            graphics.FillPath(drawBrush, path);
            //            graphics.DrawEllipse(currentPen, new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale), (int)((x2 - x1) * MulScale / DivScale), (int)((y2 - y1) * MulScale / DivScale)));
        }

        public void DrawRectangle(SolidBrush brush, float x1, float y1, float x2, float y2)
        {
            //			Console.Out.WriteLine("X1 = " + x1);
            //			Console.Out.WriteLine("Y1 = " + y1);
            //			Console.Out.WriteLine("X2 = " + x2);
            //			Console.Out.WriteLine("Y2 = " + y2);
            //			Console.Out.WriteLine("**********************************************************");
            x1 -= XOffset;
            y1 -= YOffset;
            x2 -= XOffset;
            y2 -= YOffset;

            Rectangle rect =
                new Rectangle((int)((x1 * MulScale) / DivScale), (int)((y1 * MulScale) / DivScale),
                              (int)(((x2 - x1) * MulScale) / DivScale), (int)(((y2 - y1) * MulScale) / DivScale));
            graphics.FillRectangle(brush, rect);
            graphics.DrawRectangle(currentPen, rect);
        }


        public void DrawRoundRctangle(bool DrawShadow, float x1, float y1, float x2, float y2)
        {
            DrawRoundRectangle(currentBrush, DrawShadow, x1, y1, x2, y2);
        }


        public override void DrawRoundPolygon(int NPoints, Point[] Points)
        {
            PointF[] points = new PointF[Points.GetLength(0)];
            int w = 0;
            foreach (Point p in Points)
            {
                points[w] = new PointF(p.X, p.Y);
                w++;
            }
            DrawRoundPolygon(NPoints, points);
        }

        public void DrawRoundPolygon(bool DrawShadow, int NPoints, Point[] Points)
        {
            PointF[] points = new PointF[Points.GetLength(0)];
            int w = 0;
            foreach (Point p in Points)
            {
                points[w] = new PointF(p.X, p.Y);
                w++;
            }
            DrawRoundPolygon(DrawShadow, NPoints, points);
        }


        public void DrawRoundPolygon(bool DrawShadow, int NPoints, PointF[] Points)
        {
            float minX = Points[0].X;
            float minY = Points[0].Y;
            float maxX = Points[0].X;
            float maxY = Points[0].Y;
            PointF[] tmpPoints = new PointF[NPoints];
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
            minX = ((minX - XOffset) * MulScale) / DivScale;
            minY = ((minY - XOffset) * MulScale) / DivScale;
            maxX = ((maxX - XOffset) * MulScale) / DivScale;
            Brush drawBrush =
                new LinearGradientBrush(new PointF(minX, minY), new PointF(maxX, minY), currentBrush.Color,
                                        ContentBrushColor);
            for (int Index = 0; Index <= NPoints - 1; Index++)
            {
                tmpPoints[Index].X = (int)(((tmpPoints[Index].X - XOffset) * MulScale) / DivScale);
                tmpPoints[Index].Y = (int)(((tmpPoints[Index].Y - YOffset) * MulScale) / DivScale);
            }
            if (DrawShadow)
            {
                graphics.TranslateTransform(ShadowSize.Width, ShadowSize.Height);
                graphics.FillPolygon(ShadowBrush, tmpPoints);
                //	graphics.DrawPolygon(currentPen, tmpPoints);
                //					graphics.DrawPath(new Pen(drawBrush) /*GetShadowPen(view, this.Pen.Width)*/, path);
                graphics.TranslateTransform(-ShadowSize.Width, -ShadowSize.Height);
            }
            graphics.FillPolygon(drawBrush, tmpPoints);
            graphics.DrawPolygon(currentPen, tmpPoints);
        }


        internal void DrawFill(float x1, float y1, float x2, float y2)
        {
            DrawFill(currentBrush,
                     x1,
                     y1,
                     x2,
                     y2);
        }


        internal void DrawFill(Brush brush, Rectangle rect)
        {
            DrawFill(brush,
                     rect.Left,
                     rect.Top,
                     rect.Right,
                     rect.Bottom);
        }


        public override void DrawText(float x, float y, string str)
        {
            x -= XOffset;
            y -= YOffset;
            //float tmpFontSize = currentFont.Size;
            Font tmpFont = new Font(currentFont.Name, (currentFont.Size * MulScale) / DivScale, currentFont.Style);
            graphics.DrawString(str, /*currentFont*/tmpFont, currentPen.Brush, (x * MulScale) / DivScale,
                                (y * MulScale) / DivScale);
        }

        public override void DrawPolygon(int NPoints, Point[] Points)
        {
            for (int Index = 0; Index <= NPoints - 1; Index++)
            {
                Points[Index].X = (int)(((Points[Index].X - XOffset) * MulScale) / DivScale);
                Points[Index].Y = (int)(((Points[Index].Y - YOffset) * MulScale) / DivScale);
            }
            graphics.FillPolygon(currentBrush, Points);
            graphics.DrawPolygon(currentPen, Points);
        }


        public float TextWidth(string str)
        {
            return TextSize(str).Width;
        }

        public float TextHeight(string str)
        {
            return TextSize(str).Height;
        }

        #endregion

        #region Property Methods

        public override bool GetBof()
        {
            return SFC.Bof;
            //return CurrentIndex <= 0;
        }

        public override bool GetEof()
        {
            return SFC.Bof;
            //return (CurrentIndex >= (Count - 1));
        }


        public void SetSpaceBetweenBranches(int Value)
        {
            if (Value >= 0)
            {
                FSpaceBetweenBranches = Value;
            }
        }

        public void SetTransitionLineWidth(int Value)
        {
            if (Value > 0)
            {
                FTransitionLineWidth = Value;
            }
        }

        public void SetStepRectangleHeight(int Value)
        {
            if (Value > 0)
            {
                FStepRectangleHeight = Value;
            }
        }

        public void SetStepRectangleWidth(int Value)
        {
            if (Value > 0)
            {
                FStepRectangleWidth = Value;
            }
        }

        public void SetActionBlockRectangleHeight(int Value)
        {
            actionBlockRectangleHeight = Value;
        }

        public void SetActionBlockRectangleWidth(int Value)
        {
            actionBlockRectangleWidth = Value;
        }

        public void SetMacroStepRectangleHeight(int Value)
        {
            if (Value > 0)
            {
                FMacroStepRectangleHeight = Value;
            }
        }

        public void SetMacroStepRectangleWidth(int Value)
        {
            if (Value > 0)
            {
                FMacroStepRectangleWidth = Value;
            }
        }

        public void SetNormalFillColor(Color Value)
        {
            //			FNormalFillColor = Value;
        }

        public void SetNormalGraphicColor(Color Value)
        {
            //			FNormalGraphicColor = Value;
        }

        public void SetNormalTextBackColor(Color Value)
        {
            //			FNormalTextBackColor = Value;
        }

        public void SetNormalTextColor(Color Value)
        {
            //			FNormalTextColor = Value;
        }

        public override void SetState(GraphicalEditorState Value)
        {
            FState = Value;
            switch (FState)
            {
                case GraphicalEditorState.Insert:
                    //this.Cursor = new Cursor("D:\\" + InsertElementType.ToString() + ".cur");
                    break;
                default:
                    Cursor = Cursors.Arrow;
                    break;
            }
        }

        public void SetModified(bool Value)
        {
            if (OnChange != null)
            {
                OnChange(this);
            }
            Modified = Value;
        }

        public void SetSFCElementType(SFCElementType Value)
        {
            FInsertElementType = Value;
        }

        public SFCElement GetSelectedElement(int Index)
        {
            return (SFCElement)SelectedList[Index];
        }

        public SFCElementType GetCurrentElementType()
        {
            SFCElementType result;
            if (Current == null)
                result = SFCElementType.None;
            else if (Current is SFC)
                result = SFCElementType.SFC;
            else if ((Current is SFCORBranch) || (Current is SFCOR))
                result = SFCElementType.ORBranch;
            else if ((Current is SFCANDBranch) || (Current is SFCAND))
                result = SFCElementType.ANDBranch;
            else if (Current is SFCBranch)
                result = SFCElementType.Branch;
            else if (Current is SFCStep)
                result = SFCElementType.Step;
            else if (Current is SFCActionBlock)
                result = SFCElementType.ActionBlock;
            else if (Current is SFCMacroStep)
                result = SFCElementType.MacroStep;
            else if (Current is SFCTransitionBlock)
                result = SFCElementType.Transition;
            else if (Current is SFCJump)
                result = SFCElementType.Jump;
            else if (Current is SFCLoop)
                result = SFCElementType.Loop;
            else if (Current is SFCComment)
                result = SFCElementType.Comment;
            else
                result = SFCElementType.None;
            return result;
        }

        #endregion

        #region Properties

        private SFC _sfc;

        private SFCElementType InsertElementType
        {
            get { return FInsertElementType; }
            set { SetSFCElementType(value); }
        }


        internal SFCElement Current
        {
            get { return BodySFC.Current; }
            set { BodySFC.Current = (value); }
        }

        public override ArrayList SelectedList
        {
            get { return BodySFC.SelectedList; }
            set { BodySFC.SelectedList = value; }
        }

        public override ISFCLDController ParentControl
        {
            get { return SFC; }
            set
            {
                if (value is SFC)
                    SFC = (SFC)value;
            }
        }


        private static SFCElementCollection ClipBoardElement
        {
            get
            {
                IDataObject dataObj = Clipboard.GetDataObject();
                string format = typeof(SFCElementCollection).FullName;

                if (dataObj != null)
                    if (dataObj.GetDataPresent(format))
                    {
                        return dataObj.GetData(format) as SFCElementCollection;
                    }
                return null;
            }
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
                    DialogManager.ShowError("Your object cannot be serialized." +
                                    " The reason is: " + ex);
                }

                DataFormats.Format format = DataFormats.GetFormat(typeof(SFCElementCollection).FullName);
                //now copy to clipboard
                IDataObject dataObj = new DataObject();
                dataObj.SetData(format.Name, false, value);
                Clipboard.SetDataObject(dataObj, true);
            }
        }

        public SFC SFC
        {
            get { return _sfc; }
            set
            {
                //if (_sfc == null)
                //    _sfc = new TSFC(this.variableManager,this.Body);
                _sfc = value;
                _sfc.Father = null;
                Current = _sfc;
            }
        }

        private SFCElement CurrentElement
        {
            get { return BodySFC.CurrentElement; }
        }

        public override bool CanRefresh { get; set; }


        internal int SpaceBetweenBranches
        {
            get { return FSpaceBetweenBranches; }
            set { SetSpaceBetweenBranches(value); }
        }

        internal int StepRectangleWidth
        {
            get { return FStepRectangleWidth; }
            set { SetStepRectangleWidth(value); }
        }

        internal int StepRectangleHeight
        {
            get { return FStepRectangleHeight; }
            set { SetStepRectangleHeight(value); }
        }

        internal int ActionBlockRectangleWidth
        {
            get { return actionBlockRectangleWidth; }
            set { SetActionBlockRectangleWidth(value); }
        }

        internal int ActionBlockRectangleHeight
        {
            get { return actionBlockRectangleHeight; }
            set { SetActionBlockRectangleHeight(value); }
        }

        internal int MacroStepRectangleWidth
        {
            get { return FMacroStepRectangleWidth; }
            set { SetMacroStepRectangleWidth(value); }
        }

        internal int MacroStepRectangleHeight
        {
            get { return FMacroStepRectangleHeight; }
            set { SetMacroStepRectangleHeight(value); }
        }

        internal int TransitionLineWidth
        {
            get { return FTransitionLineWidth; }
            set { SetTransitionLineWidth(value); }
        }

        #endregion

        #region Events

        public TNotifyEvent OnCurrentNil
        {
            get { return BodySFC.OnCurrentNil; }
            set { BodySFC.OnCurrentNil = value; }
        }

        public TNotifyEvent OnCurrentSet
        {
            get { return BodySFC.OnCurrentSet; }
            set { BodySFC.OnCurrentSet = value; }
        }

        public TOnDeleteElement OnDeleteElement
        {
            get { return BodySFC.OnDeleteElement; }
            set { BodySFC.OnDeleteElement = value; }
        }

        public TNotifyEvent OnRightClick
        {
            get { return BodySFC.OnRightClick; }
            set { BodySFC.OnRightClick = value; }
        }

        public override TNotifyEvent OnChange
        {
            get { return Body.OnChange; }
            set { Body.OnChange = value; }
        }

        #endregion

        #region Fields

        private int actionBlockRectangleHeight;
        private int actionBlockRectangleWidth;
        private SFCElementType FInsertElementType;
        private int FMacroStepRectangleHeight;
        private int FMacroStepRectangleWidth;
        private int FSpaceBetweenBranches;
        private int FStepRectangleHeight;
        private int FStepRectangleWidth;
        private int FTransitionLineWidth;
        private SFCElement OldHitElement;

        #endregion

        #region New Fields

        private SolidBrush highlighterrorBrush;
        private string hint;
        internal SolidBrush sfcBackGround = (SolidBrush)SystemBrushes.ControlLightLight;

        private ToolTip toolTip1;

        [Browsable(false)]
        public override TDrawMode DrawMode
        {
            set { }
            get { return currentDrawMode; }
        }

        #endregion

        #region New Properties

        [Category("Active Mode")]
        public override Color HighlightErrorPenColor
        {
            set
            {
                highlighterrorPen = new Pen(value, 1);
                Refresh();
            }
            get { return highlighterrorPen.Color; }
        }


        [Category("Error Mode")]
        public override Color HighlightErrorBrushColor
        {
            set
            {
                highlighterrorBrush = highlighterrorBrush == null ? new SolidBrush(value) : new SolidBrush(value);
                Refresh();
            }
            get { return highlighterrorBrush.Color; }
        }

        [Category("Error Mode")]
        public Font ErrorFont
        {
            get { return errorFont; }
            set
            {
                errorFont = value;
                Refresh();
            }
        }

        public Color SFCBackGroundColor
        {
            get { return sfcBackGround.Color; }
            set
            {
                sfcBackGround = new SolidBrush(value);
                Refresh();
            }
        }

        public override SolidBrush currentBrush
        {
            set { }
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
                        return highlighterrorBrush;
                    default:
                        return null;
                }
            }
        }

        public int CurrentIndex { get; set; }

        #endregion

        #region Protected Elements


        public override Size getWholePrintSize(float scale)
        {
//            return new Size((int)(SFC.Width * scale / 100), (int)(SFC.Height * scale / 100));
            return new Size(SFC.Width, SFC.Height);
        }
        
        public override void DrawOn(Graphics Graphics)
        {
            graphics = Graphics;
            LeftMargin = 50; //ke 10
            TopMargin = 50;
            if (ShouldComputeSize) SFC.ComputeSize();
            ShouldComputeSize = false;

            var sfcBegin = new Point();
            var sfcEnd = new Point();
            // compute drawing area for SFC
            sfcBegin.X = 0; //NoZoomOffsetX;
            sfcBegin.Y = 0; //NoZoomOffsetY;
            sfcEnd.X = (int)(sfcBegin.X + (ClientSize.Width * DivScale) / MulScale);
            sfcEnd.Y = (int)(sfcBegin.Y + (ClientSize.Height * DivScale) / MulScale);
            // if SFC size < client area
            if ((SFC.Width * MulScale / DivScale) < ClientSize.Width)
            {
                SFC.Left = (int)(((ClientSize.Width - SFC.ZoomedWidth) / 2) * DivScale / MulScale);
            }
            else
            {
                SFC.Left = 0;
                SFC.Left = (int)(-LeftMargin / 2.0) + (int)(VertScrollBar.Width * DivScale / MulScale) + 1;
            }

            if ((SFC.Height * MulScale / DivScale) < ClientSize.Height)
            {
                SFC.Top = (int)(((ClientSize.Height - SFC.ZoomedHeight) / 2) * DivScale / MulScale);
            }
            else
            {
                SFC.Top = 0;
                SFC.Top = (int)(-(float)TopMargin / 2.0 + (int)(HorzScrollBar.Height * DivScale / MulScale)) + 1;
            }
            // Clear SFC Background
            //ke    SetDrawMode(TDrawMode.Normal);
            //DrawFill(sfcBackGround, sfcBegin.X, sfcBegin.Y, /*this.ClientSize.Width*/sfcBegin.X+SFC.Width, /*this.ClientSize.Height*/sfcBegin.Y+SFC.Height);


            //ke	DrawRectangle(sfcBackGround,SFC.Left+ XOffset, SFC.Top+ YOffset, +SFC.Left+ XOffset + Math.Min((this.ClientSize.Width * DivScale) / MulScale, SFC.Width), SFC.Top+ YOffset+ Math.Min((this.ClientSize.Height * DivScale) / MulScale, SFC.Height));
            //          graphics.DrawRectangle(SystemPens.GrayText,40, 19 *5, SFC.Width , SFC.Height );
            //			graphics.FillRectangle(SystemBrushes.ControlLightLight, (SFC.Left + sfcBegin.X) / 2 , (SFC.Top + sfcBegin.Y) / 2, SFC.Left + sfcBegin.X + Math.Min((this.ClientSize.Width * DivScale) / MulScale, SFC.Width), SFC.Top + sfcBegin.Y + Math.Min((this.ClientSize.Height * DivScale) / MulScale, SFC.Height));

            //			Console.Out.WriteLine("************************  Draw SFC  *************************");
            //        	Console.Out.WriteLine("SFC.Left + sfcBegin.X = " + (SFC.Left + sfcBegin.X));
            //        	Console.Out.WriteLine("SFC.Top + sfcBegin.Y = " + (SFC.Top + sfcBegin.Y));
            //        	Console.Out.WriteLine("X2 = " + (SFC.Left + sfcBegin.X + Math.Min((this.ClientSize.Width * DivScale) / MulScale, SFC.Width)));
            //        	Console.Out.WriteLine("Y2 = " + (SFC.Top + sfcBegin.Y + Math.Min((this.ClientSize.Height * DivScale) / MulScale, SFC.Height)));
            //        	Console.Out.WriteLine("***************************************************************");

            graphics.DrawRectangle(SystemPens.Control, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            SFC.Draw(/*new Rectangle(sfcBegin.X, sfcBegin.Y, sfcEnd.X - sfcBegin.X, sfcEnd.Y - sfcBegin.Y)*/);

            // -------------
            // draw outline of SFC
            if ((State == GraphicalEditorState.Moving) && (CurrentElement != null) && !(CurrentElement is SFC))
            {
                Rectangle rect = new Rectangle((int)((savedX - ParentControl.CursorOffsetX) * DivScale / MulScale + XOffset),
                                               (int)((savedY - ParentControl.CursorOffsetY) * DivScale / MulScale + YOffset),
                                               CurrentElement.Width,
                                               CurrentElement.Height);
                CurrentElement.Draw(TDrawMode.Outline,
                                    rect);
                //width and height is not important in Draw Outline, just start point is important
                //        ShouldComputeSize = true; //ke861011
            }
            if (State == GraphicalEditorState.SelectingRegion)
            {
                /*int x1 = FSelectStartX - XOffset;
                int y1 = FSelectStartY - YOffset;
                int x2 = FSelectEndX - XOffset;
                int y2 = FSelectEndY - YOffset;
                x1 -= XOffset;
                y1 -= YOffset;
                x2 -= XOffset;
                y2 -= YOffset;
                SolidBrush tmpbrush = new SolidBrush(Color.FromArgb(60, 0, 0, 255));
				
                tmpbrush.Color = HighLightFillColor;
                Pen tmpPen = new Pen(HighLightF);
                graphics.FillRectangle(tmpbrush, (x1 * MulScale) / DivScale, (y1 * MulScale) / DivScale, ((x2 - x1) * MulScale) / DivScale, ((y2 - y1) * MulScale) / DivScale);
                graphics.DrawRectangle(currentPen  , (x1 * MulScale) / DivScale, (y1 * MulScale) / DivScale, ((x2 - x1) * MulScale) / DivScale, ((y2 - y1) * MulScale) / DivScale);*/
                var tmpbrush = new SolidBrush(Color.FromArgb(
                                                         60,
                                                         HighlightBrushColor.R,
                                                         HighlightBrushColor.G,
                                                         HighlightBrushColor.B));
                DrawRectangle(tmpbrush,
                              Math.Min(selectStartX, selectEndX),
                              Math.Min(selectStartY, selectEndY),
                              Math.Max(selectStartX, selectEndX),
                              Math.Max
                                  (selectStartY, selectEndY));
            }


        }

        public override void BeforePrint(bool isRefresh = false)
        {
            
        }

        public override void DrawPartialOn(Graphics Graphics,Rectangle rectangle, bool drawBgrRect,Point DrawingPositionTopLeft,float DrawScale)
        {
            GraphicsState state = Graphics.Save();

            /* Save the state of the SFCEditor and set the proper values */
            int YOffsetTemp = YOffset;
            int XOffsetTemp = XOffset;
            yOffset = xOffset = 0;

            SFC.Top = SFC.Left = 0;
            /***********************************/

            drawBgrRect = false; //Not supported yet
            graphics = Graphics;

            graphics.TranslateTransform(DrawingPositionTopLeft.X , DrawingPositionTopLeft.Y); 

            /* When you change the graphic object of drawing,
             * you should also compute the all size again, because size of objects will be different
             * with new Graphics objet with different DpiY and DpiX    */
            ComputeSize();

            LeftMargin = 50;
            TopMargin = 50;
            if (ShouldComputeSize) SFC.ComputeSize();
//            ShouldComputeSize = false;
            float prevScale = ZoomScale;
            ZoomScale = DrawScale;
            var sfcBegin = new Point(0,0);
            var sfcEnd = new Point();
            sfcEnd.X = (int)(sfcBegin.X + (ClientSize.Width * DivScale) / MulScale);
            sfcEnd.Y = (int)(sfcBegin.Y + (ClientSize.Height * DivScale) / MulScale);

            var scaledRect = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);

            SFC.DrawPartialOn(drawBgrRect, scaledRect, DrawingPositionTopLeft);
            ZoomScale = prevScale;

            /* We changed the graphic object,
             * and every other graphic should computer the sizes again */
            ComputeSize();

            /* Restore the state of the SFCEditor */
            yOffset = YOffsetTemp;
            xOffset = XOffsetTemp;

            Graphics.Restore(state);
            PrintManager.DrawMarginBackground();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            DrawOn(pe.Graphics);
            base.OnPaint(pe);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            UpdateScrollBarsPosition();
            // scrollbars must be adjusted such that positions does not kharaab!
            //			UpdateScrollBars();
            ScrollTo(XOffset, YOffset);
            // adjust scrollbar positions based on new size
            RefreshSFC(this);
        }

        protected override void OnResize(EventArgs se)
        {
            EventArgs e = null;
            OnSizeChanged(e);
            base.OnSizeChanged(null);
        }


        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (CurrentElement != null)
                if (CurrentElement is SFCActionBlock)
                {
                    SFCActionBlock ab = CurrentElement as SFCActionBlock;
                    if (ab != null)
                    {
                        DataTypes.SFCAction ac = variableManager.Pou.Actions[ab.ActionBlock];
                        if (!ab.IsBooleanAction && ac != null)
                        {
                            Page page = ac.Body.GetPage();
                            page.Editor.BlockInstance = blockInstance;
                            DesktopManager.Instance.OpenEditor(page, clickPath, BlockInstance);
                        }
                    }
                }
                else if (CurrentElement is SFCTransitionBlock)
                {
                    SFCTransitionBlock tr = CurrentElement as SFCTransitionBlock;

                    if (tr != null)
                    {
                        Transition trans = variableManager.Pou.Transitions[tr.Condition];
                        if (!tr.IsBooleanTransition && trans != null)
                        {
                            Page page = trans.Body.GetPage();
                            page.Editor.BlockInstance = blockInstance;
                            DesktopManager.Instance.OpenEditor(page, clickPath, BlockInstance);
                        }
                    }
                }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (!holdingKeys.Contains(e.KeyCode))
                holdingKeys.Add(e.KeyCode, true);

            if (e.KeyCode.Equals(Keys.Delete))
            {
                if (ReadOnly || (Selection.Count > 0 && Selection[0].IsStartOrEndStep()))
                    return;

                if (
                    DialogManager.ShowQuestion("Are you sure you want to delete selected element(s)?", "Delete Confirmation") != DialogResult.Yes)
                    return;

                SFC.DeleteSelectedElements();
                RefreshSFC(true);
            }
            else if (e.KeyCode.Equals(Keys.X) && e.Control)
            {
                CutCurrentElementToClipBoard();
                RefreshSFC(true);
            }
            else if ((e.KeyCode.Equals(Keys.C) && e.Control) ||
                     (e.KeyCode.Equals(Keys.Insert) && e.Control))
                CopySelectionToClipboard();
            else if ((e.KeyCode.Equals(Keys.V) && e.Control) ||
                     (e.KeyCode.Equals(Keys.Insert) && e.Shift))
            {
                PasteClipBoardElement(Cursor.Position.X, Cursor.Position.Y);
                RefreshSFC(true);
            }
            //RefreshSFC(true); flickers if not commented
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            holdingKeys.Remove(e.KeyCode);
        }

        protected override void OnMouseDown(MouseEventArgs me)
        {
            //MainManager.WriteInfo("Editing SFC \"" + VariableManager.POUName + "\"");
            MouseDownPos = new Point(me.X, me.Y);
            base.OnMouseDown(me);
            int X = me.X;
            int Y = me.Y;
            // -----------
           
            switch (State)
            {
                case GraphicalEditorState.Normal:
                    {
                        if (ModifierKeys == Keys.Control)
                        {
                            SFCElement target = SFCHitTest(X, Y);
                            if (target.Selected)
                            {
                                target.DeSelect();
                                Selection.Remove(target);
                            }
                            else
                                target.Select();
                            RefreshSFC();
                        }
                        else if (me.Button == MouseButtons.Left)
                        {
                            BodySFC.DeselectAll();
                            SelectXY(X, Y);
                            FocusCurrentElement();
                            savedX = X;
                            savedY = Y;
                            if (Current != null)
                            {
                                if (Current.Father != null)
                                    if (Current.Father is SFC || !Current.Father.CanDelete(Current))
                                        break;
                                ParentControl.CursorOffsetX = (int)(X + (XOffset - Current.Left) * MulScale / DivScale);
                                ParentControl.CursorOffsetY = (int)(Y + (YOffset - Current.Top) * MulScale / DivScale);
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
                        selectStartX = (int)((X) * DivScale / MulScale) + XOffset;
                        selectStartY = (int)((Y) * DivScale / MulScale) + YOffset;
                        savedX = X; //(int)((X + XOffset)* DivScale / MulScale);
                        savedY = Y; //(int)((Y + YOffset)* DivScale / MulScale);
                        selectEndX = (int)((X) * DivScale / MulScale) + XOffset;
                        selectEndY = (int)((Y) * DivScale / MulScale) + YOffset;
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
                        bool CurrentRefresh;
                        CurrentRefresh = CanRefresh;
                        //RefreshOff();
                        if (me.Button == MouseButtons.Left)
                        {
                            if (InsertElementType == SFCElementType.ANDBranch ||
                                InsertElementType == SFCElementType.ORBranch)
                            {
                                AddBranchByMouse(X, Y);
                            }
                            else
                            {
                                AddNonBranchByMouse(X, Y);
                            }
                            Modified = true;
                            FocusCurrentElement();
                            //NormalMode();
                            //MainManager.MainPage.selectPointerItemInAllTabs();
                        }
                        else
                        {
                            BodySFC.DeselectAll();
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
                        RefreshSFC(this, false); //ke861011
                        break;
                    }
                // -----------
                case GraphicalEditorState.Pasting:
                    {
                        if (me.Button == MouseButtons.Left)
                        {
                            PasteClipBoardElement(X, Y);
                        }
                        NormalMode();
                        MainManager.Instance.selectPointerItemInAllTabs();
                        break;
                    }
            } //case end
            if (me.Button == MouseButtons.Right)
            {
                if (State == GraphicalEditorState.Insert)
                {
                    NormalMode();
                    MainManager.Instance.selectPointerItemInAllTabs();
                    return;
                }
                BodySFC.DeselectAll();
                SelectXY(X, Y);
                FocusCurrentElement();
                if (OnRightClick != null)
                {
                    OnRightClick(this);
                }
            }
        }


        protected override void OnMouseMove(MouseEventArgs me)
        {
            base.OnMouseMove(me);
            int X = me.X;
            int Y = me.Y;
           

            switch (State)
            {
                case GraphicalEditorState.Moving:
                    CheckForScroll(X, Y);
                    Cursor = Cursors.Hand; //  crDrag;
                    savedX = X;
                    savedY = Y;
                    RefreshSFC(this, false); //ke861011
                    break;
                case GraphicalEditorState.Scrolling:
                    ScrollTo(XOffset - (X - savedX), YOffset - (Y - savedY));
                    savedX = X;
                    savedY = Y;
                    break;
                case GraphicalEditorState.SelectingRegion:
                    CheckForScroll(X, me.Y);
                    savedX = selectEndX;
                    savedY = selectEndY;
                    selectEndX = (int)((X) * DivScale / MulScale) + XOffset;
                    selectEndY = (int)((Y) * DivScale / MulScale) + YOffset;
                    RefreshSFC(this, false); //ke861011
                    break;
                case GraphicalEditorState.Insert:
                    SFCLDElement dest = SFCHitTest(X, Y);
                    if (dest != null)
                    {
                        dest = dest.FindAcceptor(InsertElementType);
                        if (dest != null)
                        {
                            SFC.DeSelectAll();
                            dest.SelectAcceptorPart(InsertElementType, X, Y);
                        }
                        else
                            ClearSelection();
                    }
                    else
                        ClearSelection();

                    break;

                default:
                    SFCElement SFCE = SFCHitTest(X, Y);
                    if (SFCE != null)
                    {
                        if (OldHitElement == SFCE)
                            return;
                        else
                            OldHitElement = SFCE;

                        Hint = SFCE.Hint;

                        string MessageToolTip;
                        MessageToolTip = Hint;
                        if (toolTip1 != null && toolTip1.Active)
                            toolTip1.Active = false; //turn it off 

                        toolTip1.SetToolTip(this, MessageToolTip);
                        toolTip1.Active = true; //make it Active so it can show 
                    }
                    else
                    {
                        OldHitElement = null;
                        toolTip1.Active = false;
                    }

                    break;
            }
        }

        public void ClearSelection()
        {
            if (Selection.Count > 0)
            {
                Selection.Clear();
                SFC.DeSelectAll();
                RefreshSFC();
            }
        }

        protected override void OnMouseUp(MouseEventArgs me)
        {
            base.OnMouseUp(me);
            int X = me.X;
            int Y = me.Y;
            switch (State)
            {
                case GraphicalEditorState.Moving:
                    State = GraphicalEditorState.Normal;
                    if (Math.Abs(Math.Pow(me.X - MouseDownPos.X, 2) + Math.Pow(me.Y - MouseDownPos.Y, 2)) > 5)
                        MoveElement(CurrentElement, X, Y);
                    Cursor.Current = Cursors.Default;
                    RefreshSFC(this, false); //ke861011
                    break;
                case GraphicalEditorState.Scrolling:
                    State = GraphicalEditorState.Scroll;
                    Cursor = Cursor;
                    break;
                case GraphicalEditorState.SelectingRegion:
                    State = GraphicalEditorState.SelectRegion;
                    BodySFC.DeselectAll();
                    SelectRegion(Math.Min(selectStartX, selectEndX),
                                 Math.Min(selectStartY, selectEndY),
                                 Math.Max(selectStartX, selectEndX),
                                 Math.Max(selectStartY, selectEndY));
                    try
                    {
                        var regionRect = new Rectangle(Math.Min(selectStartX, selectEndX) + XOffset,
                                                       Math.Min(selectStartY, selectEndY) + YOffset,
                                                       Math.Max(selectStartX, selectEndX) -
                                                       Math.Min(selectStartX, selectEndX),
                                                       Math.Max(selectStartY, selectEndY) -
                                                       Math.Min(selectStartY, selectEndY));
                        //var testScale = 1f ;
                        //var img = new Bitmap((int)(regionRect.Width * testScale), (int)(regionRect.Height*testScale));
                        //var gr = Graphics.FromImage(img);
                        //var f = new Form();
                         
                        //DrawPartialOn(gr,regionRect,false,new Point(0,300),1.0f);
                        //f.BackgroundImage = img;
                        //f.Size = new Size( img.Width,img.Height);
                        //f.ShowDialog();
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                //img .img.GetHbitmap()
                    //img.GetHbitmap().
                   //this.DrawToImage()
                   // DrawOn(img.GetHbitmap());
                    if (CanRefresh)
                    {
                        // Select components
                        Refresh();
                    }
                    break;
            }
        }

        #endregion

        #region Public Overrride

        public override Rectangle DisplayRectangle
        {
            get
            {
                SFC.ComputeSize();
                return new Rectangle(SFC.Left, SFC.Top, SFC.Width, SFC.Height);
            }
        }

        #endregion
    }
}
