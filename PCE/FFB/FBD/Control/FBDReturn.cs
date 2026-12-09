using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDReturn.
    /// </summary>
    [Serializable]
    public class FBDReturn : FBDNonBlockElelemnt
    {
        public FBDReturn(Fbd fbd, GoFbdElement pGoReturn) : base(fbd, pGoReturn)
        {
            inputPin = new FbdInputPin(ParentFbd, this, "");
            outputPin = null;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override bool HasInputLink()
        {
            return InputPin.InputLink != null;
        }

        public override bool HasOutputLink()
        {
            return false;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            if (InputPin.InputLink == null ||
                InputPin.InputLink.ConnectedLHSPin == null)
                return false;
            return !elemCollec.Contains(InputPin.InputLink.ConnectedLHSPin ) ;
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            return InputPin!=null && InputPin.InputLink!=null && InputPin.InputLink.ConnectedLHSPin !=null && elem == InputPin.InputLink.ConnectedLHSPin.Container;
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
            return false;
        }
        [Browsable(false)]
        public override string Name
        {
            get { return "FBDReturn"; }
            set {  }
        }

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode = doc.CreateElement("return");
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "documentation", Documentation);
                Fbd.SavePoint(doc, newNode, Location);
                SaveAppearance(doc,newNode);
                InputPin.Save(doc, newNode);
                if (newNode != null)
                    parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override string GetPinVariable(FBDPin pin)
        {
            return "";
        }

        public static FBDReturn Load(Fbd fbd, XmlNode Node)
        {
            FBDReturn fbdReturn;
            fbdReturn = new FBDReturn(fbd, null);
            fbdReturn.LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value);
            if (Node.Attributes.GetNamedItem("width") != null &&
                Node.Attributes.GetNamedItem("width").Value != null)
            {
                fbdReturn.Width = float.Parse(Node.Attributes.GetNamedItem("width").Value);
            }
            if (Node.Attributes.GetNamedItem("height") != null &&
                Node.Attributes.GetNamedItem("height").Value != null)
            {
                fbdReturn.Height = float.Parse(Node.Attributes.GetNamedItem("height").Value);
            }
           
            /*
             if (Node.Attributes.GetNamedItem("executionOrderId") != null &&
                Node.Attributes.GetNamedItem("executionOrderId").Value != null)
            {
                fbdReturn.ExecutionOrderId =
                    int.Parse(Node.Attributes.GetNamedItem("executionOrderId").Value);
            }
             */ 
            if (Node.Attributes.GetNamedItem("documentation") != null &&
                Node.Attributes.GetNamedItem("documentation").Value != null)
            {
                fbdReturn.Documentation = Node.Attributes.GetNamedItem("documentation").Value;
            }

            #region Load Appearance

           fbdReturn.LoadAppearance(fbd,Node);
            #endregion

            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.Name.ToUpper() == "POSITION")
                {
                    fbdReturn.Location = Fbd.LoadPoint(child); //(PointF)LoadElement(child);
                }
                else if (child.Name.ToUpper() == "INPUTVARIABLES")
                {
                    fbdReturn.InputPin = FbdInputPin.Load(fbd, child);
                    fbdReturn.InputPin.Container = fbdReturn;
                }
            }
            PointF pos = fbdReturn.Location;
            fbdReturn.Location = pos;
            return fbdReturn;
        }

        #endregion
    }
}