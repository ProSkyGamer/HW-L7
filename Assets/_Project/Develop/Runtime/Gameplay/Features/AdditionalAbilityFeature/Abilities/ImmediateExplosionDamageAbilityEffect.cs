#region

using Runtime.Configs.Abilities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.ImmediateExplosionFeature;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public class ImmediateExplosionDamageAbilityEffect : IAbilityEffect
    {
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly float _damageMultiplier;

        public ImmediateExplosionDamageAbilityEffect(ImmediateExplosionDamageAbilityConfig config, int level, EntitiesLiveContext entitiesLiveContext)
        {
            _damageMultiplier = 1f + config.GetLevelData(level).DamageBonusPercent / 100f;
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void Activate()
        {
            _entitiesLiveContext.Added += OnEntityAdded;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (entity.Has<IsImmediateExplosion>() == false)
                return;

            ReactiveVariable<float> damage = entity.AoEDamageValue;
            damage.Value *= _damageMultiplier;
        }

        public void Dispose()
        {
            _entitiesLiveContext.Added -= OnEntityAdded;
        }
    }
}