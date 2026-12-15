#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class RotatingToTargetState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isRotationEnabled;

        public RotatingToTargetState(Entity entity)
        {
            _isRotationEnabled = entity.IsRotationEnabled;
        }

        public override void Enter()
        {
            base.Enter();

            _isRotationEnabled.Value = true;
        }

        public override void Exit()
        {
            base.Exit();

            _isRotationEnabled.Value = false;
        }

        public void Update(float deltaTime)
        {
        }
    }
}