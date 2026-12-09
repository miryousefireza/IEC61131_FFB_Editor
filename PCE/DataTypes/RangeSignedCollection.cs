using System;
using System.Collections;
using System.Collections.Generic;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents collection of Signed Ranges
    /// </summary>
    [Serializable]
    public class RangeSignedCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public RangeSigned this[int index]
        {
            get { return ((RangeSigned)List[index]); }
            set { List[index] = value; }
        }

        public int ElementCount
        {
            get { return getElementCount(); }
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Add(RangeSigned value)
        {
            return (List.Add(value));
        }

        /// <summary>
        /// Returns the index of a given element
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(RangeSigned value)
        {
            return (List.IndexOf(value));
        }

        /// <summary>
        /// Insert element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void Insert(int index, RangeSigned value)
        {
            List.Insert(index, value);
        }

        /// <summary>
        /// Remove element
        /// </summary>
        /// <param name="value"></param>
        public void Remove(RangeSigned value)
        {
            List.Remove(value);
        }

        /// <summary>
        /// Returns that whether it contains a element or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(RangeSigned value)
        {
            // If value is not of type RangeSigned, this will return false.
            return (List.Contains(value));
        }

        /// <summary>
        /// Checking for similarity with other RangeSignedCollection
        /// </summary>
        /// <param name="rangeSignedCollection2"></param>
        /// <returns></returns>
        public bool IsSimilarWith(RangeSignedCollection rangeSignedCollection2)
        {
            if (Count != rangeSignedCollection2.Count)
                return false;
            for (int i = 0; i <= Count - 1; i++)
                if (!this[i].Equals(rangeSignedCollection2[i]))
                    return false;
            return true;
        }

        private int getElementCount()
        {
            int result = 0;
            foreach (RangeSigned rangeSigned in this)
                result += rangeSigned.ElementCount;
            return result;
        }

        public string getCode()
        {
            string result = "";
            //foreach (RangeSigned rang in this)
            //{
            //    if (result!="")
            //        result += rang.get
            //    }
            return result;
        }
        public List<int> FlatElements
        {
            get
            {
                var res = new List<int>();
                foreach (RangeSigned rangeSigned in this)
                {
                    res.AddRange(rangeSigned.Elements);
                }
                return res;

            }
        }
    }

}