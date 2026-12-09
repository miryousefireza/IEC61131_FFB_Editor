using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// ActionSubRecordCollection contains parts a record that define the actions in a LALR state.
    /// </summary>
    public class ActionSubRecordCollection : IEnumerable
    {
        private IList list;

        public ActionSubRecordCollection(Record record, int start)
        {
            list = new ArrayList();
            if ((record.Entries.Count - start)%4 != 0)
                throw new CGTContentException("Invalid number of entries for actions in LALR state");
            for (int i = start; i < record.Entries.Count; i = i + 4)
            {
                ActionSubRecord actionRecord = new ActionSubRecord(record.Entries[i],
                                                                   record.Entries[i + 1],
                                                                   record.Entries[i + 2]);
                list.Add(actionRecord);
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
    /// The ActionSubRecord is a part of a record that define action in a LALR state.
    /// </summary>
    public class ActionSubRecord
    {
        protected int action;
        protected int symbolIndex;
        protected int target;

        public ActionSubRecord(Entry symbolEntry, Entry actionEntry, Entry targetEntry)
        {
            symbolIndex = symbolEntry.ToIntValue();
            action = actionEntry.ToIntValue();
            target = targetEntry.ToIntValue();
        }

        public int SymbolIndex
        {
            get { return symbolIndex; }
        }

        public int Action
        {
            get { return action; }
        }

        public int Target
        {
            get { return target; }
        }
    }
}