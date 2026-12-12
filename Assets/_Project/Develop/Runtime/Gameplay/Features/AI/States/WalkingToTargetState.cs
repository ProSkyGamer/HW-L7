#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class WalkingToTargetState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isMovementEnabled;
        private readonly ReactiveVariable<bool> _isRotationEnabled;

        public WalkingToTargetState(Entity entity)
        {
            _isMovementEnabled = entity.IsMovementEnabled;
            _isRotationEnabled = entity.IsRotationEnabled;
        }

        public override void Enter()
        {
            base.Enter();

            _isMovementEnabled.Value = true;
            _isRotationEnabled.Value = true;
        }

        public override void Exit()
        {
            base.Exit();

            _isMovementEnabled.Value = false;
            _isRotationEnabled.Value = false;
        }

        public void Update(float deltaTime)
        {
        }
    }
}