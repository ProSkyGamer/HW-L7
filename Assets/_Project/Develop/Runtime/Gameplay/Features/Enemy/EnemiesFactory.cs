#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.Features.Teams;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;
using UnityEngine;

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

        public Entity CreateAround(Vector3 point, float distance)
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

        private Vector3 GetRandomPositionAround(Vector3 point, float distance)
        {
            Vector2 offset = Random.insideUnitCircle * distance;

            return point + new Vector3(offset.x, 0f, offset.y);
        }
    }
}