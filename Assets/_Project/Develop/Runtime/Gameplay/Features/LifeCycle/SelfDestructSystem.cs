#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Gameplay.Features.LifeCycle
{
    public class SelfDestructSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private Entity _selfDestructEntity;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private ICompositeCondition _mustSelfRelease;

        public SelfDestructSystem(EntitiesLiveContext entitiesLiveContext)
        {
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void OnInitialize(Entity entity)
        {
            _selfDestructEntity = entity;
            _mustSelfRelease = entity.MustSelfRelease;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_mustSelfRelease.Evaluate() == false)
                return;

            _entitiesLiveContext.ReleaseEntity(_selfDestructEntity);
        }
    }
}