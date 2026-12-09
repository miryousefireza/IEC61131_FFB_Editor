using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;

namespace DXS.PCE.FFB.Ladder
{
    /// <summary>
    /// Represents pou ParentBody which type is Ladder    
    /// </summary>
    [Serializable]
    public class BodyLD : BodySFCLD
    {
        #region Delegates

        public delegate void ClearLadder(object Sender);

        public delegate void CreateElement(object Sender);

        public delegate void Refresh(object Sender);

        #endregion

        private LadderEditor editor;
        internal bool FCanRefresh;
        internal LadderElement FCurrent;
        internal string FEditorID;
        internal Ladder FLadder;
        internal bool FModified ;
        private string FPOUName;
        private PouType FPOUType;

        public LastAction LastAction;

        public BodyLD(XmlNode node, VariableManager manager, BodyContainer bodyContainer)
            : base(node, bodyContainer, null)
        {
            Ladder = new Ladder(manager, this);
            LoadFrom(node.FirstChild, VariableManager);
            LadderCompiler = new LadderCompiler(Ladder);
            SetLoadedVersion(new FullVersion());
        }

        public BodyLD(BodyContainer bodyContainer, VariableManager manager) : base(bodyContainer)
        {
            Ladder = new Ladder(manager, this);
            LadderCompiler = new LadderCompiler(Ladder);
            SetLoadedVersion(new FullVersion());
        }

        public LadderCompiler LadderCompiler { get; set; }

        public string POUName
        {
            get { return FPOUName; }
            set { FPOUName = value; }
        }

        internal PouType POUType
        {
            get { return FPOUType; }
            set { FPOUType = value; }
        }

        public string EditorID
        {
            get { return FEditorID; }
            set { FEditorID = value; }
        }

        public LadderElement Current
        {
            get { return FCurrent; }
            set { SetCurrent(value); }
        }

        public LadderElement CurrentElement
        {
            get { return FCurrent; }
        }

        public ArrayList SelectedList
        {
            get { return FSelectedList; }
            set { FSelectedList = value; }
        }

        internal bool CanRefresh
        {
            get { return FCanRefresh; }
            set { SetCanRefresh(value); }
        }

        public bool Modified
        {
            get { return FModified; }
            set { SetModified(value); }
        }

        public override VariableManager VariableManager
        {
            get { return Ladder.VariableManager; }
            set
            {
                if (Ladder != null)
                    Ladder.VariableManager = value;
            }
        }

        /// <summary>
        /// Related BlockDepository obejects
        /// It obtains from POU
        /// </summary>
        public BlockDepository BlockDepository
        {
            get { return BlockDepository.Instance; }
        }

        internal FunctionBlockDepository FunctionBlockDepository
        {
            get { return BlockDepository.FunctionBlockDepository; }
        }

        internal FunctionDepository FunctionDepository
        {
            get { return BlockDepository.FunctionDepository; }
        }

        internal Ladder Ladder
        {
            get { return FLadder; }
            set { FLadder = value; }
        }

        public TNotifyEvent OnCurrentNil
        {
            get { return FOnCurrentNil; }
            set { SetOnCurrentNil(value); }
        }

        public TNotifyEvent OnCurrentSet
        {
            get { return FOnCurrentSet; }
            set { SetOnCurrentSet(value); }
        }

        public TNotifyEvent OnRightClick
        {
            get { return FOnRightClick; }
            set { SetOnRightClick(value); }
        }

        public TNotifyEvent OnModified
        {
            get { return FOnModified; }
            set { FOnModified = value; }
        }

        public TNotifyEvent OnModifying
        {
            get { return FOnModifying; }
            set { FOnModifying = value; }
        }

        public TNotifyEvent OnDeleteElement
        {
            get { return FOnDeleteElement; }
            set { FOnDeleteElement = value; }
        }


        public LadderEditor Editor
        {
            get { return editor; }
            set
            {
                editor = value;
//                if(undoManager ==null)
//                    undoManager = new UndoRedoStack();
            }
        }

//        public override VariableManager VariableManager
//        {
//            get { return (Ladder != null) ? Ladder.VariableManager : null; }
//            set
//            {
//                if (Ladder != null)
//                    Ladder.VariableManager = value;
//            }
//        }

        public override IContainerElement Container
        {
            get { return Ladder; }
            set
            {
                if (!(value is Ladder))
                    return;
                Ladder = (Ladder) value;
            }
        }

