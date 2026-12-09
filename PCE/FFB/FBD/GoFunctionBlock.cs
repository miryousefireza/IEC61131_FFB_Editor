using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Project;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoFunctionBlock : GoFunctionFunctionBlockBase
    {
        #region Prefrences

        internal static readonly Color fontColor = Color.Black;
        internal static readonly string fontName = "Arial";
        internal static readonly int fontSize = 6;
        internal static readonly FontStyle fontStyle = FontStyle.Regular;
        internal static readonly int NeckAfterSpace; //6;
        internal static readonly int NeckBeforeSpace = 0; //6;
        internal static readonly int NeckBottomMargin = 3;

        internal static readonly int NeckDepth = 12; //20;
        internal static readonly int NeckLeftMargin = 6;
        internal static readonly int NeckRightMargin = 6;
        internal static readonly int NeckTopMargin = 3;

        public new static Color Color1 = Color.FromArgb(0xA8, 0xB8, 0xDA);
        public new static Color Color1NotAddedToFlexible = Color.FromArgb(0xB8, 0xB8, 0xB8);
        //protected Color Color1 = Color.White;
        protected new static Color Color2 = Color.White;
        protected static Color FrameColor = Color.Black;
        internal static int NeckHeight = 12; //20;

        #endregion Prefrences

        #region Constructors

        public GoFunctionBlock(string manIdDevId, Fbd fbd, GoFbdEditorBase editor, DeviceFarinehType deployedOnDevice,
                               string functionBlockName, bool doInitialize)
            : this(manIdDevId, fbd, editor, deployedOnDevice, functionBlockName, doInitialize, false)
        {
        }

        public GoFunctionBlock(string manIdDevId, Fbd fbd, GoFbdEditorBase editor, DeviceFarinehType deployedOnDevice,
                               string functionBlockName, bool doInitialize, bool isCopy)
            : base(editor)
        {
            FbdElement = new FbdFunctionBlock(manIdDevId, fbd, this, deployedOnDevice, functionBlockName, isCopy);
            if (doInitialize)
            {
                Initialize(false, true);
            }
        }

        public GoFunctionBlock(GoFbdEditorBase editor, FbdFunctionBlock fbdFunctionBlock, bool DoInitialize)
            : base(editor)
        {
            FbdElement = fbdFunctionBlock;
            if (DoInitialize)
                Initialize(false, false);
        }

        #endregion

        #region Fields

        //for pin search
        private static int lastPinIndex = -1;
        private static string lastSearchedChar;

        protected GoText txtDeviceName;
        protected GoText txtInstanceName;

        #endregion

        #region Properties

        [Browsable(true)]
        public virtual string InstanceName
        {
            get
            {
                string res = "";
                if (RelatedFunctionBlock != null)
                    res = RelatedFunctionBlock.BlockTag;

                return res;
            }
            set
            {
                if (RelatedFunctionBlock != null)
                {
                    RelatedFunctionBlock.BlockTag = value;
                }
                if (RelatedFunctionBlock != null)
                    RelatedFunctionBlock.InstanceName = value;
            }
        }

        [Browsable(false)]
        public FbdFunctionBlock RelatedFunctionBlock
        {
            get { return (FbdFunctionBlock) FbdElement; }
            set
            {
                if (FbdElement == null)
                    FbdElement = value;
                RelatedFunctionBlock.UpdateUIDuetoDeployedChanged();
            }
        }

        [Browsable(false)]
        public int ExecutionOrderID
        {
            get { return RelatedFunctionBlock.ExecutionOrderId; }
        }

        #endregion

        #region Methods

        protected static string GetLastToken(string path)
        {
            string[] tokens = path.Split(new[] {'\\'});
            return tokens[tokens.Length - 1];
        }

        protected static string GetLastTokenWithoutDot(string path)
        {
            string lastToken = GetLastToken(path);
            if (lastToken.Contains("."))
            {
                return lastToken.Substring(0, lastToken.IndexOf('.'));
            }
            return lastToken;
        }

        public override void InitComponents()
        {
            InitInstanceName();
            InitDeviceName();
            base.InitComponents();
            
    }

        public override void AddComponents()
        {
            base.AddComponents();
            if (FBDFunctionFunctionBlockBase.ShowExecOrder)
            {
                Add(txtExecOrder);
      //          Add(txtLevel);
            }
            Add(txtInstanceName);
            Add(txtDeviceName);

        }

        protected override float CalculateBlockBodyWidth()
        {
            float result = base.CalculateBlockBodyWidth();
              if (txtInstanceName != null)
                result = Math.Max(result, Math.Max(txtInstanceName.Width, txtInstanceName.Width));
            if (txtDeviceName != null)
                result = Math.Max(result, Math.Max(txtDeviceName.Width, txtDeviceName.Width));
            return result;
        }

        protected override void RemoveComponents()
        {
            base.RemoveComponents();
            Remove(txtInstanceName);
            Remove(txtDeviceName);
        }

        public override void CalculatePositions()
        {
            try
            {
                var OldPos = new PointF(Position.X, Position.Y);
                //            RemoveComponents();
                Position = new PointF(0, 0);
                base.CalculatePositions();
                float BodyStart = 0;
                if (InputViews.Count > 0)
                    BodyStart = GoFbdPin.DefPortWidth;
                float BodyWidth = CalculateBlockBodyWidth();
                if (fbdFrame != null)
                    txtInstanceName.Position =
                        new PointF(fbdFrame.Left + (BodyWidth - txtInstanceName.Width) / 2,
                                   -(txtInstanceName.Height + SpaceBetweenVariables / 4));
                //new PointF(BodyStart + (BodyWidth - txtInstanceName.Width)/2,
                //           -(txtInstanceName.Height + SpaceBetweenVariables/4));
                if (fbdFrame != null)
                    txtDeviceName.Position =
                        new PointF(BodyStart + (BodyWidth - txtDeviceName.Width) / 2,
                                   fbdFrame.Bottom + 2);
                if (txtExecOrder != null && FbdFrame != null)
                {
                    txtExecOrder.Location = new PointF(FbdFrame.Left + 3, FbdFrame.Bottom-txtExecOrder.Height - 3);
                    txtLevel.Location = new PointF(txtExecOrder.Right, txtExecOrder.Top);
                }
                Position = OldPos;
                FbdElement.Location = OldPos;
                //          AddComponents();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void SetUpExportData_EventMenuItem_Click(object sender, EventArgs e)
        {
           
        }

      
        private void DownloadAllModifiedParameterValuesItem_Click(object sender, EventArgs e)
        {
        }
        private void DownloadAllModifiedParameterValuesWithChangeModeItem_Click(object sender, EventArgs e)
        {
        }

        private void ImportValuesContextMenu_Popup(object sender, EventArgs e)
        {
            var ImportValuesParentMenu = (MenuItem) sender;
            ImportValuesParentMenu.MenuItems.Clear();
            foreach (FbdElement fbdElement in FBDFunctionFunctionBlockBase.ParentFbd.Elements)
                if (fbdElement is FbdFunctionBlock)
                {
                    var blockBase = (FbdFunctionBlock) fbdElement;
                    if (blockBase.TypeName != FBDFunctionFunctionBlockBase.TypeName ||
                        blockBase == FBDFunctionFunctionBlockBase)
                        continue;
                    var menuItem =
                        new MenuItem(blockBase.BlockTag) {Tag = FBDFunctionFunctionBlockBase};
                    menuItem.Click += cmnuImportBlockValue_Click;
                    ImportValuesParentMenu.MenuItems.Add(menuItem);
                }
            ImportValuesParentMenu.Text = "Import Form Block";
        }

        internal void cmnuImportBlockValue_Click(object sender, EventArgs e)
        {
            var mi = (MenuItem) sender;
            var destFb = (FbdFunctionBlock) mi.Tag;
            var srcFb = (FbdFunctionBlock) RelatedFunctionBlock.ParentFbd.getBlock(mi.Text);

            if (destFb.InstanceVariableManager != null && srcFb.InstanceVariableManager != null)
            {
                var oldChNo = destFb.ChannelNo;
                destFb.InstanceVariableManager.ImportValues(srcFb.InstanceVariableManager);
                destFb.ChannelNo = oldChNo;
            }
        }

        internal static void cmnuChangeBlockMode_Click(object sender, EventArgs e)
        {
           
        }

        private void cmnuWatch_Click(object sender, EventArgs e)
        {
            MainManager.AddNewWatch(this);
        }

      

        private void updateAccordingToPou_Popup(object sender, EventArgs e)
        {
            if (RelatedFunctionBlock==null)
            {
                return;
            }
            GoFbdEditor.UpdateBlockAccordingToPou(RelatedFunctionBlock);


        }
        

        private void UpdatePins_OnClick(object sender, EventArgs e)
        {
            RelatedFunctionBlock.SetType(RelatedFunctionBlock.ManIdDevId, RelatedFunctionBlock.TypeName,true,true);
        }

        protected override GoContextMenu GetContextMenu()
        {
            var contextMenu = base.GetContextMenu();
            Printable = !Printable;
            if (GoFbdEditor != null && !(GoFbdEditor.Selection.First is GoFbdPin))
            {
                var miParameters = new MenuItem("Parameters", cmnuWatch_Click);
                contextMenu.MenuItems.Add(miParameters);
            }
#if HISTT//2
            contextMenu.MenuItems.Add(new MenuItem("Parameters (New Watch)", (sender, args) => MainManager.Instance.AddNewWatchShine(this)));
#endif    
            if ( GoFbdEditor != null && !(GoFbdEditor.Selection.First is GoFbdPin))
            {
                if (RelatedFunctionBlock.Deployed)
                {
              
                  
                  
                   
}

                var miRootMenu = new MenuItem("RootMenu");
                miRootMenu.Enabled = MainManager.RootMenuModeEnabled;
                var channelMenu = new MenuItem("Go to Related Channel");
                var miImportValues = new MenuItem("Import From Block...");
                miImportValues.Enabled = MainManager.BlocksParamImportEnabled;
                var getSnapShotMenuITem = new MenuItem("Export Selection To File");
                var updatePinsMenuITem = new MenuItem("Update Pins According to POUBase");
                //var copyToClipBoardMenuItem = new MenuItem("Copy Selection To Clipboard");

                {
                  
                    if (MainManager.LogicEditEnabled)
                        contextMenu.MenuItems.Add(miImportValues);
                    contextMenu.MenuItems.Add(getSnapShotMenuITem);
                //    contextMenu.MenuItems.Add(copyToClipBoardMenuItem);
                   
                    var miUpdateAccordingToPouMenuItem = new MenuItem("UpdateBlock according to POU");
                    miUpdateAccordingToPouMenuItem.Visible = false;
                    miUpdateAccordingToPouMenuItem.Click -= updateAccordingToPou_Popup;
                    miUpdateAccordingToPouMenuItem.Click += updateAccordingToPou_Popup;
                    contextMenu.MenuItems.Add(miUpdateAccordingToPouMenuItem);
                    
                }
                updatePinsMenuITem.Click += UpdatePins_OnClick;
                contextMenu.MenuItems.Add(updatePinsMenuITem);

                getSnapShotMenuITem.Click += getSnapShotMenuITem_Click;
                //copyToClipBoardMenuItem.Click += new EventHandler(copyToClipBoardMenuItem_Click);
               
                miImportValues.Select += ImportValuesContextMenu_Popup;

                if (RelatedFunctionBlock.Deployed && MainManager.LogicEditEnabled)
                    contextMenu.MenuItems.Add(miRootMenu);

                
#if Debug || Farineh || Enhanced_Schedule_Menues                
            }
#endif
#if Debug
            var cloneObjectForMemoryMenu = new MenuItem("Clone This Function Block 10000 Times");
            cloneObjectForMemoryMenu.Click += CloneObject_Click;
            contextMenu.MenuItems.Add(cloneObjectForMemoryMenu);
#endif
            return contextMenu;
        }

     
        private void CloneObject_Click(object sender, EventArgs e)
        {
            
        }


        void getSnapShotMenuITem_Click(object sender, EventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.DefaultExt = "bmp";
            dialog.ValidateNames = true;
            dialog.Filter = "Bitmap Image (*.bmp)|*.bmp";
            var dialogres = dialog.ShowDialog();
            var selection = new GoCollection();
            selection.AddRange(GoFbdEditor.Selection);
            GoFbdEditor.Selection.Clear();
            Bitmap bmp = GoFbdEditor.GetBitmapFromCollection(selection);
            GoFbdEditor.Selection.AddRange(selection);
            if (dialogres == DialogResult.OK)
            {
                try
                {
                    bmp.Save(dialog.FileName);
                }
                catch(Exception ex)
                {
                    DialogManager.ShowError(ex.Message);
                }
                finally
                {
                    bmp.Dispose();
                }
            }
        }

      

        protected override float CalculateTypeNamePosition(float x, float y)
        {
            if (txtTypeName == null)
                return 0;
            if (RelatedFunctionBlock.ShowExecOrder && txtExecOrder != null)
            {
                if (fbdFrame != null)
                    txtExecOrder.Location = new PointF(x, this.fbdFrame.Bottom - txtExecOrder.Height - 3);//y + NeckTopMargin); 
                else
                    txtExecOrder.Location = new PointF(x, this.Bottom - txtExecOrder.Height - 3);//y + NeckTopMargin); 
            }
            txtTypeName.Position = new PointF( x, y + NeckTopMargin);
            return txtTypeName.Bounds.Bottom + NeckBottomMargin + NeckAfterSpace;
        }

        protected override void CalculateFramePosition(float left, float top, float width, float height)
        {
            if (fbdFrame == null)
                return;
            fbdFrame.Bounds = new RectangleF(left, top, width, height);
        }

        public override void RefreshInstanceName()
        {
            if (txtInstanceName == null)
            {
                return;
            }

            txtInstanceName.Text = string.IsNullOrEmpty(InstanceName) ? "" : InstanceName.Trim();
            txtDeviceName.Text = "";
            
            CalculatePositions();
            //ke860312    InitInstanceName();	
        }

        protected void InitInstanceName()
        {
            if (txtInstanceName == null)
                txtInstanceName = new GoText();
            txtInstanceName.Selectable = false;// true;
            if (txtDeviceName == null)
                txtDeviceName = new GoText();
            txtDeviceName.Selectable = false;// true;
            UpdateAppearance();
            txtInstanceName.Text = InstanceName;
            txtInstanceName.Selectable = false;
            txtInstanceName.Alignment = MiddleCenter;
            txtInstanceName.AutoResizes = true;
        }

        protected new void InitDeviceName()
        {
            if (txtDeviceName == null)
                txtDeviceName = new GoText();
            UpdateAppearance();
            if (RelatedFunctionBlock != null &&
                RelatedFunctionBlock.DeployedOnDevice != null)
                txtDeviceName.Text = RelatedFunctionBlock.DeployedOnDevice.DeviceTag;
            txtDeviceName.Selectable = false;
            txtDeviceName.Alignment = MiddleCenter;
            txtDeviceName.AutoResizes = true;
        }

        public override void CreateFrame()
        {
                fbdFrame = new FunctionFrame();
         
        }

        public override GoObject CopyObject(GoCopyDictionary env)
        {
            try
            {
                if (GoFbdEditor == null)
                {                    
                    var r = RelatedFunctionBlock.InstanceMultipleVar;
                    //var multiplicity = r != null ? r.Multiplicity : 0;
                    GoFbdEditor = GoFbdEditorBase.pasteEditor;
                    var e = RelatedFunctionBlock.InstanceVariableManager;
                    FbdElement.ContainerFbd = GoFbdEditor!=null?GoFbdEditor.Fbd:null;
                    e = RelatedFunctionBlock.InstanceVariableManager;
                    //e.MultipleVar.Multiplicity = multiplicity;
                }
                var copy =
                    new GoFunctionBlock(RelatedFunctionBlock.ManIdDevId, null,
                                        GoFbdEditor, RelatedFunctionBlock.DeployedOnDevice,
                                        RelatedFunctionBlock.TypeName,
                                        false, true);
                FbdElement.CopyTo(copy);
                var copyIVM = ((FbdFunctionBlock) copy.FbdElement).InstanceVariableManager;
                var srcIVM = ((FbdFunctionBlock) FbdElement).InstanceVariableManager;
                if (copyIVM != null && srcIVM != null)
                    copyIVM.ImportValues(srcIVM);
                env.Add(this, copy);
                copy.RelatedFunctionBlock.Multiplicity = RelatedFunctionBlock.Multiplicity;
                var fb = copy.RelatedFunctionBlock;

                if (fb != null && fb.Pou != null && fb.Pou.BlockPouType != BlockPouTypeEnum.StandardFFPou)
                    copy.RelatedFunctionBlock.DeployedOnDevice = null;
                //InputViews.CopyTo(cp[]);
                //copy.InputViews.
//            copy.RelatedFunctionBlock.InstanceVariableManager.MultipleVar.Multiplicity
                copy.RelatedFunctionBlock.UpdateGoBlockMultiplocity();
                return copy;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public override string GetToolTip(GoView view)
        {
          //  var tooltip = new ToolTip();          
             string result = "";
            try
            {
                result += "BlockTag: " + RelatedFunctionBlock.BlockTag;
                if (RelatedFunctionBlock.Pou != null)
                {
                    result += "\nDDItemID: " + RelatedFunctionBlock.Pou.DisplayDDItemId;
                }
                if (RelatedFunctionBlock.Error)
                    result += "\nError: " + RelatedFunctionBlock.Errors[0].Description;
                if (RelatedFunctionBlock.InstanceVariableManager != null && RelatedFunctionBlock.Pou != null)
                    result += "\nFFBBaseVariableCount: " +(RelatedFunctionBlock.FFBBaseVarCount).ToString(); //FFBBaseVarCount;
                //if (RelatedFunctionBlock.InstanceVariableManager != null)
                //    result += "\nRecursive VariableCount: " +
                //              RelatedFunctionBlock.InstanceVariableManager.RecursiveVariableCount;

                if (RelatedFunctionBlock.Pou != null && !string.IsNullOrEmpty(RelatedFunctionBlock.Pou.ToolTipText))
                    result += "\nHint: " + RelatedFunctionBlock.Pou.ToolTipText;

               
                

                if (RelatedFunctionBlock.DeployedOnDevice != null)
                {
                    RelatedFunctionBlock.UpdateLastExecutionTime();

                    if (RelatedFunctionBlock.IsIOBlock)
                        result += "\nChannel Number: " + RelatedFunctionBlock.ChannelNo;
                    RelatedFunctionBlock.UpdateLastExecutionTime();
                    if (RelatedFunctionBlock.LastActualExecutionTimeMilliSec > 0)
                        result += "\nLastExecutionTime: " + RelatedFunctionBlock.LastActualExecutionTimeMilliSec;
                    if (RelatedFunctionBlock.LastActualExecutionTimeMilliSec > 0 && RelatedFunctionBlock.MinNonZeroActualExecutionTimeAssigned)
                        result += "\nMinNonZeroExecutionTime: " + RelatedFunctionBlock.MinNonZeroActualExecutionTimeMilliSec;
                    if (RelatedFunctionBlock.LastActualExecutionTimeMilliSec > 0)
                        result += "\nMaxExecutionTime: " + RelatedFunctionBlock.MaxActualExecutionTimeMilliSec;
                    //string code = RelatedFunctionBlock.Code;
                    //if (!string.IsNullOrEmpty(code))
                    //    result += "\n" + code;
                    if (RelatedFunctionBlock.HasAttributes)
                        result += "\nExecution Time: " + RelatedFunctionBlock.LastActualExecutionTimeMilliSec/*ActualExecutionTimeInMilliSec */+ "millisec";

                    if (!string.IsNullOrEmpty(RelatedFunctionBlock.BlockError))
                        result += "\nBlock Error: " + RelatedFunctionBlock.BlockError;
                }
                if (RelatedFunctionBlock != null && RelatedFunctionBlock.InstanceVariableManager != null)
                    result += "\nParameterCount: " + RelatedFunctionBlock.InstanceVariableManager.Count;
                if (RelatedFunctionBlock!=null)
                result += "\nManIdDevId=" + RelatedFunctionBlock.ManIdDevId;
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

   //         tooltip.ToolTipTitle = result;
        //    tooltip.Draw(view,new DrawToolTipEventArgs(view.));
            return result;
        }

        public override bool RefreshTags(bool undoRedo)
        {
            try
            {

               
            
                if (RelatedFunctionBlock.DeployedOnDevice==null )
                    base.RefreshTags(RelatedFunctionBlock.ActualInstanceVariableManager);

               
                return true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        {
            
            if (RelatedFunctionBlock.FunctionBlock == null)
            {
                DialogManager.ShowError("Block Type Invalid: \"" + FBDFunctionFunctionBlockBase.PouType + "\"");
                return false;
            }
            if (RelatedFunctionBlock.FunctionBlock.Body == null)
                return true;
            Page page = RelatedFunctionBlock.Pou.Body.GetPage();

            if(GoFbdEditor != null)
            {
                var fbi = (FBInstance)GoFbdEditor.BlockInstanceVM.FindVariable(RelatedFunctionBlock.BlockTag);
                page.Editor.BlockInstance = fbi;
                string newClickPath = GoFbdEditor.ClickPath + "." + RelatedFunctionBlock.BlockTag /*+ "_"*/;
                DesktopManager.Instance.OpenEditor(page, newClickPath, GoFbdEditor.BlockInstance);
                return true;
            }
            return false;
        }

        public override void PersonalUpdateAppearance()
        {


            bool souldCalcPos = false;
            if (txtInstanceName != null)
            {
                txtInstanceName.Font = Font;
                txtInstanceName.TextColor = FontColor;
                Position = new PointF(FbdElement.Location.X, FbdElement.Location.Y);
                souldCalcPos = true;
            }
            if (txtTypeName != null)
            {
                txtTypeName.Font = Font;
                txtTypeName.TextColor = FontColor;
                souldCalcPos = true;
            }
            if (txtDeviceName != null)
            {
                txtDeviceName.Font = Font;
                txtDeviceName.Font = Font;
                souldCalcPos = true;
            }
            if (souldCalcPos)
                CalculatePositions();
        }

        public override void PersonalUpdateUI()
        {
            PersonalUpdateAppearance();
        }

        public int getPinIndex(GoFbdPin pin)
        {
            for (int i = 0; i <= Pins.Count - 1; i++)
                if (Pins[i].Equals(pin))
                    return i;
            return -1;
        }

        public GoFbdPin getNextPin(string inputChar)
        {
            if (Pins.Count == 0)
                return null;

            lastSearchedChar = lastSearchedChar + inputChar;
            GoFbdPin found = FindPin(true);
            if (found == null)
            {
                lastSearchedChar = "" + inputChar;
                lastPinIndex = (lastPinIndex == 0) ? Pins.Count - 1 : lastPinIndex - 1;
                found = FindPin(false);
            }
            return found;
        }

        private GoFbdPin FindPin(bool appended)
        {
            int counter = 0;
            do
            {
                if (!appended)
                    updateIndex();
                if (lastPinIndex >= 0 && lastPinIndex <= Pins.Count - 1 &&
                    Pins[lastPinIndex].Name.StartsWith(lastSearchedChar))
                    return Pins[lastPinIndex];
                if (appended)
                    updateIndex();
            } while (counter++ <= Pins.Count);
            return null;
        }

        private void updateIndex()
        {
            if (lastPinIndex + 1 == Pins.Count)
            {
                lastPinIndex = 0;
            }
            else
                lastPinIndex++;
        }

        public override List<SearchedProjectItem> FindUsage()
        {
            XmlTreeNode node;
            if (FBDFunctionFunctionBlockBase != null && (node = FBDFunctionFunctionBlockBase.RelatedTreeNode) != null)
                return ProjectSearcher.Search(SearchArg.Tag, node, "", FBDFunctionFunctionBlockBase.DisplayTypeName, "");

            return new List<SearchedProjectItem>();
        }

        #endregion
    }
}
