using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using DXS.Components.DataTypes;
#if !HIST
using DXS.FieldBus.Foundation.ParameterHandler;
#endif
using System.Collections.Generic;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.SFC;
using DXS.PCE.FFD;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.Versioning;
using DXS.PCE.Versioning.Propagator;
using Array = DXS.PCE.DataTypes.Array;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using System.Runtime.InteropServices;
using DXS.PCE.Naming.Tools;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
namespace DXS.PCE.VariableManagement
{
    [Serializable]
    public enum VariableManagerType
    {
        Pou,
        Instance
    }

    [Serializable]
    public class VariableManager : VariableManagerBase
    {
        #region Fields

        [NonSerialized]
        private CompilerClass compiler;

        protected VarCollection externalVars;
        protected VarCollection dataVars;
        private VarCollection fbInstances;

        //private VarCollection functionInstances;

        protected VarCollection implicitLocalVars;

        protected VarCollection inOutVars;

        private VarCollection inputEvents;

        protected VarCollection inputVars;

        protected VarCollection localVars;

        private VarCollection outputEvents;

        protected VarCollection outputVars;

        protected VarCollection staticLocalVars;

        //[NonSerialized]
        //private PouBase pou;

        protected VarCollection tempVars;

        public override int Count
        {
            get
            {
                int result = 0;
                foreach (VarCollection vc in varCollections)
                    result += vc.Count;

                return result;
            }
        }

        #endregion

        #region Constructor

        public VariableManager(IVariableManagerContainer variableManagerContainer, VariableManagerType vmType)
            : base(variableManagerContainer)
        {
            VariableManagerType = vmType;
            CreateVariableLists();
            ReturnType = new Derived(GenericTypesEnum.ANY.ToString());
            compiler = new CompilerClass(this);
        }

        public VariableManager(IVariableManagerContainer variableManagerContainer)
            : base(variableManagerContainer)
        {
            CreateVariableLists();
            ReturnType = new Derived(GenericTypesEnum.ANY.ToString());
            compiler = new CompilerClass(this);
        }

        #endregion

        #region Properties

        public VarCollection InputEvents
        {
            get { return inputEvents; }
            set { inputEvents = value; }
        }

        public VarCollection OutputEvents
        {
            get { return outputEvents; }
            set { outputEvents = value; }
        }

        public VarCollection NonEIInputPins
        {
            get
            {
                var vc = new VarCollection(this, VariableClass.Input);
                foreach (VariableBase v in InputVars)
                    if (v.Name.ToUpper() != "ENI")
                        vc.Add(v);
                return vc;
            }
        }
        public VarCollection NonEOOutputPins
        {
            get
            {
                var vc = new VarCollection(this, VariableClass.Output);
                foreach (VariableBase v in OutputVars)
                    if (v.Name.ToUpper() != "ENO")
                        vc.Add(v);
                return vc;
            }
        }

        public int VariableInputCount
        {
            get
            {
                if (inputVars.MultiVar == null)
                    return 0;
                return inputVars.MultiVar.Multiplicity;
            }
        }

        //        public VarCollection VariableInputPins
        //        {
        //            get
        //            {
        //                VarCollection vc = new VarCollection(this, VariableClass.Input);
        //                foreach (VariableBase v in NonEIInputPins)
        //                    if (v is Variable)
        //                    {
        //                        Variable var = v as Variable;
        //                        if (var.IsMultipleVar)
        ////                        if (v.Name != null && v.Name.Length > 2 && v.Name.Substring(0, 2).ToUpper() == "IN")
        //                            vc.Add(v);
        //                    }
        //                return vc;
        //            }
        //        }

        public VarCollection InputVars
        {
            get { return inputVars; }
        }

        public VarCollection OutputVars
        {
            get { return outputVars; }
        }

        public VarCollection InOutVars
        {
            get { return inOutVars; }
        }

        public VarCollection FBInstances
        {
            get { return fbInstances; }
        }

        //public VarCollection FunctionInstances
        //{
        //    get { return functionInstances; }
        //}

        public VarCollection LocalVars
        {
            get { return localVars; }
        }

        public VarCollection ImplicitLocalVars
        {
            get { return implicitLocalVars; }
        }

        public VarCollection ExternalVars
        {
            get { return externalVars; }
        }
        public VarCollection DataVars
        {
            get { return dataVars; }
        }

        public VarCollection TempVars
        {
            get { return tempVars; }
        }

        public VarCollection GlobalVars
        {
            get { return BlockDepository.Instance.GlobalVariableManager.GlobalVars; }
        }

        public VariableBase ENI
        {
            get { return InputVars.FindVariable("ENI"); }
        }

        public VariableBase ENO
        {
            get { return OutputVars.FindVariable("ENO"); }
        }

        //		/// <summary>
        //		/// Global Variables
        //		/// </summary>
        //		public VarListCollection GlobalVars
        //		{
        //			get { return globalVars; }
        //			set { globalVars = value; }
        //		}

        /// <summary>
        /// Returns number of Access Variables
        /// </summary>
        public int AccessVarCount
        {
            get { return getAccessVarCount(); }
        }

        public int InputCount
        {
            get { return getInputCount(); }
        }

        public int OutputCount
        {
            get { return getOutputCount(); }
        }

        public CompilerClass Compiler
        {
            get { return compiler; }
            set { compiler = value; }
        }

        public PouBase Pou
        {
            get
            {
                if (VariableManagerContainer == null)
                    return null;
                return VariableManagerContainer.PouBase;
            }
        }

        public string POUName
        {
            get
            {
                if (Pou == null)
                    return "";
                return Pou.Name;
            }
        }

        public PouType POUType
        {
            get
            {
                if (Pou == null)
                    return PouType.None;
                return Pou.PouType;
            }
        }

        public VarCollection StaticLocalVars
        {
            get
            {
                if (staticLocalVars == null && (VariableManagerType == VariableManagerType.Pou || Pou != null))
                {
                    staticLocalVars = VariableManagerType == VariableManagerType.Pou
                                          ? new VarCollection(this, VariableClass.StaticLocal)
                                          : Pou != null ? Pou.VariableManager.StaticLocalVars : null;
                    {
                        StaticLocalVars.VarCollectionType = VarCollectionType.Static;
                        varCollections.Add(StaticLocalVars);
                    }
                }
                return staticLocalVars;
            }
        }


        //public MultilevedVarCollection LinearVariableListByRelativeIndex
        //{
        //    get
        //    {
        //        return LinearVariableList.SortByRelativeIndex/*FlatVariables.SortByRelativeIndex*/;
        //    }
        //}
        #endregion

        #region Methods

        public void PreDispose()
        {
            externalVars = null;
            fbInstances = null;
            dataVars = null;
            implicitLocalVars = null;
            inOutVars = null;
            inputEvents = null;
            inputVars = null;
            localVars = null;
            outputEvents = null;
            outputVars = null;
            tempVars = null;
        }

        public override VarCollection CreateVariableList(XmlNode node, VariableClass variableClass)
        {
            return new VarCollection(this, node, variableClass);
        }

        public VariableBase getInput(int Index)
        {
            VariableBase result = InputVars[Index];
            return result;
        }

        public int getAccessVarCount()
        {
            int result = AccessVars.Count;
            return result;
        }

        public AccessVariable getAccessVariable(int Index)
        {
            return (AccessVariable)AccessVars[Index];
        }

