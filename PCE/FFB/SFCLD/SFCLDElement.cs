using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.VariableTree;
using Enum=System.Enum;

namespace DXS.PCE.FFB.SFCLD
{
    [Serializable]
    public abstract class SFCLDElement : GraphicalEditorElement
    {
        [NonSerialized] protected bool active;
        protected BodySFCLD body;
        [NonSerialized] protected int currentIndex;
        [NonSerialized] protected SFCLDEditorBase editor;
        [NonSerialized] protected bool error;
        [NonSerialized] protected SFCLDElement father;
        [NonSerialized] protected int height;
        [NonSerialized] protected int left;
        [NonSerialized] protected bool selected;
        [NonSerialized] protected bool partiallySelected;
        [NonSerialized] protected int top;
        [NonSerialized] protected int width;
        protected PointF location;
        protected Enum elementType;
       
        [Browsable(false)]
        public Enum ElementType
        {
            get { return elementType; }
            set { elementType = value; }
        }

        [Browsable(false)]
        public SFCLDEditorBase Editor
        {
            get { return editor; }
            set { setEditor(value); }
        }

        [Browsable(false)]
        public abstract SFCLDElementCollection SubElements { get; set; }

        [Browsable(false)]
        public abstract bool Active { get; set; }

        #region properties

        [Browsable(false)]
        public int CurrentIndex
        {
            get { return currentIndex; }
            set { setCurrentIndex(value); }
        }

        [Browsable(false)]
        public int Count
        {
            get { return getCount(); }
        }

        [Browsable(false)]
        internal bool Selected
        {
            get { return selected; }
            set { setSelected(value); }
        }

        [Browsable(false)]
        internal bool PartiallySelected
        {
            get { return partiallySelected; }
            set { partiallySelected = value; }
        }

        [Browsable(false)]
        public SFCLDElement Father
        {
            get { return father; }
            set { setFather(value); }
        }

        [Browsable(false)]
        public override bool Error
        {
            get { return error; }
            set { setError(value); }
        }

        [Browsable(false)]
        public PointF Location
        {
            get { return new PointF(Left, Top); }
            set
            {
                Left = (int) value.X;
                Top = (int) value.Y;
            }
        }

        [Browsable(false)]
        public SFCLDElement Next
        {
            get { return getNext(); }
        }

        [Browsable(false)]
        public SFCLDElement Prev
        {
            get { return getPrev(); }
        }

        [Browsable(false)]
        public SFCLDElement Last
        {
            get { return getLast(); }
        }

        [Browsable(false)]
        public SFCLDElement First
        {
            get { return getFirst(); }
        }

        [Browsable(false)]
        public SFCLDElement Current
        {
            get { return getCurrent(); }
        }

        [Browsable(false)]
        public int Left
        {
            get { return left; }
            set { setLeft(value); }
        }

        [Browsable(false)]
        public virtual int ViewableWidth
        {
            get { return Width; }
        }

        [Browsable(false)]
        public virtual int ViewableLeft
        {
            get { return Left; }
        }

        [Browsable(false)]
        public int Height
        {
            get { return height; }
            set { setHeight(value); }
        }

        [Browsable(false)]
        public int Width
        {
            get { return width; }
            set { setWidth(value); }
        }

        [Browsable(false)]
        public int Top
        {
            get { return top; }
            set { setTop(value); }
        }

        [Browsable(false)]
        public int Right
        {
            get { return Left+Width; }
        }

        [Browsable(false)]
        public int Bottom
        {
            get { return Top+Height; }
        }

        [Browsable(false)]
        public BodySFCLD Body
        {
            get { return body; }
            set { body = value; }
        }

        [Browsable(false)]
        public Rectangle ClientRectangle
        {
            get
            {
                var r = new Rectangle {X = Left, Y = Top, Width = Width, Height = Height};
                return r;
            }
        }

        #endregion

        #region abstract methods

