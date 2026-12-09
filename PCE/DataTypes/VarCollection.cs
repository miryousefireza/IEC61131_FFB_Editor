using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.DataTypes.ParamDisplayTypes;

namespace DXS.PCE.DataTypes
{
    public enum VarCollectionType
    {
        Instantiable,
        Static
    }

#if !DictioryVarCollection
    /// <summary>
    /// VariableBase collection, VariableCollection,AccessVarCollection and FBInstanceCollection are inheritors of this class
    /// </summary>
    [Serializable]
    public class VarCollection : CollectionBase
    {
        private object parent;
        private VariableClass varClass = VariableClass.None;
        private VarCollectionType varCollectionType = VarCollectionType.Instantiable;

        public string PureMultiVarName
        {
            get
            {
                if (MultiVar != null)
                    return MultiVar.PureMultiVarName;
                return "IN";
            }
        }

        public VarCollection(VariableManagerBase pParent, VariableClass pVarClass)
        {
            parent = pParent;
            varClass = pVarClass;
        }

        public VarCollection(VariableManagerBase pParent, XmlNode parentNode, VariableClass pVarClass)
        {
            parent = pParent;
            varClass = pVarClass;
            LoadFrom(parentNode, pVarClass);
        }

        public VarCollection(object pParent, VariableClass pVariableClass)
        {
            parent = pParent;
            VarClass = pVariableClass;
        }

        public VarCollection(Struct pParent)
        {
            parent = pParent;
        }

        public object Parent
        {
            get { return parent; }
            set { parent = value; }
        }

        public VariableManagerBase VariableManager
        {
            get { return getVariableManager(); }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public VariableBase this[int index]
        {
            get
            {
                VariableBase res = null;
                try
                {
                    res = (VariableBase) List[index];
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }

            set { List[index] = value; }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public VariableBase this[string name]
        {
            get
            {
                foreach (VariableBase v in this.List) //KE 950420
                    if (string.Equals(v.Name,name,StringComparison.CurrentCultureIgnoreCase))
                        return v;
                return null;

                var idx = IndexOf(name);

                if (idx < 0)
                    return null;
                //if (List[IndexOf(name)] is VariableFF)
                //    return ((VariableFF) List[IndexOf(name)]);
                return ((VariableBase) List[idx]);
            }
            set { List[IndexOf(name)] = value; }
        }

        public VariableClass VarClass
        {
            get { return varClass; }
            set { varClass = value; }
        }

        public VariableClass VariableClass
        {
            get
            {
                return varClass;
                //if (VarList != null)
                //    return VarList.VarClass;
                //else if (Parent is Struct) // this object is a field of Struct
                //    return TVariableClass.None;
                //return TVariableClass.None;
            }
        }

        public List<string> Names
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    result.Add(v.Name);
                }
                return result;
            }
        }

