#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;
using UnityEngine.UI;

#endregion

namespace Runtime.Gameplay.Features.LifeCycle
{
    public class HealthView : EntityView
    {
        [SerializeField] private Slider _healthSlider;
        private ReactiveVariable<float> _currentHealth;
        private ReactiveVariable<float> _maxHealth;

        private IDisposable _currentHealthSubscription;
        private IDisposable _maxHealthSubscription;

        protected override void OnEntityInitialized(Entity entity)
        {
            _currentHealth = entity.CurrentHealth;
            _maxHealth = entity.MaxHealth;

            _currentHealthSubscription = _currentHealth.Subscribe(OnCurrentHealthChanged);
            _maxHealthSubscription = _maxHealth.Subscribe(OnMaxHealthChanged);

            UpdateBar();
        }

        private void OnMaxHealthChanged(float arg1, float arg2)
        {
            UpdateBar();
        }

        private void OnCurrentHealthChanged(float arg1, float arg2)
        {
            UpdateBar();
        }

        private void UpdateBar()
        {
            _healthSlider.value = _currentHealth.Value / _maxHealth.Value;
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _currentHealthSubscription?.Dispose();
            _maxHealthSubscription?.Dispose();
        }
    }
}