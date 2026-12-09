using System;
using System.Collections.Generic;
using System.ComponentModel;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using Northwoods.Go;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public abstract class FBDElementBase : GraphicalEditorElement
    {
        #region Fields

        private readonly SourceCodeLocation stSourceCodeLocation =
            new SourceCodeLocation(new Position(-1, -1), new Position(-1, -1));

        [NonSerialized] private Fbd containerFbd;

        #endregion

        #region Properties

        [Browsable(false)]
        public Fbd ContainerFbd
        {
            get { return containerFbd; }
            set { containerFbd = value; }
        }

        [Browsable(false)]
        public int STCodeStartLine
        {
            get { return stSourceCodeLocation.StartLineNo; }
            set { stSourceCodeLocation.StartLineNo = value; }
        }

        [Browsable(false)]
        public int STCodeStartColumn
        {
            get { return stSourceCodeLocation.StartColNo; }
            set { stSourceCodeLocation.StartColNo = value; }
        }

        [Browsable(false)]
        public int STCodeEndLine
        {
            get { return stSourceCodeLocation.EndLineNo; }
            set { stSourceCodeLocation.EndLineNo = value; }
        }


        [Browsable(false)]
        public int STCodeEndColumn
        {
            get { return stSourceCodeLocation.EndColNo; }
            set { stSourceCodeLocation.EndColNo = value; }
        }

        [Browsable(false)]
        public SourceCodeLocation STSourceCodeLocation
        {
            get { return stSourceCodeLocation; }
        }

        [Browsable(false)]
        public Fbd ParentFbd
        {
            get { return containerFbd; }
            set { containerFbd = value; }
        }

        public abstract GoObject GoObject
        {
            get;
        }

        public static bool UseCacheForConnectedRhsLhs { get; set; }

        private List<FbdInputPin> _connectedRHSPins;
        private List<FbdOutputPin> _connectedLHSPins;
        private FbdElementCollection _connectedRHSBlocks;
        private FbdElementCollection _connectedLHSBlocks;

        [Browsable(false)]
        public List<FbdInputPin> ConnectedRHSPins
        {
            get
            {
                if (UseCacheForConnectedRhsLhs && _connectedRHSPins != null)
                    return _connectedRHSPins;
                if(UseCacheForConnectedRhsLhs)
                {
                    _connectedRHSPins = getRhsConnectedPins();
                    return _connectedRHSPins;
                }
                return getRhsConnectedPins();
            }
        }

        [Browsable(false)]
        public List<FbdOutputPin> ConnectedLHSPins
        {
            get
            {
                if (UseCacheForConnectedRhsLhs && _connectedLHSPins != null)
                    return _connectedLHSPins;
                if (UseCacheForConnectedRhsLhs)
                {
                    _connectedLHSPins = getConnectedLHSPins();
                    return _connectedLHSPins;
                } 
                return getConnectedLHSPins();
            }
        }

        [Browsable(false)]
        public FbdElementCollection ConnectedRHSBlocks
        {
            get
            {
                if (UseCacheForConnectedRhsLhs && _connectedRHSBlocks != null)
                    return _connectedRHSBlocks;
                var result = new FbdElementCollection();
                var rhsElements = getRhsConnectedPins();
                foreach (var elem in rhsElements)
                //if (elem is FbdElement && result.IndexOf((FbdElement) elem) < 0)
                //    result.Add((FbdElement) elem);
                //else
                {
                    FbdElement pelem = elem.BlockRefrencePin.Container;
                    if (pelem != null && result.IndexOf(pelem) < 0)
                        result.Add(pelem);
                }
                if (UseCacheForConnectedRhsLhs)
                {
                    _connectedRHSBlocks = result;
                }
                return result;
            }
        }

        [Browsable(false)]
        public FbdElementCollection ConnectedLHSBlocks
        {
            get
            {
                if (UseCacheForConnectedRhsLhs && _connectedLHSBlocks != null)
                    return _connectedLHSBlocks;
                var result = new FbdElementCollection();
                try
                {
                    var connectedLhsPins = getConnectedLHSPins();
                    foreach (var elem in connectedLhsPins)
                    //if (elem is FbdElement && result.IndexOf((FbdElement) elem) < 0)
                    //    result.Add((FbdElement) elem);
                    //else
                    {
                        var pelem = elem.BlockRefrencePin.Container;
                        if (pelem != null && result.IndexOf(pelem) < 0)
                            result.Add(pelem);
                    }
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
                if(UseCacheForConnectedRhsLhs)
                {
                    _connectedLHSBlocks = result;
                }
                return result;
            }
        }

        [Browsable(false)]
        public VariableManager ContainerVariableManager
        {
            get
            {
                if (ContainerFbd == null)
                    return null;
                return ContainerFbd.VariableManager;
            }
        }

        [Browsable(false)]
        public override Body ParentBody
        {
            get { return (ParentFbd != null) ? ParentFbd.BodyFBD : null; }

        }

        [Browsable(false)]
        public XmlTreeNode RelatedTreeNode
        {
            get
            {
                PouBase pou;
                if (ParentBody != null && (pou = ParentBody.PouBase) != null && pou.PouFarinehType != null)
                    return pou.PouFarinehType.Node;
                return null;
            }
        }

        //[Browsable(false)]
        //public override VariableManager VariableManager
        //{
        //    get { return (ParentFbd == null) ? null : ParentFbd.VariableManager; }
        //    set
        //    {
        //        if (ParentFbd != null)
        //            ParentFbd.VariableManager = value;
        //    }
        //}

        public override int LocalId
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }
        [Browsable(false)]
        public GoFbdEditorBase GoFbdEditorBase
        {
            get
            {
                if (ParentBody!= null)
                    return ParentBody.EditorBase as GoFbdEditorBase;
                return null;
            }
        }


        #endregion

        #region Methods

        public abstract bool HasInputLink();
        public abstract bool HasOutputLink();
        public virtual void ClearOnClose()
        {
            _connectedRHSPins = null;
            _connectedLHSPins = null;
            _connectedRHSBlocks = null;
            _connectedLHSBlocks = null;
        }

        public virtual void PreDispose()
        {
            //ContainerFbd = null;

        }
        public abstract List<FbdOutputPin> getConnectedLHSPins();

        public abstract List<FbdInputPin> getRhsConnectedPins();

        public virtual void ShowSelf()
        {
            Main.Migrate.MainManager.WriteError("This Element Cannot View Itself");
        }

        public virtual bool LeftConnectedTo(FbdElement elem, out string pinName)
        {
            pinName = "";
            return LeftConnectedTo(elem);
        }

        public bool LeftConnectedTo(FbdElement elem)
        {
            return (IsDependentTo(elem));
        }

        public abstract bool IsDependentTo(List<FBDElementBase> elemCollec);

        public abstract bool IsDependentTo(FbdElement elem);

        public bool IsCoveringDependency(List<FbdElement> elemCollec)
        /// this method returns that whether the execution of this element can be done,
        /// when the execution of elemCollec is done or not?
        {
            var res = new List<FBDElementBase>();
            try
            {
                foreach (var re in elemCollec)
                {
                    res.Add(re);
                }
                if (IsDependentTo(res) &&
                    TypeDefsGeneral.IsSubsetOf(ConnectedLHSBlocks, elemCollec))
                    return true;
                return false;
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
                return false;
            }
        }

        public abstract bool RhsConnectedTo(FbdElement elem);

        public abstract string GetSTCode(int currentLineNo, int currentColNo);

        public abstract string GetSTName(int currentLineNo, int currentColNo);

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
        }

        public override void HitInactive()
        {
        }

        public override void RemoveActive_Inacitve()
        {
        }

        public override void ApplyRenameVariable(string oldVarName, string NewVarName,
                                                 CompositeUndoRedoAction compAction)
        {
        }

        public override void ApplyRemoveVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void ApplyAddVariable(string varName, CompositeUndoRedoAction compAction)
        {
        }

        public override void AddImplicitVariables()
        {
            if (ParentFbd != null && ParentFbd.VariableManager != null)
                AddImplicitVariables(ParentFbd.VariableManager);
        }

        public override void AddImplicitVariables(VariableManager vm)
        {
        }

        public override void RemoveImplicitVariables()
        {
        }

        public override bool Check()
        {
            Error = false;
            Errors.Clear();
            return true;
        }

        public virtual bool CheckForCopy()
        {
            Error = false;
            Errors.Clear();
            return true;
        }

        public override void DoBeforeDelete()
        {
        }

        public override void AttachTo(IContainerElement containerElement, AttachType attachType)
        {
            if (!(containerElement is Fbd))
                return;
            var fbd = (Fbd)containerElement;
            AttachTo(fbd, attachType);
        }

        public virtual void AttachTo(Fbd fbd, AttachType attachType)
        {
        }

        public override void Detach()
        {
        }


        #endregion

        #region Constructors

        public FBDElementBase(Fbd containerFbd)
        {
            this.containerFbd = containerFbd;
        }

        #endregion

    }

  
}