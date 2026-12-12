#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.DealAoEDamage
{
    public class DealAoEDamageSystem : IInitializableSystem,
        IDisposableSystem
    {
        private ReactiveVariable<float> _aoeDamageValue;
        private ReactiveEvent _aoeDamageRequest;
        private readonly ITargetsSelector _targetsSelector;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        private IDisposable _aoeDamageRequestSubscription;

        public DealAoEDamageSystem(ITargetsSelector targetsSelector, EntitiesLiveContext entitiesLiveContext)
        {
            _targetsSelector = targetsSelector;
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void OnInitialize(Entity entity)
        {
            _aoeDamageValue = entity.AoEDamageValue;
            _aoeDamageRequest = entity.AoEDamageRequest;

            _aoeDamageRequestSubscription = _aoeDamageRequest.Subscribe(OnAoEDamageRequest);
        }

        private void OnAoEDamageRequest()
        {
            List<Entity> dealingDamageTargets = _targetsSelector.SelectTargetsFrom(_entitiesLiveContext.Entities);

            float dealingDamage = _aoeDamageValue.Value;

            foreach (Entity dealingDamageTarget in dealingDamageTargets)
            {
                dealingDamageTarget.DamageRequest?.Invoke(dealingDamage);
            }
        }

        public void OnDispose()
        {
            _aoeDamageRequestSubscription?.Dispose();
        }
    }
}