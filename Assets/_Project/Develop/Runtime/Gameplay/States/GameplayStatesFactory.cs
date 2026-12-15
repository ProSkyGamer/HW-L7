#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.AbilitiesFeature;
using Runtime.Gameplay.Features.AI.States;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.ImmediateExplosionFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Gameplay.Features.UtilityPlacement;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Statistics;
using Runtime.Meta.Wallet;
using Runtime.UI.Gameplay;
using Runtime.Utility.Conditions;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves.DataProviders;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.Gameplay.States
{
    public class GameplayStatesFactory
    {
        private readonly DIContainer _container;
        private readonly GameplaySceneArgs _gameplaySceneArgs;

        public GameplayStatesFactory(DIContainer container, GameplaySceneArgs gameplaySceneArgs)
        {
            _container = container;
            _gameplaySceneArgs = gameplaySceneArgs;
        }

        public GameplayStateMachine CreateGameplayStateMachine()
        {
            StageProviderService stageProviderService = _container.Resolve<StageProviderService>();
            PreparationTiggerService preparationTiggerService = _container.Resolve<PreparationTiggerService>();
            DefensiveBuildingHolder defensiveBuildingHolder = _container.Resolve<DefensiveBuildingHolder>();

            WaitingForGameStartState awaitingForGameStartState = CreateWaitingForGameStartState(_gameplaySceneArgs);
            GameplayStateMachine coreLoopState = CreateCoreLoopState();
            LoseState loseState = CreateLoseState();
            WinState winState = CreateWinState(_gameplaySceneArgs);

            ICondition awaitingForGameStartToCoreLoopStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => preparationTiggerService.CanContinue))
                ;

            ICondition coreLoopToWinStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => preparationTiggerService.CanContinue))
                    .Add(new FuncCondition(() => stageProviderService.HasNextStage() == false))
                    .Add(new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResult.Completed))
                ;

            ICondition coreLoopToLoseStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => defensiveBuildingHolder.DefensiveBuildingEntity.IsDead.Value))
                ;

            GameplayStateMachine gameplayStateMachine = new();

            gameplayStateMachine.AddState(awaitingForGameStartState);
            gameplayStateMachine.AddState(coreLoopState);
            gameplayStateMachine.AddState(loseState);
            gameplayStateMachine.AddState(winState);

            gameplayStateMachine.AddTransition(awaitingForGameStartState, coreLoopState, awaitingForGameStartToCoreLoopStateCondition);
            gameplayStateMachine.AddTransition(coreLoopState, winState, coreLoopToWinStateCondition);
            gameplayStateMachine.AddTransition(coreLoopState, loseState, coreLoopToLoseStateCondition);

            return gameplayStateMachine;
        }

        public GameplayStateMachine CreateCoreLoopState()
        {
            StageProcessState stageProcessState = CreateStageProcessState();
            PreparationState preparationState = CreatePreparationState();
            UtilityPlacementPlacementState utilityPlacementState = CreateUtilityPlacementPlacement();

            AIParallelState parallelState = new(preparationState, utilityPlacementState);

            GameplayStateMachine coreLoopState = new();

            coreLoopState.AddState(stageProcessState);
            coreLoopState.AddState(parallelState);

            StageProviderService stageProviderService = _container.Resolve<StageProviderService>();
            PreparationTiggerService preparationTiggerService = _container.Resolve<PreparationTiggerService>();

            ICondition stageProcessToPreparationStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResult.Completed))
                ;

            ICondition preparationToStageProcessStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => stageProviderService.HasNextStage()))
                    .Add(new FuncCondition(() => preparationTiggerService.CanContinue))
                ;

            coreLoopState.AddTransition(stageProcessState, parallelState, stageProcessToPreparationStateCondition);
            coreLoopState.AddTransition(parallelState, stageProcessState, preparationToStageProcessStateCondition);

            return coreLoopState;
        }

        public WaitingForGameStartState CreateWaitingForGameStartState(GameplaySceneArgs gameplaySceneArgs)
        {
<<<<<<< Updated upstream
            return new WaitingForGameStartState(_container.Resolve<PreparationTiggerService>(), _container.Resolve<DefensiveBuildingFactory>(),
                gameplaySceneArgs.LevelConfig.DefensiveBuildingConfig);
=======
            return new WaitingForGameStartState(_container.Resolve<PreparationTriggerService>(), _container.Resolve<DefensiveBuildingFactory>(),
                gameplaySceneArgs.LevelConfig.DefensiveBuildingConfig,
                _container.Resolve<PermanentAbilitiesRunner>());
        }

        public UtilityPlacementPlacementState CreateUtilityPlacementPlacement()
        {
            return new UtilityPlacementPlacementState(
                _container.Resolve<UtilityPlacementSystem>());
>>>>>>> Stashed changes
        }

        public PreparationState CreatePreparationState()
        {
<<<<<<< Updated upstream
            return new PreparationState(_container.Resolve<PreparationTiggerService>(),
                _container.Resolve<MinesPlacementSystem>());
=======
            return new PreparationState(_container.Resolve<PreparationTriggerService>(),
                _container.Resolve<EntitiesLiveContext>());
>>>>>>> Stashed changes
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_container.Resolve<StageProviderService>(),
                _container.Resolve<ImmediateExplosionSystem>());
        }

        public LoseState CreateLoseState()
        {
            return new LoseState(_container.Resolve<PermanentAbilitiesRunner>(),
                _container.Resolve<WinLossStatistics>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<GameplayPopupService>());
        }

        public WinState CreateWinState(GameplaySceneArgs gameplaySceneArgs)
        {
            return new WinState(_container.Resolve<PermanentAbilitiesRunner>(),
                _container.Resolve<WalletService>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<ICoroutinesPerformer>(),
                gameplaySceneArgs,
                _container.Resolve<WinLossStatistics>(),
                _container.Resolve<GameplayPopupService>());
        }
    }
}