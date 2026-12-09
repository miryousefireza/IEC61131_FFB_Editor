using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// Ladder Visual Element
    /// This class is container of all viasual elements of the ladder,
    /// TLadder is aggregated in TLadderEditor and it is the viasual object that
    /// LadderEditor directly has transactions with it,
    /// This class is parent of all Ladder visual elements and
    /// Is intermediate between laddereditor and ladder visual elements
    /// </summary>
    [Serializable]
    public class Ladder : LadderElement, IContainerElement, ISFCLDController
    {
        #region  Fields

        internal bool powerRailState;
        private VariableManager variableManager;
        internal int smallSpace;
        internal int coilCircleDiameter;
        internal int contactRectangleClientHeight;
        internal int contactRectangleWidth;

        #endregion

        #region Constructor

        public Ladder(VariableManager vm, BodyLD pBody)
            : base(null)
        {
            BodyLD = pBody;
            VariableManager = vm;
            ElementType = LadderElementType.Ladder;
            DivScale = 1;
            MulScale = 1;
        }

        #endregion

        public List<ProgrammingToolsElement> ElementsBase
        {
            get
            {
                var res = new List<ProgrammingToolsElement>();
                foreach (var pte in Elements)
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
                if (Elements != null)
                {
                    res.AddRange((IEnumerable<GraphicalEditorElement>)Elements);
                    return res;
                }
                return null;
            }
        }

        public List<LadderElement> Elements
        {
            get { return getElements(); }
        }

        public LadderElementCollection Selection
        {
            get
            {
                var result = new LadderElementCollection();
                foreach (LadderElement elem in AllSubElements)
                    if (elem.Selected && !(elem is Ladder) && !(result.ElementExitsRecuresively(elem)))
                    {
                        result.Add(elem);
                    }
                return result;
            }
        }

        public void SelectAll()
        {
            for (int Index = 0; Index <= Count - 1; Index++)
            {
                SFCLDElement le = SubElements[Index];
                if (le != null)
                    le.Select();
            }
        }

        public int SelectedCount
        {
            get { return GetSelectedCount(); }
        }

        public List<string> UsedOutputVariables
        {
            get
            {
                var result = new List<string>();
                foreach (LDFunction_FunctionBlockBase fun in ((BodyLD) body).FunctionBases)
                    foreach (LDPin outPin in fun.Outputs)
                        if (!string.IsNullOrEmpty(outPin.ConnectedTo) && !result.Contains(outPin.ConnectedTo))
                            result.Add(outPin.ConnectedTo);
                var coils = new List<SFCLDElement>();
                GetElementsOfType(typeof (LDCoil), coils);
                foreach (LDCoil cur in coils)
                    if (!string.IsNullOrEmpty(cur.BindVariable) && !result.Contains(cur.BindVariable))
                        result.Add(cur.BindVariable);
                return result;
            }
        }

        /// <summary>
        /// Returns the list of selected elements
        /// </summary>
        public ArrayList SelectedList
        {
            get { return BodyLD.SelectedList; }
        }

        internal bool PowerRailState
        {
            get { return powerRailState; }
            set { SetPowerRailState(value); }
        }

        public override VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public BodyLD BodyLD
        {
            get { return (BodyLD) body; }
            set { body = value; }
        }

        public LadderCompiler LadderCompiler
        {
            get { return BodyLD.LadderCompiler; }
        }

        public override string ElemTypeName
        {
            get { return "LADDER"; }
        }

        public LadderElement this[int localId]
        {
            get { return getElementByLocalId(localId); }
        }

        protected bool modified;

        #region IContainerElement Members

        public bool Check(ErrorElementCollection errorsList)
        {
            bool result = base.Check();
            getCheckErrorsRecursive(errorsList);
            return result;
        }

        #endregion

        internal int GetSelectedCount()
        {
            int result = SelectedList.Count;
            return result;
        }

        public void DeselectAll()
        {
            foreach (LadderElement le in Elements)
                if (!(le is Ladder))
                    le.DeSelect();
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            const XmlElement node = null;
            return node;
        }

        public override bool CanDelete(SFCLDElement child)
        {
            return (Count > 1);
        }

        internal LadderElement GetSelectedElement(int Index)
        {
            var result = (LadderElement) SelectedList[Index];
            return result;
        }

        public void DeleteSelectedElements()
        {
            var composite = new CompositeSFCLDAction();
            LadderElement tmpFather;
            LadderElement tmpCurrent;
            int Index;
            int maxSelectedIndex = Selection.Count - 1;
            for (Index = maxSelectedIndex; Index >= 0; Index--)
            {
                tmpCurrent = (LadderElement) Selection[Index];
                tmpCurrent.Selected = false;
                tmpFather = (LadderElement) tmpCurrent.Father;
                if (tmpFather != null)
                {
                    if (
                        !(((tmpFather is LDOR) && (tmpCurrent is LDORRung) && (tmpFather.Count <= 2)) ||
                          ((tmpFather is Ladder) && (tmpCurrent is LDRung) && (tmpFather.Count <= 1))))
                    {
                        tmpFather.GoToIndex(tmpFather.IndexOf(tmpCurrent));
                        if ((BodyLD.OnDeleteElement != null))
                        {
                            BodyLD.OnDeleteElement(tmpCurrent);
                        }
                        if (tmpCurrent is LDFunction_FunctionBlockBase)
                        {
                            var block = tmpCurrent as LDFunction_FunctionBlockBase;
                            variableManager.RemoveVariable(block.InstanceName,true);
                        }
                        BodyLD.ToBeModified();
                        tmpFather.DeleteAt(tmpFather.IndexOf(tmpCurrent), composite);
                    }
                }
            }
            PushAction(composite);
            BodyLD.Current = null;
            MainManager.WriteInfo("Some Elements from Ladder \"" + VariableManager.POUName +
                                                             "\" just deleted!");
            if (editor != null)
                LadderEditor.RefreshLadder(this, true);
        }

        internal void DrawBackgroundRect()
        {
            Editor.DrawRectangle(LadderEditor.ladderBackGround, Left, Top,
                                 Left + Width, Top + Height);
        }

        public float LadderRailWidth
        {
            get { return 2*Editor.currentPen.Width; }
        }

        public int LadderRailLength
        {
            get { return (Height) - (TopMargin + BottomMargin); }
        }

        internal void DrawRails()
        {
            //draw left | (Draw Left Rail)
            Editor.DrawRectangle(Left + LeftMargin,
                                 Top + TopMargin,
                                 (Left + LeftMargin + LadderRailWidth),
                                 Top + Height - BottomMargin);
//                                 Top + Height - BottomMargin );
            //draw right | (Draw Right Rail)
            Editor.DrawRectangle(Left + Width - RightMargin - 1,
                                 Top + TopMargin,
                                 (Left + Width - RightMargin + LadderRailWidth - 1),
                                 Top + Height - BottomMargin);
        }

        public override void Draw()
        {
            DrawBackgroundRect();
            DrawRails();
            DrawSubelements(LadderEditor.VisibleArea, DrawMode);
        }

        public Point LeftRailTopRightPoint // ||A                                 ||
        {
            // ||                                  ||
            get //  ||----------------------------------||   
            {
                return new Point((int) (Left + LeftMargin + LadderRailWidth),
                                 Top + TopMargin);
            }
        }

        private void DrawSubelements(Rectangle drawRect, TDrawMode drawMode)
        {
            int index;
            int y = LeftRailTopRightPoint.Y + SpaceBetweenRungs;
            for (index = 0; index < Count; index++)
            {
                var curRung = SubElements[index];
                curRung.Left = LeftRailTopRightPoint.X;
                curRung.Top = y;
                curRung.Width = (int) (Width - (LeftMargin + RightMargin + 2*LadderRailWidth));
                bool overlap = RectangleOverlap(curRung.ClientRectangle, drawRect);
                if (overlap)
                {
                    Editor.SetDrawMode(drawMode);
                    curRung.Draw();
                    Editor.DrawText(
                        (int)
                        (Left + LeftMargin - Editor.BeforeZoomTextWidth((index + 1).ToString()) -
                         Editor.SmallSpace/2.0),
                        (int) (y - Editor.BeforeZoomTextHeight((index + 1).ToString())/2),
                        (index + 1).ToString());
                }
                y += Math.Max(curRung.Height, SpaceBetweenRungs);
            }
        }

        public override void ComputeSize()
        {
            Width = 0;
            Height = TopMargin;
            int y = Top + TopMargin;
            ComputeChildrenSize(y + SpaceBetweenRungs);
            Width += (int) (LeftMargin + RightMargin + 2*Editor.currentPen.Width);
            Width = Math.Max(Width, Editor.ClientSize.Width*2/3);
            Height += ComputeSpaceAfterLastRung();
        }

        private int ComputeSpaceAfterLastRung()
        {
            var addToHeight = BottomMargin;
            addToHeight += (SubElements.Count > 0 && SubElements[Count - 1].Count > 0 &&
                            SubElements[Count - 1].Height > SpaceBetweenRungs + 15)
                               ? SmallSpace
                               : SpaceBetweenRungs;
            return addToHeight;
        }

        private void ComputeChildrenSize(int y)
        {
            int x = Left;
            int frsty = y;
            for (int i = 0; i < Count; i++)
            {
                var curElement = SubElements[i];
                curElement.Left = x;
                curElement.Top = y;
                curElement.ComputeSize();
                Width = Math.Max(Width, curElement.Width);
                y += curElement.Height;
            }
            Height += y - frsty;
        }

        // --------------- TLadder.ISimulate ----------------------
        internal void SetPowerRailState(bool Value)
        {
            powerRailState = Value;
        }

        public override bool Accepts(SFCLDElement AElement)
        {
            return ((AElement is LDRung) && !(AElement is LDORRung));
        }

        public override bool Accepts(System.Enum elemType)
        {
            return elemType.Equals(LadderElementType.Rung) && !(elemType.Equals(LadderElementType.OrRung));
        }

        internal void SelectPowerLineByXY()
        {
            Select();
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result = new Ladder(variableManager, BodyLD);

            return result;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((Ladder) (ACopy)).PowerRailState = PowerRailState;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strLabels"></param>
        public void FillLabelStrings(StringList strLabels)
        {
            const int Counter = 0;
            FindLabels(this, strLabels, Counter);
        }

        private static void FindLabels(LadderElement fatherLadderElement, StringList strLabels, int Counter)
        {
            if (fatherLadderElement is LDLabel)
            {
                var lbl = (LDLabel) fatherLadderElement;
                strLabels.Add(lbl.Label);
                Counter = Counter + 1;
            }
            for (int I = 0; I <= fatherLadderElement.Count - 1; I++)
                FindLabels((LadderElement) fatherLadderElement.getElement(I), strLabels, Counter);
        } //public bool Check(out ErrorElementCollection Errors)

        internal List<string> getRefferedFFBs()
        {
            var result = new List<string>();
            foreach (var elem in AllSubElements)
                if (elem is LDFunction)
                {
                    var func = elem as LDFunction;
                    if (func.Function.UserDefined)
                    {
                        result.Add(func.Function.Name);
                    }
                }
                else if (elem is LDFunctionBlock)
                {
                    var fb = elem as LDFunctionBlock;
                    if (fb.FBType.UserDefined)
                    {
                        result.Add(fb.FBType.Name);
                    }
                }
            return result;
        }

        public void DeselectElement(LadderElement Sender)
        {
            int Index = SelectedList.IndexOf(Sender);
            if ((Index >= 0) && (Index < SelectedList.Count))
            {
                DeleteFromSelectedList(Index);
            }
        }

        public void SelectElement(LadderElement Sender)
        {
            SelectedList.Add(Sender);
            BodyLD.Current = SelectedCount > 1 ? null : Sender;
        }

        internal void DeleteFromSelectedList(int Index)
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

        public override void setSelected(bool Value)
        {
            DeselectAll();
        }

        public LadderElement getElementByLocalId(int pLocalId)
        {
            foreach (LadderElement element in Elements)
            {
                if (element.LocalId == pLocalId)
                    return element;
            }
            return null;
        }

        internal bool ElementNameExists(string elemName, LadderElement IgnoreElem)
        {
            return ElementNameExists(elemName, IgnoreElem, null);
        }

        internal bool ElementNameExists(string elemName, LadderElement IgnoreElem, List<string> newlyAddedNames)
        {
            if (elemName == null)
                return false;
            if(newlyAddedNames != null && newlyAddedNames.Contains(elemName.ToLowerInvariant()))
                return true;

            foreach (LadderElement e in getElements())
                if (e.Name != null && e != IgnoreElem && e.Name.ToLower().Trim() == elemName.ToLower().Trim())
                    return true;
            if (IgnoreElem.Name == null || elemName.ToLower() == IgnoreElem.Name.ToLower())
                return false;

            if (variableManager.FindVariable(elemName) != null)
                return true;

            if (BodyLD == null || BodyLD.PouBase != null)
                return false;

            if (BodyLD.PouBase != null)
            {
                if (BodyLD.PouBase.Actions[elemName] != null)
                    return true;

                if (BodyLD.PouBase.Transitions[elemName] != null)
                    return true;
            }

            return false;
        }

        internal float ZoomedSmallSpace
        {
            get { return SmallSpace*MulScale/DivScale; }
        }

        /*
        internal int SpaceBetweenRungs
        {
            get { return spaceBetweenRungs; }
            set { SetSpaceBetweenRungs(value); }
        }*/

        internal float ZoomedSpaceBetweenRungs
        {
//            get { return SpaceBetweenRungs * MulScale / DivScale; }
            get { return SpaceBetweenRungs*MulScale/DivScale; }
        }

        internal int ContactRectangleWidth
        {
            get { return contactRectangleWidth; }
            set { SetContactRectangleWidth(value); }
        }

        internal float ZoomedContactRectangleWidth
        {
            get { return contactRectangleWidth*MulScale/DivScale; }
        }

        internal int ContactRectangleClientHeight
        {
            get { return contactRectangleClientHeight; }
            set { SetContactRectangleClientHeight(value); }
        }

        internal int ZoomedContactRectangleClientHeight
        {
            get { return (int) (contactRectangleClientHeight*MulScale/DivScale); }
        }

        internal int CoilCircleDiameter
        {
            get { return coilCircleDiameter; }
            set { SetCoilCircleDiameter(value); }
        }

        internal int ZoomedCoilCircleDiameter
        {
            get { return (int) (coilCircleDiameter*MulScale/DivScale); }
        }

        public float DivScale { get; set; }

        public float MulScale { get; set; }

        public int CursorOffsetX { get; set; }

        public int CursorOffsetY { get; set; }

        public int SmallSpace { get; set; }

        public float ZoomScale
        {
            get { return MulScale/DivScale; }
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

        internal void SetCoilCircleDiameter(int Value)
        {
            if ((Value > 0))
            {
                coilCircleDiameter = Value;
            }
        }

        internal void SetContactRectangleClientHeight(int Value)
        {
            if ((Value > 0))
            {
                contactRectangleClientHeight = Value;
            }
        }

        internal void SetContactRectangleWidth(int Value)
        {
            if ((Value > 0))
            {
                contactRectangleWidth = Value;
            }
        }

        public float MAX_ZOOM
        {
            get { return 8; }
        }

        public float MIN_ZOOM
        {
            get { return 1/4; }
        }

        public int LeftMargin { get; set; }

        public int RightMargin
        {
            get { return LeftMargin; }
        }

        public int TopMargin { get; set; }

        public int BottomMargin
        {
            get { return TopMargin; }
        }

        public int SpaceBetweenRungs { get; set; }

        
        public override void Detach()
        {
            ParentLadder = null;
        }
        public override void DoBeforeDelete()
        {
        }

        public void PreDispose()
        {
            foreach (LadderElement ladderElement in Elements)
            {
                ladderElement.PreDispose();
            };
        }

        public override void AttachTo(IContainerElement containerElement, AttachType attachType)
        {
            if (!(containerElement is Ladder))
                return;
            var ladder1 = (Ladder)containerElement;
            AttachTo(ladder1, attachType);
        }
    }

    public interface ISFCLDController
    {
        float DivScale { get; set; }
        float MulScale { get; set; }
        int CursorOffsetX { get; set; }
        int CursorOffsetY { get; set; }
        int SmallSpace { get; set; }
        float ZoomScale { set; get; }
        float MAX_ZOOM { get; }
        float MIN_ZOOM { get; }
        int LeftMargin { get; set; }
        int TopMargin { get; set; }
        int BottomMargin { get; }
        int RightMargin { get; }
    }
}