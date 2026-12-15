#region

<<<<<<< Updated upstream
=======
using System;
using Runtime.Configs.Entities;
>>>>>>> Stashed changes
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.Features.Teams;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;
using UnityEngine;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Gameplay.Features.Enemy
{
    public class EnemiesFactory
    {
        private DIContainer _container;
        private readonly EntitiesFactory _entitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;
        private readonly BrainsFactory _brainsFactory;

        public EnemiesFactory(DIContainer container)
        {
            _container = container;

            _entitiesFactory = container.Resolve<EntitiesFactory>();
            _entitiesLiveContext = container.Resolve<EntitiesLiveContext>();
            _brainsFactory = container.Resolve<BrainsFactory>();
        }

<<<<<<< Updated upstream
        public Entity CreateAround(Vector3 point, float distance)
=======
        public Entity CreateAround(Vector3 point, float distance, EntityConfig enemyConfig)
        {
            switch (enemyConfig)
            {
                case EnemyConfig meleeEnemyConfig:
                    return CreateMeleeAround(point, distance, meleeEnemyConfig);

                case RangedEnemyConfig rangedEnemyConfig:
                    return CreateRangedAround(point, distance, rangedEnemyConfig);

                default:
                    throw new ArgumentException($"No enemy realization for {enemyConfig?.GetType()}");
            }
        }

        private Entity CreateMeleeAround(Vector3 point, float distance, EnemyConfig enemyConfig)
>>>>>>> Stashed changes
        {
            Vector3 spawnPosition = GetRandomPositionAround(point, distance);
            Entity enemy = _entitiesFactory.CreateEnemyEntity(spawnPosition);

            enemy
                .AddIsEnemy()
                .AddEntityTeam(new ReactiveVariable<Team>(Team.Attackers))
                ;

            _entitiesLiveContext.RegisterEntity(enemy);
            _brainsFactory.CreateEnemyBrainsFor(enemy);

            return enemy;
        }

<<<<<<< Updated upstream
        private Vector3 GetRandomPositionAround(Vector3 point, float distance)
=======
        private Entity CreateRangedAround(Vector3 point, float distance, RangedEnemyConfig rangedEnemyConfig)
        {
            Vector3 spawnPosition = RandomPositionOnCircle(point, distance);
            Entity enemy = _entitiesFactory.CreateRangedEnemyEntity(spawnPosition, rangedEnemyConfig);

            enemy
                .AddIsEnemy()
                .AddEntityTeam(new ReactiveVariable<Team>(Team.Attackers))
                ;

            _entitiesLiveContext.RegisterEntity(enemy);
            _brainsFactory.CreateRangedEnemyBrainsFor(enemy);

            return enemy;
        }

        private Vector3 RandomPositionOnCircle(Vector3 center, float radius)
>>>>>>> Stashed changes
        {
            Vector2 offset = Random.insideUnitCircle * distance;

            return point + new Vector3(offset.x, 0f, offset.y);
        }
    }
}