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
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using Action=DXS.PCE.UndoRedo.Action;


namespace DXS.PCE.FFB.SFC
{
    public delegate void TOnDeleteElement(Object Sender, SFCElement AElement);

    [Serializable]
    public abstract class SFCElement : SFCLDElement, IEnumerable, IEquatable<SFCElement>, ICloneable
    {
        #region Constructors

        protected SFCElement(SFC sfc) : this(sfc, false)
        {
        }

        protected SFCElement(SFC sfc, bool isCopied)
        {
            subElements = new SFCElementCollection();
            ParentSFC = sfc;
            if (sfc != null)
                SetName(sfc.BodySFC.getNewElemName(ElemTypeName), isCopied);
            if (sfc != null)
                LocalId = ParentSFC.getNewID();
        }

        public override void AddError(string errrorDesc)
        {
            AddError(new SFCErrorElement(errrorDesc, this));
        }

        #endregion

        #region Properties

        protected string name;
        [NonSerialized] private SFC sfc;

        internal bool Eof
        {
            get { return getEof(); }
        }

        internal bool Bof
        {
            get { return getBof(); }
        }

        internal int PowerLineStartPos
        {
            get { return FPowerLineStartPos; }
        }

        internal int ZoomedLeft
        {
            get { return (int) (left*Editor.MulScale/Editor.DivScale); }
            set { setLeft(value); }
        }

        internal int ZoomedTop
        {
            get { return (int) (top*Editor.MulScale/Editor.DivScale); }
        }

        [Browsable(false)]
        public int ZoomedHeight
        {
            get { return (int) (Height*Editor.MulScale/Editor.DivScale); }
        }

        [Browsable(false)]
        public int ZoomedWidth
        {
            get { return (int) (Width*Editor.MulScale/Editor.DivScale); }
        }

        [Browsable(false)]
        public override bool Active
        {
            get { return active; }
            set { setActive(value); }
        }

        [ToBeSaved]
        public virtual string Comment
        {
            get { return comment; }
            set { setComment(value); }
        }

        [Browsable(false)]
        public SFC ParentSFC
        {
            get { return sfc; }
            set
            {
                sfc = value;
                foreach (SFCElement subElem in SubElements)
                    subElem.ParentSFC = value;
            }
        }

        [Browsable(false)]
        public SFCElement Parent
        {
            get
            {
                var elements = ParentSFC.getElements();
                foreach (SFCElement elem in elements)
                    if (elem.subElements.IndexOf(this) >= 0)
                        return elem;
                return null;
            }
        }

        //[Browsable(true)]
        //[
        //    Description("Name of the Element"),
        //    Category("Data"),
        //    //            System.ComponentModel.DisplayName("Name")
        //]
        [Logical]
        [Variable]
        [Graphical]
        [Browsable(false)]
        public override string Name
        {
            get { return name; }
            set { SetName(value); }
        }

        protected Font font
        {
            get { return Editor.Font; }
        }

        [Browsable(false)]
        public abstract string ElemTypeName { get; }

        [Browsable(false)]
        public virtual string Variable
        {
            get { return variable; }
            set { setVariable(value); }
        }

        public override SFCLDElementCollection SubElements
        {
            get { return subElements; }
            set { subElements = (SFCElementCollection) value; }
        }

        [Browsable(false)]
        public string Hint
        {
            get
            {
                if (!Error)
                    return getHint();
                if (Errors.Count > 0)
                    return Errors[0].Description;
                return "";
            }
        }

        protected virtual void SetName(string Value)
        {
            SetName(Value, false);
        }

        protected virtual void SetName(string Value, bool isCopied)
        {
            if (!isCopied && ParentSFC != null)
            {
                if (ParentSFC.ElementNameExists(Value, this))
                    return;
            }
            if (name != Value)
            {
                name = Value;
                RefreshGrid();
            }
        }

        #endregion

        #region Protected Fields

        protected string comment;
        [NonSerialized] protected int FPowerLineStartPos;
        [NonSerialized] protected int localId;
        private SFCElementCollection subElements;

        protected string variable;

        #endregion

        #region Field Methods

