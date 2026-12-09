using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.structure
{
    /// <summary>
    /// The CGTStructure contains the header and records that are in the
    /// compiled grammar table.
    /// </summary>
    public class CGTStructure
    {
        private string header;
        private RecordCollection records;

        public CGTStructure(string header, RecordCollection records)
        {
            this.header = header;
            this.records = records;
        }

        public string Header
        {
            get { return header; }
        }

        public RecordCollection Records
        {
            get { return records; }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return header.ToString() + "\n" + records.ToString();
        }
    }
}