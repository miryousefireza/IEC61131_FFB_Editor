using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.FFB.Ladder
{
    public class BindVariableCoilConverter : StringConverter
    {
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            //true means show a combobox
            return true;
        }

        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            //true will limit to list. false will show the list, but allow free-form entry
            return true;
        }

        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            LDCoil coil = (context.Instance is Object[])
                              ? (LDCoil) ((Object[]) context.Instance)[0]
                              : ((LDCoil) (context.Instance));
            var vars = coil.ParentLadder.VariableManager.GetVariables(Constants.vcWritable, "BOOL");
            foreach (string usedvar in coil.ParentLadder.UsedOutputVariables)
                if (vars.Contains(usedvar))
                    vars.Remove(usedvar);
            return new StandardValuesCollection(vars.ToArray());
        }
    }

    [Serializable]
    public class LDCoil : LadderElement
    {
        internal CoilType FCoilType;

        internal LDCoil(Ladder ladder) : base(ladder)
        {
            Name = "Coil";
            CoilType = CoilType.Normal;
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Coil;
        }

        [Browsable(false)]
        public string BindVariable { get; set; }

        [Browsable(true)]
        [DisplayName("BindVariable")]
        [TypeConverter(typeof (BindVariableCoilConverter))]
        public string BindVariableForPropertyGrid
        {
            get { return BindVariable; }
            set {
                BindVariable = value; 
                if (LadderEditor!=null)
                    LadderEditor.RefreshLadder(this,true);
            }
        }

        /// <summary>
        /// Type of the coil 
        /// None, Normal   , Negated     , Positive      , Negative, Set, 
        /// Reset,Retentive, SetRetentive, ResetRetentive
        /// </summary>
        public CoilType CoilType
        {
            get { return FCoilType; }
            set { SetCoilType(value); }
        }

        internal void SetCoilType(CoilType Value)
        {
            FCoilType = Value;
            RefreshGrid();
            RefreshLadderEditor();
        }

        internal string CoilTypeToString()
        {
            switch (CoilType)
            {
                case CoilType.Normal:
                    return " ";
                case CoilType.Negated:
                    return "/";
                case CoilType.Positive:
                    return "P";
                case CoilType.Negative:
                    return "N";
                case CoilType.Set:
                    return "S";
                case CoilType.Reset:
                    return "R";
                default:
                    return "";
            }
        }

        internal static CoilType StringToCoilType(string S)
        {
            switch (S)
            {
                case " ":
                    return CoilType.Normal;
                case "/":
                    return CoilType.Negated;
                case "P":
                    return CoilType.Positive;
                case "N":
                    return CoilType.Negative;
                case "S":
                    return CoilType.Set;
                case "R":
                    return CoilType.Reset;
                default:
                    return CoilType.Normal;
            }
        }

        public override void ComputeSize()
        {
            width =
                (int)
                (Math.Max(Editor.BeforeZoomTextWidth(BindVariable),
                          ((float) (LadderEditor.CoilCircleDiameter) + 2*Editor.SmallSpace)));
            height =
                (int)
                (Editor.BeforeZoomTextHeight(BindVariable) + LadderEditor.CoilCircleDiameter);
        }

        public override Rectangle InnerRect
        {
            get
            {
                return new Rectangle(Left + (Width - LadderEditor.CoilCircleDiameter)/2 + 8,
                                     Top,
                                     LadderEditor.CoilCircleDiameter - 12,
                                     (2*(LadderEditor.CoilCircleDiameter/2)));
            }
        }

        protected override void setTop(int value)
        {
            top = value - ParentLadder.CoilCircleDiameter/2;
        }

        public override int VerticalMidPoint
        {
            get { return top + ParentLadder.CoilCircleDiameter/2; }
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);

            SolidBrush Bgrbrush;
            switch (drawMode)
            {
                case TDrawMode.Highlight:
                case TDrawMode.Outline:
                case TDrawMode.HighLightError:
                case TDrawMode.Error:
                    {
                        Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
                        break;
                    }
                default:
                    {
                        Bgrbrush = new SolidBrush(LadderEditor.LadderBackGroundColor);
                        break;
                    }
            }
            //Draw Background Rect
            if (drawMode == TDrawMode.Error ||
                drawMode == TDrawMode.HighLightError ||
                drawMode == TDrawMode.Highlight)
                LadderEditor.DrawFill(Bgrbrush, InnerRect);

            //Draw Left Line Background rect
            var clientRectangle = new Rectangle(Left, VerticalMidPoint - ParentLadder.SmallSpace/2,
                                                (InnerRect.Left - Left),
                                                ParentLadder.SmallSpace);

            Editor.SetDrawMode(Father.DrawMode);
            if (drawMode == TDrawMode.HighLightError && Father.Selected)
                Bgrbrush = (SolidBrush) (Editor.currentBrush.Clone());
            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(Bgrbrush, clientRectangle);

            //Draw Right Line Background rect
            clientRectangle = new Rectangle(InnerRect.Right,
                                            VerticalMidPoint - ParentLadder.SmallSpace/2,
                                            (Right - InnerRect.Right + 2),
                                            Editor.SmallSpace);


            if ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                (drawMode == TDrawMode.Error && Father.Error))
                LadderEditor.DrawFill(Bgrbrush, clientRectangle);
            Editor.SetDrawMode(Father.DrawMode);

            //Drawing  ---  ---
            DrawPowerLine();

            //Drawing     ( )
            DrawCoilArcs();

            Draw_Debugging(InnerRect.Location);
            // //draw kind
            string ctText = CoilTypeToString();
            Editor.DrawText(
                (int) (InnerRect.Left + (InnerRect.Width - Editor.BeforeZoomTextWidth(ctText))/2) + 2,
                (int) (VerticalMidPoint - Editor.BeforeZoomTextHeight(ctText)/2),
                ctText);

            Editor.DrawText(
                (int) (Left + (Width - Editor.BeforeZoomTextWidth(BindVariable))/2) + 2,
                (Top - (int) (Editor.BeforeZoomTextHeight(BindVariable)) - Editor.SmallSpace/4),
                BindVariable);
        }

        private void DrawCoilArcs()
        {
            LadderEditor.DrawArc(InnerRect.Left - 20, InnerRect.Top - 10, InnerRect.Right, InnerRect.Bottom + 10, -45, 90);
            LadderEditor.DrawArc(InnerRect.Left - 19, InnerRect.Top - 10, InnerRect.Right + 1, InnerRect.Bottom + 10, -45, 90);
            LadderEditor.DrawArc(InnerRect.Left, InnerRect.Top - 10, InnerRect.Right + 20, InnerRect.Bottom + 10, 135, 90);
            LadderEditor.DrawArc(InnerRect.Left + 1, InnerRect.Top - 10, InnerRect.Right + 19, InnerRect.Bottom + 10, 135, 90);
        }

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node = doc.CreateElement("Coil");
            XmlHandler.AddAttribute(doc, Node, "Variable", BindVariable);

            XmlHandler.AddAttribute(doc, Node, "CoilType",
                                    CoilTypeToString());
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        }

        private void DrawPowerLine()
        {
            //Draw Left Line
            Editor.DrawLine(Left, VerticalMidPoint, InnerRect.Left, VerticalMidPoint);

            //Draw Right Line
            Editor.DrawLine(InnerRect.Right, VerticalMidPoint, Right, VerticalMidPoint);
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDCoil(ParentLadder);
            CopyParams(ref result);
            return result;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            var coilCopy = (LDCoil) ACopy;
            coilCopy.CoilType = CoilType;
            //coilCopy.BindVariable = BindVariable;
        }

        protected override string getHint()
        {
            string result = base.getHint() + " [" + BindVariable + ']';

            if ((Comment != ""))
            {
                result = result + "\r\n" + Comment;
            }
            return result;
        }

        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            VariableBase V;
            PouBase FB = null;
            if (string.IsNullOrEmpty(BindVariable))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("No variable is binded to coil.", this);
                result = false;
            }
            else if ((BindVariable.IndexOf('.') != -1))
            {
                string S = BindVariable.Substring(0, BindVariable.IndexOf('.'));
                V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(S);
                if ((V == null))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Function block instance not found[" + S + "].", this);
                }
                if (V != null)
                {
                    FB = ParentLadder.LadderCompiler.FunctionBlockDepository[V.TypeName];
                    if (FB == null)
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Function block not found[" + V.TypeName + "].", this);
                        result = false;
                    }
                }
                S = BindVariable.Substring(BindVariable.IndexOf('.') + 1,
                                           BindVariable.Length - BindVariable.IndexOf('.') - 1);
                if (FB != null)
                {
                    int Idx = FB.InputIndexByName(S);
                    if ((Idx == -1))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Function block input not found[" + S + "].", this);
                        result = false;
                    }
                    if ((FB.getInputPinType(Idx) != "BOOL"))
                    {
                        ParentLadder.LadderCompiler.ErrorAndRaise("Type mismatch[" + FB.getInputPinType(Idx) + "].",
                                                                  this);
                        result = false;
                    }
                }
            }
            else
            {
                V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(BindVariable);
                if ((V == null))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Invalid name binded to coil.", this);
                    result = false;
                }
            }
            return result;
        }

        public override string ElemTypeName
        {
            get { return "COIL"; }
        }

        public override void RenameVariableInstances(string oldVarName, string newVarName,
                                                     CompositeUndoRedoAction compAction)
        {
            base.RenameVariableInstances(oldVarName, newVarName, compAction);
            if (oldVarName == BindVariable)
                BindVariable = newVarName;
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            if (arg == SearchArg.Variable || arg == SearchArg.All)
            {
                if (ProjectSearcher.isMatch(BindVariable, txt))
                    result.Add(new SearchedLDElementItem(this, relatedNode));
            }
            return result;
        }
    }
}