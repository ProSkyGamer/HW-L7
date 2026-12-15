#region

using System;
using Runtime.Configs.Abilities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Infrastructure.DI;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public class AbilityEffectsFactory
    {
        private readonly DIContainer _container;

        public AbilityEffectsFactory(DIContainer container)
        {
            _container = container;
        }

        public IAbilityEffect CreateEffect(AbilityConfig abilityConfig, int level)
        {
            switch (abilityConfig)
            {
                case HealTowerAbilityConfig healTowerAbilityConfig:
                    return new HealTowerAbilityEffect(healTowerAbilityConfig,
                        level,
                        _container.Resolve<StageProviderService>(),
                        _container.Resolve<DefensiveBuildingHolder>());

                case DamageFirstEnemiesAbilityConfig damageFirstEnemiesAbilityConfig:
                    return new DamageFirstEnemiesAbilityEffect(damageFirstEnemiesAbilityConfig,
                        level,
                        _container.Resolve<StageProviderService>(),
                        _container.Resolve<EntitiesLiveContext>());

                case ImmediateExplosionDamageAbilityConfig immediateExplosionDamageAbilityConfig:
                    return new ImmediateExplosionDamageAbilityEffect(immediateExplosionDamageAbilityConfig,
                        level,
                        _container.Resolve<EntitiesLiveContext>());

                default:
                    throw new ArgumentException($"No realization for {abilityConfig.GetType()}");
            }
        }
    }
}
