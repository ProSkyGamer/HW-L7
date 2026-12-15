#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Visuals
{
    public class DeathModelChange : EntityView
    {
        [SerializeField] private Transform _fullObject;
        [SerializeField] private Transform _destroyedObject;

        private ReactiveVariable<bool> _isDead;

        private IDisposable _isDeadSubscription;

        protected override void OnEntityInitialized(Entity entity)
        {
            _isDead = entity.IsDead;

            _isDeadSubscription = _isDead.Subscribe(OnIsDeadChanged);

            ChangeObjectVisuals(_isDead.Value);
        }

        private void OnIsDeadChanged(bool arg1, bool isDead)
        {
            ChangeObjectVisuals(isDead);
        }

        private void ChangeObjectVisuals(bool isDead)
        {
            if (_fullObject != null)
                _fullObject.gameObject.SetActive(isDead == false);

            if (_destroyedObject != null)
                _destroyedObject.gameObject.SetActive(isDead);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isDeadSubscription?.Dispose();
        }
    }
}