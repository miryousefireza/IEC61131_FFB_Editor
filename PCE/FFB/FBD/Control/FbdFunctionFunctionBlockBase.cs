using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Linq;
using System.Xml;
using DXS.PCE.AutoSchedule;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProgressBarForm;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;


namespace DXS.PCE.FFB.FBD.Control
{
    
    [Serializable]
    public abstract class FbdFunctionFunctionBlockBase : FbdElement
    {
        #region Fields

        private readonly List<FbdInputPin> inputPins;

        private readonly List<FbdOutputPin> outputPins;

        private uint _relativeIndex;


        protected Guid? deviceGuid;
        private bool eniVisible;

        private bool enoVisible;

        protected bool exportData;
        protected bool exportEvent;
        protected string manIdDevId;
        private float pinSpacing = ProjectExplorer.XmlTreeNodeType.Project.Instance.DefaultPinSpacing;

        [NonSerialized] protected PouBase pou;
        protected string pouType = "UNKNOWN";

        #endregion

        #region Constructor

        protected FbdFunctionFunctionBlockBase(string manIdDevId, Fbd fbd, GoFbdElement relatedGoObject,
                                               string pTypeName)
            : base(fbd, relatedGoObject)
        {
            inputPins = new List<FbdInputPin>();
            outputPins = new List<FbdOutputPin>();
            ENIVisible = false;
            ENOVisible = false;
            this.manIdDevId = manIdDevId;
            TypeName = pTypeName;
        }

        #endregion

        #region Properties

        [Browsable(false)]
        public string CopyRefrence { get; set; }

        [Browsable(false)]
        public PouBase Pou
        {
            get
            {
                if (TypeName == "")
                {
                    return null;
                }
                if (this is FbdFunctionBlock)
                {
                    var fb = this as FbdFunctionBlock;
                   
                }
                if (pou != null) //ke 870808
                    return pou; //ke 870808
                var pou1 = BlockDepository.Instance.GetBlock(manIdDevId, TypeName);
                if (pou1 == null && this is FbdFunctionBlock)
                {
                    var fb = this as FbdFunctionBlock;                    
                }
                return pou1 ?? pou;
            }
        }

        [Browsable(false)]
        public string ManIdDevId
        {
            get
            {
               if (manIdDevId != null)
                    return manIdDevId;
                
                return FunctionBlockDepository.DefaultManIdDevId;
            }
            set
            {
                manIdDevId = value;
                PouType = pouType;
            }
        }

        [Browsable(false)]
        public override string TypeName
        {
            get { return PouType; }
            set { PouType = value; }
        }

        [Browsable(false)]
        public abstract string PouType { get; set; }

       

        [Browsable(false)]
        [Editor(typeof (BlockTagEditor), typeof (UITypeEditor))]
        [Logical]
        [Variable]
        public bool TimeTrigger { get; set; }

        [Browsable(false)]
        [MultipleNotAllowedAttribute]
        public string NextBlockTag { get; set; }

        [Browsable(false)]
        public bool IsEditedByUser { get; set; }

        public bool GetIsEditedByUser()
        {
           
            return false;
        }

        [Browsable(true)]
        [Category("Type")]
        [DisplayName("TypeName")]
        public string DisplayTypeName
        {
            get
            {
                string res = TypeName;
                if (res.Length >= DataType.BRAND_NAME.Length && res.Substring(0, DataType.BRAND_NAME.Length) == DataType.BRAND_NAME)
                {
                    res = res.Remove(0, DataType.BRAND_NAME.Length);
                }
                while (res.StartsWith("_"))
                {
                    res = res.Substring(1, res.Length - 1);
                }
                return res;
            }
        }

        [Browsable(false)]
        public bool ENIVisible
        {
            get { return eniVisible; }
            set
            {
                eniVisible = value;
                if (GoFunctionFunctionBlockBase != null && GoFunctionFunctionBlockBase.ENI != null)
                {
                    GoFunctionFunctionBlockBase.ENI.Visible = value;
                   
                }
            }
        }

        [Browsable(false)]
        public bool ENOVisible
        {
            get { return enoVisible; }
            set
            {
                enoVisible = value;
                if (GoFunctionFunctionBlockBase != null && GoFunctionFunctionBlockBase.ENO != null)
                {
                    GoFunctionFunctionBlockBase.ENO.Visible = value;

                   
                }
            }
        }

        [Browsable(false)]
        public GoFunctionFunctionBlockBase GoFunctionFunctionBlockBase
        {
            get { return GoFbdElement as GoFunctionFunctionBlockBase; }
        }

        [Browsable(false)]
        public List<FbdInputPin> InputPins
        {
            get { return inputPins; }
        }

        
        [Browsable(false)]
        public Collection<FbdInputPin> NonEIInputPins
        {
            get
            {
                var res = new Collection<FbdInputPin>();
                foreach (FbdInputPin pin in inputPins)
                    if (pin.Name != "ENI")
                        res.Add(pin);
                return res;
            }
        }

        [Browsable(false)]
        public Collection<FbdOutputPin> NonEIOutputPins
        {
            get
            {
                var res = new Collection<FbdOutputPin>();
                foreach (FbdOutputPin pin in outputPins)
                    if (pin.Name != "ENO")
                        res.Add(pin);
                return res;
            }
        }

        [Browsable(false)]
        public List<FbdOutputPin> OutputPins
        {
            get { return outputPins; }
        }

        [Browsable(false)]
        public bool ContainsUnConnectedPins
        {
            get { return getContainsUnConnectedPins(); }
        }

        [Browsable(false)]
        public bool OutPutValid
        {
            get { return isOutputValid(); }
        }

        [Browsable(false)]
        public FBDPin ENI
        {
            get { return getPinByName("ENI"); }
        }

        [Browsable(false)]
        public FBDPin ENO
        {
            get { return getPinByName("ENO"); }
        }

        [DXS.PCE.HSENetwork.BrowsableDynamicProps.DynamicBrowsable("IsNotInCompositeInstance")]    
        public float PinSpacing
        {
            get { return pinSpacing; }
            set
            {
                if (value < 1 || value > 15)
                    return;
                pinSpacing = value;
                if (GoFunctionFunctionBlockBase != null)
                    GoFunctionFunctionBlockBase.CalculatePositions();
            }
        }

        [Browsable(false)]
        public List<FBDPin> Pins
        {
            get
            {
                var res = new List<FBDPin>();
                res.AddRange(inputPins.ToArray());
                res.AddRange(outputPins.ToArray());
                return res;
            }
        }

        [Browsable(false)]
        public string Code
        {
            get
            {
                if (Pou == null || !Pou.UserDefined)
                    return "";
                if (Pou.Body is BodyTextual)
                {
                    var bodyTextual = (BodyTextual) Pou.Body;
                    return bodyTextual.Text;
                }
                if (Pou.Body is BodyFbd)
                {
                    var bodyFbd = (BodyFbd) Pou.Body;
                    if (bodyFbd.FBD.Elements.Count > 15)
                        return "";
                    return bodyFbd.FBD.getCode();
                }
                return "";
            }
        }

        public string Hint
        {
            get
            {
                if (Pou == null)
                    return "";
                return Pou.ToolTipText;
            }
        }

        private int fbExecutionOrder = -1;
        [Browsable(false)]
        public int FBExecutionOrder
        {
            get
            {
                if (fbExecutionOrder < 0)
                    fbExecutionOrder = ExecutionOrderId;
                return fbExecutionOrder;
            }
            set
            {
                fbExecutionOrder = value;
            }
        }
        #region FFFBInstance

        [Browsable(false)]
        public uint RelativeIndex
        {
            get { return _relativeIndex; }
            set { _relativeIndex = value; }
        }

        [Browsable(false)]
        [ReadOnly(true)]
        public ushort Occurance { get; set; }

        #endregion

        [Browsable(false)]
        public virtual bool IsMultiple
        {
            get { return Pou != null ? Pou.InputPins.MultiVar != null : false; }
        }

        public override int IncommingLinkCount
        {
            get
            {
                var res = 0;
                foreach(FbdInputPin pin in InputPins )
                {
                    if (pin.InputLink != null)
                        res++;
                }
                return res;
            }
        }

        #endregion

        #region Methods

        [Browsable(false)]
        public override List<FbdLink> FbdInputLinks
        {
            get
            {
                var links = new List<FbdLink>();
                foreach (FbdInputPin pin in inputPins)
                {
                    if (pin.InputLink != null)
                        links.Add(pin.InputLink);
                }
                return links;
            }
        }

        [Browsable(false)]
        public override List<FbdLink> FbdLinks
        {
            get
            {
                var links = new List<FbdLink>();
                foreach (FbdInputPin pin in inputPins)
                {
                    if (pin.InputLink != null)
                        links.Add(pin.InputLink);
                }
                foreach (FbdOutputPin pin in outputPins)
                {
                    links.AddRange(pin.OutputLinks);
                }
                return links;
            }
        }

        [Browsable(false)]
        public abstract GoFunctionFunctionBlockBase RelatedGoFunctionFunctionBlock { get; }

        [Browsable(false)]
        public PouFarinehType PouFarinehType
        {
            get
            {
                if (ContainerFbd == null || ContainerFbd.BodyFBD == null || ContainerFbd.BodyFBD.PouBase==null)
                    return null;
                return ContainerFbd.BodyFBD.PouBase.PouFarinehType;
            }
        }

       


        [DynamicBrowsable("IsMultiple")]
        public abstract int Multiplicity { get; set; }

        [Browsable(false)]
        public string PouName
        {
            get { return TypeName; }
        }

        public abstract void SetType(string maniddevid, string newType, bool changeTag, bool forceUpdatePins = false, bool updatePinsOnly = false);


        public void SetType(string maniddevid, string newType, bool forceUpdatePins = false, bool updatePinsOnly = false)
        {
                SetType(maniddevid, newType, true,forceUpdatePins,updatePinsOnly);
        }

        public override bool HasInputLink()
        {
            foreach (FbdInputPin pin in InputPins)
                if (pin.HasInputLink())
                    return true;

            return false;
        }

        public override bool HasOutputLink()
        {
            foreach (FbdOutputPin pin in OutputPins)
                if (pin.HasOutputLink())
                    return true;

            return false;
        }

        public override List<FbdOutputPin> getConnectedLHSPins()
            
        {
            var result = new List<FbdOutputPin>();
            foreach (FbdInputPin pin in InputPins)
            {
                if (pin.ConnectedLHSFBDElement != null)
                {
                    result.Add(pin.ConnectedLHSPin);
                }
            }

            return result;
        }

