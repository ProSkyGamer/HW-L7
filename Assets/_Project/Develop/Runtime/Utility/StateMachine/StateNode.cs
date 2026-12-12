#region

using System.Collections.Generic;

#endregion

namespace Runtime.Utility.StateMachine
{
    public class StateNode<TState> where TState : class, IState
    {
        private readonly List<StateTransition<TState>> _transitions = new();

        public TState State { get; }
        public IReadOnlyList<StateTransition<TState>> Transitions => _transitions;

        public StateNode(TState state)
        {
            State = state;
        }

        public void AddTransition(StateTransition<TState> transition)
        {
            _transitions.Add(transition);
        }
    }
}