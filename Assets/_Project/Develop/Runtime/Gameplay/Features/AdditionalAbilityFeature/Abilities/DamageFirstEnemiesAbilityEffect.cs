#region

using System;
using Runtime.Configs.Abilities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.Enemy;
using Runtime.Gameplay.Features.StagesFeature;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public class DamageFirstEnemiesAbilityEffect : IAbilityEffect
    {
        private readonly StageProviderService _stageProviderService;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly float _damagePercent;
        private readonly int _enemiesCount;

        private int _remainingEnemies;
        private IDisposable _stageNumberSubscription;

        public DamageFirstEnemiesAbilityEffect(DamageFirstEnemiesAbilityConfig config, int level, StageProviderService stageProviderService,
            EntitiesLiveContext entitiesLiveContext)
        {
            DamageFirstEnemiesAbilityLevel levelData = config.GetLevelData(level);

            _damagePercent = levelData.DamagePercent;
            _enemiesCount = levelData.EnemiesCount;

            _stageProviderService = stageProviderService;
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void Activate()
        {
            _remainingEnemies = _enemiesCount;

            _stageNumberSubscription = _stageProviderService.CurrentStageNumber.Subscribe(OnStageNumberChanged);
            _entitiesLiveContext.Added += OnEntityAdded;
        }

        private void OnStageNumberChanged(int oldValue, int newValue)
        {
            if (newValue <= oldValue)
                return;

            _remainingEnemies = _enemiesCount;
        }

        private void OnEntityAdded(Entity entity)
        {
            if (_remainingEnemies <= 0)
                return;

            if (entity.Has<IsEnemy>() == false)
                return;

            _remainingEnemies--;

            float damage = entity.MaxHealth.Value * _damagePercent / 100f;

            entity.DamageRequest?.Invoke(damage);
        }

        public void Dispose()
        {
            _stageNumberSubscription?.Dispose();
            _entitiesLiveContext.Added -= OnEntityAdded;
        }
    }
}
