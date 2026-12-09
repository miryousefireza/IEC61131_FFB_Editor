using System;
using System.Collections;
using System.Collections.Generic;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// A Collection of Action
    /// </summary>
    [Serializable]
    public class ActionCollection : CollectionBase
    {
        public ActionCollection(PouBase parent)
        {
            ParentPou = parent;
        }

        public SFCAction this[int index]
        {
            get { return ((SFCAction) List[index]); }
            set { List[index] = value; }
        }

        public SFCAction this[Body body]
        {
            get
            {
                foreach (SFCAction ac in List)
                    if (ac.Body == body)
                        return ac;
                return null;
            }
        }

        public SFCAction this[string pName]
        {
            get
            {
                if (pName == null)
                    return null;
                foreach (SFCAction ac in List)
                    if (ac.Name.ToUpper() == pName.ToUpper())
                        return ac;
                return null;
            }
        }

        public List<string> Names
        {
            get
            {
                var res = new List<string>();
                foreach (SFCAction t in List)
                    res.Add(t.Name);
                return res;
            }
        }

        public PouBase ParentPou { get; set; }

        public int Add(SFCAction value)
        {
            return Add(value, true);
        }

        public int Add(SFCAction value, bool undoRedoOption)
        {
            return (List.Add(value));
        }

        public int IndexOf(SFCAction value)
        {
            return (List.IndexOf(value));
        }

        public int IndexOf(string name)
        {
            if (name == null) return -1;

            int index = 0;
            foreach (SFCAction action in List)
            {
                if (action.Name.ToUpper() == name.ToUpper())
                    return index;
                index++;
            }
            return -1;
        }

        public void Insert(int index, SFCAction value)
        {
            Insert(index, value, true);
        }

        public void Insert(int index, SFCAction value, bool undoRedoOption)
        {
            List.Insert(index, value);
        }

        public void Remove(SFCAction value)
        {
            Remove(value, true);
        }

        public void Remove(SFCAction value, bool undoRedoOption)
        {
            List.Remove(value);
        }

        public bool Contains(SFCAction value)
        {
            // If value is not of type Action, this will return false.
            return (List.Contains(value));
        }

        public SFCAction getActionByName(string AName)
        {
            int i;
            SFCAction result = null;
            for (i = 0; i <= Count - 1; i++)
            {
                if (getItems(i).Name == AName)
                {
                    result = getItems(i);
                    break;
                }
            }
            return result;
        }

        public SFCAction getItems(int Index)
        {
            SFCAction result = this[Index];
            return result;
        }

        public void DeleteAction(string AName)
        {
            int i;
            for (i = 0; i <= Count - 1; i++)
            {
                if (getItems(i).Name == AName)
                {
                    RemoveAt(i);
                    break;
                }
            }
        }

        public SFCAction AddAction()
        {
            //BodyST BST = new BodyST();
            var result = new SFCAction(ParentPou);
            List.Add(result);
            return result;
        }

        private BitArray getUsedActionIds()
        {
            var res = new BitArray(1000, false);
            foreach (SFCAction action in this)
            {
                res[0] = true;
                res[action.ActionId] = true;
            }

            return res;
        }

        public int GetNewAvailableActionId()
        {
            BitArray res = getUsedActionIds();

            int w = 1;
            while (res[w])
            {
                w++;
            }
            return w;
        }

        internal bool ActionIdExists(int actionID, SFCAction ignoreElem)
        {
            return getUsedActionIds()[actionID];
        }
    }
}