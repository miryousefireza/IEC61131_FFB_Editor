using System;
using System.Collections;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents Collection of ArrayValueItem
    /// </summary>
    [Serializable]
    public class ArrayValueCollection : CollectionBase
    {
        public ArrayValueItem this[int index]
        {
            get { return ((ArrayValueItem) List[index]); }
            set { List[index] = value; }
        }

        public int Add(ArrayValueItem arrayValueItem)
        {
            return (List.Add(arrayValueItem));
        }

        public int IndexOf(ArrayValueItem arrayValueItem)
        {
            return (List.IndexOf(arrayValueItem));
        }

        public void Insert(int index, ArrayValueItem arrayValueItem)
        {
            List.Insert(index, arrayValueItem);
        }

        public void Remove(ArrayValueItem arrayValueItem)
        {
            List.Remove(arrayValueItem);
        }

        public bool Contains(ArrayValueItem arrayValueItem)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(arrayValueItem));
        }

        public ArrayValueCollection Clone()
        {
            var res = new ArrayValueCollection();
            foreach (ArrayValueItem item in this)
                res.Add(item.Clone());
            return res;
        }

        public override string ToString()
        {
            string res = "";
            foreach (ArrayValueItem item in this)
                if (res == "")
                    res = item.ToString();
                else
                    res += ", " + item;
            return res;
        }
    }
}