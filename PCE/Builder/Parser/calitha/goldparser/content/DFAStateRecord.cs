using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The DFAStateRecord is a record that defines a DFA state.
    /// </summary>
    public class DFAStateRecord
    {
        private int acceptIndex;
        private bool acceptState;
        private EdgeSubRecordCollection edgeSubRecords;
        private int index;

        public DFAStateRecord(Record record)
        {
            if (record.Entries.Count < 5)
                throw new CGTContentException("Invalid number of entries for DFA state");
            byte header = record.Entries[0].ToByteValue();
            if (header != 68) //'D'
                throw new CGTContentException("Invalid DFA state header");
            index = record.Entries[1].ToIntValue();
            acceptState = record.Entries[2].ToBoolValue();
            acceptIndex = record.Entries[3].ToIntValue();
            //skip empty reserved entry
            edgeSubRecords = new EdgeSubRecordCollection(record, 5);
        }

        public int Index
        {
            get { return index; }
        }

        public bool AcceptState
        {
            get { return acceptState; }
        }

        public int AcceptIndex
        {
            get { return acceptIndex; }
        }

        public EdgeSubRecordCollection EdgeSubRecords
        {
            get { return edgeSubRecords; }
        }
    }
}