using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.UndoRedo;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.FFB.Ladder
{
    public class BindVariableContactConverter : StringConverter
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
            LDContact contact = (context.Instance is Object[]) ? (LDContact)((Object[])context.Instance)[0] : ((LDContact)(context.Instance));
            return new StandardValuesCollection(
                contact.ParentLadder.VariableManager.GetVariables(
                    Constants.vcReadable, "BOOL"));
        }
    }

    /// <summary>
    /// LDContact visual element
    /// </summary>
    [Serializable]
    public class LDContact : LadderElement
    {
        internal ContactType contactType;

        public LDContact(Ladder ladder) : base(ladder)
        {
            Name = "Contact";
            ContactType = ContactType.Normal;
            if (ladder != null)
                LocalId = ladder.getNewID();
            ElementType = LadderElementType.Contact;
        }

        [Browsable(false)]
        public string BindVariable { get; set; }

        [Browsable(true)]
        [DisplayName("BindVariable")]
        [TypeConverter(typeof(BindVariableContactConverter))]
        public string BindVariableForPropertyGrid
        {
            get { return BindVariable; }
            set
            {
                BindVariable = value;
                if (LadderEditor != null)
                    LadderEditor.RefreshLadder(this, true);
            }
        }


        /// <summary>
        /// Type of the contact
        /// [None, Normal, Negated, Positive, Negative]
        /// </summary>
        public ContactType ContactType
        {
            get { return contactType; }
            set { SetContactType(value); }
        }

        public override string ElemTypeName
        {
            get { return "Contact"; }
        }

        internal void SetContactType(ContactType Value)
        {
            contactType = Value;
            RefreshGrid();
            RefreshLadderEditor();
        }

        internal string ContactTypeToString()
        {
            string result;
            switch (ContactType)
            {
                case ContactType.Normal:
                    result = " ";
                    break;
                case ContactType.Negated:
                    result = "/";
                    break;
                case ContactType.Positive:
                    result = "P";
                    break;
                case ContactType.Negative:
                    result = "N";
                    break;
                default:
                    result = "";
                    break;
            }
            return result;
        }

        internal static ContactType StringToContactType(string S)
        {
            ContactType result;
            if ((S == " "))
            {
                result = ContactType.Normal;
            }
            else
            {
                if ((S == "/"))
                {
                    result = ContactType.Negated;
                }
                else
                {
                    if ((S == "P"))
                    {
                        result = ContactType.Positive;
                    }
                    else
                    {
                        if ((S == "N"))
                        {
                            result = ContactType.Negative;
                        }
                        else
                        {
                            result = ContactType.None;
                        }
                    }
                }
            }
            return result;
        }

        protected override void setTop(int value)
        {
            top = value - ParentLadder.ContactRectangleClientHeight/2;
        }

        public override int VerticalMidPoint
        {
            get { return top + ParentLadder.ContactRectangleClientHeight/2; }
        }

        public override void ComputeSize()
        {
            width = (int) (Math.Max(Editor.BeforeZoomTextWidth(BindVariable), ParentLadder.ContactRectangleWidth)
                           + 2*ParentLadder.SmallSpace);
            height =
                (int)
                (Editor.BeforeZoomTextHeight(BindVariable) + ParentLadder.ContactRectangleClientHeight);
        }

        public override Rectangle InnerRect
        {
            get
            {
                int space = ParentLadder.SmallSpace/4;
                return new Rectangle(Left + (Width - ParentLadder.ContactRectangleWidth)/2 - space,
                                     Top - space,
                                     ParentLadder.ContactRectangleWidth + 2*space + 2,
                                     ParentLadder.ContactRectangleClientHeight + 2*space);
            }
        }

        public override void Draw()
        {
            int space = ParentLadder.SmallSpace/4;
            if (Editor == null)
                return;

            float textWidth;
            if ((textWidth = Editor.BeforeZoomTextWidth(BindVariable)) > Width)
            {
                Left += (int)(textWidth - Width)/2;
            }

            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            var contactY = VerticalMidPoint;

            Brush BgrBrush = ((drawMode == TDrawMode.Outline) || isHighlighted())
                                 ?
                                     (SolidBrush) Editor.currentBrush.Clone()
                                 :
                                     new SolidBrush(LadderEditor.LadderBackGroundColor);

            if (isHighlighted())
                LadderEditor.DrawFill(BgrBrush, InnerRect);

            if (Father != null)
                Editor.SetDrawMode(Father.DrawMode);


            //draw kind
            string ctText = ContactTypeToString();

            Editor.DrawText((int)(InnerRect.Left + (InnerRect.Width - Editor.BeforeZoomTextWidth(ctText)) / 2),
                            (int)((VerticalMidPoint - Editor.BeforeZoomTextHeight(ctText) / 2)),
                            ctText);

            Editor.DrawText((int)(Left + (Width - Editor.BeforeZoomTextWidth(BindVariable)) / 2),
                            (int)((Top - Editor.BeforeZoomTextHeight(BindVariable)) - space),
                            BindVariable);
            // left -
            // Background Rect
            var clientRectangle = new Rectangle(Left, contactY - ParentLadder.SmallSpace/2,
                                                InnerRect.X - Left,
                                                ParentLadder.SmallSpace);
            PointF p = InnerRect.Location;
            Draw_Debugging(p);

            if (Father != null && (drawMode == TDrawMode.Highlight && Father.Selected ||
                                   (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                                   (drawMode == TDrawMode.Error && Father.Error)))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);

            //Draw left horizontal line
            Editor.DrawLine(Left, contactY, InnerRect.X + space, contactY);

            // right -
            // Background Rect
            clientRectangle = new Rectangle(InnerRect.Right, contactY - ParentLadder.SmallSpace/2,
                                            Right - InnerRect.Right,
                                            ParentLadder.SmallSpace);

            if (Father != null && ((drawMode == TDrawMode.Highlight && Father.Selected) ||
                                   (drawMode == TDrawMode.HighLightError && Father.Selected) ||
                                   (drawMode == TDrawMode.Error && Father.Error)))
                LadderEditor.DrawFill(BgrBrush, clientRectangle);

            Editor.SetDrawMode(DrawMode);
            if (Father != null)
                Editor.SetDrawMode(Father.DrawMode);

            //Draw right horizontal line
            Editor.DrawLine(InnerRect.Right - space - 1, contactY, Right, contactY);  

            // left |
            int leftLineX = InnerRect.X + space;
            Editor.DrawLine(leftLineX, Top, leftLineX, Top + ParentLadder.ContactRectangleClientHeight);
            Editor.DrawLine(leftLineX - 1, Top, leftLineX - 1, Top + ParentLadder.ContactRectangleClientHeight);

            // right |
            int rightLineX = leftLineX + ParentLadder.ContactRectangleWidth;
            Editor.DrawLine(rightLineX, Top, rightLineX, Top + ParentLadder.ContactRectangleClientHeight);
            Editor.DrawLine(rightLineX + 1, Top, rightLineX + 1, Top + ParentLadder.ContactRectangleClientHeight);
        }

        [Browsable(false)]
        public override int ViewableLeft
        {
            get { return Left + (Width - ParentLadder.ContactRectangleWidth - Editor.SmallSpace/2)/2; }
        }

        [Browsable(false)]
        public override int ViewableWidth
        {
            get { return ParentLadder.ContactRectangleWidth + Editor.SmallSpace/2 + 2; }
        }

        protected override LadderElement DoCreateCopy()
        {
            LadderElement result;
            result = new LDContact(ParentLadder);
            return result;
        }

        internal override void CopyParams(ref LadderElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((LDContact) ACopy).ContactType = ContactType;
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

        public override XmlElement SaveElement(XmlDocument doc, XmlElement parent)
        {
            XmlElement Node;
            Node = doc.CreateElement("Contact");
            XmlHandler.AddAttribute(doc, Node, "Variable", BindVariable);

            XmlHandler.AddAttribute(doc, Node, "ContactType",
                                    ContactTypeToString());
            XmlHandler.AddAttribute(doc, Node, "Comment", Comment);
            parent.AppendChild(Node);
            return Node;
        }
        public override bool Check()
        {
            Error = false;
            bool result = base.Check();
            VariableBase V;
            PouBase FB;
            if (string.IsNullOrEmpty(BindVariable))
            {
                ParentLadder.LadderCompiler.ErrorAndRaise("No variable is binded to contact.", this);
                result = false;
            }
            else if ((BindVariable.IndexOf('.') != -1))
            {
                string S = BindVariable.Substring(0, BindVariable.IndexOf('.'));
                V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(S);
                if ((V == null))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Function block instance not found[" + S + "].", this);
                    result = false;
                }
                FB = ParentLadder.LadderCompiler.FunctionBlockDepository[V.TypeName];
                if (FB == null)
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Function block not found[" + V.TypeName + "].", this);
                    result = false;
                }
                S = BindVariable.Substring(BindVariable.IndexOf('.') + 1, BindVariable.Length - BindVariable.IndexOf('.') - 1);
                int Idx = FB.OutputPins.IndexOf(S);
                if ((Idx == -1))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Function block output not found[" + S + "].", this);
                    result = false;
                }
                if ((FB.getOutputPinType(Idx) != "BOOL"))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Type mismatch[" + FB.getOutputPinType(Idx) + "].", this);
                    result = false;
                }
            }
            else
            {
                V = ParentLadder.LadderCompiler.VariableManager.getVariableByName(BindVariable);
                if ((V == null))
                {
                    ParentLadder.LadderCompiler.ErrorAndRaise("Invalid name binded to contact.", this);
                    result = false;
                }
            }
            return result;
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