        public abstract void Select();
        public abstract void DeSelect();
        public abstract void Activate();
        public abstract void DeActivate();
        public abstract void ComputeSize();
        public abstract void setSelected(bool value);
        public abstract void getCheckErrorsRecursive(ErrorElementCollection errors);
        public abstract void DeleteAt(int index, CompositeUndoRedoAction action);
        public abstract bool InsertAt(SFCLDElement element, int index, bool pushToStack);
        public abstract SFCLDElement HitTest(int x, int y);
        public abstract void Draw(TDrawMode drawMode, Rectangle drawRect);
        public abstract void Draw();
        public abstract void SelectRegion(int x1, int y1, int x2, int y2);
        public abstract bool AddChild(SFCLDElement newChild, int index, Point position, CompositeSFCLDAction composite);
        public abstract void AttachTo(SFCLDElement parent, List<int> newlyAddedIDs, List<string> newlyAddedNames);
        public abstract void RefreshLadderEditor();

        #endregion

        [Browsable(false)]
        public virtual Rectangle InnerRect
        {
            get { return new Rectangle(Left, Top, Width, Height); }
        }
        
        public virtual bool IsStartOrEndStep()
        {
            return false;
        }

        protected int getCount()
        {
            if (SubElements != null)
                return SubElements.Count;
            return 0;
        }

        public SFCLDElement getElement(int Index)
        {
            if (Index < 0 || Index > Count - 1)
                return null;
            SFCLDElement result = SubElements[Index];
            return result;
        }

        [Browsable(false)]
        public TDrawMode DrawMode
        {
            get
            {
                if (Error)
                {
                    if (Selected)
                        return TDrawMode.HighLightError;
                    return TDrawMode.Error;
                }
                if (Selected)
                {
                    return TDrawMode.Highlight;
                }
                if (Active)
                {
                    return TDrawMode.Active;
                }

                return TDrawMode.Normal;
            }
        }

        protected SFCLDElement getFirst()
        {
            return SubElements[0];
        }

        protected SFCLDElement getLast()
        {
            return SubElements[Count - 1];
        }

        protected SFCLDElement getNext()
        {
            SFCLDElement result = CurrentIndex < (Count - 1) ? getElement(CurrentIndex + 1) : null;
            return result;
        }

        protected SFCLDElement getPrev()
        {
            SFCLDElement result = CurrentIndex > 0 ? getElement(CurrentIndex - 1) : null;
            return result;
        }

        protected SFCLDElement getCurrent()
        {
            SFCLDElement result = getElement(CurrentIndex);
            return result;
        }

        protected void setHeight(int value)
        {
            height = value;
        }

        protected void setWidth(int value)
        {
            width = value;
        }

        protected void setLeft(int value)
        {
            left = value;
        }

        protected virtual void setTop(int value)
        {
            top = value;
        }

        protected void setCurrentIndex(int value)
        {
            if ((value >= 0) && (value <= Count))
            {
                currentIndex = value;
            }
        }

        [Browsable(false)]
        public virtual int VerticalMidPoint
        {
            get { return top; }
        }

        protected void setEditor(SFCLDEditorBase value)
        {
            editor = value;
            for (int i = 0; i <= Count - 1; i++)
            {
                getElement(i).Editor = value;
            }
        }

        protected void PushAction(IUndoRedoAction action)
        {
            if (Editor != null)
                Editor.PushAction(action);
        }

        protected void setError(bool Value)
        {
            if (error != Value)
            {
                error = Value;
                if (Editor != null)
                    Editor.Refresh();
            }
            if (!Value && Errors != null)
            {
                Errors.Clear();
            }
        }

        internal void setFather(SFCLDElement value)
        {
            father = value;
        }

        public void setElement(int Index, SFCLDElement value)
        {
            if (SubElements[Index] != value)
            {
                PushAction(new SetElementAction(this, Index, SubElements[Index], value));
                SubElements[Index] = value;
            }
        }

        public virtual bool Add(SFCLDElement AElement, bool pushAction)
        {
            //int index = (CurrentIndex < 0 || CurrentIndex + 1 > Count) ? 0 : CurrentIndex + 1;
            return InsertAt(AElement, Count, pushAction);
        }

        public void DeleteAt(int index, bool pushToStack)
        {
            if (index >= Count)
                return;

            var all = new CompositeSFCLDAction();
            DeleteAt(index, all);
            if (pushToStack)
                PushAction(all);
        }

        public int IndexOf(SFCLDElement AElement)
        {
            return SubElements.IndexOf(AElement);
        }

        public virtual bool Accepts(SFCLDElement element)
        {
            return Accepts(element.ElementType);
        }

