#region

using Runtime.Configs.Levels;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.Teams;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.DefensiveBuilding
{
    public class DefensiveBuildingFactory
    {
        private readonly DIContainer _container;

        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        public DefensiveBuildingFactory(DIContainer container)
        {
            _container = container;

            _entitiesFactory = _container.Resolve<EntitiesFactory>();
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
        }

        public Entity CreateAt(DefensiveBuildingConfig defensiveBuildingConfig)
        {
            Entity defensiveBuilding = _entitiesFactory.CreateDefensiveBuilding(defensiveBuildingConfig);

            defensiveBuilding
                .AddIsDefensiveBuilding()
                .AddEntityTeam(new ReactiveVariable<Team>(Team.Defenders))
                ;

            _entitiesLiveContext.RegisterEntity(defensiveBuilding);

            return defensiveBuilding;
        }
    }
}