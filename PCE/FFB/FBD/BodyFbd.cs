using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Xml;
using DXS.PCE.Builder;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Editor;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD
{
    /// <summary>
    /// Represents pou ParentBody which is FBD  type   
    /// </summary>
    [Serializable]
    public class BodyFbd : Body
    {
        #region Fields

        private readonly List<Mapping> stMapping = new List<Mapping>();
        protected Hashtable changedBlocks = new Hashtable();
        private GoFbdEditorBase editor;

        [NonSerialized] private Fbd fbd;

        private BasePOU parsedPou;

        #endregion

        #region Constructors

        public BodyFbd(BodyContainer bodyContainer)
            : base(bodyContainer)
        {
        }

        public BodyFbd(XmlNode node, BodyContainer bodyContainer) : base(node, bodyContainer, null)
        {
            //LoadFrom(node.FirstChild);		
        }

        public BodyFbd(XmlNode node, VariableManager manager, BodyContainer bodyContainer, PouBase pouBase)
            : base(node, bodyContainer, pouBase)
        {
            FBD = new Fbd(manager, this);
            LoadFrom(node.FirstChild, manager);
        }

        public BodyFbd(BodyContainer bodyContainer, VariableManager manager) : base(bodyContainer)
        {
            FBD = new Fbd(manager, this);
            SetLoadedVersion(new FullVersion());
        }

        #endregion

        #region Properties
        public List<Mapping> StMapping
        {
            get { return stMapping; }
        }

        public BasePOU ParsedPou
        {
            get { return parsedPou; }
            set { parsedPou = value; }
        }

        public GoFbdEditorBase Editor
        {
            get { return editor; }
            set
            {
                editor = value;
                if (editor != null)
                    editor.UpdatePinTexts();
            }
        }

        internal Fbd FBD
        {
            get { return fbd; }
            set { fbd = value; }
        }

        public override List<ProgrammingToolsElement> Elements
        {
            get { return fbd.Elements.ElementsBase; }
        }
        public FbdElementCollection FbdElements
        {
            get { return fbd.Elements; }
        }

        public override IContainerElement Container
        {
            get { return FBD; }
            set
            {
                if (!(value is Fbd))
                    return;
                FBD = (Fbd) value;
            }
        }

        public PouBase RelatedPou
        {
            get
            {
                if (Parent is PouBase)
                    return Parent as PouBase;
                if (Parent is SFCAction)
                    return ((SFCAction) Parent).ParentPou;
                if (Parent is Transition)
                    return Parent.VariableManager.Pou;
                return null;
            }
        }

        public List<Mapping> FBD_STMapping
        {
            get { return FBD.FBD_STMapping; }
        }

        public override IEditor EditorBase
        {
            get { return Editor; }
            set
            {
                if (value is GoFbdEditorBase)
                    Editor = value as GoFbdEditorBase;
            }
        }

        public override List<PouBase> DependentUserDefinedPous
        {
            get
            {
                var result = new List<PouBase>();
                foreach (FbdElement elem in fbd.Elements)
                    try
                    {
                        if (elem is FbdFunctionFunctionBlockBase)
                        {
                            var block = elem as FbdFunctionFunctionBlockBase;
                            if (block.Pou != null && block.Pou.UserDefined)
                                result.Add(block.Pou);
                            else
                                continue;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e.Message);
                    }
                return result;
            }
        }

        public override VariableManager VariableManager
        {
            get { return (FBD != null) ? FBD.VariableManager : null; }
            set
            {
                if (FBD != null)
                    FBD.VariableManager = value;
            }
        }


        public IOPinViewableText IOPinViewableText
        {
            get { return FBD.IOPinViewableText; }
            set
            {
                FBD.IOPinViewableText = value;
                if (Editor != null)
                    Editor.UpdatePinTexts();
            }
        }

        public override List<IBlockInstance> BlockInstances
        {
            get
            {
                var res = new List<IBlockInstance>();
                foreach (FbdElement element in FBD.Elements)
                    if (element is FbdFunctionBlock)
                    {
                        var block = (FbdFunctionBlock) element;
                        res.Add(block);
                    }
                return res;
            }
        }

        public override IContainerElement ContainerElement
        {
            get { return FBD; }
        }
        public override bool ShowExecutionOrder
        {
            set
            {

                var bodyFbd = this;
                foreach (FbdElement fbdElem in bodyFbd.Elements)
                {
                    fbdElem.ShowExecOrderForPropertyGrid = value;
                }
            }
        }
        #endregion

        #region Methods
        public ParseElement getParseElement(FbdElement fbdElement)
        {
            foreach (Statement statement in parsedPou.body.statements)
                if (fbdElement.STSourceCodeLocation.IsInside(statement.SourceCodeLocation))
                    return statement;
            return null;
        }

        public List<FBDVariable> getAllFBDVariables()
        {
            var result = new List<FBDVariable>();
            foreach (FbdElement e in FBD.Elements)
                if (e is FBDVariable)
                    result.Add((FBDVariable)e);

            return result;
        }

        public List<FBDExpression> getAllFBDExpressions()
        {
            var result = new List<FBDExpression>();
            foreach (FbdElement e in FBD.Elements)
                if (e is FBDExpression)
                    result.Add((FBDExpression)e);

            return result;
        }

        public List<FbdFunctionBlock> getAllFunctionBlocks(bool isRecursively)
        {
            var result = new List<FbdFunctionBlock>();
            foreach (FbdElement e in FBD.Elements)
                if (e is FbdFunctionBlock)
                {
                    var block = (FbdFunctionBlock)e;
                    result.Add(block);
                    if (isRecursively && block.Pou != null && block.Pou.Body is BodyFbd)
                        result.AddRange(((BodyFbd)block.Pou.Body).getAllFunctionBlocks(isRecursively));
                }

            return result;
        }

        public FbdElement GetElementByName(string name)
        {
            foreach (FbdElement element in Elements)
                if (string.Equals(name, element.Name, StringComparison.InvariantCultureIgnoreCase))
                    return element;
            return null;
        }

        public static BodyFbd CreateNewFBDBlock(string name)
        {
            var pou = new PouBase(name, PouType.FunctionBlock, BlockPouTypeEnum.FlexibeFunctionBlock) { Category = "User Defined" };
            pou.Body = CreateBody(pou, BodyTypeEnum.FBD, pou.VariableManager);
            //new BodyFbd(pou, pou.ContainerVariableManager);
            BlockDepository.Instance.AddPou(pou /*, FunctionBlockDepository.DefaultManIdDevId*/);
            MainManager.Instance.InitializeToolbars(true);
            return pou.Body as BodyFbd;
        }

        protected override void LoadFrom(XmlNode parent, VariableManager vm)
        {
            FBD.VariableManager = vm;
            fbd.LoadElements(parent);
        }
        public static List<string> GetDependentPous(XmlNode parent)
        {
            return Fbd.GetDepenentPous(parent);
        }

        protected virtual string getBodyName()
        {
            return "FBD";
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            base.StoreTo(doc, node);
            //create parent node
            XmlElement bodyNode = doc.CreateElement("ParentBody");

            XmlElement fbdBodyNode = doc.CreateElement(getBodyName());
            FBD.StoreTo(doc, fbdBodyNode);
            bodyNode.AppendChild(fbdBodyNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, bodyNode);

            XmlHandler.AddAttribute(doc, bodyNode, "version", FullVersion.ToString());
            if (LastSuccessfulCheckVersion != null)
                XmlHandler.AddAttribute(doc, bodyNode, "LastSuccessfulCheckVersion", LastSuccessfulCheckVersion.ToString());
            node.AppendChild(bodyNode);
        }

        public SourceCodeLocation GeneratedCodeLocation2STLocation(SourceCodeLocation pGenCodeLocation)
        {
            foreach (Mapping mapping in StMapping)
                if (mapping.GeneratedCodeLocation.IsInside(pGenCodeLocation))
                    return mapping.editorLocation as SourceCodeLocation;
            return null;
        }

        public override bool Compile(BodyContainer bodyContainer, ErrorElementCollection list,
                                     out Dictionary<string, string> pGeneratedCode, ref Position bodyPos)
        {
            bool result = true;
            pGeneratedCode = new Dictionary<string, string>();
            try
            {
                AttachToParser();
                string STCode = FBD.getCode();

                var stMapping = new List<Mapping>();

                pGeneratedCode.Add("STCode", STCode);

                string Message;
                CodeMapping = new List<Mapping>();
                var ep = BlockDepository.Instance.ExpressionParser;
                //         FBD.VariableManager.FBInstances.Clear();
                var vmClone =
                    FBD.VariableManager.Clone(VariableManagerType.Instance);
                var ParentPou = RelatedPou;

                var PouVm = ParentPou.VariableManager;
                FBD.RemoveBlockInstances(vmClone);
                //vmClone.RemoveBlockInstances();
                //ke910821            ParentPou.VariableManager = vmClone;
                ep.VariableManager = vmClone;
                if (
                    !ep.ParseCode(this, vmClone, /* ke FBD.VariableManager */
                                  vmClone, bodyContainer.Name, STCode, out pGeneratedCode, out Message, stMapping,
                                  out parsedPou))
                {
                    //				TextualErrorElement ter = new TextualErrorElement("Syntax Error", args.UnexpectedToken.Location.ColumnNr,args.UnexpectedToken.Location.LineNr, "Unexpected Token \""+args.UnexpectedToken.Text);
                    if (string.IsNullOrEmpty(Message))
                        Message = "Unknown Error In Compile Code of Pou \"" + this.BodyName + "\"";
                    MainManager.WriteError(Message);
                    ParentPou.VariableManager = PouVm;
                    return false;
                }
                ParentPou.VariableManager = PouVm;
                foreach (VariableBase v in ep.Parser.verifier.VariableManager.FBInstances)
                    if (FBD.VariableManager.FBInstances.FindVariable(v.Name) == null)
                        FBD.VariableManager.FBInstances.Add(v.Clone(v.VarCollection));
                result = true;
                foreach (FbdElement elem in FBD.Elements)
                {
                    var mapping = new Mapping(elem);
                    mapping.editorLocation = new GraphicalElementLocation(elem.LocalId);
                    var fbdMappingCLocation =
                        new SourceCodeLocation(new Position(-1, -1), new Position(-1, -1));
                    foreach (Mapping stMappingItem in stMapping)
                    {
                        try
                        {
                            var stCodeLocation = new SourceCodeLocation(
                                new Position(elem.STCodeStartLine, elem.STCodeStartColumn),
                                new Position(elem.STCodeEndLine, elem.STCodeEndColumn));
                            if (stCodeLocation.IsInside(stMappingItem.editorLocation))
                            {
                                if (fbdMappingCLocation.Start.LineNo == -1 ||
                                    fbdMappingCLocation.Start.IsAfter(
                                        ((SourceCodeLocation)stMappingItem.editorLocation).Start))
                                    fbdMappingCLocation.Start =
                                        ((SourceCodeLocation)stMappingItem.GeneratedCodeLocation).Start;

                                if ( /*fbdMappingCLocation.End.LineNo == -1 ||*/
                                    fbdMappingCLocation.End.IsBefore(
                                        ((SourceCodeLocation)stMappingItem.editorLocation).End))
                                    fbdMappingCLocation.End =
                                        ((SourceCodeLocation)stMappingItem.GeneratedCodeLocation).End;
                                mapping.GeneratedCodeLocation = fbdMappingCLocation;
                                CodeMapping.Add(mapping);
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
                // AddDebuggingCode(pGeneratedCode, CodeMapping);
                DeAttachFromParser();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public SourceCodeLocation FBDElement2GeneratedCodeLocation(FbdElement elem)
        {
            return getParseElement(elem).SourceCodeLocation;
        }

        public List<FbdFunctionFunctionBlockBase> getPouInstances(PouBase pPou)
        {
            return getPouInstances(pPou.Name);
        }

        public List<FbdFunctionFunctionBlockBase> getPouInstances(string pouName)
        {
            var res = new List<FbdFunctionFunctionBlockBase>();
            foreach (FbdElement elem in fbd.Elements)
                if (elem is FbdFunctionFunctionBlockBase)
                {
                    var block = elem as FbdFunctionFunctionBlockBase;
                    if (block.Pou != null && block.Pou.Name == pouName)
                        res.Add(block);
                }
            return res;
        }

        public SourceCodeLocation GeneratedCodeLocation2STCodeLocation(SourceCodeLocation GeneratedCodeLocation)
        {
            foreach (Mapping mp in StMapping)
                if (mp.GeneratedCodeLocation.IsInside(GeneratedCodeLocation))
                    return mp.editorLocation as SourceCodeLocation;
            return null;
        }

        public SourceCodeLocation GeneratedCodeLocation2FBDCodeLocation(SourceCodeLocation pSTLocation)
        {
            foreach (Mapping mp in FBD_STMapping)
                if (mp.GeneratedCodeLocation.IsInside(pSTLocation))
                    return mp.editorLocation as SourceCodeLocation;
            return null;
        }

        public override ILocation GeneratedCodeLocation2EditorCodeLocation(SourceCodeLocation GeneratedCodeLocation)
        {
            SourceCodeLocation stCodeLocation =
                GeneratedCodeLocation2STCodeLocation(GeneratedCodeLocation);

            return STCodeLocation2FBDElementLocation(stCodeLocation);
        }

        public override SourceCodeLocation EditorCodeLocation2GeneratedCodeLocation(ILocation EditorCodeLocation)
        {
            if (!(EditorCodeLocation is GraphicalElementLocation))
                return null;
            var gel = EditorCodeLocation as GraphicalElementLocation;
            FbdElement e = FBD.getBlock(gel.Id);
            SourceCodeLocation stLocation = e.STSourceCodeLocation;

            return STCodeLocation2GeneratedCodeLocation(stLocation);
        }

        public SourceCodeLocation STCodeLocation2GeneratedCodeLocation(SourceCodeLocation STCodeLocation)
        {
            foreach (Mapping mapping in StMapping)
                if (mapping.editorLocation.IsInside(STCodeLocation))
                    return (SourceCodeLocation)mapping.GeneratedCodeLocation;

            return null;
        }

        public GraphicalElementLocation STCodeLocation2FBDElementLocation(SourceCodeLocation STCodeLocation)
        {
            foreach (Mapping mapping in FBD_STMapping)
                if (mapping.editorLocation.IsInside(STCodeLocation))
                    return (GraphicalElementLocation)mapping.editorLocation;

            return null;
        }

        protected override List<string> getReferredFFBs()
        {
            return FBD.getRefferedFFBs();
        }

        public override bool Check(ErrorElementCollection list)
        {
            //checks if there are some unused variables in this pou
            // CheckUnusedVariables(list);
            //checks if there are some variables with the same name and different values
            //  CheckTheSameVarsWithDifferentValues(list);
            return FBD.Check(list);
        }

        private void CheckTheSameVarsWithDifferentValues(ErrorElementCollection list)
        {
            var outputList = new List<VariableBase>();
            List<VariableBase> varList = VariableManager.GetInputOutputVars();
            foreach (VariableBase var in varList)
            {
                if (var.VarClass == VariableClass.Output)
                {
                    outputList.Add(var);
                }
            }
            foreach (FbdElement elem in Elements)
            {
                try
                {
                    if (elem is FBDOutputExpression)
                    {
                        var expr = elem as FBDOutputExpression;
                        foreach (VariableBase outVar in outputList)
                        {
                            if (expr.Expression == outVar.Name)
                            {
                                string errorMessage = "Output variable " + outVar.Name +
                                                      " may have two or more values because of OutputExpression " +
                                                      expr.Name;
                                var er = new GraphicalErrorElement(errorMessage, this);
                                //er.ErrorWarningType = ErrorWarningTypeEnum.Error;
                                er.ErrorWarningType = ErrorWarningTypeEnum.Warning;
                                er.Description = errorMessage;
                                list.Add(er);
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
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
                            string errorMessage = variableBase.VarClass + " variable " + variableBase.Name +
                                                  " has not been used in " + relatedPouName;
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
            List<SearchedProjectItem> newList =
                ProjectSearcher.Search(SearchArg.Variable, ProjectExplorer.XmlTreeNodeType.Project.Instance.Node,
                                       "\\b" + variableBase.Name + "\\b", null, null);
            foreach (SearchedProjectItem item in newList)
            {
                if (item.RelatedNode.Text == relatedFBDName)
                    isUsed = true;
            }
            return isUsed;
        }

        public override Body Clone()
        {
            return Clone("");
        }
        public void CopyTo(BodyFbd destBody, string prefixTag)
        {
            try
            {
                foreach (FbdElement fbdElement in fbd.Elements)
                {
                    try
                    {
                        FbdElement cloneElement;
                        if (fbdElement is FbdFunctionBlock)
                        {
                            var fbdFunctionBlock = fbdElement as FbdFunctionBlock;
                            cloneElement = fbdFunctionBlock.Clone(destBody.FBD,
                                                                  prefixTag + "_" + fbdFunctionBlock.BlockTag);
                        }
                        else
                            cloneElement = fbdElement.Clone(destBody.FBD);

                        if (cloneElement is FBDExpression && fbdElement is FBDExpression)
                        {
                            var fbdExpersion = fbdElement as FBDExpression;
                            var cloneExpersion = cloneElement as FBDExpression;
                            if (!string.IsNullOrEmpty(fbdExpersion.Expression))
                            {
                                var blockTag = fbdExpersion.Expression.Split('.');
                                var block = FindFbdElementByTag(blockTag[0]);
                                if (block != null && blockTag.Length > 1)
                                {
                                    var newBlock = destBody.FindFbdElementByLocalId(block.LocalId);
                                    if (newBlock != null && newBlock is FbdFunctionFunctionBlockBase)
                                        cloneExpersion.Expression = ((FbdFunctionFunctionBlockBase)newBlock).BlockTag +
                                                                    "." + blockTag[1];
                                }
                            }
                        }
                        if (cloneElement != null)
                            destBody.FbdElements.Add(cloneElement);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError("Add element to composite instance:", e);
                    }

                }
                foreach (FbdLink fbdLink in this.fbd.FbdLinks)
                {
                    try
                    {
                        var fbdOutputPin = fbdLink.SourceConnection;
                        var fbdInputPin = fbdLink.DestinationConnection;
                        if (fbdOutputPin.Container is FbdFunctionBlock && fbdInputPin.Container is FbdFunctionBlock)
                        {
                            var fbdSourceBlock = (FbdFunctionBlock)fbdOutputPin.Container;
                            var fbdDestBlock = (FbdFunctionBlock)fbdInputPin.Container;
                            var newFbdOutputPin = destBody.FindFbdOutputPin(fbdSourceBlock.BlockTag, fbdOutputPin.Name);
                            var newFbdInputPin = destBody.FindFbdInputPin(fbdDestBlock.BlockTag, fbdInputPin.Name);
                            var fbdNewSourceBlock = (FbdFunctionBlock)newFbdOutputPin.Container;
                            var fbdNewDestBlock = (FbdFunctionBlock)newFbdInputPin.Container;
                            var newFbdLink = new FbdLink(destBody.FBD, null);
                            newFbdLink.LinkLocalId = fbdLink.LinkLocalId;
                            newFbdLink.SourceLocalId = newFbdOutputPin.Container.LocalId;
                            newFbdLink.DestLocalId = newFbdInputPin.Container.LocalId;
                            newFbdLink.DestinationConnection = newFbdInputPin;
                            newFbdLink.SourceConnection = newFbdOutputPin;
                            newFbdInputPin.InputLink = newFbdLink;
                        }
                        else if (fbdOutputPin.Container is FBDInputExpression && fbdInputPin.Container is FbdFunctionBlock)
                        {
                            var fbdExpression = (FBDExpression)fbdOutputPin.Container;
                            var fbdDestBlock = (FbdFunctionBlock)fbdInputPin.Container;

                            var newFbdOutputPin = destBody.FindFbdElementByLocalId(fbdExpression.LocalId);
                            var newFbdInputPin = destBody.FindFbdInputPin(fbdDestBlock.BlockTag, fbdInputPin.Name);

                            var newFbdLink = new FbdLink(destBody.FBD, null);
                            newFbdLink.LinkLocalId = fbdLink.LinkLocalId;
                            newFbdLink.SourceLocalId = newFbdOutputPin.LocalId;
                            newFbdLink.DestLocalId = newFbdInputPin.Container.LocalId;
                            newFbdLink.DestinationConnection = newFbdInputPin;
                            if (fbdOutputPin.Container is FBDInputExpression)
                                newFbdLink.SourceConnection = ((FBDInputExpression)newFbdOutputPin).OutputPin;
                            newFbdInputPin.InputLink = newFbdLink;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError("Create Link for composite instanse:", e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            //PrintInformation("Source FBD");
            //destBody.PrintInformation("Dest FBD");
            //MainManager.WriteInfo("From CopyTo");
            //foreach (FbdFunctionBlock list in destBody.FBD.FunctionBlocks)
            //{
            //    list.PrintConnectedBlockInformation();
            //}
        }

        public FbdOutputPin FindFbdOutputPin(string blockTag, string pinName)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement is FbdFunctionBlock && (fbdElement as FbdFunctionBlock).CopyRefrence == blockTag)
                {
                    foreach (var pin in (fbdElement as FbdFunctionBlock).OutputPins)
                    {
                        if (pin.Name == pinName)
                            return pin;
                    }
                }
            }
            return null;
        }

        public FbdOutputPin FindFbdOutputPin(int localId, string pinName)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement is FbdFunctionBlock && fbdElement.LocalId == localId)
                {
                    foreach (var pin in (fbdElement as FbdFunctionBlock).OutputPins)
                    {
                        if (pin.Name == pinName)
                            return pin;
                    }
                }
            }
            return null;
        }

        public FbdInputPin FindFbdInputPin(int localId, string pinName)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement is FbdFunctionBlock && fbdElement.LocalId == localId)
                {
                    foreach (var pin in (fbdElement as FbdFunctionBlock).InputPins)
                    {
                        if (pin.Name == pinName)
                            return pin;
                    }
                }
            }
            return null;
        }

        public FbdInputPin FindFbdInputPin(string blockTag, string pinName)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement is FbdFunctionBlock && (fbdElement as FbdFunctionBlock).CopyRefrence == blockTag)
                {
                    foreach (var pin in (fbdElement as FbdFunctionBlock).InputPins)
                    {
                        if (pin.Name == pinName)
                            return pin;
                    }
                }
            }
            return null;
        }

        public FBDElementBase FindFbdElementByLocalId(int localId)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement.LocalId == localId)
                    return fbdElement;
            }
            return null;
        }

        public FBDInputExpression FindFbdExpressionByCaption(string caption)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                var inputExpression = fbdElement as FBDInputExpression;
                if (inputExpression != null && inputExpression.Name == caption)
                {
                    return inputExpression;
                }
            }
            return null;
        }

        public FbdFunctionFunctionBlockBase FindFbdElementByTag(string blockTag)
        {
            foreach (FBDElementBase fbdElement in fbd.Elements)
            {
                if (fbdElement is FbdFunctionFunctionBlockBase && ((FbdFunctionFunctionBlockBase)fbdElement).BlockTag == blockTag)
                    return (FbdFunctionFunctionBlockBase)fbdElement;
            }
            return null;
        }

        public void PrintInformation(string infoText)
        {
            MainManager.WriteInfo("");
            MainManager.WriteInfo(infoText);
            MainManager.WriteInfo(FBD.BodyFBD != null ? FBD.BodyFBD.BodyName : "");
            MainManager.WriteInfo("Blocks....");
            foreach (var block in FBD.Blocks)
            {
                MainManager.WriteInfo(block.BlockTag);

                foreach (FbdElement element in block.ConnectedRHSBlocks)
                {
                    if (element is FbdFunctionBlock)
                        MainManager.WriteInfo("----------------ConnectedRHSBlocks of " + block.BlockTag + " is:" + ((FbdFunctionBlock)element).BlockTag);
                }
                foreach (FbdElement element in block.ConnectedLHSBlocks)
                {
                    if (element is FbdFunctionBlock)
                        MainManager.WriteInfo("----------------ConnectedLHSBlocks of " + block.BlockTag + " is:" + ((FbdFunctionBlock)element).BlockTag);
                }

            }
            MainManager.WriteInfo("");
            MainManager.WriteInfo("---------FBD Links---------");
            foreach (FbdLink list in FBD.FbdLinks)
            {
                MainManager.WriteInfo("Sorce-->" + list.SourceFunctionBlock.BlockTag + ":" + list.SourceConnection.Name + "\t" + "Dest-->" +
                                      list.DestinationFunctionBlock.BlockTag + ":" + list.DestinationConnection.Name);
            }
            MainManager.WriteInfo("------------------------------------------------");
        }

        public Body Clone(string prefixTag)
        {
            var cloneVM = FBD.VariableManager.Clone(VariableManagerType.Pou);
            var clone = new BodyFbd(Parent, cloneVM);

            CopyTo(clone, prefixTag);
            return clone;
        }

        public override List<BreakPointDetail> getBreakPoints()
        {
            var res = new List<BreakPointDetail>();
            // throw new Exception("The method or operation is not implemented.");
            foreach (FbdElement elem in FBD.Elements)
                if (elem.BreakPoint)
                {
                    var bpdetail = new BreakPointDetail();
                    if (Editor != null && Editor.MonitoredInstance != null &&
                        Editor.MonitoredInstance is FbdFunctionBlock)
                        bpdetail.FbInstance = (FbdFunctionBlock)Editor.MonitoredInstance;
                   
                    bpdetail.ProgrammingLocation = new FbdProgrammingLocation(this, elem);
                    res.Add(bpdetail);
                }
            return res;
        }

        public override Page GetPage()
        {
            try
            {
                if (PouBase.Locked)
                    return null;
                if (Page != null && !Page.IsDisposed)
                {
                    page.Text = BodyName;
                    if (page.Editor != null)
                        page.Editor.UndoManager.OnUndoStackChanged();
                    if (Editor == null)
                    {
                        Editor = new GoFbdEditorBase(this, PouBase.VariableManager);
                        page.Editor = Editor;
                    }

                    return page;
                }
                Page = new Page();
                page.Text = PouBase.Name;
                var gofbEditor = new GoFbdEditorBase(this, PouBase.VariableManager);
                Page.Text = ParentBody.BodyName;
                Page.Editor = gofbEditor;
                if (page.Editor != null)
                    Page.Editor.PropertyGrid = MainManager.PropertyGrid;
                //gofbEditor.Left -= 250;
                //gofbEditor.Width += 250;
                EditorBase = Page.Editor;
                return Page;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }


        protected static void RescaleEditor(GoFbdEditorBase gofbEditor)
        {
            gofbEditor.RescaleToFit();
            gofbEditor.RescaleWithCenter(gofbEditor.DocScale,
                                         new PointF(gofbEditor.DocExtent.Width / 2f, gofbEditor.DocExtent.Height / 2f));
        }


        public override bool IdentifierExists(string identifier)
        {
            foreach (FbdElement e in FBD.Elements)
                if (e is FbdFunctionBlock)
                {
                    var block = e as FbdFunctionBlock;
                    if (block.BlockTag.ToLower() == identifier.ToLower())
                        return true;
                }
            return false;
        }

        private static void ReplaceExpression(FBDExpression expression, string oldText, string newText)
        {
            if (expression == null || string.IsNullOrEmpty(oldText) || string.IsNullOrEmpty(newText)/*||oldText.IndexOf(".")<0*/)
                return;

            try
            {
                var backup = expression.Expression;
                if (!expression.Expression.Contains("."))
                {
                    if (string.Equals(expression.Expression, oldText, StringComparison.InvariantCultureIgnoreCase))
                    {
                        var p = expression.ParentBody.GetPage();
                        DesktopManager.Instance.OpenEditor(p, "", null);
                        expression.ExpressionInteractive = newText;
                    }
                    return;
                }
                var parts = expression.Expression.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
                var result = "";
                bool expReplaced = false;
                for (int i = 0; i < parts.Length; i++)
                {
                    if (string.Equals(parts[i], oldText, StringComparison.InvariantCultureIgnoreCase))
                    {
                        expReplaced = true;
                        parts[i] = newText;
                    }
                    result += parts[i];
                    if (parts.Length > 1)
                        result += ".";
                }
                if (result.LastIndexOf('.') == result.Length - 1)
                    result = result.Substring(0, result.Length - 1);
                if (expReplaced)
                {
                    var p1 = expression.ParentBody.GetPage();
                    DesktopManager.Instance.OpenEditor(p1, "", null);
                    expression.ExpressionInteractive = result;

                    string res;
                    if (!expression.CheckExpression(out res))
                        expression.Expression = backup;
                }

            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void RenameVariableInstances(string oldVarName, string newVarName,
                                                     CompositeUndoRedoAction compAction)
        {
            try
            {
                foreach (FbdElement e in FBD.Elements)
                {
                    if (e is FBDExpression)
                    {
                        var expr = e as FBDExpression;
                        ReplaceExpression(expr, oldVarName, newVarName);
                    }
                    if (e is FBDVariable)
                    {
                        var v = e as FBDVariable;
                        if (v.Name.ToLower() == oldVarName.ToLower())
                        {
                            v.Name = newVarName;
                            v.UpdateUI();
                        }
                    }
                    //else if (e is FbdFunctionFunctionBlockBase)
                    //e.ApplyRenameVariable(oldVarName, NewVarName, compAction);
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public override void RemoveVariableInstances(string varName, CompositeUndoRedoAction compAction)
        {
            try
            {
                if (string.IsNullOrEmpty(varName))
                    return;
                var toBeDeletedElements = new List<FbdElement>();
                var toBeDeletedElementsUI = new GoCollection();
                for (int w = FBD.Elements.Count - 1; w >= 0; w--)
                {
                    var element = FBD.Elements[w];
                    if (element is FBDVariable || element is FBDExpression)
                        if ((element is FBDVariable && element.Name.ToLower() == varName.ToLower()))
                        {
                            toBeDeletedElements.Add(element);
                            toBeDeletedElementsUI.Add(element.GoFbdElement);
                            //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                            element.ApplyRemoveVariable(varName, compAction);
                        }
                }


                if (Editor != null)
                {
                    Editor.Selection.Clear();
                    Editor.Select();
                    Editor.UndoManager.Enable = false;
                    Editor.Selection.AddRange(toBeDeletedElementsUI);

                    Editor.UndoManager.Enable = true;
                    var elemList = new List<GoObject>();
                    foreach (GoObject goObject in toBeDeletedElementsUI)
                    {
                        elemList.Add(goObject);
                    }
                    var newAction = new EditorDeleteFbdAction(Editor, this, elemList);
                    if (compAction != null)
                        compAction.AddAction(newAction);
                    Editor.DeleteSelectedElements(false);
                }
                else
                {
                    foreach (FbdElement fbdElement in toBeDeletedElements)
                    {
                        fbd.Elements.Remove(fbdElement);
                    }
                }


            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void RenameBlockInstanceParameter(string pouName, string oldVarName, string NewVarName,
                                                          CompositeUndoRedoAction compAction)
        {
            foreach (FbdElement elem in FBD.Elements)
            {
                try
                {
                    if (elem is FbdFunctionBlock)
                    {
                        var fb = elem as FbdFunctionBlock;
                        if (fb.TypeName == pouName)
                        {
                            fb.ApplyRenameVariable(oldVarName, NewVarName, compAction);
                        }
                        else
                        {
                            if (fb.InstanceVariableManager != null)
                                fb.InstanceVariableManager.PropagateRenameParameter(pouName, oldVarName, NewVarName,
                                                                                    compAction);
                        }
                    }
                    else if (elem is FBDExpression)
                    {

                        var exp = elem as FBDExpression;//TODO: 
                        var inExp = elem as FBDInputExpression;
                        var changeWithoutCheckPouType = true;
                        if (inExp != null && inExp.ReferredBlock != null && !string.Equals(inExp.ReferredBlock.TypeName, pouName, StringComparison.OrdinalIgnoreCase))
                            changeWithoutCheckPouType = false;
                        if (changeWithoutCheckPouType && exp.ResultExpression != null)
                        {
                            var varRef = exp.ResultExpression as VariableRefrence;
                            if (varRef is StructureVarRefrence)
                            {
                                var strctVarRef = varRef as StructureVarRefrence;
                                if (exp is FBDInputExpression)
                                {
                                    var inEx = exp as FBDInputExpression;
                                    if (inEx != null && inEx.ReferredBlock != null && !string.Equals(inEx.ReferredBlock.TypeName, pouName,
                                        StringComparison.CurrentCultureIgnoreCase))
                                    {
                                        return;
                                    }
                                }
                                if (string.Equals(strctVarRef.FieldName, oldVarName, StringComparison.InvariantCultureIgnoreCase))
                                {
                                    if (this.Editor == null)
                                    {
                                        var p = this.GetPage();
                                        DesktopManager.Instance.OpenEditor(p, "", null);
                                    }
                                    strctVarRef.FieldName = NewVarName;
                                    exp.ExpressionInteractive = varRef.ToST();
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public void PropagateRenameBlockTagToExperssions(string pouName, string oldName, string newName,
                                                          CompositeUndoRedoAction compAction)
        {
            var activePage = MainManager.Instance.ActiveMdiChild;
            foreach (FbdElement elem in FBD.Elements)
            {
                try
                {
                    var mustAddAction = false;
                    var experssion = elem as FBDExpression;
                    if (experssion != null && experssion.Expression.Contains(oldName))
                    {
                        var expersionsParts = experssion.Expression.Split('.');
                        var newExpersionParts = new List<string>();
                        foreach (var expersionsPart in expersionsParts)
                        {
                            var newExpPart = expersionsPart;
                            if (expersionsPart == oldName)
                            {
                                newExpPart = expersionsPart.Replace(oldName, newName);
                                mustAddAction = true;

                            }
                            newExpersionParts.Add(newExpPart);
                        }

                        if (mustAddAction)
                        {
                            var newStr = "";
                            foreach (string expressionPart in newExpersionParts)
                            {
                                newStr += (string.IsNullOrEmpty(newStr) ? "" : ".") + expressionPart;
                            }
                            //newExpersion = newExpersionParts.T.Trim('.');
                            experssion.Expression = newStr;
                        }
                    }
                    if (mustAddAction)
                    {
                        Main.Docking.DesktopManager.Instance.OpenEditor(GetPage(), "", null);
                        Editor.UndoManager.PushAction(new ForceSaveAction(this.Editor));
                        if (compAction != null)
                            compAction.AddAction(new ForceSaveAction(this.Editor));
                    }
                    //if (activePage != null)
                    //    DesktopManager.Instance.OpenEditor((Main.Page)activePage, "", null);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }

        }


        public override void RemoveBlockInstanceParameter(string pouName, string varName,
                                                          CompositeUndoRedoAction compAction)
        {
            foreach (FbdElement elem in FBD.Elements)
            {
                if (elem is FbdFunctionBlock)
                {
                    var fb = elem as FbdFunctionBlock;
                    if (fb.TypeName == pouName)
                    {
                        fb.ApplyRemoveVariable(varName, compAction);
                    }
                    else
                    {
                        if (fb.InstanceVariableManager != null)
                            fb.InstanceVariableManager.PropagateRemoveParameter(pouName, varName, compAction);
                    }
                }
            }
        }

        public override void PropagateAddParameter2BlockInstance(string pouName, string varName,
                                                                 CompositeUndoRedoAction compAction)
        {
            try
            {
                foreach (FbdElement elem in FBD.Elements)
                {
                    try
                    {
                        if (elem is FbdFunctionBlock)
                        {
                            var f = elem as FbdFunctionBlock;
                            if (f.TypeName == pouName)
                            {
                                f.ApplyAddVariable(varName, compAction);
                            }
                            else
                            {
                                if (f.InstanceVariableManager != null)
                                {
                                    f.InstanceVariableManager.PropagateAddParameter(pouName, varName, compAction);
                                }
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

        public override void ApplyRenamePou(string oldPouName, string newPouName)
        {
            try
            {
                foreach (FbdElement elem in FBD.Elements)
                {
                    try
                    {
                        if (elem is FbdFunctionFunctionBlockBase)
                        {
                            var f = elem as FbdFunctionFunctionBlockBase;
                            if (f.TypeName == oldPouName)
                            {
                                f.TypeName = newPouName;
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

        public override void RetypeBlockInstanceParameter(string pouName, string pVarName, string pVarType)
        {
            try
            {
                foreach (FbdElement elem in FBD.Elements)
                {
                    if (elem is FbdFunctionBlock)
                    {
                        var fb = elem as FbdFunctionBlock;
                        if (fb.Pou != null && fb.Pou.UserDefined && fb.InstanceVariableManager != null)
                            fb.InstanceVariableManager.PropagateRetypeParameter(pouName, pVarName, pVarType);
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
            try
            {
                foreach (FbdElement elem in FBD.Elements)
                {
                    if (elem is FbdFunctionBlock)
                    {
                        var f = elem as FbdFunctionBlock;

                        if (f.Pou != null && f.Pou.UserDefined && f.InstanceVariableManager != null)
                            f.InstanceVariableManager.PropagateAddPouInstance(fbi, pouName);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override void PropagateRemovePouInstance(string blockTag, string pouName)
        {
            foreach (FbdElement elem in FBD.Elements)
            {
                if (elem is FbdFunctionBlock)
                {
                    var f = elem as FbdFunctionBlock;
                    if (f.BlockTag != blockTag && f.InstanceVariableManager != null)
                        f.InstanceVariableManager.PropagateRemoveFBInstance(blockTag, pouName);
                }
            }
            FBD.VariableManager.PropagateRemoveFBInstance(blockTag, pouName);
        }

        public override void PropagateRemovePou(string Name)
        {
            try
            {
                //Todo: mustDeletePous added because of Collocation was modified bug
                var mustDeletePous = new Dictionary<VariableManager, List<string>>();
                foreach (VariableBase variableBase in FBD.BodyFBD.ParentBody.VariableManager.FBInstances)
                    if (variableBase is FBInstance)
                    {
                        FBInstance fbi = variableBase as FBInstance;
                        if (fbi.TypeName == Name)
                        //FBD.BodyFBD.ParentBody.VariableManager.Delete(fbi.Name);
                        {
                            if (!mustDeletePous.ContainsKey(FBD.BodyFBD.ParentBody.VariableManager))
                                mustDeletePous.Add(FBD.BodyFBD.ParentBody.VariableManager, new List<string>());
                            mustDeletePous[FBD.BodyFBD.ParentBody.VariableManager].Add(fbi.Name);

                        }
                    }
                foreach (var mustDeletePou in mustDeletePous)
                {
                    foreach (var fbiName in mustDeletePou.Value)
                    {
                        mustDeletePou.Key.Delete(fbiName);
                    }
                }
                foreach (FbdElement elem in FBD.Elements)
                {
                    if (elem is FbdFunctionBlock)
                    {
                        var f = elem as FbdFunctionBlock;
                        if (f.PouType != Name && f.InstanceVariableManager != null)
                            f.InstanceVariableManager.PropagateRemovePou(Name);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void AddToChangedBlocks(FbdFunctionBlock newBlock)
        {
            if (!changedBlocks.ContainsKey(newBlock.DisplayTypeName))
                changedBlocks.Add(newBlock.DisplayTypeName, newBlock);
        }

        public void DeleteFromChangedBlocks(FbdFunctionBlock newBlock)
        {
            changedBlocks.Remove(newBlock.DisplayTypeName);
        }

        public void getAllBlocks(List<FbdFunctionBlock> list, bool recursively)
        {
            foreach (FbdElement elem in FBD.Elements)
                if (elem is FbdFunctionBlock)
                {
                    var block = (FbdFunctionBlock)elem;
                    list.Add(block);
                    if (recursively && block.Pou != null && block.Pou.Body is BodyFbd)
                        ((BodyFbd)block.Pou.Body).getAllBlocks(list, true);
                }
        }

        public void getAllBlockInNodes(ArrayList list, string parentInstanceName, bool recursively)
        {
            foreach (FbdElement elem in FBD.Elements)
                if (elem is FbdFunctionBlock)
                {
                    var block = (FbdFunctionBlock)elem;
                    XmlTreeNode node = block.ContainerFbd.BodyFBD.PouBase.PouFarinehType.Node;
                    string parentBINames = (parentInstanceName != null && parentInstanceName.Equals(""))
                                               ? block.InstanceName
                                               : parentInstanceName + "." + block.InstanceName;
                    list.Add(new LocatedBlock(block, node.FullPath, parentBINames));
                    if (recursively && block.Pou != null && block.Pou.Body is BodyFbd)
                        ((BodyFbd)block.Pou.Body).getAllBlockInNodes(list, parentBINames, true);
                }
        }

        public List<SearchedProjectItem> FindPinUsages(FBDPin fbdPin, XmlTreeNode node)
        {
            var result = new List<SearchedProjectItem>();

            foreach (FbdElement element in Elements)
            {
                if (element is FBDInputExpression)
                {
                    var exp = element as FBDInputExpression;
                    if ((exp.InputPin != null && exp.InputPin.BlockRefrencePin == fbdPin) ||
                        (exp.OutputPin != null && exp.OutputPin.BlockRefrencePin == fbdPin))
                    {
                        var searchItem = new SearchedFBDNonBlockElelemntItem(node, exp);
                        result.Add(searchItem);
                    }
                }
            }
            return result;
        }

        public SearchedProjectItem GetSearchedProjectItem(XmlTreeNode node, FbdElement elem)
        {
            SearchedProjectItem searchItem = null;
            if (elem is FbdFunctionFunctionBlockBase)
                searchItem = new SearchedBlockInstanceItem(elem as FbdFunctionBlock, node);
            else if (elem is FBDNonBlockElelemnt)
                searchItem = new SearchedFBDNonBlockElelemntItem(node, elem as FBDNonBlockElelemnt);
            return searchItem;
        }


        internal List<SearchedProjectItem> FindPinUsageInBody(FBDPin fbdPin, XmlTreeNode node)
        {
            var result = new List<SearchedProjectItem>();
            SearchedProjectItem searchItem;
            if (fbdPin is FbdInputPin)
            {
                var inPin = fbdPin as FbdInputPin;
                if (inPin.InputLink != null)
                {
                    searchItem = GetSearchedProjectItem(node, inPin.InputLink.SourceConnection.Container);
                    result.Add(searchItem);
                }
            }
            else if (fbdPin is FbdOutputPin)
            {
                var outputPin = fbdPin as FbdOutputPin;
                if (outputPin.OutputLinks != null && outputPin.OutputLinks.Count > 0)
                {
                    foreach (FbdLink outLink in outputPin.OutputLinks)
                    {
                        searchItem = GetSearchedProjectItem(node, outLink.DestinationConnection.Container);
                        result.Add(searchItem);
                    }
                }
            }
            return result;
        }

        public override void PreDispose()
        {
            changedBlocks.Clear();
            //pouBase = null;

        }

        public void RefreshExecutionOrderVisual()
        {
            if (Editor == null)
                return;
            foreach (FbdElement fbdElem in FBD.Elements)
            {
                fbdElem.GoFbdElement.Refresh(); 
            }
        }
        #endregion

    }
}
