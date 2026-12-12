#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.AwaitingExplosion
{
    public class AwaitingExplosionTimerProcessSystem : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<float> _explosionDelayInitialTime;
        private ReactiveVariable<float> _explosionDelayCurrentTime;
        private ReactiveVariable<bool> _isExplosionDelayTriggered;

        public void OnInitialize(Entity entity)
        {
            _explosionDelayCurrentTime = entity.ExplosionDelayCurrentTime;
            _explosionDelayInitialTime = entity.ExplosionDelayInitialTime;
            _isExplosionDelayTriggered = entity.IsExplosionDelayTriggered;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isExplosionDelayTriggered.Value == false)
                return;

            if (_explosionDelayCurrentTime.Value > _explosionDelayInitialTime.Value)
                _explosionDelayCurrentTime.Value += deltaTime;
        }
    }
}