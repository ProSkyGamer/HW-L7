#region

using Runtime.Configs.Entities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MinesFeature
{
    public class MinesFactory
    {
        private readonly DIContainer _container;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly BrainsFactory _brainsFactory;

        private bool _isOnCooldown;

        public MinesFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _brainsFactory = _container.Resolve<BrainsFactory>();
        }

        public void CreateMineAt(Vector3 position, MineConfig config)
        {
            if (_isOnCooldown)
                return;

            Entity explosion = _entitiesFactory.CreateMineEntity(position, config);
            _entitiesLiveContext.RegisterEntity(explosion);

            _brainsFactory.CreateMineBrainsFor(explosion, config);
        }
    }
}