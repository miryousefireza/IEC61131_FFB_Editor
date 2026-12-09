using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using DXS.PCE.NetworkTreeView;
using DXS.PCE.Versioning;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Collection of Transition
    /// </summary>
    [Serializable]
    public class TransitionCollection : CollectionBase
    {
        private PouBase parentPou;
        private readonly string prefix = "Transition_";

        /// <summary>
        /// Indexer
        /// </summary>
        public Transition this[int index]
        {
            get { return ((Transition) List[index]); }
            set { List[index] = value; }
        }

        public Transition this[Body body]
        {
            get
            {
                foreach (Transition ac in List)
                    if (ac.Body == body)
                        return ac;
                return null;
            }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public Transition this[string trName]
        {
            get
            {
                foreach (Transition t in List)
                    if (t.Name.ToUpper() == trName.ToUpper())
                        return t;
                return null;
            }
        }

        public List<string> Names
        {
            get
            {
                var res = new List<string>();
                foreach (Transition t in List)
                    res.Add(t.Name);
                return res;
            }
        }


        public TransitionCollection(PouBase parentPou)
        {
            this.parentPou = parentPou;
        }


        public TransitionCollection()
        {
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        
        public int Add(Transition value)
        {
            return (List.Add(value));
        }

        /// <summary>
        /// Returns the index of a given element
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(Transition value)
        {
            return (List.IndexOf(value));
        }

        public int IndexOf(string name)
        {
            if (name == null) return -1;

            int index = 0;
            foreach (Transition trans in List)
            {
                if (trans.Name.ToUpper() == name.ToUpper())
                    return index;
                index++;
            }
            return -1;
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void Insert(int index, Transition value)
        {
            List.Insert(index, value);
        }

        /// <summary>
        /// Remove element
        /// </summary>
        /// <param name="value"></param>
        public void Remove(Transition value)
        {
            List.Remove(value);
        }

        /// <summary>
        /// Returns that whether it contains a element or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(Transition value)
        {
            // If value is not of type Transition, this will return false.
            return (List.Contains(value));
        }

        public Transition getItem(int Index)
        {
            Transition result = this[Index];
            return result;
        }

        public Transition getTransitionByName(string AName)
        {
            Transition result;
            int i;
            result = null;
            for (i = 0; i <= Count - 1; i++)
            {
                if (getItem(i).Name == AName)
                {
                    result = getItem(i);
                    break;
                }
            }
            return result;
        }
        private BitArray getUsedTransitionIds()
        {
            var res = new BitArray(1000, false);
            foreach (Transition transition in this)
            {
                res[0] = true;
                res[transition.TransitionId] = true;
            }

            return res;
        }

        public int GetNewAvailableTransitionId()
        {
            BitArray res = getUsedTransitionIds();

            int w = 1;
            while (res[w])
            {
                w++;
            }
            return w;
        }

        internal bool TransitionIdExists(int actionID, SFCAction ignoreElem)
        {
            return getUsedTransitionIds()[actionID];
        }
    }
}
