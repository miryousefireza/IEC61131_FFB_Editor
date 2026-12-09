using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.SFC
{
    public class SFC : SFCElement, IContainerElement, ISFCLDController
    {
        #region Constructors

        public SFC(VariableManager vm, BodySFC pBodySFC)
            : base(null)
        {
            VariableManager = vm;
            BodySFC = pBodySFC;
            Name = "SFC";
            BodySFC.SFC = this;
            LocalId = 0;
            if (vm.FindVariable("Start") == null)
                AddDefSteps();
            ElementType = SFCElementType.SFC;
            ZoomScale = 1;
        }

        #endregion

        #region Fields

        #endregion

        # region Properties

        public BodySFC BodySFC
        {
            get { return (BodySFC)body; }
            set { body = value; }
        }

        //[Browsable(false)]
        //public override string Variable
        //{
        //    get { return base.Variable; }
        //    set { base.Variable = value; }
        //}

        [Browsable(false)]
        public override string Comment
        {
            get { return base.Comment; }
            set { base.Comment = value; }
        }

        [Browsable(false)]
        public PouType POUType
        {
            get { return BodySFC.POUType; }
            set
            {
                if (value == PouType.None)
                    BodySFC.POUType = PouType.Program;
                else if (value == PouType.Function)
                    BodySFC.POUType = PouType.FunctionBlock;
                else
                    BodySFC.POUType = value;
            }
        }

        [Browsable(false)]
        public string POUName
        {
            get { return BodySFC.POUName; }
            set { BodySFC.POUName = value; }
        }

        public List<SFCElement> Elements
        {
            get
            {
                var elements = new List<SFCElement>();
                try
                {
                    elements = getElements();
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return elements;
            }
        }
        [Browsable(true)]
        [ReadOnly(true)]
        public override string Name
        {
            get
            {
                if (base.Name != "SFC")
                    base.Name = "SFC";
                return base.Name;
            }
            set 
            {
            }
        }

        public List<string> ElementNames
        {
            get
            {
                var elementNames = new List<string>();
                try
                {
                    foreach(var el in Elements)
                        elementNames.Add(el.Name);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return elementNames;
            }
        }

        public List<ProgrammingToolsElement> ElementsBase
        {
            get
            {
                var res = new List<ProgrammingToolsElement>();
                foreach (SFCElement pte in Elements)
                {
                    res.Add(pte);
                }

                return res;
            }
        }
        public List<GraphicalEditorElement> GraphicalElementsBase
        {
            get
            {
                var res = new List<GraphicalEditorElement>();
                foreach (SFCElement pte in Elements)
                {
                    res.Add(pte);
                }

                return res;
            }
        }

        public override VariableManager VariableManager
        { get; set; }

        public override string ElemTypeName
        {
            get { return "SFC"; }
        }

        public ArrayList SelectedList
        {
            get { return BodySFC.SelectedList; }
            set { BodySFC.SelectedList = value; }
        }

        private int SelectedCount
        {
            get { return GetSelectedCount(); }
        }

        public SFCElement this[int id]
        {
            get { return getElementByLocalId(id); }
        }

        public float DivScale
        {
            get;
            set;
        }

        public float MulScale
        {
            get;
            set;
        }

        public int CursorOffsetX
        {
            get;
            set;
        }

        public int CursorOffsetY
        {
            get; set;
        }

        public int SmallSpace { get; set; }

        public float MAX_ZOOM { get { return 8; } }
        public float MIN_ZOOM { get { return 1 / 4; } }
        public float ZoomScale
        {
            get { return MulScale / DivScale; }
            set
            {
                if (value > MAX_ZOOM)
                    value = MAX_ZOOM;

                if (value < MIN_ZOOM)
                    value = MIN_ZOOM;

                MulScale = value;
                DivScale = 1;
            }
        }
        public int LeftMargin
        {
            get;
            set;
        }

        public int RightMargin
        {
            get { return LeftMargin; }
        }

        public int TopMargin
        {
            get;
            set;
        }

        public int BottomMargin
        {
            get { return TopMargin; }
        }


        #endregion

        #region Methods

        //Private 
        public TOnDeleteElement OnDeleteElement
        {
            get { return BodySFC.OnDeleteElement; }
            set { BodySFC.OnDeleteElement = value; }
        }

        public bool Check(ErrorElementCollection ErrorsList)
        {
            Error = false;
            bool result = false;
            try
            {
                result = base.Check();

                var tmpTS = TTransitionStatus.Begin;
                if (!CheckSequence(ref tmpTS))
                    result = false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            getCheckErrorsRecursive(ErrorsList);
            return result;
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            const XmlElement newNode = null;
            return newNode;
        }

        internal void AddDefSteps()
        {
            base.Clear();
            //            Current = SFC;
            var aStep = BodySFC.CreateStep(TStepType.StartStep);
            aStep.StepType = TStepType.StartStep;
            aStep.Variable = "Start";
            aStep.Father = this;
            InsertAt(aStep, 0, false);
            var ABranch = new SFCBranch(this) {Father = this};
            InsertAt(ABranch,1, false);
            aStep = BodySFC.CreateStep(TStepType.EndStep);
            aStep.StepType = TStepType.EndStep;
            aStep.Variable = "End";
            aStep.Father = this;
            InsertAt(aStep,2, false);
        }

        internal void DrawBackgroundRect(int Diff)
        {
            var space = (int)((float)LeftMargin / 2); //* Editor.MulScale / Editor.DivScale );
            // Draw Background Rectangle
            Editor.DrawRectangle(SFCEditor.sfcBackGround,
                                 Left + LeftMargin - space,
                                 Top + TopMargin - Diff - space,
                                 (int)
                                 (Left + Width - RightMargin + 2 * Editor.currentPen.Width) +
                                 space,
                                 Top + Height - BottomMargin - Diff + space);
        }

        //public
        public void Clear(bool addDefSteps)
        {
            Clear();
            if (addDefSteps)
                AddDefSteps();
        }

        public override void Clear()
        {
            List<SFCElement> elements = getElements();
            foreach (SFCElement elem in elements)
                if (elem is SFCStep)
                {
                    var deletingStep = (SFCStep) elem;
                    VariableManager.ImplicitLocalVars.Delete(deletingStep.Variable);
                }
            base.Clear();
        }

        //protected
        protected override SFCElement DoCreateCopy()
        {
            return new SFC(VariableManager, BodySFC);
        }


        public override void Draw()
        {
            DrawBackgroundRect(0);
            Editor.SetDrawMode(DrawMode);
            left += LeftMargin;
            top += TopMargin;
            width -= LeftMargin + RightMargin;
            height -= TopMargin + BottomMargin;
            FPowerLineStartPos -= LeftMargin;

            base.Draw();

            left -= LeftMargin;
            top -= TopMargin;
            FPowerLineStartPos += LeftMargin;
            width += LeftMargin + RightMargin;
            height += TopMargin + BottomMargin;
        }
        public void DrawPartialOn(bool drawRect,Rectangle rectangle,Point drawLocation)
        {
            if (drawRect)
                DrawBackgroundRect(0);
            Editor.SetDrawMode(DrawMode);
            left += LeftMargin;
            top += TopMargin;
            width -= LeftMargin + RightMargin;
            height -= TopMargin + BottomMargin;
            FPowerLineStartPos -= LeftMargin;
             
            base.DrawPartialOn(rectangle);

            left -= LeftMargin;
            top -= TopMargin;
            FPowerLineStartPos += LeftMargin;
            width += LeftMargin + RightMargin;
            height += TopMargin + BottomMargin;
        }

        public override void ComputeSize()
        {
            System.Windows.Forms.Cursor oldCur = null;
            if (Editor != null)
            {
                oldCur = Editor.Cursor;
                Editor.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            }
            base.ComputeSize();
            width += LeftMargin + RightMargin;
            FPowerLineStartPos += LeftMargin;
            if (Editor != null)
                if (width < (Editor.ClientSize.Width*2/3))
                {
                    FPowerLineStartPos += (Editor.ClientSize.Width*2/3 - Width)/2;
                    width = Editor.ClientSize.Width*2/3;
                }
            height += TopMargin + BottomMargin;
            //	Editor.sizeChanged();
            if (Editor != null)
            {
                Editor.Cursor = oldCur;
            }
        }
    
        public override bool Accepts(System.Enum elemType)
        {
            return Count < 3 && (elemType.Equals(SFCElementType.Step) || elemType.Equals(SFCElementType.Branch));
        }


        protected override string getHint()
        {
            return "SFC";
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            bool result;
            TTransitionStatus tmpTS = TTransitionStatus.Begin;
            //			TTransitionStatus SavedTS = TTransitionStatus.Begin;
            //			int i = 0;
            if (getSFCElement(1).CheckSequence(ref tmpTS))
            {
                if (tmpTS == TTransitionStatus.Both)
                {
                    result = true;
                }
                else
                {
                    if ((tmpTS == TTransitionStatus.None) || (tmpTS == TTransitionStatus.End))
                    {
                        result = false;
                        if (SubElements[1].Count == 0)
                        {
                            SubElements[1].Error = true;
                            getSFCElement(1).AddError("Transition expected!");
                        }
                        else
                        {
                            SubElements[1].SubElements[0].Error = true;
                            getSFCElement(1).getSFCElement(0).AddError("Transition expected!");
                        }
                    }
                    else
                    {
                        if (tmpTS == TTransitionStatus.Begin)
                        {
                            result = false;
                            SubElements[2].Error = true;
                            getSFCElement(2).AddError("Transition expected!");
                        }
                        else
                        {
                            result = false;
                            SubElements[1].Error = true;
                            getSFCElement(1).AddError("SFC can not be empty!");
                        }
                    }
                }
            }
            else
            {
                result = false;
            }
            return result;
        }

        public SFCElement getSFCElement(string pName)
        {
            List<SFCElement> elems = getElements();
            foreach (SFCElement elem in elems)
                if (elem.Name != null && elem.Name.ToUpper() == pName.ToUpper())
                    return elem;
            return null;
        }

        public override List<SFCElement> getElements()
        {
            var res = new List<SFCElement>();
            try
            {
                res.Add(this);
                foreach (SFCElement elem in SubElements)
                    res.AddRange(elem.getElements().ToArray());
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        internal SFC Clone(BodySFC pBodySfc)
        {
            var clone = new SFC(VariableManager.Clone(), pBodySfc);
            return clone;
        }

        public void DeSelectAll()
        {
            foreach (SFCElement elem in Elements)
                if (!(elem is SFC))
                    elem.DeSelect();
        }

        public int GetSelectedCount()
        {
            return SelectedList.Count;
        }


        public SFCElement GetSelectedElement(int Index)
        {
            if (Index < 0 || Index >= SelectedList.Count)
                return null;
            return (SFCElement) SelectedList[Index];
        }

        public void DeleteSelectedElements()
        {
            var composite = new CompositeSFCLDAction();
            DeleteSelectedElements(composite);
            PushAction(composite);
        }

        public void DeleteSelectedElements(CompositeUndoRedoAction composite)
        {
            string removedElements = "";
            foreach (SFCElement se in SelectedList)
            {
                removedElements = removedElements + " " + se.Name;
            }
            SFCElement tmpFather;
            SFCElement tmpCurrent;
            int maxSelectedIndex = SelectedCount - 1;
            for (int Index = maxSelectedIndex; Index >= 0; Index--)
            {
                tmpCurrent = GetSelectedElement(Index);
                if (tmpCurrent == null)
                    continue;
                tmpCurrent.Selected = false;
                tmpFather = (SFCElement) tmpCurrent.Father;

                if (tmpFather != null)
                {
                    if (tmpFather.CanDelete(tmpCurrent))
                    {
                        if (OnDeleteElement != null)
                        {
                            OnDeleteElement(this, tmpCurrent);
                        }
                        tmpFather.DeleteAt(tmpFather.IndexOf(tmpCurrent), composite);
                        tmpFather.RemoveImplicitVariables();
                    }
                }
            }
            MainManager.WriteInfo("Some elements from SFC \"" + VariableManager.POUName +
                                                             "\" just deleted\r\nThere they are:\r\n" + removedElements);
        }

        public override void setSelected(bool Value)
        {
            DeSelectAll();
        }

        public SFCElement getElementByLocalId(int pLocalId)
        {
            foreach (SFCElement element in Elements)
            {
                if (element.LocalId == pLocalId)
                    return element;
            }
            return null;
        }

        internal bool ElementNameExists(string elemName, SFCElement IgnoreElem)
        {
            return ElementNameExists(elemName, IgnoreElem, null);
        }

        internal bool ElementNameExists(string elemName, SFCElement IgnoreElem, List<string> newElemNames)
        {
            if(newElemNames != null && newElemNames.Contains(elemName.ToLowerInvariant()))
                return true;

            foreach (SFCElement e in getElements())
                if (e != IgnoreElem && (e.Name.ToLower().Trim() == elemName.ToLower().Trim()))
                    return true;
            if (IgnoreElem != null && (IgnoreElem.Name == null || elemName.ToLower() == IgnoreElem.Name.ToLower()))
                return false;
            if (VariableManager.FindVariable(elemName) != null)
                return true;
            if (body == null || body.PouBase != null)
                return false;
            if (body.PouBase != null)
            {
                if (body.PouBase.Actions[elemName] != null)
                    return true;
                if (body.PouBase.Transitions[elemName] != null)
                    return true;
            }
            return false;
        }

        #endregion
    }
}
