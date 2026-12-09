using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDJump.
    /// </summary>
    [Serializable]
    public class FBDJump : FBDNonBlockElelemnt
    {        
        private string label;

        public FBDJump(Fbd fbd, GoJump pJump) : base(fbd, pJump)
        {
            inputPin = new FbdInputPin(ParentFbd, this, "");
            outputPin = null;
        }

        [Browsable(false)]
        public GoJump GoJump
        {
            get { return (GoJump) GoFbdElement; }
        }

        public override bool Check()
        {
            bool res = base.Check();
            if (!ParentFbd.LabelExists(label))
            {
                AddError( new FBDErrorElement("Destination Label is not valid",this));
                return false;
            }
            return res;
        }

        [Browsable(false)]
        public string Label
        {
            get { return label; }
            set { setLabel(value); }
        }
        
        [Browsable(true)]
        [TypeConverter(typeof (FBDJumpLabelTypeConverter))]
        [DisplayName("Label")]
        public string LabelfForPropertyGrid
        {
            get { return Label; }
            set
            {
                Label = value;
                UpdateErrorStatus();
            }
        }

        [Browsable(false)]
        public override string Name
        {
            get { return Label; }
            set { Label = value; }
        }

        private void setLabel(string value)
        {
//            GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
//			GoFbdElement.GoFbdEditor.PushAction(new PropertyChangedAction(this, "Label", Label, value));

            label = value;
            if (GoJump != null)
                GoJump.Text = value;
//            GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
        }

        public override void CopyTo(GoFbdElement pGoElement)
        {
            base.CopyTo(pGoElement);
            ((FBDJump)pGoElement.FbdElement).Label = label;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            return label;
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
            return false;
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            return false;
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
            return false;
        }

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode = doc.CreateElement("jump");
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "label", Label);
                XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "documentation", Documentation);
                Fbd.SavePoint(doc, newNode, Location);
                InputPin.Save(doc, newNode);
                SaveAppearance(doc,newNode);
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

        public static FBDJump Load(Fbd fbd, XmlNode Node)
        {
            if (Node.Attributes.GetNamedItem("label") == null ||
                Node.Attributes.GetNamedItem("label").Value == null)
                return null;
            var jump = new FBDJump(fbd, null)
                           {
                               LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value),
                               Label = Node.Attributes.GetNamedItem("label").Value
                           };
            XmlNode val;
            if ((val = Node.Attributes.GetNamedItem("width")) != null && val.Value != null)
            {
                jump.Width = float.Parse(val.Value);
            }
            if ((val = Node.Attributes.GetNamedItem("height")) != null && val.Value != null)
            {
                jump.Height = float.Parse(val.Value);
            }
          /*
           if ((val = Node.Attributes.GetNamedItem("executionOrderId")) != null && val.Value != null)
            {
                jump.ExecutionOrderId = int.Parse(val.Value);
            }
           */ 
            if ((val = Node.Attributes.GetNamedItem("documentation")) != null && val.Value != null)
            {
                jump.Documentation = val.Value;
            }

            #region Load Appearance

            jump.LoadAppearance(fbd,Node);

            #endregion
            
            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.Name.ToUpper() == "POSITION")
                {
                    jump.Location = Fbd.LoadPoint(child);
                }
                else if (child.Name.ToUpper() == "INPUTVARIABLES")
                {
                    jump.InputPin = FbdInputPin.Load(fbd, child);
                    jump.InputPin.Container = jump;
                }
            }
            return jump;
            
        }
       
        #endregion
    }
}