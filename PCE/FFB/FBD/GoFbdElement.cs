#region Using directives

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Searcher;
#if !HIST
using DXS.FieldBus.Foundation;
#endif
using Northwoods.Go;
using Enum = System.Enum;
using System.Collections;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public abstract class GoFbdElement : GoNode, IGoFBDNodeElement
    {
        #region Prefrences

        internal static readonly int BottomMargin = 12;
        internal static readonly int LeftMargin = 3; //6;
        internal static readonly int PinMinHeight = 8; //;15;
        internal static readonly int RightMargin = 3; //6;
        internal static readonly int SpaceAfterTypeName = 3; //6;
        internal static readonly int SpaceBetweenVariables = 3; //6;
        internal static readonly int TopMargin = 6;

        #endregion

        protected FrameBase fbdFrame;

        [NonSerialized] private GoFbdEditorBase goFBDEditor;

        protected GoPolygon poligunIsCurrent;
        protected readonly GoText txtExecOrder = new GoText();
        protected readonly GoText txtLevel = new GoText();
    
        private FbdElement relatedObject;
        protected GoEllipse shpBreakPoint = new GoEllipse();

        protected GoFbdElement(GoFbdEditorBase pEditor)
        {
            goFBDEditor = pEditor;
            Copyable = true;
        }

        public FBDElementBase FbdElementBase
        {
            get { return FbdElement; }
            set
            {
                if (value is FbdElement)
                    FbdElement = (FbdElement) value;
            }
        }

        public void RefreshExecNumber(int execNo)
        {
            txtExecOrder.Text = execNo.ToString();
        }
        public virtual void PreDispose()
        {
            GoFbdEditor = null;
        }

        public void RefreshLevelText()
        {
            txtLevel.Text = FbdElement.Level.ToString();
        }
        protected GoFbdElement(GoFbdEditorBase pEditor, int pHeight)
        {
            goFBDEditor = pEditor;
            Height = pHeight;
            Copyable = true;
        }

        public Rectangle ClientRectange
        {
            get
            {
                return
                    new Rectangle(new Point((int) Location.X, (int) Location.Y),
                                  new Size((int) Size.Width, (int) Size.Height));
            }
        }

        public FrameBase FbdFrame
        {
            get { return fbdFrame; }
        }

        public Color Color1
        {
            get { return relatedObject != null ? relatedObject.Color1 : Color.Gray; }
        }

        public Color Color2
        {
            get { return relatedObject != null ? relatedObject.Color2 : Color.White; }
        }

        public bool IsShadowed
        {
            get { return relatedObject.IsShadowed; }
        }

        public override RectangleF Bounds
        {
            get { return base.Bounds; }
            set
            {
                base.Bounds = value;
                if (relatedObject != null)
                    relatedObject.Size = Bounds.Size;
            }
        }

        public object Tag
        {
            get { return FbdElement.Tag; }
        }

        public Font Font
        {
            get { return relatedObject.Font; }
        }

        public Color FontColor
        {
            get { return relatedObject.FontColor; }
        }

        #region IGoFBDNodeElement Members

        [Browsable(false)]
        public FbdElement FbdElement
        {
            get { return relatedObject; }

            set
            {
                relatedObject = value;
                relatedObject.UpdateUI();
            }
        }

        //		public void Initialize(bool suspendLayout)
        //		{
        //			if (!suspendLayout)
        //				Initialize();
        //		}
        public new virtual void Clear()
        {
            base.Clear();
        }

        public virtual void Refresh()
        {
            PointF position = Location;
            // this.Location = new PointF(0, 0);
            InitComponents();
            AddComponents();
            CalculatePositions();
            var editor = FbdElement.GoFbdEditorBase;
            if (editor != null)
                foreach (FbdLink link in FbdElement.FbdLinks)
                {
                    Document.Add(link.CreateGoLink(editor));
                }
            Resizable = false;
            Location = position;
        }

        public virtual void InitComponents()
        {
            try
            {
                InitFrame();
                shpBreakPoint.Brush = new SolidBrush(Color.Black);
                shpBreakPoint.Width = 5;
                shpBreakPoint.Height = 5;
                shpBreakPoint.Visible = false;
                shpBreakPoint.Printable = false;
                shpBreakPoint.Selectable = false;
                shpBreakPoint.Brush = new SolidBrush(Color.Red);
                shpBreakPoint.Pen = new Pen(Color.Black, (float)0.5);
                if (GoFbdEditor != null)
                    poligunIsCurrent = GoFbdEditor.getLeftArrow(false, 0, 0, 18, 10);
                UpdatePoligunIsCurrentColor();
                if (poligunIsCurrent != null)
                {
                    poligunIsCurrent.Selectable = false;
                    poligunIsCurrent.Visible = false;
                    poligunIsCurrent.Printable = false;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public virtual void AddComponents()
        {
            Clear();
            txtExecOrder.FontSize = 6;
            txtExecOrder.Font = new Font(txtExecOrder.Font.Name,6, FontStyle.Bold);
            txtExecOrder.TextColor = Color.DarkRed;

            txtLevel.FontSize = 6;
            txtLevel.Font = new Font(txtExecOrder.Font.Name, 6, FontStyle.Bold);
            txtLevel.TextColor = Color.DarkGreen;

            if (fbdFrame != null)
            {
                fbdFrame.Location = new PointF(0, 0);
                Add(fbdFrame);
            }
            if (shpBreakPoint != null)
            {
                shpBreakPoint.Location = new PointF(0, 0);
                Add(shpBreakPoint);
            }
            if (poligunIsCurrent != null)
            {
                poligunIsCurrent.Location = new PointF(0, 0);
                Add(poligunIsCurrent);
            }
        }

        public virtual void CalculatePositions()
        {
//            fbdFrame.Bounds = new RectangleF(0, 0, 10, 10);
            shpBreakPoint.Position = new PointF(fbdFrame.Left + 4, fbdFrame.Top + 4);
            poligunIsCurrent.Position = new PointF(fbdFrame.Left + 24, fbdFrame.Top /*+ 4*/);
        }

        public virtual void CreateFrame()
        {
            fbdFrame = new FBFrame();
        }

        public GoFbdEditorBase GoFbdEditor
        {
            get { return goFBDEditor; }
            set { goFBDEditor = value; }
        }

        //
        //		virtual protected GoFBDElement DoCreateCopy()
        //		{
        //			return new GoFBDElement();
        //		}

        public void Initialize(bool suspendLayout)
        {
            if (FbdElement == null)
                return;
            var pos = new PointF(Position.X, Position.Y);
            InitComponents();
            AddComponents();
            CalculatePositions();
            Position = pos;
            Resizable = false;
        }

        public void UpdateAppearance()
        {
            UpdateFrameUI();
            PersonalUpdateUI();
        }

        public virtual void InitFrame()
        {
            CreateFrame();
            if (fbdFrame != null)
            {
                if (FbdElement.Error)
                    fbdFrame.Color1 = GoFbdEditorBase.ErrorColor;
                else
                    fbdFrame.Color1 = Color1;
                fbdFrame.Color2 = Color2;
            }
        }

        public abstract List<GoFbdLink> ConnectedLinks { get; }

        #endregion

        public void RefreshTags()
        {
            RefreshTags(false);
        }

        public virtual bool RefreshTags(bool isUndoRedo)
        {
            return true;
        }

        public abstract void ClearTags();

        protected void UpdatePoligunIsCurrentColor()
        {
            var currentColor = FbdElement.IsActive ? Color.Yellow : Color.Gray;
            if (poligunIsCurrent != null)
            {
                poligunIsCurrent.Brush = new SolidBrush(currentColor);
                poligunIsCurrent.Pen = new Pen(Color.Black, (float)0.5);
            }
        }

        protected virtual void RemoveComponents()
        {
            Remove(fbdFrame);
            Remove(shpBreakPoint);
            Remove(poligunIsCurrent);
        }

        public void RefreshPosition()
        {
            CalculatePositions();
        }

        internal void UpdateFrameUI()
        {
            try
            {
                var newColor1 = EffectiveColor1;
                if (FbdFrame != null && (newColor1 != FbdFrame.Color1 || Color2 != fbdFrame.Color2))
                {
                    FbdFrame.Color1 = newColor1;
                    fbdFrame.Color2 = Color2;
                    FbdFrame.Shadowed = IsShadowed;
                    if (goFBDEditor != null)
                        goFBDEditor.UpdateView();
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public virtual void Initialize(bool suspendLayout, bool AddPinsFromFunction)
        {
            if (FbdElement == null) return;
            var pos = Position;
            InitComponents();
            AddComponents();
            CalculatePositions();
            Position = pos;
            Resizable = false;
        }

        public abstract void PersonalUpdateUI();

        public void UpdatePosition()
        {
            if (relatedObject == null)
                return;
            Left = relatedObject.Left;
            Top = relatedObject.Top;
        }

        public string getSTCode()
        {
            //this.FbdBlock.ExecutionOrderId = goECCEditor.LastExecutionOrder++;
            return FbdElement.GetSTCode(0, 0);
        }

        public virtual void UpdateStatus()
        {
        }

        public abstract FbdInputPin GetInputPinConnectedToLink(GoFbdLink goLink);

        public abstract FbdOutputPin GetOutputPinConnectedToLink(GoFbdLink goLink);

        public abstract GoPort GetInputPort(string name);

        public abstract GoPort GetOutputPort(string name);

        public override bool OnContextClick(GoInputEventArgs evt, GoView view)
        {
            GoContextMenu contextMenu = GetContextMenu();

            if (GoFbdEditor != null)
                contextMenu.Show(GoFbdEditor, evt.MouseEventArgs.Location);
            return true;
        }

        void copyToClipBoardMenuItem_Click(object sender, EventArgs e)
        {
            var selection = new GoCollection();
            selection.AddRange(GoFbdEditor.Selection);
            GoFbdEditor.Selection.Clear();
            Bitmap bmp = GoFbdEditor.GetBitmapFromCollection(selection);
            GoFbdEditor.Selection.AddRange(selection);
            Clipboard.SetImage(bmp);
        }

        protected virtual GoContextMenu GetContextMenu()
        {
            GoView view = goFBDEditor;
            var contextMenu = new GoContextMenu(view);
            if ( GoFbdEditor != null)
            {
                if (!(GoFbdEditor.Selection.First is GoFbdPin))
                {
                    var miCopy = new MenuItem("Copy", GoFbdEditor.cmnuCopy_Click);
                    var miCut = new MenuItem("Cut", GoFbdEditor.cmnuCut_Click);
                    var miDelete = new MenuItem("Delete", GoFbdEditor.cmnuDelete_Click);
                    var miProperties = new MenuItem("Properties", GoFbdEditor.cmnuProperties_Click);
                    var copyToClipBoardMenuItem = new MenuItem("Copy Selection To Clipboard");
                    miCopy.Visible = GoFbdEditor.EditEnabled;
                    miCut.Visible = GoFbdEditor.DeleteEnabled;
                    miDelete.Visible = GoFbdEditor.DeleteEnabled;
                    miProperties.Visible = GoFbdEditor.Selection.Count > 0;
                    if ((GoFbdEditor.Selection.Count == 1) && (goFBDEditor.Selection.First is GoFbdPin))
                    {
                        miProperties.Visible = false;
                    }
                    copyToClipBoardMenuItem.Click += copyToClipBoardMenuItem_Click;
                    contextMenu.MenuItems.Add(miCopy);
                    contextMenu.MenuItems.Add(miCut);
                    contextMenu.MenuItems.Add(miDelete);
                    contextMenu.MenuItems.Add(miProperties);
                    contextMenu.MenuItems.Add(copyToClipBoardMenuItem);
                }
                var findUsageVisibility = (GoFbdEditor.Selection.Count > 0 &&
                                           (this is GoExpression || this is GoVariable ||
                                            this is GoFunctionBlock /* isUserDefinedBlock()*/));
                var miFindLocalUsage = new MenuItem("Find in Current Document", GoFbdEditor.cmnuFindLocalUsage_Click);
                var miFinGloballUsage = new MenuItem("Find Everywhere", GoFbdEditor.cmnuFindGlobalPinLocalUsage_Click);
                var miFindUsage = new MenuItem
                                      {
                                          Visible = findUsageVisibility,
                                          Text = "Find Usage"
                                      };
                contextMenu.MenuItems.Add(miFindUsage);
                miFindUsage.MenuItems.Add(miFindLocalUsage);
                miFindUsage.MenuItems.Add(miFinGloballUsage);
                //TODO: showing the DD menu for the fb instance, todo code: mahmoodeghavi
                //MenuItem miRootMenu = new MenuItem("RootMenu", GoFbdEditor.cmnuRootMenu_Click);

                //if (this is GoFunctionBlock)
                //{
                //    FBInstance fbInstance = ((GoFunctionBlock)this).FBDFunctionFunctionBlockBase.ResultVariable;
                //    miRootMenu.MenuItems.Add((MenuItem)fbInstance.POU.RootMenu.GetGoUI(fbInstance, null));
                //}
                //Foregoing code added by mahmood ^
            }
            return contextMenu;
        }

        private bool isUserDefinedBlock()
        {
            if (this is GoFunctionFunctionBlockBase)
            {
                var ffb = this as GoFunctionFunctionBlockBase;
                PouBase pou;
                if (ffb != null && ffb.FBDFunctionFunctionBlockBase != null &&
                    (pou = ffb.FBDFunctionFunctionBlockBase.Pou) != null)
                    return pou.UserDefined;
            }
            return false;
        }

        public virtual List<SearchedProjectItem> FindUsage()
        {
            return null;
        }

        public Color EffectiveColor1
        {
            get
            {
                var res = Color1;
                if (FbdElement != null)
                    res = FbdElement.Error
                              ? GoFbdEditorBase.ErrorColor
                              : FbdElement.Inactive ? /*FbdElement.InactiveColor */res : res;
                return res;
            }
        }
    }
/*
    [Serializable]
    public class GoFbdElementCollection : CollectionBase
    {
        public GoFbdElement this[int index]
        {
            get { return ((GoFbdElement)List[index]); }
            set { List[index] = value; }
        }

        public void AddRange(GoFbdElementCollection elems)
        {
            foreach (GoFbdElement elem in elems)
                Add(elem);
        }
        public int Add(GoFbdElement GoFbdElement)
        {
            if (IndexOf(GoFbdElement) >= 0)
                return -1;
           
            return (List.Add(GoFbdElement));
        }

        public int Add(GoFbdElementCollection FBDElementlist)
        {
            foreach (GoFbdElement e in FBDElementlist)
                Add(e);
            return 1;
        }

        public int Add(List<GoFbdElement> FBDElementlist)
        {
            foreach (GoFbdElement e in FBDElementlist)
                Add(e);

            return 1;
        }

        public int IndexOf(GoFbdElement FBDElement)
        {
            return (List.IndexOf(FBDElement));
        }

              
        public void Insert(int index, GoFbdElement FBDElement)
        {
            List.Insert(index, FBDElement);
            //            OnElementAdded(this, new EventArgs());
        }

        public void Remove(GoFbdElement FBDElement)
        {
            if (List.Contains(FBDElement))
            {
                List.Remove(FBDElement);
            }
        }


        public bool Contains(GoFbdElement FBDElement)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(FBDElement));
        }

        public override string ToString()
        {
            string res = "";
            foreach (FbdElement item in this)
                if (res == "")
                    res = item.ToString();
                else
                    res += ", " + item;
            return res;
        }

      
        public bool IsSubsetOf(GoFbdElementCollection pElemCollection)
        {
            foreach (GoFbdElement elem in this)
                if (pElemCollection.IndexOf(elem) < 0)
                    return false;
            return true;
        }
    }  */

}