        public virtual bool Accepts(Enum elemType)
        {
            return false;
        }

        public virtual bool CanDelete(SFCLDElement element)
        {
            return false;
        }

        public void GoToIndex(int index)
        {
            if ((index >= 0) && (index <= Count))
            {
                CurrentIndex = index;
            }
        }

        public void GoToFirst()
        {
            CurrentIndex = 0;
        }

        public void GoToLast()
        {
            CurrentIndex = Count - 1;
        }

        public void GoToNext()
        {
            if (CurrentIndex < (Count - 1))
            {
                CurrentIndex = CurrentIndex + 1;
            }
        }

        public void GoToPrev()
        {
            if (CurrentIndex > 0)
            {
                CurrentIndex = CurrentIndex - 1;
            }
        }

        public bool AddChild(SFCLDElement newChild, Point position)
        {
            return AddChild(newChild, position, true);
        }

        public bool AddChild(SFCLDElement newChild, Point position, bool pushToStack)
        {
            var all = new CompositeSFCLDAction();
            bool res = AddChild(newChild, -1, position, all);
            if (pushToStack)
                PushAction(all);
            return res;
        }

        public bool AddChild(SFCLDElement newChild, Point position, CompositeSFCLDAction composite)
        {
            return AddChild(newChild, -1, position, composite);
        }

        public bool InsertAt(SFCLDElement element, int index, CompositeSFCLDAction action)
        {
            CurrentIndex = index;
            if (Accepts(element))
            {
                element.Father = this;
                // Keep existing "LDJump" & "LDReturn" in the rightmost position
                if (index > 0 && this is LadderElement)
                {
                    var preElement = (LadderElement) SubElements[index - 1];
                    if (preElement is LDJump || preElement is LDReturn)
                        index--;
                }

                SubElements.Insert(index, element);
                action.AddAction(new InsertElementAction(this, element, index));
                return true;
            }
            return false;
        }

        public bool AddBranchChild(SFCLDElement newChild, SFCLDElement newBranchChild, int index, Point position)
        {
            if (!Accepts(newChild) && !Accepts(newBranchChild) && Father != null)
                return Father.AddBranchChild(newChild, newBranchChild, Father.IndexOf(this), position);
            if (Father != null)
            {
                /*
                int counter = -1;
                for (int i = 0; i < Count; i++)
                {
                    if ((position.X/Editor.ZoomScale + Editor.xOffset) < SubElements[i].Left)
                        break;
                    counter++;
                }
                index = counter;*/
                if (index == -1)
                {
                    bool insertAtTop = (Count <= 0) || ((position.Y*Editor.DivScale/Editor.MulScale + Editor.YOffset) <=
                                                        (Top + Height/2));
                    index = (insertAtTop) ? -1 : Count - 1;
                }
                SFCLDElement toBeAdded = (Accepts(newBranchChild)) ? newBranchChild : newChild;
                InsertAt(toBeAdded, index + 1, true);
                return true;
            }
            return false;
        }

        protected bool IDExists(int pID)
        {
            return IDExists(pID, new List<int>());
        }


        protected bool IDExists(int pID, List<int> newlyAddeds)
        {
            foreach (SFCLDElement elem in SubElements)
                if (elem.LocalId == pID || newlyAddeds.Contains(pID) || elem.IDExists(pID, newlyAddeds))
                    return true;
            return false;
        }

        public int getNewID()
        {
            return getNewID(new List<int>());
        }

        public int getNewID(List<int> newlyAddeds)
        {
            int w = 0;
            while (IDExists(w, newlyAddeds))
                w++;
            return w;
        }

        public virtual void SelectAcceptorPart(Enum newChildType, int x, int y)
        {
            Select();
        }

        public SFCLDElement FindAcceptor(Enum newChildType)
        {
            if (!Accepts(newChildType) && Father != null)
                return Father.FindAcceptor(newChildType);
            return (Father != null) ? this : null;
        }

        public void DrawAt(Rectangle drawRect)
        {
            int savedLeft = Left;
            int savedTop = Top;
            Left = drawRect.Left;
            Top = drawRect.Top;
            Draw();
            Left = savedLeft;
            Top = savedTop;
            Location = new PointF(Left, Top);

        }


    }

