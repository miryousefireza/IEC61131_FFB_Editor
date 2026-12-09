//using System;
//using System.Collections.Generic;
//using DXS.PCE.Builder.Parser;
//using DXS.PCE.DataTypes.ParamDisplayTypes;
//using DXS.PCE.VariableManagement;

//namespace DXS.PCE.DataTypes
//{
//    /// <summary>
//    /// Summary description for VariablesList.
//    /// </summary>
//    [Serializable]
//    public abstract class VarListCollection : FarinehCollectionBase
//    {
//        private readonly VariableClass varClass;
//        private readonly VariableManagerBase variableManager;

//        public VarListCollection(VariableManagerBase parent, VariableClass vc)
//        {
//            varClass = vc;
//            variableManager = parent;
//        }

//        /// <summary>
//        /// TVariableClass
//        /// </summary>
//        public VariableClass VarClass
//        {
//            get { return varClass; }
//        }

//        public new VariableBase this[int index]
//        {
//            get
//            {
//                int VarListIndex;
//                int VarIndex;
//                getVariableListIndex(index, out VarListIndex, out VarIndex);
//                if (VarListIndex == -1 || VarIndex == -1)
//                    return null;
//                VarList vl = GetVarList(VarListIndex);
//                VariableBase v = vl[VarIndex];
//                return (v);
//            }
//        }

//        public VariableBase this[string punName]
//        {
//            get { return FindVariable(punName); }
//        }

//        public new int Count
//        {
//            get { return getVarCount(); }
//        }

//        public VariableManagerBase VariableManager
//        {
//            get { return variableManager; }
//        }

//        public List<VariableBase> Variables
//        {
//            get { return getVariables(); }
//        }

//        public VarList GetVarList(int index)
//        {
//            if (index < 0 || index > List.Count - 1)
//                return null;
//            return (VarList) List[index];
//        }

//        private void getVariableListIndex(int varibaleIndex, out int pVarListIndex, out int pVariableIndex)
//        {
//            int varListFirstVarIndex = 0;
//            for (int varListindex = 0; varListindex <= List.Count - 1; varListindex++)
//            {
//                VarList vl = GetVarList(varListindex);
//                if (varibaleIndex >= varListFirstVarIndex && varibaleIndex <= varListFirstVarIndex + (vl).Count - 1)
//                {
//                    pVarListIndex = varListindex;
//                    pVariableIndex = varibaleIndex - varListFirstVarIndex;
//                    return;
//                }
//                varListFirstVarIndex += vl.Count;
//            }
//            pVarListIndex = -1;
//            pVariableIndex = -1;
//            return;
//        }

//        public virtual int Add(VarList varList)
//        {
//            VarList vl = varList.Clone(varList.VariableManager);
//            foreach (VariableBase v in varList)
//                if (FindVariable(v.Name) == null)
//                    vl.Add(v);
//            return (List.Add(vl));
//        }

//        public int IndexOf(VariableList varList)
//        {
//            return (List.IndexOf(varList));
//        }

//        public int IndexOf(string variableName)
//        {
//            for (int i = 0; i <= List.Count - 1; i++)
//                if (((VarList) List[i]).IndexOf(variableName) != -1)
//                    return i;
//            return -1;
//        }

//        public void Insert(int index, VarList varList)
//        {
//            List.Insert(index, varList);
//        }

//        public void RemoveVarList(VarList varList)
//        {
//            List.Remove(varList);
//        }

//        public bool Contains(VarList varList)
//        {
//            // If value is not of type Value, this will return false.
//            return (List.Contains(varList));
//        }

//        private int getVarCount()
//        {
//            int result = 0;
//            foreach (VarList varList in List)
//            {
//                result += varList.Count;
//            }
//            return result;
//        }

//        public VariableBase FindVariable(string VarName)
//        {
//            for (int varListNo = 0; varListNo <= List.Count - 1; varListNo++)
//            {
//                VariableBase var = GetVarList(varListNo).FindVariable(VarName);
//                if (var != null)
//                    return var;
//            }
//            return null;
//        }

//        public bool Delete(string varName)
//        {
//            for (int VariableListIndex = 0; VariableListIndex <= List.Count - 1; VariableListIndex++)
//            {
//                VarList varList = GetVarList(VariableListIndex);
//                if (varList.IndexOf(varName) >= 0)
//                {
//                    varList.Delete(varName);
//                    return true;
//                }
//            }
//            return false;
//        }

//        public bool Delete(VariableBase var)
//        {
//            for (int VariableListIndex = 0; VariableListIndex <= List.Count - 1; VariableListIndex++)
//            {
//                VarList varList = GetVarList(VariableListIndex);
//                if (varList.IndexOf(var) >= 0)
//                {
//                    varList.Delete(var);
//                    return true;
//                }
//            }
//            return false;
//        }


//        public override bool FindElementByName(string name)
//        {
//            foreach (VarList element in List)
//                foreach (VariableBase variable in element.Variables)
//                    if (variable.Name == name) return true;

//            return false;
//        }

//        private List<VariableBase> getVariables()
//        {
//            List<VariableBase> result = new List<VariableBase>();
//            foreach (VarList vl in this)
//                foreach (VariableBase var in vl)
//                    result.Add(var);
//            return result;
//        }

//        public virtual int AddVar()
//        {
//            return -1;
//        }

//        public override int AddElement()
//        {
//            return AddVar();
//        }

//        public void Import(VarListCollection source)
//        {
//            Clear();
//            foreach (VarList varList in source)
//            {
//                VarList cloneVarList = varList.Clone(source.VariableManager);
//                Add(cloneVarList);
//            }
//        }

//        public virtual VarListCollection Clone(VariableManager varManager)
//        {
//            return null; // new VarListCollection(varManager);
//        }

//        public virtual void AddVariable(uint pRelativeIndex, string pVarName, string pVarType, string pInitialValue,
//                                        ParameterModel pParameterModel,
//                                        ParameterUnitsModifierType pParameterUnitsModifierType, bool pRangeCheck,
//                                        bool pReadOnly, ParameterStorageType pStorageType, int pSize, string pValidRange,
//                                        ParamDisplayType pParamDisplayType)
//        {
//        }

//        public virtual string getCode()
//        {
//            string result = "";
//            foreach (VarList varList in this)
//            {
//                result += varList.getCode() + ConfigFile.InsertEndLine();
//            }
//            return result;
//        }
//    }
//}