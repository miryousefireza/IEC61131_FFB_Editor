using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Migrate;
using Enum=System.Enum;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FbdInputPin : FBDPin
    {
        #region Fields

        private FbdLink inputLink;

        #endregion

        #region Properties

        [Browsable(false)]
        public FbdLink InputLink
        {
            get { return inputLink; }
            set { inputLink = value; }
        }

        public override bool CheckForCopy()
        {
            bool res = base.CheckForCopy();
            if (res && inputLink != null)
                res = inputLink.CheckForCopy();
            return res;
        }

        public override bool Check(out string errorMessage)
        {
            bool res = base.Check(out errorMessage);
            if (res && inputLink != null)
                res = inputLink.Check(out errorMessage);
            return res;
        }

        public override FbdOutputPin ConnectedLHSPin
        {
            get
            {
                if (!HasInputLink())
                    return null;

                if (ContainerFbd != null && !ContainerFbd.BKCALLinksVisible &&(Name == "BKCAL_IN"))
                    return null;

                return (InputLink.ConnectedLHSPin);
            }
        }

        public override DataType GetActualStorage(List<FbdFunctionFunctionBlockBase> DependentBlockList)
        {
            if (Project.Project.UseCache && actualStorage != null && !(actualStorageDT.GetLeafType().BaseType is GenericType))
                return actualStorageDT;
            if (!UpdateActualStorageCache())
                actualStorage = base.ActualStorage.Name;
            return actualStorageDT;
        }
        [Browsable(true)]
        public override DataType ActualStorage
        {
            get
            {
                DataType res = null;
                if (Project.Project.UseCache && actualStorage != null && !(actualStorageDT.GetLeafType().BaseType is GenericType))
                    res = actualStorageDT;
                else if (!UpdateActualStorageCache())
                     actualStorage = base.ActualStorage.Name;

                res =actualStorageDT;

             /*   if (this.ContainerBlock is FbdFunctionBlock &&
                    (this.ContainerBlock as FbdFunctionBlock).DeployedOnDevice is ProjectExplorer.XmlTreeNodeType.GeneralHseDevice)
                    res = TypeManager.Instance.GetDataType(GeneratedCodeTypeManager.CMappedType(res.Name));*/
                return res;
            }
        }

        protected bool UpdateActualStorageCache(List<FbdFunctionFunctionBlockBase> dependentFunctionFunctionBlockBases=null)
        {
            var ec = new FbdElementCollection();
            var pathPinNames = new ArrayList();
            if (ContainerFbd != null && ContainerFbd.IsMultiLevelDependentTo(Container, Container, ref ec, ref pathPinNames))
            {
                actualStorage = TypicalStorageDatatype.Name;
                return true;
            }
            if (InputLink == null)
            {
                actualStorage = base.ActualStorage.Name;
                return true;
            }

            if (ConnectedLHSPin != null )
            {
            //    if (ConnectedLHSPin.ActualStorage!=null && ConnectedLHSPin.ActualStorage.Name.StartsWith("__Move_Type"))
                actualStorage = ConnectedLHSPin.ActualStorage.Name;
                return true;
            }
            if (ConnectedLHSPin != null)
            {
                if (ConnectedLHSPin.Container is FBDVariable)
                {
                    actualStorage = ((FBDVariable)ConnectedLHSPin.Container).VariableDataType.Name;
                    return true;
                }
                if (ConnectedLHSPin.Container is FBDExpression)
                {
                    actualStorage = ((FBDExpression)ConnectedLHSPin.Container).ExpressionReturnType.Name;
                    return true;
                }
            }
            return false;
        }

        public FbdOutputPin FirstConnectedFbdOutputPin
        {
            get
            {
                var v = ConnectedLHSPins;
                if (ConnectedLHSPins.Count > 0)
                    return v[0];
                return null;
            }
        }

        //public override Variable DisplayValue
        //{
        //    get
        //    {
        //        if (Container is FbdDeviceBlock)
        //        {
        //            return
        //                ((FbdDeviceBlock)Container).ActualFBInstance.InstanceVariableManager.FindVariable(Name) as Variable;
        //        }
        //        return Container.GetPinVariable(this);
        //    }
        //}

        #endregion

        #region Constructors

        public FbdInputPin(Fbd fbd, FbdElement parent, VariableBase pFunctionPinProperty)
            : base(fbd, parent, pFunctionPinProperty)
        {
        }

        public FbdInputPin(Fbd fbd, FbdElement parent, string pPinName)
            : base(fbd, parent, pPinName)
        {
        }

        #endregion

        #region Methods

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement node)
        {
            XmlElement newNode = doc.CreateElement("inputVariables");
            XmlHandler.AddAttribute(doc, newNode, "formalParameter", Name);
            XmlHandler.AddAttribute(doc, newNode, "Negated", Negated.ToString());
            XmlHandler.AddAttribute(doc, newNode, "Edge", EdgeStatus.ToString());
            XmlHandler.AddAttribute(doc, newNode, "storage", TypicalStorage);
            if (InputLink != null)
                InputLink.Save(doc, newNode);
            node.AppendChild(newNode);
        }

        public static FbdInputPin Load(Fbd fbd, XmlNode Node)
        {
            var pin =
                new FbdInputPin(fbd, null, Node.Attributes.GetNamedItem("formalParameter").Value);
            pin.Negated = bool.Parse(Node.Attributes.GetNamedItem("Negated").Value);
            pin.EdgeStatus =
                (EdgeStatus)
                Enum.Parse(typeof (EdgeStatus), Node.Attributes.GetNamedItem("Edge").Value);

            foreach (XmlNode childnode in Node.ChildNodes)
            {
                if ((childnode.NodeType == XmlNodeType.Element))
                {
                    try
                    {
                        switch (childnode.Name.ToUpper())
                        {
                            case "DOCUMENTATION":
                                pin.Documentation = childnode.Value; //LoadElement(childnode);
                                break;
                            case "LINK":
                                FbdLink currentLink = FbdLink.Load(fbd, childnode);
                                currentLink.DestinationConnection = pin;
                                break;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            return pin;
        }

        #endregion

      
        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            if (InputLink != null)
                InputLink.AttachTo(fbd, attachType);
        }

        public void CopyTo(FBDElementBase dest)
        {
            if (!(dest is FbdInputPin))
                return;
            FbdInputPin destPin = (FbdInputPin) dest;
            destPin.Documentation = Documentation;
            destPin.EdgeStatus = EdgeStatus;
            destPin.Name = Name;
            destPin.Negated = Negated;
//            destPin.TyActualStorage = ActualStorage;
            //ke 850627 destPin.Tag = this.ActualStorage;
            destPin.Tag = Tag;
            // destPin.InputLink = (FBDConnectionPointIn) InputLink.Clone();
            base.CopyTo(destPin);
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            string result = "";
            try
            {
                STCodeStartLine = currentLineNo;
                STCodeStartColumn = currentColNo;

                DataType dt = ActualStorage.GetLeafType();
                string castTo = "";
                if (dt != null && ActualStorage.Name != "BoolDS66Flexible" && dt.Name != "DS66_Flexible")
                    castTo = dt.Name;

                string negateStr = "";
                if (Negated &&TypeManager.Instance.IsSubType( ActualStorage.GetLeafType() ,TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_BIT]))
                    negateStr = "not ";
                if (InputLink == null && Name.ToUpper() != "ENI")

                    result = "";
                else if (InputLink!=null&& InputLink.ConnectedLHSPin != null) //ke
                {
                    if (Container is FBDFunction && !Name.ToUpper().Equals("ENI") && (((FBDFunction)Container).Function.IsInline || ((FBDFunction)Container).Function.ArrayInput))
                    {
                        result = InputLink.ConnectedLHSPin.GetSTName(0, 0);
                    }
                    if (castTo != null && castTo.Trim() != "" &&
                        dt != TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY])
                    {
                        var inPinSTName = (InputLink.ConnectedLHSPin.GetSTName(0, 0));
                        result = Name + " := " + negateStr + "(cast " + inPinSTName + " as " +
                                 castTo + ")";
                    }
                    else
                    {
                        if (ActualStorage.Name == "BoolDS66Flexible")
                        {
                            var s = InputLink.ConnectedLHSPin.GetSTName(0, 0);

                            result = Name + " := " + negateStr + "(" + s + "<>0)";
                        }
                        else
                            result = Name + " := " + negateStr + (InputLink.ConnectedLHSPin.GetSTName(0, 0));
                    }
                }
                else if (Name.ToUpper() == "ENI")
                    result = Name + " := true " ;

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            if (Container is FBDFunction)
            {
                var f = Container as FBDFunction;
                if (f != null)
             //       if (f.ShouldUseTempVar)
                        return Container.GetSTName(currentLineNo, currentLineNo);
            }
            return Container.GetSTName(currentLineNo, currentLineNo) + "." + Name;
        }

        public override bool HasInputLink()
        {
            return InputLink != null;
        }

        #endregion
        public override bool IsDependentTo(FbdElement elem)
        {
            var res =  (InputLink != null) && InputLink.ConnectedLHSPin != null && (InputLink.ConnectedLHSPin.IsDependentTo(elem));
            return res;
        }
        public override List<FbdOutputPin> getConnectedLHSPins()
        {
            var res = new List<FbdOutputPin>();
            if (inputLink!=null)
                res.Add(inputLink.ConnectedLHSPin);
            return res;
        }

        public override List<FbdInputPin> getRhsConnectedPins()
        {
            return new List<FbdInputPin>();
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            return (InputLink != null) && InputLink.ConnectedLHSPin!=null && (InputLink.ConnectedLHSPin.IsDependentTo(elemCollec)); 
        }

        public override bool HasOutputLink()
        {
            return false;
        }
        
        public override bool RhsConnectedTo(FbdElement elem)
        {
            return false;
        }
      
    }
}