    public class InsertElementAction : UndoRedo.Action, ILogicalAction, IVariableAction, IGraphicalAction
    {
        private readonly SFCLDElement addedElement;
        private SFCLDElement parentElement;
        private SFCEditor RelatedEditor
        {
            get
            {
                return owner as SFCEditor;
            }
        }

        private readonly int index;

        public InsertElementAction(SFCLDElement parentElem, SFCLDElement addedElement, int index)
            : base(addedElement!=null? addedElement.Editor:null)
        {
            this.addedElement = addedElement;
            this.index = index;
        }

        public SFCLDElement AddedElement
        {
            get { return addedElement; }
        }

        public override string Description
        {
            get
            {
                string name = addedElement.Name ?? addedElement.GetType().ToString();
                return "Element Inserted: " + name;
            }
        }

        public override void Undo()
        {
            var elem = parentElement;
            if (elem == null)
                return;
            elem.DeleteAt(index, false);
            addedElement.RemoveImplicitVariables();
        }

        public override void Redo()
        {
            var elem = parentElement;
            if (elem == null)
                return;
            elem.InsertAt(addedElement, index, false);
            addedElement.AddImplicitVariables();

            if (addedElement is SFCActivable)
            {
                var step = (SFCActivable)addedElement;
                step.AddImplicitVariables();
            }
        }
    }

    public class DeleteElementAction : UndoRedo.Action, ILogicalAction, IVariableAction, IGraphicalAction
    {
        private readonly SFCLDElement deletedElement;
        internal int index;
        private SFCLDElement ParentElement;
        
        public DeleteElementAction(SFCLDElement ParentElem, SFCLDElement deletedElement, int index)
            : base(deletedElement!=null?deletedElement.Editor:null)
        {
            ParentElement = ParentElem;
            this.deletedElement = deletedElement;
            this.index = index;
        }

        public SFCLDElement DeletedElement
        {
            get { return deletedElement; }
        }

        public override string Description
        {
            get { return "Element Deleted: " + deletedElement.Name; }
        }

        public override void Undo()
        {
            var elem = ParentElement;
            if (elem == null)
                return;
            elem.InsertAt(deletedElement, index, false);
            deletedElement.AddImplicitVariables();
            deletedElement.RefreshLadderEditor();
        }

        public override void Redo()
        {
            var elem = ParentElement;
            if (elem == null)
                return;
            elem.DeleteAt(index, false);
            deletedElement.RemoveImplicitVariables();
            deletedElement.RefreshLadderEditor();
        }
    }

    public class SetElementAction : UndoRedo.Action, ILogicalAction, IGraphicalAction
    {
        private readonly int index;
        private readonly SFCLDElement newElement;
        private readonly SFCLDElement oldElement;
        private readonly SFCLDElement ParentElement;
        public SetElementAction(SFCLDElement ParentElem, int index, SFCLDElement oldElement, SFCLDElement newElement)
            : base(ParentElem!=null?ParentElem.Editor : null)
        {
            ParentElement = ParentElem;
            this.oldElement = oldElement;
            this.newElement = newElement;
            this.index = index;
        }

        public override string Description
        {
            get { return "Element Set"; }
        }

        public override void Undo()
        {
            var elem = ParentElement;// owner as SFCLDElement;
            if (elem == null)
                return;
            elem.setElement(index, oldElement);
        }

        public override void Redo()
        {
            var elem = ParentElement;// owner as SFCLDElement;
            if (elem == null)
                return;
            elem.setElement(index, newElement);
        }
    }

    public class CompositeSFCLDAction : CompositeUndoRedoAction
    {
        public override string Description
        {
            get
            {
                string result = "";
                foreach (IUndoRedoAction cur in actions)
                    result += cur.Description + "\t";
                return result;
            }
        }

        public override void Redo()
        {
            for (int j = 0; j < actions.Count; j++)
            {
                actions[j].Redo();
                if (actions.Count > 1)
                {
                    SFCLDElement changedElem = null;
                    if (actions[j] is InsertElementAction)
                        changedElem = ((InsertElementAction) actions[j]).AddedElement;

                    if (changedElem != null && (changedElem is SFCAND || changedElem is SFCOR || changedElem is LDOR))
                        changedElem.SubElements.Clear();
                }
            }
        }
    }
}
