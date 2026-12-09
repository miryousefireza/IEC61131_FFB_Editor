using System.Collections;
using Symbol=DXS.PCE.Builder.Parser.calitha.goldparser.Symbol;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.lalr
{
    /// <summary>
    /// Type-safe list of Action items.
    /// </summary>
    public class ActionCollection : IEnumerable
    {
        private IDictionary table;

        public ActionCollection()
        {
            table = new Hashtable();
        }

        public Action this[Symbol symbol]
        {
            get { return Get(symbol); }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return table.Values.GetEnumerator();
        }

        #endregion

        public void Add(Action action)
        {
            table.Add(action.symbol, action);
        }

        public Action Get(Symbol symbol)
        {
            return table[symbol] as Action;
        }
    }

    /// <summary>
    /// Abstract action class. All actions in a LALR must be inherited from this class.
    /// </summary>
    public abstract class Action
    {
        internal Symbol symbol;
    }
}