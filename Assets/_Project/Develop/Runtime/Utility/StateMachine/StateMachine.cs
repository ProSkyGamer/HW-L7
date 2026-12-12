#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Utility.StateMachine
{
    public abstract class StateMachine<TState> : State, IUpdatableState, IDisposable where TState : class, IState
    {
        private readonly List<StateNode<TState>> _states = new();
        private StateNode<TState> _currentState;

        private bool _isRunning;

        private readonly List<IDisposable> _disposables;

        protected TState CurrentState => _currentState.State;

        public StateMachine(List<IDisposable> disposables)
        {
            _disposables = disposables;
        }

        public void AddState(TState state)
        {
            _states.Add(new StateNode<TState>(state));
        }

        public void AddTransition(TState fromState, TState toState, ICondition condition)
        {
            StateNode<TState> from = _states.First(stateNode => stateNode.State == fromState);
            StateNode<TState> to = _states.First(stateNode => stateNode.State == toState);

            from.AddTransition(new StateTransition<TState>(to, condition));
        }

        public override void Enter()
        {
            base.Enter();

            if (_currentState == null)
                SwitchState(_states[0]);
            else
                _currentState.State.Enter();

            _isRunning = true;
        }

        public override void Exit()
        {
            base.Exit();

            _currentState?.State.Exit();

            _isRunning = false;
        }

        private void SwitchState(StateNode<TState> state)
        {
            _currentState?.State.Exit();

            _currentState = state;

            _currentState.State.Enter();
        }

        public void Update(float deltaTime)
        {
            if (_isRunning == false)
                return;

            foreach (StateTransition<TState> stateTransition in _currentState.Transitions)
            {
                if (stateTransition.Condition.Evaluate())
                {
                    SwitchState(stateTransition.ToState);

                    break;
                }
            }

            UpdateInternal(deltaTime);
        }

        protected virtual void UpdateInternal(float deltaTime) { }

        public void Dispose()
        {
            _isRunning = false;

            _currentState?.State.Exit();

            foreach (StateNode<TState> stateNode in _states)
            {
                if (stateNode.State is IDisposable disposable)
                    disposable.Dispose();
            }

            _states.Clear();

            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }

            _disposables.Clear();
        }
    }
}