        public List<string> RelativeIndexes
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    result.Add(v.RelativeIndex.ToString());
                }
                return result;
            }
        }

        public List<string> NamesToLower
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    if (v == null || v.Name == null) continue;
                    result.Add(v.Name.ToLowerInvariant());
                }
                return result;
            }
        }

        private int NonManualModeCount
        {
            get
            {
                int res = Count;
                if (FindVariable("ManualMode") != null)
                    res--;
                if (FindVariable("ManualModeActive") != null)
                    res--;
                return res;
            }
        }

        private VariableManagerBase getVariableManager()
        {
            if (parent is VariableManagerBase)
                return ((VariableManagerBase) parent);
            return null;
        }

        public int Add(VariableBase variable)
        {
            var res = (List.Add(variable));
            return res;
        }

        public int NonBuiltInVarCount
        {
            get
            {
                var res = 0;
                foreach (VariableBase v in List)
                    if (!v.IsBuiltIn)
                        res += 1;
                return res;
            }
        }

        protected override void OnClear()
        {
            base.OnClear();
//            DoOnVarChange();
        }

        protected override void OnInsert(int index, object value)
        {
            base.OnInsert(index, value);
            //          DoOnVarChange();
        }

        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
            //        DoOnVarChange();
        }

        public void Add(VariableBase variable, int index)
        {
            List.Insert(index, variable);
        }

        private void DoOnVarChange()
        {
            if (VariableManager != null && VariableManager.OnVariableChange != null)
                VariableManager.OnVariableChange(this, null);
        }

        public void Add(VarCollection variables)
        {
            foreach (VariableBase v in variables)
                if (FindVariable(v.Name) == null) // ke840828
                    List.Add(v);
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int IndexOf(VariableBase variable)
        {
            return (List.IndexOf(variable));
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public int IndexOf(string variableName)
        {
            if (variableName == null)
                return -1;

            var var =
                List.Cast<VariableBase>().FirstOrDefault(
                    v => string.Equals(v.Name, variableName, StringComparison.InvariantCultureIgnoreCase));
            if (var != null)
                return List.IndexOf(var);
            return -1;
            for (int i = 0; i <= List.Count - 1; i++)
                try
                {
                    var v = ((VariableBase)List[i]);
                    if (string.Equals(v.Name, variableName, StringComparison.InvariantCultureIgnoreCase))
                        return i;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }         
            return -1;
        }

        /// <summary>
        /// Inserts an element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="variable"></param>
        public void Insert(int index, VariableBase variable)
        {
            List.Insert(index, variable);
        }

        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        /// <param name="variable"></param>
        public void Remove(VariableBase variable)
        {
            List.Remove(variable);
        }


        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        public void Remove(string varName)
        {
            VariableBase v = this[varName];
            if (v != null)
                List.Remove(v);
        }

        /// <summary>
        /// Returns that whether a element exists in list or not
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public bool Contains(VariableBase variable)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(variable));
        }

        public bool Contains(string varName)
        {
            foreach (VariableBase cur in List)
                if (cur.Name.Equals(varName))
                    return true;

            return false;
        }

        public VarCollection Clone(object pparent)
        {
            var result = new VarCollection(pparent, VariableClass);
            CopyTo(result, pparent);
            return result;
        }

        internal void CopyTo(VarCollection dest, object destParent)
        {
            dest.Parent = destParent;
            dest.VarClass = VarClass;
            if (dest == this)
                return;
            foreach (VariableBase variableBase in this)
            {
                try
                {
                    VariableBase cloneVariableBase = variableBase.Clone(dest);
                    dest.Add(cloneVariableBase);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public bool Delete(VariableBase v)
        {
            if (List.IndexOf(v) >= 0)
            {
                List.Remove(v);
                return true;
            }
            return false;
        }

        public bool Delete(string vName)
        {
            if (this[vName] != null)
            {
                List.Remove(this[vName]);
                return true;
            }
            return false;
        }

        public void Rename(string oldName, string newName)
        {
            if (this[oldName] != null)
            {
                var v = this[oldName];
                v.Name = newName;
            }
        }

        internal VariableBase AddVariable(string pName, string pType)
        {
            return AddVariable(pName, pType, -1);
        }

        internal VariableBase AddVariable(string pName, string pType, int relativeIndex)
        {
            try
            {
                if ((VariableManager != null))
                {
                    var v = VariableManager.FindVariable(pName);
                    if (v != null)
                        return v;
                    v = VariableManager.CreateVariable(this, pName, pType);
                    if (relativeIndex >= 0)
                        Add(v, relativeIndex);
                    else
                        Add(v);
                    return v;
                }
                if (FindVariable(pName) != null)
                {
                    return FindVariable(pName);
                }


                var vv = new VariableFF(this, pName, pType);
                Add(vv);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        internal VariableBase FindVariable(string PinName)
        {
            return this[PinName];
        }

        internal bool FindVariable(VariableBase variableBase)
        {
            foreach (VariableBase variableBase1 in this)
            {
                if (variableBase1 == variableBase)
                    return true;
            }
            return false;
        }

        internal VariableBase FindVariable(Guid guid)
        {
            foreach (VariableBase variableBase1 in this)
            {
                if (variableBase1.Guid == guid)
                    return variableBase1;
            }
            return null;
        }

        internal VariableBase FindRecursiveByFullFFBBaseName(string fullFFBBaseName)
        {
            var variables = new List<VariableBase>();
            foreach (VariableBase variableBase in this)
            {
                variables.Add(variableBase);    
            }
//            variables.AddRange(this);
            foreach (VariableBase v in variables)
            {
                if (v is FBInstance)
                {
                    var fbi = (FBInstance) v;
                    VariableBase f = null;
                    if (fbi.InstanceVariableManager != null)
                        f = fbi.InstanceVariableManager.FindRecursiveByFullFFBBaseName(fullFFBBaseName);
                    if (f != null)
                        return f;
                }
                else
                {
                    if (v.FullFFBBaseName == fullFFBBaseName)
                        return v;
                }
            }
            return null;
        }


        public void AddVariable(uint pRelativeIndex, string pVarName, string pVarType, string pInitialValue,
                                ParameterModel pParameterModel, ParameterUnitsModifierType pParameterUnitsModifierType,
                                bool pRangeCheck, bool pReadOnly, ParameterStorageType pStorageType, int pSize,
                                string pValidRange, ParamDisplayType pParamDisplayType)
        {
            AddVariable(pRelativeIndex, pVarName, pVarType, pInitialValue,
                        pParameterModel, pParameterUnitsModifierType,
                        pRangeCheck, pReadOnly, pStorageType, pSize,
                        pValidRange, pParamDisplayType, Count);
        }

        public void AddVariable(uint pRelativeIndex, string pVarName, string pVarType, string pInitialValue,
                                ParameterModel pParameterModel, ParameterUnitsModifierType pParameterUnitsModifierType,
                                bool pRangeCheck, bool pReadOnly, ParameterStorageType pStorageType, int pSize,
                                string pValidRange, ParamDisplayType pParamDisplayType, int index)
        {
            DataType dt = TypeManager.Instance.GetDataType(pVarType);
            if (dt == null ||
                FindVariable(pVarName) != null)
                return;
            Variable v = new VariableFF(this, pVarName, pVarType);
            v.RelativeIndex = pRelativeIndex;
            v.InitialValue = pInitialValue;
            v.Model = pParameterModel;
            v.Unit = pParameterUnitsModifierType;
            if (v is VariableFF)
            {
                var vFF = v as VariableFF;
                vFF.RangeCheck = pRangeCheck;
                vFF.ReadOnly = pReadOnly;
                vFF.ValidRange = pValidRange;
                vFF.ParamDisplayType = pParamDisplayType;
            }
            v.StorageType = pStorageType;
            v.Size = pSize;
            Insert(index, v);
        }

        public void AddFbToVariableManager(string pInstanceName, string POUName)
        {
            var fbi = new FBInstance(this, pInstanceName, POUName, null);
            Add(fbi);
        }


        public VariableBase GetVar(string varName)
        {
            foreach (VariableBase cur in this)
                if (cur.Name != null && cur.Name.ToUpper().Equals(varName.ToUpper()))
                    return cur;
            return null;
        }

        internal bool SimilarTo(VarCollection varCollection)
        {
            try
            {
                if (NonManualModeCount != varCollection.NonManualModeCount)
                    return false;
                foreach (VariableBase v in this)
                    if (v.Name != "ManualMode" && v.Name != "ManualModeActive")
                    {
                        VariableBase v2 = varCollection.FindVariable(v.Name);
                        if (v2 == null || v.TypeName != v2.TypeName)
                            return false;
                    }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        public void Expand()
        {
            if (MultiVar != null)
                InstantiateMultipleVar(MultiVar);
        }

        private void InstantiateMultipleVar(Variable multipleVar)
        {
            try
            {
                if (multipleVar == null || multipleVar.Multiplicity <= 0)
                    return;
                MultiVariableInstance multiVariableInstance = null;
                try
                {
                    if (List.IndexOf(multipleVar) < 0)
                        return;
                    int mvIndex = List.IndexOf(multipleVar);
                    if (mvIndex >= 0)
                        List.RemoveAt(mvIndex);
                    multiVariableInstance = new MultiVariableInstance(this, multipleVar);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                if (multiVariableInstance != null)
                    for (int w = 0; w <= multiVariableInstance.Count - 1; w++)
                        try
                        {
                            //for (int w = multiVariableInstance.Count - 1; w >= 0; w--)
                            {
                                var v = multiVariableInstance.Vars[w];
                                int t;
                                if (this[v.Name] == null)
                                {
                                    List.Add(v);
                                    v.VarCollection = this;
                                    //    var vv = v.ActualType;
                                }
                                else
                                    t = 4;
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

        public Variable MultiVar
        {
            get { return getMultipleVar(); }
        }

        private void CollapseMvi(Variable mvi)
        {
            if (mvi == null)
                return;
            var vc = Clone(parent);

            foreach (VariableBase variableBase in vc)
                if (variableBase is Variable)
                {
                    var v = variableBase as Variable;

                    if (v.IsMultipleOf(mvi))
                    {
                        try
                        {
                            Remove(v.Name);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
            Add(mvi);
        }

        public void Collapse()
        {
            try
            {
                if (MultiVar == null || MultiVar.Multiplicity == 0) //ke 881214 !=0
                    return;
                int mviIndex = List.IndexOf(MultiVar);
                CollapseMvi(MultiVar);
                if (mviIndex >= 0 && mviIndex < List.Count && List[mviIndex] == null)
                    List.Insert(mviIndex, MultiVar);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private Variable getMultipleVar()
        {
            foreach (VariableBase v in List)
                if (v is Variable)
                {
                    var var = v as Variable;
                    if (var.IsMultipleVar)
                        return var;
                }
            return null;
        }

        public void SetMultiVarCount(int newMultiVarCount)
        {
            MultiVar.Multiplicity = newMultiVarCount;
        }

        public void UpdateMultipleVarInstaneCount(int newCount)
        {
            if (MultiVar == null)
                return;
            CollapseMvi(MultiVar);
            MultiVar.Multiplicity = newCount;
            MultiVar.ToBeStored = true;
            InstantiateMultipleVar(MultiVar);
        }

        public int CollapsedVarCount
        {
            get
            {
                var vc = Clone(parent);
                vc.Collapse();
                return vc.Count;
            }
        }

        public VarCollectionType VarCollectionType
        {
            get { return varCollectionType; }
            set { varCollectionType = value; }
        }

        public VarCollection SortByRelativeIndex
        {
            get
            {
                var sortedVars = new ArrayList(this);

                var varCollection = new VarCollection(VariableManager, VariableClass);
                foreach (VariableBase variableBase in sortedVars)
                {
                    varCollection.Add(variableBase);
                }
                sortedVars.Sort();
                var res = new VarCollection(this.Parent, VarClass);
                foreach (VariableBase o in sortedVars)
                {
                    res.Add(o);
                }
                return res;
            }

        }

        internal void SetVariableInputCount(int Value)
        {
            UpdateMultipleVarInstaneCount(Value);
        }

        public bool HasPesistentVar
        {
            get
            {
                foreach (VariableBase variable in this)
                {
                    if (variable.ToBeStored || variable.UseInHMI)
                        return true;
                }
                return false;
            }
        }

        public void LoadFrom(XmlNode parent, VariableClass variableClass)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name == "variable")
                {
                    var variable = VariableManager.CreateVariable(this);
                    if (node.FirstChild != null && node.FirstChild.FirstChild != null)
                        if (node.FirstChild.FirstChild.Name.ToLower() != "derived")
                        {
                            MainManager.WriteError("VarList.Load: derived expected but \"" +
                                                   node.FirstChild.FirstChild.Name + "\"found");
                            continue;
                        }
                    try
                    {
                        variable.LoadFrom(node);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                        return;
                    }
                    Add(variable);
                }
            }
        }

        public void StoreTo(XmlDocument doc, XmlElement node, string nameVarlistNode)
        {
            foreach (VariableBase v in List)
                if (v.ToBeStored)
                {
                    XmlElement varListNode = doc.CreateElement(nameVarlistNode);
                    XmlHandler.AddAttribute(doc, varListNode, "constant", v.Constant.ToString());
                    XmlHandler.AddAttribute(doc, varListNode, "retentivityType", v.RetentivityType.ToString());

                    v.StoreTo(doc, node);

                    if (v.Documentation != null)
                        v.Documentation.StoreTo(doc, varListNode);

                    node.AppendChild(varListNode);
                }
        }

        public bool HasChangedVar
        {
            get
            {
                foreach (VariableBase variableBase in this)
                    if (variableBase.HasPendingOffLineChanges || variableBase.Modified || variableBase.UseInHMI ||
                        variableBase.ExportData || variableBase.ExportEvent)
                    {
                        return true;
                    }
                return false;
            }
        }

        public void StoreTo(XmlDocument doc, XmlElement node, string nameVarlistNode, bool storeSfcVars,
                            bool storeChangedVarsOnly)
        {
            try
            {
                if (!HasPesistentVar)
                    return;

                if (!storeSfcVars && VariableManager.VariableManagerType == VariableManagerType.Instance &&
                    !HasChangedVar)
                    return;

                var varListNode = doc.CreateElement(nameVarlistNode);

                foreach (VariableBase variable in this)
                    if (variable.ToBeStored && (!storeChangedVarsOnly || variable.Modified || variable.UseInHMI))
                        try
                        {
                            variable.StoreTo(doc, varListNode, storeChangedVarsOnly);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                node.AppendChild(varListNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public VarCollection HMIVariables
        {
            get
            {
                var res = new VarCollection(null, DataTypes.VariableClass.None);
                foreach (VariableBase variableBase in this)
                    if (variableBase.ExportData || variableBase.ExportEvent || variableBase.UseInHMI)
                        res.Add(variableBase);
                return res;
            }
        }

        public void ImportValues(VarCollection srcVarCollection,bool ImportMultiplicity = true)
        {
            foreach (VariableBase fbInstance in this)
            {
                var v = srcVarCollection.FindVariable(fbInstance.Name);
                if (v != null)
                    fbInstance.ImportValue(v,ImportMultiplicity);
            }
        }

        public IEnumerator GetEnumerator()
        {

            return List.GetEnumerator() ;
        }

        public void ImportNodeVars(XmlNode pNode)
        {
            foreach (XmlNode node in pNode.ChildNodes)
            {
                if (node.Name == "variable")
                {
                    var attr = node.Attributes["name"];
                    var variable = GetVar(attr.Value);
                    if (variable == null)
                    {
                        variable = VariableManager.CreateVariable(this);
                        if (node.FirstChild != null && node.FirstChild.FirstChild != null)
                            if (node.FirstChild.FirstChild.Name.ToLower() != "derived")
                            {
                                MainManager.WriteError("VarList.Load: derived expected but \"" +
                                                    node.FirstChild.FirstChild.Name + "\"found");
                                continue;
                            }
                        Add(variable);
                    }
                    try
                    {
                        variable.LoadFrom(node);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
        }
    }
#else

    /// <summary>
    /// VariableBase collection, VariableCollection,AccessVarCollection and FBInstanceCollection are inheritors of this class
    /// </summary>
    [Serializable]
    public class VarCollection : IEnumerable
    {
        private object parent;
        private VariableClass varClass = VariableClass.None;
        private VarCollectionType varCollectionType = VarCollectionType.Instantiable;

        private readonly List<string> _keys = new List<string>();

        private readonly Dictionary<string, VariableBase> _list = new Dictionary<string, VariableBase>();

        public Dictionary<string, VariableBase> List
        {
            get { return _list; }
        }
        
        public VariableClass VarClass
        {
            get { return varClass; }
            set { varClass = value; }
        }

        public int Count
        {
            get { return List.Count; }
        }

        public string FlatList
        {
            get { return string.Join("@", Keys); }
        }

        public List<string> Keys
        {
            get
            {
                return _keys;
                return List.Keys.ToList();
            }
        }

        public string PureMultiVarName
        {
            get
            {
                if (MultiVar != null)
                    return MultiVar.PureMultiVarName;
                return "IN";
            }
        }

        public VarCollection(VariableManagerBase pParent, VariableClass pVarClass)
        {
            parent = pParent;
            varClass = pVarClass;
        }

        public VarCollection(VariableManagerBase pParent, XmlNode parentNode, VariableClass pVarClass)
        {
            parent = pParent;
            varClass = pVarClass;
            LoadFrom(parentNode, pVarClass);
        }

        public VarCollection(object pParent, VariableClass pVariableClass)
        {
            parent = pParent;
            VarClass = pVariableClass;
        }

        public VarCollection(Struct pParent)
        {
            parent = pParent;
        }

        public object Parent
        {
            get { return parent; }
            set { parent = value; }
        }

        public VariableManagerBase VariableManager
        {
            get { return getVariableManager(); }
        }

      

        /// <summary>
        /// Indexer
        /// </summary>
        public VariableBase this[int index]
        {
            get
            {
                VariableBase res = null;
                try
                {
                    var key = Keys[index];
                    return this[key];
                    //res = (VariableBase) List[index];
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return res;
            }

            set
            {
                var key = Keys[index];
                this[key] = value;
                //List[index] = value;
            }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public VariableBase this[string name]
        {
            get
            {
                if (name == null)
                    return null;
                var toLower = name.ToLower();
                VariableBase variableBase = null;
                if (List.TryGetValue(toLower, out variableBase))
                    return variableBase;
                return null;
            }
            set
            {
                if (name == null)
                    return;
                List[name.ToLower()] = value;
            }
        }


     
        public VariableClass VariableClass
        {
            get
            {
                return varClass;
                //if (VarList != null)
                //    return VarList.VarClass;
                //else if (Parent is Struct) // this object is a field of Struct
                //    return TVariableClass.None;
                //return TVariableClass.None;
            }
        }

        public List<string> Names
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    result.Add(v.Name);
                }
                return result;
            }
        }

        public List<string> RelativeIndexes
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    result.Add(v.RelativeIndex.ToString());
                }
                return result;
            }
        }

        public List<string> NamesToLower
        {
            get
            {
                var result = new List<string>();
                foreach (VariableBase v in this)
                {
                    if (v == null || v.Name == null) continue;
                    result.Add(v.Name.ToLowerInvariant());
                }
                return result;
            }
        }

        private int NonManualModeCount
        {
            get
            {
                int res = List.Count;
                if (FindVariable("ManualMode") != null)
                    res--;
                if (FindVariable("ManualModeActive") != null)
                    res--;
                return res;
            }
        }


        public int NonBuiltInVarCount
        {
            get
            {
                var res = 0;
                foreach (VariableBase v in this)
                    if (!v.IsBuiltIn)
                        res++;
                return res;
            }
        }

        private VariableManagerBase getVariableManager()
        {
            if (parent is VariableManagerBase)
                return ((VariableManagerBase) parent);
            return null;
        }

        public int Add(VariableBase variable)
        {                  
            if (!ContainsKey(variable.Name))
            {
                List.Add(variable.Name.ToLower(), variable);
                Keys.Add(variable.Name);
                return 1;
            }
            return -1;
        }
        
        public void Add(VariableBase variable, int index)
        {
            Insert(index, variable);
        }

        /// <summary>
        /// Inserts an element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="variable"></param>
        public void Insert(int index, VariableBase variable)
        {
            if (!ContainsKey(variable.Name))
            {
                List.Add(variable.Name.ToLower(), variable);
                Keys.Insert(index, variable.Name);            
            }
            
            //List.Insert(index, variable);
        }

        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        /// <param name="variable"></param>
        public bool Remove(VariableBase variable)
        {
            return Remove(variable.Name);
        }


        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        public bool Remove(string varName)
        {
            if (ContainsKey(varName))
            {
                Keys.Remove(List[varName.ToLower()].Name);
                return List.Remove(varName.ToLower());
            }
            return false;
        }


        public void RemoveAt(int index)
        {
            var key = Keys[index];
            Remove(key);
        }


        private void DoOnVarChange()
        {
            if (VariableManager != null && VariableManager.OnVariableChange != null)
                VariableManager.OnVariableChange(this, null);
        }

        public void Add(VarCollection variables)
        {
            foreach (VariableBase v in variables)
                Add(v);
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int IndexOf(VariableBase variable)
        {
            return IndexOf(variable.Name);
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variableName"></param>
        /// <returns></returns>
        public int IndexOf(string variableName)
        {
            if (variableName == null)
                return -1;
            var res = Keys.IndexOf(variableName);
            if(res > -1)
                return res;
            return -1;
        }

       
        /// <summary>
        /// Returns that whether a element exists in list or not
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public bool Contains(VariableBase variable)
        {
            // If value is not of type Value, this will return false.
            return (List.Values.Contains(variable));
        }

        public bool Contains(string varName)
        {
            return ContainsKey(varName);
        }

        public VarCollection Clone(object pparent)
        {
            var result = new VarCollection(pparent, VariableClass);
            CopyTo(result, pparent);
            return result;
        }

        internal void CopyTo(VarCollection dest, object destParent)
        {
            dest.Parent = destParent;
            dest.VarClass = VarClass;
            if (dest == this)
                return;
            foreach (VariableBase variableBase in this)
            {
                try
                {
                    VariableBase cloneVariableBase = variableBase.Clone(dest);
                    dest.Add(cloneVariableBase);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public bool Delete(VariableBase v)
        {
            return Remove(v);
        }

        public bool Delete(string vName)
        {
            return Remove(vName);
        }

        public void Rename(string oldName, string newName)
        {
            if (this[oldName] != null)
            {
                var v = this[oldName];
                v.Name = newName;
            }
        }

        internal VariableBase AddVariable(string pName, string pType)
        {
            return AddVariable(pName, pType, -1);
        }

        internal VariableBase AddVariable(string pName, string pType, int relativeIndex)
        {
            try
            {
                if ((VariableManager != null))
                {
                    var v = VariableManager.FindVariable(pName);
                    if (v != null)
                        return v;
                    v = VariableManager.CreateVariable(this, pName, pType);
                    if (relativeIndex >= 0)
                        Add(v, relativeIndex);
                    else
                        Add(v);
                    return v;
                }
                if (FindVariable(pName) != null)
                {
                    return FindVariable(pName);
                }


                var vv = new VariableFF(this, pName, pType);
                Add(vv);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        internal VariableBase FindVariable(string PinName)
        {
            return this[PinName];
        }

        internal bool FindVariable(VariableBase variableBase)
        {
            return Contains(variableBase);            
        }

        internal VariableBase FindRecursiveByFullFFBBaseName(string fullFFBBaseName)
        {
            var variables = new List<VariableBase>();
            foreach (VariableBase variableBase in this)
            {
                variables.Add(variableBase);
            }
            //            variables.AddRange(this);
            foreach (VariableBase v in variables)
            {
                if (v is FBInstance)
                {
                    var fbi = (FBInstance) v;
                    VariableBase f = null;
                    if (fbi.InstanceVariableManager != null)
                        f = fbi.InstanceVariableManager.FindRecursiveByFullFFBBaseName(fullFFBBaseName);
                    if (f != null)
                        return f;
                }
                else
                {
                    if (v.FullFFBBaseName == fullFFBBaseName)
                        return v;
                }
            }
            return null;
        }


        public void AddVariable(uint pRelativeIndex, string pVarName, string pVarType, string pInitialValue,
                                ParameterModel pParameterModel, ParameterUnitsModifierType pParameterUnitsModifierType,
                                bool pRangeCheck, bool pReadOnly, ParameterStorageType pStorageType, int pSize,
                                string pValidRange, ParamDisplayType pParamDisplayType)
        {
            AddVariable(pRelativeIndex, pVarName, pVarType, pInitialValue,
                        pParameterModel, pParameterUnitsModifierType,
                        pRangeCheck, pReadOnly, pStorageType, pSize,
                        pValidRange, pParamDisplayType, Count);
        }

        public void AddVariable(uint pRelativeIndex, string pVarName, string pVarType, string pInitialValue,
                                ParameterModel pParameterModel, ParameterUnitsModifierType pParameterUnitsModifierType,
                                bool pRangeCheck, bool pReadOnly, ParameterStorageType pStorageType, int pSize,
                                string pValidRange, ParamDisplayType pParamDisplayType, int index)
        {
            DataType dt = TypeManager.Instance.GetDataType(pVarType);
            if (dt == null ||
                FindVariable(pVarName) != null)
                return;
            Variable v = new VariableFF(this, pVarName, pVarType);
            v.RelativeIndex = pRelativeIndex;
            v.InitialValue = pInitialValue;
            v.Model = pParameterModel;
            v.Unit = pParameterUnitsModifierType;
            if (v is VariableFF)
            {
                var vFF = v as VariableFF;
                vFF.RangeCheck = pRangeCheck;
                vFF.ReadOnly = pReadOnly;
                vFF.ValidRange = pValidRange;
                vFF.ParamDisplayType = pParamDisplayType;
            }
            v.StorageType = pStorageType;
            v.Size = pSize;
            Insert(index, v);
        }

        public void AddFbToVariableManager(string pInstanceName, string POUName)
        {
            var fbi = new FBInstance(this, pInstanceName, POUName, null);
            Add(fbi);
        }


        public VariableBase GetVar(string varName)
        {
            foreach (VariableBase cur in this)
                if (cur.Name != null && cur.Name.ToUpper().Equals(varName.ToUpper()))
                    return cur;
            return null;
        }

        internal bool SimilarTo(VarCollection varCollection)
        {
            if (NonManualModeCount != varCollection.NonManualModeCount)
                return false;
            foreach (VariableBase v in this)
                if (v.Name != "ManualMode" && v.Name != "ManualModeActive")
                {
                    VariableBase v2 = varCollection.FindVariable(v.Name);
                    if (v2 == null || v.TypeName != v2.TypeName)
                        return false;
                }
            return true;
        }

        public void Expand()
        {
            if (MultiVar != null)
                InstantiateMultipleVar(MultiVar);
        }

        private void InstantiateMultipleVar(Variable multipleVar)
        {
            try
            {
                if (multipleVar == null || multipleVar.Multiplicity <= 0)
                    return;
                MultiVariableInstance multiVariableInstance = null;
                try
                {
                    var mvIndex = IndexOf(multipleVar);
                    if (mvIndex < 0)
                        return;
                    if (mvIndex >= 0)
                        RemoveAt(mvIndex);

                    multiVariableInstance = new MultiVariableInstance(this, multipleVar);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                if (multiVariableInstance != null)
                    for (int w = 0; w <= multiVariableInstance.Count - 1; w++)
                        try
                        {
                            //for (int w = multiVariableInstance.Count - 1; w >= 0; w--)
                            {
                                var v = multiVariableInstance.Vars[w];
                                int t;
                                if (!ContainsKey(v.Name))
                                {
                                    Add(v);
                                    v.VarCollection = this;
                                    //    var vv = v.ActualType;
                                }
                                else
                                    t = 4;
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

        private bool ContainsKey(string name)
        {
            return List.ContainsKey(name.ToLower());
        }

        public Variable MultiVar
        {
            get { return getMultipleVar(); }
        }

        private void CollapseMvi(Variable mvi)
        {
            if (mvi == null)
                return;
            var vc = Clone(parent);

            foreach (VariableBase variableBase in vc)
                if (variableBase is Variable)
                {
                    var v = variableBase as Variable;

                    if (v.IsMultipleOf(mvi))
                    {
                        try
                        {
                            Remove(v.Name);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
            Add(mvi);
        }

        public void Collapse()
        {
            try
            {
                if (MultiVar == null || MultiVar.Multiplicity == 0) //ke 881214 !=0
                    return;
                int mviIndex = IndexOf(MultiVar);
                CollapseMvi(MultiVar);
                if (mviIndex >= 0 && mviIndex < List.Count && this[mviIndex] == null)
                    Insert(mviIndex, MultiVar);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private Variable getMultipleVar()
        {
            foreach (VariableBase v in this)
                if (v is Variable)
                {
                    var var = v as Variable;
                    if (var.IsMultipleVar)
                        return var;
                }
            return null;
        }

        public void SetMultiVarCount(int newMultiVarCount)
        {
            MultiVar.Multiplicity = newMultiVarCount;
        }

        public void UpdateMultipleVarInstaneCount(int newCount)
        {
            if (MultiVar == null)
                return;
            CollapseMvi(MultiVar);
            MultiVar.Multiplicity = newCount;
            MultiVar.ToBeStored = true;
            InstantiateMultipleVar(MultiVar);
        }

        public int CollapsedVarCount
        {
            get
            {
                var vc = Clone(parent);
                vc.Collapse();
                return vc.Count;
            }
        }

        public VarCollectionType VarCollectionType
        {
            get { return varCollectionType; }
            set { varCollectionType = value; }
        }

        public VarCollection SortByRelativeIndex
        {
            get
            {
                var sortedVars = new ArrayList(this.List.Values);

                var varCollection = new VarCollection(VariableManager, VariableClass);
                foreach (VariableBase variableBase in sortedVars)
                {
                    varCollection.Add(variableBase);
                }
                sortedVars.Sort();
                var res = new VarCollection(this.Parent, VarClass);
                foreach (VariableBase o in sortedVars)
                {
                    res.Add(o);
                }
                return res;
            }

        }

        public void Clear()
        {
            List.Clear();
            Keys.Clear();
        }

        internal void SetVariableInputCount(int Value)
        {
            UpdateMultipleVarInstaneCount(Value);
        }

        public bool HasPesistentVar
        {
            get
            {
                foreach (VariableBase variable in this)
                {
                    if (variable.ToBeStored || variable.UseInHMI)
                        return true;
                }
                return false;
            }
        }

        public void LoadFrom(XmlNode parent, VariableClass variableClass)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name == "variable")
                {
                    var variable = VariableManager.CreateVariable(this);
                    if (node.FirstChild != null && node.FirstChild.FirstChild != null)
                        if (node.FirstChild.FirstChild.Name.ToLower() != "derived")
                        {
                            MainManager.WriteError("VarList.Load: derived expected but \"" +
                                                   node.FirstChild.FirstChild.Name + "\"found");
                            continue;
                        }
                    try
                    {
                        variable.LoadFrom(node);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                        return;
                    }
                    Add(variable);
                }
            }
        }

        public void StoreTo(XmlDocument doc, XmlElement node, string nameVarlistNode)
        {
            foreach (VariableBase v in this)
                if (v.ToBeStored)
                {
                    XmlElement varListNode = doc.CreateElement(nameVarlistNode);
                    XmlHandler.AddAttribute(doc, varListNode, "constant", v.Constant.ToString());
                    XmlHandler.AddAttribute(doc, varListNode, "retentivityType", v.RetentivityType.ToString());

                    v.StoreTo(doc, node);

                    if (v.Documentation != null)
                        v.Documentation.StoreTo(doc, varListNode);

                    node.AppendChild(varListNode);
                }
        }

        public bool HasChangedVar
        {
            get
            {
                foreach (VariableBase variableBase in this)
                    if (variableBase.HasPendingOffLineChanges || variableBase.Modified || variableBase.UseInHMI ||
                        variableBase.ExportData || variableBase.ExportEvent)
                    {
                        return true;
                    }
                return false;
            }
        }

        public void StoreTo(XmlDocument doc, XmlElement node, string nameVarlistNode, bool storeSfcVars,
                            bool storeChangedVarsOnly)
        {
            try
            {
                if (!HasPesistentVar)
                    return;
                if (!storeSfcVars && VariableManager.VariableManagerType == VariableManagerType.Instance &&
                    !HasChangedVar)
                    return;

                var varListNode = doc.CreateElement(nameVarlistNode);

                foreach (VariableBase variable in this)
                    if (variable.ToBeStored && (!storeChangedVarsOnly || variable.Modified || variable.UseInHMI))
                        try
                        {
                            variable.StoreTo(doc, varListNode, storeChangedVarsOnly);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                node.AppendChild(varListNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public VarCollection HMIVariables
        {
            get
            {
                var res = new VarCollection(null, DataTypes.VariableClass.None);
                foreach (VariableBase variableBase in this)
                    if (variableBase.ExportData || variableBase.ExportEvent || variableBase.UseInHMI)
                        res.Add(variableBase);
                return res;
            }
        }

      

        public void ImportValues(VarCollection srcVarCollection, bool ImportMultiplicity = true)
        {
            foreach (VariableBase fbInstance in this)
            {
                var v = srcVarCollection.FindVariable(fbInstance.Name);
                if (v != null)
                    fbInstance.ImportValue(v, ImportMultiplicity);
            }
        }

        public IEnumerator GetEnumerator()
        {           
            return List.Values.GetEnumerator();
        }

        public void ImportNodeVars(XmlNode pNode)
        {
            foreach (XmlNode node in pNode.ChildNodes)
            {
                if (node.Name == "variable")
                {
                    var attr = node.Attributes["name"];
                    var variable = GetVar(attr.Value);
                    if (variable == null)
                    {
                        variable = VariableManager.CreateVariable(this);
                        if (node.FirstChild != null && node.FirstChild.FirstChild != null)
                            if (node.FirstChild.FirstChild.Name.ToLower() != "derived")
                            {
                                MainManager.WriteError("VarList.Load: derived expected but \"" +
                                                       node.FirstChild.FirstChild.Name + "\"found");
                                continue;
                            }
                        Add(variable);
                    }
                    try
                    {
                        variable.LoadFrom(node);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
        }        
    }
#endif
}
    