#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Utility.StateMachine
{
    public class State : IState
    {
        private readonly ReactiveEvent _entered = new();
        private readonly ReactiveEvent _exited = new();

        public IReadonlyEvent Entered => _entered;
        public IReadonlyEvent Exited => _exited;

        public virtual void Enter()
        {
            _entered?.Invoke();
        }

        public virtual void Exit()
        {
            _exited?.Invoke();
        }
    }
}