        public override IEditor EditorBase
        {
            get { return Editor; }
            set
            {
                if (value is LadderEditor)
                    Editor = value as LadderEditor;
            }
        }

        public override List<PouBase> DependentUserDefinedPous
        {
            get
            {
                var result = new List<PouBase>();
                foreach (LadderElement elem in Ladder.Elements)
                    if (elem is LDFunction_FunctionBlockBase)
                    {
                        var block = elem as LDFunction_FunctionBlockBase;
                        if (block.PouBase.UserDefined)
                            result.Add(block.PouBase);
                    }
                return result;
            }
        }

        public override List<ProgrammingToolsElement> Elements
        {
            get { return Ladder.ElementsBase; }
        }

        public override List<IBlockInstance> BlockInstances //TODO: Cache
        {
            get
            {
                var res = new List<IBlockInstance>();
                foreach (LadderElement element in Ladder.Elements)
                    if (element is LDFunction_FunctionBlockBase)
                    {
                        var block = (LDFunction_FunctionBlockBase) element;
                        res.Add(block);
                    }
                return res;
            }
        }

        public override IContainerElement ContainerElement
        {
            get { return Ladder; }
        }

        #region event fields

        internal TNotifyEvent FOnCurrentNil;
        internal TNotifyEvent FOnCurrentSet;
        internal TNotifyEvent FOnDeleteElement;
        internal TNotifyEvent FOnModified ;
        internal TNotifyEvent FOnModifying;
        internal TNotifyEvent FOnRightClick;
        private ArrayList FSelectedList = new ArrayList();

        #endregion

        public static BodyLD CreateNewLDBlock(string name)
        {
            var pou = new PouBase(name, PouType.FunctionBlock, BlockPouTypeEnum.FlexibeFunctionBlock)
                    {Category = "User Defined"};
            pou.Body = CreateBody(pou, BodyTypeEnum.Ladder, pou.VariableManager);
            BlockDepository.Instance.AddPou(pou);
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodyLD;
        }

        public event Refresh OnRefresh;
        public event CreateElement OnCreateElement;
        public event ClearLadder OnClearLadder;

        internal void SetCurrent(LadderElement Value)
        {
            FCurrent = Value;
            if ((FCurrent == null))
            {
                if ((FOnCurrentNil != null))
                {
                    FOnCurrentNil(this);
                }
            }
            else
            {
                if ((FOnCurrentSet != null))
                {
                    FOnCurrentSet(this);
                }
            }
        }

        internal void SetCanRefresh(bool Value)
        {
            FCanRefresh = Value;
            if (OnRefresh != null)
                OnRefresh(this);
        }

        internal void SetModified(bool Value)
        {
            FModified = Value;
            if (FModified && (LastAction != LastAction.Modified))
            {
                if ((OnModified != null))
                {
                    OnModified(this);
                }
                LastAction = LastAction.Modified;
            }
        }

        public void ToBeModified()
        {
            if ((LastAction != LastAction.ToBeModified))
            {
                if ((OnModifying != null))
                {
                    OnModifying(this);
                }
                LastAction = LastAction.ToBeModified;
            }
        }

        internal void SetOnCurrentNil(TNotifyEvent Value)
        {
            FOnCurrentNil = Value;
        }

        internal void SetOnCurrentSet(TNotifyEvent Value)
        {
            FOnCurrentSet = Value;
        }

        internal void SetOnRightClick(TNotifyEvent Value)
        {
            FOnRightClick = Value;
        }

        protected override void LoadFrom(XmlNode parent, VariableManager vm)
        {
            VariableManager = vm;
            Load(parent);
            LadderCompiler = new LadderCompiler(Ladder);
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            //create parent node
            XmlElement bodyNode = doc.CreateElement("Body");

            XmlElement ldBodyNode = doc.CreateElement("LD");
            Store(doc, ldBodyNode);
            bodyNode.AppendChild(ldBodyNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, bodyNode);

            XmlHandler.AddAttribute(doc, bodyNode, "version", FullVersion.ToString());
            node.AppendChild(bodyNode);
        }

