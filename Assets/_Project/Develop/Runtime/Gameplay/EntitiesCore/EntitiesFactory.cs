#region

using System.Collections.Generic;
using Runtime.Configs.Entities;
using Runtime.Configs.Levels;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.AwaitingExplosion;
using Runtime.Gameplay.Features.DamageRequesting;
using Runtime.Gameplay.Features.DealAoEDamage;
using Runtime.Gameplay.Features.ExplosiveShooting;
using Runtime.Gameplay.Features.HealFeature;
using Runtime.Gameplay.Features.LifeCycle;
using Runtime.Gameplay.Features.MovementFeature;
using Runtime.Gameplay.Features.MoveToTargetFeature;
using Runtime.Gameplay.Features.ProjectileMovement;
using Runtime.Gameplay.Features.Targeting;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Gameplay.Features.Teams;
using Runtime.Infrastructure.DI;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class EntitiesFactory
    {
        private DIContainer _container;

        private readonly MonoEntitiesFactory _monoEntitiesFactory;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        public EntitiesFactory(DIContainer container)
        {
            _container = container;

            _monoEntitiesFactory = container.Resolve<MonoEntitiesFactory>();
            _entitiesLiveContext = container.Resolve<EntitiesLiveContext>();
        }

        public Entity CreateDefensiveBuilding(DefensiveBuildingConfig defensiveBuildingConfig)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, defensiveBuildingConfig.SpawnPosition, "Gameplay/Entities/DefensiveBuilding");

            AddHealthSystemTo(entity, defensiveBuildingConfig.DefaultHealth);

            entity
                .AddIsDead()
                .AddInDeathProcess()
                ;

            entity
                .AddIsDead()
                .AddInDeathProcess()
                .AddHealRequested()
                ;

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            entity
                .AddMustDie(mustDie)
                ;
            
            entity
                .AddSystem(new DeathSystem())
                .AddSystem(new HealSystem())
                ;

            entity
                .AddSystem(new DeathSystem())
                ;

            return entity;
        }

        public Entity CreateEnemyEntity(Vector3 position, EnemyConfig enemyConfig)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/Enemy");

            AddHealthSystemTo(entity, enemyConfig.MaxHealth);
            AddDeathSystemTo(entity, 1f);
            AddRigidbodyMovementSystemTo(entity, enemyConfig.MoveSpeed);
            AddTargetingSystemTo(entity);
            AddAoEDamageSystemTo(entity, enemyConfig.ExplosionRadius, enemyConfig.ExplosionDamage);

            entity.CanMove
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity.CanRotate
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            entity
                .AddMustDie(mustDie)
                ;

            TargetsSelector aoeDamageTargetSelector = new(entity,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotOnTheSameTeam,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.WithinRangeFromPoint(entity.AoEDamageRadius.Value, entity.AoEDamagePoint)
            );

            entity
                .AddSystem(new DealAoEDamageSystem(aoeDamageTargetSelector, _entitiesLiveContext))
                .AddSystem(new SetMoveDirectionToTarget())
                ;

            return entity;
        }

        public Entity CreateMineEntity(Vector3 position, MineConfig mineConfig)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/Mine");

            AddBrainControlledDeathSystemTo(entity, 0f);
            AddAoEDamageSystemTo(entity, mineConfig.ExplosionRadius, mineConfig.ExplosionDamage);

            AddTargetingSystemTo(entity, mineConfig.ActivationRadius);

            entity
                .AddExplosionDamagingTeams(new ReactiveVariable<List<Team>>(new List<Team>(mineConfig.DamagingTeams)))
                .AddExplosionDelayCurrentTime()
                .AddExplosionDelayInitialTime(new ReactiveVariable<float>(0f))
                ;

            TargetsSelector aoeDamageTargetSelector = new(entity,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(mineConfig.DamagingTeams)),
                TargetSelectorConditions.WithinRangeFromPoint(entity.AoEDamageRadius.Value, entity.AoEDamagePoint)
            );

            entity
                .AddSystem(new DealAoEDamageSystem(aoeDamageTargetSelector, _entitiesLiveContext))
                ;

            return entity;
        }

        public Entity CreateTurretEntity(Vector3 position, TurretConfig config)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/Turret");

            AddTargetingSystemTo(entity, config.DetectionRadius);
            AddRotationSystemTo(entity, config.RotationSpeed);
            AddExplosiveShootingSystemTo(entity, config.ShootInterval, config.ShootDuration);

            entity
                .AddIsMovementEnabled()
                ;

            ExplosiveShotParameters shotParameters = new(config.ProjectileSpeed,
                config.ProjectileContactRadius,
                config.ExplosionRadius,
                config.ExplosionDamage,
                config.DamagingTeams);

            entity
                .AddSystem(new SetRotationDirectionToTarget())
                .AddSystem(new TransformRotationSystem())
                .AddSystem(new ShootExplosiveProjectileSystem(this, _entitiesLiveContext, shotParameters))
                ;

            return entity;
        }

        public Entity CreateToxicSplashEntity(Vector3 position, ToxicSplashConfig config)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/ToxicSplash");

            AddBrainControlledDeathSystemTo(entity, 0f);
            AddAoEDamageSystemTo(entity, config.Radius, config.DamagePerTick);

            entity
                .AddToxicSplashTickInterval(new ReactiveVariable<float>(config.TickInterval))
                .AddToxicSplashTickCurrentTime()
                .AddWavesLifetimeCurrentTime()
                .AddWavesLifetimeInitialTime(new ReactiveVariable<float>(config.WavesDuration))
                ;

            TargetsSelector aoeDamageTargetSelector = new(entity,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(config.DamagingTeams)),
                TargetSelectorConditions.WithinRangeFromPoint(entity.AoEDamageRadius.Value, entity.Transform)
            );

            entity
                .AddSystem(new DealAoEDamageSystem(aoeDamageTargetSelector, _entitiesLiveContext))
                ;

            return entity;
        }

        public Entity CreateImmediateExplosion(Vector3 position, float radius, float damage, IReadOnlyList<Team> damagingTeams)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/Explosion");

            AddDeathSystemTo(entity, 0f);
            AddAoEDamageSystemTo(entity, radius, damage);

            entity
                .AddExplosionDamagingTeams(new ReactiveVariable<List<Team>>(new List<Team>(damagingTeams)))
                .AddExplosionDelayCurrentTime()
                .AddExplosionDelayInitialTime(new ReactiveVariable<float>(0f))
                .AddIsExplosionDelayTriggered(new ReactiveVariable<bool>(true))
                .AddIsExplosionTriggered()
                .AddIsImmediateExplosion()
                ;

            ICompositeCondition mustExplode = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.IsExplosionDelayTriggered.Value))
                    .Add(new FuncCondition(() => entity.ExplosionDelayCurrentTime.Value >= entity.ExplosionDelayInitialTime.Value))
                ;

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsExplosionTriggered.Value));

            entity
                .AddMustExplode(mustExplode)
                .AddMustDie(mustDie)
                ;

            TargetsSelector aoeDamageTargetSelector = new(entity,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(damagingTeams)),
                TargetSelectorConditions.WithinRangeFromPoint(entity.AoEDamageRadius.Value, position)
            );

            entity
                .AddSystem(new AwaitingExplosionTimerProcessSystem())
                .AddSystem(new AwaitingExplosionTriggerSystem())
                .AddSystem(new DealAoEDamageSystem(aoeDamageTargetSelector, _entitiesLiveContext))
                ;

            return entity;
        }

        public Entity CreateRangedEnemyEntity(Vector3 position, RangedEnemyConfig config)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/RangedEnemy");

            AddHealthSystemTo(entity, config.MaxHealth);
            AddDeathSystemTo(entity, 1f);
            AddRigidbodyMovementSystemTo(entity, config.MoveSpeed);
            AddTargetingSystemTo(entity, config.ShootDistance);
            AddExplosiveShootingSystemTo(entity, config.ShootInterval, config.ShootDuration);

            entity.CanMove
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            entity.CanRotate
                .Add(new FuncCondition(() => entity.IsDead.Value == false));

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.CurrentHealth.Value <= 0));

            entity
                .AddMustDie(mustDie)
                ;

            ExplosiveShotParameters shotParameters = new(config.ProjectileSpeed,
                config.ProjectileContactRadius,
                config.ExplosionRadius,
                config.ExplosionDamage,
                config.DamagingTeams);

            entity
                .AddSystem(new SetMoveDirectionToTarget())
                .AddSystem(new ShootExplosiveProjectileSystem(this, _entitiesLiveContext, shotParameters))
                ;

            return entity;
        }

        public Entity CreateExplosiveProjectile(Vector3 position, Vector3 destination, ExplosiveShotParameters shot)
        {
            Entity entity = CreateNew();

            _monoEntitiesFactory.Create(entity, position, "Gameplay/Entities/ExplosiveProjectile");

            AddDeathSystemTo(entity, 0f);
            AddAoEDamageSystemTo(entity, shot.ExplosionRadius, shot.ExplosionDamage);

            entity
                .AddProjectileSpeed(new ReactiveVariable<float>(shot.ProjectileSpeed))
                .AddProjectileDestination(new ReactiveVariable<Vector3>(destination))
                ;

            entity
                .AddExplosionDamagingTeams(new ReactiveVariable<List<Team>>(new List<Team>(shot.DamagingTeams)))
                .AddExplosionDelayCurrentTime()
                .AddExplosionDelayInitialTime(new ReactiveVariable<float>(0f))
                .AddIsExplosionDelayTriggered()
                .AddIsExplosionTriggered()
                ;

            ICompositeCondition mustExplode = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.IsExplosionDelayTriggered.Value))
                    .Add(new FuncCondition(() => entity.ExplosionDelayCurrentTime.Value >= entity.ExplosionDelayInitialTime.Value))
                ;

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsExplosionTriggered.Value));

            entity
                .AddMustExplode(mustExplode)
                .AddMustDie(mustDie)
                ;

            TargetSelector contactSelector = new(entity,
                TargetComparisonConditions.ClosestToSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(shot.DamagingTeams)),
                TargetSelectorConditions.WithinRangeFromPoint(shot.ContactRadius, entity.Transform)
            );

            TargetsSelector aoeDamageTargetSelector = new(entity,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(shot.DamagingTeams)),
                TargetSelectorConditions.WithinRangeFromPoint(entity.AoEDamageRadius.Value, entity.Transform)
            );

            entity
                .AddSystem(new ProjectileMovementSystem())
                .AddSystem(new AwaitingExplosionDelayTriggerSystem(_entitiesLiveContext, contactSelector))
                .AddSystem(new AwaitingExplosionTimerProcessSystem())
                .AddSystem(new AwaitingExplosionTriggerSystem())
                .AddSystem(new DealAoEDamageSystem(aoeDamageTargetSelector, _entitiesLiveContext))
                ;

            return entity;
        }

        private void AddExplosiveShootingSystemTo(Entity entity, float shootInterval, float shootDuration)
        {
            entity
                .AddShootCooldownInitialTime(new ReactiveVariable<float>(shootInterval))
                .AddShootCooldownCurrentTime(new ReactiveVariable<float>(shootInterval))
                .AddShootProcessInitialTime(new ReactiveVariable<float>(shootDuration))
                .AddShootProcessCurrentTime()
                .AddInShootProcess()
                .AddShootRequest()
                ;
        }

        private void AddBrainControlledDeathSystemTo(Entity entity, float destructionDelay)
        {
            AddDeathSystemTo(entity, destructionDelay);

            ICompositeCondition mustDie = new CompositeCondition()
                .Add(new FuncCondition(() => false));

            entity
                .AddMustDie(mustDie)
                ;
        }

        private void AddRotationSystemTo(Entity entity, float rotationSpeed)
        {
            entity
                .AddRotationSpeed(new ReactiveVariable<float>(rotationSpeed))
                .AddRotationDirection()
                .AddIsRotationEnabled()
                ;

            ICompositeCondition canRotate = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsRotationEnabled.Value));

            entity
                .AddCanRotate(canRotate)
                ;
        }

        private void AddHealthSystemTo(Entity entity, float health)
        {
            entity
                .AddMaxHealth(new ReactiveVariable<float>(health))
                .AddCurrentHealth(new ReactiveVariable<float>(health))
                .AddDamageRequest()
                ;

            ICompositeCondition canTakeDamage = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value == false))
                .Add(new FuncCondition(() => entity.InDeathProcess.Value == false));

            entity
                .AddCanTakeDamage(canTakeDamage)
                ;

            entity
                .AddSystem(new DamageRequestsSystem())
                ;
        }

        private void AddRigidbodyMovementSystemTo(Entity entity, float moveSpeed)
        {
            entity
                .AddMovementSpeed(new ReactiveVariable<float>(moveSpeed))
                .AddIsMoving()
                .AddRotationSpeed(new ReactiveVariable<float>(300f))
                .AddMovementDirection()
                .AddRotationDirection()
                .AddIsMovementEnabled()
                .AddIsRotationEnabled()
                ;

            ICompositeCondition canMove = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.IsMovementEnabled.Value))
                ;

            ICompositeCondition canRotate = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.IsRotationEnabled.Value))
                ;

            entity
                .AddCanMove(canMove)
                .AddCanRotate(canRotate)
                ;

            entity
                .AddSystem(new RigidbodyMovementSystem())
                .AddSystem(new RigidbodyRotationSystem())
                ;
        }

        private void AddDeathSystemTo(Entity entity, float destructionDelay)
        {
            entity
                .AddIsDead()
                .AddInDeathProcess()
                .AddDeathProcessInitialTime(new ReactiveVariable<float>(destructionDelay))
                .AddDeathProcessCurrentTime()
                ;

            ICompositeCondition mustSelfRelease = new CompositeCondition()
                .Add(new FuncCondition(() => entity.DeathProcessCurrentTime.Value > entity.DeathProcessInitialTime.Value));

            entity
                .AddMustSelfRelease(mustSelfRelease)
                ;

            entity
                .AddSystem(new DeathSystem())
                .AddSystem(new DeathProcessTimerSystem())
                .AddSystem(new SelfDestructSystem(_entitiesLiveContext))
                ;
        }

        private void AddTargetingSystemTo(Entity entity, float targetReachDistance = 2f)
        {
            entity
                .AddTarget()
                .AddDistanceToTarget()
                .AddHasTarget()
                .AddTargetReached()
                .AddTargetReachDistance(new ReactiveVariable<float>(targetReachDistance))
                ;

            entity
                .AddSystem(new UpdateTargetingDataSystem())
                ;
        }

        private void AddAoEDamageSystemTo(Entity entity, float damageRadius, float aoeDamageValue)
        {
            entity
                .AddAoEDamageRadius(new ReactiveVariable<float>(damageRadius))
                .AddAoEDamageValue(new ReactiveVariable<float>(aoeDamageValue))
                .AddAoEDamageRequest()
                ;
        }

        private Entity CreateNew()
        {
            Entity entity = new();

            return entity;
        }
    }
}