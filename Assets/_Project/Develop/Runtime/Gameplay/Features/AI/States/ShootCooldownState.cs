#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class ShootCooldownState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isMovementEnabled;
        private readonly ReactiveVariable<bool> _isRotationEnabled;
        private readonly ReactiveVariable<float> _cooldownInitialTime;
        private readonly ReactiveVariable<float> _cooldownCurrentTime;

        public ShootCooldownState(Entity entity)
        {
            _isMovementEnabled = entity.IsMovementEnabled;
            _isRotationEnabled = entity.IsRotationEnabled;
            _cooldownInitialTime = entity.ShootCooldownInitialTime;
            _cooldownCurrentTime = entity.ShootCooldownCurrentTime;
        }

        public override void Enter()
        {
            base.Enter();

            _isMovementEnabled.Value = false;
            _isRotationEnabled.Value = true;

            _cooldownCurrentTime.Value = 0f;
        }

        public override void Exit()
        {
            base.Exit();

            _isRotationEnabled.Value = false;
        }

        public void Update(float deltaTime)
        {
            if (_cooldownCurrentTime.Value >= _cooldownInitialTime.Value)
                return;

            _cooldownCurrentTime.Value += deltaTime;
        }
    }
}