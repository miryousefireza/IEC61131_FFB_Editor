using System;
using System.Collections;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class SetElemCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public SetElemDescriptor this[int pBitIndex]
        {
            get
            {
                foreach (SetElemDescriptor elemDescriptor in this)
                    if (elemDescriptor.Value == pBitIndex)
                        return elemDescriptor;
                if (Count > 0)
                    return (SetElemDescriptor) List[0];
                return null;
            }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public SetElemDescriptor this[string name]
        {
            get
            {
                foreach (SetElemDescriptor elemDescriptor in this)
                    if (elemDescriptor.Title.ToUpper().Trim() == name.ToUpper().Trim())
                        return elemDescriptor;
                return null;
            }
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int Add(SetElemDescriptor variable)
        {
            return (List.Add(variable));
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int IndexOf(SetElemDescriptor variable)
        {
            return (List.IndexOf(variable));
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="Title"></param>
        /// <returns></returns>
        public int IndexOf(string Title)
        {
            for (int i = 0; i <= List.Count - 1; i++)
                if (((SetElemDescriptor) List[i]).Title != null &&
                    ((SetElemDescriptor) List[i]).Title.Trim().ToUpper() == Title.Trim().ToUpper())
                    return i;
            return -1;
        }

        /// <summary>
        /// Inserts an element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="enumElemDescriptor"></param>
        public void Insert(int index, SetElemDescriptor enumElemDescriptor)
        {
            List.Insert(index, enumElemDescriptor);
        }

        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        /// <param name="enumElemDescriptor"></param>
        public void Remove(SetElemDescriptor enumElemDescriptor)
        {
            List.Remove(enumElemDescriptor);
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

        public SetElemCollection Clone()
        {
            SetElemCollection result = new SetElemCollection();
            foreach (SetElemDescriptor enumElemDescriptor in this)
            {
                result.Add(enumElemDescriptor);
            }
            return result;
        }
    }
}