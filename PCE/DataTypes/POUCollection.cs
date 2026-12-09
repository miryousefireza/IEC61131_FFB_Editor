using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes
{
#if !DictioryVarCollection
    [Serializable]
    public class POUCollection : CollectionBase
    {
        private readonly IComparer sorter;

        public POUCollection()
        {
            sorter = new PouNameSorter();
        }

        public PouBase this[int index]
        {
            get { return ((PouBase) List[index]); }
            set { List[index] = value; }
        }

        public PouBase this[Body body]
        {
            get
            {
                foreach (PouBase pou in List)
                    if (pou.Body == body || pou.Actions[body] != null ||
                        pou.Transitions[body] != null)
                        return pou;
                return null;
            }
        }

        public PouBase this[string pouName]
        {
            get
            {
                int index = IndexOf(pouName);
                if (index >= 0)
                    return ((PouBase) List[index]);
                return null;
            }
            set
            {
                int index = IndexOf(pouName);
                if (index >= 0)
                    this[index] = value;
            }
        }

        public int Add(PouBase value)
        {
            var added = List.Add(value);
            if (added >= 0)
                SortByName();
            return added;
        }

        public int Add(POUCollection pous)
        {
            foreach (PouBase p in pous)
                List.Add(p);
            return 1;
        }

        public int IndexOf(PouBase value)
        {
            return (List.IndexOf(value));
        }

//        public void Insert(int index, PouBase value)
//        {
//            List.Insert(index, value);
//        }

        public void Remove(PouBase value)
        {
            if (List.Contains(value))
                List.Remove(value);
        }

        public bool Contains(PouBase value)
        {
            // If value is not of type POU, this will return false.
            return (List.Contains(value));
        }

        public int IndexOf(string name)
        {
            if (name == null) return -1;

            int index = 0;
            foreach (PouBase pou in List)
            {
                if (pou.Name.ToUpper() == name.ToUpper() ||
                    pou.DisplayName.ToUpper() == name.ToUpper())
                    return index;
                index++;
            }
            return -1;
        }

        public void StoreTo(XmlDocument doc, XmlElement parentNode)
        {
            //   XmlElement tasksNode = doc.CreateElement("tasks");
            foreach (PouBase pou in this)
                if (pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock )
                {
                    SavePou(doc, parentNode, pou);
                }
            // parentNode.AppendChild(tasksNode);
        }

        private static void SavePou(XmlDocument doc, XmlNode pouCollectionNode, PouBase pou)
        {
            pou.StoreTo();
            XmlElement pouNode = doc.CreateElement("pou");
            XmlHandler.AddAttribute(doc, pouNode, "name", pou.Name + Types.pouFileExtension);
            pouCollectionNode.AppendChild(pouNode);
        }

        public void LoadFrom(XmlNode pouCollectionNode)
        {
            foreach (XmlNode nd in pouCollectionNode.ChildNodes)
                if (nd.Name.ToLower() == "tasks" || nd.Name == "pous" || nd.Name == "pous_ff" || nd.Name == "pous_1499")
                {
                    foreach (XmlNode node in nd.ChildNodes)
                    {
                        try
                        {
                            string pouName = node.Attributes["name"].Value;
                            var pouDoc = new XmlDocument();
                            pouDoc.Load(MainManager.CurrentProject.PCEPath + pouName);
                            var pouDocRouteNode = pouDoc.DocumentElement;
                            string pouTypeName = pouDocRouteNode.Attributes["pouType"].Value;

                            var pou = new PouBase(pouName, pouTypeName, BlockPouTypeEnum.FlexibeFunctionBlock);
                            pou.LoadFrom(pouDocRouteNode);
                            BlockDepository.Instance.AddPou(pou /*, FunctionBlockDepository.DefaultManIdDevId*/);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
        }

        public List<string> Names
        {
            get
            {
                var result = new List<string>();
                foreach (PouBase pou in List)
                    result.Add(pou.DisplayName);
                return result;
            }
        }

        private void SortByName()
        {
            InnerList.Sort(sorter);
        }

        private class PouNameSorter : IComparer
        {
            public int Compare(Object x, Object y)
            {
                try
                {
                    var c1 = (PouBase) x;
                    var c2 = (PouBase) y;
                    return c1.Name.CompareTo(c2.Name);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return 0;
                }
            }
        }
    }
#else
    [Serializable]
    public class POUCollection : IEnumerable
    {

        private readonly Dictionary<string, PouBase> _list = new Dictionary<string, PouBase>();
        private readonly Dictionary<string, string> _pouDisplayNameToNameMap = new Dictionary<string, string>();

        /// <summary>
        /// Key is PouBase.Name.ToLower()
        /// Value is PouBase
        /// </summary>
        public Dictionary<string, PouBase >  List
        {
            get { return _list; }
        }

        /// <summary>
        /// Key is PouBase.DisplayName.ToLower()
        /// value is PouBase.Name.ToLower()
        /// </summary>
        private Dictionary<string, string> PouDisplayNameToNameMap
        {
            get { return _pouDisplayNameToNameMap; }
        }

        public List<string> PouNames
        {
            get { return List.Keys.ToList(); }
        }

        public List<string> PouDisplayNames
        {
            get { return PouDisplayNameToNameMap.Keys.ToList(); }
        }


        public POUCollection()
        {
       
        }

        public PouBase this[int index]
        {
            get
            {
                var key = Names[index];
                return this[key];
                
            }
            set
            {
                var key = Names[index];
                this[key] = value;
            }
        }

        public PouBase this[Body body]
        {
            get
            {
                foreach (PouBase pou in List.Values)
                    if (pou.Body == body || pou.Actions[body] != null ||
                        pou.Transitions[body] != null)
                        return pou;
                return null;
            }
        }

        public int Count
        {
            get { return List.Count; }
        }

        public PouBase this[string pouName]
        {
            get
            {
                return GetPouBaseByNameOrDisplayName(pouName);
            }
            set
            {
                SetPouBaseByNameOrDisplayName(value, pouName);
            }
        }

        public int Add(PouBase value)
        {
            var res = -1;
            var name = value.Name.ToLower();
            var disName = value.DisplayName.ToLower();
            if(!List.ContainsKey(name))
            {
                List.Add(name, value);
                res = 1;
            }
            if(!PouDisplayNameToNameMap.ContainsKey(disName))
                PouDisplayNameToNameMap.Add(disName, name);
            return res;
        }

        public int Add(POUCollection pous)
        {
            foreach (PouBase p in pous)
                Add(p);
            return 1;
        }

        private void SetPouBaseByNameOrDisplayName(PouBase value, string pouName)
        {
            pouName = pouName.ToLower();
            if(value.Name.ToLower() == pouName || value.DisplayName.ToLower() == pouName)
            {
                var name = pouName.ToLower();
                if (List.ContainsKey(name))
                    List[name] = value;
                if (PouDisplayNameToNameMap.ContainsKey(name))
                {
                    var namePou = PouDisplayNameToNameMap[name];
                    if (List.ContainsKey(namePou))
                        List[namePou] = value;
                }
            }
            else
            {
                var pou = GetPouBaseByNameOrDisplayName(pouName);
                if(pou != null)
                    RemovePouBase(pou);
                Add(value);
            }
        }


        private PouBase GetPouBaseByNameOrDisplayName(string name)
        {
            if(string.IsNullOrEmpty(name))
                return null;
            name = name.ToLower();
            PouBase res = null;
            if (List.TryGetValue(name, out res))
                return res;
            if (PouDisplayNameToNameMap.ContainsKey(name))
            {
                var namePou = PouDisplayNameToNameMap[name];
                if (List.TryGetValue(namePou, out res))
                    return res;
            }
            return null;
        }

        public int IndexOf(PouBase value)
        {
            return (List.Values.ToList().IndexOf(value));
        }

        public void Remove(PouBase value)
        {
            RemovePouBase(value);
        }

        private void RemovePouBase(PouBase pouBase)
        {
            var name = pouBase.Name.ToLower();
            var displayName = pouBase.DisplayName.ToLower();
            RemovePouBase(displayName, name);
        }

        private void RemovePouBase(string displayName, string name)
        {
            name = name.ToLower();
            displayName = displayName.ToLower();
            if (List.ContainsKey(name))
                List.Remove(name);
            if (PouDisplayNameToNameMap.ContainsKey(displayName))
                PouDisplayNameToNameMap.Remove(displayName);
        }

        public bool Contains(PouBase value)
        {
            // If value is not of type POU, this will return false.
            return (List.Values.Contains(value));
        }

        public int IndexOf(string name)
        {
            if (name == null) 
                return -1;
            name = name.ToLower();
            var index = PouNames.IndexOf(name);
            if (index >= 0)
                return index;
            return PouDisplayNames.IndexOf(name);
        }

        public void StoreTo(XmlDocument doc, XmlElement parentNode)
        {
            //   XmlElement tasksNode = doc.CreateElement("tasks");
            foreach (PouBase pou in this)
                if (pou.BlockPouType == BlockPouTypeEnum.FlexibeFunctionBlock ||
                    pou.BlockPouType == BlockPouTypeEnum.Composit)
                {
                    SavePou(doc, parentNode, pou);
                }
            // parentNode.AppendChild(tasksNode);
        }

        private static void SavePou(XmlDocument doc, XmlNode pouCollectionNode, PouBase pou)
        {
            pou.StoreTo();
            XmlElement pouNode = doc.CreateElement("pou");
            XmlHandler.AddAttribute(doc, pouNode, "name", pou.Name + Types.pouFileExtension);
            pouCollectionNode.AppendChild(pouNode);
        }

        public void LoadFrom(XmlNode pouCollectionNode)
        {
            foreach (XmlNode nd in pouCollectionNode.ChildNodes)
                if (nd.Name.ToLower() == "tasks" || nd.Name == "pous" || nd.Name == "pous_ff" || nd.Name == "pous_1499")
                {
                    foreach (XmlNode node in nd.ChildNodes)
                    {
                        try
                        {
                            string pouName = node.Attributes["name"].Value;
                            var pouDoc = new XmlDocument();
                            pouDoc.Load(MainManager.CurrentProject.PCEPath + pouName);
                            var pouDocRouteNode = pouDoc.DocumentElement;
                            string pouTypeName = pouDocRouteNode.Attributes["pouType"].Value;

                            var pou = new PouBase(pouName, pouTypeName, BlockPouTypeEnum.FlexibeFunctionBlock);
                            pou.LoadFrom(pouDocRouteNode);
                            BlockDepository.Instance.AddPou(pou /*, FunctionBlockDepository.DefaultManIdDevId*/);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
        }

        public List<string> Names
        {
            get
            {
                var result = new List<string>();
                foreach (PouBase pou in List.Values)
                    result.Add(pou.DisplayName);
                return result;
            }
        }

        public IEnumerator GetEnumerator()
        {
            return List.Values.GetEnumerator();
        }

        public void Clear()
        {
            List.Clear();
            PouDisplayNameToNameMap.Clear();

        }

        public void RenamePou(string oldName, string oldDisplayName, PouBase pouBase)
        {
            RemovePouBase(oldDisplayName, oldName);
            Add(pouBase);
        }
    }
#endif

}