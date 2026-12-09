using System.Collections;
using DXS.PCE.DataTypes;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for TFunctionCollection.
    /// </summary>
    public class TFunctionCollection : IEnumerable
    {
        private POUCollection pouCollection;

        public TFunctionCollection(POUCollection ppouCollection)
        {
            pouCollection = ppouCollection;
        }

        public POUCollection PouCollection
        {
            get { return pouCollection; }
        }

        public PouBase this[string Name]
        {
            get
            {
                if (pouCollection[Name] != null && pouCollection[Name].PouType == PouType.Function)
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
            get { return (pouCollection[index]); }
            set { pouCollection[index] = value; }
        }

        public int Count
        {
            get { return pouCollection.Count; }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return (new FunctionCollectionEnumerator(this));
        }

        #endregion

        /// <summary>
        /// Add POU to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Add(PouBase value)
        {
            if (IndexOf(value.Name) == -1)
                return (pouCollection.Add(value));

            return -1;
        }

        /// <summary>
        /// Add POU to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
//		public int Add( TFunctionCollection value )  
//		{
//			foreach(POU func in value )
//				if (Add(func)==-1)
//					return -1;
//			return 0;
//		}
        /// <summary>
        /// Returns the index of a given POU
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(PouBase value)
        {
            return (pouCollection.IndexOf(value));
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
            foreach (PouBase functionProperty in pouCollection)
            {
                if (functionProperty.PouType == PouType.Function)
                {
                    PouBase fbProperty = functionProperty;
                    if (fbProperty.Name == name)
                        return index;
                }
                index ++;
            }
            return -1;
        }

        /// <summary>
        /// Adds a POU to collection
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
//        public void Insert(int index, PouBase value)
//        {
//            pouCollection.Insert(index, value);
//        }

        /// <summary>
        /// Removes a POU from collection
        /// </summary>
        /// <param name="value"></param>
        public void Remove(PouBase value)
        {
            pouCollection.Remove(value);
        }

        /// <summary>
        /// Returns that whether a given POU is in collection or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(PouBase value)
        {
            // If value is not of type POU, this will return false.
            return (pouCollection.Contains(value));
        }
    }

    public class FunctionCollectionEnumerator : IEnumerator
    {
        private TFunctionCollection functionPropertyCollection;
        private int index;

        internal FunctionCollectionEnumerator(TFunctionCollection pfbPropertyCollection)
        {
            functionPropertyCollection = pfbPropertyCollection;
            Reset();
        }

        #region IEnumerator Members

        public void Reset()
        {
            index = -1;
        }

        public object Current
        {
            get { return (functionPropertyCollection[index]); }
        }

        public bool MoveNext()
        {
            ++index;
            while ((index < functionPropertyCollection.Count) &&
                   !(functionPropertyCollection.PouCollection[index].PouType == PouType.Function))
                index++;
            if (index >= functionPropertyCollection.Count)
                return (false);
            else
            {
                return (true);
            }
        }

        #endregion
    }
}