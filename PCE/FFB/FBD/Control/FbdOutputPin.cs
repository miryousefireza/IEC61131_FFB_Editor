using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.Builder.CodeGenerator;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FbdOutputPin : FBDPin
    {
        private readonly string pPinType;

        #region Fields

        private List<FbdLink> outputLinks = new List<FbdLink>();
        #endregion

        #region Properties

        [Browsable(false)]
        public List<FbdLink> OutputLinks
        {
            get { return outputLinks; }
            set { outputLinks = value; }
        }

        [Browsable(true)]
        public override DataType ActualStorage
        {
            get
            {
                DataType res = null;
                if (Container is FBDFunction && ((FBDFunction)Container).Pou != null && ((FBDFunction)Container).Pou.DisplayName.ToUpper() == "MOVE")
                {
                    //if (ConnectedRHSPins.Count >0 && ConnectedRHSPins[0].TypicalStorage !=
                    return TypeManager.Instance.GetDataType("__Move_Type"); //new DataType(TypeManager.Instance.getNewName("__Move_Type_"), new LiteralVirtualType("0"));
                }
                if ((Container is FBDVariable) || !Project.Project.UseCache || actualStorage == null || (actualStorageDT.GetLeafType().BaseType is GenericType))
                    UpdateActualStorageCache();
                res = actualStorageDT;

             /*   if (this.ContainerBlock is FbdFunctionBlock && 
                    (this.ContainerBlock as FbdFunctionBlock).DeployedOnDevice is ProjectExplorer.XmlTreeNodeType.GeneralHseDevice)
                    res = TypeManager.Instance.GetDataType(GeneratedCodeTypeManager.CMappedType(res.Name));*/
                return res;
            }
        }

        protected bool UpdateActualStorageCache()
        {
            var ec = new FbdElementCollection();
            var pathPinNames = new ArrayList();
            var blockTag = "";
            if (Container is FBDFunction)
                blockTag = Container.Name;
            if (ContainerFbd == null && Container.ContainerFbd != null)
                ContainerFbd = Container.ContainerFbd;
            if (ContainerFbd != null&& ContainerFbd.IsMultiLevelDependentTo(Container, Container, ref ec, ref pathPinNames))
            {
                actualStorage = TypicalStorageDatatype.Name;
                return true;
            }
            if (Container is FBDFunction && ContainerBlock.Pou!=null && Name.ToUpper() != "ENO" && Name.ToLower() == ContainerBlock.Pou.DisplayName.ToLower())
            {
                var func = Container as FBDFunction;
                if (func != null)
                    if (func.OutPut.Variable.Type.SourceDT.GetLeafType().BaseType is GenericType)
                    {
                        actualStorage = ((FBDFunction) Container).ActualOutputDataType.Name;
                        return true;
                    }
                    else
                    {
                        actualStorage = func.OutPut.Variable.Type.SourceDT.Name;
                        return true;
                    }
            }
            else if (Container is FBDExpression)
            {
                var exp = Container as FBDInputExpression;
                string s;
                //ke870809   if (exp != null) 
                //ke870809       exp.CheckExpression(out s);
                if (exp != null)
                {
                    actualStorage = exp.ExpressionReturnType.Name;
                    return true;
                }
            }
            else if (Container is FBDVariable)
            {
                var v = Container as FBDVariable;
                if (v != null)
                    if (v.Variable!=null)
                    {
                        actualStorage = v.Variable.Type.SourceDT.Name;
                        return true;
                    }
            }
            actualStorage = base.ActualStorage.Name;
            return false;
        }
        [Browsable(false)]
        public override List<FBDElementBase> ConnectedRHSElements
        {
            get 
            { 
                var res = new List<FBDElementBase>();
                foreach (FbdLink lnk in outputLinks )
                {
                    res.Add(lnk.DestinationConnection);
                }
                return res;
            }
        }

        public string MonitoringStatusStr
        {
            get
            {
                if (Variable == null || Variable.InitialValueObj == null)
                    return "";
                if (TypicalStorage.StartsWith("DS") && Variable.MonitoringValueObj is StructValue)
                {
                    var strctVal = (StructValue)Variable.MonitoringValueObj;
                    if (strctVal == null || strctVal.StructValues["Status"] == null)
                        return "";
                    return Variable.getFieldDisplayText(strctVal, "Status");
                }
                return "";
            }
        }

        #endregion

        #region Constructors

        public FbdOutputPin(Fbd fbd, FbdElement parent, VariableBase pFunctionPinProperty)
            : base(fbd, parent, pFunctionPinProperty)
        {
        }

        public FbdOutputPin(Fbd fbd, FbdElement parent, string pPinName, string pPinType)
            : base(fbd, parent, pPinName)
        {
            this.pPinType = pPinType;
        }

        #endregion

        #region Methods

        #region Save & Load

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            foreach (FbdLink link in OutputLinks)
                link.AttachTo(fbd, attachType);
        }

        //public override Variable DisplayValue
        //{
        //    get
        //    {
        //        if (Container !=null)
        //        return Container.GetPinVariable()
        //    }
        //}

        public override void Save(XmlDocument doc, XmlElement node)
        {
            XmlElement newNode = doc.CreateElement("outputVariables");
            XmlHandler.AddAttribute(doc, newNode, "formalParameter", Name);
            XmlHandler.AddAttribute(doc, newNode, "Negated", Negated.ToString());
            XmlHandler.AddAttribute(doc, newNode, "Edge", EdgeStatus.ToString());
            XmlHandler.AddAttribute(doc, newNode, "storage", TypicalStorage);
            node.AppendChild(newNode);
        }

        public static FbdOutputPin Load(Fbd fbd, XmlNode Node)
        {
            FbdOutputPin pin = null;
            try
            {
                pin =
                    new FbdOutputPin(null, null, Node.Attributes.GetNamedItem("formalParameter").Value,
                                     Node.Attributes.GetNamedItem("storage").Value);
                pin.Negated = bool.Parse(Node.Attributes.GetNamedItem("Negated").Value);
                pin.EdgeStatus =
                    (EdgeStatus)
                    EdgeStatus.Parse(typeof(EdgeStatus), Node.Attributes.GetNamedItem("Edge").Value);
                foreach (XmlNode childnode in Node.ChildNodes)
                {
                    if ((childnode.NodeType == XmlNodeType.Element))
                    {
                        if ((childnode.Name.ToUpper() == "documentation"))
                        {
                            pin.Documentation = childnode.Value;//(string)LoadElement(childnode);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return pin;
        }
        #endregion

        public override bool HasInputLink()
        {
            return false;
        }

        public override bool HasOutputLink()
        {
            return outputLinks.Count>0;
        }


        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            STCodeStartColumn = currentColNo;
            STCodeStartLine = currentLineNo;
            //			if (!LHSConnected || OutputLink == null || OutputLink.ConnectedLHSPin ==null)
            //				return "";
            string code = GetSTName(currentLineNo, currentColNo);
            //ke			return OutputLink.ConnectedRHS_Element.getSTCode();
            StringList sl = new StringList();
            sl.Text = code;
            STCodeEndLine = currentLineNo + sl.Count;
            STCodeEndColumn = currentLineNo + sl[sl.Count - 1].Length;
            return code;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            //if (VariableManagerContainer is FBDExpression)
            STCodeStartLine = currentLineNo;
            STCodeStartColumn = currentColNo;

            string code;
            string DisplayName = Name;
            if (DisplayName.Length > 8 && DisplayName.Substring(0, 9) == DataType.BRAND_NAME)
                DisplayName = DisplayName.Remove(0, 9);
            if ((Container is FbdFunctionBlock) && !string.IsNullOrEmpty(DisplayName))
                code = Container.GetSTName(currentLineNo, currentColNo) + "." + DisplayName;
            else if((Container is FBDFunction) && DisplayName != null && DisplayName.Equals("ENO"))
            {
            
                var f = Container as FBDFunction;
                code = f.GetENOSTName(currentLineNo, currentColNo);
            }
            else
                code = Container.GetSTName(currentLineNo, currentColNo);

            var sl = new StringList();
            sl.Text = code;
            STCodeEndLine = currentLineNo + sl.Count;
            STCodeEndColumn = currentColNo;
            if (sl.Count > 0)
                STCodeEndColumn += sl[sl.Count - 1].Length;
            return code;
        }

        public override List<FbdInputPin> getRhsConnectedPins()
        {
            var result = new List<FbdInputPin>();
            try
            {

                foreach (var outputLink in OutputLinks)
                    result.Add(outputLink.DestinationConnection);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return result;
        }

        #endregion

        public override List<FbdOutputPin> getConnectedLHSPins()
        {
            throw new NotImplementedException();
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            return false;
        }
        public override bool RhsConnectedTo(FbdElement elem)
        {
            if (HasOutputLink())
                foreach (FbdLink outLink in OutputLinks)
                {
                    var linkConnected = outLink.RhsConnectedTo(elem);
                    if (linkConnected)
                        return true;
                }
            return false;
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            return false;
        }
    }
}
