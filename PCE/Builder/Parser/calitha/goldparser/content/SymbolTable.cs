using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The SymbolTable contains a list of symbol records.
    /// </summary>
    public class SymbolTable : IEnumerable
    {
        private IList list;

        public SymbolTable(CGTStructure cgtStructure, int start, int count)
        {
            list = new ArrayList();
            for (int i = start; i < start + count; i++)
            {
                SymbolRecord symbol = new SymbolRecord(cgtStructure.Records[i]);
                list.Add(symbol);
            }
        }

        public SymbolRecord this[int index]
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

        public SymbolRecord Get(int index)
        {
            return list[index] as SymbolRecord;
        }
    }
}