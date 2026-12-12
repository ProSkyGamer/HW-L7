#region

using System.Collections.Generic;

#endregion

namespace Runtime.Utility.StateMachine
{
    public abstract class ParallelState<TState> : State where TState : class, IState
    {
        private readonly List<TState> _states;

        protected IReadOnlyList<TState> States => _states;

        public ParallelState(params TState[] states)
        {
            _states = new List<TState>(states);
        }

        public override void Enter()
        {
            base.Enter();

            foreach (TState state in _states)
            {
                state.Enter();
            }
        }

        public override void Exit()
        {
            base.Exit();

            foreach (TState state in _states)
            {
                state.Exit();
            }
        }
    }
}