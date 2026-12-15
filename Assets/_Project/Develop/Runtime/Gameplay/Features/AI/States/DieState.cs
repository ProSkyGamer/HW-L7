#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class DieState : State, IUpdatableState
    {
        private readonly ReactiveVariable<bool> _isDead;
        private readonly ReactiveVariable<bool> _inDeathProcess;

        public DieState(Entity entity)
        {
            _isDead = entity.IsDead;
            _inDeathProcess = entity.InDeathProcess;
        }

        public override void Enter()
        {
            base.Enter();

            _isDead.Value = true;
            _inDeathProcess.Value = true;
        }

        public void Update(float deltaTime)
        {
        }
    }
}