        [Browsable(false)]
        public SFCEditor SFCEditor
        {
            get { return (SFCEditor) Editor; }
        }

        protected SFCElement CurrentSFC
        {
            get { return (SFCElement) Current; }
        }

        protected void setEditor(SFCEditor Value)
        {
            int i;
            editor = Value;
            for (i = 0; i <= Count - 1; i++)
            {
                getElement(i).Editor = Value;
            }
        }

        public override void setSelected(bool value)
        {
            if (selected != value)
            {
                selected = value;
                if ((Father == null) || ((Father != null) && (Father.Selected == false)) && Editor != null)
                {
                    if (value)
                    {
                        SFCEditor.ElementWasSelected(this);
                    }
                    else
                    {
                        SFCEditor.ElementWasDeSelected(this);
                    }
                }
            }
            foreach (SFCElement subElem in subElements)
            {
                subElem.Selected = value;
            }
        }

        protected void setFather(SFCElement Value)
        {
            father = Value;
        }

        /// <summary>
        /// Number of aggregated SFCElements
        /// </summary>
        /// <returns></returns>
        protected bool getEof()
        {
            return CurrentIndex >= (Count - 1);
        }

        public SFCElement getSFCElement(int index)
        {
            return (index >= 0 && index < Count) ? (SFCElement) SubElements[index] : null;
        }

        protected bool getBof()
        {
            return CurrentIndex <= 0;
        }

        private void setActive(bool Value)
        {
            active = Value;
            if (Editor != null)
                SFCEditor.RefreshSFC(this, false);
            RefreshGrid();
        }

        #endregion

        #region Public Methods

        public override bool Accepts(System.Enum elemType)
        {
            return false;
        }

        public override bool CanDelete(SFCLDElement AElement)
        {
            return false;
        }

        public virtual void Clear()
        {
            subElements.Clear();
            currentIndex = 0;
        }

        public int IndexOf(SFCElement AElement)
        {
            return subElements.IndexOf(AElement);
        }

        public override void Select()
        {
            Selected = true;
        }

        public override void DeSelect()
        {
            Selected = false;
        }

        public override SFCLDElement HitTest(int x, int y)
        {
            if ((x >= Left) && (x < Left + Width) && (y >= Top) && (y < Top + Height))
                // x, y is in bounding rectangle of object
            {
                SFCElement tmpLE = null;
                for (int Index = 0; Index <= Count - 1; Index++)
                {
                    tmpLE = (SFCElement) SubElements[Index].HitTest(x, y);
                    if ((tmpLE != null))
                    {
                        break;
                    }
                }
                if (tmpLE == null && (this is SFCBranch || this is SFCAND || this is SFCOR))
                {
                    int space = Editor.SmallSpace;
                    if (SubElements.Count == 0 && (x > Left + space || x < Left - space))
                        return null;
                    if ((x > Left + PowerLineStartPos + Editor.SmallSpace) ||
                        (x < Left + PowerLineStartPos - Editor.SmallSpace)
                        /*||
                        (y > Top + Editor.SmallSpace) &&
                        (y < Top + Height - Editor.SmallSpace)*/)
                        return null;
                }
                if (tmpLE == null) // if no subelement contains x,y
                {
                    return this;
                }
                return tmpLE;
            }
            return null;
        }

        public SFCElement HitTestY(int y)
        {
            if ((y >= Top) && (y < Top + Height)) // x, y is in bounding rectangle of object
            {
                SFCElement tmpSFCE = null;
                for (int Index = 0; Index <= Count - 1; Index++)
                {
                    tmpSFCE = ((SFCElement) SubElements[Index]).HitTestY(y);
                    if ((tmpSFCE != null))
                    {
                        break;
                    }
                }
                if (tmpSFCE == null) // if no subelement contains x,y
                {
                    return this;
                }
                return tmpSFCE;
            }
            return null;
        }

