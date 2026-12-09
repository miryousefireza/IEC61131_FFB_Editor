using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The TableCounts contain how many record there are for symbols, character sets,
    /// rules, DFA states and LALR states.
    /// </summary>
    public class TableCounts
    {
        private int characterSetTable;
        private int dfaTable;
        private int lalrTable;
        private int ruleTable;
        private int symbolTable;

        public TableCounts(Record record)
        {
            if (record.Entries.Count != 6)
                throw new CGTContentException("Invalid number of entries for table counts");
            byte header = record.Entries[0].ToByteValue();
            if (header != 84) //'T'
                throw new CGTContentException("Invalid table counts header");
            symbolTable = record.Entries[1].ToIntValue();
            characterSetTable = record.Entries[2].ToIntValue();
            ruleTable = record.Entries[3].ToIntValue();
            dfaTable = record.Entries[4].ToIntValue();
            lalrTable = record.Entries[5].ToIntValue();
        }

        public int SymbolTable
        {
            get { return symbolTable; }
        }

        public int CharacterSetTable
        {
            get { return characterSetTable; }
        }

        public int RuleTable
        {
            get { return ruleTable; }
        }

        public int DFATable
        {
            get { return dfaTable; }
        }

        public int LALRTable
        {
            get { return lalrTable; }
        }
    }
}