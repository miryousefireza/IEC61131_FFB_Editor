using System.Collections;
using DXS.PCE.Builder.Parser.calitha.goldparser.lalr;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.lalr
{
    /// <summary>
    /// State is a LALR state.
    /// </summary>
    public class State
    {
        private ActionCollection actions;
        private int id;

        /// <summary>
        /// Creates a new LALR state.
        /// </summary>
        /// <param name="id">The id of the state.</param>
        public State(int id)
        {
            this.id = id;
            actions = new ActionCollection();
        }

        /// <summary>
        /// ActionId of the state.
        /// </summary>
        public int Id
        {
            get { return id; }
        }

        /// <summary>
        /// Actions in this state. An action will be done depending on the
        /// symbol of the token.
        /// </summary>
        public ActionCollection Actions
        {
            get { return actions; }
        }
    }

    /// <summary>
    /// Type-safe list of LALR states.
    /// </summary>
    public class StateCollection : IEnumerable
    {
        private IList list;

        public StateCollection()
        {
            list = new ArrayList();
        }

        public State this[int index]
        {
            get { return Get(index); }
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        public void Add(State state)
        {
            list.Add(state);
        }

        public State Get(int index)
        {
            return list[index] as State;
        }
    }
}