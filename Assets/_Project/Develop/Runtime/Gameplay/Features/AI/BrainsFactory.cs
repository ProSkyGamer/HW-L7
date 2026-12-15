#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Entities;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Gameplay.Features.Teams;
using Runtime.Infrastructure.DI;
using Runtime.Utility.Conditions;
using Runtime.Utility.StateMachine;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.AI
{
    public class BrainsFactory
    {
        private readonly DIContainer _container;

        private readonly AIBrainsContext _brainsContext;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        public BrainsFactory(DIContainer container)
        {
            _container = container;

            _brainsContext = _container.Resolve<AIBrainsContext>();
            _entitiesLiveContext = _container.Resolve<EntitiesLiveContext>();
        }

        public IBrain CreateEnemyBrainsFor(Entity entity)
        {
            AIStateMachine stateMachine = CreateEnemyStateMachine(entity);
            StateMachineBrain stateMachineBrain = new(stateMachine);

            _brainsContext.SetFor(entity, stateMachineBrain);

            return stateMachineBrain;
        }

        public IBrain CreateMineBrainsFor(Entity entity, MineConfig config)
        {
            return CreateBrainFor(entity, CreateMineStateMachine(entity, config));
        }

        public IBrain CreateTurretBrainsFor(Entity entity, TurretConfig config)
        {
            return CreateBrainFor(entity, CreateTurretStateMachine(entity, config));
        }

        public IBrain CreateToxicSplashBrainsFor(Entity entity)
        {
            return CreateBrainFor(entity, CreateToxicSplashStateMachine(entity));
        }

        private IBrain CreateBrainFor(Entity entity, AIStateMachine stateMachine)
        {
            StateMachineBrain brain = new(stateMachine);

            _brainsContext.SetFor(entity, brain);

            return brain;
        }

        private AIStateMachine CreateBrainStateMachine(params IUpdatableState[] parallelStates)
        {
            AIParallelState parallelState = new(parallelStates);

            AIStateMachine brainStateMachine = new();
            brainStateMachine.AddState(parallelState);

            return brainStateMachine;
        }

        private static ICondition Condition(Func<bool> predicate)
        {
            return new CompositeCondition().Add(new FuncCondition(predicate));
        }

        private AIStateMachine CreateMineStateMachine(Entity entity, MineConfig config)
        {
            EmptyState armedState = new();
            ExplosionDelayState explosionDelayState = new(entity);
            ExplosionState explosionState = new(entity);

            AIStateMachine behaviourStateMachine = new();

            behaviourStateMachine.AddState(armedState);
            behaviourStateMachine.AddState(explosionDelayState);
            behaviourStateMachine.AddState(explosionState);

            behaviourStateMachine.AddTransition(armedState, explosionDelayState,
                new CompositeCondition()
                    .Add(new FuncCondition(() => entity.HasTarget.Value))
                    .Add(new FuncCondition(() => entity.IsDead.Value == false)));

            behaviourStateMachine.AddTransition(explosionDelayState, explosionState,
                Condition(() => entity.ExplosionDelayCurrentTime.Value >= entity.ExplosionDelayInitialTime.Value));

            behaviourStateMachine.AddTransition(explosionState, armedState,
                Condition(() => entity.IsDead.Value));

            ITargetSelector triggerSelector = new TargetSelector(entity,
                TargetComparisonConditions.ClosestToSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.BelongsToTeam(Team.Attackers),
                TargetSelectorConditions.WithinRangeFromPoint(config.ActivationRadius, entity.Transform));

            FindTargetState findTargetState = new(triggerSelector, _entitiesLiveContext, entity);

            return CreateBrainStateMachine(findTargetState, behaviourStateMachine);
        }

        private AIStateMachine CreateTurretStateMachine(Entity entity, TurretConfig config)
        {
            EmptyState idleState = new();
            RotatingToTargetState rotatingToTargetState = new(entity);
            ShootingState shootingState = new(entity);
            ShootCooldownState shootCooldownState = new(entity);

            bool TargetExists()
            {
                return entity.HasTarget.Value;
            }

            bool IsCooldownElapsed()
            {
                return entity.ShootCooldownCurrentTime.Value >= entity.ShootCooldownInitialTime.Value;
            }

            bool IsAimedAtTarget()
            {
                Vector3 direction = entity.RotationDirection.Value;

                return direction != Vector3.zero && Vector3.Angle(entity.Transform.forward, direction) <= config.AimAngleTolerance;
            }

            AIStateMachine behaviourStateMachine = new();

            behaviourStateMachine.AddState(idleState);
            behaviourStateMachine.AddState(rotatingToTargetState);
            behaviourStateMachine.AddState(shootingState);
            behaviourStateMachine.AddState(shootCooldownState);

            behaviourStateMachine.AddTransition(idleState, rotatingToTargetState, Condition(TargetExists));

            behaviourStateMachine.AddTransition(rotatingToTargetState, idleState, Condition(() => TargetExists() == false));
            behaviourStateMachine.AddTransition(rotatingToTargetState, shootingState, Condition(() => TargetExists() && IsAimedAtTarget()));

            behaviourStateMachine.AddTransition(shootingState, idleState, Condition(() => TargetExists() == false));
            behaviourStateMachine.AddTransition(shootingState, shootCooldownState, Condition(() => entity.InShootProcess.Value == false));

            behaviourStateMachine.AddTransition(shootCooldownState, shootingState,
                Condition(() => IsCooldownElapsed() && TargetExists() && IsAimedAtTarget()));

            behaviourStateMachine.AddTransition(shootCooldownState, rotatingToTargetState,
                Condition(() => IsCooldownElapsed() && TargetExists() && IsAimedAtTarget() == false));

            behaviourStateMachine.AddTransition(shootCooldownState, idleState,
                Condition(() => IsCooldownElapsed() && TargetExists() == false));

            ITargetSelector targetSelector = new TargetSelector(entity,
                TargetComparisonConditions.ClosestToSource,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.CanTakeDamage,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.BelongsToAnyFollowingTeam(new List<Team>(config.DamagingTeams)),
                TargetSelectorConditions.WithinRange(config.DetectionRadius));

            FindTargetState findTargetState = new(targetSelector, _entitiesLiveContext, entity);

            return CreateBrainStateMachine(findTargetState, behaviourStateMachine);
        }

        private AIStateMachine CreateToxicSplashStateMachine(Entity entity)
        {
            EmptyState emptyState = new();
            ToxicSplashActiveState activeState = new(entity);
            DieState dieState = new(entity);

            AIStateMachine behaviourStateMachine = new();

            behaviourStateMachine.AddState(emptyState);
            behaviourStateMachine.AddState(activeState);
            behaviourStateMachine.AddState(dieState);

            behaviourStateMachine.AddTransition(emptyState, activeState, Condition(() => entity.IsDead.Value == false));

            behaviourStateMachine.AddTransition(activeState, dieState,
                Condition(() => entity.WavesLifetimeCurrentTime.Value >= entity.WavesLifetimeInitialTime.Value));

            return CreateBrainStateMachine(behaviourStateMachine);
        }

        public IBrain CreateRangedEnemyBrainsFor(Entity entity)
        {
            AIStateMachine stateMachine = CreateRangedEnemyStateMachine(entity);
            StateMachineBrain stateMachineBrain = new(stateMachine);

            _brainsContext.SetFor(entity, stateMachineBrain);

            return stateMachineBrain;
        }

        private AIStateMachine CreateRangedEnemyStateMachine(Entity entity)
        {
            EmptyState emptyState = new();
            WalkingToTargetState walkingToTargetState = new(entity);
            ShootingState shootingState = new(entity);
            ShootCooldownState shootCooldownState = new(entity);

            bool IsAlive()
            {
                return entity.IsDead.Value == false;
            }

            bool IsTargetInReach()
            {
                return entity.HasTarget.Value && entity.DistanceToTarget.Value <= entity.TargetReachDistance.Value;
            }

            bool IsTargetOutOfReach()
            {
                return entity.HasTarget.Value && entity.DistanceToTarget.Value > entity.TargetReachDistance.Value;
            }

            bool IsCooldownElapsed()
            {
                return entity.ShootCooldownCurrentTime.Value >= entity.ShootCooldownInitialTime.Value;
            }

            ICondition toWalkingCondition = new CompositeCondition()
                .Add(new FuncCondition(IsTargetOutOfReach))
                .Add(new FuncCondition(IsAlive));

            ICondition toShootingCondition = new CompositeCondition()
                .Add(new FuncCondition(IsTargetInReach))
                .Add(new FuncCondition(IsAlive));

            ICondition toEmptyOnNoTargetOrDeathCondition = new CompositeCondition(LogicOperations.Or())
                .Add(new FuncCondition(() => entity.HasTarget.Value == false))
                .Add(new FuncCondition(() => entity.IsDead.Value));

            ICondition shootingToCooldownCondition = new CompositeCondition()
                .Add(new FuncCondition(() => entity.InShootProcess.Value == false))
                .Add(new FuncCondition(IsAlive));

            ICondition cooldownToShootingCondition = new CompositeCondition()
                .Add(new FuncCondition(IsCooldownElapsed))
                .Add(new FuncCondition(IsTargetInReach))
                .Add(new FuncCondition(IsAlive));

            ICondition cooldownToWalkingCondition = new CompositeCondition()
                .Add(new FuncCondition(IsCooldownElapsed))
                .Add(new FuncCondition(IsTargetOutOfReach))
                .Add(new FuncCondition(IsAlive));

            ICondition cooldownToEmptyCondition = new CompositeCondition(LogicOperations.Or())
                .Add(new FuncCondition(() => entity.IsDead.Value))
                .Add(new FuncCondition(() => IsCooldownElapsed() && entity.HasTarget.Value == false));

            AIStateMachine behaviourStateMachine = new();

            behaviourStateMachine.AddState(emptyState);
            behaviourStateMachine.AddState(walkingToTargetState);
            behaviourStateMachine.AddState(shootingState);
            behaviourStateMachine.AddState(shootCooldownState);

            behaviourStateMachine.AddTransition(emptyState, walkingToTargetState, toWalkingCondition);
            behaviourStateMachine.AddTransition(emptyState, shootingState, toShootingCondition);

            behaviourStateMachine.AddTransition(walkingToTargetState, emptyState, toEmptyOnNoTargetOrDeathCondition);
            behaviourStateMachine.AddTransition(walkingToTargetState, shootingState, toShootingCondition);

            behaviourStateMachine.AddTransition(shootingState, emptyState, toEmptyOnNoTargetOrDeathCondition);
            behaviourStateMachine.AddTransition(shootingState, shootCooldownState, shootingToCooldownCondition);

            behaviourStateMachine.AddTransition(shootCooldownState, emptyState, cooldownToEmptyCondition);
            behaviourStateMachine.AddTransition(shootCooldownState, shootingState, cooldownToShootingCondition);
            behaviourStateMachine.AddTransition(shootCooldownState, walkingToTargetState, cooldownToWalkingCondition);

            AIParallelState parallelState = new(CreateFindTargetState(entity), behaviourStateMachine);

            AIStateMachine enemyBrainStateMachine = new();
            enemyBrainStateMachine.AddState(parallelState);

            return enemyBrainStateMachine;
        }

        private AIStateMachine CreateEnemyStateMachine(Entity entity)
        {
            EmptyState emptyState = new();

            WalkingToTargetState walkingToTargetState = new(entity);
            ExplosionState explosionState = new(entity);

            ICondition emptyToWalkingToTargetStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.HasTarget.Value))
                    .Add(new FuncCondition(() => entity.IsDead.Value == false))
                ;

            ICondition emptyToExplosionStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.HasTarget.Value))
                    .Add(new FuncCondition(() => entity.DistanceToTarget.Value <= entity.TargetReachDistance.Value))
                    .Add(new FuncCondition(() => entity.IsDead.Value == false))
                ;

            ICondition walkingToTargetToExplosionStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => entity.HasTarget.Value))
                    .Add(new FuncCondition(() => entity.DistanceToTarget.Value <= entity.TargetReachDistance.Value))
                    .Add(new FuncCondition(() => entity.IsDead.Value == false))
                ;

            ICondition walkingToTargetToEmptyStateCondition = new CompositeCondition(LogicOperations.Or())
                    .Add(new FuncCondition(() => entity.HasTarget.Value == false))
                    .Add(new FuncCondition(() => entity.IsDead.Value))
                ;

            ICondition explosionToEmptyStateCondition = new CompositeCondition()
                .Add(new FuncCondition(() => entity.IsDead.Value));

            AIStateMachine behaviourStateMachine = new();

            behaviourStateMachine.AddState(emptyState);
            behaviourStateMachine.AddState(walkingToTargetState);
            behaviourStateMachine.AddState(explosionState);

            behaviourStateMachine.AddTransition(emptyState, walkingToTargetState, emptyToWalkingToTargetStateCondition);
            behaviourStateMachine.AddTransition(emptyState, explosionState, emptyToExplosionStateCondition);
            behaviourStateMachine.AddTransition(walkingToTargetState, explosionState, walkingToTargetToExplosionStateCondition);
            behaviourStateMachine.AddTransition(walkingToTargetState, emptyState, walkingToTargetToEmptyStateCondition);
            behaviourStateMachine.AddTransition(explosionState, emptyState, explosionToEmptyStateCondition);

            AIParallelState parallelState = new(CreateFindTargetState(entity), behaviourStateMachine);

            AIStateMachine enemyBrainStateMachine = new();
            enemyBrainStateMachine.AddState(parallelState);

            return enemyBrainStateMachine;
        }

        private FindTargetState CreateFindTargetState(Entity entity)
        {
            ITargetSelector targetSelector = new TargetSelector(
                entity,
                TargetComparisonConditions.ClosestToSource,
                TargetSelectorConditions.IsDefensiveBuilding,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.CanTakeDamage);

            return new FindTargetState(targetSelector, _entitiesLiveContext, entity);
        }
    }
}