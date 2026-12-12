#region

using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class EmptyState : State, IUpdatableState
    {
        public void Update(float deltaTime)
        {
        }
    }
}