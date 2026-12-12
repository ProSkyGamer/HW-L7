#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.DefensiveBuilding
{
    public class DefensiveBuildingHolder : IInitializable, IDisposable
    {
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly ReactiveEvent<Entity> _defensiveBuildingRegistered = new();

        public IReadonlyEvent<Entity> DefensiveBuildingRegistered => _defensiveBuildingRegistered;

        public Entity DefensiveBuildingEntity { get; private set; }

        public DefensiveBuildingHolder(EntitiesLiveContext entitiesLiveContext)
        {
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void Initialize()
        {
            _entitiesLiveContext.Added += EntitiesLiveContextOnAdded;
        }

        private void EntitiesLiveContextOnAdded(Entity entity)
        {
            if (entity.Has<IsDefensiveBuilding>())
            {
                _entitiesLiveContext.Added -= EntitiesLiveContextOnAdded;

                DefensiveBuildingEntity = entity;
                _defensiveBuildingRegistered?.Invoke(DefensiveBuildingEntity);
            }
        }

        public void Dispose()
        {
            _entitiesLiveContext.Added -= EntitiesLiveContextOnAdded;
        }
    }
}