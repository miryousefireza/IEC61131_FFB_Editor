using System;
using System.IO;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.calitha.goldparser.dfa;
using DXS.PCE.Builder.Parser.calitha.goldparser.lalr;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;
using DXS.PCE.Builder.Parser.commons;
using DXS.PCE.VariableManagement;
using State=DXS.PCE.Builder.Parser.calitha.goldparser.dfa.State;
using StateCollection=DXS.PCE.Builder.Parser.calitha.goldparser.dfa.StateCollection;

namespace DXS.PCE.Builder.Parser.calitha.goldparser
{
    /// <summary>
    /// The CGTReader is for reading a Compiled Grammar Table file and parsing it so that
    /// a tokenizer and parser is created.
    /// </summary>
    public class CGTReader
    {
        private CGTContent content;
        private StateCollection dfaStates;
        private lalr.StateCollection parserStates;
        private RuleCollection rules;
        private Stream stream;
        private CGTStructure structure;
        private SymbolCollection symbols;

        /// <summary>
        /// Creates a new reader that will read a Compiler Grammar Table
        /// during creation. The reader can then create parsers or tokenizers
        /// of this CGT.
        /// </summary>
        /// <param name="stream">A stream that contains the CGT.</param>
        public CGTReader(Stream stream)
        {
            ReadFile(stream);
        }

        /// <summary>
        /// Creates a new reader that will read a Compiler Grammar Table
        /// during creation. The reader can then create parsers or tokenizers
        /// of this CGT.
        /// </summary>
        /// <param name="filename">File that contains the CGT</param>
        public CGTReader(String filename)
        {
            ReadFile(new FileStream(filename, FileMode.Open, FileAccess.Read));
        }

        /// <summary>
        /// The symbols that are used in the loaded grammar.
        /// </summary>
        public SymbolCollection Symbols
        {
            get { return symbols; }
        }

        /// <summary>
        /// The rules that are used in the loaded grammar.
        /// </summary>
        public RuleCollection Rules
        {
            get { return rules; }
        }

        private void Reset()
        {
            stream = null;
            structure = null;
            content = null;
            dfaStates = null;
            parserStates = null;
            symbols = null;
            rules = null;
        }

        /// <summary>
        /// Reads a CGT and creates all the objects needed to create
        /// a tokenizer and parser at a later time.
        /// </summary>
        /// <param name="stream">The CGT stream.</param>
        private void ReadFile(Stream stream)
        {
            try
            {
                Reset();
                this.stream = stream;
                CalithaBinReader reader = new CalithaBinReader(stream);
                string header;
                try
                {
                    header = reader.ReadUnicodeString();
                    if (! header.StartsWith("GOLD"))
                        throw new CGTStructureException("File header is invalid");
                }
                catch (EndOfStreamException e)
                {
                    throw new CGTStructureException("File header is invalid", e);
                }
                RecordCollection records = new RecordCollection();
                while (!(stream.Position == stream.Length))
                {
                    records.Add(ReadRecord(reader));
                }
                structure = new CGTStructure(header, records);
                content = new CGTContent(structure);
                dfaStates = CreateDFAStates(content);
                parserStates = CreateParserStates(content);
            }
            finally
            {
                stream.Close();
            }
        }

        /// <summary>
        /// Creates a new tokenizer. Useful if for some reason
        /// you don't want a full LALR parser, but are just interested in a tokenizer.
        /// </summary>
        /// <returns></returns>
        public StringTokenizer CreateNewTokenizer()
        {
            State startState = dfaStates[content.InitialStates.DFA];
            DFA dfa = new DFA(dfaStates, startState);
            return new StringTokenizer(dfa);
        }

        /// <summary>
        /// Creates a new LALR parser.
        /// </summary>
        /// <returns></returns>
        public LALRParser CreateNewParser(VariableManager pVariableManager)
        {
            lalr.State startState = parserStates[content.InitialStates.LALR];
            return new LALRParser(pVariableManager, CreateNewTokenizer(), startState);
        }

        private static SymbolCollection CreateSymbols(CGTContent content)
        {
            SymbolCollection symbols = new SymbolCollection();
            foreach (SymbolRecord symbolRecord in content.SymbolTable)
            {
                Symbol symbol = SymbolFactory.CreateSymbol(symbolRecord);
                symbols.Add(symbol);
            }
            return symbols;
        }

        private StateCollection CreateDFAStates(CGTContent content)
        {
            symbols = CreateSymbols(content);
            StateCollection states = new StateCollection();
            foreach (DFAStateRecord stateRecord in content.DFAStateTable)
            {
                State state;
                if (stateRecord.AcceptState)
                {
                    Symbol symbol = symbols[stateRecord.AcceptIndex];

                    state = new EndState(stateRecord.Index, (SymbolTerminal) symbol);
                    //todo: type checking (exception?)
                }
                else
                {
                    state = new State(stateRecord.Index);
                }
                states.Add(state);
            }

            foreach (DFAStateRecord stateRecord in content.DFAStateTable)
            {
                foreach (EdgeSubRecord edgeRecord in stateRecord.EdgeSubRecords)
                {
                    State source = states[stateRecord.Index];
                    State target = states[edgeRecord.TargetIndex];
                    CharacterSetRecord charsetRec = content.CharacterSetTable[edgeRecord.CharacterSetIndex];
                    Transition transition = new Transition(target, charsetRec.Characters);
                    source.Transitions.Add(transition);
                }
            }
            return states;
        }

        private RuleCollection CreateRules(CGTContent content)
        {
            RuleCollection rules = new RuleCollection();
            foreach (RuleRecord ruleRecord in content.RuleTable)
            {
                SymbolNonterminal lhs = symbols[ruleRecord.Nonterminal] as SymbolNonterminal;
                //todo: exception handling?
                Symbol[] rhs = new Symbol[ruleRecord.Symbols.Count];
                for (int i = 0; i < rhs.Length; i++)
                {
                    rhs[i] = symbols[ruleRecord.Symbols[i]];
                }

                Rule rule = new Rule(ruleRecord.Index, lhs, rhs);
                rules.Add(rule);
            }
            return rules;
        }

        private lalr.StateCollection CreateParserStates(CGTContent content)
        {
            rules = CreateRules(content);

            lalr.StateCollection states = new lalr.StateCollection();
            foreach (LALRStateRecord record in content.LALRStateTable)
            {
                lalr.State state = new lalr.State(record.Index);
                states.Add(state);
            }

            foreach (LALRStateRecord record in content.LALRStateTable)
            {
                lalr.State state = states[record.Index];
                foreach (ActionSubRecord subRecord in record.ActionSubRecords)
                {
                    DXS.PCE.Builder.Parser.calitha.goldparser.lalr.Action action =
                        ActionFactory.CreateAction(subRecord,
                                                   states,
                                                   symbols,
                                                   rules);
                    state.Actions.Add(action);
                }
            }
            return states;
        }

        private Record ReadRecord(CalithaBinReader reader)
        {
            Record record = new Record();
            byte entriesHeader = reader.ReadByte();
            if (entriesHeader != 77) // 'M'
            {
                throw new CGTStructureException("Invalid entries header at byte " + (stream.Position - 1));
            }
            ushort entriesCount = reader.ReadUInt16();

            for (int i = 0; i < entriesCount; i++)
            {
                record.Entries.Add(ReadEntry(reader));
            }
            return record;
        }

        private Entry ReadEntry(CalithaBinReader reader)
        {
            Entry entry = EntryFactory.CreateEntry(reader);
            if (entry == null)
                throw new CGTStructureException("Invalid entry type at byte " + (stream.Position - 1));
            return entry;
        }
    }
}