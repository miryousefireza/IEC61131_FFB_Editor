using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.SFC.Compiler;
using DXS.PCE.FFB.SFCLD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

//

namespace DXS.PCE.FFB.SFC
{
    [Serializable]
    public class BodySFC : BodySFCLD
    {
        #region Constructors

        public BodySFC(BodyContainer bodyContainer, VariableManager manager)
            : base(bodyContainer)
        {
            SFC = new SFC(manager, this);
            SfcCompiler = new SFCCompiler(this);
            SetLoadedVersion(new SFCFullVersion(this));
        }

        public BodySFC(XmlNode node, VariableManager manager, BodyContainer bodyContainer)
            : base(node, bodyContainer, bodyContainer as PouBase)
        {
            SFC = new SFC(manager, this);
            LoadFrom(node.FirstChild, VariableManager);
            SfcCompiler = new SFCCompiler(this);
            SetLoadedVersion(new SFCFullVersion(this));
            //CreatedLocalVariablesForTransitionsForce();
        }

        public override FullVersion FullVersion
        {
            get
            {
                var sfcFullVersion = new SFCFullVersion(this);
                sfcFullVersion.Logical = bodyVersion;
                sfcFullVersion.Graphical = GraphicalVersion;
                sfcFullVersion.VariableRelated = VariableManager.Version;
                return sfcFullVersion;
            }
            set { base.FullVersion = value; }
        }

        #endregion

        #region Fields

        private SFCEditor editor;
        private bool FCanRefresh;
        private SFCElement FCurrent;
        private string FPOUName;
        private PouType FPOUType;

        private ArrayList FSelectedList = new ArrayList();
        private SFC sfc;
        private SFCCompiler sfcCompiler;

        #endregion

        #region Properties

        public SFCCompiler SfcCompiler
        {
            get { return sfcCompiler; }
            set { sfcCompiler = value; }
        }

        public bool CanRefresh
        {
            get { return FCanRefresh; }
            set { SetCanRefresh(value); }
        }

        public string POUName
        {
            get { return FPOUName; }
            set {
                if (string.IsNullOrEmpty(FPOUName) && PouBase != null)
                    FPOUName = PouBase.Name;

                FPOUName = value; }
        }

        internal PouType POUType
        {
            get { return FPOUType; }
            set { FPOUType = value; }
        }

        internal SFC SFC
        {
            get { return sfc; }
            set { sfc = value; }
        }

        [Browsable(false)]
        public override List<Body> DependentUserdefinedBodies
        {
            get
            {
                var result = base.DependentUserdefinedBodies;
                foreach (SFCAction action in PouBase.Actions)
                    result.Add(action.Body);
                foreach (Transition transition in PouBase.Transitions)
                    result.Add(transition.Body);
                return result;
            }
        }
        public override bool ShowExecutionOrder
        {
            set
            {
                foreach (SFCAction action in PouBase.Actions)
                {
                    action.Body.ShowExecutionOrder = value;
                }
                foreach (Transition transition in PouBase.Transitions)
                {
                    transition.Body.ShowExecutionOrder = value;
                }
            }
        }

        //private ActionCollection FActionList = new ActionCollection();
        //public ActionCollection ActionList
        //{
        //    get
        //    {
        //        return FActionList;
        //    }
        //    set
        //    {
        //        FActionList = value;
        //    }
        //}

        //private TransitionCollection FTransitionList = new TransitionCollection();
        //public TransitionCollection TransitionList
        //{
        //    get
        //    {
        //        return FTransitionList;
        //    }
        //    set
        //    {
        //        FTransitionList = value;
        //    }
        //}
        internal SFCElement Current
        {
            get { return FCurrent; }
            set { SetCurrent(value); }
        }

        public SFCElement CurrentElement
        {
            get { return FCurrent; }
        }

        public ArrayList SelectedList
        {
            get { return FSelectedList; }
            set { FSelectedList = value; }
        }

        public override VariableManager VariableManager
        {
            get { return SFC.VariableManager; }
            set { SFC.VariableManager = value; }
        }

        public SFCEditor Editor
        {
            get { return editor; }
            set
            {
                editor = value;
//                if(undoManager == null)
//                    undoManager = new UndoRedoStack();
            }
        }

