#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Gameplay.Features.LifeCycle
{
    public class DeathSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private ReactiveVariable<bool> _isDead;
        private ReactiveVariable<bool> _inDeathProcess;
        private ICompositeCondition _mustDie;

        public void OnInitialize(Entity entity)
        {
            _isDead = entity.IsDead;
            _inDeathProcess = entity.InDeathProcess;
            _mustDie = entity.MustDie;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isDead.Value)
                return;

            if (_mustDie.Evaluate() == false)
                return;

            _isDead.Value = true;
            _inDeathProcess.Value = true;
        }
    }
}