        public void Store(XmlDocument doc, XmlElement node)
        {
            XmlElement ldNode = doc.CreateElement("FarineLadderDocument");

            ldNode = XmlHandler.AddAttribute(doc, ldNode, "POUType", FarinehConvert.POUTypeToString(FPOUType));
            ldNode = XmlHandler.AddAttribute(doc, ldNode, "POUName", FPOUName);
            ldNode = XmlHandler.AddAttribute(doc, ldNode, "EditorID", FEditorID);

            SaveElement(doc, ldNode, Ladder);

            node.AppendChild(ldNode);
        }

        internal void SaveElement(XmlDocument doc, XmlElement parent, LadderElement element)
        {
            XmlElement Node;

            for (int I = 0; I <= element.Count - 1; I++)
            {
                Node = element.getLadderElement(I).SaveElement(doc, parent);
                // adding childs of current element
                SaveElement(doc, Node, element.getLadderElement(I));
            }
        }


        public void SaveFunctionInput(XmlDocument doc, XmlElement Father, LDPin pin)
        {
            XmlElement Node = doc.CreateElement("Input");

            Node = XmlHandler.AddAttribute(doc, Node, "Name", pin.Name);
            Node = XmlHandler.AddAttribute(doc, Node, "Bind", pin.ConnectedTo);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", pin.TypeName);

            Father.AppendChild(Node);
        }

        public void SaveFBInOut(XmlDocument doc, XmlElement Father, LDPin pin)
        {
            XmlElement Node = null;

            if ((pin.ParamDirection == ParamDirection.OutPut))
                Node = doc.CreateElement("Output");

            else if ((pin.ParamDirection == ParamDirection.Input))
                Node = doc.CreateElement("Input");

            Node = XmlHandler.AddAttribute(doc, Node, "Name", pin.Name);
            Node = XmlHandler.AddAttribute(doc, Node, "Bind", pin.ConnectedTo);
            Node = XmlHandler.AddAttribute(doc, Node, "Type", pin.TypeName);

            if ((pin.ParamDirection == ParamDirection.Input))
            {
                Node = pin.IsConstant
                           ? XmlHandler.AddAttribute(doc, Node, "IsConstant", "True")
                           : XmlHandler.AddAttribute(doc, Node, "IsConstant", "False");
            }

            Father.AppendChild(Node);
        }

        public List<LDFunction_FunctionBlockBase> FunctionBases
        {
            get { return Ladder.FunctionBases; }
        }

