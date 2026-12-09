using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDLocalVariable.
    /// </summary>
    [Serializable]
    public class FBDInternalVariable : FBDVariable
    {
        private EdgeStatus edgeIn;

        private bool negatedIn;

        private string storageIn = "";
        private string storageOut = "";

        public FBDInternalVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
            inputPin = new FbdInputPin(fbd, this, pVarName);
            if (Variable == null && fbd != null)
            {
                string baseName = (fbd.BodyFBD != null) ? fbd.BodyFBD.PouBase.Name : "";
                DialogManager.ShowInfo("Variable " + baseName + "." + Name + " Not found!");
            }
            else 
            {
                string typeName = Variable == null ? "" : Variable.TypeName;
                outputPin = new FbdOutputPin(fbd, this, pVarName,typeName);
            }
        }

        [Browsable(false)]
        public bool NegatedIn
        {
            get { return negatedIn; }
            set { negatedIn = value; }
        }

        [Browsable(false)]
        public EdgeStatus EdgeIn
        {
            get { return edgeIn; }
            set { edgeIn = value; }
        }

        [Browsable(false)]
        public string StorageIn
        {
            get { return storageIn; }
            set { storageIn = value; }
        }

        [Browsable(false)]
        public bool NegatedOut { get; set; }

        [Browsable(false)]
        public EdgeStatus EdgeOut { get; set; }

        [Browsable(false)]
        public string StorageOut
        {
            get { return storageOut; }
            set { storageOut = value; }
        }

        public override bool HasOutputLink()
        {
            foreach (FbdLink link in OutputPin.OutputLinks)
                if (link != null) return true;
            return false;
        }

        public override bool HasInputLink()
        {
            return inputPin.InputLink != null;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            STCodeStartColumn = currentColNo;
            STCodeStartLine = currentLineNo;
            if (!HasInputLink())
                return "";
            string code = GetSTName(currentLineNo, currentColNo) + " := " +
                          inputPin.InputLink.ConnectedLHSPin.GetSTCode(currentLineNo, currentColNo) + ";\r\n";
            string eniCode = "";
            /*
            if (InputPin.InputLink.ConnectedLHSPin.Container is FbdFunctionFunctionBlockBase)
            {
                var func = InputPin.InputLink.ConnectedLHSPin.Container as FbdFunctionFunctionBlockBase;
                if (func.ENI.HasInputLink())//ENI Pin Connected
                {
                    var connectedLhsPin = func.ENI.getConnectedLHSPins()[0];
                    var connecteLhsBlock = connectedLhsPin.ContainerBlock;
                    var ENI_STCode = connecteLhsBlock.ENI.GetSTName(currentLineNo, currentColNo);
                    var lhsBlockNAme = connectedLhsPin.Container.GetSTName(currentLineNo, currentColNo);
                    eniCode = "if " + ENI_STCode + " then ";
                }
            }
            */
            #region Delete  miryousefi 1398 / 2 / 29
            /*
            if (InputPin.InputLink.ConnectedLHSPin.Container is FbdFunctionFunctionBlockBase)
            {
                var func = InputPin.InputLink.ConnectedLHSPin.Container as FbdFunctionFunctionBlockBase;
                if (func.ENI.HasInputLink())//ENI Pin Connected
                {
                    eniCode = "if " + func.ENI.getConnectedLHSPins()[0].Container.GetSTName(currentLineNo, currentColNo) + " then ";

                }
            }                    
            */
            #endregion
            #region Add miryousefi 1398/2/20 then Delete 1398/02/24
            /*
            if (InputPin.InputLink.ConnectedLHSPin.Container is FbdFunctionFunctionBlockBase)
            {
                var func = InputPin.InputLink.ConnectedLHSPin.Container as FbdFunctionFunctionBlockBase;
                var func2 = InputPin.InputLink.ConnectedLHSPin.Container;
                if (func.ENI.HasInputLink())//ENI Pin Connected
                {
                    if (func2 is FBDFunction)
                    {
                        var func3 = func2 as FBDFunction;
                        {
                            var func4 = func3.ENI.getConnectedLHSPins()[0].Container;
                            if (func4 is FBDFunction)
                            {
                                var func5 = func4 as FBDFunction;
                                eniCode = "if " + func5.GetSTName(currentLineNo, currentColNo) + "ENO " + " then ";
                            }
                            else if (func4 is FbdFunctionBlock)
                            {
                                var func5 = func4 as FbdFunctionBlock;
                                eniCode = "if " + func5.GetSTName(currentLineNo, currentColNo) + ".ENO " + " then ";
                            }
                        }
                    }
                    else if (func2 is FbdFunctionBlock)
                    {
                        var func3 = func2 as FbdFunctionBlock;
                        var func4 = func3.ENI.getConnectedLHSPins()[0].Container;
                        if (func4 is FBDFunction)
                        {
                            var func5 = func4 as FBDFunction;
                            eniCode = "if " + func5.GetSTName(currentLineNo, currentColNo) + "ENO " + " then ";
                        }
                        else if (func4 is FbdFunctionBlock)
                        {
                            var func5 = func4 as FbdFunctionBlock;
                            eniCode = "if " + func5.GetSTName(currentLineNo, currentColNo) + ".ENO " + " then ";
                        }
                    }
                    else
                        eniCode = "if " + func.ENI.getConnectedLHSPins()[0].Container.GetSTName(currentLineNo, currentColNo) + " then ";
                }
            }
           */
            #endregion


            //StringList sl = new StringList();
            //sl.Text = code;
            //STCodeEndLine = currentLineNo + sl.Count;
            //STCodeEndColumn = currentLineNo + sl[sl.Count - 1].Length;
            if (!string.IsNullOrEmpty(eniCode))
            {
                code = eniCode + "\r\n" + code + " end_if;\r\n";
            }
            return code;
        }

        public void CopyTo(ref FBDElementBase dest)
        {
            //base.CopyTo(dest,this.GoFbdElement);
            var destVar = dest as FBDLocalVariable;
            if (destVar != null)
            {
                destVar.NegatedIn = negatedIn;
                destVar.EdgeIn = edgeIn;
                destVar.storageIn = storageIn;
                destVar.NegatedOut = NegatedOut;
                destVar.EdgeOut = EdgeOut;
                destVar.storageOut = storageOut;
                destVar.inputPin.InputLink = InputPin.InputLink.Clone();

                foreach (FbdLink link in OutputPin.OutputLinks)
                {
                    destVar.OutputPin.OutputLinks.Add(link.Clone());
                }
            }
        }

        public override void UpdateConnection()
        {
            if (InputPin != null)
                InputPin.Name = Name;
            if (OutputPin != null)
                OutputPin.Name = Name;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            return OutputPin != null && OutputPin.IsDependentTo(elemCollec);
        }

        protected override void SaveVariableSpecificParameters(XmlDocument doc, XmlElement nodeElement)
        {
            XmlHandler.AddAttribute(doc, nodeElement, "negatedIn", NegatedIn.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "edgeIn", EdgeIn.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "storageIn", StorageIn);
            XmlHandler.AddAttribute(doc, nodeElement, "negatedOut", NegatedOut.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "edgeOut", EdgeOut.ToString());
            XmlHandler.AddAttribute(doc, nodeElement, "storageOut", StorageOut);
            XmlHandler.AddAttribute(doc, nodeElement, "expression", Name);
        }

        protected override void SaveVariableSpecificPins(XmlDocument doc, XmlElement nodeElement)
        {
            InputPin.Save(doc, nodeElement);
            OutputPin.Save(doc, nodeElement);
        }

        protected override XmlElement CreateNodeElement(XmlDocument doc)
        {
            return doc.CreateElement("inoutVariable");
        }

        protected override void LoadVariableSpecificParameters(Fbd fbd, XmlNode node)
        {

            if (node.Attributes.GetNamedItem("negatedIn") != null &&
                node.Attributes.GetNamedItem("negatedIn").Value != null)
            {
                NegatedIn =
                    bool.Parse(node.Attributes.GetNamedItem("negatedIn").Value);
            }
            if (node.Attributes.GetNamedItem("edgeIn") != null &&
                node.Attributes.GetNamedItem("edgeIn").Value != null)
            {
                EdgeIn =
                    (EdgeStatus)
                    Enum.Parse(typeof(EdgeStatus), node.Attributes.GetNamedItem("edgeIn").Value);
            }
            if (node.Attributes.GetNamedItem("storageIn") != null &&
                node.Attributes.GetNamedItem("storageIn").Value != null)
            {
                StorageIn = node.Attributes.GetNamedItem("storageIn").Value;
            }
            if (node.Attributes.GetNamedItem("negatedOut") != null &&
                node.Attributes.GetNamedItem("negatedOut").Value != null)
            {
                NegatedOut =
                    bool.Parse(node.Attributes.GetNamedItem("negatedOut").Value);
            }
            if (node.Attributes.GetNamedItem("edgeOut") != null &&
                node.Attributes.GetNamedItem("edgeOut").Value != null)
            {
                EdgeOut =
                    (EdgeStatus)
                    Enum.Parse(typeof(EdgeStatus), node.Attributes.GetNamedItem("edgeOut").Value);
            }
            if (node.Attributes.GetNamedItem("storageOut") != null &&
                node.Attributes.GetNamedItem("storageOut").Value != null)
            {
                StorageOut =
                    node.Attributes.GetNamedItem("storageOut").Value;
            }

            if (node.Attributes.GetNamedItem("documentation") != null &&
                node.Attributes.GetNamedItem("documentation").Value != null)
            {
                Documentation = node.Attributes.GetNamedItem("documentation").Value;
            }
            Location = new PointF();
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.Name.ToUpper() == "POSITION")
                {
                    Location = Fbd.LoadPoint(child); //(PointF)LoadElement(child);
                }
                else if (child.Name.ToUpper() == "INPUTVARIABLES")
                {
                    InputPin = FbdInputPin.Load(fbd, child);
                    InputPin.Container = this;
                }
                else if (child.Name.ToUpper() == "OUTPUTVARIABLES")
                {
                    OutputPin = FbdOutputPin.Load(fbd, child);
                    OutputPin.Container = this;
                }
            }
        }
        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            if (InputPin != null)
                InputPin.AttachTo(fbd, attachType);
            if (OutputPin != null)
                OutputPin.AttachTo(fbd, attachType);
        }
       
    }
}