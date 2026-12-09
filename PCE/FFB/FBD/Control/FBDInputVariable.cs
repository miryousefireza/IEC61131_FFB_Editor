using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDInputVariable.
    /// </summary>
    [Serializable]
    public class FBDInputVariable : FBDVariable
    {
        public FBDInputVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
            inputPin = null;
            outputPin = new FbdOutputPin(fbd, this, pVarName, Variable!=null?Variable.TypeName:"");
        }
        [Browsable(false)]
        public bool Negated { get; set; }

        [Browsable(false)]
        public EdgeStatus Edge { get; set; }

        public override bool HasOutputLink()
        {
            foreach (FbdLink link in OutputPin.OutputLinks)
            {
                if (link != null) return true;
            }
            return false;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            return "";
        }

        public override bool HasInputLink()
        {
            return this.InputPin!=null &&
                InputPin.InputLink!=null;
        }

        protected override void LoadVariableSpecificParameters(Fbd fbd, XmlNode node)
        {
            if (node.Attributes.GetNamedItem("negated") != null &&
                node.Attributes.GetNamedItem("negated").Value != null)
            {
                Negated =
                    bool.Parse(node.Attributes.GetNamedItem("negated").Value);
            }
            if (node.Attributes.GetNamedItem("edge") != null &&
                node.Attributes.GetNamedItem("edge").Value != null)
            {
                Edge =
                    (EdgeStatus)
                    Enum.Parse(typeof(EdgeStatus), node.Attributes.GetNamedItem("edge").Value);
            }

            if (node.Attributes.GetNamedItem("documentation") != null &&
                node.Attributes.GetNamedItem("documentation").Value != null)
            {
                Documentation = node.Attributes.GetNamedItem("documentation").Value;
            }
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.Name.ToUpper() == "POSITION")
                {
                    Location = Fbd.LoadPoint(child); //(PointF)LoadElement(child);

                }
                else if (child.Name.ToUpper() == "OUTPUTVARIABLES")
                {
                    OutputPin = FbdOutputPin.Load(fbd, child);//.OutputLinks.Add((FbdLink)LoadElement(child));
                    OutputPin.Container = this;
                }
            }
        }

        public override void UpdateConnection()
        {
            if (OutputPin != null)
                OutputPin.Name = Name;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            return false;
        }
        protected override XmlElement CreateNodeElement(XmlDocument doc)
        {
            return doc.CreateElement("inVariable");
        }

        protected override void SaveVariableSpecificParameters(XmlDocument doc, XmlElement nodeElement)
        {
            XmlHandler.AddAttribute(doc, nodeElement, "negated", Negated.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "edge", Edge.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "storage", Storage);
            XmlHandler.AddAttribute(doc, nodeElement, "expression", Name);
        }

        protected override void SaveVariableSpecificPins(XmlDocument doc, XmlElement nodeElement)
        {
            OutputPin.Save(doc, nodeElement);
        }

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            if(outputPin != null)
                outputPin.AttachTo(fbd, attachType);
        }
 
    }

}
