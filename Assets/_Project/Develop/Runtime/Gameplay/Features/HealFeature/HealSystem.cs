#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.HealFeature
{
    public class HealSystem : IInitializableSystem,
        IDisposableSystem
    {
        private ReactiveVariable<float> _currentHealth;
        private ReactiveVariable<float> _maxHealth;
        private ReactiveEvent<float> _healRequested;

        private IDisposable _healSubscription;

        public void OnInitialize(Entity entity)
        {
            _currentHealth = entity.CurrentHealth;
            _maxHealth = entity.MaxHealth;
            _healRequested = entity.HealRequested;

            _healSubscription = _healRequested.Subscribe(OnHealRequested);
        }

        private void OnHealRequested(float value)
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException($"Trying to heal with negative value {value}");

            float newHealth = Mathf.Clamp(_currentHealth.Value + value, 0f, _maxHealth.Value);
            _currentHealth.Value = newHealth;
        }

        public void OnDispose()
        {
            _healSubscription?.Dispose();
        }
    }
}