        public override void SelectRegion(int x1, int y1, int x2, int y2)
        {
            var itm = new Rectangle(Left, Top, Width, Height);
            var box = new Rectangle(x1, y1, x2 - x1, y2 - y1);
            //DeSelect(); //ke
            if (RectangleOverlap(itm, box, false))
            {
                if ((Count <= 0) || RectangleInside(itm, box) ||
                    (this is SFCStep) && (Math.Min(x1, x2) < Left + 2*PowerLineStartPos))
                {
                    Select();
                }
                for (int Index = 0; Index <= Count - 1; Index ++)
                {
                    SubElements[Index].SelectRegion(x1, y1, x2, y2);
                }
            }
        }

        public override void Activate()
        {
            if (active)
                return;
            active = true;
            foreach (SFCElement subElem in subElements)
            {
                subElem.Activate();
            }
        }

        public override void DeActivate()
        {
            if (!active)
                return;
            active = false;
            foreach (SFCElement subElem in SubElements)
            {
                subElem.DeActivate();
            }
        }
        public override void Draw(TDrawMode drawMode, Rectangle drawRect)
        {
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
            Location = new PointF(Left, Top);
        }

        public override void Draw()
        {
            int xBase = Left + PowerLineStartPos;
            GoToFirst();
            int y = Top;
            for (int Index = 1; Index <= Count; Index++)
            {
                Current.Left = xBase - ((SFCElement) Current).PowerLineStartPos;
                Current.Top = y;
                var currentRect = new Rectangle(Current.Left, Current.Top, Current.Width, Current.Height);


                //if (RectangleOverlap(SFCEditor.VisibleArea, currentRect))
                {
                    if (DrawMode == TDrawMode.Outline)
                        Current.Draw(DrawMode, currentRect);
                    else
                        Current.Draw();
                }
                y += Current.Height;
                GoToNext();
            }
        }
        public void DrawPartialOn(Rectangle partialRectangle)
        {
            int xBase = Left + PowerLineStartPos;
            GoToFirst();
            int y = Top;
            for (int Index = 1; Index <= Count; Index++)
            {
                Current.Left = xBase - ((SFCElement) Current).PowerLineStartPos;
                Current.Top = y;
                var currentRect = new Rectangle(Current.Left, Current.Top, Current.Width, Current.Height);
                var targetRect = new Rectangle(Current.Left-partialRectangle.Left, Current.Top-partialRectangle.Top, Current.Width, Current.Height);

                
                if (RectanglesOverlap(partialRectangle, currentRect))
                {
                    Current.DrawAt(targetRect);
                }
                y += Current.Height;
                GoToNext();
            }
        }

        public override void ComputeSize()
        {
            int tmpCurrentIndex = CurrentIndex;
            width = 0;
            height = Editor.SmallSpace;
            FPowerLineStartPos = 0;
            GoToFirst();
            for (int i = 1; i <= Count; i++)
            {
                Current.ComputeSize();
                height += Current.Height;
                FPowerLineStartPos = Math.Max(FPowerLineStartPos, CurrentSFC.PowerLineStartPos);
                width = Math.Max(width, FPowerLineStartPos + Current.Width - CurrentSFC.PowerLineStartPos);
                GoToNext();
            }
            GoToFirst();
            for (int i = 1; i <= Count; i++)
            {
                width = Math.Max(width, FPowerLineStartPos + Current.Width - CurrentSFC.PowerLineStartPos);
                GoToNext();
            }
            CurrentIndex = tmpCurrentIndex;
            width = Math.Max(width, 2*SFCEditor.SpaceBetweenBranches);
            FPowerLineStartPos = Math.Max(FPowerLineStartPos, SFCEditor.SpaceBetweenBranches);
            CurrentIndex = tmpCurrentIndex;
        }

        public void SetChildrenFather()
        {
            foreach (SFCElement elem in SubElements)
            {
                elem.Father = this;
                elem.SetChildrenFather();
            }
        }

        public abstract XmlElement SaveElement(XmlDocument doc);

        #endregion

        #region Protected Methods

        protected virtual void CopyParams(ref SFCElement ACopy)
        {
            ACopy.Editor = Editor;
            ACopy.Father = Father;
            ACopy.active = active;
            //ACopy.FVariable = FVariable;
            ACopy.CurrentIndex = CurrentIndex;
            ACopy.Left = Left;
            ACopy.Top = Top;
            ACopy.Width = Width;
            ACopy.Height = Height;
            ACopy.Selected = false;
        }

