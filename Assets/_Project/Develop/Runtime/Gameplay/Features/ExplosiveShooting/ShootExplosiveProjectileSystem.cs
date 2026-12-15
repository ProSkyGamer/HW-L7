#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public class ShootExplosiveProjectileSystem : IInitializableSystem,
        IDisposableSystem
    {
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly ExplosiveShotParameters _shotParameters;

        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<bool> _hasTarget;
        private Transform _shootPoint;
        private ReactiveEvent _shootRequest;

        private IDisposable _shootRequestSubscription;

        public ShootExplosiveProjectileSystem(EntitiesFactory entitiesFactory,
            EntitiesLiveContext entitiesLiveContext,
            ExplosiveShotParameters shotParameters)
        {
            _entitiesFactory = entitiesFactory;
            _entitiesLiveContext = entitiesLiveContext;
            _shotParameters = shotParameters;
        }

        public void OnInitialize(Entity entity)
        {
            _target = entity.Target;
            _hasTarget = entity.HasTarget;
            _shootPoint = entity.ShootPoint;
            _shootRequest = entity.ShootRequest;

            _shootRequestSubscription = _shootRequest.Subscribe(OnShootRequest);
        }

        private void OnShootRequest()
        {
            if (_hasTarget.Value == false || _target.Value == null)
                return;

            Vector3 origin = _shootPoint.position;
            Vector3 destination = _target.Value.Transform.position;

            Entity projectile = _entitiesFactory.CreateExplosiveProjectile(origin, destination, _shotParameters);

            _entitiesLiveContext.RegisterEntity(projectile);
        }

        public void OnDispose()
        {
            _shootRequestSubscription?.Dispose();
        }
    }
}
