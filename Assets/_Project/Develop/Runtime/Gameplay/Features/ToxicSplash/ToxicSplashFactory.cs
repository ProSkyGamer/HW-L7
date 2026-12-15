#region

using Runtime.Configs.Entities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Infrastructure.DI;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ToxicSplashFeature
{
    public class ToxicSplashFactory
    {
        private readonly DIContainer _container;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly BrainsFactory _brainsFactory;

        public ToxicSplashFactory(DIContainer container)
        {
            _container = container;

            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _brainsFactory = _container.Resolve<BrainsFactory>();
        }

        public void CreateToxicSplashAt(Vector3 position, ToxicSplashConfig config)
        {
            Entity toxicSplash = _entitiesFactory.CreateToxicSplashEntity(position, config);

            _entitiesLiveContext.RegisterEntity(toxicSplash);
            _brainsFactory.CreateToxicSplashBrainsFor(toxicSplash);
        }
    }
}
