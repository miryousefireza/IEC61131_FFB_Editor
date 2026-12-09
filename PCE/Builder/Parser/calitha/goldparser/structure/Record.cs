using System.Collections;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.structure
{
    /// <summary>
    /// RecordCollection is a type-safe list for Record items.
    /// </summary>
    public class RecordCollection : IEnumerable
    {
        private IList list;

        public RecordCollection()
        {
            list = new ArrayList();
        }

        public Record this[int index]
        {
            get { return Get(index); }
        }

        public int Count
        {
            get { return list.Count; }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        public int Add(Record record)
        {
            return list.Add(record);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();
            str.Append("Records:\n");
            foreach (Record record in this)
            {
                str.Append("***START RECORD***\n");
                str.Append(record.ToString());
                str.Append("***END RECORD***\n");
            }
            return str.ToString();
        }

        public Record Get(int index)
        {
            if (index < 0 || index >= list.Count)
                return null;
            else
                return list[index] as Record;
        }
    }

    /// <summary>
    /// The Record is part of the compiled grammar table that contains one or more entries.
    /// </summary>
    public class Record
    {
        private EntryCollection entries;

        public Record()
        {
            entries = new EntryCollection();
        }

        public EntryCollection Entries
        {
            get { return entries; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return entries.ToString();
        }
    }
}