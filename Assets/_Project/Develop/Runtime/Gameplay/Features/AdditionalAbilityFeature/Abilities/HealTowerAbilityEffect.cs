#region

using System;
using Runtime.Configs.Abilities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.StagesFeature;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public class HealTowerAbilityEffect : IAbilityEffect
    {
        private readonly StageProviderService _stageProviderService;
        private readonly DefensiveBuildingHolder _defensiveBuildingHolder;
        private readonly float _healPercent;

        private IDisposable _stageNumberSubscription;

        public HealTowerAbilityEffect(HealTowerAbilityConfig config, int level, StageProviderService stageProviderService,
            DefensiveBuildingHolder defensiveBuildingHolder)
        {
            _healPercent = config.GetLevelData(level).HealPercent;
            _stageProviderService = stageProviderService;
            _defensiveBuildingHolder = defensiveBuildingHolder;
        }

        public void Activate()
        {
            _stageNumberSubscription = _stageProviderService.CurrentStageNumber.Subscribe(OnStageNumberChanged);
        }

        private void OnStageNumberChanged(int oldValue, int newValue)
        {
            if (newValue <= oldValue)
                return;

            HealTower();
        }

        private void HealTower()
        {
            Entity tower = _defensiveBuildingHolder.DefensiveBuildingEntity;

            if (tower == null || tower.IsDead.Value)
                return;

            float maxHealth = tower.MaxHealth.Value;
            float healAmount = maxHealth * _healPercent / 100f;

            tower.HealRequested?.Invoke(healAmount);
        }

        public void Dispose()
        {
            _stageNumberSubscription?.Dispose();
        }
    }
}