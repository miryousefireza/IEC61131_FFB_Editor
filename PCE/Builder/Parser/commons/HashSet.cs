using System;
using System.Collections;
using DXS.PCE.Builder.Parser.commons;

namespace DXS.PCE.Builder.Parser.commons
{
    /// <summary>
    /// Implements a set using a hastable. It is therefore fast even
    /// when having large collections.
    /// </summary>
    public class HashSet : AbstractSet, ISet
    {
        private IDictionary map;

        public HashSet() : base(new Hashtable())
        {
            map = (Hashtable) collection;
        }

        public override void Add(Object obj)
        {
            map.Add(obj, null);
        }

        public override void Clear()
        {
            map.Clear();
        }

        public override bool Contains(Object obj)
        {
            return map.Contains(obj);
        }

        public override void Remove(Object obj)
        {
            map.Remove(obj);
        }
    }
}