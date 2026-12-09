 using System;
using System.Collections;
using System.Collections.Generic;
 using System.ComponentModel;
 using System.Xml;
using DXS.PCE.DataTypes;
 using DXS.PCE.DataTypes.ParamDisplayTypes;
 using DXS.PCE.Main.Migrate;
using DXS.PCE.Versioning;

namespace DXS.PCE.VariableManagement
{

    public class VariableAddress
    {
        public string RootPouName
        { get; set; }

        private List<int> localIDs = new List<int>();
        public List<int> LocalIDs
        {
            get
            {
                return localIDs;
            }
        }

    }
    /// <summary>
    /// Summary description for VariableManagerBase.
    /// </summary>
    [Serializable]
    public abstract class VariableManagerBase
    {
        #region Constructors

        protected VariableManagerBase(IVariableManagerContainer pContainer)
        {
            CreateVariableLists();
            variableManagerContainer = pContainer;
            version = new PartialVersion();
            OnVariableChange += DoVariableChangeEventHandler;
        }
        #endregion

        #region Fields

        private VarCollection accessVars;
        [NonSerialized]
        private BaseTypes.TIECLanguage FLanguage;

        private bool modified;
        [NonSerialized]
        protected TNotifyEvent FOnChange;
        [NonSerialized]
        private OnVariableChangeEventHandler FOnVariableChange;
        [NonSerialized]
        private Derived returnType;

        protected List<VarCollection> varCollections = new List<VarCollection>();
        [NonSerialized]
        private IVariableManagerContainer variableManagerContainer;
        private VariableManagerType variableManagerType = VariableManagerType.Pou;
        protected PartialVersion version;

        #endregion

        #region Delegates

        public delegate void ChangeHandler(VariableManagerBase variableManager);

        public delegate void OnVariableChangeEventHandler(object sender, VariableChangeEventArgs e);

        #endregion

        #region InsertElementSource enum

        public enum InsertElementSource
        {
            TreeView,
            Toolbox
        }

        #endregion

        #region Properties

        public PartialVersion Version
        {
            get { return version; }
            set { version = value; }
        }

        public Derived ReturnType
        {
            get { return returnType; }
            set { returnType = value; }
        }

        public Documentation Documentation { get; set; }

        public VarCollection AccessVars
        {
            get { return accessVars; }
            set { accessVars = value; }
        }

        public bool Modified
        {
            get { return modified; }
            set { modified = value; }
        }

        public BaseTypes.TIECLanguage Language
        {
            get { return FLanguage; }
            set { FLanguage = value; }
        }

        public abstract int Count { get; }

        public VariableBase this[int index]
        {
            get { return GetVariable(index); }
        }

        public event TNotifyEvent OnChange
        {
            add { FOnChange += value; }
            remove { FOnChange -= value; }
        }

        public OnVariableChangeEventHandler OnVariableChange
        {
            get { return FOnVariableChange; }
            set { FOnVariableChange = value; }
        }


        public VarCollection LinearVariableList
        {
            get
            {
                var vc = new VarCollection(null);
                for (int i = 0; i <= Count - 1; i++)
                    try
                    {
                        VariableBase v = GetVariable(i);
                        vc.Add(v);
                    }
                    catch (Exception ex)
                    {
                        MainManager.WriteError(ex);
                    }
                return vc;
            }
        }


        public VarCollection getLinearVariablesOfModel(ParameterModel parameterModel)
        {
            var vc = new VarCollection(null);
            foreach (VarCollection varCollection in varCollections)
            {
                foreach (VariableBase variableBase in varCollection)
                if (variableBase is VariableFF)
                {
                    var variableFF = (VariableFF) variableBase;
                    if (variableFF.Model == parameterModel)
                        vc.Add(variableFF);
                }
            }
            return vc;
        }

        public VarCollection linearVariablesCache;

        public VarCollection LinearVariables
        {
            get {
                if (linearVariablesCache==null ||!CacheEnabled)
                    UpdateLinearVariablesCache();
                return linearVariablesCache;
            }
        }
        public List<ParameterModel> ExistingParamModels
        {
            get {
                var res = new List<ParameterModel>();
                foreach (VarCollection varCollection in varCollections)
                {
                    foreach (Variable variable in varCollection)
                    {
                        if(res.IndexOf(variable.Model)<0)
                        {
                            res.Add(variable.Model);
                        }
                    }
                }
                return res;
            }
        }

