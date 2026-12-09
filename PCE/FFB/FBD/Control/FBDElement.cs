using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.SimpleControls;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDElement.
    /// </summary>
    [Serializable]
    public abstract class FbdElement : FBDElementBase, ICustomTypeDescriptor
    {
        #region Fields

        private bool breakPoint;
        private Color color1;
        private Color color2;
        private string documentation = "";
        protected int executionOrderId = -1;
        //private Font font;
        private string fontName;
        private float fontSize;
        private FontStyle fontStyle;

        private Color fontColor;
        [NonSerialized]
        [Browsable(false)] private GoFbdElement goFbdElement;
        private bool inactive;
        private Color inactiveColor = Color.LightYellow;
        private bool isActive;
        private bool isInactive;
        private bool isShadowed = true;
        private int localId;
        private SizeF size;
        protected object tag;
        protected bool isDetached = false;

        #endregion

        #region Constructors

        public FbdElement(Fbd fbd, GoFbdElement pGoFbdElement) : base(fbd)
        {
            breakPoint = false;
            GoFbdElement = pGoFbdElement;
            if (fbd != null) 
            {
                if (!MainManager.Loading)
                    LocalId = fbd.getLocalId();
                InitAppearance(fbd);
            }
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public bool CodeAdded { get; set; }

        [Browsable(false)]
        public Object Tag
        {
            get { return tag; }
            set { tag = value; }
        }

    //    protected abstract List<FbdInputPin> InputPins;

      //  protected abstract List<FbdOutputPin> OutputPins;
      
        [Browsable(true)]
        public override int LocalId
        {
            get { return localId; }
            set
            {
  /*              if (ParentFbd != null && ParentFbd.LocalIdExists(value, this))
                {
                    MessageBox.Show("LocalId " + value + " already exists");
                    return;
                }
*/                localId = value;
            }
        }

        [DXS.PCE.HSENetwork.BrowsableDynamicProps.DynamicBrowsable("IsNotInCompositeInstance")]       
        [DisplayName("ExecutionOrderId")]
        public int ExecutionOrderIdForPropertyGrid
        {
            get
            {
                return ExecutionOrderId;
            }
            set
            {
                FbdElement Cur_fbd = this;
                if (value > this.ParentFbd.Elements.Count || value < 0)
                {
                    MainManager.WriteError(" Set ExecOrder " + this.Name + " to " + value + " Out Of Range");
                    return;
                }
                else
                     if (value == ExecutionOrderId)
                    return ;
                else
                    if (value < ExecutionOrderId)
                    foreach (FbdElement fbdElem in Cur_fbd.ParentFbd.Elements)
                    {
                        if (fbdElem.ExecutionOrderId >= value && fbdElem.ExecutionOrderId < ExecutionOrderId)
                            fbdElem.ExecutionOrderId++;
                        if (fbdElem.GoFbdElement != null)
                           fbdElem.GoFbdElement.Refresh();

                    }
                else
                    if (value > ExecutionOrderId)
                    foreach (FbdElement fbdElem in Cur_fbd.ParentFbd.Elements)
                    {
                        if (fbdElem.ExecutionOrderId <= value && fbdElem.ExecutionOrderId > ExecutionOrderId)
                            fbdElem.ExecutionOrderId--;
                        if (fbdElem.GoFbdElement != null)
                           fbdElem.GoFbdElement.Refresh();
                    }
                this.ExecutionOrderId = value;
                this.GoFbdElement.Refresh();
                return ; //miryousefi
                if (value == ExecutionOrderId)
                    return;
                var sortedElements = new List<FbdElement>();
                
                var ExecOrderIdList = new SortedDictionary<int, FbdElement>();

                if (ParentFbd == null)
                    return;
                var elemsByExecOrder = ParentFbd.ElementsSortedByExectionOrder;
                elemsByExecOrder.RemoveAt(elemsByExecOrder.IndexOf(this));
                elemsByExecOrder.Insert(value, this);
                for (int w = 0; w < elemsByExecOrder.Count; w++)
                {
                    var elem = elemsByExecOrder[w];
                    elem.ExecutionOrderIdRefreshUI = w;       
                }
                    
             //       var newExecOrderList = new List<FbdElement>();

             //   int lastExecOrder = -1;
             //   for (int w = 0; w < elemsByExecOrder.Count; w++)
             //   {                    
             //       var elem = elemsByExecOrder[w];
             //       var elemOrder = elem.ExecutionOrderId;
             //       if (elem.ExecutionOrderId == value)
             //       {
             //           newExecOrderList.Add(this);
             //           this.ExecutionOrderIdRefreshUI = value;
             //           elem.ExecutionOrderIdRefreshUI = value + 1;
             //           lastExecOrder = value+1;
             //           continue;
             //       }
             //       else
             //       {
             //           if (elem.ExecutionOrderId - lastExecOrder < 1)
             //           {
             //               elem.ExecutionOrderIdRefreshUI = lastExecOrder + 1;                            
             //               lastExecOrder = elem.ExecutionOrderId;
             //           }
             //           newExecOrderList.Add(elem);
             //           lastExecOrder = elem.ExecutionOrderId;
             //       }

             //   }
             //   for (int index = 0; index < newExecOrderList.Count;index ++ )
             //   {
             //       var listItem = newExecOrderList[index];
             //       listItem.ExecutionOrderIdRefreshUI = index;
             //   }
             ////   ExecutionOrderIdRefreshUI = value;
                MainManager.WriteInfo(" Set ExecOrder " + this.Name + " to " + value + " :>>>>>>>>>>>>>>");
                foreach (FbdElement elem in ParentFbd.Elements)
                {
                    MainManager.WriteInfo(elem.Name + ": Exec=" + elem.ExecutionOrderId);
                }
            }
        }
        [Browsable(false)]
        internal int ExecutionOrderIdRefreshUI
        {
            set {
                ExecutionOrderId = value;
                if (GoFbdElement != null)
                    GoFbdElement.RefreshExecNumber(value);
            }
        }
        
        [Browsable(false)]
        internal virtual int ExecutionOrderId
        {
            get {
                if (executionOrderId<0&& ContainerFbd!=null && !(ContainerFbd.BodyFBD is FFD.BodyFFD) && ParentFbd != null)
                {
                    executionOrderId = ParentFbd.Elements.IndexOf(this);
                }
                return executionOrderId;
            }
            set
            {

                if (ContainerFbd!=null&&!(ContainerFbd.BodyFBD is FFD.BodyFFD))
                {
                    if (ContainerFbd != null && ParentFbd != null && value >= 0 && value != ExecutionOrderId && value < ParentFbd.Elements.Count)
                    {
                        try
                        {
                            var toBeRemoved = this;
                          // ParentFbd.Elements.Remove(toBeRemoved);  //miryousefi 99/05/24
                           //ParentFbd.Elements.Insert(value, this); //miryousefi 99/05/24
                        }

                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
                executionOrderId = value;
                var gofb = this.goFbdElement as GoFunctionBlock;
                if (gofb != null)
                    gofb.RefreshExecNumber(value);
                    /*
                executionOrderId = value;
                if (value == ParentFbd.LastExecutionOrder + 1)
                    ParentFbd.LastExecutionOrder = value;
                 */
            }
        }

         [Browsable(false)]
        public int Level
        {
            get;
            set;
        }

         [Browsable(false)]
         public int LevelInteractive
        {
            get
            {
             return Level   ;
            }
            set
            {
                Level = value;
                if (GoFbdElement != null)
                    GoFbdElement.RefreshLevelText();
            }
        }
        [Browsable(false)]
        public GoFbdElement GoFbdElement
        {
            get { return goFbdElement; }
            set
            {
                goFbdElement = value;
                if (goFbdElement != null)
                    goFbdElement.UpdatePosition();
                DoAfterGofbdElementSet();
            }
        }

        protected virtual void DoAfterGofbdElementSet() 
        {}
        [Category("Location")]
        [DXS.PCE.HSENetwork.BrowsableDynamicProps.DynamicBrowsable("IsNotInCompositeInstance")]
        [Graphical]
        public float Left
        {
            get
            {
                if (goFbdElement != null)
                    Location = goFbdElement.Location;
                return Location.X;
            }
            set
            {
                PointF pos = Location;
                pos.X = value;
                Location = pos;
                if (goFbdElement != null)
                    goFbdElement.Location = pos;
            }
        }

        [Category("Location")]
        [DXS.PCE.HSENetwork.BrowsableDynamicProps.DynamicBrowsable("IsNotInCompositeInstance")]
        [Graphical]
        public float Top
        {
            get
            {
                if (goFbdElement != null)
                    Location = goFbdElement.Location;
                return Location.Y;
            }
            set
            {
                PointF pos = Location;
                pos.Y = value;
                Location = pos;
                if (goFbdElement != null)
                    goFbdElement.Location = pos;
            }
        }

      
        [Browsable(false)]
        public GoFbdElement NodeElement
        {
            get { return GoFbdElement; }
        }

        [Browsable(false)]
        [Category("Size")]
        public SizeF Size
        {
            set
            {
                size.Height = value.Height;
                size.Width = value.Width;
            }
        }

        [Category("Size")]
        [Browsable(false)]
        public float Height
        {
            get { return size.Height; }
            set
            {
                size.Height = value;
                if (NodeElement != null)
                    NodeElement.UpdatePosition();
            }
        }

        [Category("Size")]
        [Browsable(false)]
        public float Width
        {
            get { return size.Width; }
            set
            {
                size.Width = value;
                if (GoFbdElement != null)
                    NodeElement.UpdatePosition();
            }
        }

        [Browsable(false)]
        public PointF Location { get; set; }

        [Graphical]
        public string Documentation
        {
            get { return documentation; }
            set
            {
                setDocumentation(value);
            }
        }

        [Browsable(false)]
        public bool BreakPoint
        {
            get { return breakPoint; }
            set
            {
                breakPoint = value;
                if (GoFbdElement != null)
                    GoFbdElement.UpdateStatus();

                try
                {
                    FbdFunctionBlock fb = null;                       
                    if (goFbdElement != null && goFbdElement.GoFbdEditor.MonitoredInstance != null && goFbdElement.GoFbdEditor.MonitoredInstance is FbdFunctionBlock)
                        fb = (FbdFunctionBlock)goFbdElement.GoFbdEditor.MonitoredInstance;

                    DebuggerDesignEngine.Instance.SetBreakPoint(fb,
                                                                new FbdProgrammingLocation((BodyFbd) ParentBody, this),
                                                                value);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                if (GoFbdElement != null && GoFbdElement.GoFbdEditor != null)
                {
                    //if (value)
                    //    GoFbdElement.GoFbdEditor.AddBreakPoint(this);
                    //else
                    //    GoFbdElement.GoFbdEditor.RemoveBreakPoint(this);
                }
            }
        }

        [Browsable(false)]
        public bool IsActive
        {
            get { return isActive; }
            set
            {
                if (value && goFbdElement != null && goFbdElement.GoFbdEditor.MonitoredInstance is FbdFunctionBlock)
                {
                    var fb = (FbdFunctionBlock) GoFbdElement.GoFbdEditor.MonitoredInstance;
                    goFbdElement.GoFbdEditor.Invoke(new OpenEditorDelegate(OpenEditor), fb);
                }
                isActive = value;
                if (goFbdElement != null)
                    goFbdElement.UpdateStatus();
                // goFbdElement.GoFbdEditor.Invoke(new MethodInvoker(goFbdElement.UpdateStatus));
            }
        }

        [Browsable(false)]
        public bool IsInactive
        {
            get { return isInactive; }
            set
            {
                isInactive = value;

                if (goFbdElement != null)
                    goFbdElement.UpdateStatus();
                // goFbdElement.GoFbdEditor.Invoke(new MethodInvoker(goFbdElement.UpdateStatus));
            }
        }

        public abstract String TypeName { get; set; }
        
        [NonSerialized]
        private Font fontCache;
        [Browsable(false)]
        [ReadOnly(false)]
        [ToBeSaved]
        [Editor(typeof (FontEditor), typeof (UITypeEditor))]
        public Font Font
        {
            get {
                if (fontCache == null)
                    UpdateFontCache();
                
                return fontCache; }
            set
            {
                if (value == null)
                    return;
                fontName = value.Name;
                fontSize = value.Size;
                fontStyle = value.Style;
                UpdateFontCache();
                UpdateUI();
            }
        }
        
        [Browsable(false)]
        [ToBeSaved]
        public string FontName
    {
        get
        {
            return FontName;
        }
            set
            {
                fontName = value;
                UpdateFontCache();
            }
    }

        //[Browsable(false)]
        //[ReadOnly(false)]
        //[ToBeSaved]
        //public int FontSize
        //{
        //    get { return (int)(Font != null ? Font.Size : 12); }
        //    set
        //    {
        //        if (value < 6 || value > 25)
        //            return;
        //        Font = new Font(Font.Name, value, Font.Style);
        //        UpdateUI();
        //    }
        //}

        [Browsable(false)]
        [ToBeSaved]
        public float FontSize
        {
            get
            {
                return fontSize;
            }
            set
            {
                fontSize = value;
                UpdateFontCache();
            }
        }

        [Browsable(false)]
        [ToBeSaved]
        public FontStyle FontStyle
    {
        get
        {
            return fontStyle;
        }
            set
            {
                fontStyle = value;
                UpdateFontCache();
            }
    }

        private void UpdateFontCache()
        {
            if (string.IsNullOrEmpty(fontName) && ParentFbd != null)
                fontCache = ParentFbd.DefFont;
            else if (!string.IsNullOrEmpty(fontName) )
            {
                fontCache = Constants.TryGetFont(fontName,fontSize,fontStyle);
            }

        }

        [Browsable(false)]
        [ReadOnly(false)]
        [ToBeSaved]
        [Editor(typeof (ColorEditor), typeof (UITypeEditor))]
        public Color FontColor
        {
            get { return fontColor; }
            set
            {
                fontColor = value;
            }
        }


        [Browsable(false)]
        //[Browsable(true)]
        [ReadOnly(false)]
        [ToBeSaved]
        [Editor(typeof (ColorEditor), typeof (UITypeEditor))]
        public Color Color1
        {
            get {
                return color1;
            }
            set
            {
                color1 = value;
                //UpdateUI();
                if (goFbdElement != null)
                {
                    goFbdElement.UpdateFrameUI();
                }
            }
        }

        [Browsable(false)]
        [ReadOnly(false)]
        [Editor(typeof (ColorEditor), typeof (UITypeEditor))]
        public Color InactiveColor
        {
            get { return inactiveColor; }
            set
            {
                inactiveColor = value;
                //UpdateUI();
                if (goFbdElement != null)
                {
                    goFbdElement.UpdateFrameUI();
                }
            }
        }


        [Browsable(false)]
        //[Browsable(true)]
        [ReadOnly(false)]
        [ToBeSaved]
        [Editor(typeof (ColorEditor), typeof (UITypeEditor))]
        public Color Color2
        {
            get { return color2; }
            set
            {
                color2 = value;
                if (goFbdElement != null)
                {
                    goFbdElement.UpdateFrameUI();
                }
            }
        }

        [Browsable(false)]
        public bool IsShadowed
        {
            get { return isShadowed; }
            set
            {
                isShadowed = value;
                UpdateUI();
            }
        }

        [Browsable(false)]
        public abstract List<FbdLink> FbdLinks { get; }

        [Browsable(false)]
        public abstract List<FbdLink> FbdInputLinks { get; }

        public override void ApplyErrorStatusChangeToUI()
        {
            if (GoFbdElement != null)
                GoFbdElement.UpdateFrameUI();
        }

        [Browsable(false)]
        public bool Inactive
        {
            get { return inactive; }
            set
            {
                bool oldvalue = inactive;
                inactive = value;
                if (GoFbdElement != null && oldvalue!=value)
                    GoFbdElement.UpdateFrameUI();
            }
        }

        [Browsable(false)]
        public bool IsDetached
        {
            get
            {
                return isDetached;
            }
        }

        [Browsable(false)]
        public override GoObject GoObject
        {
            get
            {
                return GoFbdElement;
            }
        }
        [Browsable(false)]
        public abstract int IncommingLinkCount { get; }


        [Browsable(false)]
        public bool ShowExecOrder { get; set; }

        [Browsable(true)]
        public bool ShowExecOrderForPropertyGrid
        {
            get
            {
                return ShowExecOrder;
            }
            set
            {
                ShowExecOrder = value;
                if (GoFbdElement != null)
                {
                    GoFbdElement.Refresh();
                }
                
            }

        }

        public virtual string DisplayTitle
        {
            get
            {
                return Name;
            }
        }

        #endregion

        #region Methods

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            isDetached = false;
            ParentFbd = fbd;
            ContainerFbd = fbd;
            if(!MainManager.Loading && fbd.LocalIdExists(LocalId, this))
                LocalId = fbd.getLocalId();
            ReloadContainerRelatedAppearance();
            fbd.Elements.Add(this);
            if (ParentBody.PouBase.NameManager!=null)
            fbd.BodyFBD.PouBase.NameManager.AddElement(this);
        }

        public override void Detach()
        {
            isDetached = true;
            ParentFbd = null;
            ContainerFbd = null;
            if(goFbdElement != null && GoFbdElement.GoFbdEditor != null)
                goFbdElement.GoFbdEditor = null;
        }

        private void InitAppearance(Fbd fbd)
        {
            Font = fbd.DefFont;
            Color1 = fbd.DefColor1;
            Color2 = fbd.DefColor2;
            FontColor = fbd.DefFontColor;
            string FontStr = ParentFbd.DefFont.Name;
            Font = MainManager.GetFont(FontStr);
            //var fc = new FontConverter();
            //Font = (Font)fc.ConvertFromString(FontStr);

            //      Font = new Font(Font.Name, Font.Size, Font.Style);
        }

        protected virtual void setDocumentation(string Value)
        {
            if (documentation != Value)
            {
                if (GoFbdElement != null)
                {
                    GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
                    GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
                }
                documentation = Value;
            }
        }

        public virtual void CopyTo(GoFbdElement goElement)
        {
            try
            {
                var dest = goElement.FbdElement;
                dest.goFbdElement = goElement;
                //dest.ContainerFbd = ContainerFbd;
                goElement.Location = Location;
                dest.ExecutionOrderId = this.ParentFbd.BodyFBD.FbdElements.Count;  //Miryousefi add
                dest.ShowExecOrder = this.ShowExecOrder;     //Miryousefi add
               // dest.GoExecutionOrder = goElement.GoExecutionOrder;
                goElement.Initialize(false, false);
                CopyTo(dest);    
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public virtual void CopyTo(FbdElement fbdElement)
        {
            try
            {
                var dest = fbdElement;
                //dest.ContainerFbd = ContainerFbd;
                dest.Location = Location;
                dest.LocalId = LocalId;
                if(this is FbdFunctionFunctionBlockBase)
                 //   dest.ExecutionOrderId = ExecutionOrderId;  //Miryousefi delete
                dest.ExecutionOrderId = this.ParentFbd.BodyFBD.FbdElements.Count;  //Miryousefi add
                dest.ShowExecOrder = this.ShowExecOrder; //miryousefi add
                dest.Documentation = Documentation;
                var fnt = new Font(Font.Name, Font.Size, Font.Style);
                dest.Font = fnt;
                dest.FontColor = FontColor;
                dest.Color1 = Color1;
                dest.Color2 = Color2;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal void UpdateUI()
        {
            if (GoFbdElement == null || GoFbdElement.FbdElement == null)
                return;
            GoFbdElement.UpdateAppearance();
        }

        #region Save & Load

        public virtual void Save(XmlDocument doc, XmlElement parentNode)
        {
        }

        public override void RemoveImplicitVariables()
        {
        }

        public override void AddImplicitVariables(VariableManager vm)
        {
        }

        #endregion

        public abstract string GetPinVariable(FBDPin pin);
        #endregion

        protected void SaveAppearance(XmlDocument doc, XmlElement newNode)
        {
            #region Appearance

            var fontConvertor = new FontConverter();
            XmlHandler.AddAttribute(doc, newNode, "font", fontConvertor.ConvertToString(Font));
            XmlHandler.AddAttribute(doc, newNode, "fontColor", FontColor.ToArgb().ToString());
            XmlHandler.AddAttribute(doc, newNode, "fontColor", FontColor.ToArgb().ToString());
            //.ConvertToString(FontColor));

            XmlHandler.AddAttribute(doc, newNode, "color1", Color1.ToArgb().ToString());
            XmlHandler.AddAttribute(doc, newNode, "color2", Color2.ToArgb().ToString());

            #endregion
        }

        protected void ReloadContainerRelatedAppearance()
        {
            try
            {
                if (ParentFbd == null)
                    return;

                //Color fntcolor = ParentFbd.DefFontColor;
                //string FontStr = ParentFbd.DefFont.Name;
                //color1 = ParentFbd.DefColor1;
                //color2 = ParentFbd.DefColor2;
                //var fc = new FontConverter();
                //Font = (Font)fc.ConvertFromString(FontStr);
                //Font = new Font(Font.Name, ParentFbd.DefFont.Size, Font.Style);
                //FontColor = fntcolor;
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected void LoadAppearance(Fbd fbd, XmlNode Node)
        {
            #region Load Appearance

            try
            {
                string FontStr = null;
                var fntcolor = Color.Black;
                if(fbd != null)
                {
                    fntcolor = fbd.DefFontColor;
                    FontStr = fbd.DefFont.Name;
                    Color1 = fbd.DefColor1;
                    Color2 = fbd.DefColor2;
                }

                var cc = new ColorConverter();
                if (Node.Attributes.GetNamedItem("font") != null &&
                    Node.Attributes.GetNamedItem("font").Value != null)
                {
                    FontStr = Node.Attributes.GetNamedItem("font").Value;
                }

                if (Node.Attributes.GetNamedItem("fontColor") != null &&
                    Node.Attributes.GetNamedItem("fontColor").Value != null)
                {
                    string fontColorStr = Node.Attributes.GetNamedItem("fontColor").Value;
                    try
                    {
                        fntcolor = Color.FromArgb(int.Parse(fontColorStr));
                    }
                    catch
                    {
                        fntcolor = Color.FromName(fontColorStr);
                        //MainManager.WriteError(e);                        
                    }
                }
                if (Node.Attributes.GetNamedItem("color1") != null &&
                    Node.Attributes.GetNamedItem("color1").Value != null)
                {
                    string s = Node.Attributes.GetNamedItem("color1").Value;
                    try
                    {
                        Color1 = Color.FromArgb(int.Parse(s));
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                        Color1 = (Color) cc.ConvertFromString(s.Replace(";", ","));
                    }
                }
                if (Node.Attributes.GetNamedItem("color2") != null &&
                    Node.Attributes.GetNamedItem("color2").Value != null)
                {
                    string s = Node.Attributes.GetNamedItem("color2").Value;
                    try
                    {
                        Color2 = Color.FromArgb(int.Parse(s)); //  (Color)cc.ConvertFrom(int.Parse(s));
                    }
                    catch
                    {
                        Color2 = (Color) cc.ConvertFromString(s.Replace(";", ","));
                    }
                }
                var fc = new FontConverter();

                if (fbd != null && FontStr != null)
                {
                    Font = MainManager.GetFont(FontStr);
                    //Font = (Font)fc.ConvertFromString(FontStr);
                    //     Font = new Font(Font.Name, fbd.DefFont.Size, Font.Style);
                }
                FontColor = fntcolor;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            #endregion
        }

        public static bool isVar(FbdElementType elem)
        {
            return elem == FbdElementType.InputVariable || elem == FbdElementType.OutputVariable
                   || elem == FbdElementType.TempVariable || elem == FbdElementType.LocalVariable
                   || elem == FbdElementType.AccessVariable;
        }

        public static FbdElementType VarClass2FbdElementType(VariableClass vc)
        {
            switch (vc)
            {
                case VariableClass.Input:
                    return FbdElementType.InputVariable;
                case VariableClass.Output:
                    return FbdElementType.OutputVariable;
                case VariableClass.Temp:
                    return FbdElementType.TempVariable;
                case VariableClass.Local:
                    return FbdElementType.LocalVariable;
                case VariableClass.AccessVar:
                    return FbdElementType.AccessVariable;
                case VariableClass.ImplicitLocal:
                    return FbdElementType.LocalVariable;
                case VariableClass.Extern:
                    return FbdElementType.ExternalVariable;
                case VariableClass.Data:
                    return FbdElementType.DataVariable;
                default:
                    return 0;
            }
        }

        public override void AddError(string errrorDesc)
        {
            AddError(new FBDErrorElement(errrorDesc, this));
        }
        [Browsable(false)]
        public virtual List<VariableBase> getMonitorVars(List<FbdElement> visitedBlocks )
        {
//            get
            {
                if (visitedBlocks.IndexOf(this)<0)
                    visitedBlocks.Add(this);
                return new List<VariableBase>();
            }
        }
        [Browsable(false)]
        public virtual List<ConnectedLink> Links
        {
            get
            {
                return new List<ConnectedLink>();
            }
        }

        public bool ShowExecOrde { get; internal set; }

        public override void DoBeforeDelete()
        {
            /*
            int current_exe_ord = this.ExecutionOrderId;
            foreach(FbdElement fbdElem in this.ParentFbd.Elements)
            {
                if (fbdElem.ExecutionOrderId > current_exe_ord)
                    fbdElem.ExecutionOrderId--;
            } */
            base.DoBeforeDelete();
            if (Error)
            {
                MainManager.Instance.RemoveElementErrors(this);
            }
        }

        public virtual DataType GetVariableTypicalStorage(string varName)
        {
            return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        }

        public override void PreDispose()
        {
            base.PreDispose();
            GoFbdElement = null;
        }

        public virtual void ShowSelf()
        {
            MainManager.WriteError("This Item Cannot View Itself");
        }

        public virtual FbdElement Clone(Fbd newFbd)
        {
            return null;
        }
        #region ICustomTypeDescriptor Members

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return GetProperties();
        }
        // public PropertyDescriptorCollection PropertiesCache
        public PropertyDescriptorCollection GetProperties()
        {
            // use new implemented class to get properties
            return DynamicTypeDescriptor.GetProperties(this);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

        #endregion
    }

    [Flags]
    public enum FbdElementType
    {
        None = 0,
        Function = 1,
        FunctionBlock = 2,
        InputVariable = 4,
        OutputVariable =8,
        TempVariable = 16,
        LocalVariable = 32,
        AccessVariable = 64,
        InputExpression = 128,
        OutputExpression = 256,
        Jump = 512,
        Label = 1024,
        Return = 2048,
        CompositBlock = 4096,
        Text = 8192,
        ExternalVariable = 16384,
        DataVariable = 32768,
    }
}
