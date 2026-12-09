using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.content;
using DXS.PCE.Builder.Parser.calitha.goldparser.structure;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.content
{
    /// <summary>
    /// The RuleTable contains a list of rules.
    /// </summary>
    public class RuleTable : IEnumerable
    {
        private IList list;

        public RuleTable(CGTStructure structure, int start, int count)
        {
            list = new ArrayList();
            for (int i = start; i < start + count; i++)
            {
                RuleRecord ruleRecord = new RuleRecord(structure.Records[i]);
                list.Add(ruleRecord);
            }
        }

        public RuleRecord this[int index]
        {
            get { return Get(index); }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        public RuleRecord Get(int index)
        {
            return list[index] as RuleRecord;
        }
    }
}