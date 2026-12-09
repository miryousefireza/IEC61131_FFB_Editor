using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.DataTypes;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public abstract class FBDNonBlockElelemnt : FbdElement
    {
        protected FbdOutputPin outputPin;
        protected FbdInputPin inputPin;

        public FBDNonBlockElelemnt(Fbd fbd, GoFbdElement goelement)
            : base(fbd, goelement)
        {
        }
        [Browsable(false)]
        public FbdOutputPin OutputPin
        {
            get { return outputPin; }
            set { outputPin = value; }
        }
        [Browsable(false)]
        public FbdInputPin InputPin
        {
            get { return inputPin; }
            set { inputPin = value; }
        }
        [Browsable(false)]
        public override List<FbdLink> FbdInputLinks
        {
            get
            {
                List<FbdLink> links = new List<FbdLink>();
                if (inputPin != null && inputPin.InputLink != null)
                    links.Add(inputPin.InputLink);
                return links;
            }
        }
        [Browsable(false)]
        public override List<FbdLink> FbdLinks
        {
            get
            {
                var links = new List<FbdLink>();
                if (inputPin != null && inputPin.InputLink != null)
                    links.Add(inputPin.InputLink);
                if (outputPin != null && outputPin.OutputLinks != null)
                    links.AddRange(outputPin.OutputLinks);
                return links;
            }
        }

        [Browsable(false)]
        public virtual Variable ActualVariable
        {
            get
            {
                return null;
            }
        }

        [Browsable(false)]
        public override string TypeName { get; set; }

        public override List<FbdOutputPin> getConnectedLHSPins()
        {
            if (InputPin == null)
                return new List<FbdOutputPin>();
            return InputPin.getConnectedLHSPins();
        }
        public override List<FbdInputPin> getRhsConnectedPins()
        {
            if (OutputPin == null)
                return new List<FbdInputPin>();
            return OutputPin.getRhsConnectedPins();
        }
            [Browsable(false)]
        public override int IncommingLinkCount
        {
            get
            {
                return InputPin != null && InputPin.InputLink != null ? 1 : 0;
            }
        }
        public override void ShowSelf()
        {
            if (!ContainerFbd.Elements.Contains(this))
                return;
            try
            {
                var relatedNode = ParentBody.PouBase.PouFarinehType.Node;
                Main.Migrate.MainManager.Instance.OpenNodeInEditor(relatedNode);

                GoFbdElement.GoFbdEditor.Selection.Clear();
                GoFbdElement.GoFbdEditor.Selection.Add(GoFbdElement);
                GoFbdElement.GoFbdEditor.Focus();
                GoFbdElement.GoFbdEditor.ScrollRectangleToVisible(
                new System.Drawing.RectangleF(GoFbdElement.Location, GoFbdElement.Size));
            }
            catch {return;}
        }
    }
}