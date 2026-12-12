#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Infrastructure.DI;
using Runtime.Utility.Conditions;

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

            ITargetSelector targetSelector = new TargetSelector(
                entity,
                TargetComparisonConditions.ClosestToSource,
                TargetSelectorConditions.IsDefensiveBuilding,
                TargetSelectorConditions.HasHealth,
                TargetSelectorConditions.NotDead,
                TargetSelectorConditions.NotSource,
                TargetSelectorConditions.CanTakeDamage);

            FindTargetState findTargetState = new(targetSelector, _entitiesLiveContext, entity);

            AIParallelState parallelState = new(findTargetState, behaviourStateMachine);

            AIStateMachine enemyBrainStateMachine = new();
            enemyBrainStateMachine.AddState(parallelState);

            return enemyBrainStateMachine;
        }
    }
}