        public override List<ProgrammingToolsElement> Elements
        {
            get { return sfc.ElementsBase; }
        }
        public List<string> ElementNames
        {
            get { return sfc.ElementNames; }
        }
       
        #endregion

        #region Static Methods

        public static BodySFC CreateNewSFCBlock(string name)
        {
            var pou = new PouBase(name, PouType.FunctionBlock, BlockPouTypeEnum.FlexibeFunctionBlock);
            pou.Category = "User Defined";
            pou.Body = CreateBody(pou, BodyTypeEnum.SFC, pou.VariableManager);
//            pou.Version = new FullVersion();
            BlockDepository.Instance.AddPou(pou /*, FunctionBlockDepository.DefaultManIdDevId*/);
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodySFC;
        }

        #endregion

        #region Methods

        #endregion

        #region Event Fields

        private TNotifyEvent FOnCurrentNil;
        private TNotifyEvent FOnCurrentSet;
        private TOnDeleteElement FOnDeleteElement;
        private TNotifyEvent FOnRightClick;

        #endregion

        #region Events

        public event Refresh OnRefresh;
        public event CreateElement OnCreateElement;
        public event CreateAStep OnCreateStep;

        #endregion

        #region delegates

        public delegate void CreateAStep(object Sender);

        public delegate void CreateElement(object Sender);

        public delegate void Refresh(object Sender);

        #endregion

        #region EventHandlers

        #endregion

        #region Events

        public TNotifyEvent OnCurrentNil
        {
            get { return FOnCurrentNil; }
            set { FOnCurrentNil = value; }
        }

        public TNotifyEvent OnCurrentSet
        {
            get { return FOnCurrentSet; }
            set { SetOnCurrentSet(value); }
        }

        public TOnDeleteElement OnDeleteElement
        {
            get { return FOnDeleteElement; }
            set { SetOnDeleteElement(value); }
        }

        public TNotifyEvent OnRightClick
        {
            get { return FOnRightClick; }
            set { SetOnRightClick(value); }
        }

        #endregion

        public override IContainerElement Container
        {
            get { return SFC; }
            set
            {
                if (!(value is SFC))
                    return;
                SFC = (SFC) value;
            }
        }

        public override IEditor EditorBase
        {
            get { return Editor; }
            set
            {
                if (value is SFCEditor)
                    Editor = value as SFCEditor;
            }
        }

        public override List<PouBase> DependentUserDefinedPous
        {
            get { return new List<PouBase>(); }
        }

        public override List<IBlockInstance> BlockInstances
        {
            get
            {
                var res = new List<IBlockInstance>();
                foreach (Body body in PouBase.NestedBodies)
                    res.AddRange(body.BlockInstances);
                return res;
            }
        }

        public override IContainerElement ContainerElement
        {
            get { return SFC; }
        }

        public void SetCurrent(SFCElement Value)
        {
            FCurrent = Value;
            if (!FCanRefresh)
            {
                return;
            }
            if (FCurrent == null)
            {
                if (FOnCurrentNil != null)
                {
                    FOnCurrentNil(this);
                }
            }
            else
            {
                if (FOnCurrentSet != null)
                {
                    FOnCurrentSet(this);
                }
            }
        }


        protected override void LoadFrom(XmlNode parent, VariableManager vm)
        {
            VariableManager.ImplicitLocalVars.Clear();
            Load(parent);
            SfcCompiler = new SFCCompiler(this);
        }

        //public ErrorElementCollection ErrorsList
        //{
        //    get { return errorsList; }
        //    set { errorsList = value; }
        //}

        public override bool Check(ErrorElementCollection list)
        {
            //list.AfterInsertedError -= new ChangeItem(errorsList_AfterInsertedError);
            //list.AfterInsertedError += new ChangeItem(errorsList_AfterInsertedError);

          //  CheckUnusedVariables(list); //checks if there are some unused variables
            bool result = SFC.Check(list);
            //result &= SfcCompiler.Check();
//            ErrorsList.Clear();
            //       SFC.getCheckErrorsRecursive(list);
            return result;
        }

