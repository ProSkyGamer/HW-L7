#region

using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class AIParallelState : ParallelState<IUpdatableState>, IUpdatableState
    {
        public AIParallelState(params IUpdatableState[] states) : base(states)
        {
        }

        public void Update(float deltaTime)
        {
            foreach (IUpdatableState state in States)
            {
                state.Update(deltaTime);
            }
        }
    }
}