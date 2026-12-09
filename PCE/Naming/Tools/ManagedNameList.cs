using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Dialog;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.Naming.Tools
{
    public class ManagedNameList
    {
        private readonly Hashtable list;
        private readonly int initialIndex;
        private int nextAvailableIndex;
        private readonly StructureType listElementNamingType;

        public ManagedNameList(StructureType listElementNamingType)
        {
            list = new Hashtable();
            nextAvailableIndex = 0;
            initialIndex = 0;
            this.listElementNamingType = listElementNamingType;
        }

        public ManagedNameList(int initialIndex, StructureType listElementNamingType)
        {
            list = new Hashtable();
            nextAvailableIndex = initialIndex;
            this.initialIndex = initialIndex;
            this.listElementNamingType = listElementNamingType;
        }

        public object this[string key]
        {
            get
            {
                return list[key.ToLowerInvariant()];
            }
            set
            {
                list[key.ToLowerInvariant()] = value;
            }
        }

        public ICollection Names
        {
            get { return list.Keys; }
        }

        public List<string> NamesList
        {
            get
            {
                var result = new List<string>();
                foreach (string key in list.Keys)
                    result.Add(key.ToLowerInvariant());
                return result;
            }
        }

        public ICollection Values
        {
            get { return list.Values; }
        }

#if HISTT//2
        public string GetNextAvailableNewName(string baseName, List<string> externalList, bool b = false)
        {
            if (!NameValidityChecker.IsValidStructurally(baseName, listElementNamingType))
                return null;
            var name = b ? baseName : baseName + initialIndex;
            var nameToLower = name.ToLower();
            var i = initialIndex;
            while (list[nameToLower] != null || (externalList != null && externalList.Contains(nameToLower)))
            {
                name = (baseName + (i++));
                nameToLower = name.ToLowerInvariant();
            }
            if (i > nextAvailableIndex)
                nextAvailableIndex = i;
            return name;
        }
#else
        public string GetNextAvailableNewName(string baseName, List<string> externalList, bool b = false)
        {
            if(!(this.listElementNamingType==StructureType.BlockTag&&(baseName=="CONSTANT"))&& !NameValidityChecker.IsValidStructurally(baseName, listElementNamingType))
            {
                DialogManager.ShowInfo(baseName + " is not a valid name");
                return null;
            }
            var treeRenameAction = new List<string>();
            var treeUndoRedo = XmlTreeView.Instance.UndoManager as UndoRedo.ProjectTreeUndoRedoStack;
            if (treeUndoRedo != null)
                foreach (var rename in treeUndoRedo.renameActions)
                {
                    if (!string.IsNullOrEmpty(rename.PreviousLabel))
                        treeRenameAction.Add(rename.PreviousLabel.ToLowerInvariant());
                }

            for (int i = initialIndex; i <= nextAvailableIndex; i++)
            {
                var proposed = (baseName + i).ToLowerInvariant();
                if(proposed.Length > 32)
                {
                    var extera = proposed.Length - 32;
                    baseName = baseName.Substring(0, baseName.Length - extera);
                    proposed = (baseName + i).ToLowerInvariant();
                }
                if (list[proposed] == null && (externalList == null || !externalList.Contains(proposed)) && !treeRenameAction.Contains(proposed))
                    return baseName + i;
            }
            string name;
            string nameToLower;
            do
            {
                name = (baseName + nextAvailableIndex++);
                if (name.Length > 32)
                {
                    var extera = name.Length - 32;
                    baseName = baseName.Substring(0, baseName.Length - extera);
                    name = (baseName + nextAvailableIndex);
                }
                nameToLower = name.ToLowerInvariant();
            }
            while (list[nameToLower] != null || (externalList != null && externalList.Contains(nameToLower)) || treeRenameAction.Contains(nameToLower));
            return name;
        }
#endif

        public bool IsAvailable(string key,object renamingNode=null)
        {
            var searchedItem = list[key.ToLowerInvariant()];
            var res = searchedItem == null;
            if (!res)
            {
                if (searchedItem == renamingNode)
                    return true;
            }
            return res;
        }

        public bool Add(string key, object value)
        {
            if (string.IsNullOrEmpty(key/*.ToLowerInvariant()*/))
                return false;
            if(!list.ContainsKey(key.ToLowerInvariant()))
            {
                list.Add(key.ToLowerInvariant(), value);
                return true;
            }
            return false;
        }

        public bool Remove(string key)
        {
            if (string.IsNullOrEmpty(key))
                return false;

            list.Remove(key.ToLowerInvariant());
            return true;
        }

        public bool Rename(string oldKey, string newKey, object value)
        {
            if (!string.IsNullOrEmpty(oldKey) && oldKey.Equals(newKey, StringComparison.InvariantCultureIgnoreCase))
                return true;

            PouBase pou = null; 
            if (value != null && value is XmlTreeNode && ((XmlTreeNode) value).Tag is Standard1131PouFarinehType)
                pou = ((Standard1131PouFarinehType) ((XmlTreeNode) value).Tag).Pou;
            string additionalInfo = "";
            var checkFail = string.IsNullOrEmpty(oldKey);
            checkFail |= string.IsNullOrEmpty(newKey);
            checkFail |= !IsAvailable(newKey,value);
            checkFail |=  !NameValidityChecker.IsValidUnreservedName(newKey, pou, listElementNamingType, out additionalInfo);

            if (checkFail)
            {
                Main.Migrate.MainManager.WriteError("Error in Rename " + additionalInfo);
                return false;
            }

            var val = list[oldKey.ToLowerInvariant()];

            //in case of copying an object, renaming the copied block should not cause the src block to be renamed here
            if (value == null || !value.Equals(val))
                return false;

            list.Remove(oldKey.ToLowerInvariant());
            list.Add(newKey.ToLowerInvariant(), val);
            return true;
        }

        public void Clear()
        {
            list.Clear();
        }
    }
}