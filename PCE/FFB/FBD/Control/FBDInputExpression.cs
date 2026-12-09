using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FBDInputExpression : FBDExpression
    {
        //[NonSerialized] private FbdLink outputLink;

        public FBDInputExpression(Fbd fbd, GoExpression pGoExpression)
            : base(fbd, pGoExpression)
        {
            outputPin = new FbdOutputPin(ParentFbd, this, "", "ANY");
            inputPin = null;
        }

        public override void CopyTo(GoFbdElement goElement)
        {
            base.CopyTo(goElement);
            ((FBDExpression) goElement.FbdElement).Expression = Expression;
        }

        public override bool HasInputLink()
        {
            return false;
        }

        [Browsable(false)]
        public bool IsExternalVariable
        {
            get
            {
                if (! (ResultExpression is VariableRefrence))
                    return false;
                var varRef = ResultExpression as VariableRefrence;
                if(varRef.Variable==null)
                    return false;
                return varRef.Variable.VarClass == VariableClass.Extern;
            }
        }
        public override bool HasOutputLink()
        {
            foreach (FbdLink link in OutputPin.OutputLinks)
            {
                if (link != null) return true;
            }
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
            return OutputPin != null && OutputPin.RhsConnectedTo(elem);
        }

        public override bool Check()
        {
            Errors.Clear();
            if (ExpressionReturnType.BaseType is LiteralVirtualType)
            {
                AddError(new FBDErrorElement("Return type is not specified(Cast required)", this));
                Error = true;
                return false;
            }
            if (OutputPin==null|| OutputPin.OutputLinks.Count == 0)
            {
                AddError(new FBDErrorElement("Expression must be connected", this));
                Error = true;
                return false;
            }
            CheckExpression();
            if (ReferredBlock!=null)
            {
                var refBlock = ReferredBlock;
                var resExp = ResultExpression;
                if (resExp is StructureVarRefrence)
                {
                    var strct = resExp as StructureVarRefrence;
                    var blockPin = refBlock.getPinByName(strct.FieldName);
                    if (blockPin!=null && blockPin is FbdInputPin)
                    {
                        AddError(new FBDErrorElement("Invalid Input Expression: \"Input Pins\" are not valid to be Input Expression's reference", this));
                        Error = true;
                        return false;
                    }
                    else if (blockPin == null)
                    {
                        int w;//
                       
                    }

                }
            }
            return base.Check();
        }

        public override bool CheckForCopy()
        {
            if (ExpressionReturnType.BaseType is LiteralVirtualType)
                return false;
            return base.CheckForCopy();
        }

        public override string GetPinVariable(FBDPin pin)
        {
            if (pin != outputPin)
                return null;
            var res = base.GetPinVariable(pin);
            if (res!=null)
                return res;
            if (outputPin.ConnectedLHSPin != null && outputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdDeviceBlock)
            {
                return outputPin.ConnectedLHSPin.BlockRefrencePin.Container.GetPinVariable(pin);
            }
            return null;
        }

        [ReadOnly(true)]
        public override string ExpectedType
        {
            get
            {
                if (OutputPin.OutputLinks.Count==0)
                    return base.ExpectedType;

                return OutputPin.OutputLinks[0].DestinationConnection.TypicalStorage;
            }
        }

        [Browsable(false)]
        public bool IsCSBlock
        {
            get
            {
                return ParentBody is FFD.BodyFFD;
            }
        }
        
        [Browsable(false)]
        public bool IsCSBlockAndNotComposite
        {
            get
            {

                return IsCSBlock ;
            }
        }

        [Browsable(false)]
        public bool NotIsCSBlock
        {
            get
            {
                return !IsCSBlock;
            }
        }
        
        [Browsable(false)]
        public override int IncommingLinkCount
        {
            get
            {
                return 0; return InputPin != null && InputPin.InputLink != null ? 1 : 0; 
            }
        }

        //private bool CSNameValid(string pCSName)
        //{
        //    return MainManager.Instance.ProjectExplorerTree.getControlStrategy(pCSName)!= null;
        //}
        //private bool BlockNameValid(string pCSName,string pBlockName)
        //{
        //    var cs = MainManager.Instance.ProjectExplorerTree.getControlStrategy(pCSName);
        //    if (cs == null)
        //        return false;
        //    return ((BodyFbd) cs.Pou.Body).FBD.getBlock(pBlockName)!= null;
        //}
        //private static bool PinNameValid(string pCSName, string pBlockName, string pPinName)
        //{
        //    var cs = MainManager.Instance.ProjectExplorerTree.getControlStrategy(pCSName);
        //    if (cs == null)
        //        return false;
        //    var bl = ((BodyFbd) cs.Pou.Body).FBD.getBlock(pBlockName);
        //    if (bl == null)
        //        return false;
        //    var pin = bl.getPinByName(pPinName);
        //    return pin != null;
        //}
        //private bool UpdateExpr(string csName, string blockName, string pinName)
        //{
        //    Expression = csName + ":" + blockName + ":" + pinName;
        //    return true;
        //}

        private string controlStrategyName;

        [Browsable(false)]
        public override VariableManager ExpressionVariableManager
        {
            get
            {
                VariableManager vm = null;
                try
                {
                      vm = ParentFbd.VariableManager;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return vm;
            }
        }

        [Browsable(false)]
        public override VariableClass UnAcceptableVarClass
        {
            get { return VariableClass.Output; }
        }

       
        
        
        
        [Browsable(false)]
        public FbdFunctionBlock ReferredBlock
        {
            get
            {

                if (ResultExpression is VariableRefrence)
                {
                    var varRef = (VariableRefrence)ResultExpression;
                    var parFBD = ParentFbd;
                   
                    if (parFBD == null)
                        return null;
                    var elem = parFBD.getBlock(varRef.Name);
                    FbdFunctionBlock fbdBlock = null;
                    if (elem is FbdFunctionBlock)
                        fbdBlock = (FbdFunctionBlock) elem;
                    if (fbdBlock != null)
                    {
                        return fbdBlock;
                        //var outputPin = fbdBlock.getPinByName(varRef.FieldName) as FbdOutputPin;
                        //return outputPin ?? this;
                    }
                }
                return null;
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

                OutputPin.Save(doc, newNode);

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
            if(FbdLinks.Count == 1)
            {
                var outLink = FbdLinks[0];
                var destPin = outLink.DestinationConnection;
                destPin.InputLink = null;
            }
        }

        public static FBDInputExpression Load(Fbd fbd, XmlNode Node)
        {
            var expression = new FBDInputExpression(fbd, null)
                                 {
                                     LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value)
                                 };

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
                else if ((child.Name.ToUpper() == "OUTPUTVARIABLES"))
                {
                    FbdOutputPin pin;
                    pin = FbdOutputPin.Load(fbd, child);
                    expression.OutputPin = pin;
                    pin.Container = expression;
                }
            }
            expression.UpdateDeployOnDeviceStatus();
            return expression;
        }

        #endregion

        public static object expLock=new object();
        public override bool CheckExpression(out string parserMessage)
        {
            lock (expLock)
            {
                if (string.IsNullOrEmpty(Expression))
                {
                    parserMessage = "Expression can not be empty";
                    return false;
                }
                try
                {
                    if (!IsCSBlock )
                    {
                        //if (string.IsNullOrEmpty(BlockName))
                        //{
                        //    parserMessage = "BlockName is not assigned";
                        //    return false;
                        //}
                        string msg;
                        var res = CheckExpression(Expression, out msg);

                        parserMessage = string.IsNullOrEmpty(msg) ? "Expression not valid" : msg;

                        return res;

                    }
                    Expression e;
                    
                  
                    if (BlockDepository.Instance.ExpressionParser.ParseExpression(this,null, Expression, out parserMessage, out e))
                    {
                        if (e != null)
                            ExpressionReturnType = e.getResultType();
                        ResultExpression = e;
                        return true;
                    }
                }
                catch (Exception e)
            {
                MainManager.WriteError(e);
                parserMessage = e.Message;
            }
            }  
            return false;
        }

        [Browsable(false)]
        public override Body RelatingContainerBody
        {
            get
            {
                if (ParentBody == null || ParentBody.PouBase == null)
                    return null;
                return  ParentBody;
            }
        }

        public override FbdElement Clone(Fbd newFbd)
        {
            var fbdInputExpression = new FBDInputExpression(newFbd, null);
            CopyTo(fbdInputExpression);
            return fbdInputExpression;
        }

        public override void CopyTo(FbdElement fbdElement)
        {
            base.CopyTo(fbdElement);
            var destFbdInputExpression = fbdElement as FBDInputExpression;
            if (destFbdInputExpression == null)
                return;
        }

        public override void ClearOnClose()
        {
            base.ClearOnClose();
        }

        private bool showDepoyedOnDevice = true;
        internal void UpdateDeployOnDeviceStatus()
        {
            bool hasDiffDestDevice = false;
            if (outputPin!=null && outputPin.OutputLinks.Count>0)
            {
                foreach (FbdLink outputLink in outputPin.OutputLinks)
                {
                    if (outputLink.DestinationFunctionBlock != null)
                        if (outputLink.DestinationFunctionBlock.DeployedOnDevice != null && !string.Equals(SourceDeployedDevice, outputLink.DestinationFunctionBlock.DeployedOnDevice.DeviceTag.Trim(), StringComparison.OrdinalIgnoreCase))
                            hasDiffDestDevice = true;
                }
                ShowDepoyedOnDevice = hasDiffDestDevice;
            }

        }

        [Browsable(false)]
        public bool ShowDepoyedOnDevice
        {
            get
            {
                return showDepoyedOnDevice;
            }
            set 
            { 
                showDepoyedOnDevice = value;
                if (value)
                {
                    this.Color1 = System.Drawing.Color.Plum;
                }
                if (GoExpression != null)
                    GoExpression.RefreshText();
            }
        }
        internal override string DisplayExpressionText
        {
            get 
            { 
                var res =base.DisplayExpressionText;
                if (string.IsNullOrEmpty(SourceDeployedDevice)||!ShowDepoyedOnDevice)
                    return res;
                res = SourceDeployedDevice + ": \n" + res;
                return res;
            }
        }

        [Browsable(false)]
        public string SourceDeployedDevice
        {
            get 
            { 
                var refBlock = ReferredBlock;
                if (refBlock == null || refBlock.DeployedOnDevice==null)
                    return "";
                return refBlock.DeployedOnDevice.DeviceTag.Trim();
            }
        }

    }
    public class CSNameEditor : StringConverter
    {
        public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
        {
            return true;
        }

        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }


        public override StandardValuesCollection
            GetStandardValues(ITypeDescriptorContext context)
        {
            var standardValues = new List<string>();
            FBDInputExpression inputExpression = null;
            if (context.Instance is FBDInputExpression)
                inputExpression = (FBDInputExpression)context.Instance;
            else if (context.Instance is System.Collections.IEnumerable)
                foreach (object o in (((System.Collections.IEnumerable)context.Instance)))
                {
                    if (o is FBDInputExpression)
                    {
                        var ie = (FBDInputExpression) o;
                        inputExpression = ie;
                        break;
                    }
                }
            if (inputExpression != null && (!inputExpression.IsCSBlock || inputExpression.IsExternalVariable))
            {
                standardValues.Add(inputExpression.ParentBody.PouBase.DisplayName);
                return new StandardValuesCollection(standardValues);
            }
            
            
            return new StandardValuesCollection(standardValues.ToArray());
        }

    }
    //public class BlockNameEditor : StringConverter
    //{
    //    public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
    //    {
    //        return true;
    //    }

    //    public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
    //    {
    //        return true;
    //    }


    //    public override StandardValuesCollection
    //        GetStandardValues(ITypeDescriptorContext context)
    //    {
    //        var standardValues = new List<string>();
    //        if (! (context.Instance is FBDInputExpression))
    //            return new StandardValuesCollection(standardValues.ToArray());
    //        var expr = (FBDInputExpression)context.Instance;

    //        if (string.IsNullOrEmpty(expr.CSName))
    //            return new StandardValuesCollection(standardValues.ToArray());
    //        foreach (
    //            ControlStrategy cs in
    //                MainManager.Instance.ProjectExplorerTree.ControlStrategiesRoot.LoadedControlStrategies)
    //            if (cs.Pou.Name.Equals(expr.CSName))
    //            {
    //                foreach (var bl in cs.GetAllBlocks())
    //                {
    //                    standardValues.Add(bl.BlockTag );
    //                }
    //            }
    //        //if (ab.IsBooleanAction == false)
    //        //{
    //        //    var actionBlock = (FBDExpression)context.Instance;
    //        //    PouBase pou = BlockDepository.Instance[actionBlock.ParentSFC.BodySFC];

    //        //    standardValues.AddRange(pou.Actions.Names.ToArray());
    //        //}
    //        //else
    //        //{
    //        //    // fill list
    //        //    var actionNames = new List<string>();
    //        //    actionNames.AddRange(ab.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "BOOL"));
    //        //    standardValues.AddRange(actionNames.ToArray());
    //        //}
    //        return new StandardValuesCollection(standardValues.ToArray());
    //    }
    //}
    //public class PinNameEditor : StringConverter
    //{
    //    public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
    //    {
    //        return true;
    //    }

    //    public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
    //    {
    //        return true;
    //    }


    //    public override StandardValuesCollection
    //        GetStandardValues(ITypeDescriptorContext context)
    //    {
    //        var standardValues = new List<string>();
    //        if (!(context.Instance is FBDInputExpression))
    //            return new StandardValuesCollection(standardValues);
    //        var expr = (FBDInputExpression)context.Instance;
    //        if (string.IsNullOrEmpty(expr.CSName)||string.IsNullOrEmpty(expr.BlockName))
    //            return new StandardValuesCollection(standardValues);

    //        foreach (
    //            ControlStrategy cs in
    //                MainManager.Instance.ProjectExplorerTree.ControlStrategiesRoot.LoadedControlStrategies)
    //        {
    //            foreach(var bl in cs.GetAllBlocks())
    //                foreach (VariableBase variable in bl.InstanceVariableManager.LinearVariableList)
    //                    if (variable is Variable && variable.VarClass == VariableClass.Output)
    //                {
    //                    var v = (Variable) variable;
    //                    if (string.IsNullOrEmpty(expr.ExpectedType)||expr.ExpectedType=="ANY"|| TypeManager.Instance.IsSubType(v.TypeName, expr.ExpectedType))
    //                        standardValues.Add(v.Name);                   
    //                }
    //        }
    //        //if (ab.IsBooleanAction == false)
    //        //{
    //        //    var actionBlock = (FBDExpression)context.Instance;
    //        //    PouBase pou = BlockDepository.Instance[actionBlock.ParentSFC.BodySFC];

    //        //    standardValues.AddRange(pou.Actions.Names.ToArray());
    //        //}
    //        //else
    //        //{
    //        //    // fill list
    //        //    var actionNames = new List<string>();
    //        //    actionNames.AddRange(ab.ParentSFC.VariableManager.GetVariables(Constants.vcAll, "BOOL"));
    //        //    standardValues.AddRange(actionNames.ToArray());
    //        //}
    //        return new StandardValuesCollection(standardValues.ToArray());
    //    }
    //}

}