        internal void LoadElement(XmlNode Node, LadderElement parent)
        {
            try
            {
                string comment = Node.Attributes.GetNamedItem("Comment") != null
                                     ? Node.Attributes.GetNamedItem("Comment").Value
                                     : null;
                string variable = Node.Attributes.GetNamedItem("Variable") != null
                                      ?Node.Attributes.GetNamedItem("Variable").Value
                                      :"";
                switch (Node.Name)
                {
                    case "FarineLadderDocument":
                        POUType = FarinehConvert.StringToPOUType(Node.Attributes[0].Value);
                        POUName = Node.Attributes[1].Value;
                        EditorID = "";
                        if ((Node.Attributes.Count > 2))
                            EditorID = Node.Attributes[2].Value;
                        break;

                    case "Rung":
                        parent = AddRung(parent, false);
                        if (comment != null)
                            parent.Comment = comment;
                        break;

                    case "Contact":
                        LDContact contact = AddContact(parent); 
                        contact.BindVariable = variable;
                        contact.ContactType = LDContact.StringToContactType(Node.Attributes[1].Value);
                        parent = contact;
                        if (comment != null)
                            parent.Comment = comment;
                        break;

                    case "Coil":
                        var coil = AddCoil(parent); 
                        coil.BindVariable = variable;
                        coil.CoilType = LDCoil.StringToCoilType(Node.Attributes[1].Value);
                        parent = coil;
                        if (comment != null)
                            parent.Comment = comment;
                        if ((Node.Attributes.Count > 2) && (Node.Attributes[2].Name == "Comment"))
                            coil.Comment = Node.Attributes[2].Value;
                        break;

                    case "Return":
                        var ret = AddReturn(parent);
                        ret.Variable = variable;
                        parent = ret;
                        if (comment != null)
                            parent.Comment = comment;
                        break;

                    case "Jump":
                        var jmp = AddJump(parent);
                        jmp.Destination = variable;
                        parent = jmp;
                        if (comment != null)
                            parent.Comment = comment;
                        break;

                    case "Label":
                        var lbl = AddLabel(parent);
                        lbl.Label = variable;
                        parent = lbl;
                        if (comment != null)
                            parent.Comment = comment;
                        break;

                    case "Comment":
                        var ldComment = AddComment(parent);
                        ldComment.Comment = Node.Attributes[0].Value;
                        break;

                    case "FunctionBlock":
                        try
                        {
                            var currentFB = AddFunctionBlock(parent);
                            currentFB.InstanceName = variable;
                            currentFB.Name = Node.Attributes.GetNamedItem("Name") != null 
                                ? Node.Attributes.GetNamedItem("Name").Value :
                                Node.Attributes.GetNamedItem("Type").Value;

                            currentFB.PouType = Node.Attributes.GetNamedItem("pouName") != null
                                                    ? Node.Attributes.GetNamedItem("pouName").Value
                                                    : Node.Attributes.GetNamedItem("Type").Value;
                            currentFB.Clear();
                            currentFB.EIIndex = Convert.ToInt32(Node.Attributes.GetNamedItem("EnableInputIndex").Value);
                            currentFB.EOIndex = Convert.ToInt32(Node.Attributes.GetNamedItem("EnableOutputIndex").Value);
                            int inputIndex = -1;
                            int outputIndex = -1;
                            foreach (XmlNode childNode in Node.ChildNodes)
                            {
                                if ((childNode.NodeType == XmlNodeType.Element))
                                {
                                    string VarName = childNode.Attributes[0].Value;
                                    string type = childNode.Attributes.Count > 2
                                                      ? childNode.Attributes[2].Value
                                                      : PouBase.VariableManager.FindVariable(VarName) != null
                                                            ? PouBase.VariableManager.FindVariable(VarName).TypeName
                                                            : "";
                                    if ((childNode.Name == "Input"))
                                    {
                                        currentFB.AddInput(VarName, type);
                                        inputIndex = inputIndex + 1;
                                        currentFB.Inputs[inputIndex].ConnectedTo = childNode.Attributes[1].Value;
                                        currentFB.Inputs[inputIndex].IsConstant = (childNode.Attributes[2].Value == "True");
                                    }
                                    else
                                    {
                                        currentFB.AddOutput(VarName, type);
                                        outputIndex = outputIndex + 1;
                                        if ((Node.ChildNodes[0].Attributes != null))
                                        {
                                            currentFB.Outputs[outputIndex].Name = childNode.Attributes[0].Value;
                                            currentFB.Outputs[outputIndex].ConnectedTo = childNode.Attributes[1].Value;
                                        }
                                    }
                                }
                            }
                            parent = currentFB;
                            if ((Node.Attributes.Count > 4) && (Node.Attributes[4].Name == "Comment"))
                            {
                                currentFB.Comment = Node.Attributes[4].Value;
                            }
                        }
                        catch (Exception e)
                        {
                            throw (e);
                        }
                        break;

                    case "Function":
                        try
                        {
                            var func = AddFunction(parent);
                            func.InstanceName = variable;

                            if (comment != null)
                                func.Comment = comment;
                            func.Name = Node.Attributes.GetNamedItem("Name") != null
                                                  ? Node.Attributes.GetNamedItem("Name").Value
                                                  : Node.Attributes.GetNamedItem("Type").Value;

                            func.PouType = Node.Attributes.GetNamedItem("pouName") != null
                                                     ? Node.Attributes.GetNamedItem("pouName").Value
                                                     : CurrentElement.Name;

                            func.OutputActual = Node.Attributes.GetNamedItem("OUT").Value;
                            if (Node.Attributes.GetNamedItem("OUTType") != null)
                                func.Output.TypeName = Node.Attributes.GetNamedItem("OUTType").Value;

                            if (Node.Attributes["Multiplicity"]!=null)
                                func.InputCount = Convert.ToInt32(Node.Attributes["Multiplicity"].Value);
                            foreach (XmlNode childNode in Node.ChildNodes)
                            {
                                if ((childNode.NodeType == XmlNodeType.Element))
                                {
                                    if ((childNode.Name == "Input"))
                                    {
                                        string varName = childNode.Attributes[0].Value;
                                        string varType = childNode.Attributes.Count > 2
                                                             ? childNode.Attributes[2].Value
                                                             : PouBase.VariableManager.FindVariable(varName) != null
                                                                   ? PouBase.VariableManager.FindVariable(varName).
                                                                         TypeName
                                                                   : "";
                                        var inPin = func.getInputByName(varName) ??
                                                    func.AddInput(varName, varType);
                                        inPin.Name = varName;
                                        inPin.ConnectedTo = childNode.Attributes[1].Value;
                                    }
                                }
                            }
                            if ((Node.Attributes.Count > 3) && (Node.Attributes[3].Name == "Comment"))
                                func.Comment = Node.Attributes[3].Value;
                            
                            parent = func;
                        }
                        catch (Exception e)
                        {
                            throw (e);
                        }
                        break;

                    case "ORBranch":
                        var or = AddOR(parent);
                        if ((Node.Attributes.Count > 0) && (Node.Attributes[0].Name == "Comment"))
                            or.Comment = Node.Attributes[0].Value;
                        parent = or;
                        break;

                    case "ORRung":
                        var orrung = AddBranch(parent);
                        if ((Node.Attributes.Count > 0) && (Node.Attributes[0].Name == "Comment"))
                            orrung.Comment = Node.Attributes[0].Value;
                        parent = orrung;
                        break;

                    default:
                        break;
                }
                if ((Node.Name != "FunctionBlock") && (Node.Name != "Function"))
                    for (int i = 0; i <= Node.ChildNodes.Count - 1; i++)
                        if ((Node.ChildNodes[i].NodeType == XmlNodeType.Element))
                            LoadElement(Node.ChildNodes[i], parent);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        internal LDORRung AddBranch(LadderElement parent)
        {
            return (LDORRung) AddLadderElement(LadderElementType.OrRung, parent);
        }

        internal LDOR AddOR(LadderElement parent)
        {
            return (LDOR) AddLadderElement(LadderElementType.OR, parent);
        }

        internal LDCoil AddCoil(LadderElement parent)
        {
            return (LDCoil) AddLadderElement(LadderElementType.Coil, parent);
        }

        internal LDContact AddContact(LadderElement parent)
        {
            return (LDContact) AddLadderElement(LadderElementType.Contact, parent);
        }

        internal LDFunctionBlock AddFunctionBlock(LadderElement parent)
        {
            return (LDFunctionBlock) AddLadderElement(LadderElementType.FunctionBlock, parent);
        }

        internal LDFunction AddFunction(LadderElement parent)
        {
            return (LDFunction) AddLadderElement(LadderElementType.Function, parent);
        }

        internal LDJump AddJump(LadderElement parent)
        {
            return (LDJump) AddLadderElement(LadderElementType.Jump, parent);
        }

        public LadderElement AddLadderElement(LadderElementType ladderElementType, LadderElement parent)
        {
            LadderElement newElem;
            switch (ladderElementType)
            {
                case LadderElementType.Coil:
                    newElem = CreateCoil();
                    break;
                case LadderElementType.Comment:
                    newElem = CreateComment();
                    break;
                case LadderElementType.Contact:
                    newElem = CreateContact();
                    break;
                case LadderElementType.Function:
                    newElem = CreateFunction();
                    break;
                case LadderElementType.FunctionBlock:
                    newElem = CreateFunctionBlockLoad();
                    break;
                case LadderElementType.Jump:
                    newElem = CreateJump();
                    break;
                case LadderElementType.Label:
                    newElem = CreateLabel();
                    break;
                case LadderElementType.OR:
                    newElem = CreateOR();
                    newElem.Clear();
                    break;
                case LadderElementType.OrRung:
                    newElem = CreateORRung();
                    break;
                case LadderElementType.Rung:
                    newElem = CreateRung();
                    break;
                case LadderElementType.Return:
                    newElem = CreateReturn();
                    break;
                default:
                    return null;
            }
            if (parent.Accepts(newElem))
            {
                ToBeModified();
                parent.Add(newElem, true);
                Modified = true;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
            return newElem;
        }

        internal LDLabel AddLabel(LadderElement parent)
        {
            return (LDLabel) AddLadderElement(LadderElementType.Label, parent);
        }

        internal LDReturn AddReturn(LadderElement parent)
        {
            return (LDReturn)AddLadderElement(LadderElementType.Return, parent);
        }

        internal LDComment AddComment(LadderElement parent)
        {
            return (LDComment) AddLadderElement(LadderElementType.Comment, parent);
        }

        internal LDRung AddRung(LadderElement parent, bool pushToStack)
        {
            var rung = CreateRung();
            if (parent.Accepts(rung))
            {
                ToBeModified();
                parent.Add(rung, pushToStack);
                Modified = true;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
            return rung;
        }


        internal LDFunction CreateFunction()
        {
            var result = new LDFunction(Ladder)
                             {
                                 InstanceName = Ladder.BodyLD.GetNewBlockInstanceName("ldFunction")
                             };
            if (OnCreateElement != null)
                OnCreateElement(result);
            return result;
        }

        internal LDJump CreateJump()
        {
            var result = new LDJump(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDLabel CreateLabel()
        {
            var result = new LDLabel(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDReturn CreateReturn()
        {
            var result = new LDReturn(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDComment CreateComment()
        {
            var result = new LDComment(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        protected Ladder CreateLadder(VariableManager vm)
        {
            var AElement = new Ladder(vm, this);
            if (OnCreateElement != null)
                OnCreateElement(AElement);

            return AElement;
        }

        internal LDOR CreateOR()
        {
            var result = new LDOR(Ladder, true);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDRung CreateRung()
        {
            var result = new LDRung(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDORRung CreateORRung()
        {
            var result = new LDORRung(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDCoil CreateCoil()
        {
            var result = new LDCoil(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDContact CreateContact()
        {
            var result = new LDContact(Ladder);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDFunctionBlock CreateFunctionBlock()
        {
            string InstanceName = getNewFBInstanceName("fb");
            var result = new LDFunctionBlock(Ladder, InstanceName);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        internal LDFunctionBlock CreateFunctionBlockLoad()
        {
            string InstanceName = getNewFBInstanceName("func");
            var result = new LDFunctionBlock(Ladder, InstanceName);
            if (OnCreateElement != null)
                OnCreateElement(result);

            return result;
        }

        private string getNewFBInstanceName(string prefix)
        {
            int no = 0;
            do
            {
                string instanceName = prefix + no;
                if (VariableManager.FBInstances.FindVariable(instanceName) == null)
                    return instanceName;
                no++;
            } while (true);
        }

        internal List<LDFunction_FunctionBlockBase> getLadderPous()
        {
            List<LadderElement> elements = Ladder.getElements();
            var result = new List<LDFunction_FunctionBlockBase>();

            foreach (LadderElement elem in elements)
                if (elem is LDFunction_FunctionBlockBase)
                {
                    var ldBlock = elem as LDFunction_FunctionBlockBase;
                    result.Add(ldBlock);
                }
            return result;
        }

        public LDFunction_FunctionBlockBase getLadderFunction_FBByInstanceName(string pFBInstanceName)
        {
            List<LDFunction_FunctionBlockBase> ladderPous = getLadderPous();
            foreach (LDFunction_FunctionBlockBase block in ladderPous)
                if (block.InstanceName.ToUpper() == pFBInstanceName.ToUpper())
                {
                    return block;
                }
            return null;
        }

        public string GetNewBlockInstanceName(string Prefix)
        {
            var le = new LadderElementCollection();
            return GetNewBlockInstanceName(Prefix, le);
        }

        public string GetNewBlockInstanceName(string Prefix, LadderElementCollection OtherLDElementCollection)
        {
            if (getLadderFunction_FBByInstanceName(Prefix) == null && OtherLDElementCollection[Prefix] == null 
                && !BlockDepository.UserDefinedPous.Names.Contains(Prefix))
                return Prefix;
            int counter = 0;
            while (getLadderFunction_FBByInstanceName(Prefix + counter) != null ||
                   OtherLDElementCollection[Prefix + counter] != null)
            {
                counter++;
            }
            return Prefix + counter;
        }

        internal void AddFbToVariableManager(string pInstanceName, PouBase fbProperty,
                                             LDFunction_FunctionBlockBase block)
        {
            //if (VariableManager.FBInstances.FindVariable(pInstanceName)!=null ||
            //    VariableManager.FunctionInstances.FindVariable(pInstanceName) != null)
            //    return ;

            //pou = BlockDepository.FunctionDepository[CalledBlockName];
            if (fbProperty == null ||string.IsNullOrEmpty(pInstanceName))
                return;
            if (block is LDFunctionBlock)
            {
                if (VariableManager.FBInstances[pInstanceName] == null)
                    VariableManager.FBInstances.AddFbToVariableManager(pInstanceName, fbProperty.Name);
                else
                {
                    int index = VariableManager.FBInstances.IndexOf(pInstanceName);
                    VariableManager.FBInstances.RemoveAt(index);
                    VariableManager.FBInstances.AddFbToVariableManager(pInstanceName, fbProperty.Name);
                }
            }
            else
            {
            }

            //    fbinstance = (FBInstance)verifier.VariableManager.FindVariable(instanceName);
        }

        public void Load(XmlNode node)
        {
            CanRefresh = false;
            Ladder.Clear();
            if (OnClearLadder != null)
                OnClearLadder(this);

            LoadElement(node.FirstChild, Ladder);
            CanRefresh = true;
        }

        public void GoToUp()
        {
            if (Current == null)
            {
                return;
            }
            if (Current.Father != null)
            {
                Current = (LadderElement) Current.Father;
            }
        }

        public void DeselectAll()
        {
            Ladder.DeSelect();
//            FS electedList.Clear();
            Current = null;
        }

        public override bool Check(ErrorElementCollection list)
        {
            bool result = LadderCompiler.Check();

            Ladder.getCheckErrorsRecursive(list);
            return result;
        }

        public override bool Compile(BodyContainer bodyContainer, ErrorElementCollection list,
                                     out Dictionary<string, string> generatedCode, ref Position bodyPos)
        {
            new Dictionary<string, string>();
            //if (!Ladder.Check())
            //    return false;
            return LadderCompiler.Compile(list, out generatedCode, CodeMapping, ref bodyPos);
        }

        //public void errorsList_AfterInsertedError(object sender, EditorErrorElementBase item)
        //{
        //    OccurErrorArgs args;
        //    args = new OccurErrorArgs();
        //    args.ParentBody = this;
        //    args.Error = item;
        //    //OnOccurError(args);
        //}

        protected override List<string> getReferredFFBs()
        {
            return Ladder.getRefferedFFBs();
        }

        public override Body Clone()
        {
            var clone = new BodyLD(Parent, VariableManager.Clone());
            //clone.Ladder = Ladder.Cl
            return clone;
        }

        public override List<BreakPointDetail> getBreakPoints()
        {
            var res = new List<BreakPointDetail>();
            foreach (LadderElement elem in Ladder.Elements)
                if (elem.BreakPoint)
                {
                    var bpdetail = new BreakPointDetail();
                    if (editor != null && Editor.MonitoredInstance != null &&
                        Editor.MonitoredInstance is FbdFunctionBlock)
                        bpdetail.FbInstance = (FbdFunctionBlock) Editor.MonitoredInstance;
                    else
                    {
                        bpdetail.FbInstance = null;                         
                    }

                    bpdetail.ProgrammingLocation = new LadderProgrammingLocation(this, elem);
                    res.Add(bpdetail);
                }
            return res;
        }

        public override Page GetPage()
        {
            if (Page != null && !Page.IsDisposed)
                return Page;
            Page = new Page
                       {
                           Editor = new LadderEditor(this, PouBase.VariableManager)
                                        {
                                            PropertyGrid = MainManager.PropertyGrid
                                        }
                       };
            EditorBase = Page.Editor;
            Page.Text = Page.Editor.BodyBase.BodyName;
            return Page;
        }

        public override void RenameVariableInstances(string oldVarName, string NewVarName,
                                                     CompositeUndoRedoAction compAction)
        {
            try
            {
                foreach (LadderElement le in Ladder.Elements)
                {
                    le.RenameVariableInstances(oldVarName, NewVarName, compAction);
                    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                    le.ApplyRenameVariable(oldVarName, NewVarName, compAction);
                }
                if (Ladder != null && Ladder.Editor != null)
                    Ladder.Editor.Refresh();
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("RemoveBlockInstanceParameter", e);
            }
        }

        public override void RemoveVariableInstances(string varName, CompositeUndoRedoAction compAction)
        {
            try
            {
                for (int w = Ladder.Elements.Count - 1; w >= 0; w--)
                {
                    LadderElement le = Ladder.Elements[w];

                    if ((le is LDCoil &&
                         (string.Equals(((LDCoil)le).BindVariable, varName, StringComparison.CurrentCultureIgnoreCase)) ||
                         (le is LDContact &&
                          (string.Equals(((LDContact)le).BindVariable, varName, StringComparison.CurrentCultureIgnoreCase)))))
                    {
                        if (editor != null)
                        {
                            LadderEditor ed = editor;
                            ed.DeselectAll();
                            le.Select();
                            ed.DeleteSelectedElements();
                        }
                        else
                        {
                            Ladder.Elements.Remove(le);
                        }
                    }
                    //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                    le.ApplyRemoveVariable(varName, compAction);
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("RemoveBlockInstanceParameter", e);
            }
        }

        public override bool IdentifierExists(string identifier)
        {
            foreach (LadderElement le in Ladder.getElements())
                if (le.Name.ToLower() == identifier.ToLower())
                    return true;
            return false;
        }

        public override void RenameBlockInstanceParameter(string pouName, string oldVarName, string NewVarName,
                                                          CompositeUndoRedoAction compAction)
        {
            try
            {
            foreach (LadderElement le in Ladder.Elements)
                if (le is LDFunction_FunctionBlockBase)
                {
                    var ldblock = le as LDFunction_FunctionBlockBase;
                    if (string.Equals(ldblock.PouName, pouName, StringComparison.CurrentCultureIgnoreCase))
                        ldblock.ApplyRenameVariable(oldVarName, NewVarName, compAction);
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("RemoveBlockInstanceParameter", e);
            }
        }

        public override void RemoveBlockInstanceParameter(string pouName, string varName,
                                                          CompositeUndoRedoAction compAction)
        {

            try
            {
                foreach (LadderElement le in Ladder.Elements)
                    if (le is LDFunction_FunctionBlockBase)
                    {
                        var ldblock = le as LDFunction_FunctionBlockBase;
                        if (string.Equals(ldblock.PouName, pouName, StringComparison.CurrentCultureIgnoreCase))
                            ldblock.ApplyRemoveVariable(varName, compAction);
                    }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("RemoveBlockInstanceParameter", e);
            }
        }

        public override void PropagateAddParameter2BlockInstance(string pouName, string varName,
                                                                 CompositeUndoRedoAction compAction)
        {
            try
            {
                foreach (LadderElement le in Ladder.Elements)
                    if (le is LDFunction_FunctionBlockBase)
                    {
                        var ldblock = le as LDFunction_FunctionBlockBase;
                        if (ldblock.Name == pouName)
                            ldblock.ApplyAddVariable(varName, compAction);
                    }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("PropagateAddParameter2BlockInstance",e);
            }
        }

        public override void RetypeBlockInstanceParameter(string pouName, string pVarName, string pVarType)
        {
        }

        public override void ApplyRenamePou(string oldPouName, string newPouName)
        {
            try
            {
                foreach (var elem in Ladder.Elements)
                {
                    try
                    {
                        if (elem is LDFunction_FunctionBlockBase)
                        {
                            var f = elem as LDFunction_FunctionBlockBase;
                            if (f.PouName == oldPouName)
                            {
                               // f.PouName = newPouName;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void PropagateAddBlockInstance(FBInstance fbi, string pouName)
        {
            //throw new NotImplementedException();
        }


        public override void PropagateRemovePouInstance(string blockTag, string pouName)
        {
            //throw new NotImplementedException();
        }


        public override void PropagateRemovePou(string Name)
        {
            //throw new NotImplementedException();
        }

        public override bool ElemNameExists(string pElemName, SFCLDElement ignoreElement,
                                    List<string> otherNewNames)
        {
            foreach (string name in otherNewNames)
                if (!name.ToLowerInvariant().Equals(ignoreElement.Name.ToLowerInvariant()))
                    if (string.Equals(name, pElemName, StringComparison.InvariantCultureIgnoreCase))
                        return true;
            return false;

        }

        public override bool ElemNameExists(string pElemName, SFCLDElement ignoreElem,
                                            SFCLDElementCollection otherLDElementCollection)
        {
            var collec = new List<string>();
            foreach (LadderElement e in Ladder.getElements())
                collec.Add(e.Name.ToLowerInvariant());
            foreach (LadderElement elem in otherLDElementCollection)
            {
                collec.Add(elem.Name.ToLowerInvariant());
                foreach (LadderElement e in elem.getElements())
                    collec.Add(e.Name.ToLowerInvariant());
            }

            return ElemNameExists(pElemName, ignoreElem, collec);
        }

        public override bool ElemNameExists(string pElemName, SFCLDElement ignoreElement)
        {
            var OtherLadderElementCollection = new SFCLDElementCollection();
            return ElemNameExists(pElemName, ignoreElement, OtherLadderElementCollection);
        }

        public static List<string> GetDependentPous(XmlNode node)
        {
            throw new NotImplementedException();
        }
    }
}
