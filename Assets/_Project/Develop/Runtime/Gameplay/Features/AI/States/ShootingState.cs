#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class ShootingState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isMovementEnabled;
        private readonly ReactiveVariable<bool> _isRotationEnabled;
        private readonly ReactiveVariable<bool> _inShootProcess;
        private readonly ReactiveVariable<float> _processInitialTime;
        private readonly ReactiveVariable<float> _processCurrentTime;
        private readonly ReactiveEvent _shootRequest;

        public ShootingState(Entity entity)
        {
            _isMovementEnabled = entity.IsMovementEnabled;
            _isRotationEnabled = entity.IsRotationEnabled;
            _inShootProcess = entity.InShootProcess;
            _processInitialTime = entity.ShootProcessInitialTime;
            _processCurrentTime = entity.ShootProcessCurrentTime;
            _shootRequest = entity.ShootRequest;
        }

        public override void Enter()
        {
            base.Enter();

            _isMovementEnabled.Value = false;
            _isRotationEnabled.Value = true;

            _processCurrentTime.Value = 0f;
            _inShootProcess.Value = true;
        }

        public override void Exit()
        {
            base.Exit();

            _inShootProcess.Value = false;
            _isRotationEnabled.Value = false;
        }

        public void Update(float deltaTime)
        {
            if (_inShootProcess.Value == false)
                return;

            _processCurrentTime.Value += deltaTime;

            if (_processCurrentTime.Value < _processInitialTime.Value)
                return;

            _inShootProcess.Value = false;
            _shootRequest?.Invoke();
        }
    }
}