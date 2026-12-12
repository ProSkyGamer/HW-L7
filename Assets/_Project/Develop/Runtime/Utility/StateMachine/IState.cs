#region

using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Utility.StateMachine
{
    public interface IState
    {
        public IReadonlyEvent Entered { get; }
        public IReadonlyEvent Exited { get; }

        public void Enter();
        public void Exit();
    }
}