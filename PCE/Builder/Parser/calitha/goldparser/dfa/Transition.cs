using System;
using System.Collections;
using DXS.PCE.Builder.Parser.commons;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.dfa
{
    /// <summary>
    /// A transition (edge) between DFA states. The source and target state can be the same.
    /// </summary>
    public class Transition
    {
        private ISet charset;
        private State target;

        /// <summary>
        /// Creates a new transition by specifying the target state and the criteria for
        /// taking a transition to another state. The source state does not need to be
        /// specified, because the state itself knows its transition.
        /// </summary>
        /// <param name="target">The target state.</param>
        /// <param name="characters">The character set criteria.</param>
        public Transition(State target, string characters)
        {
            this.target = target;
            if (characters.Length > 10)
                charset = new HashSet();
            else
                charset = new ArraySet();
            char[] ca = characters.ToCharArray();
            foreach (Char ch in ca)
            {
                charset.Add(ch);
            }
        }

        /// <summary>
        /// The target state.
        /// </summary>
        public State Target
        {
            get { return target; }
        }

        /// <summary>
        /// The criteria for going to the target state.
        /// </summary>
        public ISet CharSet
        {
            get { return charset; }
        }
    }

    /// <summary>
    /// A type-safe list of transitions.
    /// </summary>
    public class TransitionCollection : IEnumerable
    {
        private IList list;

        public TransitionCollection()
        {
            list = new ArrayList();
        }

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return list.GetEnumerator();
        }

        #endregion

        public int Add(Transition transition)
        {
            return list.Add(transition);
        }
    }
}