#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.LifeCycle
{
    public class DeathProcessTimerSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private ReactiveVariable<bool> _inDeathProcess;
        private ReactiveVariable<float> _deathProcessInitialTime;
        private ReactiveVariable<float> _deathProcessCurrentTime;

        public void OnInitialize(Entity entity)
        {
            _inDeathProcess = entity.InDeathProcess;
            _deathProcessInitialTime = entity.DeathProcessInitialTime;
            _deathProcessCurrentTime = entity.DeathProcessCurrentTime;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_inDeathProcess.Value == false)
                return;

            if (_deathProcessCurrentTime.Value > _deathProcessInitialTime.Value)
                return;

            _deathProcessCurrentTime.Value += deltaTime;
        }
    }
}