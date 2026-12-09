//using System;
//using System.Collections;
//using System.Xml;
//using DXS.PCE.DataTypes.Depository;
//using DXS.PCE.Main.Migrate;
//using DXS.PCE.VariableManagement;

//namespace DXS.PCE.DataTypes
//{
//    /// <summary>
//    /// Collection of VariableBase
//    /// This class is base class for VariableList, AccessVarList and FBInstanceList
//    /// </summary>
//    [Serializable]
//    public class VarList : IEnumerable
//    {
//        //private bool constant;
//        //private Documentation documentation;
//        //private string name;
//        //private bool nonPersistent;
//        //private bool nonRetain;
//        //private bool persistent;
//        //private bool retain;

//        private VariableManagerBase variableManager;

//        /// <summary>
//        /// List Of Variables
//        /// </summary>
//        public VarCollection Variables;

//        /// <summary>
//        /// Constructor
//        /// </summary>
//        public VarList(VariableManagerBase parent, VariableClass vc)
//        {
//            Variables = new VarCollection(parent, vc);
//            variableManager = parent;
//        }

//        /// <summary>
//        /// Constructor
//        /// </summary>
//        /// <param name="node"></param>
//        /// <param name="vc"></param>
//        public VarList(XmlNode node, VariableClass vc) : this(null, node, vc)
//        {
//        }

//        /// <summary>
//        /// Constructor
//        /// </summary>
//        /// <param name="parent"></param>
//        /// <param name="node"></param>
//        /// <param name="vc"></param>
//        public VarList(VariableManagerBase parent, XmlNode node, VariableClass vc)
//        {
//            Variables = new VarCollection(parent, vc);
//            variableManager = parent;
//            LoadFrom(node, vc);
//        }

//        ///// <summary>
//        ///// Constructor
//        ///// </summary>
//        ///// <param name="parent"></param>
//        ///// <param name="name"></param>
//        ///// <param name="pVarClass"></param>
//        //public VarList(VariableManagerBase parent, string name, VariableClass pVarClass)
//        //{
//        //    Variables = new VarCollection(parent, pVarClass);
//        //    variableManager = parent;
//        //    //this.Name = name;
//        //}

//        ///// <summary>
//        ///// Constructor
//        ///// </summary>
//        ///// <param name="parent"></param>
//        ///// <param name="varListName"></param>
//        ///// <param name="variableName"></param>
//        ///// <param name="vc"></param>
//        //public VarList(VariableManagerBase parent, string varListName, string variableName, VariableClass vc)
//        //{
//        //    Variables = new VarCollection(parent, vc);
//        //    variableManager = parent;
//        //    Name = varListName;
//        //    Add(new VariableFF(this, variableName, ElementaryTypesEnum.BOOL.ToString()));
//        //}

//        /// <summary>
//        /// TVariableClass
//        /// </summary>
//        public VariableClass VarClass
//        {
//            get { return Variables.VarClass; }
//        }

////		/// <summary>
////		/// Constructor
////		/// </summary>
////		public VarList(VarListCollection parent)
////		{
////			Variables = new VarCollection(this);
////			varListCollection = parent;
////		}
//        /// <summary>
//        /// Variable Name
//        /// </summary>
//        //public string Name
//        //{
//        //    get { return name; }
//        //    set { name = value; }
//        //}

//        //public Documentation Documentation
//        //{
//        //    get { return documentation; }
//        //    set { documentation = value; }
//        //}

//        //public bool Constant
//        //{
//        //    get { return constant; }
//        //    set
//        //    {
//        //        constant = value;
//        //        foreach (VariableBase v in Variables)
//        //        {
//        //            v.Constant = value;
//        //        }
//        //    }
//        //}

//        ////public bool Retain
//        //{
//        //    get { return retain; }
//        //    set
//        //    {
//        //        retain = value;
//        //        foreach (VariableBase v in Variables)
//        //        {
//        //            v.Retain = value;
//        //        }
//        //    }
//        //}

//        //public bool NonRetain
//        //{
//        //    get { return nonRetain; }
//        //    set
//        //    {
//        //        nonRetain = value;
//        //        foreach (VariableBase v in Variables)
//        //        {
//        //            v.NonRetain = value;
//        //        }
//        //    }
//        //}

//        //public bool ToBeStored
//        //{
//        //    get { return persistent; }
//        //    set
//        //    {
//        //        persistent = value;
//        //        foreach (VariableBase v in Variables)
//        //        {
//        //            v.ToBeStored = value;
//        //        }
//        //    }
//        //}

//        //public bool NonPersistent
//        //{
//        //    get { return nonPersistent; }
//        //    set
//        //    {
//        //        nonPersistent = value;
//        //        foreach (VariableBase v in Variables)
//        //        {
//        //            v.NonPersistent = value;
//        //        }
//        //    }
//        //}

