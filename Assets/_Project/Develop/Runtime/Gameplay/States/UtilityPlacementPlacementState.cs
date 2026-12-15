#region

using Runtime.Gameplay.Features.UtilityPlacement;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class UtilityPlacementPlacementState : State, IUpdatableState
    {
        private readonly UtilityPlacementSystem _utilityPlacementSystem;

        public UtilityPlacementPlacementState(UtilityPlacementSystem utilityPlacementSystem)
        {
            _utilityPlacementSystem = utilityPlacementSystem;
        }

        public override void Enter()
        {
            base.Enter();

            _utilityPlacementSystem.SetAllAsActivatable();
        }

        public void Update(float deltaTime)
        {
            _utilityPlacementSystem.Update(deltaTime);
        }

        public override void Exit()
        {
            base.Exit();

            _utilityPlacementSystem.SetAllAsNotActivatable();
        }
    }
}