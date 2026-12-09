using System;
using System.Collections;
using DXS.PCE.DataTypes;

namespace DXS.Components.DataTypes
{
    /// <summary>
    /// Collection of "EnumElement"
    /// </summary>
    [Serializable]
    public class EnumElementCollection : CollectionBase
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="enumElement"></param>
        public EnumElementCollection(EnumElement enumElement) : base()
        {
            Add(enumElement);
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public EnumElement this[int index]
        {
            get { return ((EnumElement) List[index]); }
            set { List[index] = value; }
        }

        /// <summary>
        /// Add Enumerated Element
        /// </summary>
        /// <param name="enumElement"></param>
        /// <returns></returns>
        public int Add(EnumElement enumElement)
        {
            return (List.Add(enumElement));
        }

        /// <summary>
        /// Returns the Index of Enumerated element
        /// </summary>
        /// <param name="enumElement"></param>
        /// <returns></returns>
        public int IndexOf(EnumElement enumElement)
        {
            return (List.IndexOf(enumElement));
        }

        /// <summary>
        /// Insert Enumerated element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="enumElement"></param>
        public void Insert(int index, EnumElement enumElement)
        {
            List.Insert(index, enumElement);
        }

        /// <summary>
        /// Remove Enumerated element
        /// </summary>
        /// <param name="enumElement"></param>
        public void Remove(EnumElement enumElement)
        {
            List.Remove(enumElement);
        }

        /// <summary>
        /// Returns that whether contains Enumerated element
        /// </summary>
        /// <param name="enumElement"></param>
        /// <returns></returns>
        public bool Contains(EnumElement enumElement)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(enumElement));
        }

        /// <summary>
        /// Checking for similarity with another EnumElementCollection 
        /// </summary>
        /// <param name="enumElement2"></param>
        /// <returns></returns>
        public bool IsSimilarWith(EnumElementCollection enumElement2)
        {
            if (Count != enumElement2.Count)
                return false;
            for (int i = 0; i <= Count; i++)
            {
                if (!(this[i].IsSimilarWith(enumElement2[i])))
                    return false;
            }
            return true;
        }
    }
}