//        public int Count
//        {
//            get { return Variables.Count; }
//        }

//        public VariableBase this[int index]
//        {
//            get
//            {
//                if ((index < Count) && (index >= 0))
//                    return Variables[index];
//                return null;
//            }
//            set
//            {
//                if ((index < Count) && (index >= 0))
//                    Variables[index] = value;
//            }
//        }

//        public VariableManagerBase VariableManager
//        {
//            get { return variableManager; }
//        }

//        public BlockDepository BlockDepository
//        {
//            get
//            {
//                if (variableManager == null)
//                    return null;
//                return BlockDepository.Instance;
//            }
//        }

//        #region IEnumerable Members

//        public IEnumerator GetEnumerator()
//        {
//            return Variables.GetEnumerator();
//        }

//        #endregion

//        public void LoadFrom(XmlNode parent, VariableClass variableClass)
//        {
//            //if (parent.Attributes["name"] != null)
//            //    Name = parent.Attributes["name"].Value;

//            //if (parent.Attributes["constant"] != null)
//            //    Constant = Convert.ToBoolean(parent.Attributes["constant"].Value);

//            //if (parent.Attributes["retain"] != null)
//            //    Retain = Convert.ToBoolean(parent.Attributes["retain"].Value);

//            //if (parent.Attributes["nonretain"] != null)
//            //    NonRetain = Convert.ToBoolean(parent.Attributes["nonretain"].Value);


//            //if (parent.Attributes["persistent"] != null)
//            //    ToBeStored = Convert.ToBoolean(parent.Attributes["persistent"].Value);

//            //if (parent.Attributes["nonpersistent"] != null)
//            //    NonPersistent = Convert.ToBoolean(parent.Attributes["nonpersistent"].Value);

//            foreach (XmlNode node in parent.ChildNodes)
//            {
//                if (node.Name == "variable")
//                {
//                    var variable = Variables.VariableManager.CreateVariable(Variables);
//                    if (node.FirstChild != null && node.FirstChild.FirstChild != null)
//                        if (node.FirstChild.FirstChild.Name.ToLower() != "derived")
//                        {
//                            MainManager.WriteError("VarList.Load: derived expected but \"" +
//                                                node.FirstChild.FirstChild.Name + "\"found");
//                            continue;
//                        }
//                    try
//                    {
//                        variable.LoadFrom(node);
//                    }
//                    catch (Exception e)
//                    {
//                        MainManager.WriteError(e.Message);
//                        return;
//                    }
//                    Variables.Add(variable);
//                }

//                //if (node.Name == "documentation")
//                //{
//                //    Documentation = new Documentation(node.InnerText);
//                //}
//            }
//        }

//        public void Add(VariableBase var)
//        {
//            var.VarCollection = Variables;
//            if ( /*var.Name == "" || var.Name!=null ||*/ Variables[var.Name] == null)
//                Variables.Add(var);
//        }

//        public void Clear()
//        {
//            Variables.Clear();
//        }

//        /// <summary>
//        /// Overrided "ToString"
//        /// </summary>
//        /// <returns></returns>
//        public override string ToString()
//        {
//            return "Variable List";
//        }

//        public int IndexOf(VariableBase var)
//        {
//            return Variables.IndexOf(var);
//        }

//        public int IndexOf(string VarName)
//        {
//            return Variables.IndexOf(VarName);
//        }

//        public void Delete(int index)
//        {
//            if (index >= 0 && index <= Count - 1)
//                Variables.RemoveAt(index);
//        }

//        public void Delete(string VarName)
//        {
//            Delete(IndexOf(VarName));
//        }

//        public void Delete(VariableBase var)
//        {
//            Variables.Remove(var);
//        }

//        public VariableBase FindVariable(string VarName)
//        {
//            int Index = IndexOf(VarName);
//            if (Index == -1)
//                return null;
//            return this[Index];
//        }

//        public bool Persistant
//        {
//            get
//            {
//                foreach (VariableBase var in Variables)
//                {
//                    if (var.ToBeStored)
//                        return true;
//                }
//                return false;
//            }
//        }
//        public void Import(VarList source)
//        {
//            //Constant = source.Constant;
//            //Documentation = source.Documentation;
//            //Name = source.Name;
//            //NonPersistent = source.NonPersistent;
//            //NonRetain = source.NonRetain;
//            Variables = source.Variables.Clone(this);
//        }

//        public virtual VarList Clone(VariableManagerBase varManager)
//        {
//            var result = new VarList(varManager, VarClass);
//            result.Import(this);
//            return result;
//        }

//        public virtual string getCode()
//        {
//            return "";
//        }
//    }
//}