        public SFCElement CreateCopy(List<int> ids, bool isExactCopy)
        {
            SFCElement ACopy = DoCreateCopy();
            if (isExactCopy)
            {
                ACopy.SetName(Name, true);
                ACopy.setLocalId(LocalId);
            }
            else if (ids != null)
                ACopy.LocalId = ParentSFC.getNewID(ids);

            if (this is SFCOR || this is SFCAND || this is SFCORBranch || this is SFCANDBranch)
                for (int i = 0; i <= subElements.Count - 1; i++)
                    CopySubElement(isExactCopy, ACopy, ids, i);
            else
                for (int i = subElements.Count - 1; i >= 0; i--)
                    CopySubElement(isExactCopy, ACopy, ids, i);

            CopyParams(ref ACopy);
            return ACopy;
        }

        private void CopySubElement(bool isExactCopy, SFCElement ACopy, List<int> ids, int i)
        {
            SFCElement subelem = getSFCElement(i);
            SFCElement sfcelement = subelem.CreateCopy(ids, isExactCopy);
            sfcelement.Father = ACopy;
            ACopy.Add(sfcelement, false);
        }

        protected virtual SFCElement DoCreateCopy()
        {
            return null;
        }

        public virtual SFCElement DoCreateExactCopy()
        {
            SFCElement copied = CreateCopy(null, true);
            copied.SetName(Name, true);
            copied.setLocalId(LocalId);
            return copied;
        }
        public static bool IntervalOverlap(int Intvl1Start,int Intvl1Length,int Intvl2Start,int Intvl2Length)
        {
            return ((Intvl1Start >= Intvl2Start && Intvl1Start <= Intvl2Start + Intvl2Length) ||
                   (Intvl1Start + Intvl1Length >= Intvl2Start &&
                    Intvl1Start + Intvl1Length <= Intvl2Start + Intvl2Length))||
                    ((Intvl2Start >= Intvl1Start && Intvl2Start <= Intvl1Start + Intvl1Length) ||
                   (Intvl2Start + Intvl2Length >= Intvl1Start &&
                    Intvl2Start + Intvl2Length <= Intvl1Start + Intvl1Length)); 
        }
        public static bool RectanglesOverlap(Rectangle r1,Rectangle r2)
        {
            return IntervalOverlap(r1.Left, r1.Width, r2.Left, r2.Width) &&
                   IntervalOverlap(r1.Top, r1.Height, r2.Top, r2.Height);
        }
        //protected static bool RectangleOverlap(Rectangle R1, Rectangle R2)
        //{
        //    return true;
        //    //			return !((R2.Right < R1.Left) || (R2.Left > R1.Right) || (R2.Bottom < R1.Top) || (R2.Top > R1.Bottom));
        //}

        protected static bool RectangleOverlap(Rectangle R1, Rectangle R2, bool DontCare)
        {
            return !((R2.Right < R1.Left) || (R2.Left > R1.Right) || (R2.Bottom < R1.Top) || (R2.Top > R1.Bottom));
        }

        protected static bool RectangleInside(Rectangle R1, Rectangle R2)
        {
            return ((R2.Left <= R1.Left) && (R2.Right >= R1.Right) && (R2.Top <= R1.Top) && (R2.Bottom >= R1.Bottom));
        }

        #endregion

        #region Undoables

        public void setElement(int Index, SFCElement Value)
        {
            if (subElements[Index] != Value)
            {
                PushAction(new SetElementAction(this, Index, subElements[Index], Value));
                subElements[Index] = Value;
            }
        }

        public override bool InsertAt(SFCLDElement element, int index, bool pushToStack)
        {
            var all = new CompositeSFCLDAction();
            bool res = InsertAt(element, index, all);
            if (pushToStack)
                PushAction(all);
            return res;
        }

        public override void RefreshLadderEditor()
        {
            SFCLDEditorBase relatedEditor;
            if (ParentSFC != null && (relatedEditor = ParentSFC.Editor) != null)
            {
                relatedEditor.RefreshParent();
                relatedEditor.ComputeSize();
                relatedEditor.Refresh();
            }
        }

