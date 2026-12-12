#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.AwaitingExplosion
{
    public class AwaitingExplosionDelayTriggerSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly ITargetSelector _targetSelector;
        private ReactiveVariable<bool> _isExplosionDelayTriggered;

        public AwaitingExplosionDelayTriggerSystem(EntitiesLiveContext entitiesLiveContext, ITargetSelector targetSelector)
        {
            _entitiesLiveContext = entitiesLiveContext;
            _targetSelector = targetSelector;
        }

        public void OnInitialize(Entity entity)
        {
            _isExplosionDelayTriggered = entity.IsExplosionDelayTriggered;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isExplosionDelayTriggered.Value)
                return;

            if (_targetSelector.TrySelectTargetFrom(_entitiesLiveContext.Entities, out Entity _))
                _isExplosionDelayTriggered.Value = true;
        }
    }
}