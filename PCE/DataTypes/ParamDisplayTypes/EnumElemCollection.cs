using System;
using System.Collections;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class EnumElemCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public string this[int pvalue]
        {
            get
            {
                foreach (EnumElemDescriptor elemDescriptor in this)
                    if (elemDescriptor.Value == pvalue)
                        return elemDescriptor.Title;
                return DefualtValue;
            }
        }

        private string defualtValue="";

        public string DefualtValue
        {
            get { return defualtValue; }
            set { defualtValue = value; }
        }
        /// <summary>
        /// Indexer
        /// </summary>
        public EnumElemDescriptor this[string title]
        {
            get
            {
                foreach (EnumElemDescriptor elemDescriptor in this)
                    try
                    {
                        if (elemDescriptor.Title.ToUpper().Trim() == title.ToUpper().Trim())
                            return elemDescriptor;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                return null;
            }
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int Add(EnumElemDescriptor variable)
        {
            return (List.Add(variable));
        }

        /// <summary>
        /// Returns the index of a Variable
        /// </summary>
        /// <param name="variable"></param>
        /// <returns></returns>
        public int IndexOf(EnumElemDescriptor variable)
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
                if (((EnumElemDescriptor) List[i]).Title != null &&
                    ((EnumElemDescriptor) List[i]).Title.Trim().ToUpper() == Title.Trim().ToUpper())
                    return i;
            return -1;
        }

        /// <summary>
        /// Inserts an element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="enumElemDescriptor"></param>
        public void Insert(int index, EnumElemDescriptor enumElemDescriptor)
        {
            List.Insert(index, enumElemDescriptor);
        }

        /// <summary>
        /// Removes a Variable from list
        /// </summary>
        /// <param name="enumElemDescriptor"></param>
        public void Remove(EnumElemDescriptor enumElemDescriptor)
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

        public EnumElemCollection Clone()
        {
            var result = new EnumElemCollection();
            foreach (EnumElemDescriptor enumElemDescriptor in this)
            {
                result.Add(enumElemDescriptor);
            }
            return result;
        }
    }
}