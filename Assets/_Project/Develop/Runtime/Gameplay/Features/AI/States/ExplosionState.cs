#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class ExplosionState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isDead;
        private readonly ReactiveVariable<bool> _inDeathProcess;
        private readonly ReactiveEvent _dealAoEDamageRequest;

        public ExplosionState(Entity entity)
        {
            _dealAoEDamageRequest = entity.AoEDamageRequest;
            _isDead = entity.IsDead;
            _inDeathProcess = entity.InDeathProcess;
        }

        public override void Enter()
        {
            base.Enter();

            _dealAoEDamageRequest?.Invoke();
            _isDead.Value = true;
            _inDeathProcess.Value = true;
        }

        public void Update(float deltaTime)
        {
        }
    }
}