        public override void DeleteAt(int index, CompositeUndoRedoAction action)
        {
            if (CanDelete(SubElements[index]))
            {
                var DeleteElem = (SFCElement) SubElements[index];

                for (int i = DeleteElem.Count - 1; i >= 0; i--)
                    DeleteElem.DeleteAt(i, action);

                DeleteElem.RemoveImplicitVariables();
                if(action != null)
                action.AddAction(new DeleteElementAction(this, DeleteElem, index));
                subElements.RemoveAt(index);
                if (CurrentIndex >= index)
                    CurrentIndex--;
            }
        }

        protected virtual void setVariable(string Value)
        {
            if (variable != Value)
            {
                variable = Value;
                RefreshGrid();
            }
        }

        private void setComment(string Value)
        {
            if (comment != Value)
            {
                comment = Value;
                RefreshGrid();
            }
        }

        #endregion

        #region Other Methods

        protected virtual string getHint()
        {
            return "";
        }

        public override bool Check()
        {
            //    Errors.Clear();
            bool result = true;
            
            try
            {
                foreach (SFCElement subElem in subElements)
                {
                    try
                    {
                        if (!subElem.Check())
                        {
                            result = false;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e); //"SFC.Check:" +e.Message);
            }
            return result;
        }

        public override void getCheckErrorsRecursive(ErrorElementCollection errors)
        {
            try
            {
                foreach (var err in Errors)
                    errors.Add(err);
                foreach (SFCElement e in SubElements)
                {
                    e.getCheckErrorsRecursive(errors);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public virtual bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            return false;
        }

        public virtual List<SFCElement> getElements()
        {
            try
            {
                var res = new List<SFCElement>();
                if (res.IndexOf(this) < 0)
                    res.Add(this);
                foreach (SFCElement elem in subElements)
                    res.AddRange(elem.getElements().ToArray());
                return res;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        internal virtual void getEndChildSteps(ref List<SFCElement> EndchildSteps)
        {
            if (subElements.Count == 0)
                return;
            int index = subElements.Count - 1;
            SFCElement element = getSFCElement(index);
            if (element is SFCStep)
            {
                EndchildSteps.Add(element);
            }
            else element.getEndChildSteps(ref EndchildSteps);
        }

        #endregion

        [Browsable(false)]
        public override Body ParentBody
        {
            get { return ParentSFC.BodySFC; }
        }

        [Browsable(false)]
        public override VariableManager VariableManager
        {
            get { return (ParentSFC == null) ? null : ParentSFC.VariableManager; }
        }

        [Browsable(false)]
        public override int LocalId
        {
            get { return localId; }
            set { setLocalId(value); }
        }

        #region ICloneable Members

        public object Clone()
        {
            SFCElement ACopy = DoCreateExactCopy();
            for (int i = subElements.Count - 1; i >= 0; i--)
            {
                SFCElement subelem = getSFCElement(i);
                var sfcelement = (SFCElement) subelem.Clone();
                sfcelement.Father = ACopy;
                ACopy.Add(sfcelement, true);
            }
            CopyParams(ref ACopy);
            return ACopy;
        }

        #endregion

        #region IEnumerable Members

        IEnumerator IEnumerable.GetEnumerator()
        {
            return subElements.GetEnumerator();
        }

        #endregion

        #region IEquatable<SFCElement> Members

        public bool Equals(SFCElement sfcElement)
        {
            if (sfcElement == null) return false;
            if (!Equals(ParentSFC, sfcElement.ParentSFC)) return false;
            return localId == sfcElement.localId;
        }

        #endregion

        public override void ApplyRenameVariable(string oldVarName, string NewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
            UpdateVariableInstance(oldVarName, NewVarName, compAction);
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            Active = true;
            
        }

        public override void HitInactive()
        {
        }

        public override void RemoveActive_Inacitve()
        {
            active = false;
        }

        public virtual void UpdateVariableInstance(string oldVarName, string newVarName,
                                                   CompositeUndoRedoAction compAction)
        {
            foreach (SFCElement e in subElements)
                e.UpdateVariableInstance(oldVarName, newVarName, compAction);
        }

        private void setLocalId(int value)
        {
            //  PushAction(new PropertyChangedAction(this, "LocalId", localId, value));
            localId = value;
            RefreshGrid();
        }

        protected void RefreshGrid()
        {
            if (editor != null && editor.PropertyGrid != null)
                editor.PropertyGrid.Refresh();
        }

        public override void RemoveImplicitVariables()
        {
        }

        public void ShiftElement(int srcIndex, int destIndex)
        {
            int count = subElements.Count;
            if (srcIndex == destIndex || srcIndex >= count || destIndex > count)
                return;

            SFCElement toBeMoved = getSFCElement(srcIndex);
            subElements.RemoveAt(srcIndex);

//            if (destIndex == count)
//                subElements.Add(toBeMoved);
//            else
            subElements.Insert(destIndex, toBeMoved);
        }

        public void DeactivateAll()
        {
            Active = false;
            foreach (SFCElement element in subElements)
            {
                element.DeactivateAll();
            }
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            bool classNameMatched = (devClass == null || (devClass.Equals("") || devClass.Equals("All")));
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if ((type == null && devClass == null) || (type.Equals("") && devClass.Equals("")) ||
                    (SearchUtil.isEmpty(type) && SearchUtil.isEmpty(devClass)))
                {
                    if (ProjectSearcher.isMatch(Name, txt))
                        SearchUtil.AddUnexisting(result, new SearchedSFCElementItem(this, relatedNode));
                }
            }
            /*if (arg == SearchArg.Variable || arg == SearchArg.All)
            {
                if (Variable != null && ProjectSearcher.isMatch(Variable, txt))
                    SearchUtil.AddUnexisting(result, new SearchedSFCElementItem(this, relatedNode));
            }*/
            return result;
        }

        public override void AttachTo(SFCLDElement parent, List<int> newlyAddedIDs, List<string> newlyAddedNames)
        {
            if (!(parent is SFC))
                return;

            var newParent = (SFC) parent;
            for (int i = subElements.Count - 1; i >= 0; i--)
            {
                subElements[i].Father = this;
                getSFCElement(i).AttachTo(newParent, newlyAddedIDs, newlyAddedNames);
            }

            ParentSFC = newParent;
            if (Editor != null && Editor.LastClipboardActionIsCopy)
            {
                if (newParent.ElementNameExists(Name, this, newlyAddedNames))
                    Name = newParent.BodySFC.getNewElemName(Name,null, newlyAddedNames);

                if (newParent.IDExists(LocalId, newlyAddedIDs))
                    LocalId = newParent.getNewID(newlyAddedIDs);

                if(newlyAddedNames != null)
                    newlyAddedNames.Add(Name.ToLowerInvariant());
                newlyAddedIDs.Add(LocalId);
            }
        }

        public override void Detach()
        {
            ParentSFC = null;
        }

        public override void DoBeforeDelete()
        {
        }

        public override void AttachTo(IContainerElement containerElement, AttachType attachType)
        {
            if (!(containerElement is SFC))
                return;
            var sfc1 = (SFC) containerElement;
            AttachTo(sfc1, new List<int>(), null);
        }


        public override bool AddChild(SFCLDElement newChild, int index, Point position, CompositeSFCLDAction composite)
        {
            if (!Accepts(newChild) && Father != null)
                return Father.AddChild(newChild, Father.IndexOf(this), position, composite);
            if (Father != null)
            {
                if (this is SFCBranch)
                {
                    var branch = this as SFCBranch;
                    if (branch != null && branch.ElemBeforeInsertionIndex > -2)
                    {
                        index = branch.ElemBeforeInsertionIndex;
                        branch.ElemBeforeInsertionIndex = -2;
                    }
                }
                else if (index == -1)
                {
                    bool insertAtTop = (Count <= 0) || ((position.Y*Editor.DivScale/Editor.MulScale + Editor.YOffset) <=
                                                        (Top + Height/2));
                    index = (insertAtTop) ? -1 : Count - 1;
                }
                InsertAt(newChild, index + 1, composite);
                return true;
            }
            return false;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj as SFCElement);
        }

        public override int GetHashCode()
        {
            return localId;
        }

        public override void AddImplicitVariables()
        {
            AddImplicitVariables(ParentSFC.VariableManager);
        }

        public override void AddImplicitVariables(VariableManager variableManager)
        {
        }
        public void PreDispose()
        {
            foreach (SFCElement sfcElement in SubElements)
            {
                sfcElement.PreDispose();
            }
            sfc = null;
            editor = null;
        }
    }

    #region Actions

    public class MoveSFCElementAction : Action, IGraphicalAction
    {
        private readonly int destIndex;
        private SFCEditor RelatedEditor
        {
            get
            { return owner as SFCEditor; }
        }

        private readonly SFCElement ParentElement;
        private readonly int srcIndex;

        public MoveSFCElementAction(SFCElement parentElem, int srcIndex, int destIndex, SFCEditor relatedEditor)
            : base(relatedEditor)
        {
            this.ParentElement = parentElem;
            this.srcIndex = srcIndex;
            this.destIndex = destIndex;
        }

        public override void Undo()
        {
            ParentElement.ShiftElement(destIndex, srcIndex);
            ParentElement.SubElements[srcIndex].Select();
            RelatedEditor.Modified = true;
            RelatedEditor.RefreshSFC(this);
        }

        public override void Redo()
        {
            ParentElement.ShiftElement(srcIndex, destIndex);
            ParentElement.SubElements[destIndex].Select();
            RelatedEditor.Modified = true;
            RelatedEditor.RefreshSFC(this);
        }
    }

    /*
    public class InsertElementAction : Action, ILogicalAction, IVariableAction, IGraphicalAction
    {
        private readonly int index;
        private SFCElement addedElement;

        public InsertElementAction(SFCElement owner, SFCElement addedElement, int index)
            : base(owner)
        {
            this.addedElement = addedElement;
            //this.addedElement.SubElements.Clear();
            this.index = index;
        }

        public override string Description
        {
            get { return "Element Inserted: " + addedElement.Name; }
        }

        public override void DoBiUndoClick()
        {
            (owner as SFCElement).DeleteAt(index, false);
            addedElement.RemoveImplicitVariables();
        }

        public override void DoBiRedoClicked()
        {
            if (addedElement is SFCAND || addedElement is SFCOR)
                addedElement.SubElements.Clear();
            
            (owner as SFCElement).InsertAt(addedElement, index, false);
            addedElement.AddImplicitVariables();
            //todo: could be removed
            if (addedElement is SFCStep)
            {
                var step = (SFCStep) addedElement;
                step.AddVariableToVariableManager();
            }
        }
    }
*/

    /*
    public class DeleteElementAction : Action, ILogicalAction, IVariableAction, IGraphicalAction
    {
        private readonly SFCElement deletedElement;
        internal int index;

        public DeleteElementAction(SFCElement owner, SFCElement deletedElement, int index)
            : base(owner)
        {
            this.deletedElement = deletedElement;
            this.index = index;
        }

        public override string Description
        {
            get { return "Element Deleted"; }
        }

        public override void DoBiUndoClick()
        {
            (owner as SFCElement).InsertAt(deletedElement, index, false);
            deletedElement.AddImplicitVariables();
        }

        public override void DoBiRedoClicked()
        {
            (owner as SFCElement).DeleteAt(index, false);
            deletedElement.RemoveImplicitVariables();
        }
    }
    */
    /*
    public class SetElementAction : Action, ILogicalAction, IGraphicalAction
    {
        private readonly int index;
        private readonly SFCElement newElement;
        private readonly SFCElement oldElement;

        public SetElementAction(SFCElement owner, int index, SFCElement oldElement, SFCElement newElement)
            : base(owner)
        {
            this.oldElement = oldElement;
            this.newElement = newElement;
            this.index = index;
        }

        public override string Description
        {
            get { return "Element Set"; }
        }

        public override void DoBiUndoClick()
        {
            (owner as SFCElement).setElement(index, oldElement);
        }

        public override void DoBiRedoClicked()
        {
            (owner as SFCElement).setElement(index, newElement);
        }
    }
    */

    #endregion
}