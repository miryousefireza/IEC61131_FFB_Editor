using System.Collections;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for POUCollection.
    /// </summary>
    public class TFBPropertyCollection : IEnumerable
    {
        private POUCollection pouCollection;

        public TFBPropertyCollection(POUCollection pPouCollection)
        {
            pouCollection = pPouCollection;
        }

        public POUCollection PouCollection
        {
            get { return pouCollection; }
            set { pouCollection = value; }
        }

        public PouBase this[int index]
        {
            get { return (pouCollection[index]); }
            set { pouCollection[index] = value; }
        }

        public PouBase this[string Name]
        {
            get
            {
                if (pouCollection[Name] != null && pouCollection[Name].PouType == PouType.FunctionBlock)
                    return pouCollection[Name];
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

        public int Count
        {
            get { return pouCollection.Count; }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return (new FBCollectionEnumerator(this));
        }

        #endregion


        /// <summary>
        /// Add POU to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Add(PouBase value)
        {
            if (pouCollection[value.Name] == null)
                return (pouCollection.Add(value));

            return -1;
        }

//		/// <summary>
//		/// Add POU to collection
//		/// </summary>
//		/// <param name="value"></param>
//		/// <returns></returns>
//		public int Add( POUCollection value )  
//		{
//			foreach(POU pou in value )
//				if (pou is POU)
//				{
//					POU fbProperty = (POU)pou;
//					if (Add(fbProperty)==-1)
//					return -1;}
//			return 0;
//		}
        /// <summary>
        /// Returns the index of a given POU
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
//		public int IndexOf( POU value )  
//		{
//			return( pouCollection.IndexOf( value ) );
//		}
//		/// <summary>
//		/// Returns the index of a given POU
//		/// </summary>
//		/// <param name="name"></param>
//		/// <returns></returns>
//		public int IndexOf (string name)
//		{
//			if ( name == null) return -1;
//
//			foreach (POU pou in pouCollection)
//			if (pou is POU)
//			{
//				POU fbProperty = (POU)pou;
//				if (fbProperty.Name == name)
//					return IndexOf(fbProperty);
//			}
//			return -1;
//		}
//		/// <summary>
//		/// Adds a POU to collection
//		/// </summary>
//		/// <param name="index"></param>
//		/// <param name="value"></param>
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

    public class FBCollectionEnumerator : IEnumerator
    {
        private TFBPropertyCollection fbPropertyCollection;
        private int index;

        internal FBCollectionEnumerator(TFBPropertyCollection pfbPropertyCollection)
        {
            fbPropertyCollection = pfbPropertyCollection;
            Reset();
        }

        #region IEnumerator Members

        public void Reset()
        {
            index = -1;
        }

        public object Current
        {
            get { return (fbPropertyCollection[index]); }
        }

        public bool MoveNext()
        {
            ++index;
            while ((index < fbPropertyCollection.Count) &&
                   !(fbPropertyCollection.PouCollection[index].PouType == PouType.FunctionBlock))
                index++;
            if (index >= fbPropertyCollection.Count)
                return (false);
            else
            {
                return (true);
            }
        }

        #endregion
    }
}