        private void CheckUnusedVariables(ErrorElementCollection list)
        {
            List<VariableBase> varList = VariableManager.GetInputOutputVars();
            List<VariableBase> localVars = VariableManager.GetVariablesList(VariableClass.Local, "");

            AddLocalVariablesToList(localVars, varList);
            string relatedPouName = BodyName;
            foreach (VariableBase variableBase in varList)
            {
                try
                {
                    if ((variableBase.Name != "ENO") && (variableBase.Name != "ENI"))
                    {
                        bool isUsed;
                        isUsed = SearchCurrentPou(variableBase, relatedPouName);
                        if (!isUsed)
                        {
                            string errorMessage = variableBase.VarClass + " variable " + variableBase.Name + " has not been used in " + relatedPouName;
                            var er = new GraphicalErrorElement(errorMessage, this);
                            //er.ErrorWarningType = ErrorWarningTypeEnum.Error;
                            er.ErrorWarningType = ErrorWarningTypeEnum.Warning;
                            er.Description = errorMessage;
                            list.Add(er);
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        private void AddLocalVariablesToList(List<VariableBase> LocalVars, List<VariableBase> varList)
        {
            foreach (VariableBase locVar in LocalVars)
            {
                varList.Add(locVar);
            }
        }

        private bool SearchCurrentPou(VariableBase variableBase, string relatedFBDName)
        {
            bool isUsed = false;
            var newList =
                ProjectSearcher.Search(SearchArg.Variable, ProjectExplorer.XmlTreeNodeType.Project.Instance.Node,
                                       "\\b" + variableBase.Name + "\\b", null, null);
            foreach (SearchedProjectItem item in newList)
            {
                if (item.RelatedNode.Text == relatedFBDName)
                    isUsed = true;
            }
            return isUsed;
        }

        public override bool Compile(BodyContainer bodyContainer, ErrorElementCollection errorList,
                                     out Dictionary<string, string> generatedCode, ref Position bodyPos)
        {
            generatedCode = new Dictionary<string, string>();

            //if (!Check(errorList))
            //    return false;
            bool result = sfcCompiler.Compile(errorList, out generatedCode);
            return result;
        }

        public void Load(XmlNode node)
        {
            CanRefresh = false;
//            ((UndoManager)UndoManager).Disable();
            ClearSFC(false);
//            ((UndoManager)UndoManager).Disable();
            LoadElement(node.FirstChild);
            //GotoUp();
//            ((UndoManager)UndoManager).Enable();
            CanRefresh = true;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            //create parent node
            XmlElement bodyNode = doc.CreateElement("ParentBody");

            XmlElement sfcBodyNode = doc.CreateElement("SFC");
            Store(doc, sfcBodyNode);
            bodyNode.AppendChild(sfcBodyNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, bodyNode);

            XmlHandler.AddAttribute(doc, bodyNode, "version", FullVersion.ToString());
            node.AppendChild(bodyNode);
        }

        //save ParentBody
        public void Store(XmlDocument doc, XmlElement node)
        {
            //Starting a root element
            XmlElement sfcNode = doc.CreateElement("FarineSFCDocument");

            //Addinh attribute to root
            XmlHandler.AddAttribute(doc, sfcNode, "POUType", FarinehConvert.POUTypeToString(POUType));
            XmlHandler.AddAttribute(doc, sfcNode, "POUName", POUName);

            // adding other element to root

            SaveElement(doc, sfcNode, SFC);
            //SaveActionList(doc, sfcNode);
            //SaveTransitionList(doc, sfcNode);
            //Endding a root
            node.AppendChild(sfcNode);
        }

        public void SaveElement(XmlDocument doc, XmlElement parentNode, SFCElement Element)
        {
            XmlElement newNode;
            try
            {
                //saving recursivly the elements of "Element" 
                foreach (SFCElement elem in Element.SubElements)
                {
                    //SFCElement elem = Element.SubElements[I];

                    //Saving Child of element[i]
                    //if (newNode != null)
                    newNode = elem.SaveElement(doc);
                    if (newNode != null)
                        SaveElement(doc, newNode, elem);

                    //ending Element[i]
                    if (newNode != null) parentNode.AppendChild(newNode);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        public void LoadElement(XmlNode Node)
        {
            try
            {
                switch (Node.Name)
                {
                    case "FarineSFCDocument":
                        FPOUType = FarinehConvert.StringToPOUType(Node.Attributes[0].Value);
                        FPOUName = Node.Attributes[1].Value;
                        break;
                    case "Branch":
                        AddBranch();
                        break;
                    case "Step":
                        var step = AddStep(TStepType.MedianStep);
                        foreach (XmlAttribute xmlAttribute in Node.Attributes)
                        {
                            switch (xmlAttribute.Name)
                            {
                                case "Name":
                                    CurrentElement.Name = xmlAttribute.Value;
                                    break;
                                case "Variable":
                                    step.Variable = xmlAttribute.Value;
                                    break;
                                case "Type":
                                    step.StepType =
                                        BaseTypes.StringToStepType(xmlAttribute.Value);
                                    break;
                                case "Comment":
                                    step.Comment = xmlAttribute.Value;
                                    break;
                            }
                        }
                        AddStep(step);
                        break;
                    case "ActionBlock":
                        AddActionBlock();
                        var actionBlock = CurrentElement as SFCActionBlock;
                        foreach (XmlAttribute xmlAttribute in Node.Attributes)
                        {
                            switch (xmlAttribute.Name)
                            {
                                case "ActionName":
                                    CurrentElement.Variable = xmlAttribute.Value;
                                    break;
                                case "Name":
                                    CurrentElement.Name = xmlAttribute.Value;
                                    break;
                                case "Type":
                                    if (actionBlock != null)
                                        actionBlock.IsBooleanAction = xmlAttribute.Value == "Boolean";
                                    break;
                                case "Qualifier":
                                    if (actionBlock != null)
                                        actionBlock.ActionQualifier =
                                            BaseTypes.StringToActionQualifier(xmlAttribute.Value);
                                    break;
                                case "ActionTime":
                                    if (actionBlock != null) actionBlock.ActionTime = xmlAttribute.Value;
                                    break;
                                case "Comment":
                                    CurrentElement.Comment = xmlAttribute.Value;
                                    break;
                            }
                        }
                        break;
                    case "MacroStep":
                        AddMacroStep();
                        foreach (XmlAttribute xmlAttribute in Node.Attributes)
                        {
                            switch (xmlAttribute.Name)
                            {
                                case "Variable":
                                    CurrentElement.Variable = xmlAttribute.Value;
                                    break;
                                case "Type":
                                    ((SFCMacroStep) (CurrentElement)).MacroStepType =
                                        BaseTypes.StringToMacroStepType(xmlAttribute.Value);
                                    break;
                                case "Comment":
                                    CurrentElement.Comment = xmlAttribute.Value;
                                    break;
                            }
                        }
                        break;
                    case "Transition":
                        AddTransition();
                        var SFCTransition = (SFCTransitionBlock) (CurrentElement);
                        foreach (XmlAttribute xmlAttribute in Node.Attributes)
                        {
                            switch (xmlAttribute.Name)
                            {
                                case "Variable":
                                    CurrentElement.Variable = xmlAttribute.Value;
                                    break;
                                case "Name":
                                    CurrentElement.Name = xmlAttribute.Value;
                                    break;
                                case "Condition":
                                    SFCTransition.Condition = xmlAttribute.Value;
                                    break;
                                case "Negate":
                                    SFCTransition.Negate = bool.Parse(xmlAttribute.Value);
                                    break;
                                case "IsBooleanTransition":
                                    try
                                    {
                                        SFCTransition.IsBooleanTransition = bool.Parse(xmlAttribute.Value);
                                    }
                                    catch (Exception e)
                                    {
                                        MainManager.WriteError(e);
                                    }
                                    break;
                                case "Comment":
                                    CurrentElement.Comment = xmlAttribute.Value;
                                    break;
                            }
                            if (SFCTransition.Condition == "")
                            {
                                SFCTransition.Condition = CurrentElement.Variable;
                            }
                        }
                        break;
                    case "Jump":
                        AddJump();
                        var sfcJump = CurrentElement as SFCJump;
                        foreach (XmlAttribute xmlAttribute in Node.Attributes)
                        {
                            switch (xmlAttribute.Name)
                            {
                                case "Variable":
                                    if (sfcJump != null) sfcJump.Variable = xmlAttribute.Value;
                                    break;
                                case "JumpPosition":
                                    if (sfcJump != null) sfcJump.Reverse = xmlAttribute.Value == "Left";
                                    break;
                                case "Comment":
                                    if (sfcJump != null) sfcJump.Comment = xmlAttribute.Value;
                                    break;
                            }
                        }
                        break;
                    case "Loop":
                        AddLoop();
                        for (int I = 0; I <= Node.Attributes.Count - 1; I++)
                        {
                            switch (Node.Attributes[I].Name)
                            {
                                case "Variable":
                                    CurrentElement.Variable = Node.Attributes[I].Value;
                                    break;
                                case "Comment":
                                    CurrentElement.Comment = Node.Attributes[I].Value;
                                    break;
                            }
                        }
                        break;
                    case "ORBranch":
                        AddORBranch();
                        for (int I = 0; I <= Node.Attributes.Count - 1; I++)
                        {
                            switch (Node.Attributes[I].Name)
                            {
                                case "Comment":
                                    CurrentElement.Comment = Node.Attributes[I].Value;
                                    break;
                            }
                        }
                        break;
                    case "ANDBranch":
                        AddANDBranch();
                        for (int I = 0; I <= Node.Attributes.Count - 1; I++)
                        {
                            switch (Node.Attributes[I].Name)
                            {
                                case "Comment":
                                    CurrentElement.Comment = Node.Attributes[I].Value;
                                    break;
                            }
                        }
                        break;
                    case "OR":
                        AddOR();
                        for (int I = 0; I <= Node.Attributes.Count - 1; I++)
                        {
                            switch (Node.Attributes[I].Name)
                            {
                                case "Comment":
                                    CurrentElement.Comment = Node.Attributes[I].Value;
                                    break;
                            }
                        }
                        break;
                    case "AND":
                        AddAND();
                        for (int I = 0; I <= Node.Attributes.Count - 1; I++)
                        {
                            switch (Node.Attributes[I].Name)
                            {
                                case "Comment":
                                    CurrentElement.Comment = Node.Attributes[I].Value;
                                    break;
                            }
                        }
                        break;
                    case "Comment":
                        AddComment();
                        CurrentElement.Variable = Node.Attributes[0].Value;
                        break;
                    default:
                        return;
                }
                foreach (XmlElement childNode in Node.ChildNodes)
                {
                    if (childNode.NodeType == XmlNodeType.Element)
                    {
                        LoadElement(childNode);
                    }
                }
                if (Current != null && Current.Father != null)
                    Current = (SFCElement) Current.Father;
                //if( !(CurrentElement is SFC ))
                // CurrentElement.AttachTo(SFC);
            }
            catch (Exception e)
            {
                MainManager.WriteError(BodyName+".Load", e);
            }
        }

        public void AddORBranch()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateORBranch();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddOR()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateOR();
            AElement.Clear();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddANDBranch()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateANDBranch();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddAND()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateAND();
            AElement.Clear();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddTransition()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateTransition();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddStep(SFCStep step)
        {
            if (Current.Accepts(step))
            {
                Current.Add(step, true);
                Current = step;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public SFCStep AddStep(TStepType pStepType)
        {
            return CreateStep(TStepType.MedianStep);
        }

        public void AddMacroStep()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateMacroStep();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddActionBlock()
        {
            if (Current == null)
            {
                return;
            }
            var AElement = CreateActionBlock();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddActionBlock(SFCActionBlock actionBlock)
        {
            if (Current == null)
            {
                return;
            }
            SFCActionBlock AElement = CreateActionBlock();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddJump()
        {
            if (Current == null)
            {
                return;
            }
            SFCJump AElement = CreateJump();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddLoop()
        {
            if (Current == null)
            {
                return;
            }
            SFCLoop AElement = CreateLoop();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddComment()
        {
            if (Current == null)
            {
                return;
            }
            SFCComment AElement = CreateComment();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void AddBranch()
        {
            if (Current == null)
            {
                return;
            }
            SFCBranch AElement = CreateBranch();
            if (Current.Accepts(AElement))
            {
                Current.Add(AElement, true);
                Current = AElement;
                if (OnRefresh != null)
                    OnRefresh(this);
            }
        }

        public void SetOnCurrentSet(TNotifyEvent Value)
        {
            FOnCurrentSet = Value;
        }

        public void SetOnRightClick(TNotifyEvent Value)
        {
            FOnRightClick = Value;
        }

        public void SetOnDeleteElement(TOnDeleteElement Value)
        {
            FOnDeleteElement = Value;
        }

        public void SetCanRefresh(bool Value)
        {
            FCanRefresh = Value;
            if (OnRefresh != null)
                OnRefresh(this);
        }

        public void ClearSFC(bool addDefSteps)
        {
//            ((UndoManager)UndoManager).Disable();
            DeselectAll();
            SFC.Clear(addDefSteps);
            //ActionList.Clear();
            //TransitionList.Clear();
            Current = SFC;
//            ((UndoManager)UndoManager).Enable();
            if (OnRefresh != null)
                OnRefresh(this);
        }

        public void DeselectAll()
        {
            SFC.DeSelect();
            FSelectedList.Clear();
            Current = null;
        }

        internal void SetEditor(SFCEditor pSFCEditor)
        {
            List<SFCElement> elements;
            elements = SFC.getElements();
            foreach (SFCElement elem in elements)
                elem.Editor = pSFCEditor;
            Editor = pSFCEditor;
        }

        //public void errorsList_AfterInsertedError(object sender, EditorErrorElementBase item)
        //{
        //    OccurErrorArgs args;
        //    args = new OccurErrorArgs();
        //    args.ParentBody = this;
        //    args.Error = item;
        //    OnOccurError(args);
        //}

        public override Body Clone()
        {
            var clone = new BodySFC(Parent, VariableManager.Clone());
            clone.SFC = SFC.Clone(clone);
            return clone;
        }

        public bool DeleteActionInstances(string pActionName)
        {
            foreach (SFCElement elem in SFC.Elements)
                if (elem is SFCActionBlock)
                {
                    var ac = elem as SFCActionBlock;
                    if (ac.ActionBlock == pActionName)
                    {
                        ac.ActionBlock = "";
                        //SFC.DeSelectAll();
                        //ac.Select();
                        //SFC.DeleteSelectedElements();
                        if (editor != null)
                        {
                            editor.RefreshSFC(this, true);
                        }
                        return true;
                    }
                }
            return false;
        }

        public bool DeleteTransitionInstances(string pTransitionName)
        {
            foreach (SFCElement elem in SFC.Elements)
                if (elem is SFCTransitionBlock)
                {
                    var tr = elem as SFCTransitionBlock;
                    if (tr.Condition == pTransitionName)
                    {
                        tr.Condition = "";
                        //SFC.DeSelectAll();
                        //tr.Select();
                        //SFC.DeleteSelectedElements();
                        if (editor != null)
                        {
                            editor.RefreshSFC(this, true);
                        }
                        return true;
                    }
                }
            return false;
        }

        public bool RenameActionInstances(string pActionName, string NewActionName)
        {
            foreach (SFCElement elem in SFC.Elements)
                if (elem is SFCActionBlock)
                {
                    var ac = elem as SFCActionBlock;
                    if (ac.ActionBlock == pActionName)
                    {
                        ac.ActionBlock = NewActionName;
                        if (editor != null)
                        {
                            editor.RefreshSFC(this, true);
                        }
                        return true;
                    }
                }
            return false;
        }

        public bool RenameTransitionInstances(string pTransitionName, string newTransitionName)
        {
            foreach (SFCElement elem in SFC.Elements)
                if (elem is SFCTransitionBlock)
                {
                    var tr = elem as SFCTransitionBlock;
                    if (tr.Condition == pTransitionName)
                    {
                        tr.Condition = newTransitionName;
                        if (editor != null)
                        {
                            editor.RefreshSFC(this, true);
                        }
                        return false;
                    }
                }
            return true;
        }


        public override void PropagateRemovePouInstance(string blockTag, string pouName)
        {
            //throw new System.NotImplementedException();
        }

        public override List<BreakPointDetail> getBreakPoints()
        {
            var res = new List<BreakPointDetail>();
            foreach (SFCElement elem in SFC.Elements)
            {
                var bpdetail = new BreakPointDetail();
                if (editor != null && Editor.MonitoredInstance != null && editor.MonitoredInstance is FbdFunctionBlock)
                    bpdetail.FbInstance = (FbdFunctionBlock) editor.MonitoredInstance;
               

                bpdetail.ProgrammingLocation = new SfcProgrammingLocation(this, elem);
            }
            return res;
        }

        public override Page GetPage()
        {
            if (Page != null && !Page.IsDisposed)
            {
                return Page;
            }
            if (PouBase.Locked)
                return null;
            Page = new Page();
            Page.Editor = new SFCEditor(this, PouBase.VariableManager);
            Page.Editor.PropertyGrid = MainManager.PropertyGrid;
            EditorBase = Page.Editor;
            Page.Text = Page.Editor.BodyBase.BodyName;
            return Page;
        }

        public override void RenameVariableInstances(string oldVarName, string newVarName,
                                                     CompositeUndoRedoAction compAction)
        {
            foreach (SFCElement e in SFC.Elements)
            {
                e.UpdateVariableInstance(oldVarName, newVarName, compAction);
                //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                e.ApplyRenameVariable(oldVarName, newVarName, compAction);
            }
        }

        public override void RemoveVariableInstances(string varName, CompositeUndoRedoAction compAction)
        {
            for (int W = sfc.Elements.Count - 1; W >= 0; W--)
            {
                SFCElement e = sfc.Elements[W];
                if (e is SFCTransitionBlock)
                {
                    var t = e as SFCTransitionBlock;
                    if (t.IsBooleanTransition && t.Condition == varName)
                    {
                        if (editor != null)
                        {
                            SFCEditor ed = editor;
                            ed.Selection.Clear();
                            t.Select();
                            ed.DeleteSelectedElements();
                        }
                        else
                        {
                            SFC.Elements.Remove(t);
                        }
                    }
                }
                else if (e is SFCActionBlock)
                {
                    var ac = e as SFCActionBlock;
                    if (ac.IsBooleanAction && ac.ActionBlock == varName)
                    {
                        if (editor != null)
                        {
                            SFCEditor ed = editor;
                            ed.Selection.Clear();
                            ac.Select();
                            ed.DeleteSelectedElements();
                        }
                        else
                        {
                            SFC.Elements.Remove(ac);
                        }
                    }
                }
            }
        }

        public override bool IdentifierExists(string identifier)
        {
            foreach (SFCElement e in SFC.Elements)
                if (e.Name.ToLower() == identifier.ToLower())
                    return true;
            return false;
        }

        public override void RenameBlockInstanceParameter(string pouName, string oldVarName, string NewVarName,
                                                          CompositeUndoRedoAction compAction)
        {
            //       throw new NotImplementedException();
        }

        public override void RemoveBlockInstanceParameter(string pouName, string varName,
                                                          CompositeUndoRedoAction compAction)
        {
            //     throw new NotImplementedException();
        }

        public override void PropagateAddParameter2BlockInstance(string pouName, string varName,
                                                       CompositeUndoRedoAction compAction)
        {
//            throw new NotImplementedException();
        }

        public override void ApplyRenamePou(string oldPouName, string newPouName)
        {
        }

        public override void PropagateAddBlockInstance(FBInstance fbi, string pouName)
        {
            //throw new System.NotImplementedException();
        }


        public override void RetypeBlockInstanceParameter(string pouName, string pVarName, string pVarType)
        {
        }


        //public void CreatedLocalVariablesForTransitionsForce()
        //{
        //    foreach(SFCElement elem in Elements)
        //    {
        //        if(elem is SFCTransitionBlock)
        //        {
        //            CreateRelatedLocalVariable(elem as SFCTransitionBlock);
        //        }
        //    }
        //}

        public override void PropagateRemovePou(string Name)
        {
//            throw new NotImplementedException();
        }

        #region Create Elements

        public SFC CreateSFC()
        {
            var AElement = new SFC(VariableManager, this);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCBranch CreateBranch()
        {
            var AElement = new SFCBranch(SFC);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCOR CreateOR()
        {
            var AElement = new SFCOR(SFC, true);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCORBranch CreateORBranch()
        {
            var AElement = new SFCORBranch(SFC);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCAND CreateAND()
        {
            var AElement = new SFCAND(SFC, true);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCANDBranch CreateANDBranch()
        {
            var AElement = new SFCANDBranch(SFC);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCTransitionBlock CreateTransition()
        {
            var AElement = new SFCTransitionBlock(SFC);
            //AElement.Variable = getNewSFCElemName("true");
            AElement.Condition = "true";
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        //public bool ElemNameExists(string pElemName, int IgnoreId)
        //{
        //    SFCElementCollection OtherSFCElementCollection = new SFCElementCollection();
        //    return ElemNameExists(pElemName, IgnoreId, OtherSFCElementCollection);
        //}
        public bool ElemNameExists(string pElemName, SFCElementCollection OtherSFCElementCollection)
        {
            return ElemNameExists(pElemName, null, OtherSFCElementCollection);
        }

        public override bool ElemNameExists(string pElemName, SFCLDElement IgnoreElem,
                                   SFCLDElementCollection otherLDElementCollection)
        {
            var collec = new SFCElementCollection();
            if (otherLDElementCollection != null)
            {
                foreach (SFCElement elem in otherLDElementCollection)
                {
                    collec.Add(elem);
                    foreach (SFCElement e in elem.getElements())
                    {
                        if (collec.IndexOf(e)<0)
                            collec.Add(e);
                    }
                }

                collec.Add(otherLDElementCollection);
            }
            foreach (SFCElement elem in collec)
                if (elem != IgnoreElem)
                {
                    if (elem.Name != null && elem.Name.ToLower() == pElemName.ToLower())
                    {
                        return true;
                    }
                }
            return false;
        }

        public override bool ElemNameExists(string pElemName, SFCLDElement ignoreElem)
        {
            return SFC.ElementNameExists(pElemName, (SFCElement) ignoreElem);
        }

        public override bool ElemNameExists(string pElemName, SFCLDElement ignoreElem, List<string> otherExistingNames)
        {
            return SFC.ElementNameExists(pElemName, (SFCElement) ignoreElem, otherExistingNames);
        }

        public bool ActionIDExists(int actionId, SFCAction ignoreElem)
        {
            return PouBase.Actions.ActionIdExists(actionId, ignoreElem);
        }

        public SFCStep CreateStep(TStepType stepType)
        {
            var AElement = new SFCStep(SFC);
            AElement.StepType = stepType;
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            AElement.Name = getNewElemName(AElement.ElemTypeName); // "Step" + (steps.Count - 1);
            AElement.Variable = AElement.Name; //"Step_" + (steps.Count - 1);

            AElement.AddVariableToVariableManager();

            if (OnCreateStep != null)
                OnCreateStep(AElement);
            return AElement;
        }

        public void AddVariableToVariableManager(string pVarName, string pTypeName)
        {
            SFC.VariableManager.ImplicitLocalVars.AddVariable(pVarName, pTypeName);
        }

        public SFCActionBlock CreateActionBlock()
        {
            var AElement = new SFCActionBlock(SFC);
            AElement.IsBooleanAction = true;
            AElement.ActionQualifier = TActionQualifier.N;
            AElement.Name = getNewElemName(AElement.ElemTypeName);
            if (OnCreateElement != null)
                OnCreateElement(AElement);
            return AElement;
        }

        public SFCMacroStep CreateMacroStep()
        {
            var tmpMacroStep = new SFCMacroStep(SFC);
            if (OnCreateElement != null)
                OnCreateElement(tmpMacroStep);
            return tmpMacroStep;
        }

        public SFCJump CreateJump()
        {
            var tmpJump = new SFCJump(SFC);
            if (OnCreateElement != null)
                OnCreateElement(tmpJump);
            return tmpJump;
        }

        public SFCLoop CreateLoop()
        {
            var tmpLoop = new SFCLoop(SFC);
            if (OnCreateElement != null)
                OnCreateElement(tmpLoop);
            return tmpLoop;
        }

        public SFCComment CreateComment()
        {
            var tmpComment = new SFCComment(SFC);
            if (OnCreateElement != null)
                OnCreateElement(tmpComment);
            return tmpComment;
        }

        #endregion

        public static List<string> GetDependentPous(XmlNode node)
        {
            return new List<string>();
        }
    }
}
