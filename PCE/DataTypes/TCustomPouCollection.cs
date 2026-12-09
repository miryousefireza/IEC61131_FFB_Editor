using System.Collections;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.DataTypes
{
    public class TCustomPouCollection : IEnumerable
    {
        private POUCollection pouCollection;

        public TCustomPouCollection(POUCollection ppouCollection)
        {
            pouCollection = ppouCollection;
        }

        public PouBase this[string Name]
        {
            get
            {
                if (pouCollection[Name] != null && pouCollection[Name].Body != null)
                    return (pouCollection[Name]);
                else
                    return null;
            }
            set
            {
                if (pouCollection[Name] != null)
                    return;
                pouCollection[Name] = value;
            }
        }

        public PouBase this[int index]
        {
            get { return (getCustomPouList()[index]); }
            set { getCustomPouList()[index] = value; }
        }

        public int Count
        {
            get { return getCustomPouList().Count; }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return (getCustomPouList().GetEnumerator());
        }

        #endregion

        public List<PouBase> getCustomPouList()
        {
            List<PouBase> res = new List<PouBase>();
            foreach (PouBase pou in pouCollection)
                if (pou.Body != null)
                    res.Add(pou);
            return res;
        }

        /// <summary>
        /// Returns the index of a given POU
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public int IndexOf(string name)
        {
            if (name == null) return -1;

            int index = 0;
            foreach (PouBase pou in pouCollection)
            {
                if (pou.Body != null)
                {
                    if (pou.Name == name)
                        return index;
                }
                index++;
            }
            return -1;
        }

        /// <summary>
        /// Returns that whether a given POU is in collection or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(PouBase value)
        {
            // If value is not of type POU, this will return false.
            return (getCustomPouList().Contains(value));
        }

        internal PouBase FindCustomPOU(string text)
        {
            if (pouCollection == null) return null;

            foreach (PouBase pou in getCustomPouList())
                if (pou.Name == text)
                    return pou;

            //Editor not found
            return null;
        }
    }
}