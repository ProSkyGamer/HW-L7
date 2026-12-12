#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.DamageRequesting
{
    public class DamageRequestsSystem : IInitializableSystem,
        IDisposableSystem
    {
        private ReactiveEvent<float> _damageRequest;
        private ReactiveVariable<float> _currentHealth;
        private ReactiveEvent<float> _damagedEvent;

        private IDisposable _damageRequestSubscription;

        public void OnInitialize(Entity entity)
        {
            _damageRequest = entity.DamageRequest;
            _currentHealth = entity.CurrentHealth;

            _damageRequestSubscription = _damageRequest.Subscribe(OnDamageRequest);
        }

        private void OnDamageRequest(float damage)
        {
            if (damage < 0)
                throw new ArgumentOutOfRangeException(nameof(damage), "Damage cannot be negative.");

            _currentHealth.Value = Mathf.Max(_currentHealth.Value - damage, 0f);

            Debug.Log($"damage {damage} new h {_currentHealth.Value}");

            _damagedEvent?.Invoke(damage);
        }

        public void OnDispose()
        {
            _damageRequestSubscription?.Dispose();
        }
    }
}