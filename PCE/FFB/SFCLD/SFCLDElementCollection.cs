using System;
using System.Collections;

namespace DXS.PCE.FFB.SFCLD
{
    /// <summary>
    /// Summary description for SFCLDElementCollection.
    /// </summary>
    [Serializable]
    public class SFCLDElementCollection : CollectionBase
    {
        /// <summary>
        /// Indexer
        /// </summary>
        public SFCLDElement this[int index]
        {
            get
            {
                if (List.Count == 0 || index < 0 || index >= List.Count)
                    return null;

                return ((SFCLDElement) List[index]);
            }
            set { List[index] = value; }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public SFCLDElement this[SFCLDElement elem]
        {
            get
            {
                int index = IndexOf(elem);
                return (index == -1) ? null : ((SFCLDElement) List[index]);
            }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public SFCLDElement this[string elemName]
        {
            get
            {
                foreach (SFCLDElement element in List)
                    if (element.Name.ToUpper() == elemName.ToUpper())
                        return element;
                return null;
            }
        }

        /// <summary>
        /// Add SFCLDElementBase to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int Add(SFCLDElement value)
        {
            if (IndexOf(value) == -1)
                return (List.Add(value));

            return -1;
        }

        /// <summary>
        /// Add SFCLDElementBases to collection
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public void Add(SFCLDElementCollection value)
        {
            foreach (SFCLDElement dt in value)
                if (Add(dt) == -1)
                    return;
        }

        /// <summary>
        /// Returns the index of a given SFCLDElementBase
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public int IndexOf(SFCLDElement value)
        {
            return (List.IndexOf(value));
        }

        /// <summary>
        /// Adds a SFCLDElementBase to collection
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public void Insert(int index, SFCLDElement value)
        {
            try
            {
                List.Insert(index, value);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError("SFCLDElementCollection:Insert",e);
            }
        }

        /// <summary>
        /// Removes a SFCLDElementBase from collection
        /// </summary>
        /// <param name="value"></param>
        public void Remove(SFCLDElement value)
        {
            if(List.Contains(value))
                List.Remove(value);
        }

        /// <summary>
        /// Returns that whether a given SFCLDElementBase is in collection or not
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool Contains(SFCLDElement value)
        {
            // If value is not of type SFCLDElementBase, this will return false.
            return (List.Contains(value));
        }

        public bool ElementExitsRecuresively(SFCLDElement elem)
        {
            foreach (SFCLDElement se in this)
            {
                if (se.SubElements.ElementExitsRecuresively(elem) || se.Equals(elem))
                    return true;
            }
            return false;
        }
    }
}