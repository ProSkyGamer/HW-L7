#region

using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.ImmediateExplosionFeature;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.StagesFeature;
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

            GameplayStateMachine coreLoopState = new();

            coreLoopState.AddState(stageProcessState);
            coreLoopState.AddState(preparationState);

            StageProviderService stageProviderService = _container.Resolve<StageProviderService>();
            PreparationTiggerService preparationTiggerService = _container.Resolve<PreparationTiggerService>();

            ICondition stageProcessToPreparationStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => stageProviderService.CurrentStageResult.Value == StageResult.Completed))
                ;

            ICondition preparationToStageProcessStateCondition = new CompositeCondition()
                    .Add(new FuncCondition(() => stageProviderService.HasNextStage()))
                    .Add(new FuncCondition(() => preparationTiggerService.CanContinue))
                ;

            coreLoopState.AddTransition(stageProcessState, preparationState, stageProcessToPreparationStateCondition);
            coreLoopState.AddTransition(preparationState, stageProcessState, preparationToStageProcessStateCondition);

            return coreLoopState;
        }

        public WaitingForGameStartState CreateWaitingForGameStartState(GameplaySceneArgs gameplaySceneArgs)
        {
            return new WaitingForGameStartState(_container.Resolve<PreparationTiggerService>(), _container.Resolve<DefensiveBuildingFactory>(),
                gameplaySceneArgs.LevelConfig.DefensiveBuildingConfig);
        }

        public PreparationState CreatePreparationState()
        {
            return new PreparationState(_container.Resolve<PreparationTiggerService>(),
                _container.Resolve<MinesPlacementSystem>());
        }

        public StageProcessState CreateStageProcessState()
        {
            return new StageProcessState(_container.Resolve<StageProviderService>(),
                _container.Resolve<ImmediateExplosionSystem>());
        }

        public LoseState CreateLoseState()
        {
            return new LoseState(_container.Resolve<WinLossStatistics>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<GameplayPopupService>());
        }

        public WinState CreateWinState(GameplaySceneArgs gameplaySceneArgs)
        {
            return new WinState(_container.Resolve<WalletService>(),
                _container.Resolve<PlayerDataProvider>(),
                _container.Resolve<ICoroutinesPerformer>(),
                _container.Resolve<WinLossStatistics>(),
                gameplaySceneArgs,
                _container.Resolve<GameplayPopupService>());
        }
    }
}