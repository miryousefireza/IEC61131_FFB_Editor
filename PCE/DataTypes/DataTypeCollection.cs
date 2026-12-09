using System;
using System.Collections;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents collection of DataType
    /// </summary>
    [Serializable]
    public class DataTypeCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public DataType this[int index]
        {
            get { return ((DataType) List[index]); }
            set { List[index] = value; }
        }

        /// <summary>
        /// Add datatype to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Add(DataType value)
        {
            TypeManager.Instance.MustUpdateDataTypesDictionary = true;
            if (IndexOf(value.Name) == -1)
                return (List.Add(value));

            return -1;
        }

        /// <summary>
        /// Add datatypes to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public void Add(DataTypeCollection value)
        {
            TypeManager.Instance.MustUpdateDataTypesDictionary = true;
            foreach (DataType dt in value)
                if (Add(dt) == -1)
                    return;
        }

        /// <summary>
        /// Returns the index of a given DataType
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(DataType value)
        {
            return (List.IndexOf(value));
        }

        /// <summary>
        /// Returns the index of a given DataType
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public int IndexOf(string name)
        {
            if (name == null) return -1;

            foreach (DataType dataType in List)
            {
                if (dataType.Name == name)
                    return IndexOf(dataType);
            }
            return -1;
        }

        /// <summary>
        /// Adds a DataType to collection
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void Insert(int index, DataType value)
        {
            TypeManager.Instance.MustUpdateDataTypesDictionary = true;
            List.Insert(index, value);
        }

        /// <summary>
        /// Removes a dataType from collection
        /// </summary>
        /// <param name="value"></param>
        public void Remove(DataType value)
        {
            TypeManager.Instance.MustUpdateDataTypesDictionary = true;
            List.Remove(value);
        }

        /// <summary>
        /// Returns that whether a given dataType is in collection or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(DataType value)
        {
            // If value is not of type DataType, this will return false.
            return (List.Contains(value));
        }

        public override string ToString()
        {
            return this[0].getRefrenceCode();
        }
    }
}