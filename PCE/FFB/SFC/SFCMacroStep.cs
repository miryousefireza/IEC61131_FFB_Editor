using System;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class SFCMacroStep : SFCElement
    {
        #region Constructors

        public SFCMacroStep(SFC pSfc)
            : base(pSfc)
        {
            Name = pSfc.BodySFC.getNewElemName("MacroStep"); //"< MacroStep >";
            MacroStepType = TMacroStepType.None;
            ElementType = SFCElementType.MacroStep;
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public override string Variable
        {
            get { return base.Variable; }
            set { base.Variable = value; }
        }

        [Browsable(false)]
        public override string Name
        {
            get { return Variable; }
            set { Variable = value; }
        }

        [Browsable(true)]
        public string StepName
        {
            get { return Variable; }
            set { SetName(value); }
        }

        public override string ElemTypeName
        {
            get { return "MacroStep"; }
        }

        protected override void SetName(string value)
        {
            if (ParentSFC != null)
            {
                if (ParentSFC.ElementNameExists(value, this))
                    return;
            }
            if (name != value)
            {
                variable = value;
//                PushAction(new PropertyChangedAction(this, "Name", name, value));
                name = value;
                RefreshGrid();
                if (Editor != null)
                    Editor.Refresh();
            }
        }

        #endregion

        protected TMacroStepType FMacroStepType = TMacroStepType.FBD;

        public TMacroStepType MacroStepType
        {
            get { return FMacroStepType; }
            set { setMacroStepType(value); }
        }

        public override string ToString()
        {
            return Name;
        }

        public override XmlElement SaveElement(XmlDocument doc)
        {
            XmlElement newNode;
            //starting an element
            newNode = doc.CreateElement("MacroStep");

            //adding Attribute
            XmlHandler.AddAttribute(doc, newNode, "Variable", Variable);
            XmlHandler.AddAttribute(doc, newNode, "Name", Name);

            XmlHandler.AddAttribute(doc, newNode, "Type",
                                    BaseTypes.MacroStepTypeToString(
                                        MacroStepType));
            if (Comment != "")
            {
                XmlHandler.AddAttribute(doc, newNode, "Comment", Comment);
            }
            return newNode;

            //endding the element
            //xml.WriteEndElement();
        }

        private void setMacroStepType(TMacroStepType value)
        {
//            PushAction(new PropertyChangedAction(this, "MacroStepType", FMacroStepType, value));
            FMacroStepType = value;
            RefreshGrid();
        }

        public override void ComputeSize()
        {
            width =
                Math.Max((int) (Editor.BeforeZoomTextWidth(Variable)),
                         SFCEditor.MacroStepRectangleWidth + 2*Editor.SmallSpace);
            height =
                Math.Max((int) (2*Editor.SmallSpace + Editor.BeforeZoomTextHeight(Variable)),
                         SFCEditor.MacroStepRectangleHeight);
            FPowerLineStartPos = width/2;
        }

        public override void Draw()
        {
            var drawMode = DrawMode;
            Editor.SetDrawMode(drawMode);
            int xBase = Left + PowerLineStartPos;
            SFCEditor.DrawRoundRctangle(true, Left + 8, Top + Editor.SmallSpace/2 + 8, Left + Width + 8,
                                     Top + Height - Editor.SmallSpace/2 + 8);
            SFCEditor.DrawRoundRctangle(false, Left + 4, Top + Editor.SmallSpace / 2 + 4, Left + Width + 4,
                                     Top + Height - Editor.SmallSpace/2 + 4);
            SFCEditor.DrawRoundRctangle(false, Left, Top + Editor.SmallSpace / 2, Left + Width,
                                     Top + Height - Editor.SmallSpace/2);
            Editor.DrawLine(xBase, Top, xBase, Top + Editor.SmallSpace/2);
            Editor.DrawLine(xBase, Top + Height - Editor.SmallSpace/2, xBase, Top + Height);
            // draw step name
            //if (drawMode != TDrawMode.Outline)
            {
                Editor.DrawText((int) (Left + (Width - Editor.BeforeZoomTextWidth(Variable))/2),
                                (int) (Top + (Height - Editor.BeforeZoomTextHeight(Variable))/2), Variable);
            }
        }

        protected override void CopyParams(ref SFCElement ACopy)
        {
            base.CopyParams(ref ACopy);
            ((SFCMacroStep) ACopy).MacroStepType = MacroStepType;
        }

        protected override SFCElement DoCreateCopy()
        {
            return new SFCMacroStep(ParentSFC);
        }

        protected override string getHint()
        {
            return "MacroStep[" + Variable + ']' + SFCEditor.ArrangeLines(Comment);
        }

        public override bool Check()
        {
            Error = false;
            bool result = true;
            try
            {
                if (!ParentSFC.VariableManager.Compiler.Test(Variable, TKind._identifier))
                {
                    Error = true;
                    AddError("Step name not valid!");
                    result = false;
                }
                if (!base.Check())
                    result = false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public override bool CheckSequence(ref TTransitionStatus TransitionStatus)
        {
            TransitionStatus = TTransitionStatus.None;
            return true;
        }
    }
}