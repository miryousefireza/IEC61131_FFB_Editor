using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control

{
    [Serializable]
    public class FBDOutputVariable : FBDVariable
    {
        public FBDOutputVariable(Fbd fbd, GoVariable pGoVariable, string pVarName)
            : base(fbd, pGoVariable, pVarName)
        {
            inputPin = null;
            inputPin = new FbdInputPin(ParentFbd, this, pVarName);
        }

        [Browsable(false)]
        public bool Negated { get; set; }

        [Browsable(false)]
        public EdgeStatus Edge { get; set; }

        public override bool HasInputLink()
        {
            return InputPin.InputLink != null;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            if (!HasInputLink())
                return "";
            if (CodeAdded)
                return "";
            STCodeStartLine = currentLineNo;
            STCodeStartColumn = currentColNo;
            STCodeEndLine = currentLineNo;
            STCodeEndColumn = currentColNo;
            CodeAdded = true;

            string castTo = Variable.Type.SourceDT.Name;
            string result = GetSTName(0, 0) + " := " /*+ typeCast*/;

            string eniCode = "";
            #region Delete  miryousefi 1398/2/20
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
            #region Add miryousefi 1398/2/20 then Delete 1398/02/29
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

            string rhs = InputPin.InputLink.ConnectedLHSPin.GetSTName(currentLineNo, currentColNo + result.Length);
            //result = result +
            //         InputPin.InputLink.ConnectedLHSPin.getSTCode(currentLineNo, currentColNo + result.Length);
            
            if (Variable.Type.SourceDT.getComposition()==TComposition.Basic)
                rhs = "( cast " + rhs + " as " + castTo + ");\r\n";
            else
                rhs =  rhs + ";\r\n";

            result = result + rhs;
            //StringList sl = new StringList();
            //sl.Text = result;
            //STCodeEndLine += sl.Count - 1;
            //STCodeEndColumn += sl[sl.Count - 1].Length;
            if (!string.IsNullOrEmpty(eniCode))
            {
                result = eniCode + "\r\n" + result + " end_if;\r\n";
            }
            return result;
        }

        public override bool HasOutputLink()
        {
            return OutputPin!=null &&
                OutputPin.OutputLinks.Count>0;
        }

        public override void UpdateConnection()
        {
            if (InputPin != null)
                InputPin.Name = Name;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            return InputPin != null && InputPin.IsDependentTo(elemCollec);
        }

        protected override XmlElement CreateNodeElement(XmlDocument doc)
        {
            return doc.CreateElement("outVariable");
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
            InputPin.Save(doc, nodeElement);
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
                    Enum.Parse(typeof (EdgeStatus), node.Attributes.GetNamedItem("edge").Value);
            }
            //if (Node.Attributes.GetNamedItem("storage") != null &&
            //    Node.Attributes.GetNamedItem("storage").Value != null)
            //{
            //    var.ActualStorage = Node.Attributes.GetNamedItem("storage").Value;
            //}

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
            }
        }

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            if (InputPin != null)
                InputPin.AttachTo(fbd, attachType);
        }

    }
}
