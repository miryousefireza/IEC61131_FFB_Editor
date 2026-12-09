using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// EdgeSubRecordCollection contains a part of a DFA state record.
    /// It defines the edges (transactions) between DFA states.
    /// </summary>
    public class EdgeSubRecordCollection : IEnumerable
    {
        private IList list;

        public EdgeSubRecordCollection(Record record, int start)
        {
            list = new ArrayList();
            if ((record.Entries.Count - start)%3 != 0)
                throw new CGTContentException("Invalid number of entries for edges in DFA state");
            for (int i = start; i < record.Entries.Count; i = i + 3)
            {
                EdgeSubRecord edgeRecord = new EdgeSubRecord(record.Entries[i], record.Entries[i + 1]);
                list.Add(edgeRecord);
            }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion
    }

    /// <summary>
    /// The EdgeSubRecord defines an edge (transaction) between DFA states.
    /// </summary>
    public class EdgeSubRecord
    {
        protected int characterSetIndex;
        protected int targetIndex;

        public EdgeSubRecord(Entry charSetEntry, Entry targetEntry)
        {
            characterSetIndex = charSetEntry.ToIntValue();
            targetIndex = targetEntry.ToIntValue();
        }

        public int CharacterSetIndex
        {
            get { return characterSetIndex; }
        }

        public int TargetIndex
        {
            get { return targetIndex; }
        }
    }
}