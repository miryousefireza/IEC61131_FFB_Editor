using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The DFAStateTable contains a list of DFA state records.
    /// </summary>
    public class DFAStateTable : IEnumerable
    {
        private IList list;

        public DFAStateTable(CGTStructure structure, int start, int count)
        {
            list = new ArrayList();
            for (int i = start; i < start + count; i++)
            {
                DFAStateRecord dfaState = new DFAStateRecord(structure.Records[i]);
                list.Add(dfaState);
            }
        }

        public DFAStateRecord this[int index]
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

        public DFAStateRecord Get(int index)
        {
            return list[index] as DFAStateRecord;
        }
    }
}