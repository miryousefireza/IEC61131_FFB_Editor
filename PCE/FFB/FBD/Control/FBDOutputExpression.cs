using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FBDOutputExpression : FBDExpression
    {
        public FBDOutputExpression(Fbd fbd, GoExpression pGoExpression)
            : base(fbd, pGoExpression)
        {
            inputPin = new FbdInputPin(ParentFbd, this, "");
            outputPin = null;
        }

        internal bool AutoCorrectOutputExpressionInstanceInteractive(out List<string> errorMessages)
        {
            bool res;
            errorMessages = new List<string>();

            if (this.ResultExpression == null && string.IsNullOrEmpty(this.ResultExpression.Cast))
                return true;
            {
                var AutoCorrectDone = false;

                        if (MainManager.AutoCorrectOutCast == RepeatConfirmationType.No)
                        {
                            var msgRes =
                               Builder.CodeGenerator.CodeGenerator.ShowMessageBox(
                                    "Cast in OutputExpression \"" +this.ParentBody.BodyName+"."+ Name +
                                    "\" is not correct, Autocorrect All wrong OutputExpression Casts?",
                                    "AutoCorrect OutputExpression Casts Confirmation", MessageBoxButtons.YesNo);
                            if (msgRes == DialogResult.Yes)
                            {
                                MainManager.AutoCorrectOutCast = RepeatConfirmationType.YesToAll;
                            }
                            else
                            {
                                MainManager.AutoCorrectOutCast = RepeatConfirmationType.NoToAll;
                                return true;
                            }
                        }
                if (MainManager.AutoCorrectOutCast == RepeatConfirmationType.YesToAll)
                {
                    var page = this.ParentBody.GetPage();
                    Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                    MainManager.WriteWarning("AutoCorrecting OutputCast for " + this.ParentBody.BodyName + "." +
                                             this.ExpressionInteractive + " Succeeded");
                    var exp = this.ExpressionInteractive;
                    if (string.IsNullOrEmpty(exp))
                        return true;
                    var castStr = "cast ";
                    var asStr = "as ";
                    
                    var castIndex = exp.ToLower().IndexOf(castStr);
                    
                    var startIdx = castIndex  + castStr.Length;
                    exp = exp.Substring(startIdx, exp.Length - (startIdx + 1));

//                            SmartInstance = compatibleInstance.Name;
                    //                            ActualFBInstance.SmartObject=compatibleInstance.
                    var asIndex = exp.ToLower().IndexOf(asStr);
                    exp = exp.Substring(0, asIndex );
                    ExpressionInteractive = exp.Trim();
                    (page.Editor as GoFbdEditorBase).UndoManager.PushAction(new ForceSaveAction(page.Editor));
                    AutoCorrectDone = true;
                    MainManager.WriteInfo("AutoCorrecting OutputExpression Cast for " + this.ParentBody.BodyName + "." +
                                          this.ExpressionInteractive +
                                          " Succeeded");
                }


                //foreach (BNode compatibleInstance in compatibleInstances)
                //{
                //    if (string.Equals(compatibleInstance.Name, Name, StringComparison.CurrentCultureIgnoreCase))
                //    {
                //        bool shouldAutoCorrect = true;
                //        if (MainManager.AutoCorrectSmartGuidOfFBInstances == RepeatConfirmationType.No)
                //        {
                //            var msgRes =
                //                MessageBox.Show(
                //                    "SmartInstance Guid for Block \"" + Name +
                //                    "\" is not correct, Autocorrect All wrong GUIDs from DIS?",
                //                    "AutoCorrect Smart GUID from DIS Confirmation", MessageBoxButtons.YesNo);
                //            if (msgRes == DialogResult.Yes)
                //            {
                //                MainManager.AutoCorrectSmartGuidOfFBInstances = RepeatConfirmationType.YesToAll;
                //            }
                //            else
                //            {
                //                shouldAutoCorrect = false;
                //                MainManager.AutoCorrectSmartGuidOfFBInstances = RepeatConfirmationType.NoToAll;
                //            }
                //        }
                //        if (MainManager.AutoCorrectSmartGuidOfFBInstances == RepeatConfirmationType.YesToAll)
                //        {
                //            var page = this.ParentBody.GetPage();
                //            Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                //            MainManager.WriteWarning("AutoCorrecting SmartInstance for " + this.BlockTag + " Succeeded");
                //            SmartInstance = compatibleInstance.Name;
                //            //                            ActualFBInstance.SmartObject=compatibleInstance.
                //            (page.Editor as GoFbdEditorBase).UndoManager.PushAction(new ForceSaveAction(page.Editor));
                //            AutoCorrectDone = true;
                //        }
                //    }
                //}
            }
            res = false;
            return res;
        }

        public override bool Check()
        {
            string errMsg;
            var res = base.Check();
            if (!res)
                return res;
            if (this.ResultExpression != null && !string.IsNullOrEmpty(this.ResultExpression.Cast))
            {
                List<string> errors;
                if (!AutoCorrectOutputExpressionInstanceInteractive(out errors))
                {
                    AddError(new FBDErrorElement("Using \"Cast\" in \"Output Expression\" is invalid", this));

                    this.ResultExpression.Cast = "";
                       Error = true;
                    return false;
                }
            }
            if (InputPin != null && !InputPin.Check(out errMsg))
            {
                AddError(new FBDErrorElement(errMsg, InputPin));
                Error = true;
                return false;
            }
            if (InputPin==null|| InputPin.InputLink == null)
            {
                AddError(new FBDErrorElement("Expression must be connected", this));
                Error = true;
                return false;
            }
            return true;
        }

        public override bool CheckForCopy()
        {
            if (InputPin != null && !InputPin.CheckForCopy())
                return false;

            return true;
        }

        public override void CopyTo(GoFbdElement goElement)
        {
            base.CopyTo(goElement);
            ((FBDExpression) goElement.FbdElement).Expression = Expression;
        }

        public override bool HasInputLink()
        {
            return InputPin.InputLink != null;
        }

        public override bool HasOutputLink()
        {
            return false;
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            if (InputPin.InputLink == null)
                return false;
            return elem == InputPin.InputLink.ConnectedLHSBlock;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            if (InputPin.InputLink == null ||
                InputPin.InputLink.ConnectedLHSPin == null)
                return false;
            return elemCollec.IndexOf(InputPin.InputLink.ConnectedLHSBlock) >= 0;
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
            return false;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            if (!HasInputLink())
                return "";
            if (CodeAdded)
                return "";
            STCodeStartColumn = currentColNo;
            STCodeStartLine = currentLineNo;
            STCodeEndColumn = currentColNo;
            STCodeEndColumn = currentLineNo;
            CodeAdded = true;
            string result = GetSTName(0, 0) + " := ";

            string eniCode = "";
            if (InputPin.InputLink.ConnectedLHSPin.Container is FbdFunctionFunctionBlockBase)
            {
                var func = InputPin.InputLink.ConnectedLHSPin.Container as FbdFunctionFunctionBlockBase;
                if (func.ENI.HasInputLink())//ENI Pin Connected
                {
                    eniCode = "if " + func.ENI.getConnectedLHSPins()[0].Container.GetSTName(currentLineNo, currentColNo)+" then ";

                }
            }
            result = result +
                     InputPin.InputLink.ConnectedLHSPin.GetSTName(currentLineNo, currentColNo + result.Length) +
                     ";\r\n";
            StringList sl = new StringList();
            sl.Text = result;
            STCodeEndLine += currentLineNo + sl.Count - 1;
            STCodeEndColumn += sl[sl.Count - 1].Length;
            if (!string.IsNullOrEmpty(eniCode))
            {
                result = eniCode + "\r\n"+  result + " end_if;\r\n";
            }
            return result;
        }

        public override string ExpectedType
        {
            get
            {
                if (InputPin.InputLink == null)
                    return base.ExpectedType;

                return InputPin.InputLink.SourceConnection!=null ?InputPin.InputLink.SourceConnection.TypicalStorage:"ANY";
            }
        }
        
        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode;
                if (Direction == ExpressionDirection.Input)
                    newNode = doc.CreateElement("inputexpression");
                else //if (expression.CardDirection == ExpressionDirection.Outgoing)
                    newNode = doc.CreateElement("outputexpression");
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "documentation", Documentation);
                XmlHandler.AddAttribute(doc, newNode, "variableRefrence", Expression);
                Fbd.SavePoint(doc, newNode, Location);

                SaveAppearance(doc, newNode);

                InputPin.Save(doc, newNode);
                if (newNode != null)
                    parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void DisconnectFromAllConnectedPins()
        {
            try
            {
                foreach (FbdLink link in FbdInputLinks)
                {
                    var outLinks = link.SourceConnection.OutputLinks;
                    int index = outLinks.IndexOf(link);
                    if (index != -1)
                        outLinks[index] = null;
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override string GetPinVariable(FBDPin pin)
        {
            if (pin != InputPin)
                return null;
            var res = base.GetPinVariable(pin);
            if (res!=null)
                return res;
            if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.Container is FbdDeviceBlock)
            {
                return inputPin.ConnectedLHSPin.Container.GetPinVariable(pin);
            }
            return null;
        }

        public static FBDOutputExpression Load(Fbd fbd, XmlNode Node)
        {
            FBDOutputExpression expression = new FBDOutputExpression(fbd, null);

            expression.LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value);

            if (Node.Attributes.GetNamedItem("height") != null &&
                Node.Attributes.GetNamedItem("height").Value != null)
            {
                expression.Height = float.Parse(Node.Attributes.GetNamedItem("height").Value);
            }

            if (Node.Attributes.GetNamedItem("width") != null &&
                Node.Attributes.GetNamedItem("width").Value != null)
            {
                expression.Width = float.Parse(Node.Attributes.GetNamedItem("width").Value);
            }

            if (Node.Attributes.GetNamedItem("executionOrderId") != null &&
                Node.Attributes.GetNamedItem("executionOrderId").Value != null)
            {
                expression.ExecutionOrderId =
                    int.Parse(Node.Attributes.GetNamedItem("executionOrderId").Value);
            }
            
            if (Node.Attributes.GetNamedItem("documentation") != null &&
                Node.Attributes.GetNamedItem("documentation").Value != null)
            {
                expression.Documentation = Node.Attributes.GetNamedItem("documentation").Value;
            }
            if (Node.Attributes.GetNamedItem("variableRefrence") != null &&
                Node.Attributes.GetNamedItem("variableRefrence").Value != null)
            {
                expression.Expression = Node.Attributes.GetNamedItem("variableRefrence").Value;
            }

            #region Load Appearance

            expression.LoadAppearance(fbd, Node);

            #endregion

            foreach (XmlNode child in Node.ChildNodes)
            {
                if (child.Name.ToUpper() == "POSITION")
                {
                    expression.Location = Fbd.LoadPoint(child); //(PointF)LoadElement(child);
                }
                else if ((child.Name.ToUpper() == "INPUTVARIABLES"))
                {
                    FbdInputPin pin;
                    pin = FbdInputPin.Load(fbd, child);
                    pin.Container = expression;
                    expression.InputPin = pin;
                }
            }
            return expression;
        }

        #endregion

        public override VariableClass UnAcceptableVarClass
        {
            get { return VariableClass.Input; }
        }
    
    }
}