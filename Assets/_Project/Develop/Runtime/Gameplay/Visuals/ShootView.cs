#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public class ShootView : EntityView
    {
        [SerializeField] private ParticleSystem _particleSystem;

        private ReactiveEvent _shootRequest;
        private Transform _shootPoint;

        private IDisposable _shootRequestSubscription;

        protected override void OnEntityInitialized(Entity entity)
        {
            _shootRequest = entity.ShootRequest;
            _shootPoint = entity.ShootPoint;

            _shootRequestSubscription = _shootRequest.Subscribe(OnShootRequest);
        }

        private void OnShootRequest()
        {
            CreateParticles();
        }

        private void CreateParticles()
        {
            ParticleSystem shotEffect = Instantiate(_particleSystem, _shootPoint.position, _shootPoint.rotation, null);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _shootRequestSubscription?.Dispose();
        }
    }
}
