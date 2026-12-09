using DXS.PCE.Builder.Parser.calitha.goldparser.dfa;

namespace DXS.PCE.Builder.Parser.calitha.goldparser.dfa
{
    /// <summary>
    /// The interface for the Deterministic Finite Automata
    /// </summary>
    public interface IDFA
    {
        /// <summary>
        /// The current state in the DFA.
        /// </summary>
        State CurrentState { get; }

        /// <summary>
        /// Sets the DFA back to the starting state, so it can be used to get a new token.
        /// </summary>
        void Reset();

        /// <summary>
        /// Goto the next state depending on an input character.
        /// </summary>
        /// <param name="ch">The character that determines what state to go to next.</param>
        /// <returns>The new current state.</returns>
        State GotoNext(char ch);
    }

    /// <summary>
    /// Implementation of a Deterministic Finite Automata.
    /// </summary>
    public class DFA : IDFA
    {
        private State currentState;
        private State startState;
        private StateCollection states;

        /// <summary>
        /// Creates a new DFA.
        /// </summary>
        /// <param name="states">The states that are part of the DFA.</param>
        /// <param name="startState">The starting state</param>
        public DFA(StateCollection states, State startState)
        {
            this.states = states;
            this.startState = startState;
            currentState = startState;
        }

        #region IDFA Members

        /// <summary>
        /// Sets the DFA back to the starting state, so it can be used to get a new token.
        /// </summary>
        public void Reset()
        {
            currentState = startState;
        }

        /// <summary>
        /// Goto the next state depending on an input character.
        /// </summary>
        /// <param name="ch">The character that determines what state to go to next.</param>
        /// <returns>The new current state.</returns>
        public State GotoNext(char ch)
        {
            Transition transition = GetValidTransition(ch);
            if (transition != null)
            {
                currentState = transition.Target;
                return currentState;
            }
            else
                return null;
        }

        /// <summary>
        /// The current state in the DFA.
        /// </summary>
        public State CurrentState
        {
            get { return currentState; }
        }

        #endregion

        private Transition GetValidTransition(char ch)
        {
            foreach (Transition transition in currentState.Transitions)
            {
                if (transition.CharSet.Contains(ch))
                {
                    return transition;
                }
            }
            return null;
        }
    }
}