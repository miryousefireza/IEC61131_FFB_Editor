using System;
using System.Collections;
using System.Windows.Forms;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Collection of StructValueItem
    /// </summary>
    [Serializable]
    public class StructValueItemCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public StructValueItem this[int index]
        {
            get { return ((StructValueItem) List[index]); }
            set { List[index] = value; }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public StructValueItem this[string pFieldName]
        {
            get
            {
                var toUpperFieldName = pFieldName.Trim().ToUpper();
                foreach (StructValueItem structValueItem in this)
                    if (structValueItem.FieldName.Trim().ToUpper() == toUpperFieldName)
                        return structValueItem;
                return null;
            }
        }

        public void SetValue(string subfieldName, Value value)
        {
            foreach (StructValueItem item in this)
            {
                if (item.FieldName != null && item.FieldName.Equals(subfieldName))
                    item.Value = value;
            }
        }

        /// <summary>
        /// Add element
        /// </summary>
        /// <param name="structValueItem"></param>
        /// <returns></returns>
        public int Add(StructValueItem structValueItem)
        {
//            Commented By Behrad
            if (this[structValueItem.FieldName] != null)
                Main.Migrate.MainManager.WriteError("structValueItem  " + structValueItem.FieldName + " already exists");
            return (List.Add(structValueItem));
        }

        /// <summary>
        /// Returns the index of an element
        /// </summary>
        /// <param name="structValueItem"></param>
        /// <returns></returns>
        public int IndexOf(StructValueItem structValueItem)
        {
            return (List.IndexOf(structValueItem));
        }

        /// <summary>
        /// Insert element
        /// </summary>
        /// <param name="index"></param>
        /// <param name="structValueItem"></param>
        public void Insert(int index, StructValueItem structValueItem)
        {
            List.Insert(index, structValueItem);
        }

        /// <summary>
        /// Remove element
        /// </summary>
        /// <param name="structValueItem"></param>
        public void Remove(StructValueItem structValueItem)
        {
            List.Remove(structValueItem);
        }

        /// <summary>
        /// Returns that whether contains element or not
        /// </summary>
        /// <param name="structValueItem"></param>
        /// <returns></returns>
        public bool Contains(StructValueItem structValueItem)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(structValueItem));
        }

        public StructValueItemCollection Clone()
        {
            var res = new StructValueItemCollection();
            foreach (StructValueItem item in this)
            {
                try
                {
                    res.Add(item.Clone());
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError(e);
                }
            }
            return res;
        }

        public override string ToString()
        {
            string res = "[";
            foreach (StructValueItem svi in this)
                res += svi.ToString();
            res += "]";
            return res;
        }
    }
}