        public static bool CacheEnabled;

        public static Object UpdateLinearVariablesCacheLock = new  Object();
        internal void UpdateLinearVariablesCache()
        {
            lock (UpdateLinearVariablesCacheLock)
            {
                linearVariablesCache = new VarCollection(null);
                foreach (VarCollection varCollection in varCollections)
                    try
                    {
                        if (linearVariablesCache.VarClass != VariableClass.StaticLocal)
                            linearVariablesCache.Add(varCollection);
                        else
                            foreach (VariableBase variableBase in varCollection)
                            {
                                if (!linearVariablesCache.FindVariable(variableBase))
                                    linearVariablesCache.Add(variableBase);
                            }
                    }
                    catch (Exception ex)
                {
                    MainManager.WriteError(ex);
                }
            }
        }


        public IVariableManagerContainer VariableManagerContainer
        {
            get { return variableManagerContainer; }
            set { variableManagerContainer = value; }
        }

        public FBInstance ContainerFBInstance
        {
            get { return variableManagerContainer as FBInstance; }
        }

        public VariableManagerType VariableManagerType
        {
            get { return variableManagerType; }
            set { variableManagerType = value; }
        }

        public List<VariableBase> PendingChangesVars
        {
            get
            {
                var res = new List<VariableBase>();
                foreach(VariableBase variableBase in LinearVariables)
                    if (variableBase.HasPendingOffLineChanges && !(variableBase is FBInstance))
                        res.Add(variableBase);
                return res;
            }
        }
        public List<string> PendingChangesVarNames
        {
            get
            {
                var res = new List<string>();
                foreach (VariableBase changesVar in PendingChangesVars)
                {
                    res.Add(changesVar.Name);
                }
                return res;
            }
        }

        public List<VariableBase> ModifiedVariables
        {
            get
            {
                var res = new List<VariableBase>();
                foreach(VariableBase variableBase in LinearVariables)
                    if (variableBase.Modified && !(variableBase.ReadOnly) && !(variableBase is FBInstance)/*|| variableBase.Name == "ENI"*/)
                        res.Add(variableBase);
                return res;
            }
        }

        public List<string> ModifiedVarNames
        {
            get
            {
                var res = new List<string>();
                foreach (VariableBase changesVar in ModifiedVariables)
                {
                    res.Add(changesVar.Name);
                }
                return res;
            }
        }

        public int RecursiveVariableCount
        {
            get
            {
                var res = 0;
                foreach (VariableBase variable in LinearVariables)
                {
                    res += variable.RecursiveVarCount;
                }
                return res;
            }
        }

        public int FFBBaseVariableCount
        {
            get
            {
                var res = 0;
                foreach (VariableBase variable in LinearVariables)
                {
                    res += variable.FFBBaseVarCount;
                }
                return res;
            }
        }
        #endregion

        #region Methods

        public VariableBase GetVariable(string variableName)
        {
            foreach (VarCollection varCollection in varCollections)
            {
                VariableBase variable = varCollection.GetVar(variableName);
                if (variable != null)
                {
                    return variable;
                }
            }
            return null;
        }

        public virtual VarCollection CreateVariableList(XmlNode node, VariableClass variableClass)
        {
            return new VarCollection(this, node, variableClass);
        }

