using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoExpression : GoNonBlockElement
    {
        #region Prefrences

        internal static readonly Color fontColor = Color.Black;
        internal static readonly string fontName = "Arial";
        internal static readonly int fontSize = 6;
        internal static readonly FontStyle fontStyle = FontStyle.Regular;

        protected new static Color Color1 = Color.FromArgb(0xA8, 0xB8, 0xDA);
        protected new static Color Color2 = Color.White;
        protected static Color FrameColor = Color.Black;

        #endregion Prefrences

        public const float MinWidth = 55;
        public const float redundancy = 20;
        private const int TriangleWidth = 10;
        private readonly GoText txtExpresstion = new GoText();
        private readonly GoText txtValue = new GoText();
        private GoPort leftPort;

        private string name = "";
        private GoPort rightPort;
        private bool showValue;

        public GoExpression(Fbd fbd, GoFbdEditorBase pEditor, ExpressionDirection pDirection)
            : base(pEditor)
        {
            if (pDirection == ExpressionDirection.Input)
                FbdElement = new FBDInputExpression(fbd, this);
            else
                FbdElement = new FBDOutputExpression(fbd, this);
            Initialize(false, true);
        }

        public GoExpression(Fbd fbd, GoFbdEditorBase pEditor, FbdElement pFBDExp)
            : base(pEditor)
        {
            FbdElement = pFBDExp;
            Initialize(false, true);
        }

        public GoExpression(Fbd fbd, GoFbdEditorBase editor, bool suspendLayout, string pName,
                            ExpressionDirection pDirection)
            : base(editor)
        {
            Name = pName;
            if (pDirection == ExpressionDirection.Input)
                FbdElement = new FBDInputExpression(fbd, this);
            else
                FbdElement = new FBDOutputExpression(fbd, this);
            Initialize(suspendLayout, true);
        }

        public string Name
        {
            get { return name; }

            set { name = value; }
        }

        public override GoPort RightPort
        {
            get { return rightPort; }
        }

        public FBDExpression FBDExpression
        {
            get { return FbdElement as FBDExpression; }
            set { FbdElement = value; }
        }

        public ExpressionDirection Direction
        {
            get { return FBDExpression.Direction; }
        }

        [Browsable(false)]
        public string Expression
        {
            get
            {
                if (RelatedFBDExpression == null)
                    return "";
                return RelatedFBDExpression.Expression;
            }
            set
            {
                if (RelatedFBDExpression == null)
                    return;
                RelatedFBDExpression.Expression = value;
            }
        }

        [Browsable(false)]
        public FBDExpression RelatedFBDExpression
        {
            get { return (FBDExpression) FbdElement; }
        }

        public override GoPort LeftPort
        {
            get { return leftPort; }
        }


        public override GoObject CopyObject(GoCopyDictionary env)
        {
            if (GoFbdEditor == null)
            {
                GoFbdEditor = GoFbdEditorBase.pasteEditor;
                FbdElement.ContainerFbd = GoFbdEditor.Fbd;
            }
            var clone = new GoExpression(FBDExpression.ContainerFbd, GoFbdEditor, FBDExpression.Direction)
                            {Expression = Expression};
            FbdElement.CopyTo(clone);
            env.Add(this, clone);
            return clone;
        }

        public override void InitFrame()
        {
            fbdFrame = new ExpressionFrame();
            var tmpFrame = fbdFrame as ExpressionFrame;
            //We see expression as an input variable
            if (tmpFrame != null) tmpFrame.RightArcDepth = TriangleWidth;
            switch (FBDExpression.Direction)
            {
                case ExpressionDirection.Input:
                    tmpFrame.RightArcDepth = TriangleWidth;
                    //           tmpFrame.LeftArcDepth = 0;
                    break;
                case ExpressionDirection.Output:
                    tmpFrame.RightArcDepth = TriangleWidth;
                    //         tmpFrame.LeftArcDepth = 0;
                    /*                    tmpFrame.LeftArrowWidth = TriangleWidth;
                                        tmpFrame.RightArrowWidth = 0;*/
                    break;
                default:
                    //     tmpFrame.RightArrowWidth = 0;
                    //     tmpFrame.LeftArrowWidth = 0;
                    break;
            }
            if (fbdFrame != null)
            {
                fbdFrame.Color1 = Color1;
                fbdFrame.Color2 = Color2;
            }
        }

        protected override GoContextMenu GetContextMenu()
        {
            GoContextMenu contextMenu = base.GetContextMenu();
            var replace = new MenuItem("Replace with...", cmnuReplace_Click);
            if (MainManager.LogicEditEnabled)
                contextMenu.MenuItems.Add(replace);
            return contextMenu;
        }

        private void cmnuReplace_Click(object sender, EventArgs e)
        {
            new ControlLibrary.CommonForms.ReplaceForm(GoFbdEditor).ShowDialog();
        }


        private GoPort CreatePort()
        {
            var port = new GoPort {UserObject = this, Brush = null};
            return port;
        }

        protected void InitRightPort()
        {
            rightPort = CreatePort();
            rightPort.Style = GoPortStyle.Triangle;
            rightPort.IsValidTo = false;
            rightPort.IsValidFrom = true;
            rightPort.IsValidSelfNode = false;
            rightPort.EndSegmentLength = 5;
            rightPort.Bounds = new RectangleF(Right - TriangleWidth, Top, TriangleWidth, Height);
            rightPort.Pen = null;
        }

        protected void InitLeftPort()
        {
            leftPort = CreatePort();
            leftPort.Style = GoPortStyle.TriangleMiddleLeft;
            leftPort.IsValidTo = true;
            leftPort.IsValidFrom = false;
            leftPort.IsValidSelfNode = false;
            leftPort.EndSegmentLength = 5;
            leftPort.Bounds = new RectangleF(Left, Top, TriangleWidth, Height);
            leftPort.Pen = null;
        }

        public override void InitComponents()
        {
            base.InitComponents();
            txtExpresstion.Text = FBDExpression.Expression;
            txtExecOrder.Text = FBDExpression.ExecutionOrderId.ToString();
            txtLevel.Text = FBDExpression.Level.ToString();
            if (Direction == ExpressionDirection.Input)
            {
                InitRightPort();
                leftPort = null;
            }
            else
            {
                InitLeftPort();
                rightPort = null;
            }
            txtExpresstion.Selectable = false;//true;//KE  false;
            txtExpresstion.Alignment = MiddleCenter;
            txtExpresstion.AutoResizes = true;
            RefreshText();

            Height = txtExpresstion.Height + 2;
        }

        protected override void RemoveComponents()
        {
            base.RemoveComponents();

            Remove(txtExpresstion);
            if (rightPort != null)
            {
                Remove(rightPort);
                //                rightPort.Location = new PointF(0, 0);
            }
            if (leftPort != null)
            {
                Remove(leftPort);
                //              leftPort.Location = new PointF(0, 0);
            }
        }

        public override void AddComponents()
        {
            base.AddComponents();
            txtExpresstion.Text = FBDExpression.Expression;
            txtExecOrder.Visible = FBDExpression.ShowExecOrder;
            txtExecOrder.Location = new PointF(0,fbdFrame.Bottom -txtExecOrder.Height - 3);
         //   txtLevel.Visible = FBDExpression.ShowExecOrder;
           // txtLevel.Location = new PointF( 15,0);
          
            if (RelatedFbdElement.ShowExecOrder)
              Add(txtExecOrder);
        //    if (RelatedFbdElement.ShowExecOrder)
          //      Add(txtLevel);
            txtExpresstion.Location = new PointF(/*txtExecOrder.Visible? txtExecOrder.Right:*/0, 0);
            Add(txtExpresstion);
            if (rightPort != null)
            {
                Add(rightPort);
                rightPort.Location = new PointF(0, 0);
            }
            if (leftPort != null)
            {
                Add(leftPort);
                leftPort.Location = new PointF(0, 0);
            }
        }

        public override void CalculatePositions()
        {
            PointF oldPos = Position;
            Location = new PointF(0, 0);
            //            RemoveComponents();
            if (fbdFrame != null)
            {
                CalculateFrameProsition();
            }
            if (rightPort != null)
            {
                rightPort.Bounds =
                    new RectangleF(fbdFrame.Right - TriangleWidth, fbdFrame.Top, TriangleWidth, fbdFrame.Height);
            }
            if (leftPort != null)
                leftPort.Bounds = new RectangleF(fbdFrame.Left, fbdFrame.Top, TriangleWidth, fbdFrame.Height);
            //     this.Size = new SizeF(Math.Max(MinWidth, txtExpresstion.Width + LeftMargin + RightMargin), txtExpresstion.Height + TopMargin + BottomMargin);


            float txtExpresstionLeft = Math.Max(LeftMargin, (Width - txtExpresstion.Width)/2);
            float txtExpressionTop = Math.Min(TopMargin, (Height - txtExpresstion.Height)/2);
            txtExpresstionLeft += Left;
            txtExpressionTop += Top;
            txtExpresstion.Position = new PointF(txtExpresstionLeft, txtExpressionTop);
            CalculateFrameProsition();
            //    txtExpresstion.Selectable = true;
            //   AddComponents();
            Position = oldPos;
        }

        private void CalculateFrameProsition()
        {
            var framerect =
                new RectangleF(0, 0, Math.Max(MinWidth, txtExpresstion.Width + LeftMargin + RightMargin) + redundancy,
                               Math.Min(txtExpresstion.Height + (BottomMargin + TopMargin)/3,
                                        txtExpresstion.Height + TopMargin + BottomMargin)) {Location = Location};
            if (fbdFrame != null)
                fbdFrame.Bounds = framerect;
        }

        public override void PersonalUpdateUI()
        {
            if (txtExpresstion != null)
            {
                txtExpresstion.Font = Font;
                txtExpresstion.TextColor = FontColor;
                txtExpresstion.FontSize = fontSize;
            }
            CalculatePositions();
        }

        public void RefreshText()
        {
            txtExpresstion.Text = FBDExpression.DisplayExpressionText;
            //UpdateU
            txtExpresstion.Multiline = true;
            CalculatePositions();
        }

        public override void UpdateStatus()
        {
            UpdatePoligunIsCurrentColor();
        }

        public override List<SearchedProjectItem> FindUsage()
        {
            XmlTreeNode node;
            if (FBDExpression != null && (node = FBDExpression.RelatedTreeNode) != null)
                return ProjectSearcher.Search(SearchArg.Variable, node, "\\b" + Expression + "\\b", null, null);

            return new List<SearchedProjectItem>();
        }

        public override void ClearTags()
        {
        }

        private void AddTextsOnMonitoringOn()
        {
            switch (RelatedFBDExpression.ActualVariable.VarClass)
            {
                case VariableClass.Input:
                    if (!showValue)
                    {
                        Add(txtValue);
                        showValue = true;
                    }
                    break;
                case VariableClass.Output:
                    if (!showValue)
                    {
                        Add(txtValue);
                        showValue = true;
                    }
                    break;
                default:
                    if (!showValue)
                    {
                        Add(txtValue);
                        showValue = true;
                    }
                    break;
            }
        }

        public override bool RefreshTags(bool undoRedo)
        {
            PersonalUpdateUI();
            return true;
        }

        public override string GetToolTip(GoView view)
        {
            var tooltips = "";
            var fbdElem = RelatedFBDExpression;
            if(fbdElem != null)
            {
                if (fbdElem.TypeName != null)
                    tooltips += "Type: " + fbdElem.ExpressionReturnType + "\r\n";
                tooltips += "Direction: " + fbdElem.Direction;
            }
            if (RelatedFBDExpression.Error)
            {
                if (!string.IsNullOrEmpty(tooltips))
                    tooltips += "\r\n";
                foreach (var error in RelatedFBDExpression.Errors)
                {
                    tooltips += string.IsNullOrEmpty(error.Description) ? error.Description : ", " + error.Description;
                }
            }
            tooltips += "Expression=" + FBDExpression.Expression+"\r\n";
            tooltips += "Documentation=" + FBDExpression.Documentation+"\r\n";
            return string.IsNullOrEmpty(tooltips) ? null : tooltips;
        }

        public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        {
            var expression = FBDExpression.ResultExpression;
            if (GoFbdEditor != null && expression is VariableRefrence)
            {
                var vm = RelatedFBDExpression.RelatingContainerBody.VariableManager; //GoFbdEditor.BlockInstanceVM;
                if(vm == null) return false;
                var v = vm.FindVariable(Expression);
                if (v == null && expression is StructureVarRefrence)
                {
                    var svr = (StructureVarRefrence)expression;
                    var v1 = vm.FindVariable(svr.Name);
                    if (v1 is FBInstance)
                    {
                        var fbInstance = (FBInstance) v1;
                        var blk = fbInstance.RelatedBlock;
                        if(blk != null)
                        {
                            MainManager.Instance.OpenNodeInEditor(blk.ParentBody.PouBase.PouFarinehType.Node);
                            blk.ShowPin(svr.FieldName);
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}