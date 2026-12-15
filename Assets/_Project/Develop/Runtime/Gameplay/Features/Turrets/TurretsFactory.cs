#region

using Runtime.Configs.Entities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.TurretsFeature
{
    public class TurretsFactory
    {
        private readonly DIContainer _container;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly BrainsFactory _brainsFactory;

        public TurretsFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _brainsFactory = _container.Resolve<BrainsFactory>();
        }

        public void CreateTurretAt(Vector3 position, TurretConfig config)
        {
            Entity turret = _entitiesFactory.CreateTurretEntity(position, config);

            _entitiesLiveContext.RegisterEntity(turret);
            _brainsFactory.CreateTurretBrainsFor(turret, config);
        }
    }
}
