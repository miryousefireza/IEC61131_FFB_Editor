using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DeleteElementAction=DXS.PCE.FFB.SFCLD.DeleteElementAction;
using SetElementAction=DXS.PCE.FFB.SFCLD.SetElementAction;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// TLadderElement is base class for all visual ladder elements such as Coil, Contact, ...
    /// This class contains general properties/methods for ladder visual elements including
    /// virtual methods for drawing, computesize
    /// </summary> 
    [Serializable]
    public abstract class LadderElement : SFCLDElement, IEquatable<LadderElement>
    {
        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        protected LadderElement(Ladder ld)
        {
            subElements = new LadderElementCollection();
            ParentLadder = ld;
            editor = null;
            active = false;
            father = null;
            Name = ElemTypeName ?? "Unknown";
            ENI = false;
            eno = false;
            CurrentIndex = 0;
            Left = 0;
            Top = 0;
            width = 0;
            height = 0;
            if (ld != null)
                LocalId = ld.getNewID();
        }

        #endregion

        #region Fields

        protected bool breakPoint;
        protected bool eni;
        protected bool eno;
        protected string comment;

        protected string id;

        private bool isInactive;
        [NonSerialized] private Ladder ladder;
        private int localId;
        protected string name;
        private LadderElementCollection subElements;
        //protected string variable;

        protected Rectangle boundaryRect;

        #endregion

        #region Properties

        public override SFCLDElementCollection SubElements
        {
            get { return subElements; }
            set { subElements = (LadderElementCollection) value; }
        }

        [Browsable(false)]
        public override string Name
        {
            get { return name; }
            set { setName(value); }
        }

        [Browsable(false)]
        public virtual string ID
        {
            get { return id; }
            set { setID(value); }
        }

        internal bool Eof
        {
            get { return getEof(); }
        }

        internal bool Bof
        {
            get { return getBof(); }
        }

        internal float ZoomedWidth
        {
            get { return (width*Editor.MulScale/Editor.DivScale); }
        }

        internal float ZoomedHeight
        {
            get { return (height*Editor.MulScale/Editor.DivScale); }
        }

        //[Browsable(false)]
        //public virtual string Variable
        //{
        //    get { return variable; }
        //    set { SetVariable(value); }
        //}

        internal bool ENI
        {
            get { return eni; }
            set { setENI(value); }
        }

        internal bool ENO
        {
            get { return getENO(); }
            set { setENO(value); }
        }

        public override bool Active
        {
            get { return active; }
            set
            {
                active = value;
                if (Editor != null)
                    LadderEditor.RefreshLadder(this, false);
            }
        }

        [Browsable(true)]
        public virtual string Comment
        {
            get { return comment; }
            set { setComment(value); }
        }

        [Browsable(false)]
        public Ladder ParentLadder
        {
            get { return ladder; }
            set
            {
                ladder = value;
                foreach (LadderElement subElem in SubElements)
                    subElem.ParentLadder = value;
            }
        }


        [Browsable(false)]
        public string Hint
        {
            get
            {
                if (!Error)
                    return getHint();
                return Errors.Count > 0 ? Errors[0].Description : "";
            }
        }

        [Browsable(false)]
        public int ZoomedLeft
        {
            get { return (int) (Left*Editor.MulScale/Editor.DivScale); }
        }

        [Browsable(false)]
        public int ZoomedTop
        {
            get { return (int) (Top*Editor.MulScale/Editor.DivScale); }
        }

        [Browsable(false)]
        public List<LadderElement> AllSubElements
        {
            get
            {
                List<LadderElement> elems = getElements();
                return elems;
            }
        }

        [Browsable(false)]
        public abstract string ElemTypeName { get; }

        protected LadderEditor LadderEditor
        {
            get { return (LadderEditor) Editor; }
        }

        public LadderElement getLadderElement(int index)
        {
            return (LadderElement) getElement(index);
        }

        #endregion

        [Browsable(true)]
        public virtual bool BreakPoint
        {
            get { return breakPoint; }
            set
            {
                breakPoint = value;
                if (editor != null)
                    LadderEditor.RefreshLadder(this);
                try
                {
                    FbdFunctionBlock fb = null;
                    if (editor != null)
                        if (Editor != null && editor.MonitoredInstance != null &&
                            Editor.MonitoredInstance is FbdFunctionBlock)
                            fb = (FbdFunctionBlock) Editor.MonitoredInstance;
                    DebuggerDesignEngine.Instance.SetBreakPoint(fb,
                                                                new LadderProgrammingLocation(ParentLadder.BodyLD, this),
                                                                value);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        [Browsable(false)]
        public bool IsInactive
        {
            get { return isInactive; }
            set { setIsInactive(value); }
        }

        [Browsable(false)]
        public List<string> FunctionBasesNames
        {
            get
            {
                var result = new List<string>();
                foreach (LDFunction_FunctionBlockBase func in FunctionBases)
                    result.Add(func.InstanceName);
                return result;
            }
        }

        [Browsable(false)]
        public List<LDFunction_FunctionBlockBase> FunctionBases
        {
            get
            {
                var res = new List<SFCLDElement>();
                GetElementsOfType(typeof(LDFunction_FunctionBlockBase), res);
                var retVal = new List<LDFunction_FunctionBlockBase>();
                foreach(SFCLDElement cur in res)
                    retVal.Add((LDFunction_FunctionBlockBase)cur);
                return retVal;
            }
        }

        public void GetElementsOfType(Type type, ICollection<SFCLDElement> result)
        {
            if (type.IsInstanceOfType(this))
                result.Add(this);
            else
                foreach (LadderElement cur in SubElements)
                    cur.GetElementsOfType(type, result);
        }

        [Browsable(false)]
        public bool IsCurrent
        {
            get { return Active; }
            set { setIsCurrent(value); }
        }

        [Browsable(false)]
        public override Body ParentBody
        {
            get { return ParentLadder.BodyLD; }
        }

        [Browsable(false)]
        public override VariableManager VariableManager
        {
            get { return (ParentLadder == null) ? null : ParentLadder.VariableManager; }
        }

        [Browsable(false)]
        public override int LocalId
        {
            get { return localId; }
            set { setLocalId(value); }
        }

        #region IEquatable<LadderElement> Members

        public bool Equals(LadderElement ladderElement)
        {
            if (ladderElement == null) return false;
            if (!Equals(ParentLadder, ladderElement.ParentLadder)) return false;
            return localId == ladderElement.localId;
        }

        #endregion

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            IsCurrent = true;
           
        }

        public override void HitInactive()
        {
            IsInactive = true;
        }

        public override void RemoveActive_Inacitve()
        {
            IsCurrent = false;
            IsInactive = false;
        }

        public void SwapElements(int Index1, int Index2)
        {
            LadderElement tmp = getLadderElement(Index1);
            subElements[Index1] = subElements[Index2];
            subElements[Index2] = tmp;
        }


        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            if ( /*arg == SearchArg.Tag || */arg == SearchArg.All)
            {
                if (TypeAndClassAreEmpty(type, devClass) && !(this is LDRung))
                {
                    if (ProjectSearcher.isMatch(Name, txt) /*|| ProjectSearcher.isMatch(Variable, txt)*/)
                        result.Add(new SearchedLDElementItem(this, relatedNode));
                }
            }
            return result;
        }

        private static bool TypeAndClassAreEmpty(string type, string clas)
        {
            if ((type == null && clas != null) || (type != null && clas == null))
                return false;

            return ((type == null) || (type.Equals("") && clas.Equals("")) ||
                    (SearchUtil.isEmpty(type) && SearchUtil.isEmpty(clas)));
        }

        public virtual bool IsMatch(string tag, string type, string deviceOrClassName)
        {
            if ((type.Equals("") && deviceOrClassName.Equals("")) ||
                (SearchUtil.isEmpty(type) && SearchUtil.isEmpty(deviceOrClassName)))
                return ProjectSearcher.isMatch(/*Variable*/Name, tag);//TODO: 
            return false;
        }

        public abstract XmlElement SaveElement(XmlDocument doc, XmlElement parent);

        internal void SetEditor(LadderEditor Value)
        {
            editor = Value;
            for (int i = 0; i <= Count - 1; i++)
            {
                getElement(i).Editor = Value;
            }
        }

        public override void setSelected(bool Value)
        {
            setSelected(Value, true);
        }

        public void setSelected(bool Value, bool withSubElems)
        {
            try
            {
                int Index;
                if (selected != Value)
                {
                    selected = Value;
                    if ((Father == null) || ((Father != null) && (Father.Selected == false)))
                    {
                        if (Value)
                        {
                            LadderEditor.SelectElement(this);
                        }
                        else
                        {
                            LadderEditor.DeselectElement(this);
                        }
                    }
                }
                if (withSubElems)
                    for (Index = 0; Index <= Count - 1; Index ++)
                    {
                        getElement(Index).Selected = Value;
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal virtual void CopyParams(ref LadderElement ACopy)
        {
            ACopy.Editor = Editor;
            ACopy.Father = Father;
            ACopy.Name = Name;

            //if (!(this is LDFunction_FunctionBlockBase)) //TODO: Should Be done within inheritors
            //    ACopy.Variable = Variable;
            //else
            //    ((LDFunction_FunctionBlockBase) ACopy).SetVariable(Variable, "CopyOf" + Variable , true);

            ACopy.ENI = ENI;
            ACopy.ENO = ENO;
            ACopy.CurrentIndex = CurrentIndex;
            ACopy.Left = Left;
            ACopy.Top = Top;
            ACopy.Width = Width;
            ACopy.Height = Height;
            ACopy.Selected = false;
        }

        protected abstract LadderElement DoCreateCopy();

        internal virtual LadderElement CreateCopy(List<int> ids)
        {
            LadderElement ACopy = DoCreateCopy();
            if (ids != null && ParentLadder != null)
                ACopy.LocalId = ParentLadder.getNewID(ids);

            for (int i = 0; i < subElements.Count; i++)
            {
                var subElem = (LadderElement) SubElements[i];
                LadderElement subElemCopy = subElem.CreateCopy(ids);
                subElemCopy.Father = ACopy;
                ACopy.Add(subElemCopy, false);
            }
            CopyParams(ref ACopy);
            return ACopy;
        }

        internal LadderElement getElement(string pName)
        {
            LadderElement result = null;
            var elements = new LadderElementCollection();
            getElements();
            foreach (LadderElement elem in elements)
                if (elem.Name.ToUpper() == pName.ToUpper())
                    result = elem;
            return result;
        }

        // ----------- TLadderElement.IEdit -----------
        internal void setFather(LadderElement Value)
        {
            father = Value;
        }

        internal virtual bool AddAtFirst(LadderElement AElement, bool pushToStack)
        {
            return InsertAt(AElement, 0, pushToStack);
        }

        internal void Delete(bool pushToStack)
        {
            DeleteAt(CurrentIndex, pushToStack);
        }

        internal virtual void Clear()
        {
            //for (Index = 0; Index <= Count - 1; Index ++ )
            //{
            //    if ((getElement(Index) != null))
            //    {
            //        FElements[Index] = null;
            //    }
            //}
            if (subElements != null)
            {
                subElements.Clear();
            }
            currentIndex = 0;
        }

        internal int IndexOf(LadderElement AElement)
        {
            int result = subElements.IndexOf(AElement);
            return result;
        }

        private bool getEof()
        {
            bool result = CurrentIndex >= (Count - 1);
            return result;
        }

        internal bool getBof()
        {
            bool result = CurrentIndex <= 0;
            return result;
        }

        internal LadderElement getElementByID(string AnID)
        {
            int Index;
            LadderElement result = null;
            for (Index = 0; Index <= Count - 1; Index ++)
            {
                if ((getLadderElement(Index).ID == AnID))
                {
                    result = getLadderElement(Index);
                    break;
                }
                result = getLadderElement(Index).getElementByID(AnID);
                if ((result != null))
                {
                    break;
                }
            }
            return result;
        }

        public override void Select()
        {
            Select(true);
        }

        public void Select(bool withSubElems)
        {
            try
            {
                int Index;
                setSelected(true, withSubElems);
                if (withSubElems)
                    for (Index = 0; Index <= Count - 1; Index ++)
                    {
                        LadderElement le = getLadderElement(Index);
                        if (le != null)
                            le.Select();
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void DeSelect()
        {
            int Index;
            Selected = false;
            for (Index = 0; Index <= Count - 1; Index ++)
            {
                getElement(Index).DeSelect();
            }
        }

        public override void Activate()
        {
            int Index;
            active = true;
            for (Index = 0; Index <= Count - 1; Index ++)
            {
                getElement(Index).Activate();
            }
        }

        public override void DeActivate()
        {
            int Index;
            active = false;
            for (Index = 0; Index <= Count - 1; Index ++)
            {
                getElement(Index).DeActivate();
            }
        }

        public override SFCLDElement HitTest(int x, int y)
        {
            LadderElement result;
            if ((x >= Left) && (x < Right) && (y >= Top) && (y < Bottom))
            {
                // // x, y is in bounding rectangle of object
                LadderElement tmpLE = null;
                foreach (LadderElement elem in subElements)
                {
                    tmpLE = (LadderElement) elem.HitTest(x, y);
                    if ((tmpLE != null))
                    {
                        break;
                    }
                }
                result = tmpLE ?? this;
            }
            else
            {
                result = null;
            }
            return result;
        }

        public SFCLDElement HitTestX(int x)
        {
            LadderElement result;
            if ((x >= Left) && (x < Left + Width))
            {
                // // x, y is in bounding rectangle of object
                LadderElement tmpLE = null;
                int Index;
                for (Index = 0; Index <= Count - 1; Index ++)
                {
                    tmpLE = (LadderElement) ((LadderElement) getElement(Index)).HitTestX(x);
                    if ((tmpLE != null))
                    {
                        break;
                    }
                }
                result = tmpLE ?? this;
            }
            else
            {
                result = null;
            }
            return result;
        }

        public override void RefreshLadderEditor()
        {
            SFCLDEditorBase relatedEditor;
            if (ParentLadder != null && (relatedEditor = ParentLadder.Editor) != null)
            {
                relatedEditor.RefreshParent();
                relatedEditor.ComputeSize();
                relatedEditor.Refresh();
            }
        }
        
        public override void SelectRegion(int x1, int y1, int x2, int y2)
        {
            var box = new Rectangle(x1, y1, (x2 - x1), (y2 - y1));
            var itm = new Rectangle(Left, Top, Width, Height);
            if (RectangleOverlap(itm, box, false))
            {
                if ((Count <= 0) || RectangleInside(itm, box))
                {
                    Select();
                }
                int Index;
                for (Index = 0; Index <= Count - 1; Index ++)
                {
                    getElement(Index).SelectRegion(x1, y1, x2, y2);
                }
            }
        }

        // --------- TLadderElement.IDraw ---------

        public override void Draw(TDrawMode drawMode, Rectangle drawRect)
        {
            Editor.SetDrawMode(drawMode);
            int savedLeft = 0;
            int savedTop = 0;
            if (drawMode == TDrawMode.Outline)
            {
                savedLeft = Left;
                savedTop = Top;
                Left = drawRect.Left;
                Top = drawRect.Top;
            }

            Draw();

            if (drawMode == TDrawMode.Outline)
            {
                Left = savedLeft;
                Top = savedTop;
            }
        }


        internal static bool RectangleOverlap(Rectangle R1, Rectangle R2)
        {
            return true;
//			bool result = false;
//			result = !((R2.Right < R1.Left) || (R2.Left > R1.Right) || (R2.Bottom < R1.Top) || (R2.Top > R1.Bottom));
//			return result;
        }

        internal static bool RectangleOverlap(RectangleF R1, RectangleF R2, bool dontcare)
        {
            //return true;
            bool result = !((R2.Right < R1.Left) || (R2.Left > R1.Right) || (R2.Bottom < R1.Top) || (R2.Top > R1.Bottom));
            return result;
        }

        internal static bool RectangleInside(Rectangle R1, Rectangle R2)
        {
            bool result = ((R2.Left <= R1.Left) && (R2.Right >= R1.Right) && (R2.Top <= R1.Top) && (R2.Bottom >= R1.Bottom));
            return result;
        }

        internal void setID(string Value)
        {
            id = Value;
        }

        internal void setName(string Value)
        {
            //todoL: check it
            if (ParentLadder != null)
            {
                int i = 0;
                while (ParentLadder.ElementNameExists(Value + i, this))
                    i++;
                name = Value + i;
            }

            if (Value == "")
            {
                name = " ";
            }
            name = Value;
        }

        internal void setENI(bool Value)
        {
            eni = Value;
        }

        internal bool getENO()
        {
            bool result;
            Process();
            result = eno;
            return result;
        }

        internal virtual void Process()
        {
            eno = ENI;
        }

        internal void setENO(bool Value)
        {
            eno = Value;
        }

        //internal virtual int NoOfBindings(string aVar)
        //{
        //    int result;
        //    int Index;
        //    result = 0;
        //    if (Variable == aVar)
        //    {
        //        result = result + 1;
        //    }
        //    for (Index = 0; Index <= Count - 1; Index ++)
        //    {
        //        result = result + getLadderElement(Index).NoOfBindings(aVar);
        //    }
        //    return result;
        //}

        public override string ToString()
        {
            return Name;
        }

        public override bool Accepts(SFCLDElement element)
        {
            return false;
        }

        protected virtual string getHint()
        {
            return LadderBaseTypes.ElementTypeToString(LadderBaseTypes.GetElementType(this));
        }

        public override bool Check()
        {
            bool result = true;
//            errorDescriptions.Clear();
            if (!(this is LDRung || this is LDOR || this is LDReturn) && !NameValidityChecker.IsValidStructurally(Name, StructureType.Element))
            {
                string errorMessage = "Element Name Not Valid \"" + Name + "\"";
                AddError(errorMessage);

                result = false;
            }
            foreach (LadderElement le in SubElements)
            {
                if (!le.Check())
                    result = false;
            }
            return result;
        }

        public override bool CanDelete(SFCLDElement child)
        {
            return true;
        }

        public bool IsDescendantOf(LadderElement parent)
        {
            var tmpFather = (LadderElement) Father;
            while (tmpFather != null)
            {
                if (tmpFather == parent)
                    return true;
                tmpFather = (LadderElement) tmpFather.Father;
            }
            return false;
        }

        public override void getCheckErrorsRecursive(ErrorElementCollection errors)
        {
            if(Errors!= null)
                foreach (var err in Errors)
                    errors.Add(err);
            foreach (LadderElement e in SubElements)
            {
                try
                {
                    e.getCheckErrorsRecursive(errors);
                }
                catch (Exception e1)
                {
                    MainManager.WriteError(e1);
                }
            }
        }

        public virtual List<LadderElement> getElements()
        {
            try
            {
                List<LadderElement> res = new List<LadderElement>();
                if (res.IndexOf(this) < 0)
                    res.Add(this);
                foreach (LadderElement elem in subElements)
                    res.AddRange(elem.getElements().ToArray());
                return res;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public virtual void CreateInstance(ArrayList HeaderList, ref string code, ref string Header)
        {
        }

        protected void Draw_Debugging(PointF topLeftLocation)
        {
            if (editor == null)
                return;

            DrawBreakPoint(topLeftLocation);

            DrawActive_Inactive(topLeftLocation);
        }

        protected void Draw_Debugging(PointF BPTopLeftLocation, PointF arrowTopLeftLocation)
        {
            if (editor == null)
                return;

            DrawBreakPoint(BPTopLeftLocation);

            DrawActive_Inactive(arrowTopLeftLocation);
        }

        private void DrawActive_Inactive(PointF topLeftLocation)
        {
            if (IsCurrent || IsInactive)
            {
                Color ArrowColor;
                if (IsCurrent)
                    ArrowColor = Color.Yellow;
                else
                    ArrowColor = Color.Gray;
                LadderEditor.DrawLeftArrow(true, topLeftLocation.X + 7, topLeftLocation.Y - 15,
                                           topLeftLocation.X + 30,
                                           topLeftLocation.Y - 15 + 13,
                                           ArrowColor);
            }
        }

        private void DrawBreakPoint(PointF topLeftLocation)
        {
            int bpRad = 5;
            if (BreakPoint)
                LadderEditor.DrawRoundEllipse(true, (int) (topLeftLocation.X - editor.SmallSpace/2),
                                              (int) (topLeftLocation.Y - editor.SmallSpace/2),
                                              (int) (topLeftLocation.X - editor.SmallSpace/2 + bpRad),
                                              (int) (topLeftLocation.Y - editor.SmallSpace/2 + bpRad), Color.Red);
        }

        protected void RefreshGrid()
        {
            if (editor != null && editor.PropertyGrid != null)
                editor.PropertyGrid.Refresh();
        }

        protected void RefreshRelatedEditor()
        {
            if(editor != null)
                editor.Refresh();
        }

        /// <summary>
        /// This method sets the fathers of children to this element
        /// This is used when object is serialized and father lost for that
        /// This method called recursively to make all discendant's father
        /// </summary>
        public void SetChildrenFather()
        {
            foreach (LadderElement elem in SubElements)
            {
                elem.Father = this;
                elem.SetChildrenFather();
            }
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj as LadderElement);
        }

        public virtual void RenameVariableInstances(string oldVarName, string newVarName,
                                                    CompositeUndoRedoAction compAction)
        {
            foreach (LadderElement le in SubElements)
                le.RenameVariableInstances(oldVarName, newVarName, compAction);
        }

        public override void ApplyRenameVariable(string oldVarName, string NewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void RemoveImplicitVariables()
        {
        }

        public override void AddImplicitVariables(VariableManager variableManager)
        {
        }
        public override void AddImplicitVariables()
        {
            if (ParentLadder != null)
                AddImplicitVariables(ParentLadder.VariableManager);
        }

        public void ShiftElement(int srcIndex, int destIndex)
        {
            int count = subElements.Count;
            if (srcIndex == destIndex || srcIndex >= count || destIndex > count)
                return;

            LadderElement toBeMoved = getLadderElement(srcIndex);
            subElements.RemoveAt(srcIndex);

            if (destIndex == count)
                subElements.Add(toBeMoved);
            else
                subElements.Insert(destIndex, toBeMoved);
        }

        public override bool AddChild(SFCLDElement newChild, int index, Point position, CompositeSFCLDAction composite)
        {
            if (!Accepts(newChild) && Father != null)
                return Father.AddChild(newChild, Father.IndexOf(this), position, composite);
            if (Father != null || this is Ladder)
            {
                if (this is LDRung)
                {
                    var rung = this as LDRung;
                    if (rung != null && rung.ElemBeforePartialSelectionIndex > -2)
                    {
                        index = rung.ElemBeforePartialSelectionIndex;
                        rung.ElemBeforePartialSelectionIndex = -2;
                    }
                }
                else if (index == -1)
                {
                    bool insertAtLeft;

                    if (LadderBaseTypes.GetElementType((LadderElement) newChild) == LadderElementType.Rung)
                        insertAtLeft = ((position.Y)*Editor.DivScale/Editor.MulScale + Editor.YOffset) <
                                       (Top + 2*Height/3);
                    else
                        insertAtLeft = ((position.X)*Editor.DivScale/Editor.MulScale + Editor.XOffset) <
                                       (Left + Width/2);

                    index = (insertAtLeft) ? -1 : Count - 1;
                }
                // Keep existing "LDJump" & "LDReturn" in the rightmost position
                if (Father != null && index > 0)
                {
                    var preElement = (LadderElement) SubElements[index - 1];
                    if (preElement is LDJump || preElement is LDReturn)
                    {
                        index = index - 1;
                    }
                }
                //When a new element is being added, "LDJump" & "LDReturn" should remain in rightmost position
                if (newChild is LDJump || newChild is LDReturn)
                    index = Count - 1;

                InsertAt(newChild, index + 1, composite);
                return true;
            }
            return false;
        }

        public override void AttachTo(SFCLDElement parent, List<int> newlyAddedIDs, List<string> newlyAddedNames)
        {
            if (!(parent is Ladder))
                return;
            var newParent = (Ladder) parent;
            for (int i = subElements.Count - 1; i >= 0; i--)
            {
                subElements[i].Father = this;
                getElement(i).AttachTo(newParent, newlyAddedIDs, newlyAddedNames);
            }

            if (Editor != null && Editor.LastClipboardActionIsCopy)
            {
                if (newParent.ElementNameExists(Name, newParent, newlyAddedNames))
                    Name = newParent.BodyLD.getNewElemName(Name);

                if (newParent.IDExists(LocalId, newlyAddedIDs))
                    LocalId = newParent.getNewID(newlyAddedIDs);

                newlyAddedIDs.Add(LocalId);
                if(newlyAddedNames != null)
                    newlyAddedNames.Add(Name.ToLowerInvariant());
            }
            ParentLadder = newParent;
        }

        public override void AddError(string errrorDesc)
        {
            AddError(new LadderErrorElement(errrorDesc,this));
        }

        #region Undoables

        internal void setElement(int Index, LadderElement Value)
        {
            if (subElements[Index] != Value)
            {
                PushAction(new SetElementAction(this, Index, subElements[Index], Value));
                subElements[Index] = Value;
            }
        }

        public override bool InsertAt(SFCLDElement element, int index, bool pushToStack)
        {
            if (Accepts(element))
            {
                element.Father = this;
                // Keep existing "LDJump" & "LDReturn" in the rightmost position
                if (index > 0)
                {
                    var preElement = (LadderElement) SubElements[index - 1];
                    if (preElement is LDJump || preElement is LDReturn)
                        index--;
                }
                subElements.Insert(index, element);
                CurrentIndex = index;
                if (pushToStack)
                    PushAction(new InsertElementAction(this, element, index));
                return true;
            }
            return false;
        }

        public override void DeleteAt(int index, CompositeUndoRedoAction action)
        {
            if (CanDelete(SubElements[index]))
            {
                var DeleteElem = (LadderElement) SubElements[index];

                for (int i = DeleteElem.Count - 1; i >= 0; i--)
                    DeleteElem.DeleteAt(i, action);

                DeleteElem.RemoveImplicitVariables();
                action.AddAction(new DeleteElementAction(this, DeleteElem, index));
                subElements.RemoveAt(index);
                if (CurrentIndex >= index)
                    CurrentIndex--;
            }
        }

        internal void setIsCurrent(bool value)
        {
            Active = value;
            RefreshGrid();
        }

        private void setLocalId(int value)
        {
            localId = value;
            RefreshGrid();
        }

        internal void setIsInactive(bool value)
        {
            //   PushAction(new PropertyChangedAction(this, "IsInactive", isInactive, value));
            isInactive = value;
            if (editor != null)
                LadderEditor.RefreshLadder(this);
            RefreshGrid();
        }

        internal void setComment(string Value)
        {
            if (comment != Value)
            {
                //PushAction(new PropertyChangedAction(this, "Comment", comment, Value));
                comment = Value;
                RefreshGrid();
            }
        }

        //public virtual void SetVariable(string Value)
        //{
        //    if (variable != Value)
        //    {
        //        variable = Value;
        //    }
        //    if (Editor != null)
        //    {
        //        Editor.Refresh();
        //        LadderEditor.RefreshLadder(this);
        //        RefreshGrid();
        //    }
        //}

        #endregion

        public bool isHighlighted()
        {
            return (DrawMode == TDrawMode.Error ||
                    DrawMode == TDrawMode.HighLightError ||
                    DrawMode == TDrawMode.Highlight);
        }

        public override void Detach()
        {
            ParentLadder = null;
        }
        public override void DoBeforeDelete()
        {
        }

        public override void AttachTo(IContainerElement containerElement, AttachType attachType)
        {
            if (!(containerElement is Ladder))
                return;
            var sfc1 = (Ladder)containerElement;
            AttachTo(sfc1, attachType);
        }

        public void PreDispose()
        {
            foreach (LadderElement ladderElement in SubElements)
            {
                ladderElement.PreDispose();
            }
            ladder = null;
            editor = null;
        }
    }

    public class MoveLadderElementAction : UndoRedo.Action, IGraphicalAction
    {
        private readonly int destIndex;
        private readonly LadderElement ParentElement;
        private readonly int srcIndex;

        public LadderEditor RelatedEditor
        {
            get
            {
                return owner as LadderEditor;
            }
        }
        public MoveLadderElementAction(LadderElement ParentElem, int srcIndex, int destIndex, LadderEditor relatedEditor)
            : base(relatedEditor)
        {
            this.ParentElement = ParentElem;
            this.srcIndex = srcIndex;
            this.destIndex = destIndex;
        }

        public override void Undo()
        {
            ParentElement.ShiftElement(destIndex, srcIndex);
            ParentElement.SubElements[srcIndex].Select();
            RelatedEditor.Modified = true;
            RelatedEditor.RefreshLadder(this);
        }

        public override void Redo()
        {
            ParentElement.ShiftElement(srcIndex, destIndex);
            ParentElement.SubElements[destIndex].Select();
            RelatedEditor.Modified = true;
            RelatedEditor.RefreshLadder(this);
        }
    }
}
