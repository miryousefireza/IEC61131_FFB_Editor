using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Debugging;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.Ladder;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.FFD;
using DXS.PCE.Interfaces;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public abstract class Body : IParsable
    {
        protected PartialVersion bodyVersion = new PartialVersion();
        private PartialVersion graphicalVersion = new PartialVersion();
        protected Page page;
        [NonSerialized]
        protected VersionedUndoManager undoManager;
        public abstract VariableManager VariableManager{ get; set;}

        public PartialVersion GraphicalVersion
        {
            get { return graphicalVersion; }
            set { graphicalVersion = value; }
        }

        public void UpdateVersion()
        {
            graphicalVersion.Update();
            bodyVersion.Update();
            VariableManager.Version.Update();
        }

        public FullVersion LastSuccessfulCheckVersion { get; set; }


        [Browsable(true)]
        public virtual FullVersion FullVersion
        {
            get
            {
                if (VariableManager == null)
                    throw new Exception("VariableManager could not be null at this point");
                return new FullVersion(graphicalVersion, bodyVersion, VariableManager.Version);
            }
            set
            {
                FullVersion copy = (FullVersion) value.Clone();
                if (VariableManager == null)
                    throw new Exception("VariableManager could not be null at this point");
                graphicalVersion = copy.Graphical;
                ParentBody.Bodyversion = copy.Logical;
                VariableManager.Version = copy.VariableRelated;
            }
        }

        public void SetLoadedVersion(FullVersion version)
        {
            FullVersion = version;
            undoManager.InitialVersion = version;
        }

        public VersionedUndoManager UndoManager
        {
            get { return undoManager; }
            set { undoManager = value; }
        }

        public PartialVersion Bodyversion
        {
            get { return bodyVersion; }
            set { bodyVersion = value; }
        }

        public Page Page
        {
            get { return page; }
            set { page = value; }
        }

        #region Constructors

        /// <summary>
        /// Constructor
        /// </summary>
        public Body(XmlNode parentXMLNode, BodyContainer pParent, PouBase pouBase)
        {
            this.pouBase = pouBase;
            Parent = pParent;
            if (parentXMLNode.LastChild.Name == "documentation")
                Documentation = new Documentation(parentXMLNode.LastChild.Value);
            CodeMapping = new List<Mapping>();
            undoManager = new VersionedUndoManager(this);
            UndoRedoCommandManager.Instance.AddBodyOnLoad(this);
            //          OccurError += MainManager.CurrentProject.Pou_AfterOccursError;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        public Body(BodyContainer pParent)
        {
            Parent = pParent;
            if (pParent is PouBase)
                pouBase = pParent as PouBase;
            CodeMapping = new List<Mapping>();
            bodyVersion = new PartialVersion();
            undoManager = new VersionedUndoManager(this);
            UndoRedoCommandManager.Instance.AddBodyOnLoad(this);
            //            OccurError += MainManager.CurrentProject.Pou_AfterOccursError;
        }

        #endregion

        #region Fields

        private TNotifyEvent FOnChange = null;
        private BodyContainer parent;
        private PouBase pouBase;

        #endregion

        #region Events

        // public event OccurError OccurError;

        #endregion

        #region Properties

        public string BodyName
        {
            get
            {
                if (pouBase != null && parent is PouBase)
                    return (parent as PouBase).Name;
                if (parent is Transition)
                    return (parent as Transition).Name;
                if (parent is SFCAction)
                    return (parent as SFCAction).Name;
                return "";
            }
        }
        public string FullBodyName
        {
            get
            {
                if (pouBase != null && parent is PouBase)
                    return BodyName;
                if (PouBase!=null)
                return PouBase.DisplayName + "."+BodyName;
                return "";
            }
        }

        public PouBase PouBase
        {
            get
            {
                if (parent is Transition)
                    return (parent as Transition).VariableManager.Pou;
                if (parent is SFCAction)
                    return (parent as SFCAction).VariableManager.Pou;
                // if (VariableManagerContainer is )
                return pouBase;
            }
        }

        public TNotifyEvent OnChange
        {
            get { return FOnChange; }
            set { SetOnChange(value); }
        }

        /// <summary>
        /// Documentation
        /// </summary>
        public Documentation Documentation { get; set; }

        public List<Mapping> CodeMapping { get; set; }

        public BodyContainer Parent
        {
            get { return parent; }
            set
            {
                parent = value;
                if (value is PouBase)
                    pouBase = value as PouBase;
            }
        }

        public BodyTypeEnum BodyType
        {
            get
            {
                if (this is BodySFC)
                    return BodyTypeEnum.SFC;
                else if (this is BodyLD)
                    return BodyTypeEnum.Ladder;
                else if (this is BodyST)
                    return BodyTypeEnum.ST;
                else if (this is BodyIL)
                    return BodyTypeEnum.IL;
                else if (this is BodyFbd)
                    return BodyTypeEnum.FBD;
                else if (this is BodyFFD)
                    return BodyTypeEnum.FFD;               
               
                return BodyTypeEnum.None;
            }
        }

        public List<string> UsedFFBNames
        {
            get { return getReferredFFBs(); }
        }

        public abstract IContainerElement Container { get; set; }

        public abstract IEditor EditorBase { get; set; }

        [Browsable(false)]
        public abstract List<PouBase> DependentUserDefinedPous { get; }

        [Browsable(false)]
        public virtual List<Body> DependentUserdefinedBodies
        {
            get
            {
                var res = new List<Body>();
                foreach (PouBase pou in DependentUserDefinedPous)
                    if (pou.Body != null)
                    {
                        res.Add(pou.Body);
                    }
                return res;
            }
        }
        

        //This collection has been overrided in some Inheritors, so manipulation of this collection might not affect the Elements collection
        public abstract List<ProgrammingToolsElement> Elements { get; }

        public virtual bool ShowExecutionOrder
        {
            set
            {
            }
        }
 #endregion

        #region Methods

        public abstract Page GetPage();

        protected virtual void DeAttachFromParser()
        {
            //MainPage.STParser.AfterOccursError -= Body_AfterOccursError;
            //MainPage.ILParser.AfterOccursError -= Body_AfterOccursError;
        }

        protected void AttachToParser()
        {
            //MainPage.STParser.AfterOccursError += Body_AfterOccursError;
            //MainPage.ILParser.AfterOccursError += Body_AfterOccursError;
            //TODO: check bellow code
            //     MainPage.ExpressionParser.AfterOccursError += Body_AfterOccursError; // ke 860522
        }

        public virtual ILocation GeneratedCodeLocation2EditorCodeLocation(SourceCodeLocation GeneratedCodeLocation)
        {
            return null;
        }

        public virtual SourceCodeLocation EditorCodeLocation2GeneratedCodeLocation(ILocation EditorCodeLocation)
        {
            return null;
        }

        public ProgrammingToolsElement EditorCodeLocation2ProgrammingToolsElement(Position EditorCodeLocation)
        {
            return
                EditorCodeLocation2ProgrammingToolsElement(
                    new SourceCodeLocation(EditorCodeLocation, EditorCodeLocation));
        }

        public virtual ProgrammingToolsElement EditorCodeLocation2ProgrammingToolsElement(ILocation EditorCodeLocation)
        {
            foreach (Mapping mapping in CodeMapping)
                if (mapping.editorLocation.IsInside(EditorCodeLocation))
                    return mapping.ProgrammingToolsElement;
            return null;
        }

        protected virtual List<string> getReferredFFBs()
        {
            return new List<string>();
        }

        protected virtual void LoadFrom(XmlNode parentNode, VariableManager vm)
        {
           
        }

        public abstract bool Compile(BodyContainer bodyContainer, ErrorElementCollection list,
                                     out Dictionary<string, string> generatedCode, ref Position bodyPos);

        
        public abstract bool Check(ErrorElementCollection list);

        public void RemovePageErrors()
        {
            //foreach (var element in Container.GraphicalElementsBase)
            //{
            //    MainManager.MainPage.RemoveElementErrors(element);
            //}
            
        }

        public void SetOnChange(TNotifyEvent Value)
        {
            FOnChange = Value;
        }

        public static Body CreateBody(BodyContainer bodyContainer, BodyTypeEnum bodytype, VariableManager manager)
        {
            Body body = null;
            switch (bodytype)
            {
                
                case BodyTypeEnum.FBD:
                    body = new BodyFbd(bodyContainer, manager);
                    break;
              
                case BodyTypeEnum.FFD:
                    body = new BodyFFD(bodyContainer, manager);
                    break;
              
                case BodyTypeEnum.IL:
                    body = new BodyIL(bodyContainer, manager);
                    break;
                case BodyTypeEnum.Ladder:
                    body = new BodyLD(bodyContainer, manager);
                    break;
                case BodyTypeEnum.SFC:
                    body = new BodySFC(bodyContainer, manager);
                    break;
                case BodyTypeEnum.ST:
                    body = new BodyST(bodyContainer, manager);
                    break;
            }
            //if (ParentBody != null)
            //{
            //    ParentBody.OccurError += MainManager.CurrentProject.Pou_AfterOccursError;
            //}
            return body;
        }

        public static Body CreateBody(BodyContainer parentElement, XmlNode parentNode, VariableManager manager,
                                      PouBase pouBase)
        {
            // Document of ParentBody is loaded at childs of Body class
            Body body = null;
            foreach (XmlNode node in parentNode.ChildNodes)
            {
                //				if  (node.FirstChild == null ) return null; //TODO Should be Removed
                if (!string.IsNullOrEmpty(node.Name))
                switch (node.Name.ToUpper())
                {
                    case "LD":
                        body = new BodyLD(parentNode, manager, parentElement);
                        break;
                    case "SFC":
                        body = new BodySFC(parentNode, manager, parentElement);
                        break;
                    case "IL":
                        body = new BodyIL(parentElement, parentNode, manager);
                        break;
                    case "ST":
                        body = new BodyST(parentNode, manager, parentElement);
                        break;
                    case "FBD":
                        body = new BodyFbd(parentNode, manager, parentElement, null);
                        break;
                    case "FFD":
                        body = new BodyFFD(parentElement, parentNode, manager, pouBase);
                        break;
                   
                    
                }
                //if (ParentBody != null)
                //{
                //    ParentBody.OccurError += MainManager.CurrentProject.Pou_AfterOccursError;
                //    return ParentBody;
                //}
            }
            return body;
        }
        public static List<string> GetBodyDependentPous(XmlNode parentNode)
        {
            // Document of ParentBody is loaded at childs of Body class
            Body body = null;
            var AllDependentPous = new List<string>();
            foreach (XmlNode node in parentNode.ChildNodes)
            {
                //				if  (node.FirstChild == null ) return null; //TODO Should be Removed
                var dependentPous = new List<string>();
                if (!string.IsNullOrEmpty(node.Name))
                switch (node.Name.ToUpper())
                {
                    case "LD":
                        dependentPous = BodyLD.GetDependentPous(parentNode);
                        break;
                    case "SFC":
                        dependentPous = BodySFC.GetDependentPous(parentNode);
                        break;
                    case "IL":
                        dependentPous = BodyIL.GetDependentPous(parentNode);
                        break;
                    case "ST":
                        dependentPous = BodyST.GetDependentPous(parentNode);
                        break;
                    case "FBD":
                        dependentPous = BodyFbd.GetDependentPous(parentNode);
                        break;
                    case "FFD":
                        dependentPous = BodyFFD.GetDependentPous(parentNode);
                        break;
                }
                //if (ParentBody != null)
                //{
                //    ParentBody.OccurError += MainManager.CurrentProject.Pou_AfterOccursError;
                //    return ParentBody;
                //}
                foreach (string depenentPouName in dependentPous)
                {
                    if (AllDependentPous.IndexOf(depenentPouName)<0)
                        AllDependentPous.Add(depenentPouName);
                }
            }
            return AllDependentPous;
        }

        public virtual void StoreTo(XmlDocument doc, XmlElement node)
        {
            if ((UndoManager != null && UndoManager.NeedsLogicalVersionUpdate()))
                bodyVersion.Update();

            if (UndoManager != null && UndoManager.NeedsGraphicalVersionUpdate())
                graphicalVersion.Update();
        }

        public abstract Body Clone();

        public abstract void RenameVariableInstances(string oldVarName, string NewVarName,
                                                     CompositeUndoRedoAction compAction);

        public abstract void RemoveVariableInstances(string varName, CompositeUndoRedoAction compAction);

        public abstract void RenameBlockInstanceParameter(string pouName, string oldVarName, string NewVarName,
                                                          CompositeUndoRedoAction compAction);

        public abstract void RetypeBlockInstanceParameter(string pouName, string pVarName, string pVarType);

        public abstract void RemoveBlockInstanceParameter(string pouName, string varName,
                                                          CompositeUndoRedoAction compAction);

        public abstract void PropagateAddParameter2BlockInstance(string pouName, string varName,
                                                       CompositeUndoRedoAction compAction);

        public abstract void ApplyRenamePou(string oldPouName, string newPouName);

        public void UpdateBlockInstanceVersionVar(string pouName, string varName,
                                                       CompositeUndoRedoAction compAction,string varVal)
        {
            foreach (IBlockInstance instance in BlockInstances)
            if(pouName.Equals(instance.PouName))
            {
                VariableBase variable = instance.InstanceVariableManager.FindVariable(varName);
                if(variable==null)
                {
                    variable =
                        instance.InstanceVariableManager.CreateVariable(instance.InstanceVariableManager.LocalVars,
                                                                        varName, "string");
                }
                variable.InitialValue = varVal;
            }
        }

        public abstract void PropagateAddBlockInstance(FBInstance fbi, string pouName);

        public abstract void PropagateRemovePouInstance(string blockTag, string pouName);

        public abstract void PropagateRemovePou(string Name);
        
        public abstract List<BreakPointDetail> getBreakPoints();

        public abstract bool IdentifierExists(string identifier);

        public abstract List<IBlockInstance> BlockInstances{get;}

        public List<FbdFunctionFunctionBlockBase> GetAllBlocks()
        {
            var result = new List<FbdFunctionFunctionBlockBase>();
            foreach(var elem in Elements)
                if(elem is FbdFunctionFunctionBlockBase)
                    result.Add((FbdFunctionFunctionBlockBase) elem);
            return result;
        }
        #endregion

        #region EventHandlers

        //private void Body_AfterOccursError(EditorErrorElementBase item)
        //{
        //    if (OccurError != null)
        //    {
        //        OccurErrorArgs args = new OccurErrorArgs();
        //        args.Error = item;
        //        args.ParentBody = this;
        //        OccurError(args);
        //    }
        //}

        //public void OnOccurError(OccurErrorArgs args)
        //{
        //    if (OccurError != null)
        //    {
        //        OccurError(args);
        //    }
        //}

        #endregion

        #region IParsable Members

        public Body ParentBody
        {
            get { return this; }
            set { }
        }

        #endregion


        //private Variable AddFixedVariable(VariableClass vc, string RST_VARIABLE_NAME, string TypeName, bool doPropagate)
        //{
        //    return AddFixedVariable(vc,RST_VARIABLE_NAME, TypeName, false,doPropagate);
        //}
        //protected Variable AddFixedVariable(VariableClass vc, string varName, string TypeName, bool FFbbaseDeclIgnore, bool doPropagate)
        //{
        //    Variable fixedVar = null;
        //    try
        //    {
        //        fixedVar = (Variable) VariableManager.FindVariable(varName);
        //        if (fixedVar == null)
        //        {
        //            var varCollection = VariableManager.getVarCollection(vc);
        //            fixedVar =(Variable) VariableManager.CreateVariable(varCollection, varName,
        //                                                                  TypeName);
        //            varCollection.Add(fixedVar);
        //        }
        //        else
        //        {
        //            fixedVar.TypeName = TypeName;
        //            BlockDepository.PropagateRetypeVariableToBlockInstance(BodyName, (Variable)fixedVar, TypeName);
        //        }
        //        fixedVar.IsBuiltIn = true;
        //        fixedVar.FfbbaseDeclarationIgnore = FFbbaseDeclIgnore;
        //        try
        //        {
        //            //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER
        //            if (doPropagate)
        //                BlockDepository.PropagateAddVariableToBlocks(PouBase.Name, varName, null);
        //        }
        //        catch (Exception ex)
        //        {
        //            MainManager.WriteError(ex);
        //        }
        //    }
        //    catch (Exception e)
        //    {
        //        MainManager.WriteError(e);
        //    }
        //    return fixedVar;
        //}

        public virtual List<Body> getAffectedBodiesRecursively()
        {
            var result = new List<Body>();
            getAffectedBodiesRecursively(result);
            return result;
        }

        public void getAffectedBodiesRecursively(List<Body> result)
        {
            var affecteds = getAffectedBodies();
            foreach (var body in affecteds)
                if (!result.Contains(body))
                {
                    result.Add(body);
                    body.getAffectedBodiesRecursively(result);
                }
        }

        public virtual List<Body> getAffectedBodies()
        {
            var returnList = new List<Body>();
            foreach (PouBase pou in BlockDepository.Instance.UserDefinedPous)
            {
                if (pou.Body.DependentUserdefinedBodies.Contains(this))
                {
                    returnList.Add(pou.Body);
                }
                foreach (SFCAction action in pou.Actions)
                {
                    if (action.Body.DependentUserdefinedBodies.Contains(this))
                    {
                        returnList.Add(action.Body);
                    }
                }
                foreach (Transition transition in pou.Transitions)
                {
                    if (transition.Body.DependentUserdefinedBodies.Contains(this))
                    {
                        returnList.Add(transition.Body);
                    }
                }
            }
           

            return returnList;
        }

        public FullVersion LoadVersion(XmlNode parent)
        {
            FullVersion ver = new FullVersion();
            try
            {
                XmlNode version = parent.Attributes.GetNamedItem("version");
                if (version == null)
                    ver = new FullVersion();
                else
                {
                    string tmp = version.Value.Trim();
                    if (tmp != null && !tmp.Equals(""))
                        ver = new FullVersion(tmp);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return ver;
        }    
      
        public abstract IContainerElement ContainerElement
        {
            get;
        }
     
        public virtual void PreDispose()
        {
            ContainerElement.PreDispose();
            //pouBase = null;

        }
    }
}