        public int getInputCount()
        {
            int result = InputVars.Count;
            return result;
        }
        public void PropagateAddPouInstance(FBInstance fbi, string PouName)
        {
            try
            {
                if ((ContainerFBInstance.TypeName == PouName) && (FBInstances.FindVariable(fbi.Name) == null))
                {
                    VarCollection vc = GetVarCollection(fbi.VarClass);
                    if (vc.FindVariable(fbi.Name) == null)
                        vc.Add(fbi.Clone(vc));
                }
                foreach (VariableBase variableBase in FBInstances)
                    if (variableBase is FBInstance && variableBase.Name != fbi.Name)
                    {
                        var fb = variableBase as FBInstance;
                        if (fb.PouBase != null && fb.PouBase.UserDefined && fb.InstanceVariableManager != null)
                            fb.InstanceVariableManager.PropagateAddPouInstance(fbi, PouName);
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void SingleUpdateBlockInstancesDueToPouStructure(PouBase pouBase)
        {
            foreach (var collection in varCollections)
            {
                for (int w = collection.Count - 1; w >= 0; w--)
                {
                    VariableBase variableBase = collection[w];
                    if (variableBase.IsBuiltIn)
                        continue;

                    var pouVar = pouBase.VariableManager.FindVariable(variableBase.Name);
                    try
                    {
                        if (pouVar == null)
                            collection.Remove(variableBase); //Extra variable
                        else
                        {
                            if (
                                !string.Equals(variableBase.TypeName, pouVar.TypeName,
                                               StringComparison.CurrentCultureIgnoreCase)) //Typediffrent variable
                            {
                                variableBase.TypeName = pouVar.TypeName;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                foreach (VarCollection varCollection in pouBase.VariableManager.varCollections)
                {
                    foreach (VariableBase variableBase in varCollection)
                    {
                        if (!variableBase.IsBuiltIn)
                            try
                            {
                                if (varCollection.FindVariable(variableBase.Name) == null) //UnexistingVariable
                                {
                                    var ownVC = this.getVarCollection(varCollection.VarClass);
                                    var v = variableBase.Clone(ownVC);
                                    ownVC.Add(v);
                                }
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                    }
                }
            }
        }

        internal void UpdateBlockInstancesDueToPouStructure(PouBase pouBase)
        {
            try
            {
                if (pouBase != null && Pou != pouBase)
                {
                    SingleUpdateBlockInstancesDueToPouStructure(pouBase);
                }
                //if (POUName == pouBase.Name)
                //    return;
                foreach (FBInstance fbInstance in fbInstances)
                {
                    if (string.Equals(fbInstance.TypeName, pouBase.Name, StringComparison.CurrentCultureIgnoreCase) ||
                        string.Equals(fbInstance.TypeName, pouBase.DisplayName,
                                      StringComparison.CurrentCultureIgnoreCase))
                    {
                        try
                        {
                            fbInstance.InstanceVariableManager.UpdateBlockInstancesDueToPouStructure(pouBase);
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
            }
        }
        public void ApplyRenamePou(string oldPouName, string newPouName)
        {
            try
            {
                foreach (VariableBase variableBase in FBInstances)
                {
                    var fb = variableBase as FBInstance;
                    if (fb.TypeName == oldPouName)
                        fb.TypeName = newPouName;
                    if (fb.PouBase != null && fb.PouBase.UserDefined)
                        fb.InstanceVariableManager.ApplyRenamePou(oldPouName, newPouName);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateRemoveFBInstance(string blockTag, string pouName)
        {
            var fbi = FindVariable(blockTag) as FBInstance;
            if (fbi == null)
                return;
            RemoveVariable(blockTag, true);
            foreach (VariableBase variableBase in FBInstances)
                if (variableBase is FBInstance)
                {
                    FBInstance fb = variableBase as FBInstance;
                    fb.InstanceVariableManager.PropagateRemoveFBInstance(blockTag, pouName);
                }
        }

        public void PropagateRemovePou(string Name)
        {
            foreach (VariableBase variableBase in FBInstances)
                if (variableBase is FBInstance)
                {
                    FBInstance fbi = variableBase as FBInstance;
                    if (fbi.TypeName == Name)
                        FBInstances.Delete(fbi.Name);
                }
            foreach (VariableBase variableBase in FBInstances)
            {
                if (variableBase is FBInstance)
                {
                    FBInstance fbi = variableBase as FBInstance;
                    fbi.InstanceVariableManager.PropagateRemovePou(Name);
                }
            }
        }

        public int getOutputCount()
        {
            int result = OutputVars.Count;
            return result;
        }

        public void DeleteAccessVariable(string aName)
        {
            AccessVars.Delete(aName);
            Modified = true;
        }

        public AccessVariable getAccessVarByName(string AName)
        {
            int i;
            AccessVariable result = null;
            for (i = 0; i <= AccessVarCount - 1; i++)
            {
                if (AccessVars[i].Name.ToUpper() == AName.ToUpper())
                {
                    result = (AccessVariable)AccessVars[i];
                    break;
                }
            }
            return result;
        }

        //		public TypeManager TypeManager
        //		{
        //			get
        //			{
        //				return FTypeManager;
        //			}
        //			set
        //			{
        //				FTypeManager = value;
        //			}		
        //		}
        public int getFBIndex(TypeManager pTypeManager, string FBName)
        {
            int Result = 0;
            for (int i = 0; i <= Count - 1; i++)
            {
                if (GetVariable(i).getVariableKind() == TVariableKind.FunctionBlock)
                    if (GetVariable(i).Name.ToUpper() == getVariableByName(FBName).Name.ToUpper())
                    {
                        return Result;
                    }
                    else
                        Result++;
            }
            return Result;
        }

        //		public void FillTypeComboBox(ComboBox.ObjectCollection comboItems, bool IncludeGenerics)
        //		{			
        //			Type.fillCombo(comboItems, IncludeGenerics);
        //		}
        //		

        public void RemoveBlockInstances()
        {
            fbInstances.Clear();
        }

        public VarCollection getVarCollection(VariableClass varClass)
        {
            foreach (VarCollection vc in varCollections)
                if ((vc.VarClass | varClass) == varClass)//A set of VariableClasses might be needed
                    return vc;

            return null;
        }

        public VarCollection getVarCollection(ParameterModel model)
        {
            var varCollection = new VarCollection(null);
            foreach (VarCollection vc in varCollections)
                foreach (VariableBase v in vc)
                {
                    var var = v as VariableFF;
                    if (var != null && (model == ParameterModel.None || var.Model == model))
                        varCollection.Add(var);
                }
            return varCollection;
        }

        public VarCollection getVariables(VariableClass variableClass)
        {
            var varCollection = new VarCollection(null);
            foreach (VarCollection vc in varCollections)
            {
                if ((vc.VarClass | variableClass) == variableClass)
                    varCollection.Add(vc);
            }
            return varCollection;
        }
        public VarCollection getVarCollection(string filter)
        {
            foreach (VarCollection vc in varCollections)
                if (vc.VarClass.ToString() == filter)
                    return vc;

            var varCollection = new VarCollection(null);
            foreach (VarCollection vc in varCollections)
                foreach (VariableBase v in vc)
                {
                    var var = v as VariableFF;
                    if (var != null && ((string.Equals(filter, "all", StringComparison.InvariantCultureIgnoreCase)) || (filter == ParameterModel.None.ToString() || var.Model.ToString() == filter)))
                        varCollection.Add(var);
                }

            return varCollection;
        }

        public override void DoVariableChangeEventHandler(object sender, VariableChangeEventArgs e)
        {
            if (Pou != null)
                Pou.UpdateRelativeIndexes();
        }

        public void AddVarList(VariableClass varClass, VarCollection varList)
        {
            var vc = getVarCollection(varClass);
            if (vc != null)
            {
                vc.Add(varList);
                if (FOnChange != null)
                    FOnChange(this);
            }
        }

        protected override void CreateVariableLists()
        {
            try
            {
                base.CreateVariableLists();
                inputVars = new VarCollection(this, VariableClass.Input); // new VariableList(this, TVariableClass.Input);
                varCollections.Add(inputVars);
                outputVars = new VarCollection(this, VariableClass.Output);
                //new VariableListCollection(this, TVariableClass.Output);
                varCollections.Add(outputVars);
                inputEvents = new VarCollection(this, VariableClass.InputEvent);
                //new VariableListCollection(this,TVariableClass.InputEvent);
                varCollections.Add(inputEvents);
                outputEvents = new VarCollection(this, VariableClass.OutputEvent);
                //new VariableListCollection(this,TVariableClass.OutputEvent);
                varCollections.Add(outputEvents);
                inOutVars = new VarCollection(this, VariableClass.InOut);
                //new VariableListCollection(this,TVariableClass.InOut);
                varCollections.Add(inOutVars);
                externalVars = new VarCollection(this, VariableClass.Extern);
                //new VariableListCollection(this,TVariableClass.Extern);
                varCollections.Add(externalVars);

                var dataVC = getVarCollection(VariableClass.Data);
                if (dataVC == null)
                {
                    dataVars = new VarCollection(this, VariableClass.Data);
                    varCollections.Add(dataVars);
                }
                else dataVars = dataVC;
                //new VariableListCollection(this,TVariableClass.Extern);
                //varCollections.Add(dataVars);

                localVars = new VarCollection(this, VariableClass.Local);
                varCollections.Add(localVars);

                staticLocalVars = VariableManagerType == VariableManagerType.Pou ? new VarCollection(this, VariableClass.StaticLocal) : Pou != null ? Pou.VariableManager.StaticLocalVars : null;
                if (StaticLocalVars != null)
                {
                    StaticLocalVars.VarCollectionType = VarCollectionType.Static;
                    varCollections.Add(StaticLocalVars);
                }

                tempVars = new VarCollection(this, VariableClass.Temp);
                //new VariableListCollection(this,TVariableClass.Temp);
                varCollections.Add(TempVars);
                fbInstances = new VarCollection(this, VariableClass.FunctionBock);
                //new FBInstanceListCollection(this, TVariableClass.FBInstance);
                varCollections.Add(FBInstances);

                implicitLocalVars = new VarCollection(this, VariableClass.ImplicitLocal);
                //new VariableListCollection(this, TVariableClass.ImplicitLocal);
                varCollections.Add(ImplicitLocalVars);

                AccessVars = new VarCollection(this, VariableClass.AccessVar);
                //new VariableListCollection(this, TVariableClass.ImplicitLocal);
                varCollections.Add(AccessVars);

                varCollections.Add(GlobalVars);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void Import(VariableManager source)
        {
            if (source == this)
                return;
            Clear();

            foreach (VarCollection vc in source.varCollections)
                if (vc.VarClass != VariableClass.Global && vc.VarClass != VariableClass.StaticLocal)
                {
                    try
                    {
                        var destVc = getVarCollection(vc.VarClass);
                        vc.CopyTo(destVc, this);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

            //            Pou = source.pou;
        }

        //ke860901
        public VariableManager Clone()
        {
            return Clone(VariableManagerContainer, VariableManagerType.Pou);
        }

        public VariableManager Clone(VariableManagerType vmType)
        {
            return Clone(VariableManagerContainer, vmType);
        }

        public virtual VariableManager Clone(IVariableManagerContainer container, VariableManagerType vmType)
        {
            var clone = new VariableManager(container, vmType);
            clone.Import(this);
            return clone;
        }

        public virtual InstanceVariableManager CloneInstance(IVariableManagerContainer container,
                                                             VariableManagerType vmType)
        {
            var clone = new InstanceVariableManager(container, vmType);
            clone.Import(this);
            clone.VariableManagerType = VariableManagerType.Instance;
            return clone;
        }
        public Variable MultipleVar
        {
            get { return InputVars.MultiVar ?? outputVars.MultiVar; }
        }
        public InstanceVariableManager Instantiate(FBInstance container)
        {
            var clone = CloneInstance(container, VariableManagerType.Instance);
            if (clone.MultipleVar != null)
            {
                clone.MultipleVar.VarCollection.Collapse();
                clone.MultipleVar.VarCollection.Expand();
            }
            return clone;
        }

        //public VarCollection VariablesByRelativeIndex
        //{
        //    get
        //    {
        //        VarCollection res = new VarCollection(this,VariableClass.None); 
        //        SortedList<,> 
        //    }
        //}
        public VariableBase getVariableByRelativeIndex(int RelativeIndex)
        {
            for (int i = 0; i < Count; i++)
            {
                var var = GetVariable(i);
                if (var == null)
                    return null;
                if (Pou != null && (Pou.Body != null) || var.RelativeIndex == 65535)
                    var.RelativeIndex = (UInt32)i;
                if (var.RelativeIndex == RelativeIndex)
                    return var;
            }
            return null;
        }


        public virtual string getDefinitionCode()
        // this method should be overriden for Action's ContainerVariableManager
        {
            return getDefinitionCode(0);
        }

        private static string GetVariableRelatedLocalVarCode(VariableBase v)
        {
            string result = "";
            if (v != null)
            {
                if (string.IsNullOrEmpty(v.Name))
                    return "";

                DataType type = v.Type.SourceDT;
                result += v.Type.GetRefrenceCode() + " " + v.Name +
                          "Local" + (type.GetLeafType().Name.ToLower() == "string" ? "[255]" : "") + ";\r\n";
            }
            return result;
        }

        public override string getDefinitionCode(int lineNumber)
        // this method should be overriden for Action's VariableManager
        {
            string result = "";
            try
            {
                if (StaticNums.isCSharp)
                {
                    result += "\r\n";

                    foreach (VarCollection vc in varCollections)
                        //  if (vc.VarClass != VariableClass.Global)
                        if (vc.Count > 0)
                        {
                            result += "//============= " + vc.VarClass + " =====================\r\n";
                            foreach (VariableBase v in vc)
                                if (v.Name != null && v.Name.Trim() != "")
                                    result += "public " + v.getDeclarationCode();
                        }

                    //result += "//============= Result =====================\r\n";
                    //result += Pou.ReturnType.SourceDT.getRefrenceCode() + " " + Pou.Name + "Result;\r\n";

                    if (inputVars.Count + outputVars.Count + InOutVars.Count > 0)
                    {
                        result += "\r\n";
                    }
                    if (InputVars.Count > 0)
                    {
                        result += "//============= LocalInputs ================\r\n";
                        foreach (VariableBase v in InputVars)
                        {
                            result += GetVariableRelatedLocalVarCode(v);
                        }
                    }
                    if (OutputVars.Count > 0)
                    {
                        result += "//============= LocalOutputs =====================\r\n";
                        foreach (VariableBase v in OutputVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                    if (InOutVars.Count > 0)
                    {
                        result += "//============= LocalInOuts =====================\r\n";
                        foreach (VariableBase v in InOutVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                }
                else // C++
                {
                    //result += "public:\r\n";

                    if (!(Pou != null && Pou.Body is BodySFC) && StaticNums.haveBreakpoint
                        /*ke 841202 && !(pou.Body is BodyFBD)*/)
                    {
                        result += "//============= Extra Vars For Debugging =====================\r\n";
                        result += "bool breakPoint[" + lineNumber + "];\r\n";
                        result += "int CfileIP;\r\n";
                    }

                    foreach (VarCollection vc in varCollections)
                        //     if (vc.VarClass != VariableClass.Global)
                        if (vc.VarClass != VariableClass.Function)
                            if (vc.Count > 0)
                            {
                                result += "//============= " + vc.VarClass + " =====================\r\n";
                                foreach (VariableBase v in vc)
                                    result += v.getDeclarationCode();
                            }

                    //result += "//============= Result =====================\r\n";
                    //result += Pou.ReturnType.SourceDT.getRefrenceCode() + " " + Pou.Name + "Result;\r\n";


                }
                var sl = new StringList { Text = result };
                //     generatedCodePosition.LineNo += sl.Count;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return result;
        }


        public override string getParamCode(int lineNumber)
        // this method should be overriden for Action's VariableManager
        {
            string result = "";
            try
            {
                if (StaticNums.isCSharp)
                {
                    result += "\r\n";

                    foreach (VarCollection vc in varCollections)
                        //  if (vc.VarClass != VariableClass.Global)
                        if (vc.Count > 0)
                        {
                            result += "//============= " + vc.VarClass + " =====================\r\n";
                            foreach (VariableBase v in vc)
                                if (v.Name != null && v.Name.Trim() != "")
                                    result += "public " + v.getDeclarationCode();
                        }

                    //result += "//============= Result =====================\r\n";
                    //result += Pou.ReturnType.SourceDT.getRefrenceCode() + " " + Pou.Name + "Result;\r\n";

                    if (inputVars.Count + outputVars.Count + InOutVars.Count > 0)
                    {
                        result += "\r\n";
                    }
                    if (InputVars.Count > 0)
                    {
                        result += "//============= LocalInputs ================\r\n";
                        foreach (VariableBase v in InputVars)
                        {
                            result += GetVariableRelatedLocalVarCode(v);
                        }
                    }
                    if (OutputVars.Count > 0)
                    {
                        result += "//============= LocalOutputs =====================\r\n";
                        foreach (VariableBase v in OutputVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                    if (InOutVars.Count > 0)
                    {
                        result += "//============= LocalInOuts =====================\r\n";
                        foreach (VariableBase v in InOutVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                }
                else // C++
                {
                    //result += "public:\r\n";


                    if (!(Pou != null && Pou.Body is BodySFC) && StaticNums.haveBreakpoint
                        /*ke 841202 && !(pou.Body is BodyFBD)*/)
                    {
                        result += "//============= Extra Vars For Debugging =====================\r\n";
                        result += "bool breakPoint[" + lineNumber + "];\r\n";
                        result += "int CfileIP;\r\n";
                    }
                    int i = 0;
                    int j = 0;

                    foreach (VarCollection vc in varCollections)
                        //     if (vc.VarClass != VariableClass.Global)
                        if (vc.VarClass != VariableClass.Function)
                            if (vc.Count > 0)
                            {
                                result += "//============= " + vc.VarClass + " =====================\r\n";
                                foreach (VariableBase v in vc)
                                {
                                    if (v.VarClass == VariableClass.Input || v.VarClass == VariableClass.Output)
                                    {
                                       j++;
                                    }
                                    else if (v.VarClass == VariableClass.Local &&
                                         !v.Name.Equals("Attributes", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("ST_REV", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("TAG_DESC", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("STRATEGY", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("ALERT_KEY", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("MODE_BLK", StringComparison.OrdinalIgnoreCase) &&
                                         !v.Name.Equals("BLOCK_ERR", StringComparison.OrdinalIgnoreCase)
                                         )
                                    {
                                       j++;
                                    }
                                }
                            }


                    if (inputVars.Count + outputVars.Count + InOutVars.Count > 0)
                    {
                        result += "int i=0; \r\n";
                        result += "nParameters ="+ j+/*(inputVars.Count + outputVars.Count + InOutVars.Count) +*/ ";\r\n";
                        result += "pParameters = (stParameter*)malloc(nParameters * sizeof(stParameter)); \r\n if (pParameters) \r\n {  \r\n";
                        }

                    foreach (VarCollection vc in varCollections)
                        //     if (vc.VarClass != VariableClass.Global)
                        if (vc.VarClass != VariableClass.Function)
                            if (vc.Count > 0)
                            {
                                result += "//============= " + vc.VarClass + " =====================\r\n";
                                foreach (VariableBase v in vc)
                                {
                                    if (v.VarClass == VariableClass.Input || v.VarClass == VariableClass.Output)
                                    { 
                                        result += ("init_parameter(&pParameters[" + i + "], &" + v.Name + ", sizeof(" + v.Name + ")," + v.getVtypeCode() + ",\"" + v.Name + "\"," + v.getVarClassCode() + "," + v.getVariableRetentivityType() +","
                                                                                        +v.getReadOnly()+
                                                                                        ", _PU_PV, _MB_ROut, 1, 1)"+";\r\n");
                                    i++;
                                    }
                                   else if (v.VarClass == VariableClass.Local &&
                                        !v.Name.Equals("Attributes", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("ST_REV", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("TAG_DESC", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("STRATEGY", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("ALERT_KEY", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("MODE_BLK", StringComparison.OrdinalIgnoreCase) &&
                                        !v.Name.Equals("BLOCK_ERR", StringComparison.OrdinalIgnoreCase)
                                        )
                                    {
                                        result += ("init_parameter(&pParameters[" + i + "], &" + v.Name + ", sizeof(" + v.Name + ")," + v.getVtypeCode() + ",\"" + v.Name + "\"," + v.getVarClassCode() + "," + v.getVariableRetentivityType() + ","
                                                                                       + v.getReadOnly() +
                                                                                       ", _PU_PV, _MB_ROut, 1, 1)" + ";\r\n");
                                        i++;
                                    }
                                }
                            }

                    //result += "//============= Result =====================\r\n";
                    //result += Pou.ReturnType.SourceDT.getRefrenceCode() + " " + Pou.Name + "Result;\r\n";


                }
                var sl = new StringList { Text = result };
                //     generatedCodePosition.LineNo += sl.Count;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return result;
        }

        public string getZ_CTORCode(int lineNumber)
        // this method should be overriden for Action's VariableManager
        {
            string result = "";
            try
            {
                if (StaticNums.isCSharp)
                {
                    result += "\r\n";

                    foreach (VarCollection vc in varCollections)
                        //  if (vc.VarClass != VariableClass.Global)
                        if (vc.Count > 0)
                        {
                            result += "//============= " + vc.VarClass + " =====================\r\n";
                            foreach (VariableBase v in vc)
                                if (v.Name != null && v.Name.Trim() != "")
                                    result += "public " + v.getDeclarationCode();
                        }

                    //result += "//============= Result =====================\r\n";
                    //result += Pou.ReturnType.SourceDT.getRefrenceCode() + " " + Pou.Name + "Result;\r\n";

                    if (inputVars.Count + outputVars.Count + InOutVars.Count > 0)
                    {
                        result += "\r\n";
                    }
                    if (InputVars.Count > 0)
                    {
                        result += "//============= LocalInputs ================\r\n";
                        foreach (VariableBase v in InputVars)
                        {
                            result += GetVariableRelatedLocalVarCode(v);
                        }
                    }
                    if (OutputVars.Count > 0)
                    {
                        result += "//============= LocalOutputs =====================\r\n";
                        foreach (VariableBase v in OutputVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                    if (InOutVars.Count > 0)
                    {
                        result += "//============= LocalInOuts =====================\r\n";
                        foreach (VariableBase v in InOutVars)
                            result += GetVariableRelatedLocalVarCode(v);
                    }
                }
                else // C++
                {
                    
                    foreach (VarCollection vc in varCollections)
                        //     if (vc.VarClass != VariableClass.Global)
                        if (vc.VarClass != VariableClass.Function)
                            if (vc.Count > 0)
                            {
                                result += "//============= " + vc.VarClass + " =====================\r\n";
                                foreach (VariableBase v in vc)
                                    result += v.getZ_CTOR_Code(); 
                            }
                }
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return result;
        }


        public static void GetDataVarCode(DataVariable dataVariable, ref string DataVarCode)
        {

            try
            {
                if (DataVarCode == null)
                    DataVarCode = "";
                if (dataVariable.DataAddress < 0 && dataVariable.DataRelativeAddress < 0)
                {
                    MainManager.WriteError("Invalid address for Data Variable \"" + dataVariable.Name + "\"");
                    return;
                }
                var atNL = ""; // "@nl";
                DataVarCode += "";

                var extVarFFType = dataVariable. /*Variable*/Type.SourceDT.GetLeafType();

                var ffbBaseType = extVarFFType.BaseType.GetRefrenceCode();
                if (dataVariable.ReadWriteType == FFB.FBD.Control.ParamReadWriteType.Read)
                {
                    if (dataVariable.DataAddress >= 0)
                        DataVarCode += dataVariable.Name + "= (" + ffbBaseType + ")* (MB_Register+ " + dataVariable.DataAddress + ") ;";
                    if (dataVariable.DataRelativeAddress >= 0)
                        DataVarCode += dataVariable.Name + "= (" + ffbBaseType + ")* (MB_Register+StartDataAddress " + dataVariable.DataRelativeAddress + ") ;";
                    //(*(MB_Register + 8))
                }
                else
                {
                    if (dataVariable.DataAddress > 0)
                        DataVarCode += " (" + ffbBaseType + " )* (MB_Register+ " + dataVariable.DataAddress + ") = " + dataVariable.Name + ";";
                    else if (dataVariable.DataRelativeAddress > 0)
                        DataVarCode += " (" + ffbBaseType + " )* (MB_Register+StartDataAddress " + dataVariable.DataRelativeAddress + ") = " + dataVariable.Name + ";";

                }

                //if (!ffbBaseType.StartsWith("DS"))
                // ffbBaseType = GeneratedCodeTypeManager.CMappedType(ffbBaseType);
                //  extVarFFType = TypeManager.Instance.GetDataType(ffbBaseType);

                //   var extFFVarBaseType = extVarFFType.BaseType;
                //var ffSubIndexPart = "";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public string getSnapInCode()
        {
            string result = "";
            return "";
            if (StaticNums.isCSharp)
                result = "public override void SnapIn() \r\n";
            //else
            //    result = "void"+  +"SnapIn() \r\n";

            result += "{\r\n";
            string localIdent = ConfigFile.getTabs(1);
            foreach (VariableBase v in InputVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + " , " + v.Name + ");\r\n";
                else
                    result += localIdent + v.Name + "Local = " + v.Name + ";\r\n";
            }

            /* assignment a = a is redundant!
             * 
            foreach (VariableBase v in LocalVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + " , " + v.Name + ");\r\n";
                else
                    result += localIdent + v.Name + " = " + v.Name + ";\r\n";
            }
             */
            foreach (VariableBase v in StaticLocalVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + " , " + v.Name + ");\r\n";
                else
                    result += localIdent + v.Name + " = " + v.Name + ";\r\n";
            }
            foreach (VariableBase v in OutputVars) //ke860911
            {
                result += localIdent + "if (ManualModeActive)\r\n";
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + "Local , " + v.Name + ");\r\n";
                else
                    result += localIdent + v.Name + "Local = " + v.Name + ";\r\n";

            }

            foreach (VariableBase v in inOutVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + "Local , " + v.Name + ");\r\n";
                else
                    result += localIdent + v.Name + "Local = " + v.Name + ";\r\n";
            }

            //foreach (VariableBase v in LocalVars)
            //    result += localIdent + v.Name + " = " + v.Name + ";\r\n";

            //foreach (VariableBase v in ImplicitLocalVars)
            //    result += localIdent + v.Name + " = " + v.Name + ";\r\n";


            result += "}\r\n";
            return result;
        }

        public string getSnapOutCode()
        {
            string result = "";
            return result;
            string localIdent = ConfigFile.getTabs(1);

            if (StaticNums.isCSharp)
                result = "public override void SnapOut() \r\n";
            // else
            //  result = "virtual void SnapOut() \r\n";
            result += "{\r\n";
            foreach (VariableBase v in OutputVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + " , " + v.Name + "Local);\r\n";
                else
                    result += localIdent + v.Name + " = " + v.Name + "Local;\r\n";
            }


            foreach (VariableBase v in InOutVars)
            {
                if (v.TypeName.ToLower() == "string")
                    result += localIdent + "strcpy(" + v.Name + " , " + v.Name + "Local);\r\n";
                else
                    result += localIdent + v.Name + " = " + v.Name + "Local;\r\n";
            }

            //foreach (VariableBase v in LocalVars)
            //    result += localIdent + v.Name + " = " + v.Name + ";\r\n";

            //foreach (VariableBase v in ImplicitLocalVars)
            //    result += localIdent + v.Name + " = " + v.Name + ";\r\n";

            result += "}\r\n";
            return result;
        }

        public string getIncludeCode()
        {
            if (StaticNums.isCSharp)
            {
                return "\r\n";
            }
            string result = "";
            var NameList = new ArrayList();
            try
            {
                PouBase func;
                var dep = Pou.DependentUserDefinedPous;
                if (dep.Count > 0)
                {
                    //for (int i = 0; i < fbInstances.Count; i++)
                    foreach (PouBase pouBase in Pou.DependentUserDefinedPous)
                    {
                        //func = BlockDepository.Instance.FunctionBlockDepository[fbInstances[i].TypeName];
                        //if (func!=null)
                        if (!(NameList.Contains(/*fbInstances[i].Type.GetRefrenceCode())*/pouBase.DisplayName)) && pouBase.UserDefined)
                        {
                            result += "#include \"" + /*fbInstances[i].Type.GetRefrenceCode()*/pouBase.DisplayName + ".h\"\r\n";
                            NameList.Add(/*fbInstances[i].TypeName*/pouBase.DisplayName);
                        }
                    }
                }
                //TODO: Check KE900227
                //KE if (functionInstances.Count > 0)
                //{
                //    for (int i = 0; i < functionInstances.Count; i++)
                //        //foreach(VarList vl in functionInstances)
                //        //foreach(FBInstance v in vl)
                //        //foreach (FBInstance v in functionInstances[i].)
                //    {
                //        var v = (FBInstance) functionInstances[i];
                //        if (!(NameList.Contains(v.POU.Name)) && v.POU.UserDefined)
                //        {
                //            //      if (v.POU.PouType == PouType.Function)
                //            //         localPOUName = v.POU.SingleName + "Function";
                //            //    else
                //            string localPOUName = v.POU.SingleName;

                //            result += "#include \"" + localPOUName + ".h\"\r\n";
                //            NameList.Add(v.POU.Name);
                //        }
                //    }
                //}
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            NameList.Clear();
          return result;
        }

        public override string getParamName(int indx)
        {
            string result = null;
            if (indx < InputVars.Count)
                result = InputVars[indx].Name;
            else if (indx >= InputVars.Count && indx < InputVars.Count + InOutVars.Count)
                result = InOutVars[indx - InputVars.Count].Name;
            else if (indx >= InputVars.Count + InOutVars.Count &&
                     indx < InputVars.Count + OutputVars.Count + InOutVars.Count)
                result = OutputVars[indx - InputVars.Count - InOutVars.Count].Name;

            return result;
        }

        private static string getInitialValueCode(VariableBase v)
        {
            if (v.InitialValueObj != null)
            {
                var res = v.InitialValueObj.GetCode();
                return res;
            }
            if (v.ActualType != null && v.ActualType.GetLeafType() != null && v.ActualType.GetLeafType().InitialValue != null)
            {
                var vv = v.ActualType.GetLeafType();
                return vv.InitialValue.GetCode();
            }
            return v.InitialValue;
        }

        public override VariableBase CreateVariable(VarCollection vc)
        {
            switch (vc.VarClass)
            {
                case VariableClass.Extern: return new ExternalVariable(vc);
                case VariableClass.Data   : return new DataVariable(vc);
                case VariableClass.AccessVar: return new AccessVariable(vc);
                case VariableClass.Function:
                case VariableClass.FunctionBock:
                    return new FBInstance(vc, null);
                default:
                    return new Variable(vc);
            }
        }
        private ushort RelativeDataAddressStart
        {
            get
            {
                if (!(this.ContainerFBInstance is FBInstance))
                    return 0;
                var fbi = this.ContainerFBInstance as FBInstance;
                return (ushort) fbi.DataAddress;
            }
        }

        public List<Variable> AllVars
        {
            get
            {
                var allVars = new List<Variable>();
                foreach (Variable v in InputVars)
                    if (!v.IsENIENO)
                    allVars.Add(v);
                foreach (Variable v in OutputVars)
                    if (!v.IsENIENO)
                        allVars.Add(v);
                foreach (Variable v in LocalVars)
                    if (!v.IsBuiltIn)
                        allVars.Add(v);
                return allVars; 
            }
        }

        public List<Variable> AllVarsIncludingFBVars
        {
            get
            {
                var allVars = new List<Variable>();
                foreach (Variable v in InputVars)
                    if (!v.IsENIENO)
                        allVars.Add(v);
                foreach (Variable v in OutputVars)
                    if (!v.IsENIENO)
                        allVars.Add(v);
                foreach (Variable v in LocalVars)
                    if (!v.IsBuiltIn)
                        allVars.Add(v);

                foreach (Variable v in ImplicitLocalVars)
                    if (!v.IsBuiltIn)
                        allVars.Add(v);

                foreach (FBInstance v in fbInstances)
                    if (!v.IsBuiltIn)
                        foreach (Variable v1 in v.InstanceVariableManager.AllVars)
                            allVars.Add(v1);
                return allVars;

            }
        }
        public List<Variable> AllVarsNotIncludingFBVars
        {
            get
            {
                var allVars = new List<Variable>();
                foreach (Variable v in InputVars)
                    if (!v.IsENIENO)
                        allVars.Add(v);
                foreach (Variable v in OutputVars)
                    if (!v.IsENIENO)
                        allVars.Add(v);
                foreach (Variable v in LocalVars)
                    if (!v.IsBuiltIn)
                        allVars.Add(v);

                foreach (Variable v in ImplicitLocalVars)
                    if (!v.IsBuiltIn)
                        allVars.Add(v);

                return allVars;

            }

        }
        public void getAllInternalFBVars(out List<KeyValuePair<FBInstance, Variable>> FBIstance_variablesPair)
        {
            FBIstance_variablesPair = new List<KeyValuePair<FBInstance, Variable>>();

            foreach (FBInstance fbi in fbInstances)
                if (!fbi.IsBuiltIn)
                    foreach (Variable v1 in fbi.InstanceVariableManager.AllVars)
                    {
                        var pair = new KeyValuePair<FBInstance, Variable>(fbi,v1);
                        FBIstance_variablesPair.Add(pair);
                    }
        }

             
        public string getVariablesInitCode()
        {
            string result = "";
            try
            {
                if (StaticNums.isCSharp)
                    result = "public override void VariableInit()\r\n{\r\n";
                // else
                //  result = "virtual void VariableInit() \r\n";

                VarCollection vars = inputVars.Clone(inputVars.Parent);
                vars.Add(OutputVars);
                vars.Add(InOutVars);
                vars.Add(LocalVars);
           foreach(DataVariable dv in DataVars)
               if (!dv.IsBindVariable)
                    vars.Add(dv);

                //            vars.Add(ImplicitLocalVars);
                foreach (VariableBase v in implicitLocalVars)
                    if (v.Name != "")
                        vars.Add(v);

                if (vars.Count > 0)
                    foreach (VariableBase v in vars)
                    {
                        if (v == null || v.Name == null || (v.Name.Trim() == "") || v.FfbbaseDeclarationIgnore)
                            continue;
                        try
                        {
                            result += getVariableInit(v);
                            //MainManager.WriteInfo(v.Name + " ok");
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }

                if (InputVars.FindVariable("ENI") != null)
                {
                    result += "ENI = true;\r\n";
                }
                var vl = new List<FBInstance>();
                
                foreach(FBInstance fb in fbInstances)
                {
                    vl.Add(fb);
                }
                foreach (FBInstance fbi in vl)
                {
                //KE    if (Project.ProjectEmbed.Instance == null)
                        result += fbi.Name + ".Initialize();\r\n";
                    //KE  else
                    //KE    result += fbi + ".Initialize("+"StartAddress+"+ fbi.RelativeDataAddress+");\r\n";
                    
                    
                    
                    
                    //              result += s + ".ENI = true ;\r\n";
                }

                if (StaticNums.isCSharp)
                    result += "}\r\n";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }
        public string getVariablesFinalizeCode()
        {
            string result = "";
            // else
            //  result = "virtual void VariableInit() \r\n";

            var vl = new List<string>();
            vl.AddRange(fbInstances.Names);

            foreach (string s in vl)
            {
                result += s + ".Finalize();\r\n";
                //              result += s + ".ENI = true ;\r\n";
            }
            return result;
        }

        private static string getVariableInit(VariableBase v)
        {
            string result = "";
            if (!v.Modified && (v.Name == "ENI"))
            {
                v.InitialValueObj = new LiteralValue("True");
            }
            string type = v.ActualType.Name;//TypeName; // v.Type.GetRefrenceCode();
            string localvarName = v.Name;


            result += getInitialCode(v, localvarName, type);

            return result;
        }

        internal static string getInitialCode(VariableBase v, string varName, string type,string instanceName ="")
        {
            string result = "";
            string resCode = "";
            string isFirstInitCode = "";
            string VariableMB_RegReference = "";
            if (v.TypeName.ToLower() == "string")
                return "";
            var instanceNamePrefix = "";
            if (!string.IsNullOrEmpty(instanceName))
                instanceNamePrefix = instanceName + ".";
            if (v is DataVariable || (v is Variable && ((Variable)v).RelatedDataVar != null))
            {
                try
                {
                    DataVariable dv = v as DataVariable;
                    if (dv == null)
                        dv = ((Variable)v).RelatedDataVar;
                    if (dv.IsPersistData || v.Name.ToLower().Contains("persist"))
                    {
                        isFirstInitCode = "if ( *(uint16_t*) (MB_Register + 19900) !=0) \r\n";
                        //return resCode;
                    }
                    string initValStr = getInitialValueCode(v);
                    var extVarFFType = dv. /*Variable*/Type.SourceDT.GetLeafType();
                    var ffbBaseType = extVarFFType.BaseType.GetRefrenceCode();
                    
                    if (dv.ReadWriteType == FFB.FBD.Control.ParamReadWriteType.Read ||
                        dv.ReadWriteType == FFB.FBD.Control.ParamReadWriteType.Write)
                    {
                        if (dv.DataAddress >= 0)
                            resCode = " *(" + ffbBaseType + "*) (MB_Register+ " + dv.DataEffectiveAddress + ") =" + initValStr + ";//" + dv.Name + "\r\n";
                        if (dv.DataRelativeAddress >= 0)
                            resCode = "*(" + ffbBaseType + "*) (MB_Register + " + instanceNamePrefix+ "StartDataAddress +" + dv.DataRelativeAddress + ") =" + initValStr + ";//" + dv.Name + "\r\n ";
                    }
                    //      if (dv.ReadWriteType == ParamReadWriteType.Read)                        
                    //     return resCode;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            var varMBRegLHS = "";
            switch (type.ToUpper())
            {
                case "DATETIME":
                    Expression exp;
                    string msg;
                    BlockDepository.Instance.ExpressionParser.ParseExpression(null, null, v.InitialValue, out msg,
                                                                              out exp);
                    if (exp is DATE)
                    {
                        var date = exp as DATE;
                        result = varName + " = new DateTime(" +
                                 date.Year + ", " + date.Month + ", " + date.Day + ");\r\n";
                    }
                    else if (exp is DATE_AND_TIME)
                    {
                        var dateTime = exp as DATE_AND_TIME;
                        result = varName + " = new DateTime(" +
                                 dateTime.date.Year + ", " + dateTime.date.Month + ", " + dateTime.date.Day +
                                 ", " + dateTime.time_of_day.DayHour + ", " + dateTime.time_of_day.DayMin +
                                 ", " + dateTime.time_of_day.DaySecond + ");\r\n";
                    }
                    else if (exp is TIME_OF_DAY)
                    {
                        var timeOfDay = exp as TIME_OF_DAY;
                        result = varName + " = new DateTime(" +
                                 "0 , 0, 0, " + timeOfDay.DayHour + ", " + timeOfDay.DayMin +
                                 ", " + timeOfDay.DaySecond + ");\r\n";
                    }
                    break;

                case "TIMESPAN":

                    BlockDepository.Instance.ExpressionParser.ParseExpression(null, null, v.InitialValue, out msg,
                                                                              out exp);
                    if (exp is TIME)
                    {
                        var time = exp as TIME;
                        result = varName + " = new TimeSpan(" +
                                 time.Hour + ", " + time.Minutes + ", " + time.Seconds + ");\r\n";
                    }
                    else if (exp is Duration)
                    {
                        var duration = exp as Duration;
                        result = varName + " = new TimeSpan(" +
                                 duration.Hour + ", " + duration.Minutes + ", " + duration.Seconds + ", " +
                                 duration.MilliSeconds + ");\r\n";
                    }
                    else if (exp is DayTime)
                    {
                        var dayTime = exp as DayTime;
                        result = varName + " = new TimeSpan(" +
                                 dayTime.DayHour + ", " + dayTime.DayMin + ", " + dayTime.DaySecond + ");\r\n";
                    }
                    break;

                case "STRING":

                    result += varName + " = \"\";\r\n";
                    break;

                case "WSTRING":
                    result = string.Format("{0} = {2}{1}{2};\r\n", varName, getInitialValueCode(v), "\"");
                    break;
                case "CHAR":
                    result = varName + " = '" + getInitialValueCode(v) + "';\r\n";
                    break;

                case "BOOL":
                    if (v.InitialValue == null || v.InitialValue.Equals("0") ||
                        v.InitialValue.ToLower().Equals("false"))
                        result = varName + " = false;\r\n";
                    else
                        result = varName + " = true;\r\n";
                    break;


                default:
                    switch (v.ActualType.GetLeafType().BaseType.Composition)
                    {
                        case TComposition.Basic:
                            //     resCode = "";
                            string initValStr = getInitialValueCode(v);

                            if (v is DataVariable)
                            {
                                var dv = v as DataVariable;
                                var extVarFFType = dv. /*Variable*/Type.SourceDT.GetLeafType();
                                var ffbBaseType = extVarFFType.BaseType.GetRefrenceCode();
                                
                                if (dv.ReadWriteType == FFB.FBD.Control.ParamReadWriteType.Read ||
                                    dv.ReadWriteType == FFB.FBD.Control.ParamReadWriteType.Write)
                                {
                                    if (dv.DataAddress >= 0)
                                        varMBRegLHS = " *(" + ffbBaseType + "*) (MB_Register+ " + dv.DataEffectiveAddress + ") " ;
                                    if (dv.DataRelativeAddress >= 0)
                                        varMBRegLHS = "*(" + ffbBaseType + "*) (MB_Register + StartDataAddress +" + dv.DataRelativeAddress + ") "  ;
                                    
                                        resCode += varMBRegLHS + " =" + initValStr + ";\r\n";
                                }
                                //      if (dv.ReadWriteType == ParamReadWriteType.Read)
                                //         return resCode;
                            }
                            //if (!string.IsNullOrEmpty(resCode))
                        //    resCode = varName + " = " +  initValStr + ";\r\n"+ resCode;
                            //=" + initValStr + ";\r\n";
//                            if (!string.IsNullOrEmpty(varMBRegLHS))
                            var strctIOParamPrefix = "";
                            if (v.VariableManager is VariableManager &&
                                ((VariableManager)v.VariableManager).Pou != null &&
                                (((VariableManager)v.VariableManager).Pou).IsStructIO)
                            {
                                if (v.VarClass == VariableClass.Output)
                                {
                                    strctIOParamPrefix = "Outputs.";
                                }
                                else if (v.VarClass == VariableClass.Input)
                                {
                                    strctIOParamPrefix = "Inputs.";
                                }
                                else if (v.VarClass == VariableClass.Local)
                                {
                                    strctIOParamPrefix = "Params.";
                                }
                                //
                            }
                            resCode += instanceNamePrefix + strctIOParamPrefix+v.Name + " = " + initValStr + ";\r\n";  
                       //     result += resCode;//resCode != ""
                                       //  ? resCode
                                         //: "";
                            break;
                        case TComposition.Structure:
                            {
#if HISTT//2
                                foreach (VariableBase field in v.GetElements())
                                {
                                    if (field.InitialValueObj != null)
                                    {
                                        string stringValue = field.InitialValueObj.GetCode();
#else			    
                                var struc = v.Type.SourceDT.BaseType as Struct;

                                var sv = v.InitialValueObj as StructValue;
                                if (struc != null)
                                    foreach (VariableBase field in struc.Fields)
                                    {
                                        if (sv != null && sv.StructValues[field.Name] != null &&
                                            (sv.StructValues[field.Name].StringValue != null ||
                                             sv.StructValues[field.Name].Value != null))
                                        {
                                            StructValueItem svi = sv.StructValues[field.Name];
                                            string stringValue = svi.Value.GetCode() ?? svi.StringValue;
#endif
                                            string fieldVal = "";
                                            const string deliminator = "\"";
                                            DataType fieldDT = field.Type.SourceDT.GetLeafType();


                                            if (fieldDT.Name.ToUpper() ==
                                                 ElementaryTypesEnum.STRING.ToString().ToUpper()
                                                  &&
                                                !fieldVal.Contains("\""))
                                            {

                                                fieldVal =
                                                         string.Format("strcpy({0}.{1}, {3}{2}{3});\r\n",instanceNamePrefix + varName, field.Name,
                                                                       stringValue, deliminator);

                                            }
                                            else if (fieldDT.Name.ToUpper() == ElementaryTypesEnum.WSTRING.ToString().ToUpper()
                                                    && !fieldVal.Contains("\""))
                                            {
                                                fieldVal =
                                                         string.Format("{0}.{1} = {3}{2}{3};\r\n", instanceNamePrefix +varName, field.Name,
                                                                       stringValue, deliminator);
                                            }
                                            else
                                            {
                                                fieldVal =
                                                    string.Format("{0}.{1}={2};\r\n",instanceNamePrefix+  varName, field.Name,
                                                                  stringValue);
                                            }

                                            result += fieldVal;
                                        }
                                        else
                                            result += instanceNamePrefix + varName + "." + field.Name + "=" + field.InitialValue +
                                                      ";\r\n";
                                    }
                                break;
                            }
                        default:
                            result = varName + " = " + getInitialValueCode(v) + ";\r\n";
                            break;
                    }
                    break;
            }
            if (!string.IsNullOrEmpty(isFirstInitCode))
            {
                result = isFirstInitCode + "{\r\n"+resCode + result + "}\r\n" ;
            }
            else
            {
                result = resCode + result;
            }
            return result;
        }

        public string getNewFBInstanceName(string fbtypeName)
        {
            int instanceNo = 0;
            string strInstanceName = fbtypeName + instanceNo;
            while (FindVariable(strInstanceName) != null)
            {
                strInstanceName = fbtypeName + instanceNo;
                instanceNo++;
            }
            return strInstanceName;
        }

        public void RemoveVariable(string pVarName)
        {
            RemoveVariable(pVarName, false);
        }
        public void RemoveVariable(string pVarName, bool removeFromDal)
        {
            foreach (var vc in varCollections)
            {
                if (vc.FindVariable(pVarName) != null)
                {
                    vc.Delete(pVarName);
                    return;
                }
                if (removeFromDal)
                {
                    if (VariableManagerContainer is FBInstance)
                    {
                        FBInstance ownerInstance = VariableManagerContainer as FBInstance;

                    }
                    if (VariableManagerContainer is PouBase)
                    {
                        PouBase pou = VariableManagerContainer as PouBase;

                    }
                }
            }
        }

        public void RemoveTextualAddedVariables()
        {
            var vc = LinearVariables;
            foreach (VariableBase v in vc)
            {
                if (v.IsTextualAddedDateType)
                    RemoveVariable(v.Name);
            }
        }

        public List<VariableBase> GetVariablesList(VariableClass AVariableClassSet, string RequestedType)
        {
            var res = new List<VariableBase>();
            foreach (var vc in varCollections)
                if ((AVariableClassSet | vc.VarClass) == AVariableClassSet)
                    foreach (VariableBase v in vc)
                        res.Add(v);
            return res;
        }

        public List<string> GetVariables(VariableClass variableClass, string RequestedType)
        {
            var rstypes = new List<string> { RequestedType };
            return GetVariabless(variableClass, rstypes);
        }
        public List<string> GetVariabless(VariableClass variableClass, List<string> RequestedTypes)
        {
            return GetVariabless(variableClass, RequestedTypes, 0);
        }
        public List<string> GetVariabless(VariableClass variableClass, List<string> RequestedTypes, uint fbInstanceMaxDept)
        {
            var vc = VariableClass.Input | VariableClass.Output;
            return GetVariabless(variableClass, RequestedTypes, fbInstanceMaxDept, vc);
        }
        public List<string> GetVariabless(VariableClass variableClass, List<string> RequestedTypes, uint fbInstanceMaxDept, VariableClass fbInstanceInternalVariableClasses)
        {
            var res = new List<string>();

            foreach (var vc in varCollections)
            {
                res.AddRange(GetVariables(variableClass, vc, RequestedTypes, fbInstanceMaxDept, fbInstanceInternalVariableClasses));
            }
            return res;
        }

        protected static ICollection<string> GetVariables(VariableClass variableClass, VarCollection vc, string RequestedType)
        {
            var requestedTypes = new List<string>();
            return GetVariables(variableClass, vc, requestedTypes);
        }
        protected static ICollection<string> GetVariables(VariableClass variableClass, VarCollection vc, List<string> RequestedTypes)
        {
            var fbvc = VariableClass.Input | VariableClass.Output;
            return GetVariables(variableClass, vc, RequestedTypes, fbvc);
        }
        protected static ICollection<string> GetVariables(VariableClass variableClass, VarCollection vc, List<string> RequestedTypes, VariableClass fbInstanceInternalVarclass)
        {
            return GetVariables(variableClass, vc, RequestedTypes, 0, fbInstanceInternalVarclass);
        }
        protected static ICollection<string> GetVariables(VariableClass variableClass, VarCollection vc, List<string> RequestedTypes, uint maxFBInstanceDept, VariableClass fbInstanceInternalVarclass)
        {
            var res = new List<string>();
            if ((variableClass | vc.VarClass) == variableClass)
                foreach (VariableBase var in vc)
                {
                    if (var is FBInstance /*|| !var.Browsable*/)
                    {
                        var fbi = (FBInstance)var;
                        if (maxFBInstanceDept <= 0 || fbi.InstanceVariableManager == null)
                            continue;
                        var vc1 = variableClass;
                        vc1 &= fbInstanceInternalVarclass;// (VariableClass.Input | VariableClass.Output);
                        var r = fbi.InstanceVariableManager.GetVariabless(vc1, RequestedTypes, maxFBInstanceDept - 1);
                        foreach (var variableBase in r)
                        {
                            res.Add(fbi.Name + "." + variableBase);
                        }
                        continue;
                    }
                    if (!var.Browsable&& (!var.Name.StartsWith("__farineh")|| (variableClass | VariableClass.Function) != variableClass))
                        continue;
                    if (RequestedTypes.Count == 0 || (var.Type != null && var.Type.SourceDT != null))
                    {
                        if (var.Type != null && var.Type.SourceDT != null && var.Type.SourceDT.BaseType is Struct)
                        {
                            foreach (var RequestedType in RequestedTypes)

                                if (TypeManager.Instance.IsTypeCompatible(var.TypeName, RequestedType))
                                    res.Add(var.Name);
                            var strct = var.Type.SourceDT.BaseType as Struct;
                            if (strct != null)
                                foreach (VariableBase field in strct.Fields)
                                {
                                    if (TypeManager.Instance.IsTypeCompatible(field.TypeName, RequestedTypes))
                                    {
                                        res.Add(var.Name + "." + field.Name);
                                        continue;
                                    }
                                }
                        }
                        else if (var.Type != null &&
                                     var.Type.SourceDT != null &&
                                     var.Type.SourceDT.BaseType is Array)
                        {
                            //TODO:// Fill 860405
                            //     if (RequestedType == null || RequestedType ==""||TypeManager.Instance.IsTypeCompatible(RequestedType, field.TypeName)))
                            // res.Add(var); 
                        }
                        else
                        {
                            if (RequestedTypes.Count == 0)
                                res.Add(var.Name);
                            else
                                foreach (var RequestedType in RequestedTypes)
                                {
                                    if (TypeManager.Instance.IsTypeCompatible(var.TypeName, RequestedType))
                                    {
                                        res.Add(var.Name);
                                        break;
                                    }

                                }
                        }
                    }
                }
            return res;
        }

        public int IndexOf(string name)
        {
            return -1;
        }

        public List<VariableBase> GetAllVariables()
        {
            var res = new List<VariableBase>();
            foreach (VarCollection vc in varCollections)
                foreach (VariableBase v in vc)
                    res.Add(v);
            return res;
        }

        public List<VariableBase> GetInputOutputVars()
        {
            var vars = new List<VariableBase>();
            foreach (VariableBase v in inputVars)
                vars.Add(v);
            foreach (VariableBase v in outputVars)
                vars.Add(v);
            foreach (VariableBase v in inOutVars)
                vars.Add(v);
            return vars;
        }

        internal void AddManualParameters(PouBase relatePou)
        {
            AddManualParameters(true, relatePou);
        }

        //todo to be removed
        public bool AddVersionVariable(string variableName, FullVersion fullVersion)
        {
            if (Pou != null)
            {
                if (localVars.FindVariable(variableName) == null)
                {
                    var added = LocalVars.AddVariable(variableName, "string");
                    added.InitialValue = fullVersion.ToHexString();
                    added.RetentivityType = VariableRetentivityType.NonVolatile;
                    added.Modified = true;
                    BlockDepository.PropagateAddVariableToBlocks(Pou.Name, variableName, null);
                    return true;
                }
            }
            return false;
        }

        internal readonly static string ATTRIBUTES_VAR_NAME = "Attributes";
        internal readonly static string ST_REV_VAR_NAME = "ST_REV";
        internal readonly static string TAG_DESC_VAR_NAME = "TAG_DESC";
        internal readonly static string STRATEGY_VAR_NAME = "STRATEGY";
        internal readonly static string ALERT_KEY_VAR_NAME = "ALERT_KEY";
        internal readonly static string MODE_BLK_VAR_NAME = "MODE_BLK";
        internal readonly static string BLOCK_ERR_VAR_NAME = "BLOCK_ERR";
        //internal readonly static string VALUEVERSION_VAR_NAME = "VALUE_VERSION";
        internal readonly static string VERSION_VAR_NAME = "_Version";
        internal static string MANUAL_MODE_PARAM_NAME = "ManualMode";
        internal static string MANUAL_MODE_ACTIVE_PARAM_NAME = "ManualModeActive";
        //internal static bool ValueVersioningEnabled = false;

        internal readonly static int ATTRIBUTES_VAR_INDEX = 0;
        internal readonly static int ST_REV_VAR_INDEX = 1;
        internal readonly static int TAG_DESC_VAR_INDEX = 2;
        internal readonly static int STRATEGY_VAR_INDEX = 3;
        internal readonly static int ALERT_KEY_VAR_INDEX = 4;
        internal readonly static int MODE_BLK_VAR_INDEX = 5;
        internal readonly static int BLOCK_ERR_VAR_INDEX = 6;


        public void RemoveFixedVariables()
        {
#if !HISTT//2	
            RemoveVariable(ATTRIBUTES_VAR_NAME);
#endif
            RemoveVariable(ST_REV_VAR_NAME);
            RemoveVariable(TAG_DESC_VAR_NAME);
            RemoveVariable(STRATEGY_VAR_NAME);
            RemoveVariable(ALERT_KEY_VAR_NAME);
            RemoveVariable(MODE_BLK_VAR_NAME);
            RemoveVariable(BLOCK_ERR_VAR_NAME);
            //RemoveVariable(VALUEVERSION_VAR_NAME);
        }

        public void UpdateFixedVariables()
        {
            try
            {
                if (VariableManagerContainer == null)
                    return;
                if (VariableManagerType == VariableManagerType.Pou)
                {
                    if (Pou == null)
                        return;
                    if (Pou.BlockPouType == BlockPouTypeEnum.StandardFFPou ||
                        Pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock)
                        AddFixedVariables();
                    else
                        RemoveFixedVariables();
                }
                else if (ContainerFBInstance != null && ContainerFBInstance.RelatedBlock != null)
                //VariableManagerType == VariableManagerType.Instance
                {
                    if (ContainerFBInstance.RelatedBlock.DeployedOnDevice != null && ContainerFBInstance.RelatedBlock.ParentFbd != null && !(ContainerFBInstance.RelatedBlock.ParentFbd.BodyFBD is BodyFFD) /*&& ContainerFBInstance.RelatedBlock.Pou.UserDefined*/)
                        RemoveFixedVariables();
                    else AddFixedVariables();
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void SetModeBlockInitialValue(VariableBase modeBlockVar)
        {
            var pouType = Constants.DDItemId2FFBlockType(Pou.DDItemID);

            ModeBlockType permittedMode;
            var targedMode = ModeBlockType.Auto;
            switch (pouType)
            {
                case Constants.FFFunctionBlockType.PIDControl:
                case Constants.FFFunctionBlockType.PDControl:
                case Constants.FFFunctionBlockType.PIDAutoTune:
                    permittedMode = ModeBlockType.OS | ModeBlockType.IMan | ModeBlockType.LO | ModeBlockType.Man |
                                    ModeBlockType.Auto | ModeBlockType.Cas;
                    break;
                case Constants.FFFunctionBlockType.AnalogOutput:
                    permittedMode = ModeBlockType.OS | ModeBlockType.Man |
                                    ModeBlockType.Auto | ModeBlockType.Cas;
                    targedMode = ModeBlockType.Cas;
                    break;
                default:
                    permittedMode = ModeBlockType.OS | ModeBlockType.Man |
                                    ModeBlockType.Auto;
                    break;
            }
#if HISTT//2
            modeBlockVar.GetElement("Permitted").InitialValue = ((int)permittedMode).ToString();
            modeBlockVar.GetElement("Target").InitialValue = ((int)targedMode).ToString();
#else
            var sv = modeBlockVar.InitialValueObj as StructValue ?? (StructValue)modeBlockVar.Type.InitialValue;
	        sv.StructValues["Permitted"].Value = new LiteralValue((int)permittedMode);
            var targetMode = sv.StructValues["Target"];
            if (targetMode!=null)
                targetMode.Value = new LiteralValue((int)targedMode);
#endif
        }
        private void AddFixedVariables()
        {
            //            const string RST_VARIABLE_NAME = "RST_SEQ";
            //           AddFixedVariable(RST_VARIABLE_NAME, ElementaryTypesEnum.BOOL.ToString());
            try
            {

                if (ContainerFBInstance != null && ContainerFBInstance.RelatedBlock != null && !ContainerFBInstance.RelatedBlock.IsFlexibleFunctionBlock())
                    return;
                Variable v = null;
                try
                {
                    v = FindVariable(ATTRIBUTES_VAR_NAME) as Variable;
                    if (v == null)
                    {
                        v = AddFixedVariable(VariableClass.Local, ATTRIBUTES_VAR_NAME, "DS166", true, false, true);
                        v.Views = 1;

                    }
                    
                    v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                if (Pou != null && Pou.DDItemID < 0xFA000001)
                {
                    try
                    {
                        v = FindVariable(ST_REV_VAR_NAME) as Variable;
                        if (v == null)
                        {
                            v = AddFixedVariable(VariableClass.Local, ST_REV_VAR_NAME, ElementaryTypesEnum.INT.ToString(), true, false, true);
                        }
                        
                        v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    try
                    {
                        v = FindVariable(TAG_DESC_VAR_NAME) as Variable;
                        if (v == null)
                        {
                            v = AddFixedVariable(VariableClass.Local, TAG_DESC_VAR_NAME, ElementaryTypesEnum.STRING.ToString(), true,
                                        false, true);
                        }
                       
                        v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                    try
                    {
                        v = FindVariable(STRATEGY_VAR_NAME) as Variable;
                        if (v == null)
                        {
                            v = AddFixedVariable(VariableClass.Local, STRATEGY_VAR_NAME, ElementaryTypesEnum.INT.ToString(), true, false, true);
                        }
                       
                        v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                    try
                    {
                        v = FindVariable(ALERT_KEY_VAR_NAME) as Variable;
                        if (v == null)
                        {
                            v = AddFixedVariable(VariableClass.Local, ALERT_KEY_VAR_NAME, ElementaryTypesEnum.SINT.ToString(), true,
                                             false, false);
                        }
                        v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                    try
                    {
                        v = FindVariable(MODE_BLK_VAR_NAME) as Variable;
                        if (v == null)
                        {
                            v = AddFixedVariable(VariableClass.Local, MODE_BLK_VAR_NAME, "DS69", true, false, false);
                        }
                        SetModeBlockInitialValue(v);
                        v.RelativeIndex = (uint)v.FFBBaseRelativeIndex;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }

                    try
                    {
                        var blockErr = FindVariable(BLOCK_ERR_VAR_NAME) as Variable;
                        if (blockErr == null)
                        {
                            blockErr = AddFixedVariable(VariableClass.Local, BLOCK_ERR_VAR_NAME, "Block_Error", true,
                                                            false, true);
                        }
                        blockErr.RelativeIndex = (uint)v.FFBBaseRelativeIndex;
                        blockErr.ReadOnly = true;
                        blockErr.RelativeIndex = (uint)v.FFBBaseRelativeIndex;

                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    //try
                    //{
                    //    if (VariableManager.ValueVersioningEnabled&& FindVariable(VALUEVERSION_VAR_NAME) == null)
                    //    {
                    //        var valueVersion = AddFixedVariable(VariableClass.Local, VALUEVERSION_VAR_NAME, "ULINT", true,
                    //                                            false, false);
                    //        valueVersion.FFBBaseRelativeIndex = 10000;
                    //        valueVersion.RelativeIndex = (uint)valueVersion.FFBBaseRelativeIndex;
                    //        valueVersion.RetentivityType = VariableRetentivityType.NonVolatile;
                    //        // valueVersion.ReadOnly = true;
                    //        valueVersion.FfbbaseDeclarationIgnore = false;
                    //        valueVersion.IsBuiltIn = false;
                    //    }
                    //}
                    //catch (Exception e)
                    //{
                    //    MainManager.WriteError(e);
                    //}
                }
                try
                {
                    if (Pou != null && Pou.Body is BodySFC)
                    {
                        AddSFCFixedVariables();
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
        public static readonly string RST_VARIABLE_NAME = "RST_SEQ";
        public static readonly string STEP_RUN_VARIABLE_NAME = "STP_OVR_RUN";
        public static readonly string STEP_LOCAL_VARIABLE_NAME = "STEP_RUN_SWITCH";
        private void AddSFCFixedVariables()
        {
            var v = AddFixedVariable(VariableClass.Input, RST_VARIABLE_NAME, ElementaryTypesEnum.BOOL.ToString(), false, true, true);
            v.Browsable = true;

            v = AddFixedVariable(VariableClass.Input, STEP_RUN_VARIABLE_NAME, ElementaryTypesEnum.BOOL.ToString(), false, true, true);
            v.Browsable = true;

            //fixed local variable using for control of step over run
            v = AddFixedVariable(VariableClass.Input, STEP_LOCAL_VARIABLE_NAME, ElementaryTypesEnum.BOOL.ToString(), false, true, true);
            v.Browsable = true;
        }

        private void AddENI_ENO()
        {
            if ( /*pouType == PouType.FunctionBlock && */Pou != null &&
                                                         (Pou.BlockPouType == BlockPouTypeEnum.Standard1131Pou ||
                                                          Pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock))
            {
                if (InputVars["ENI"] == null) //ke860925
                {
                    var eniVar = FindVariable("ENI") ??
                                          InputVars.AddVariable("ENI", "BOOL", 0);
                    eniVar.IsBuiltIn = true;
                    eniVar.Browsable = true;
                }
                if (OutputVars["ENO"] == null) //ke860925
                {
                    var enoVar = FindVariable("ENO") ??
                                OutputVars.AddVariable("ENO", "BOOL", 0);
                    enoVar.IsBuiltIn = true;
                    enoVar.Browsable = true;
                }
            }
        }

        internal void RemoveManualParameters()
        {
            RemoveVariable(MANUAL_MODE_PARAM_NAME);
            RemoveVariable(MANUAL_MODE_ACTIVE_PARAM_NAME);
        }

        internal void AddManualParameters(bool applyToBlockDepository, PouBase relatePou)
        {
            try
            {
                if (relatePou == null)
                    return;

                if (!Pou.UserDefined) 
                    return;
                RemoveManualParameters();
                //const string MANUAL_MODE_PARAM_NAME = "ManualMode";
                //AddFixedVariable(VariableClass.Local, MANUAL_MODE_PARAM_NAME, "BOOL", false, true);

                //const string MANUAL_MODE_ACTIVE_PARAM_NAME = "ManualModeActive";
                //AddFixedVariable(VariableClass.Local, MANUAL_MODE_ACTIVE_PARAM_NAME, "BOOL", false, true);

                //for removing previously added version variables with int type 
                VariableBase versionVar;
                var stringType = new Derived("string");
                if ((versionVar = staticLocalVars.FindVariable(VERSION_VAR_NAME)) != null &&
                    !versionVar.Type.Equals(stringType))
                {
                    staticLocalVars.Remove(versionVar);
                    //BlockDepository.PropagateRemoveVariableToBlocks(relatePou.Name, versionVarName, null);
                }

                try
                {
                    if (staticLocalVars.FindVariable(VERSION_VAR_NAME) == null)
                    {
                        var v = staticLocalVars.AddVariable(VERSION_VAR_NAME, "string");
                        v.RetentivityType = VariableRetentivityType.NonVolatile;
                        if (v != null && relatePou.Body != null)
                        {
                            v.InitialValue = relatePou.Body.FullVersion.ToHexString();
                            v.Modified = true;
                        }
                        // if (applyToBlockDepository)
                        //  BlockDepository.PropagateAddVariableToBlocks(relatePou.Name, versionVarName, null);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected void RefreshVersionVar(string varName, Body body)
        {
            try
            {
                if (body == null)
                    return;
                var variable = staticLocalVars.FindVariable(varName);
                if (variable != null)
                {
                    variable.InitialValue = body.FullVersion.ToHexString();
                    variable.Modified = true;
                    // BlockDepository.PropagateUpdateVariableValueToBlocks(Pou.Name, varName, null, ParentBody.FullVersion.ToString());                   
                }
                else
                {
                    var v = staticLocalVars.AddVariable(varName, "string");
                    v.InitialValue = body.FullVersion.ToHexString();
                    v.Modified = true;
                    //                BlockDepository.PropagateUpdateVariableValueToBlocks(Pou.Name, varName, null, ParentBody.FullVersion.ToString());
                    //                BlockDepository.PropagateAddVariableToBlocks(pou.Name,varName,null);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RefreshVersionVariables()
        {
            if (Pou == null)
                return;

            try
            {
                RefreshVersionVar(VERSION_VAR_NAME, Pou.Body);
                if (Pou.Body != null && Pou.Body is BodySFC)
                {
                    foreach (SFCAction action in Pou.Actions)
                        RefreshVersionVar(action.VersionVarName, action.Body);

                    foreach (Transition transition in Pou.Transitions)
                        RefreshVersionVar(transition.VersionVarName, transition.Body);
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void AssignRelativeIndex()
        {
            uint relativeIndex = 1;
            //            VarCollection varCollection = getVariableByRelativeIndex()
            foreach (VariableBase variableBase in LinearVariables)
            {
                var OrigVar = variableBase;// FindVariable(variableBase.Name);
                OrigVar.RelativeIndex = relativeIndex;
                relativeIndex++;
            }
        }

        public void AssignRelativeIndex2()
        {
            uint relativeIndex = 1;
            //            VarCollection varCollection = getVariableByRelativeIndex()
            foreach (VariableBase variableBase in LinearVariables)
            {
                var OrigVar = FindVariable(variableBase.Name);
                OrigVar.RelativeIndex = relativeIndex;
                relativeIndex++;
            }
        }

        internal void RemoveManualParameters(PouBase relatePou)
        {
            RemoveManualParameters(true, relatePou);
        }

        internal void RemoveManualParameters(bool applyToBlockDepository, PouBase relatePou)
        {
            if (relatePou != null && !relatePou.UserDefined)
            {
                if (localVars.FindVariable(MANUAL_MODE_PARAM_NAME) != null)
                {
                    LocalVars.Remove(MANUAL_MODE_PARAM_NAME);
                    if (applyToBlockDepository)
                        //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                        BlockDepository.PropagateRemoveVariableToBlocks(relatePou.Name, MANUAL_MODE_PARAM_NAME, null);
                }
                if (localVars.FindVariable(MANUAL_MODE_ACTIVE_PARAM_NAME) != null)
                {
                    LocalVars.Remove(MANUAL_MODE_ACTIVE_PARAM_NAME);
                    if (applyToBlockDepository)
                        //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-ACTION PARAMETER
                        BlockDepository.PropagateRemoveVariableToBlocks(relatePou.Name, MANUAL_MODE_ACTIVE_PARAM_NAME, null);
                }
            }
        }

        public override bool SimilarTo(VariableManagerBase vm)
        {
            try {
                if (vm == null)
                    return false;
                foreach (VarCollection vc in varCollections)
                {
                    //if (Pou != null && Pou.UserDefined && vc.VarClass == VariableClass.Local &&
                    //    vc.FindVariable("ManualMode") == null)
                    //    vc.AddVariable("ManualMode", "BOOL");
                    //if (Pou != null && Pou.UserDefined && vc.VarClass == VariableClass.Local &&
                    //    vc.FindVariable("ManualModeActive") == null)
                    //    vc.AddVariable("ManualModeActive", "BOOL");
                    if ((vc.VarClass != VariableClass.ImplicitLocal && vc.VarClass != VariableClass.Function &&
                         vc.VarClass != VariableClass.FunctionBock) && vc.VarClass != VariableClass.Global &&
                        !vc.SimilarTo(vm.GetVarCollection(vc.VarClass)))
                        return false;
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        internal void ImportValues(VariableManager vm, bool importMultiplicity = true)
        {
            var oldCacheEnable = CacheEnabled;
            //    CacheEnabled = true;
            try
            {
                int w = 0;
                foreach (var collection in varCollections)
                {
                    try
                    {
                        var srcVC = vm.getVarCollection(collection.VarClass);

                        if (importMultiplicity && srcVC != null && srcVC.MultiVar != null && collection.MultiVar != null)
                        {
                            collection.Collapse();
                            collection.MultiVar.Multiplicity = srcVC.MultiVar.Multiplicity;
                            collection.Expand();
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                foreach (VariableBase v in LinearVariables)
                {
                    var sourceVar = vm.FindVariable(v.Name);
                    try
                    {
                        if (sourceVar != null)
                        {
                            v.ImportValue(sourceVar);
                            v.Modified = sourceVar.Modified;
                            v.ExportData = sourceVar.ExportData;
                            v.ExportEvent = sourceVar.ExportEvent;
                            if (v is Variable)
                            {
                                var vv = v as Variable;
                                vv.FFBBaseRelativeIndex = ((Variable)sourceVar).FFBBaseRelativeIndex;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    w++;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            finally
            {
                //         CacheEnabled = oldCacheEnable;
            }
        }

        protected override bool NeedsNewVersion()
        {
            if (Pou != null && Pou.Body != null && UndoRedoCommandManager.Instance.GetList(Pou.Body) != null)
                return
                    Pou.Body.UndoManager.ContainsActionOfType(ActionType.variableAction) ||
                    !UndoRedoCommandManager.Instance.GetList(Pou.Body).CheckIsSaved();
            return false;
        }

        #endregion

        public VarCollection LinearVariablesByRelativeIndex
        {
            get
            {
                var vc = new VarCollection(null);
                //foreach (var collection in varCollections)
                //{
                //    vc.Add(collection);
                //    //foreach (VariableBase variableBase in collection)
                //    //if (variableBase is Variable)
                //    //{
                //    //    vc.Add(variableBase);
                //    //}
                //}
                return LinearVariables.SortByRelativeIndex;
            }
        }

        public List<Variable> PublicVariables
        {
            get
            {
                var res = new List<Variable>();
                foreach (var inputVar in InputVars)
                {
                    res.Add(inputVar as Variable);
                }
                foreach (var outVar in OutputVars)
                {
                    res.Add(outVar as Variable);
                }
                foreach (var localVar in LocalVars)
                {
                    res.Add(localVar as Variable);
                }
                return res;
            }
        }



        public bool RemoveVersionVariable(string variableName)
        {
            string varName = "_" + variableName;
            if (Pou != null && Pou.UserDefined)
            {
                if (localVars.FindVariable(varName) != null)
                {
                    LocalVars.Remove(varName);
                    BlockDepository.PropagateRemoveVariableToBlocks(Pou.Name, varName, null);
                    return true;
                }
                throw new Exception("Variable must be added before delete");
            }
            return false;
        }

        public void RenameActionVersionVariable(string previousName, string newName)
        {
            previousName = "_Action_" + previousName + VERSION_VAR_NAME;
            newName = "_Action_" + newName + VERSION_VAR_NAME;
            RenameVariable(previousName, newName);
        }

        public void RenameTransitionVersionVariable(string previousName, string newName)
        {
            previousName = "_Transition_" + previousName + VERSION_VAR_NAME;
            newName = "_Transition_" + newName + VERSION_VAR_NAME;
            RenameVariable(previousName, newName);
        }

        public void RenameVariable(string previousName, string newName)
        {
            try
            {
                VariableBase foundVar;
                foundVar = localVars.FindVariable(previousName);
                if (foundVar == null)
                    foundVar = FindVariable(previousName);
                if (foundVar != null && FindVariable(newName) == null)
                {
                    foundVar.Name = newName;

                    //string initValue = foundVar.InitialValue;
                    //RemoveVariable(foundVar);
                    //                    BlockDepository.PropagateRemoveVariableToBlocks(Pou.Name, previousName, null);

                    //VariableBase v = LocalVars.AddVariable(newName, "string");
                    // v.InitialValue = initValue;
                    //                  BlockDepository.PropagateAddVariableToBlocks(Pou.Name, previousName, null);
                    if (VariableManagerContainer is FBInstance)
                    {
                        FBInstance ownerInstance = VariableManagerContainer as FBInstance;

                       
                    }
                    if (VariableManagerContainer is PouBase)
                    {
                        PouBase pou = VariableManagerContainer as PouBase;

                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateAddParameter(string pouName, string varName, CompositeUndoRedoAction compAction)
        {
            try
            {
                if (POUName == pouName)
                {
                    var p = BlockDepository.Instance.FunctionBlockDepository[pouName];
                    //if ((ContainerFBInstance !=null && ContainerFBInstance.TypeName == pouName) &&
                    //    (FindVariable(varName) == null) && ContainerFBInstance.POU!=null)
                    if (p != null)
                    {
                        var origVar = p.VariableManager.FindVariable(varName);
                        //VariableBase v = ContainerFBInstance.POU.VariableManager.FindVariable(varName);
                        if (origVar == null)
                            return;
                        var existingVar = FindVariable(varName);
                        if (existingVar == null)
                        {
                            var vc = getVarCollection(origVar.VarClass);
                            var propagatedVar = origVar.Clone(vc);
                            vc.Add(propagatedVar);
                        }
                    }
                }
                foreach (VariableBase variableBase in FBInstances)
                    if (variableBase is FBInstance)
                    {
                        FBInstance fb = variableBase as FBInstance;
                        try
                        {
                            if (fb.PouBase != null && fb.PouBase.UserDefined && fb.InstanceVariableManager != null)
                                fb.InstanceVariableManager.PropagateAddParameter(pouName, varName, compAction);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError("PropagateAddParameter:" + pouName + "." + varName + " in " + fb.Name, e);
                        }
                    }
                //foreach (FBInstance fb in functionInstances)
                //{
                //    try
                //    {
                //        if (fb.PouBase != null && fb.PouBase.UserDefined)
                //            fb.InstanceVariableManager.PropagateAddParameter(pouName, varName, compAction);
                //    }
                //    catch (Exception e)
                //    {
                //        MainManager.WriteError("PropagateAddParameter:" + pouName + "." + varName + " in " + fb.Name,e);
                //    }
                //}
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void PropagateRenameParameter(string pouName, string oldVarName, string NewVarName,
                                            CompositeUndoRedoAction compAction)
        {
            try
            {
                if (this.POUName == pouName ||
                    (ContainerFBInstance != null && (ContainerFBInstance.TypeName == pouName) &&
                    (FindVariable(oldVarName)) != null))
                {
                    RenameVariable(oldVarName, NewVarName);
                }
                foreach (VariableBase variableBase in FBInstances)
                    if (variableBase is FBInstance)
                    {
                        FBInstance fb = variableBase as FBInstance;
                        try
                        {
                            if (fb.PouBase != null && fb.PouBase.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock && fb.ExistingInstanceVariableManager != null)
                                fb.InstanceVariableManager.PropagateRenameParameter(pouName, oldVarName, NewVarName, compAction);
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

        public void PropagateRemoveParameter(string pouName, string varName, CompositeUndoRedoAction compAction)
        {
            if (POUName == pouName || (ContainerFBInstance != null && (ContainerFBInstance.TypeName == pouName) &&
                (FindVariable(varName) != null)))
            {
                RemoveVariable(varName);
            }
            foreach (VariableBase variableBase in FBInstances)
                if (variableBase is FBInstance)
                {
                    FBInstance fb = variableBase as FBInstance;
                    if (fb.PouBase != null && fb.PouBase.UserDefined)
                        fb.InstanceVariableManager.PropagateRemoveParameter(pouName, varName, compAction);
                }
        }

        public void PropagateRetypeParameter(string pouName, string varName, string varType)
        {
            try
            {
                if (POUName == pouName || (ContainerFBInstance != null && ((ContainerFBInstance.TypeName == pouName) &&
                                                                        (FindVariable(varName) != null))))
                {
                    var v = FindVariable(varName);
                    if (v != null)
                        v.TypeName = varType;
                }
                foreach (VariableBase variableBase in FBInstances)
                    if (variableBase is FBInstance)
                    {
                        FBInstance fb = variableBase as FBInstance;
                        if (fb.PouBase != null && fb.PouBase.UserDefined)
                            fb.InstanceVariableManager.PropagateRetypeParameter(pouName, varName, varType);
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected Variable AddFixedVariable(VariableClass vc, string varName, string TypeName, bool FFbbaseDeclIgnore, bool doPropagate, bool isBrowsable = false)
        {
            return AddFixedVariable(vc, varName, TypeName, FFbbaseDeclIgnore, doPropagate, false, isBrowsable);
        }
        internal Variable AddFixedVariable(VariableClass vc, string varName, string TypeName, bool FFbbaseDeclIgnore, bool doPropagate, bool ReadOnly, bool isBrowsable = false)
        {
            Variable fixedVar = null;
            try
            {
                fixedVar = (Variable)FindVariable(varName);
                if (fixedVar == null)
                {
                    var varCollection = GetVarCollection(vc);
                    fixedVar = (Variable)CreateVariable(varCollection, varName,
                                                                          TypeName);
                    varCollection.Add(fixedVar);
                    fixedVar.IsBuiltIn = true;
                    fixedVar.Browsable = isBrowsable;//false
                    fixedVar.ReadOnly = ReadOnly;
                    fixedVar.FfbbaseDeclarationIgnore = FFbbaseDeclIgnore;
                    try
                    {
                        //TODO:GIVING AN APPROPRIATE VALUE TO COMPOSITE UNDO-REDO ACTION PARAMETER
                        if (doPropagate && Pou != null && Pou.Body != null)
                            BlockDepository.PropagateAddVariableToBlocks(Pou.Name, varName, null);
                    }
                    catch (Exception ex)
                    {
                        MainManager.WriteError(ex);
                    }
                    if (fixedVar.Name == VariableManager.ATTRIBUTES_VAR_NAME)
                    {
                        fixedVar.Views = 1;
                    }
                }
                else
                {
                    fixedVar.IsBuiltIn = true;
                    fixedVar.Browsable = isBrowsable;// false;
                    fixedVar.FfbbaseDeclarationIgnore = FFbbaseDeclIgnore;
                    fixedVar.ReadOnly = ReadOnly;
                    if (fixedVar.Name == VariableManager.ATTRIBUTES_VAR_NAME)
                    {
                        fixedVar.Views = 1;
                    }
                    if (fixedVar.TypeName != TypeName)
                    {
                        fixedVar.TypeName = TypeName;
                        if (Pou != null && Pou.Body != null && doPropagate)
                            BlockDepository.PropagateRetypeVariableToBlockInstance(Pou.Body.BodyName, fixedVar, TypeName);
                    }
                    else
                    {
                        return fixedVar;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return fixedVar;
        }

        public void UpdateFunctionSpecificPins()
        {
            if (Pou == null)
                return;
            if (Pou.PouType == PouType.Function)
            {
                if (OutputVars[Pou.DisplayName] == null)
                {
                    AddFixedVariable(VariableClass.Output, Pou.DisplayName, "BOOL", false, false);
                    //OutputCount += 1;
                    //OutputPins[OutputCount - 1].Name = DisplayName;
                    //OutputPin.TypeName = "bool";
                }
            }
            else
            {
                if (OutputVars[Pou.DisplayName] != null)
                    OutputVars.Delete(Pou.DisplayName);

                //if (InputPins["ENI"] != null)//ke860925
                //    InputPins.Delete("ENI");

                //if (OutputPins["ENO"] != null)//ke860925
                //    OutputPins.Delete("ENO");
            }
            if (Pou != null && (Pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock ||
                                Pou.BlockPouType == BlockPouTypeEnum.Standard1131Pou))
                AddENI_ENO();
            else
            {
                RemoveVariable("ENI");
                RemoveVariable("ENO");
            }
        }

        public List<FBInstance> getPouFBInstancesRecursive(string pouName)
        {
            var res = new List<FBInstance>();
            foreach (FBInstance fbInstance in fbInstances)
            {
                res.AddRange(fbInstance.getPouFBInstancesRecursive(pouName));
            }
            return res;
        }

        public bool CheckVariableManager(out ErrorElementCollection errorList,PouBase Pou)
        {
            bool result = true;

            errorList = new ErrorElementCollection();
            
                foreach (ExternalVariable externalVariable in this.ExternalVars)
                {
                    var err = "";
                    externalVariable.Errors.Clear();
                    var checkOk = externalVariable.CheckExpression(out err);
                    if (!checkOk)
                    {
                        var varErr = new VariableErrorElement(externalVariable.Name + ": " + err, externalVariable, Pou);
                        externalVariable.Errors.Add(varErr);
                        errorList.Add(varErr);
                    }
                    result &= checkOk;
                }
                foreach (DataVariable dataVarialbe in this.DataVars)
                {
                    if (dataVarialbe.DataAddress < 0 && dataVarialbe.DataRelativeAddress < 0)
                    {
                        var varErr = new VariableErrorElement("Invalid \"Data Address\" for variable \"" + dataVarialbe.Name + "\" ", dataVarialbe, Pou);
                        dataVarialbe.Errors.Add(varErr);
                        errorList.Add(varErr);
                        result = false;
                    }
                    if (dataVarialbe.DataAddress >= 0 && dataVarialbe.DataRelativeAddress >= 0)
                    {
                        var varErr = new VariableErrorElement("\"Data Variable\" " + dataVarialbe.Name + "\" can not have both \"Absolute\" and \"Relative\" Address", dataVarialbe, Pou);
                        dataVarialbe.Errors.Add(varErr);
                        errorList.Add(varErr);
                        result = false;
                    }
                    if (dataVarialbe.RelatedVariable != null && dataVarialbe.RelatedVariable.ActualType.GetLeafType().Name != dataVarialbe.Type.SourceDT.GetLeafType().Name)
                    {
                        var varErr = new VariableErrorElement("\"Data Variable\" " + dataVarialbe.Name + "\" Type (" + dataVarialbe.TypeName + ") should be identical to its Related Variable Type (" + dataVarialbe.RelatedVariable.TypeName + ") ", dataVarialbe, Pou);
                        dataVarialbe.Errors.Add(varErr);
                        errorList.Add(varErr);
                        result = false;
                    }
                    ParamReadWriteType unExpectedReadWriteType = dataVarialbe.UnexpectedReadWriteType;
                    if (dataVarialbe.RelatedVariable != null && dataVarialbe.RelatedVariable.VarClass == VariableClass.Input)
                    {

                        if ((dataVarialbe.ReadWriteType & unExpectedReadWriteType) == dataVarialbe.ReadWriteType)
                         {
                             var varErr = new VariableErrorElement("\"Data Variable\" " + dataVarialbe.Name + "\" ReadWriteType (" + dataVarialbe.ReadWriteType + ") should be identical to its Related Variable Type: " + dataVarialbe.RelatedVariable.Name + " (" + dataVarialbe.RelatedVariable.VarClass + ") ", dataVarialbe, Pou);
                             dataVarialbe.Errors.Add(varErr);
                             errorList.Add(varErr);
                             result = false;
                         }
                    }
                    if (dataVarialbe.RelatedVariable != null && dataVarialbe.RelatedVariable.VarClass == VariableClass.Output )
                    {
                        if ((dataVarialbe.ReadWriteType & unExpectedReadWriteType) == dataVarialbe.ReadWriteType)
                         {
                             var varErr = new VariableErrorElement("\"Data Variable\" " + dataVarialbe.Name + "\" ReadWriteType (" + dataVarialbe.ReadWriteType + ") should be identical to its Related Variable Type: " + dataVarialbe.RelatedVariable.Name + " (" + dataVarialbe.RelatedVariable.VarClass + ") ", dataVarialbe, Pou);
                             dataVarialbe.Errors.Add(varErr);
                             errorList.Add(varErr);
                             result = false;
                         }
                    }
                    if (!string.IsNullOrEmpty(dataVarialbe.RelatedVariableName)&&
                        dataVarialbe.RelatedVariable == null && dataVarialbe.RelatedVariable==null)
                    {
                        var varErr = new VariableErrorElement("\"Data Variable\" " + dataVarialbe.Name + ":\" Invalid \"Related Variable Name\" (" + dataVarialbe.RelatedVariableName + ")", dataVarialbe, Pou);
                        dataVarialbe.Errors.Add(varErr);
                        errorList.Add(varErr);
                        result = false;
                    }
                }

                string additionalInfo; 
                foreach (Variable variable in this.PublicVariables)
                {
                    var err = "";
                    var checkOk = true;
                    if (!NameValidityChecker.IsValidVariableName(variable.Name, Pou, out additionalInfo))
                    {
                        var varErr = new VariableErrorElement(variable + ": Invalid \"VariableName\" " + variable.Name + "(" + variable.VarClass + ") " + additionalInfo, variable, Pou);
                        errorList.Add(varErr);
                    }
                    result &= checkOk;
                }
                return result;
        }
        
        
        public List<string> BlockGeneralParametersNames
        {
            get
            {
                var BlockGeneralVarNames = new List<string>();
                BlockGeneralVarNames.Add(ATTRIBUTES_VAR_NAME);
                BlockGeneralVarNames.Add(ST_REV_VAR_NAME);
                BlockGeneralVarNames.Add(TAG_DESC_VAR_NAME);
                BlockGeneralVarNames.Add(STRATEGY_VAR_NAME);
                BlockGeneralVarNames.Add(ALERT_KEY_VAR_NAME);
                BlockGeneralVarNames.Add(MODE_BLK_VAR_NAME);
                BlockGeneralVarNames.Add(BLOCK_ERR_VAR_NAME);
                //internal readonly static string VALUEVERSION_VAR_NAME = "VALUE_VERSION";
                return BlockGeneralVarNames;
            }
        }
        public List<Variable> BlockGeneralParameters
        {
            get
            {
                var BlockGeneralVars = new List<Variable>();
                foreach (Variable @var in LocalVars)
                {
                    if (BlockGeneralParametersNames.Contains(@var.Name))
                        BlockGeneralVars.Add(@var);
                }
                return BlockGeneralVars;
            }
        }
        public static string MODBUS_FUNCTION_CODE_VAR_NAME = "FUNCTION_CODE";
        public static string MODBUS_ITEM_COUNT_VAR_NAME = "ITEM_COUNT";

    }
}
