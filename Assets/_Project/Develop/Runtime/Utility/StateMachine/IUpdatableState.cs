namespace Runtime.Utility.StateMachine
{
    public interface IUpdatableState : IState
    {
        public void Update(float deltaTime);
    }
}