        public override bool IsDependentTo(List<FBDElementBase> elemCollec)
        {
            try
            {
                foreach (FbdInputPin pin in InputPins)
                {
                    if (pin.HasInputLink() && elemCollec.Contains(pin.ConnectedLHSFBDElement))
                        return true;
                }

                return false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            try
            {
                var elemText = "";
                if (elem is FbdFunctionFunctionBlockBase)
                    elemText = (elem as FbdFunctionFunctionBlockBase).BlockTag;
                foreach (FbdInputPin pin in InputPins)
                {
                    var pn = this.BlockTag + "." + pin.Name;
                    var inLink = pin.HasInputLink();
                    if (pin.HasInputLink() && pin.ConnectedLHSBlock != null && pin.IsDependentTo(elem))
                        return true;
                }

                return false;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        public void ClearInputs()
        {
            InputPins.Clear();
        }

        public void ClearOutputs()
        {
            OutputPins.Clear();
        }

        public override void Detach()
        {
            if (ContainerFbd != null && ContainerFbd.BodyFBD != null && ContainerFbd.BodyFBD.PouBase != null && ContainerFbd.BodyFBD.PouBase.NameManager!=null)
                ContainerFbd.BodyFBD.PouBase.NameManager.RemoveElement(this);
            base.Detach();
        }

        public FBDPin AddInputPin(VariableBase pinProperty,int newindex=-1)
        {
            var pin = getPinByName(pinProperty.Name) as FbdInputPin;
            if (pin != null)
                return pin;
            pin = new FbdInputPin(ContainerFbd, this, pinProperty);
            if (newindex <0)
                InputPins.Add(pin);
            else
                InputPins.Insert(newindex, pin);
            return pin;
        }

        public FBDPin AddOutputPin(VariableBase pinProperty, int newindex = -1)
        {
            var pin = getPinByName(pinProperty.Name) as FbdOutputPin;
            if (pin != null)
                return pin;
            pin = new FbdOutputPin(ContainerFbd, this, pinProperty);
            if (newindex < 0)
                OutputPins.Add(pin);
            else
                OutputPins.Insert(newindex, pin);
            OutputPins[OutputPins.Count - 1].IsEvent = true;

            return pin;
        }

        public void AddInputEvent(VariableBase pinProperty)
        {
            new FbdInputPin(ContainerFbd, this, pinProperty) {IsEvent = true};
        }

        public void AddOutputEvent(VariableBase pinProperty)
        {
            new FbdOutputPin(ContainerFbd, this, pinProperty) {IsEvent = true};
        }

        public FBDPin getPinByName(string pinName)
        {
            try
            {
                foreach (var pin in InputPins)
                {
                    if (pin.Name.Equals(pinName))
                        return pin;
                }
                foreach (var pin in outputPins)
                {
                    if (pin.Name.Equals(pinName))
                        return pin;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public void getLinkingInPinNames(FbdFunctionFunctionBlockBase destElem, out List<string> sourcePinNames,
                                         out List<string> destBlockPinNames)
        {
            sourcePinNames = new List<string>();
            destBlockPinNames = new List<string>();
            foreach (FbdInputPin pin in InputPins)
                if (pin.ConnectedLHSBlock == destElem)
                {
                    destBlockPinNames.Add(pin.Name);
                    var sourcePin = pin.ConnectedLHSPin as FBDPin;
                    if (sourcePin != null)
                        sourcePinNames.Add(sourcePin.Name);
                }
        }

        public override void CopyTo(FbdElement destElem)
        {
            base.CopyTo(destElem);
            var dest = destElem as FbdFunctionFunctionBlockBase;
            dest.CopyRefrence = BlockTag;
            dest.pinSpacing = pinSpacing;
            dest.SetType(this.ManIdDevId,TypeName, true, false);
     //       dest.InputPins.Clear();
     //       foreach (FbdInputPin srcpin in InputPins)
     //       {
     //           try
     //           {
     //               var pin = new FbdInputPin(ParentFbd, this, srcpin.Name);
     //               if (srcpin.InputLink != null)
     //                   pin.InputLink = srcpin.InputLink.Clone(destElem.ParentFbd);

     //               //var srcConn = pin.InputLink.SourceConnection;
     //               if (dest.getPinByName(srcpin.Name) == null)
     //                   dest.inputPins.Add(pin);
     //           }
     //           catch (Exception e)
     //           {
     //               MainManager.WriteError(e);
     //           }
     //       }
     //       dest.OutputPins.Clear();
     //       foreach (FbdOutputPin srcpin in outputPins)
     //       {
     //           var pin = new FbdOutputPin(dest.ParentFbd, dest, srcpin.Variable.Name,srcpin.Variable.TypeName);
     //        //   srcpin.CopyTo(pin);
     ////           pin.OutputLinks= new List<FbdLink>();
     //           pin.OutputLinks.Clear();
     //           foreach(FbdLink fbdLink in srcpin.OutputLinks )
     //           {
     //               var lnk = fbdLink.Clone(destElem.ParentFbd);
     //               pin.OutputLinks.Add(lnk);
     //           }
     //           if (dest.getPinByName(srcpin.Name) == null)
     //               dest.OutputPins.Add(pin);
     //       }

     //       foreach (FbdInputPin pn in dest.InputPins)
     //       {
     //           pn.Container = dest; //ke860901
     //           //pn.ContainerFbd = dest.ContainerFbd;
     //           pn.Tag = "";
     //       }
     //       foreach (FbdOutputPin pn in dest.OutputPins)
     //       {
     //           pn.Container = dest;
     //           //pn.ContainerFbd = dest.ContainerFbd;
     //    //       pn.OutputLinks = new List<FbdLink>();
     //           pn.Tag = "";
     //       }

            #region FFFBInstance

            dest._relativeIndex = _relativeIndex;
            dest.Occurance = Occurance;

            #endregion

            dest.LocalId = LocalId;
        }

        public override void CopyTo(GoFbdElement goElement)
        {
            base.CopyTo(goElement);
            var dest = (FbdFunctionFunctionBlockBase) goElement.FbdElement;
            dest.CopyRefrence = BlockTag;
                  dest.Multiplicity = this.Multiplicity;
      //dest.TypeName = TypeName;
            //dest.BlockTag = ContainerFbd.GetNewBlockTag(DisplayName);
            foreach (FbdInputPin pin in dest.InputPins)
            {
                var goPin = dest.GoFunctionFunctionBlockBase.getPinViewByName(pin.Name);
                if (goPin == null)
                {
                    goPin = new GoFbdPin(RelatedGoFunctionFunctionBlock, pin, Direction.Left);
                }
                pin.GoFbdPin = goPin;
                var otherPin = this.getPinByName(goPin.Name);
                if (otherPin!=null)
                    pin.Negated = otherPin.Negated;
                }
            foreach (FbdOutputPin pin in dest.outputPins)
            {
                GoFbdPin goPin = dest.GoFunctionFunctionBlockBase.getPinViewByName(pin.Name);
                if (goPin == null)
                {
                    goPin = new GoFbdPin(RelatedGoFunctionFunctionBlock, pin, Direction.Left);
                }
                pin.Negated = this.getPinByName(goPin.Name).Negated;
                pin.GoFbdPin = goPin;
            }

        }

        public bool SetPinTag(string pPinName, string pTag)
        {
            foreach (FbdInputPin pin in InputPins)
                if (pin.Name.ToUpper() == pPinName.ToUpper())
                {
                    pin.Tag = pTag;
                    return true;
                }
            foreach (FbdOutputPin pin in OutputPins)
                if (pin.Name.ToUpper() == pPinName.ToUpper())
                {
                    pin.Tag = pTag;
                    return true;
                }

            return false;
        }

        private bool getContainsUnConnectedPins()
        {
            foreach (FbdInputPin pin in InputPins)
                if (!pin.HasInputLink())
                    return true;
            foreach (FbdOutputPin pin in OutputPins)
                if (!pin.HasInputLink())
                    return true;

            return false;
        }

        public string getOutgoingPinNameTo(FBDElementBase destElem)
        {
            foreach (FbdInputPin pin in InputPins)
            {
                if (pin.ConnectedRHSElements.IndexOf(destElem) >= 0)
                    return pin.Name;
            }

            return null;
        }

        private bool isOutputValid()
        {
            bool result = true;
            foreach (FbdInputPin pin in InputPins)
            {
                if (!pin.OutputValid)
                    result = false;
            }
            return result;
        }

        public override List<FbdInputPin> getRhsConnectedPins()
        {
            var result = new List<FbdInputPin>();
            foreach (FbdOutputPin pin in OutputPins)
            {
                try
                {
                    List<FbdInputPin> rhsElems = pin.getRhsConnectedPins();
                    foreach (var rhsElem in rhsElems)
                    {
                        result.Add(rhsElem);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }

            return result;
        }

        internal abstract void AddPinsDueToFunctionDeclaration();

        public bool LeftConnectedTo(FBDPin sourcePin, out string PinName)
        {
            PinName = "";
            try
            {
                foreach (FbdInputPin pin in InputPins)
                    if (pin.HasInputLink()
                        && pin.ConnectedLHSPin != null && // TODO: remove this line
                        pin.ConnectedLHSPin == sourcePin)
                    {
                        PinName = pin.Name;
                        return true;
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return false;
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
//            foreach (FBDPin pin in this.InOutPins)
//                if (pin.RHSConnected &&
//                    pin.ConnectedRHSBlocks.IndexOf(elem)>=0)
//                    return true;
//            foreach (FBDPin pin in this.OutputPins)
//                if (pin.RHSConnected &&
//                    pin.ConnectedRHSBlocks.IndexOf(elem) >= 0)
//                    return true;
            return false;
        }

        public bool IsTypeValidForCopy(out string errorMessage)
        {
            var res = IsTypeValid(false);
            if (Error)
                errorMessage = Errors[0].Description;
            else
                errorMessage = "";
            return res;
        }

        public bool IsTypeValid()
        {
            var res = IsTypeValid(true);
            return res;
        }

        private bool IsTypeValid(bool checkConnectedPins)
        {
            bool res = true;
            FBDElementBase errorSubject = null;
            string errorMessage = "";
            try
            {
                if ((!Pou.VariableInput && InputPins.Count != Pou.VariableManager.InputCount) ||
                    OutputPins.Count != Pou.VariableManager.OutputCount)
                {
                    //errorMessage = "IO Pins inconsistent: " + getPinDifference(Pou, this);
                    //return false;
                }

                if (Pou.VariableInput)
                {
                    if (this is FbdDeviceBlock)
                    {
                        var db = (FbdDeviceBlock) this;
                        if (db.InstanceVariableManager != null &&
                            db.InstanceVariableManager.InputVars.CollapsedVarCount !=
                            Pou.VariableManager.InputVars.CollapsedVarCount)
                        {
                            // TODO: Remove Comment
                            //ketemp870813       errorMessage = "IO Pins inconsistent: " + getPinDifference(Pou, this);//TODO:Remove Comment
                            //ketemp870813       return false;
                        }
                    }
                }
                if (Pou != null)
                {
                    if (Pou.UserDefined || Pou.BlockPouType == BlockPouTypeEnum.Standard1131Pou)
                        if ((Pou.ENI != null && getPinByName("ENI") == null) ||
                            (Pou.ENI == null && getPinByName("ENI") != null) ||
                            (Pou.ENO != null && getPinByName("ENO") == null) ||
                            (Pou.ENO == null && getPinByName("ENO") != null))
                        {
                            //errorMessage = "ENI/ENO pin not found ";
                            //return false;
                        }
                    if (checkConnectedPins)
                        foreach (FBDPin pin in Pins)
                            //     if (pin.HasInputLink())
                        {
                            try
                            {
                                var v = pin.Variable;
                                if (string.IsNullOrEmpty(pin.Name))
                                {
                                    errorMessage = "Block \"" + Description + "\": Invalid pin exists (Pin name is null)";
                                    errorSubject = pin;
                                    AddError(new FBDErrorElement(errorMessage, errorSubject)
                                    {
                                        ErrorWarningType = ErrorWarningTypeEnum.Error,
                                        Description = errorMessage
                                    });
                                    res = false;
                                }
                                if (v == null)
                                {
                                    errorMessage = "Block \"" + Description + "\": Pin variable \"" + pin.Name + "\" not found";
                                    errorSubject = pin;
                                    AddError(new FBDErrorElement(errorMessage, errorSubject)
                                    {
                                        ErrorWarningType = ErrorWarningTypeEnum.Error,
                                        Description = errorMessage
                                    });
                                    res = false;
                                    //break;
                                }
                                if (Pou.VariableInput && pin.Name.StartsWith("IN"))
                                    v = Pou.VariableManager.NonEIInputPins[0];
                                if (v!=null && pin.Name != "ENI" && pin.Name != "ENO" && v.VarClass == VariableClass.Input &&
                                    Pou.VariableInput)
                                {
                                    if (pin.Name.Length > 2 && pin.Name.Substring(0, 2).ToUpper() == "IN")
                                        continue;
                                }
                                var pinAcDt = pin.ActualStorage;
                                if ((!(TypeManager.Instance.IsSubType(pinAcDt, pin.TypicalStorageDatatype))))
                                {
                                    errorMessage = "Block \"" + Description + "\": Pin " + pin.Name + " assigned value (" + pin.ActualStorage +
                                                   ") invalid, (" +
                                                   pin.TypicalStorage + ") expectected";
                                    errorSubject = pin;
                                    AddError(new FBDErrorElement(errorMessage, errorSubject)
                                    {
                                        ErrorWarningType = ErrorWarningTypeEnum.Error,
                                        Description = errorMessage
                                    });
                                    res = false;
                                }
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                errorMessage = e.Message;
                return true;
            }
            return res;
        }

        [Browsable(false)]
        public virtual string Description
        {
            get { return TypeName; }
        }

        public abstract string BlockTag { get; set; }

        public override bool CheckForCopy()
        {
            var block = this;
            Error = false;
            string s;
            if (block.Pou == null || !block.IsTypeValidForCopy(out s))
                return false;
            if (Pou != null)
                foreach (var pin in inputPins)
                {
                    if (pin.InputLink == null || pin.InputLink.ConnectedLHSPin == null)
                    {
                        if (pin.Variable != null && pin.Variable.IsGenericParameter && !pin.Name.Equals("ENI"))
                            return false;

                        continue;
                    }

//                    if (!pin.CheckForCopy())
//                    {
//                        return false;
//                    }
                }

            return true;
        }

        public override bool Check()
        {
            var block = this;
            string errorMessage;
            Error = false;

            bool res = true;
       //     block.pou = null;
            if (block.Pou == null)
            {
                errorMessage = "Block \"" + block.Description + "\" Type invalid (POU was not found)";
                AddError(new FBDErrorElement(errorMessage, block)
                             {
                                 ErrorWarningType = ErrorWarningTypeEnum.Error,
                                 Description = errorMessage
                             });
                return false;
            }

            if (!block.IsTypeValid())
            {
               res = false;
            }


            //FbdFunctionFunctionBlockBase function = this;
            //if (ParentFbd.MultipleElementsConnectedTo(function))
            //{
            //    //function.ShouldUseTempVar = true;
            //    ////razavi
            //    //function.ResultVariableName = "_temp_fbdfuncVariable" + ParentFBD.getNewTempVarNo();

            //    //string msg = "Multiple Elements Connected To \"" + function.TypeName + "\" through ";

            //    //MainManager.WriteError(msg);
            //    //;
            //    ////						return false;
            //    //function.Error = true;
            //}
//            if (this is FBDFunction)
//            {
//            }
            if (Pou != null /*ke870812&& !Pou.UserDefined*/)
                foreach (var pin in inputPins)
                {
                    if (pin.InputLink == null || pin.InputLink.ConnectedLHSPin == null)
                    {
                        if (pin.Variable != null && pin.Variable.IsGenericParameter && !pin.Name.Equals("ENI"))
                        {
                            Error = true;
                            AddError(new FBDErrorElement(pin.Name + " Must Be Connected", pin));
                            res = false;
                        }
                        continue;
                    }

                    var lhsType = pin.ActualStorage;
                    string errMsg;
                    if (!pin.Check(out errMsg))
                    {
                        Error = true;
                        if (lhsType != null)
                        {
                            AddError(new FBDErrorElement(errMsg, pin));
                        }
                        res = false;
                    }
                }
            Error = !res;
            return res;
        }

        public abstract void AddFbToVariableManager(VariableManager pVariableManager);

        #endregion

        #region ProgrammingToolsElement Overrided Methods

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            IsActive = true;
            if (DebuggerDesignEngine.Instance.IsAttached && false)
                OpenEditor(fbInstance.RelatedVariable);
        }

        public override void HitInactive()
        {
            IsInactive = true;
        }

        public override void RemoveActive_Inacitve()
        {
            IsActive = false;
            IsInactive = false;
        }

        private IUndoRedoAction CreateUndoRedoAction(FBDActions action, FBDPin pin,
                                                     string previousName)
        {
            switch (action)
            {
                case FBDActions.AddedPin:
                    return
                        new FBDPinAddAction(this, pin, pin.ParentFbd);

                case FBDActions.RemovedPin:
                    return new FBDPinRemoveAction(this, pin, pin.ParentFbd);

                case FBDActions.RenamedPin:
                    return
                        new FBDPinRenameAction(this, pin, previousName);

                default:
                    return null;
            }
        }


        public override void ApplyRenameVariable(string oldVarName, string NewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
            foreach (FBDPin pin in Pins)
                if (pin.Name.ToLower().Trim() == oldVarName.ToLower().Trim())
                {
                    if (getPinByName(NewVarName) != null)
                    {
                        inputPins.Remove(getPinByName(NewVarName) as FbdInputPin);
                        outputPins.Remove(getPinByName(NewVarName) as FbdOutputPin);
                    }
                    pin.Name = NewVarName;
                    IUndoRedoAction newAction = CreateUndoRedoAction(FBDActions.RenamedPin, pin, oldVarName);
                    if (pin is FbdOutputPin)
                    {
                        var outPin = pin as FbdOutputPin;
                        foreach (FbdLink fbdLink in outPin.OutputLinks)
                        {
                            fbdLink.FormalParameter = NewVarName;
                        }
                    }
                    if (compAction != null)
                        compAction.AddAction(newAction);
                }
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
            FBDPin pin = getPinByName(varName);
            if (pin == null)
                return;

            ApplyRemovePin(pin);
            if (pin is FbdInputPin)
                InputPins.Remove(pin as FbdInputPin);
            else
                OutputPins.Remove(pin as FbdOutputPin);
            IUndoRedoAction newAction = CreateUndoRedoAction(FBDActions.RemovedPin, pin, null);
            if (compAction != null)
                compAction.AddAction(newAction);
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
            var v = Pou.VariableManager.FindVariable(varName);
            if (v == null)
                return;
            FBDPin newPin;

            if (!(v.VarClass == VariableClass.Input || v.VarClass == VariableClass.Output))
                return;
            switch (v.VarClass)
            {
                case VariableClass.Input:
                    newPin = AddInputPin(v);
                    break;
                default:
                    newPin = AddOutputPin(v);
                    break;
            }
            if (v.VarClass == VariableClass.Input || v.VarClass == VariableClass.Output)
                ApplyAddPin(newPin);
            var newAction = CreateUndoRedoAction(FBDActions.AddedPin, newPin, null);
            if (compAction != null)
                compAction.AddAction(newAction);
        }

        #endregion

        public override void PreDispose()
        {
            base.PreDispose();
            foreach (FBDPin pin in Pins)
            {
                pin.PreDispose();
            }
        }

        protected void ApplyAddPin(FBDPin pin)
        {
            if (RelatedGoFunctionFunctionBlock == null)
                return;
            var goPin = new GoFbdPin(RelatedGoFunctionFunctionBlock, pin);
            if (pin is FbdInputPin)
            {
                if (getPinByName(pin.Name) == null)
                    InputPins.Add(pin as FbdInputPin);
                if (GoFunctionFunctionBlockBase != null)
                    GoFunctionFunctionBlockBase.InputViews.Add(goPin);
            }
            else if (pin is FbdOutputPin)
            {
                if (getPinByName(pin.Name) == null)
                    OutputPins.Add(pin as FbdOutputPin);
                if (GoFunctionFunctionBlockBase != null)
                    GoFunctionFunctionBlockBase.OutputViews.Add(goPin);
            }
            else return;
            if (GoFunctionFunctionBlockBase != null)
            {
                var loc = GoFunctionFunctionBlockBase.Location;
                GoFunctionFunctionBlockBase.Add(goPin);
                GoFunctionFunctionBlockBase.Location = loc;
                GoFunctionFunctionBlockBase.CalcPos();
            }
        }

        protected void ApplyRemovePin(FBDPin pin)
        {
            if (RelatedGoFunctionFunctionBlock == null)
                return;
            GoFbdPin gopin = RelatedGoFunctionFunctionBlock.getPinViewByName(pin.Name);
            if (pin is FbdInputPin)
            {
                GoFunctionFunctionBlockBase.InputViews.Remove(gopin);
            }
            else if (pin is FbdOutputPin)
            {
                GoFunctionFunctionBlockBase.OutputViews.Remove(gopin);
            }
            else return;

            PointF loc = GoFunctionFunctionBlockBase.Location;
            GoFunctionFunctionBlockBase.Remove(gopin);
            GoFunctionFunctionBlockBase.Location = loc;
            GoFunctionFunctionBlockBase.CalculatePositions();
        }

        [Browsable(false)]
        public override List<ConnectedLink> Links
        {
            get
            {
                var result = new List<ConnectedLink>();
                foreach (FBDPin pin in Pins)
                    if (pin.ConnectedLHSPin != null)
                    {
                        var dest = pin.ConnectedLHSPin;
                        if (dest.Container != null)
                        {
                            if (dest.Container is FBDExpression)
                            {
                                result.Add(new ConnectedLink(
                                               dest.Container.Name,
                                               dest.Container.GetType().Name,
                                               BlockTag + "." + pin.Name,
                                               GetType().Name + "<" + DisplayTypeName + ">"
                                               ));
                            }
                            else
                                result.Add(new ConnectedLink(
                                               dest.ContainerBlock.BlockTag + "." + dest.Name,
                                               dest.Container.GetType().Name + "<" + dest.ContainerBlock.DisplayTypeName +
                                               ">",
                                               BlockTag + "." + pin.Name,
                                               GetType().Name + "<" + DisplayTypeName + ">"
                                               ));
                        }
                    }
                return result;
            }
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            var result = new List<SearchedProjectItem>();
            if (arg == SearchArg.Pin || arg == SearchArg.All)
            {
                VariableClass vClass = devClass == null ? BaseTypes.StringToVariableClass(devClass) : VariableClass.None;
                if (Pou == null)
                {
                    MainManager.WriteError("POU for " + this.TypeName + " was not found!");
                    return result;
                }
                var vc = vClass != VariableClass.None
                             ? Pou.VariableManager.GetVariablesList(vClass, "")
                             : Pou.VariableManager.GetAllVariables();

                if (vc != null)
                {
                    foreach (FBDPin pin in Pins)
                    {
                        var var = pin.Variable;
                        if (SearchUtil.varNameMatched(var, txt) && SearchUtil.varTypeMatched(var, type))
                            result.Add(new SearchedPinItem(var, this, relatedNode));
                    }
//                    foreach (VariableBase var in vc)
//                        if (SearchUtil.varNameMatched(var, txt) && SearchUtil.varTypeMatched(var, type))
//                            result.Add(new SearchedPinItem(var, this, relatedNode));
                }
            }
            if (arg == SearchArg.Tag || arg == SearchArg.All)
            {
                if (SearchUtil.tagNameMatched(this, txt) &&
                    SearchUtil.deviceNameMatched(this, devClass) &&
                    SearchUtil.typeNameMatched(this, type))
                    result.Add(new SearchedBlockInstanceItem(this, relatedNode));
            }
            return result;
        }

//        public void MarkAsBuilt()
//        {
//            IEditor editor = GetRelatedEditor();
//            if (editor != null)
//                editor.UndoManager.MarkAsBuilt();
//        }

        public IEditor GetRelatedEditor()
        {
            if (Pou.Body == null)
                return null;
            var page = Pou.Body.GetPage();
            if (page == null)
                return null;
            return page.Editor;
        }

        public bool VariableModified()
        {
            IEditor editor = GetRelatedEditor();
            if (editor == null || Pou == null || Pou.Body == null)
                return false;
            MetaActionList list = UndoRedoCommandManager.Instance.GetList(Pou.Body);
            return editor.UndoManager.ContainsActionOfType(ActionType.variableAction)
                   || (list != null && !list.CheckIsSaved());
        }

        public void UpdateBlockIOPinsDueToVars(VarCollection Vars)
        {
            if (!Pou.VariableInput)
                return;

            foreach (Variable variable in Vars)
            {
                var pin = getPinByName(variable.DisplayName);
                try
                {
                    GoFBPinCollection pinCollection = null;
                    if (GoFunctionFunctionBlockBase != null)
                        pinCollection = Vars.VariableClass == VariableClass.Input
                                            ? GoFunctionFunctionBlockBase.InputViews
                                            : GoFunctionFunctionBlockBase.OutputViews;
                    if (pin == null)
                    {
                        if (Vars.VariableClass == VariableClass.Input)
                        {
                            pin = new FbdInputPin(ParentFbd, this, variable.Name);
                            InputPins.Add((FbdInputPin) pin);
                        }
                        else
                        {
                            pin = new FbdOutputPin(ParentFbd, this, variable.Name, variable.TypeName);
                            OutputPins.Add((FbdOutputPin) pin);
                        }
                    }
                    if (RelatedGoFunctionFunctionBlock != null && pinCollection != null &&
                        pinCollection[pin.Name] == null)
                        ApplyAddPin(pin);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            var pins = new List<FBDPin>();
            try
            {
                if (Vars.VariableClass == VariableClass.Input)
                    pins.AddRange(InputPins.ToArray());
                else
                    pins.AddRange(OutputPins.ToArray());

                foreach (var inputPin in pins)
                    if (Vars.GetVar(inputPin.Name) == null)
                        RemoveMultiplePin(inputPin.Name);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RemoveMultiplePin(string PinName)
        {
            if (!Pou.VariableInput)
                return;
            var removable = getPinByName(PinName);

            ApplyRemovePin(PinName, removable);
        }

        private void ApplyRemovePin(string PinName, FBDPin removable)
        {
            if (removable == null)
                return;
            try
            {
                GoFBPinCollection pinView = null;
                if (removable is FbdInputPin)
                {
                    InputPins.Remove((FbdInputPin) removable);
                    if (GoFunctionFunctionBlockBase != null)
                        pinView = GoFunctionFunctionBlockBase.InputViews;
                }
                else
                {
                    OutputPins.Remove((FbdOutputPin) removable);
                    if (GoFunctionFunctionBlockBase != null)
                        pinView = GoFunctionFunctionBlockBase.OutputViews;
                }
                if (GoFunctionFunctionBlockBase != null && pinView != null)
                {
                    GoFunctionFunctionBlockBase.Remove(pinView[PinName]);
                    pinView.Remove(PinName);
                    GoFunctionFunctionBlockBase.CalcPos();
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal void SetIOPinMultipleCount(Variable multipleVar)
        {
            multipleVar.VarCollection.UpdateMultipleVarInstaneCount(multipleVar.Multiplicity);
            UpdateBlockIOPinsDueToVars(multipleVar.VarCollection);
        }

        protected virtual void DoAfterTagChanged()
        {
        }

        [Browsable(false)]
        public abstract FbdDeviceBlock ContainingDeviceBlock { get; }

        public bool IsVariableConnectedViaLinks(string variableName)
        {
            var pin = getPinByName(variableName);
            if (pin == null)
                return false;
            if (pin is FbdInputPin)
            {
                var inPin = (FbdInputPin) pin;
                if (inPin.InputLink == null || inPin.InputLink.ConnectedLHSPin == null)
                    return false;
                //Then it means that inPin.InputLink != null && inPin.InputLink.ConnectedLHSPin != null
                if (inPin.InputLink.ConnectedLHSBlock is FBDInputExpression &&
                    ((FBDInputExpression) inPin.InputLink.ConnectedLHSBlock).ResultExpression is
                    Builder.Parser.ParseElements.Constant)
                    return false; // Constant Input expression pins should be written 
                return true;
            }
            if (pin is FbdOutputPin)
            {
                var outputPin = (FbdOutputPin) pin;
                return outputPin.OutputLinks.Count > 0 && outputPin.OutputLinks[0].DestinationConnection != null &&
                       outputPin.OutputLinks[0].DestinationConnection != null;
            }
            return false;
        }

        public override DataType GetVariableTypicalStorage(string varName)
        {
            if (Pou != null)
            {
                var relatedVar = Pou.VariableManager.FindVariable(varName);
                if (relatedVar == null && Pou.VariableManager.MultipleVar != null &&
                    Pou.VariableManager.MultipleVar.IsMultipleOf(varName))
                    relatedVar = Pou.VariableManager.MultipleVar;
                if (relatedVar != null)
                    return relatedVar.Type.SourceDT;
            }
            return base.GetVariableTypicalStorage(varName);
        }

        public void ShowPin(string pinName)
        {

            if (ContainerFbd==null||!ContainerFbd.Elements.Contains(this))
                return;
            if (RelatedGoFunctionFunctionBlock != null)
            {
                GoFunctionFunctionBlockBase goFunctionBlock = RelatedGoFunctionFunctionBlock;
                goFunctionBlock.GoFbdEditor.Selection.Clear();
                GoFbdPin thisPin = goFunctionBlock.getPinViewByName(pinName);
                PointF location;
                SizeF size;
                if (thisPin != null)
                {
                    goFunctionBlock.GoFbdEditor.Selection.Add(thisPin);
                    location = thisPin.Location;
                    size = thisPin.Size;
                }
                else
                {
                    goFunctionBlock.GoFbdEditor.Selection.Add(goFunctionBlock);
                    location = goFunctionBlock.Location;
                    size = goFunctionBlock.Size;
                }
                goFunctionBlock.GoFbdEditor.Focus();
                goFunctionBlock.GoFbdEditor.ScrollRectangleToVisible(new RectangleF(location, size));
            }

        }

        protected virtual void AddBasicAttributes(XmlDocument doc, XmlElement newNode)
        {
            XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
            XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
            XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
            XmlHandler.AddAttribute(doc, newNode, "typeName", TypeName);
            XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());
            XmlHandler.AddAttribute(doc, newNode, "fbexecutionOrderId", ExecutionOrderId.ToString());
            XmlHandler.AddAttribute(doc, newNode, "pinSpacing", PinSpacing.ToString());
            XmlHandler.AddAttribute(doc, newNode, "documentation", Documentation);
            XmlHandler.AddAttribute(doc, newNode, "multiplicity", Multiplicity.ToString());

        }
        protected virtual void LoadBasicAttributes(XmlNode blockNode)
        {
            try
            {
                var localIdAttr = blockNode.Attributes.GetNamedItem("localId");
                if (localIdAttr!=null)
                    LocalId = int.Parse(localIdAttr.Value);

                var widthAttr = blockNode.Attributes.GetNamedItem("width");
                if (widthAttr != null)
                    Width = float.Parse(widthAttr.Value);

                var heightAttr = blockNode.Attributes.GetNamedItem("height");            
                if (heightAttr != null)
                    Height = float.Parse(heightAttr.Value);

                var typeNameAttr = blockNode.Attributes.GetNamedItem("typeName");
                if (typeNameAttr != null)
                    TypeName = typeNameAttr.Value;

                var executionOrderIdAttr = blockNode.Attributes.GetNamedItem("executionOrderId");
                if (executionOrderIdAttr != null)
                    ExecutionOrderId = int.Parse(executionOrderIdAttr.Value);

                var fbexecutionOrderIdAttr = blockNode.Attributes.GetNamedItem("fbexecutionOrderId");
                if (fbexecutionOrderIdAttr != null)
                    FBExecutionOrder = int.Parse(fbexecutionOrderIdAttr.Value);

                var pinSpacingAttr = blockNode.Attributes.GetNamedItem("pinSpacing");
                if (pinSpacingAttr != null)
                    PinSpacing = float.Parse(pinSpacingAttr.Value);

                var documentationAttr = blockNode.Attributes.GetNamedItem("documentation");
                if (documentationAttr != null)
                    Documentation = documentationAttr.Value;

                var multiplicityAttr = blockNode.Attributes.GetNamedItem("multiplicity");
                if (multiplicityAttr != null)
                    Multiplicity = int.Parse(multiplicityAttr.Value);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public override void ShowSelf()
        {
            try
            {
                var relatedNode = ParentBody.PouBase.PouFarinehType.Node;
                if (ContainerFbd == null || !ContainerFbd.Elements.Contains(this))
                    return;
                MainManager.Instance.OpenNodeInEditor(relatedNode);
                GoFbdEditorBase editorBase = RelatedGoFunctionFunctionBlock.GoFbdEditor;
                editorBase.ShowBlock(this);
            }
            catch {return;}
        }
    }

    public class BlockTagEditor : UITypeEditor
    {
        public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
        {
            var fb = context.Instance as FbdDeviceBlock;
            var strVal = value as string;
            if (fb != null)
                if (strVal != null && value != null && strVal.ToLower().Trim() != fb.BlockTag.ToLower().Trim() &&
                    fb.ContainerFbd.VariableManager.FindVariable(strVal) != null)
                {
                    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER                    
                    BlockDepository.PropagateRenameVariableToBlocks(fb.TypeName, fb.BlockTag, (string) value, null);
                    fb.BlockTag = (string) value;
                }

            return value;
        }

        public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.None;
        }
    }


    public class FbdExecutionOrderSortManager
    {
        private static TwoProgressBarManager _progressManager;
        public static TwoProgressBarManager ProgressManager
        {
            get
            {
                if (_progressManager == null)
                {
                    _progressManager = new TwoProgressBarManager();
                    _progressManager.GetProgressInstanceAndShowIt("Sorting Function Blocks...", false);
                }
                return _progressManager;
            }
        }

        private static void SetProgressManagerToNull()
        {
            if (_progressManager != null)
                _progressManager.Close();
            _progressManager = null;
        }

        #region SortingMethods

        private static List<List<FbdFunctionFunctionBlockBase>> FindDeviceClusters(List<FbdFunctionFunctionBlockBase> fbdFunctionBlocks)
        {
            var clusters = new List<List<FbdFunctionFunctionBlockBase>>();
            try
            {
                var startBlocks = new List<FbdFunctionFunctionBlockBase>();
                var midBlocks = new List<FbdFunctionFunctionBlockBase>();
                var endBlocks = new List<FbdFunctionFunctionBlockBase>();
                var otherBlocks = new List<FbdFunctionFunctionBlockBase>();
                var insertedBlocks = new List<FbdFunctionFunctionBlockBase>();
                var allBlocks = new List<FbdFunctionFunctionBlockBase>();
                GetStartMindAndEndFunctionBlocks(fbdFunctionBlocks, startBlocks, midBlocks, endBlocks, otherBlocks);
                allBlocks.AddRange(startBlocks);
                allBlocks.AddRange(midBlocks);
                allBlocks.AddRange(endBlocks);
                allBlocks.AddRange(otherBlocks);                
                ProgressManager.SetSubProgress(allBlocks.Count);
                ProgressManager.SubTaskName = "Find Clusters...";
                foreach (FbdFunctionFunctionBlockBase block in allBlocks)
                {                    
                    ProgressManager.SubTaskValue++;
                    if (insertedBlocks.Contains(block))
                        continue;
                    var newCluster = FindBlockCluster(block);
                    InsertCluster(insertedBlocks, clusters, newCluster);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("Find DeviceClusters:", e);
            }
            return clusters;
        }

        private static void InsertCluster(List<FbdFunctionFunctionBlockBase> insertedBlocks, List<List<FbdFunctionFunctionBlockBase>> clusters,
                                   List<FbdFunctionFunctionBlockBase> newCluster)
        {
            var currentCluster = new List<List<FbdFunctionFunctionBlockBase>>();
            foreach (List<FbdFunctionFunctionBlockBase> cluster in clusters)
            {

                var t = cluster.Intersect(newCluster);
                if (t.Count() > 0)
                {
                    currentCluster.Add(cluster);

                }
            }
            if (currentCluster.Count > 0)
            {
                var copyCurrentCluster = new List<FbdFunctionFunctionBlockBase>();
                foreach (List<FbdFunctionFunctionBlockBase> list in currentCluster)
                {
                    clusters.Remove(list);
                    copyCurrentCluster.AddRange(list);
                }
                var tempCluster = new List<FbdFunctionFunctionBlockBase>();
                tempCluster.AddRange(copyCurrentCluster);
                var mustAddItems = newCluster.Except(tempCluster);
                copyCurrentCluster.AddRange(mustAddItems);
                insertedBlocks.AddRange(mustAddItems);
                clusters.Add(copyCurrentCluster);
            }
            else
            {
                insertedBlocks.AddRange(newCluster);
                clusters.Add(newCluster);
            }
        }

        private static List<FbdFunctionFunctionBlockBase> FindBlockCluster(FbdFunctionFunctionBlockBase fbdFunctionBlock)
        {
            var blockCluster = new List<FbdFunctionFunctionBlockBase>();
            RecursiveFindBlockClusters(fbdFunctionBlock, blockCluster);
            return blockCluster;
        }

        private static void RecursiveFindBlockClusters(FbdFunctionFunctionBlockBase fbdFunctionBlock, List<FbdFunctionFunctionBlockBase> blockCluster)
        {
            blockCluster.Add(fbdFunctionBlock);
            foreach (var block in fbdFunctionBlock.ConnectedRHSBlocks)
            {
                if (!(block is FbdFunctionFunctionBlockBase))
                    continue;
                var functionBlock = (FbdFunctionFunctionBlockBase)block;
                if (blockCluster.Contains(functionBlock))
                    continue;
                RecursiveFindBlockClusters(functionBlock, blockCluster);
            }
            foreach (var block in fbdFunctionBlock.ConnectedLHSBlocks)
            {
                if (!(block is FbdFunctionFunctionBlockBase))
                    continue;
                var functionBlock = (FbdFunctionFunctionBlockBase)block;
                if (blockCluster.Contains(functionBlock))
                    continue;
                RecursiveFindBlockClusters(functionBlock, blockCluster);
            }
            foreach (FbdInputPin inputPin in fbdFunctionBlock.InputPins)
            {
                if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                    inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                {
                    var functionBlock = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                    if (blockCluster.Contains(functionBlock))
                        continue;
                    RecursiveFindBlockClusters(functionBlock, blockCluster);
                }
            }
            foreach (FbdOutputPin outputPins in fbdFunctionBlock.OutputPins)
            {
                foreach (FbdInputPin inputPin in outputPins.ConnectedRHSPins)
                {
                    if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                        inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                    {
                        var functionBlock = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                        if (blockCluster.Contains(functionBlock))
                            continue;
                        RecursiveFindBlockClusters(functionBlock, blockCluster);
                    }
                }
       

            }
        }
        private static List<FbdFunctionFunctionBlockBase> SortBfsFunctionBlocksCluster(List<FbdFunctionFunctionBlockBase> allDevicefbdFunctionBlocks, string deviceTag)
        {
            var startBlocks = new List<FbdFunctionFunctionBlockBase>();
            var midBlocks = new List<FbdFunctionFunctionBlockBase>();
            var endBlocks = new List<FbdFunctionFunctionBlockBase>();
            var otherBlocks = new List<FbdFunctionFunctionBlockBase>();
            var fbdFunctionBlocks = new List<FbdFunctionFunctionBlockBase>();
            if(string.IsNullOrEmpty(deviceTag))
                fbdFunctionBlocks.AddRange(allDevicefbdFunctionBlocks);
            else
                foreach (FbdFunctionFunctionBlockBase functionBlock in allDevicefbdFunctionBlocks)
                {
                    var deviceBlock = functionBlock as FbdDeviceBlock;
                    if (deviceBlock != null && deviceBlock.DeployedOnDevice == null)
                        continue;
                    if (deviceBlock != null && deviceBlock.DeployedOnDevice != null &&
                        deviceBlock.DeployedOnDevice.DeviceTag != deviceTag)
                        continue;
                    fbdFunctionBlocks.Add(functionBlock);
                }
         


            GetStartMindAndEndFunctionBlocks(fbdFunctionBlocks, startBlocks,  midBlocks, endBlocks, otherBlocks);
            var sortedFunctionBlocks = new List<FbdFunctionFunctionBlockBase>();
            sortedFunctionBlocks.AddRange(startBlocks);
            if (sortedFunctionBlocks.Count == 0 && midBlocks.Count > 0)
                sortedFunctionBlocks.Add(midBlocks[0]);
            if (sortedFunctionBlocks.Count == 0 && endBlocks.Count > 0)
                sortedFunctionBlocks.Add(endBlocks[0]);
            if (sortedFunctionBlocks.Count == 0 && otherBlocks.Count > 0)
                sortedFunctionBlocks.Add(otherBlocks[0]);
            
            ProgressManager.SetSubProgress(fbdFunctionBlocks.Count);
            ProgressManager.SubTaskName = "Sort Function Blocks..."; 
            while (sortedFunctionBlocks.Count < fbdFunctionBlocks.Count)
            {
                ProgressManager.SubTaskValue = sortedFunctionBlocks.Count;
                var temp = new List<FbdFunctionFunctionBlockBase>();
                temp.Clear();
                foreach (FbdFunctionFunctionBlockBase sortFunctionBlocks in sortedFunctionBlocks)
                {
                    foreach (var block in sortFunctionBlocks.ConnectedRHSBlocks)
                    {
                        if (!(block is FbdFunctionFunctionBlockBase))
                            continue;
                        var functionBlock = (FbdFunctionFunctionBlockBase)block;
                        if (!sortedFunctionBlocks.Contains(functionBlock) && !temp.Contains(functionBlock))
                        {
                            var beforBlocks = FindAllBeforeBlocksWithoutLoops(functionBlock, sortedFunctionBlocks, deviceTag);                            
                            foreach (FbdFunctionFunctionBlockBase list in beforBlocks)
                            {
                                if (!temp.Contains(list) && !sortedFunctionBlocks.Contains(list))
                                {
                                    AddToTempList(deviceTag, temp, list);
                                }
                            }
                            AddToTempList(deviceTag, temp, functionBlock);

                            //var deviceFunctionBlock = functionBlock as FbdDeviceBlock;
                            //if (deviceFunctionBlock != null && deviceFunctionBlock.DeployedOnDevice != null &&
                            //    deviceFunctionBlock.DeployedOnDevice.DeviceTag == deviceTag)
                            //    temp.Add(functionBlock);
                        }
                    }
                }
                foreach (FbdFunctionFunctionBlockBase functionBlock in fbdFunctionBlocks)
                {
                    if (sortedFunctionBlocks.Contains(functionBlock))
                        continue;
                    foreach (FbdInputPin inputPin in functionBlock.InputPins)
                    {
                        //if (inputPin.BlockRefrencePin != null && inputPin.BlockRefrencePin.ContainerBlock is FbdFunctionFunctionBlockBase)
                        if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                            inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                        {
                            var currentFbd = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                            if (sortedFunctionBlocks.Contains(currentFbd) &&
                                !sortedFunctionBlocks.Contains(functionBlock) && !temp.Contains(functionBlock))
                            {
                                var beforBlocks = FindAllBeforeBlocksWithoutLoops(functionBlock, sortedFunctionBlocks, deviceTag);
                                foreach (FbdFunctionFunctionBlockBase list in beforBlocks)
                                {
                                    if (!temp.Contains(list) && !sortedFunctionBlocks.Contains(list))
                                    {
                                        AddToTempList(deviceTag, temp, list);
                                        //var deviceBlock = list as FbdDeviceBlock;
                                        //if (deviceBlock != null && deviceBlock.DeployedOnDevice != null &&
                                        //    deviceBlock.DeployedOnDevice.DeviceTag != deviceTag)
                                        //    temp.Add(list);
                                    }
                                }

                                AddToTempList(deviceTag, temp, functionBlock);
                                //var deviceFunctionBlock = functionBlock as FbdDeviceBlock;
                                //if (deviceFunctionBlock != null && deviceFunctionBlock.DeployedOnDevice != null &&
                                //    deviceFunctionBlock.DeployedOnDevice.DeviceTag == deviceTag)
                                //    temp.Add(functionBlock);
                            }
                        }
                    }
                }

                if (temp.Count == 0)
                {
                    var forceBreak = true;
                    foreach (FbdFunctionFunctionBlockBase functionBlock in fbdFunctionBlocks)
                    {
                        if (!sortedFunctionBlocks.Contains(functionBlock))
                        {
                            sortedFunctionBlocks.Add(functionBlock);
                            forceBreak = false;
                            break;
                        }                     
                    }
                    if(forceBreak)
                        break;
                }
                sortedFunctionBlocks.AddRange(temp);
            }         
            return sortedFunctionBlocks;
        }

        private static void GetStartMindAndEndFunctionBlocks(List<FbdFunctionFunctionBlockBase> fbdFunctionBlocks, List<FbdFunctionFunctionBlockBase> startBlocks, List<FbdFunctionFunctionBlockBase> midBlocks,
                                                             List<FbdFunctionFunctionBlockBase> endBlocks, List<FbdFunctionFunctionBlockBase> otherBlocks)
        {
            foreach (FbdFunctionFunctionBlockBase functionBlock in fbdFunctionBlocks)
            {
                if (((functionBlock is FbdFunctionBlock) &&
                     ((FbdFunctionBlock) functionBlock).IOBlockType == IOBlockType.InputBlock) ||
                    functionBlock.ConnectedLHSBlocks.Count == 0)
                    startBlocks.Add(functionBlock);
                else if (((functionBlock is FbdFunctionBlock) &&
                          ((FbdFunctionBlock) functionBlock).IOBlockType == IOBlockType.OutputBlock) ||
                         functionBlock.ConnectedRHSBlocks.Count == 0)
                    endBlocks.Add(functionBlock);
                else if (functionBlock.ConnectedRHSBlocks.Count > 0 && functionBlock.ConnectedLHSBlocks.Count > 0)
                {
                    bool isMidBlock = true;
                    var count = 0;
                    foreach (FbdInputPin pin in functionBlock.InputPins)
                    {
                        if (pin != null && pin.ConnectedLHSPin != null && pin.ConnectedLHSPin.BlockRefrencePin != null &&
                            !(pin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase))
                        {
                            count++;
                        }
                    }
                    if (count == functionBlock.ConnectedLHSBlocks.Count)
                    {
                        startBlocks.Add(functionBlock);
                        isMidBlock = false;
                    }
                    if (isMidBlock)
                        midBlocks.Add(functionBlock);
                }
                else
                    otherBlocks.Add(functionBlock);
            }
        }

        private static void AddToTempList(string deviceTag, List<FbdFunctionFunctionBlockBase> temp, FbdFunctionFunctionBlockBase currentFb)
        {
            var deviceBlock = currentFb as FbdDeviceBlock;
           // var fbdBlock = currentFb as FBDFunction;
            if (deviceBlock != null && deviceBlock.DeployedOnDevice != null &&
                deviceBlock.DeployedOnDevice.DeviceTag == deviceTag)
                temp.Add(currentFb);
            else if (deviceBlock == null && currentFb != null && string.IsNullOrEmpty(deviceTag))
                temp.Add(currentFb);
        }

        private static List<FbdFunctionFunctionBlockBase> SortDfsFunctionBlocksCluster(List<FbdFunctionFunctionBlockBase> allDevicefbdFunctionBlocks, string deviceTag)
        {
            var sortedFunctionBlocks = new List<FbdFunctionFunctionBlockBase>();
            var startBlocks = new List<FbdFunctionFunctionBlockBase>();
            var midBlocks = new List<FbdFunctionFunctionBlockBase>();
            var endBlocks = new List<FbdFunctionFunctionBlockBase>();
            var otherBlocks = new List<FbdFunctionFunctionBlockBase>();
            var inserted = new List<FbdFunctionFunctionBlockBase>();
            var allBlocks = new List<FbdFunctionFunctionBlockBase>();
            var fbdFunctionBlocks = new List<FbdFunctionFunctionBlockBase>();

            if (string.IsNullOrEmpty(deviceTag))
                fbdFunctionBlocks.AddRange(allDevicefbdFunctionBlocks);
            else
                foreach (FbdFunctionFunctionBlockBase functionBlock in allDevicefbdFunctionBlocks)
                {
                    var deviceBlock = functionBlock as FbdDeviceBlock;
                    if (deviceBlock != null && deviceBlock.DeployedOnDevice == null)
                        continue;
                    if (deviceBlock != null && deviceBlock.DeployedOnDevice != null &&
                        deviceBlock.DeployedOnDevice.DeviceTag != deviceTag)
                        continue;
                    fbdFunctionBlocks.Add(functionBlock);
                }



            GetStartMindAndEndFunctionBlocks(fbdFunctionBlocks, startBlocks, midBlocks, endBlocks, otherBlocks);
    
            allBlocks.AddRange(startBlocks);
            allBlocks.AddRange(midBlocks);
            allBlocks.AddRange(endBlocks);
            allBlocks.AddRange(otherBlocks);

            foreach (FbdFunctionFunctionBlockBase block in allBlocks)
            {
                if (sortedFunctionBlocks.Contains(block))
                    continue;
                RecuesiveDfsSort(block, sortedFunctionBlocks, deviceTag);
            }
            return sortedFunctionBlocks;
        }

        private static void RecuesiveDfsSort(FbdFunctionFunctionBlockBase fbdFunctionBlock, List<FbdFunctionFunctionBlockBase> sortedFunctionBlocks, string deviceTag)
        {
            if (sortedFunctionBlocks.Contains(fbdFunctionBlock))
                return;
            var beforeThisBlock = FindAllBeforeBlocksWithoutLoops(fbdFunctionBlock, sortedFunctionBlocks, deviceTag);
            sortedFunctionBlocks.AddRange(beforeThisBlock);
            sortedFunctionBlocks.Add(fbdFunctionBlock);
            foreach (var block in fbdFunctionBlock.ConnectedRHSBlocks)
            {
                if (!(block is FbdFunctionFunctionBlockBase))
                    continue;
                var functionBlock = (FbdFunctionFunctionBlockBase)block;
                if (sortedFunctionBlocks.Contains(functionBlock))
                    continue;
                RecuesiveDfsSort(functionBlock, sortedFunctionBlocks, deviceTag);
            }
            foreach (FbdOutputPin outputPins in fbdFunctionBlock.OutputPins)
            {
                foreach (FbdInputPin inputPin in outputPins.ConnectedRHSPins)
                {
                    if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                        inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                    {
                        var functionBlock = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                        if (sortedFunctionBlocks.Contains(functionBlock))
                            continue;
                        RecuesiveDfsSort(functionBlock, sortedFunctionBlocks, deviceTag);
                    }
                }
            }



        }

        private static List<FbdFunctionFunctionBlockBase> FindAllBeforeBlocksWithoutLoops(FbdFunctionFunctionBlockBase fbdFunctionBlock,
                                                           List<FbdFunctionFunctionBlockBase> insertedFunctionBlocks,  string deviceTag)
        {
            var allBeforeBlocks = new List<FbdFunctionFunctionBlockBase>();
            RecuesiveFindAllBeforeBlocks(fbdFunctionBlock, insertedFunctionBlocks, allBeforeBlocks);
            //Remove function in loops
            var visitedInLoops = new List<FbdFunctionFunctionBlockBase>();
            FindLoops(fbdFunctionBlock, visitedInLoops);
            foreach (FbdFunctionFunctionBlockBase loop in visitedInLoops)
                allBeforeBlocks.Remove(loop);
            //End remove in loops
            allBeforeBlocks.Remove(fbdFunctionBlock);
            allBeforeBlocks.Reverse();
            for (int i = 0; i < allBeforeBlocks.Count; i++)
                for (int j = i + 1; j < allBeforeBlocks.Count; j++)
                {
                    if (allBeforeBlocks[i].ConnectedLHSBlocks.Contains(allBeforeBlocks[j]))
                    {
                        var tempBlockForSwap = allBeforeBlocks[i];
                        allBeforeBlocks[i] = allBeforeBlocks[j];
                        allBeforeBlocks[j] = tempBlockForSwap;
                    }
                }
            var res = new List<FbdFunctionFunctionBlockBase>();
            foreach (var fbdFunctionFunctionBlockBase in allBeforeBlocks)
            {
                AddToTempList(deviceTag, res, fbdFunctionFunctionBlockBase);
            }
            return res;
        }
     

        private static void RecuesiveFindAllBeforeBlocks(FbdFunctionFunctionBlockBase fbdFunctionBlock,
                                                  List<FbdFunctionFunctionBlockBase> insertedFunctionBlocks,
                                                  List<FbdFunctionFunctionBlockBase> allBeforeBlocks)
        {
            if (insertedFunctionBlocks.Contains(fbdFunctionBlock))
                return;
            allBeforeBlocks.Add(fbdFunctionBlock);
            foreach (var block in fbdFunctionBlock.ConnectedLHSBlocks)
            {
                if (!(block is FbdFunctionFunctionBlockBase))
                    continue;
                var functionBlock = (FbdFunctionFunctionBlockBase)block;
                if (allBeforeBlocks.Contains(functionBlock))
                    continue;
                RecuesiveFindAllBeforeBlocks(functionBlock, insertedFunctionBlocks, allBeforeBlocks);
            }
            foreach (FbdInputPin inputPin in fbdFunctionBlock.InputPins)
            {
                if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                    inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                {
                    var functionBlock = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                    if (allBeforeBlocks.Contains(functionBlock))
                        continue;

                    RecuesiveFindAllBeforeBlocks(functionBlock, insertedFunctionBlocks, allBeforeBlocks);

                }
            }

        }

        public static void FindLoops(FbdFunctionFunctionBlockBase fbdFunctionBlock, List<FbdFunctionFunctionBlockBase> visitedInLoops)
        {
            foreach (var block in fbdFunctionBlock.ConnectedRHSBlocks)
            {
                if (!(block is FbdFunctionFunctionBlockBase))
                    continue;
                var functionBlock = block as FbdFunctionFunctionBlockBase;
                if (visitedInLoops.Contains(functionBlock))
                    continue;
                visitedInLoops.Add(functionBlock);
                FindLoops(functionBlock, visitedInLoops);
            }

            foreach (FbdOutputPin outputPins in fbdFunctionBlock.OutputPins)
            {
                foreach (FbdInputPin inputPin in outputPins.ConnectedRHSPins)
                {
                    if (inputPin.ConnectedLHSPin != null && inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                        inputPin.ConnectedLHSPin.BlockRefrencePin.Container is FbdFunctionFunctionBlockBase)
                    {
                        var functionBlock = inputPin.ConnectedLHSPin.BlockRefrencePin.Container as FbdFunctionFunctionBlockBase;
                        if (visitedInLoops.Contains(functionBlock))
                            continue;
                        visitedInLoops.Add(functionBlock);
                        FindLoops(functionBlock, visitedInLoops);
                    }
                }
            }
        }

        private static bool PinFoundInPath(List<Tuple<FbdOutputPin, FbdInputPin>> CurrentPath,FBDPin pin)
        {
            foreach (Tuple<FbdOutputPin, FbdInputPin> tp in CurrentPath)
                if (tp.Item1 == pin || tp.Item2 == pin)
                    return true;
            return false;
        }
        public static List<List<Tuple<FbdOutputPin,FbdInputPin>>> FindLoopsWithPins(FbdFunctionFunctionBlockBase fbdFunctionBlock,List<Tuple<FbdOutputPin, FbdInputPin>> CurrentPath=null)
        {
            var res = new List<List<Tuple<FbdOutputPin, FbdInputPin>>>();
            var blockTag = fbdFunctionBlock.BlockTag;
            var lastReachedFunctionBlock = fbdFunctionBlock;
            if (CurrentPath != null)
            {
                var lastitem = CurrentPath.Last();
                if (lastitem.Item2.Container is FbdFunctionFunctionBlockBase)
                    lastReachedFunctionBlock = (lastitem.Item2.Container as FbdFunctionFunctionBlockBase);
                else if (lastitem.Item2.Container is FBDExpression)
                    lastReachedFunctionBlock = (lastitem.Item2.Container as FBDInputExpression).ReferredBlock;
            }
            if (CurrentPath == null)
            CurrentPath = new List<Tuple<FbdOutputPin, FbdInputPin>>();
            //    foreach (var block in fbdFunctionBlock.ConnectedRHSBlocks)
            //{
            //    if (!(block is FbdFunctionFunctionBlockBase))
            //        continue;
            //    var functionBlock = block as FbdFunctionFunctionBlockBase;
            //    if (visitedInLoops.Contains(functionBlock))
            //        continue;
            //    visitedInLoops.Add(functionBlock);
            //    FindLoops(functionBlock, visitedInLoops);
            //}

            foreach (FbdOutputPin outputPin in lastReachedFunctionBlock.OutputPins)
            {

                foreach (FbdInputPin inputPin in outputPin.ConnectedRHSPins)
                {
                    var inBlockPin = inputPin;
                    if (inputPin.Container is FBDVariable)
                        continue;
                    else if (inputPin.Container is FBDInputExpression)
                    {
                        //var cont = inputPin.Container as FBDInputExpression;
                        //if (cont.ReferredBlock is FbdFunctionFunctionBlockBase)
                        //    inBlockPin = inputPin.BlockRefrencePin as FbdInputPin;
                        //else
                            continue;
                    }

                    if (PinFoundInPath(CurrentPath, inBlockPin))
                    {
                        res.Add(CurrentPath);
                        return res;
                    }

                    if (inputPin/*.ConnectedLHSPin */!= null && /*inputPin.ConnectedLHSPin.BlockRefrencePin != null &&
                        */inputPin./*ConnectedLHSPin.BlockRefrencePin.*/Container is FbdFunctionFunctionBlockBase)
                    {
                        var pinPath = new List<Tuple<FbdOutputPin, FbdInputPin>>();
                        pinPath.AddRange(CurrentPath);
                        pinPath.Add(new Tuple<FbdOutputPin, FbdInputPin>(outputPin, inputPin));
                        var reachedFb = inputPin./*ConnectedLHSPin.BlockRefrencePin.*/Container as FbdFunctionFunctionBlockBase;
                        var reachedBlockTag = reachedFb.BlockTag;
                        var fbdBlockTag = fbdFunctionBlock.BlockTag;
                        if (reachedFb == fbdFunctionBlock)
                        {
                            //var pathStr = "";
                            //foreach (Tuple<FbdOutputPin, FbdInputPin> item in pinPath)
                            //    pathStr += ((!string.IsNullOrEmpty(pathStr)) ? ", " : " ") + item.Item1.ToString() + " => " + item.Item2.ToString();
                            //var s = "Loop detected from " + fbdFunctionBlock.BlockTag + " to " + reachedFb.BlockTag + " through " + pathStr;
# if Debug
                        //    MainManager.WriteInfo(s);
#endif
                            res.Add(pinPath);
                        }
                        else
                        {
                            //var pathStr = "";
                            //foreach (Tuple<FbdOutputPin, FbdInputPin> item in pinPath)
                            //    pathStr += ((!string.IsNullOrEmpty(pathStr)) ? ", " : " ") + item.Item1.ToString() + " => " + item.Item2.ToString();
                            //var s = "Continueing search: sourceFB="+ fbdFunctionBlock.BlockTag+ ", currentFB="+ reachedBlockTag +", pinPath= " +  pathStr;

                        //    MainManager.WriteInfo(s);
                            var temp = FindLoopsWithPins(fbdFunctionBlock, pinPath);
                            res.AddRange(temp);
                        }
                    }
                }
            }
            return res;
        }
        #endregion

        public static List<List<FbdFunctionFunctionBlockBase>> SortFunctionBlocksCluster(List<FbdFunctionFunctionBlockBase> fbdFunctionFunctionBlockBases, string deviceTag)
        {
            try
            {
                if(fbdFunctionFunctionBlockBases.Count == 0)
                    return new List<List<FbdFunctionFunctionBlockBase>>();
                var nodes = ExecutionOrderSorter.Instance.GetNodesClusterSeperateClusters(fbdFunctionFunctionBlockBases);
                var res = new List<List<FbdFunctionFunctionBlockBase>>();
                foreach (var graphNode in nodes)
                {
                    var subList = new List<FbdFunctionFunctionBlockBase>();
                    foreach (var subNodes in graphNode)
                    {
                        var blockNode = subNodes as FunctionBlockGraphNode;
                        if (blockNode != null)
                            subList.Add(blockNode.FunctionBlock);    
                    }
                    res.Add(subList);
                    
                }
                return res;


                ProgressManager.MainTaskName = "Finding clusters ";
                if(!string.IsNullOrEmpty(deviceTag))
                    ProgressManager.MainTaskName += "for device: " + deviceTag;
                var clusters = FindDeviceClusters(fbdFunctionFunctionBlockBases);
                var sortedFunctionBlocks = new List<List<FbdFunctionFunctionBlockBase>>();
                ProgressManager.SetMainProgress(clusters.Count + 1);
                ProgressManager.MainValue++;
                foreach (var cluster in clusters)
                {
                    var sortedCluster = SortDfsFunctionBlocksCluster(cluster, deviceTag);
                    AddNotAddedBlocks(cluster, sortedCluster);
                    sortedFunctionBlocks.Add(sortedCluster);
                    ProgressManager.MainValue++;
                }
                return sortedFunctionBlocks;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:", e);
            }
            finally
            {
                SetProgressManagerToNull();
            }
            return new List<List<FbdFunctionFunctionBlockBase>>();
        }

        public static List<FbdFunctionFunctionBlockBase> SortFunctionBlocksCluserLevel1(List<FbdFunctionBlock> fbdFunctionFunctionBlockBases, string deviceTag)
        {
            var list = new List<FbdFunctionFunctionBlockBase>();
            list.AddRange(fbdFunctionFunctionBlockBases);
            return SortFunctionBlocksCluserLevel(list,deviceTag);
        }
        public static List<FbdFunctionFunctionBlockBase> SortFunctionBlocksCluserLevel(List<FbdFunctionBlock> fbdFunctionFunctionBlockBases, string deviceTag)
        {

            try
            {

                var nodes = ExecutionOrderSorter.Instance.GetNodesClusterLevel(fbdFunctionFunctionBlockBases);
                var res = new List<FbdFunctionFunctionBlockBase>();
                foreach (var graphNode in nodes)
                {
                    var blockNode = graphNode as FunctionBlockGraphNode;
                    if(blockNode != null)
                        res.Add(blockNode.FunctionBlock);
                }
             //   return res;
                if (fbdFunctionFunctionBlockBases.Count == 0)
                    return new List<FbdFunctionFunctionBlockBase>();
                var taskNamne = "Sort Function Blocks ";
                if(!string.IsNullOrEmpty(deviceTag))
                    taskNamne += "for device: " + deviceTag;
                ProgressManager.MainTaskName = taskNamne;
                var lst = new List<FbdFunctionFunctionBlockBase>();
                lst.AddRange(fbdFunctionFunctionBlockBases);
                var clusters = FindDeviceClusters(lst);
                ProgressManager.SetMainProgress(clusters.Count + 1);
                ProgressManager.MainTaskName = taskNamne;
                ProgressManager.MainValue++;
                var sortedFunctionBlocks = new List<FbdFunctionFunctionBlockBase>();
                foreach (List<FbdFunctionFunctionBlockBase> cluster in clusters)
                {
                    var sortedCluster = SortBfsFunctionBlocksCluster(cluster, deviceTag);
                    AddNotAddedBlocks(cluster, sortedCluster);
                    sortedFunctionBlocks.AddRange(sortedCluster);
                    ProgressManager.MainValue++;
                }
                return sortedFunctionBlocks;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:", e);
            }
            finally
            {
                SetProgressManagerToNull();
            }
            return new List<FbdFunctionFunctionBlockBase>();
        }


        public static List<FbdFunctionFunctionBlockBase> SortFunctionBlocksLevel(List<FbdFunctionFunctionBlockBase> fbdFunctionFunctionBlockBases, string deviceTag)
        {
            try
            {
                if(fbdFunctionFunctionBlockBases.Count == 0)
                    return new List<FbdFunctionFunctionBlockBase>();

                var nodes = ExecutionOrderSorter.Instance.GetNodesLevel(fbdFunctionFunctionBlockBases);
                var results = new List<FbdFunctionFunctionBlockBase>();
                foreach (var graphNode in nodes)
                {
                    var blockNode = graphNode as FunctionBlockGraphNode;
                    if (blockNode != null && blockNode.FunctionBlock is FbdFunctionFunctionBlockBase)
                        results.Add(blockNode.FunctionBlock as FbdFunctionFunctionBlockBase);
                }
                return results;

                ProgressManager.MainTaskName = " Sort Function Blocks ";
                if (!string.IsNullOrEmpty(deviceTag))
                    ProgressManager.MainTaskName += " for device: " + deviceTag;
                ProgressManager.SetMainProgress(2);
                var sortedFunctionBlocks = SortBfsFunctionBlocksCluster(fbdFunctionFunctionBlockBases, deviceTag);
                ProgressManager.MainValue++;
                AddNotAddedBlocks(fbdFunctionFunctionBlockBases, sortedFunctionBlocks);
                ProgressManager.MainValue++;
                return sortedFunctionBlocks;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:", e);
            }
            finally
            {
                SetProgressManagerToNull();
            }
            return new List<FbdFunctionFunctionBlockBase>();
        }

        public static List<List<FbdFunctionBlock>> SortFunctionBlocksCluster(List<FbdFunctionBlock> fbdFunctionBlocks, string deviceTag ="")
        {
            try
            {
                if(fbdFunctionBlocks.Count == 0)
                    return new List<List<FbdFunctionBlock>>();

                var nodes = ExecutionOrderSorter.Instance.GetNodesClusterSeperateClusters(fbdFunctionBlocks);
                var result = new List<List<FbdFunctionBlock>>();
                foreach (var graphNode in nodes)
                {
                    var subList = new List<FbdFunctionBlock>();
                    foreach (var subNodes in graphNode)
                    {
                        var blockNode = subNodes as FunctionBlockGraphNode;
                        if (blockNode != null && blockNode.FunctionBlock is FbdFunctionBlock)
                            subList.Add(blockNode.FunctionBlock as FbdFunctionBlock);
                    }
                    result.Add(subList);

                }
                return result;

                FBDElementBase.UseCacheForConnectedRhsLhs = true;
                var fbdFunctionFunctionBlockBases = new List<FbdFunctionFunctionBlockBase>();
                foreach (FbdFunctionBlock list in fbdFunctionBlocks)
                {
                    fbdFunctionFunctionBlockBases.Add(list);
                }
                var res = SortFunctionBlocksCluster(fbdFunctionFunctionBlockBases, deviceTag);
                var sortedFunctionBlock = new List<List<FbdFunctionBlock>>();
                foreach (List<FbdFunctionFunctionBlockBase> re in res)
                {
                    var temp = new List<FbdFunctionBlock>();
                    foreach (FbdFunctionFunctionBlockBase list in re)
                    {
                        if (list is FbdFunctionBlock)
                            temp.Add((FbdFunctionBlock)list);
                    }
                    sortedFunctionBlock.Add(temp);
                }
                return sortedFunctionBlock;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:", e);
            }
            finally
            {
                FBDElementBase.UseCacheForConnectedRhsLhs = false;
                SetProgressManagerToNull();
            }

            return new List<List<FbdFunctionBlock>>();
        }


        public static List<FbdFunctionFunctionBlockBase> SortFunctionBlocksCluserLevel(List<FbdFunctionFunctionBlockBase> fbdFunctionBlocks, string deviceTag = "")
        {
            try
            {


                if (fbdFunctionBlocks.Count == 0)
                    return new List<FbdFunctionFunctionBlockBase>();

                var nodes = ExecutionOrderSorter.Instance.GetNodesClusterLevel(fbdFunctionBlocks);
                var results = new List<FbdFunctionBlock>();
                foreach (var graphNode in nodes)
                {
                    var blockNode = graphNode as FunctionBlockGraphNode;
                    if (blockNode != null && blockNode.FunctionBlock is FbdFunctionBlock)
                        results.Add(blockNode.FunctionBlock as FbdFunctionBlock);
                }
//                return results;

                FBDElementBase.UseCacheForConnectedRhsLhs = true;
                var bases = new List<FbdFunctionFunctionBlockBase>();
                foreach (FbdFunctionBlock list in fbdFunctionBlocks)
                {
                    bases.Add(list);
                }
                var res = SortFunctionBlocksCluserLevel(bases, deviceTag);
                var sortedFunctionBlock = new List<FbdFunctionFunctionBlockBase>();
                foreach (FbdFunctionFunctionBlockBase re in res)
                {
                    var fbdFunctionBlock = re as FbdFunctionFunctionBlockBase;
                    if (fbdFunctionBlock != null && !sortedFunctionBlock.Contains(fbdFunctionBlock))
                        sortedFunctionBlock.Add(fbdFunctionBlock);
                }
                AddNotAddedBlocks(fbdFunctionBlocks, sortedFunctionBlock);
                return sortedFunctionBlock;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:", e);
            }
            finally
            {
                FBDElementBase.UseCacheForConnectedRhsLhs = false;
                SetProgressManagerToNull();
            }

            return new List<FbdFunctionFunctionBlockBase>();

        }

        /// <summary>
        /// some times, blocks not added to list on sort methods....
        /// so this method find blocks and add them to sorted list.
        /// </summary>
        /// <param name="fbdFunctionBlocks"></param>
        /// <param name="sortedFunctionBlock"></param>
        private static void AddNotAddedBlocks(List<FbdFunctionBlock> fbdFunctionBlocks, List<FbdFunctionBlock> sortedFunctionBlock)
        {
            var notAddFbs = new List<FbdFunctionBlock>();
            foreach (var fbdFunctionBlock in fbdFunctionBlocks)
            {
                if (!sortedFunctionBlock.Contains(fbdFunctionBlock))
                    notAddFbs.Add(fbdFunctionBlock);
            }
            foreach (var notAdd in notAddFbs)
            {
                FbdFunctionFunctionBlockBase beforeFb = null;
                foreach (var block in notAdd.ConnectedLHSBlocks)
                {
                    if (!(block is FbdFunctionFunctionBlockBase))
                        continue;
                    beforeFb = (FbdFunctionFunctionBlockBase) block;
                    break;
                }
                if (beforeFb == null)
                    sortedFunctionBlock.Add(notAdd);
                else
                {
                    var index = 0;
                    foreach (var functionBlock in sortedFunctionBlock)
                    {
                        index++;
                        if (functionBlock == beforeFb)
                            break;
                    }
                    sortedFunctionBlock.Insert(index, notAdd);
                }
            }

            for (int i = sortedFunctionBlock.Count - 1; i>=0;i--)
            {
                if(!fbdFunctionBlocks.Contains(sortedFunctionBlock[i]))
                    sortedFunctionBlock.RemoveAt(i);
            }
        }

        /// <summary>
        /// some times, blocks not added to list on sort methods....
        /// so this method find blocks and add them to sorted list.
        /// </summary>
        /// <param name="fbdFunctionBlocks"></param>
        /// <param name="sortedFunctionBlock"></param>
        private static void AddNotAddedBlocks(List<FbdFunctionFunctionBlockBase> fbdFunctionBlocks, List<FbdFunctionFunctionBlockBase> sortedFunctionBlock)
        {          
            var notAddFbs = new List<FbdFunctionFunctionBlockBase>();
            foreach (var fbdFunctionBlock in fbdFunctionBlocks)
            {
                if (!sortedFunctionBlock.Contains(fbdFunctionBlock))
                    notAddFbs.Add(fbdFunctionBlock);
            }
            foreach (var notAdd in notAddFbs)
            {
                FbdFunctionFunctionBlockBase beforeFb = null;
                foreach (var block in notAdd.ConnectedLHSBlocks)
                {
                    if (!(block is FbdFunctionFunctionBlockBase))
                        continue;
                    beforeFb = (FbdFunctionFunctionBlockBase) block;
                    break;
                }
                if (beforeFb == null)
                    sortedFunctionBlock.Add(notAdd);
                else
                {
                    var index = 0;
                    foreach (FbdFunctionBlock functionBlock in sortedFunctionBlock)
                    {
                        index++;
                        if (functionBlock == beforeFb)
                            break;
                    }
                    sortedFunctionBlock.Insert(index, notAdd);
                }
            }

            for (int i = sortedFunctionBlock.Count - 1; i >= 0; i--)
            {
                if (!fbdFunctionBlocks.Contains(sortedFunctionBlock[i]))
                {
                    sortedFunctionBlock.RemoveAt(i);
                }
            }          
        }


        public static List<FbdFunctionBlock> SortFunctionBlocksLevel(List<FbdFunctionBlock> fbdFunctionBlocks, string deviceTag = "")
        {
            try
            {          
                if(fbdFunctionBlocks.Count == 0)
                    return new List<FbdFunctionBlock>();

                var nodes = ExecutionOrderSorter.Instance.GetNodesLevel(fbdFunctionBlocks);
                var results = new List<FbdFunctionBlock>();
                foreach (var graphNode in nodes)
                {
                    var blockNode = graphNode as FunctionBlockGraphNode;
                    if (blockNode != null && blockNode.FunctionBlock is FbdFunctionBlock)
                        results.Add(blockNode.FunctionBlock as FbdFunctionBlock);
                }
                return results;

                FBDElementBase.UseCacheForConnectedRhsLhs = true;
                var bases = new List<FbdFunctionFunctionBlockBase>();
                foreach (FbdFunctionBlock list in fbdFunctionBlocks)
                {
                    bases.Add(list);
                }
                var res = SortFunctionBlocksLevel(bases, deviceTag);
                var sortedFunctionBlock = new List<FbdFunctionBlock>();
                foreach (FbdFunctionFunctionBlockBase re in res)
                {               
                    if (re is FbdFunctionBlock)
                        sortedFunctionBlock.Add(re as FbdFunctionBlock);
                }
                return sortedFunctionBlock;
            }
            catch (Exception e)
            {
                MainManager.WriteError("Sort Error:",e);
            }
            finally
            {
                FBDElementBase.UseCacheForConnectedRhsLhs = false;
                SetProgressManagerToNull();
            }
            return new List<FbdFunctionBlock>();
        }

    }
}
