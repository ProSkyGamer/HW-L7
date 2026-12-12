#region

using System.Collections;
using Runtime.Configs.Entities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Infrastructure.DI;
using Runtime.Utility.CoroutinesPerformer;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ImmediateExplosionFeature
{
    public class ImmediateExplosionsFactory
    {
        private readonly DIContainer _container;
        private readonly ImmediateExplosionConfig _config;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        private bool _isOnCooldown;

        public ImmediateExplosionsFactory(DIContainer container, ImmediateExplosionConfig config)
        {
            _container = container;
            _config = config;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _coroutinesPerformer = _container.Resolve<ICoroutinesPerformer>();
        }

        public void CreateExplosionAt(Vector3 position)
        {
            if (_isOnCooldown)
                return;

            Entity explosion = _entitiesFactory.CreateImmediateExplosion(position, _config.Radius, _config.Damage, _config.DamagingTeams);
            _entitiesLiveContext.RegisterEntity(explosion);

            _coroutinesPerformer.StartPerform(ProcessCooldown(_config.Cooldown));
        }

        public IEnumerator ProcessCooldown(float cooldown)
        {
            _isOnCooldown = true;

            yield return new WaitForSeconds(cooldown);

            _isOnCooldown = false;
        }
    }
}