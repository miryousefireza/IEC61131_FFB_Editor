using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoVariable : GoNonBlockElement
    {
        #region Prefrences

        private const int TriangleWidth = 10;
        protected new static Color Color1 = Color.FromArgb(0xA8, 0xB8, 0xDA);
        protected new static Color Color2 = Color.White;
        protected static Color FrameColor = Color.Black;

        #endregion Prefrences

        private readonly GoText localTxtValue = new GoText();
        private readonly GoText txtLabel = new GoText();
        private readonly GoText txtValue = new GoText();
        private GoPort leftPort;
        private GoPort rightPort;
        private bool showValue;
        private List<string> WarningList = new List<string>();

        public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        {
            
            if (RelatedFBDVariable == null || !(RelatedFBDVariable.Variable is ExternalVariable))
            {
                return false;
            }
            if (!RelatedFBDVariable.Variable.IsExternal)
                return true;
            //Its an external Variable
            var extVar = RelatedFBDVariable.Variable as ExternalVariable;

            return true;
        }


        public GoVariable(Fbd fbd, GoFbdEditorBase editor, bool suspendLayout, string pVarName)
            : base(editor)
        {
            VariableBase v = editor.VariableManager.FindVariable(pVarName);
            if (v == null)
                return;
            if (v.VarClass == VariableClass.Input)
                FbdElement = new FBDInputVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Output)
                FbdElement = new FBDOutputVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.InOut)
                FbdElement = new FBDLocalVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.AccessVar)
                FbdElement = new FBDLocalVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Extern)
                FbdElement = new FBDExternalVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Data)
                FbdElement = new FBDDataVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Local || v.VarClass == VariableClass.ImplicitLocal)
                //TODO: What should be done for global
                FbdElement = new FBDLocalVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Temp) //TODO: What should be done for global
                FbdElement = new FBDTempVariable(fbd, this, pVarName);
            else if (v.VarClass == VariableClass.Global) //TODO: What should be done for global
                FbdElement = new FBDGlobalVariable(fbd, this, pVarName);

            Initialize(suspendLayout, true);
        }

        public GoVariable(Fbd fbd, GoFbdEditorBase editor, FBDVariable fbdVariable, bool suspendLayout)
            : base(editor)
        {
            FbdElement = fbdVariable;
            Initialize(suspendLayout, true);
        }

        public string Name
        {
            get { return RelatedFBDVariable.Name; }
        }

        public override GoPort RightPort
        {
            get { return rightPort; }
        }

        public override GoPort LeftPort
        {
            get { return leftPort; }
        }

        [Browsable(false)]
        public VariableClass VariableClass
        {
            get
            {
                if (RelatedFBDVariable.Variable != null)
                    return RelatedFBDVariable.Variable.VarClass;
                return VariableClass.None;
            }
        }

        [Browsable(false)]
        public FBDVariable RelatedFBDVariable
        {
            get { return (FBDVariable)FbdElement; }
        }

        public override string GetToolTip(GoView view)
        {
            var result = "";
            if (FbdElement is FBDVariable)
            {
                var fbdElem = ((FBDVariable)FbdElement);
                if (fbdElem != null)
                {
                    result += fbdElem.GetType().Name.Replace("FBD", "");
                    result += "\r\nType: " + fbdElem.Type;
                    if (string.IsNullOrEmpty(fbdElem.Documentation))
                        result += "\r\nDocument: " + fbdElem.Documentation;
                    if (fbdElem.Variable != null && fbdElem.Variable.IsExternal && fbdElem.Variable is ExternalVariable)
                        result += "\r\nExternal Expression: " + ((ExternalVariable)fbdElem.Variable).Expression + "";

                }
                return result;
            }
            return null;
        }

        public override void InitFrame()
        {
            var tmpFrame = new VariableFrame();
            fbdFrame = tmpFrame;
            switch (VariableClass)
            {
                case VariableClass.Input:
                    tmpFrame.RightArrowWidth = TriangleWidth;
                    tmpFrame.LeftArrowWidth = 0;
                    break;
                case VariableClass.Output:
                    tmpFrame.RightArrowWidth = TriangleWidth;
                    //tmpFrame.LeftArrowWidth = 0;
                    /*                    tmpFrame.LeftArrowWidth = TriangleWidth;
                                        tmpFrame.RightArrowWidth = 0;*/
                    break;
                case VariableClass.InOut:
                    tmpFrame.RightArrowWidth = TriangleWidth;
                    tmpFrame.LeftArrowWidth = TriangleWidth;
                    break;
                default:
                    tmpFrame.RightArrowWidth = 0;
                    tmpFrame.LeftArrowWidth = 0;
                    break;
            }
            UpdateFrameUI();
        }

        private GoPort CreatePort()
        {
            GoPort port = new GoPort();
            port.UserObject = this;
            port.Brush = null;
            return port;
        }

        protected void InitRightPort()
        {
            rightPort = CreatePort();
            //rightPort.Style = GoPortStyle.Triangle;
            rightPort.IsValidTo = false;
            rightPort.IsValidFrom = true;
            rightPort.IsValidSelfNode = false;
            rightPort.Style = GoPortStyle.Rectangle;
            rightPort.EndSegmentLength = 5;
            rightPort.Bounds =
                new RectangleF(fbdFrame.Right - TriangleWidth, fbdFrame.Top + (fbdFrame.Height / 2) - 3, TriangleWidth, 5);
            rightPort.Pen = null;
        }

        protected void InitLeftPort()
        {
            leftPort = CreatePort();
            //  leftPort.Style = GoPortStyle.TriangleMiddleLeft;
            leftPort.IsValidTo = true;
            leftPort.IsValidFrom = false;
            leftPort.IsValidSelfNode = false;
            leftPort.Style = GoPortStyle.Rectangle;
            leftPort.EndSegmentLength = 5;
            leftPort.Bounds = new RectangleF(fbdFrame.Left, fbdFrame.Top + (fbdFrame.Height / 2) - 3, TriangleWidth, 5);
            leftPort.Pen = null;
        }

        public override void InitComponents()
        {
            base.InitComponents();
            txtValue.Selectable = false;// true;
            txtValue.BackgroundColor = Color.Khaki;
            txtLabel.Selectable = false;//true;
            txtLabel.BackgroundColor = Color.LightSkyBlue;
            txtExecOrder.Visible = FbdElement.ShowExecOrder;
            txtExecOrder.Text = RelatedFBDVariable.ExecutionOrderId.ToString();
  //          txtLevel.Visible = FbdElement.ShowExecOrder;
    //        txtLevel.Text = RelatedFBDVariable.Level.ToString();
            //txtValue.Text = "input";
            UpdateAppearance();
            if (RelatedFBDVariable.Variable == null)
            {
                InitRightPort();
                InitLeftPort();
            }
            else
                switch (RelatedFBDVariable.Variable.VarClass)
                {
                    case VariableClass.Input:
                        InitRightPort();
                        leftPort = null;
                        break;
                    case VariableClass.Output:
                        InitLeftPort();
                        rightPort = null;
                        break;
                    default:
                        InitRightPort();
                        InitLeftPort();
                        break;
                }
        }

        public override void AddComponents()
        {
            base.AddComponents();
            if (FbdElement.ShowExecOrder)
            {
                Add(txtExecOrder);
    //            Add(txtLevel);
            }
            Add(txtLabel);
            if (rightPort != null)
                Add(rightPort);
            if (leftPort != null)
                Add(leftPort);
        }
        public void RefreshValues()
        {
            try
            {
                if (!this.Contains(txtValue))
                {
                    RefreshTags();
                }
                if (txtValue != null)
                {
                    txtValue.Font = Font;
                    txtValue.TextColor = FontColor;
                    txtValue.Text = RelatedFBDVariable.ActualVariable != null
                                             ? RelatedFBDVariable.ActualVariable.MonitoringDisplayText
                                             : "";
                    if (txtValue.Text == "True")
                        txtValue.TextColor = Color.Red;
                    txtValue.Width = 90;
                    txtValue.Wrapping = true;
                    txtValue.TransparentBackground = true;
                    //  txtValue.StringTrimming = true;
                    txtValue.Resizable = false;
                    txtValue.Selectable = false;//true;
                }
                if (localTxtValue != null)
                {
                    localTxtValue.Font = Font;
                    localTxtValue.TextColor = FontColor;
                    localTxtValue.Text = RelatedFBDVariable.ActualVariable != null
                                             ? RelatedFBDVariable.ActualVariable.MonitoringDisplayText
                                             : "";
                    if (localTxtValue.Text == "True")
                        localTxtValue.TextColor = Color.Red;
                    localTxtValue.Selectable = false;//true;

                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e.Message);
            }
        }
        public override void CalculatePositions()
        {
            if (fbdFrame != null)
                fbdFrame.Bounds =
                 new RectangleF(fbdFrame.Left, fbdFrame.Top, txtLabel.Width + TriangleWidth * 2,
                                txtLabel.Height * 2);

            if (txtLabel != null && fbdFrame != null)
                txtLabel.Location =
                    new PointF(fbdFrame.Left + TriangleWidth,
                               fbdFrame.Top + (fbdFrame.Height /*/ 2*/) - (txtLabel.Height/* / 2*/));

            if (RelatedFBDVariable == null || RelatedFBDVariable.Variable == null)
                return;

            if (txtExecOrder != null && fbdFrame != null)
            {
                txtExecOrder.Location = new PointF(1, fbdFrame.Bottom - txtExecOrder.Height - 3);
            }
            if (txtLevel != null )
            {
                txtLevel.Location = new PointF(10, 1);
            }
            switch (RelatedFBDVariable.Variable.VarClass)
            {
                case VariableClass.Input:
                    if (fbdFrame != null)
                        fbdFrame.Bounds =
                            new RectangleF(fbdFrame.Left, fbdFrame.Top, txtLabel.Width + TriangleWidth * 2,
                                           txtLabel.Height * 2);
                    else
                        if (fbdFrame == null)
                            return;
                    //rightPort.Selectable = true;
                    //FbdFrame.Selectable = true;

                    if (rightPort != null)
                        rightPort.Bounds =
                            new RectangleF(fbdFrame.Right - TriangleWidth, fbdFrame.Top + (fbdFrame.Height / 2) - 3,
                                           TriangleWidth, 5);

                    if (txtValue != null)
                        txtValue.Location = new PointF(fbdFrame.Right + 5, fbdFrame.Top);
                    if (txtLabel != null)
                        txtLabel.Location =
                            new PointF(fbdFrame.Left + TriangleWidth,
                                       fbdFrame.Top + (fbdFrame.Height / 2) - (txtLabel.Height / 2));
                    
                        Size = new SizeF(fbdFrame.Width, fbdFrame.Height);
                    break;

                case VariableClass.Output:
                    //if (fbdFrame != null)
                    //    fbdFrame.Bounds =
                    //        new RectangleF(fbdFrame.Left, fbdFrame.Top, txtLabel.Width + TriangleWidth*2,
                    //                       txtLabel.Height*2);
                    //else
                    if (fbdFrame == null)
                        return;
                    if (leftPort != null)
                        leftPort.Bounds =
                            new RectangleF(fbdFrame.Left, fbdFrame.Top + (fbdFrame.Height / 2) - 3, TriangleWidth, 5);

                    if (txtValue != null)
                        txtValue.Location = new PointF(fbdFrame.Left - txtValue.Width - 5, fbdFrame.Top);

                    if (txtLabel != null)
                        txtLabel.Location =
                            new PointF(fbdFrame.Left + TriangleWidth,
                                       fbdFrame.Top + (fbdFrame.Height / 2) - (txtLabel.Height / 2));
                      Size = new SizeF(fbdFrame.Width, fbdFrame.Height);
                    break;
                //variables which are not input or output
                default:
                    if (fbdFrame == null)
                        //fbdFrame.Bounds =
                        //    new RectangleF(fbdFrame.Left, fbdFrame.Top, txtLabel.Width + TriangleWidth*2,
                        //                   txtLabel.Height*2);
                        return;
                    if (localTxtValue != null)
                        localTxtValue.Location =
                            new PointF(fbdFrame.Left - localTxtValue.Width - 5, fbdFrame.Top);
                    if (rightPort != null)
                        rightPort.Bounds =
                            new RectangleF(fbdFrame.Right - TriangleWidth, fbdFrame.Top + (fbdFrame.Height / 2) - 3,
                                           TriangleWidth, 5);
                    if (leftPort != null)
                        leftPort.Bounds =
                            new RectangleF(fbdFrame.Left, fbdFrame.Top + (fbdFrame.Height / 2) - 3, TriangleWidth, 5);

                    if (txtValue != null)
                        txtValue.Location = new PointF(fbdFrame.Right + 3 + 5, fbdFrame.Top);
                    if (txtLabel != null)
                        txtLabel.Location =
                            new PointF(fbdFrame.Left + TriangleWidth,
                                        fbdFrame.Top + (fbdFrame.Height / 2) - (txtLabel.Height / 2));
                    
                        Size = new SizeF(fbdFrame.Width, fbdFrame.Height);
                    break;
            }
        }
        public override void PersonalUpdateUI()
        {
            if (txtLabel != null)
            {
                txtLabel.Font = Font;
                txtLabel.TextColor = FontColor;
                txtLabel.Text = Name;
                txtLabel.Selectable = false;//true;//KE false;
            }
    
            CalculatePositions();
        }

        public override GoObject CopyObject(GoCopyDictionary env)
        {
//            if (RelatedFBDVariable is FBDOutputVariable)
//                return null;
            if (GoFbdEditor == null)
            {
                GoFbdEditor = GoFbdEditorBase.pasteEditor;
                FbdElement.ContainerFbd = GoFbdEditor.Fbd;
            }
            GoVariable copy =
                GoFbdEditor.CreateGoVar(RelatedFBDVariable.Name);

            if (copy == null)
                return null;
            FbdElement.CopyTo(copy);
            env.Add(this, copy);
            return copy;
        }

        public override List<SearchedProjectItem> FindUsage()
        {
            List<SearchedProjectItem> list = null;
            XmlTreeNode node = null;
            if (RelatedFBDVariable != null && (node = RelatedFBDVariable.RelatedTreeNode) != null)
                list = ProjectSearcher.Search(SearchArg.Variable, node, "\\b" + Name + "\\b", null, null);

            SearchUtil.AddAllUnexisting(list,
                                        ProjectSearcher.Search(SearchArg.Variable, node, "\\b" + Name + "." + "\\b",
                                                               null, null));
            return list;
        }

        public override bool RefreshTags(bool undoRedo)
        {
            PersonalUpdateUI();
            return true;
        }


        private void RemoveTextsOnMonitoringOff()
        {
            try
            {
                switch (RelatedFBDVariable.Variable.VarClass)
                {
                    case VariableClass.Input:
                        if (showValue)
                        {
                            Remove(txtValue);
                            showValue = false;
                            this.Size -= txtValue.Size;

                        }
                        break;
                    case VariableClass.Output:
                        if (showValue)
                        {
                            Remove(txtValue);
                            showValue = false;
                            this.Size -= txtValue.Size;
                        }
                        break;
                    default:
                        if (showValue)
                        {
                            Remove(txtValue);
                            this.Size -= txtValue.Size;
                            //                        Remove(localTxtValue);
                            showValue = false;
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public override void ClearTags()
        {
            RemoveTextsOnMonitoringOff();
            PersonalUpdateUI();
        }
    }
}