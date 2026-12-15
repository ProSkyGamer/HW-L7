#region

using System;
using System.Collections;
using System.Collections.Generic;
using Runtime.Configs.Stages;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.Enemy;
using Runtime.Utilities.Reactive;
using Runtime.Utility.CoroutinesPerformer;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.StagesFeature
{
    public class ClearAllEnemiesStage : IStage
    {
        private readonly ClearAllEnemiesStageConfig _config;
        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly DefensiveBuildingHolder _defensiveBuildingHolder;

        private readonly Dictionary<Entity, IDisposable> _enemyToDisposable = new();

        private readonly ReactiveEvent _completed = new();

        private bool _inProcess;
        private bool _isSpawnFinished;

        private Coroutine _coroutine;

        public IReadonlyEvent Completed => _completed;

        public ClearAllEnemiesStage(ClearAllEnemiesStageConfig config, ICoroutinesPerformer coroutinesPerformer, EnemiesFactory enemiesFactory,
            EntitiesLiveContext entitiesLiveContext, DefensiveBuildingHolder defensiveBuildingHolder)
        {
            _config = config;
            _coroutinesPerformer = coroutinesPerformer;
            _enemiesFactory = enemiesFactory;
            _entitiesLiveContext = entitiesLiveContext;
            _defensiveBuildingHolder = defensiveBuildingHolder;
        }

        public void Start()
        {
            _coroutine = _coroutinesPerformer.StartPerform(ProcessEnemiesSpawn(_config));

            _inProcess = true;
        }

        private IEnumerator ProcessEnemiesSpawn(ClearAllEnemiesStageConfig config)
        {
            _isSpawnFinished = false;

            List<SingleEnemyConfig> remainingEnemiesToSpawn = new(config.EnemiesConfigs);

            Vector3 defenciveBuildingPosition = _defensiveBuildingHolder.DefensiveBuildingEntity.Transform.position;

            while (remainingEnemiesToSpawn.Count > 0)
            {
                for (int i = 0; i < config.SpawnBatchSize && remainingEnemiesToSpawn.Count > 0; i++)
                {
                    SpawnEnemy(remainingEnemiesToSpawn[0], defenciveBuildingPosition);
                    remainingEnemiesToSpawn.RemoveAt(0);
                }

                if (remainingEnemiesToSpawn.Count > 0)
                    yield return new WaitForSeconds(config.SpawnInterval);
            }

            _isSpawnFinished = true;
        }

        private void SpawnEnemy(SingleEnemyConfig enemyItemConfig, Vector3 aroundPosition)
        {
            Entity spawnedEnemy =
                _enemiesFactory.CreateAround(aroundPosition, enemyItemConfig.DistanceFromDefensiveBuilding, enemyItemConfig.EnemyConfig);

            IDisposable enemySubscription = spawnedEnemy.IsDead.Subscribe((oldValue, isDead) =>
            {
                if (isDead)
                {
                    IDisposable disposable = _enemyToDisposable[spawnedEnemy];
                    disposable.Dispose();
                    _enemyToDisposable.Remove(spawnedEnemy);
                }
            });

            _enemyToDisposable.Add(spawnedEnemy, enemySubscription);
        }

        public void Update(float deltaTime)
        {
            if (_inProcess == false)
                return;

            if (_isSpawnFinished && _enemyToDisposable.Count <= 0)
                ProcessEnd();
        }

        private void ProcessEnd()
        {
            _inProcess = false;
            _completed?.Invoke();
        }

        public void Cleanup()
        {
            if (_coroutine != null)
                _coroutinesPerformer.StopPerform(_coroutine);

            foreach (Entity entity in _enemyToDisposable.Keys)
            {
                _enemyToDisposable[entity].Dispose();
                _entitiesLiveContext.ReleaseEntity(entity);
            }

            _enemyToDisposable.Clear();

            _inProcess = false;
        }

        public void Dispose()
        {
            foreach (Entity entity in _enemyToDisposable.Keys)
            {
                _enemyToDisposable[entity].Dispose();
            }

            _enemyToDisposable.Clear();

            _inProcess = false;
        }
    }
}