using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The CharacterSetRecord is a record that defines a character set.
    /// </summary>
    public class CharacterSetRecord
    {
        private string characters;
        private int index;

        public CharacterSetRecord(Record record)
        {
            if (record.Entries.Count != 3)
                throw new CGTContentException("Invalid number of entries for character set");
            byte header = record.Entries[0].ToByteValue();
            if (header != 67) //'C'
                throw new CGTContentException("Invalid character set header");
            index = record.Entries[1].ToIntValue();
            characters = record.Entries[2].ToStringValue();
        }

        public int Index
        {
            get { return index; }
        }

        public string Characters
        {
            get { return characters; }
        }
    }
}