        public void DisableOnChangeHandler()
        {
            OnVariableChange -= DoVariableChangeEventHandler;
        }
        public void EnableOnChangeHandler()
        {
            OnVariableChange += DoVariableChangeEventHandler;
            DoVariableChangeEventHandler(null,null);
        }
        public void LoadFrom(XmlNode parent, bool clr = true)
        {
    //        DisableOnChangeHandler();
            try
            {
                VariableManager variableManager = null;
                GlobalVariableManager vmg = null;
                if (this is VariableManager)
                {
                    variableManager = (VariableManager) this;
                }
                else
                {
                    vmg = (GlobalVariableManager) this;
                }
                
                Clear();
                if (this is VariableManager && ((VariableManager)this).Pou != null)
                    ((VariableManager)this).Pou.VariableManager.UpdateFunctionSpecificPins();
                foreach (XmlNode node in parent.ChildNodes)
                {
                    if (node is XmlElement && node.Name.ToUpper().Equals("INTERFACE"))
                    {
                        parent = node;
                        break;
                    }
                }

                foreach (XmlNode node in parent.ChildNodes)
                {
                    switch (node.Name.ToUpper())
                    {
                        case "LOCALVARS":
                        case "TEMPVARS":
                        case "INPUTVARS":
                        case "OUTPUTVARS":
                        case "INPUTEVENTVARS":
                        case "OUTPUTEVENTVARS":
                        case "INOUTVARS":
                        case "EXTERNVARS":
                        case "MODBUSVARS":
                        case "DATAVARS":
                        case "GLOBALVARS":
                        case "ACCESSVARS":
                        case "FBINSTANCEVARS":
                        case "FUNCTIONBOCKVARS":
                            string varClassStr = node.Name.Remove(node.Name.Length - 4, 4);
                            if (variableManager == null)
                            {
                                return;
                            }
                            try
                            {
                                VariableClass  varClass ;
                                if (varClassStr == "fbInstance")
                                    varClass = VariableClass.FunctionBock;
                                else
                                    varClass = (VariableClass) System.Enum.Parse(typeof (VariableClass), varClassStr, true);

                                var vars = CreateVariableList(node, varClass);
                                var varCollec = variableManager.GetVarCollection(varClass);
                                varCollec.Add(vars);
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                                continue;
                            }
                            break;
                    
                        case "returnType":
                            ReturnType = (Derived) BaseType.CreateBaseType(node);
                            break;

                        case "documentation":
                            Documentation = new Documentation(node.InnerText);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void Clear()
        {
            foreach (VarCollection vc in varCollections)
                if (vc.VarClass != VariableClass.Global)
                {
                    if (variableManagerType == VariableManagerType.Pou || vc.VarClass != VariableClass.StaticLocal)
                        vc.Clear();
                }
            modified = true;
        }

        public VariableBase GetVariable(int Index)
        {
            int PassedVarCount = 0;
            try
            {
                foreach (VarCollection vc in varCollections)
                {
                    if ((Index >= PassedVarCount) &&
                        Index < PassedVarCount + vc.Count)
                        return vc[Index - PassedVarCount];
                    PassedVarCount += vc.Count;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

            return null;
        }

        public bool Delete(string variableName)
        {
            foreach (VarCollection vc in varCollections)
                if (vc.Delete(variableName))
                    return true;
            Modified = true;
            return false;
        }

        public virtual bool Delete(VariableBase AVar)
        {
            if (AccessVars.Delete(AVar))
            {
                modified = true;
                return true;
            }
            return false;
        }

        public VariableBase getVariableByName(string AName)
        {
            return FindVariable(AName);
        }

        protected virtual void CreateVariableLists()
        {
            varCollections.Clear();
            accessVars = new VarCollection(this, VariableClass.AccessVar);
            varCollections.Add(accessVars);
        }

        public int CalcVariableCount(VariableClass vc, string s)
        {
            VarCollection varcollec = GetVarCollection(vc);
            if (varcollec != null)
                return varcollec.Count;
            return 0;
        }
        string VarClasses
        {
            get
            {
                var res = "";
                int w = 0;
                foreach(VarCollection vc in varCollections)
                {
                    res += "VC[" + w + "]= " + vc.VarClass + ",\r\n";
                }
                w++;
                return res;
            }
        }
        public VarCollection GetVarCollection(VariableClass varClass)
        {
            try
            {

                foreach (VarCollection vc in varCollections)
                {
                    if (vc.VarClass == varClass)
                        return vc;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public void StoreTo(XmlDocument doc, XmlElement parent)
        {
            StoreTo(doc,parent,false);
        }

        public void StoreTo(XmlDocument doc, XmlElement parent,bool StoreChangedVarsOnly)
        {
            try
            {
                if (NeedsNewVersion())
                    version.Update();
                var interfaceNode = doc.CreateElement("interface");

                if (ReturnType != null)
                {
                    var returnTypeNode = doc.CreateElement("returnType");
                    ReturnType.StoreTo(doc, returnTypeNode);
                    interfaceNode.AppendChild(returnTypeNode);
                }

                StoreVariables(doc, interfaceNode,StoreChangedVarsOnly);

                if (Documentation != null)
                    Documentation.StoreTo(doc, interfaceNode);

                parent.AppendChild(interfaceNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        protected virtual bool NeedsNewVersion()
        {
            return false;
        }
      
        public VariableBase FindVariable(string name)
        {
            if (name == "")
                return null;
            VariableBase res = null;
            try
            {
                foreach (var vc in varCollections)
                {
                    res = vc.FindVariable(name);
                    if (res != null)
                        return res;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }
        public VariableBase FindVariable(Guid guid)
        {
            if (guid == null)
                return null;
            VariableBase res = null;
            try
            {
                foreach (var vc in varCollections)
                {
                    res = vc.FindVariable(guid);
                    if (res != null)
                        return res;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return res;
        }

        internal VariableBase FindRecursiveByFullFFBBaseName(string fullFFBBaseName)
        {
            if (fullFFBBaseName == "")
                return null;
            VariableBase res = null;
            var varCollecs = new List<VarCollection>();
            varCollecs.AddRange(this.varCollections);
            foreach (var vc in varCollecs)
            {
                try
                {
                    res = vc.FindRecursiveByFullFFBBaseName(fullFFBBaseName);
                    if (res != null)
                        return res;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            return res;
        }

        public VariableBase getVariableByLocalId(int localID)
        {
            foreach (var collection in varCollections)
            {
                foreach (VariableBase variableBase in collection)
                {
                    if (variableBase.LocalID == localID)
                        return variableBase;
                }
            }
            return null;
        }
        public VarCollection LinearVariableListByRelativeIndex
        {
            get
            {
                return LinearVariableList.SortByRelativeIndex;
            }
        }

        public int NonBuiltinParameterCount
        {
            get
            {
                var count = 0;
                foreach (VarCollection vc in varCollections)
                    count += vc.NonBuiltInVarCount;
                return count;
            }
        }

        internal VariableBase FindRecursiveByVariableAddr(List<int> varLocalIds)
        {
            VariableBase res = null;
            return res;
        }

        public uint getMaxRelativeIndex()
        {
            uint res = 0;
            for (int i = 0; i <= Count - 1; i++)
            {
                VariableBase v = GetVariable(i);
                if (v.RelativeIndex > res)
                    res = v.RelativeIndex;
            }
            return res;
        }

        public uint getRelativeIndex(VariableBase v)
        {
            int index = LinearVariables.IndexOf(v.Name);
            switch (index)
            {
                case -1:
                    return 65535;
                default:
                    return (uint) index;
            }
        }

        public virtual string getParamName(int indx)
        {
            return "";
        }

        public abstract VariableBase CreateVariable(VarCollection vc);

        public VariableBase CreateVariable(VarCollection parent, string varname, Derived type)
        {
            return CreateVariable(parent, varname, type.Name);
        }

        private MultilevedVarCollection flatVariablesCache;

        [Browsable(false)]
        public bool ValidFlatVariables { get; set; }

        [Browsable(false)]
        public MultilevedVarCollection FlatVariables
        {
            get
            {
                if (flatVariablesCache == null || !ValidFlatVariables || !MainManager.BuildInProgress)
                    UpdateFlatVariablesCache();
                //if (flatVariablesCache!=null && MainManager.BuildInProgress)
                //    return flatVariablesCache;

                //UpdateFlatVariablesCache();
                return flatVariablesCache;
            }
        }

        private void UpdateFlatVariablesCache()
        {
            lock (this)
            {
                flatVariablesCache = new MultilevedVarCollection(null);
                foreach (var v in LinearVariables)
                {
                    if (v is Variable)
                        flatVariablesCache.Add(v as Variable);
                    else if (v is FBInstance)
                    {
                        var fbi = (FBInstance) v;
                        if (fbi.InstanceVariableManager == null)
                            continue;

                        var v1 = fbi.InstanceVariableManager.FlatVariables;
                        if (fbi.InstanceVariableManager != null)
                            flatVariablesCache.Add(v1);
                    }
                }
                ValidFlatVariables = true;
            }
        }

        [Browsable(false)]
        public List<Variable> HMIUsedVariables
        {
            get
            {
                var res = new List<Variable>();
                        foreach (VariableBase v in LinearVariables)
                            if (v is Variable && (v.UseInHMI || v.ExportData || v.ExportEvent))
                            {
                                var Var = (Variable) v;
                                res.Add(Var);
                            }
                return res;
            }
        }

        private static Object HMIUsedVariablesLock = new Object();

        [Browsable(false)]
        public BitArray HMIUsedVariableRelativeIndexes
        {
            get
            {
                var res = new BitArray(20000);
                try
                {
                    lock (HMIUsedVariablesLock)
                    {
                        foreach (Variable v in HMIUsedVariables)
                            if (v.RelativeIndex < 100000)
                                res[(int) (v.RelativeIndex)] = true;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }
        }

        public VariableBase CreateVariable(VarCollection parent, string varname)
        {
            VariableBase v = CreateVariable(parent);
            v.Name = varname;
            return v;
        }

        public VariableBase CreateVariable(VarCollection parent, string varname, string vartype)
        {
            VariableBase v = CreateVariable(parent);
            v.Name = varname;
            v.TypeName = vartype;
            return v;
        }

        public abstract bool SimilarTo(VariableManagerBase vm);

        public abstract string getDefinitionCode(int lineNumber);

        public abstract string getParamCode(int lineNumber);



        #endregion

        #region Nested type: VariableChangeEventArgs

        [Serializable]
        public class VariableChangeEventArgs : EventArgs
        {
            private readonly object _newvalue;
            private readonly int _qualityenum;
            private readonly DateTime _timestamp;
            private readonly string fieldName;

            private readonly string varName;

            public VariableChangeEventArgs(InsertElementSource source, string pVariableName, string pFieldName,
                                           object newvalue, int qualityenum, DateTime timestamp)
            {
                varName = pVariableName;
                fieldName = pFieldName;
                _newvalue = newvalue;
                _qualityenum = qualityenum;
                _timestamp = timestamp;
                Source = source;
            }

            public InsertElementSource Source { get; set; }

            public string FieldName
            {
                get { return fieldName; }
            }

            public string VariableName
            {
                get { return varName; }
            }

            public object Newvalue
            {
                get { return _newvalue; }
            }

            public int Qualityenum
            {
                get { return _qualityenum; }
            }

            public DateTime Timestamp
            {
                get { return _timestamp; }
            }
        }

        public virtual void DoVariableChangeEventHandler(object sender, VariableChangeEventArgs e)
        {            
        }


        #endregion

        protected void StoreVariables(XmlDocument doc, XmlElement interfaceNode,bool StoreChangedVarsOnly)
        {
            foreach (VarCollection varCollection in varCollections)
            {
                if (VariableManagerType != VariableManagerType.Pou && (varCollection.VarClass == VariableClass.StaticLocal ))
                    continue;

                if (varCollection.VarClass == VariableClass.ImplicitLocal /*||varCollection.VarClass == VariableClass.FunctionBock*/)
                    continue;

                varCollection.StoreTo(doc,interfaceNode,varCollection.VarClass+"Vars" , false,StoreChangedVarsOnly);
            }
        }

        public uint getNewID()
        {
            var LocalIdList = new BitArray(10000, false);
            uint pLocalId = 1;
            LocalIdList[0] = true; // 0 is avoided
            foreach (VariableBase variableBase in LinearVariables)
            {
                if (variableBase.ExistingLocalID < 0)
                    continue;
                if (variableBase.ExistingLocalID >= 0 && variableBase.ExistingLocalID <= LocalIdList.Count)
                    LocalIdList[variableBase.ExistingLocalID] = true;
            }
            for (uint i = 0; i < LocalIdList.Count; i++)
                if (!LocalIdList[(int) i])
                {
                    pLocalId = i;
                    break;
                }
            return pLocalId;
        }
    }
}
