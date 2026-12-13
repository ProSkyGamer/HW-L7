#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Visuals
{
    public class DealAoEDamageView : EntityView
    {
        [SerializeField] private ParticleSystem _particleSystem;

        private ReactiveEvent _dealAoEDamageRequest;

        private IDisposable _aoeDamageRequestSubscription;

        protected override void OnEntityInitialized(Entity entity)
        {
            _dealAoEDamageRequest = entity.AoEDamageRequest;

            _aoeDamageRequestSubscription = _dealAoEDamageRequest.Subscribe(OnDealAoEDamageRequest);
        }

        private void OnDealAoEDamageRequest()
        {
            CreateParticles();
        }

        private void CreateParticles()
        {
            ParticleSystem explosion = Instantiate(_particleSystem, transform.position, Quaternion.identity, null);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _aoeDamageRequestSubscription?.Dispose();
        }
    }
}