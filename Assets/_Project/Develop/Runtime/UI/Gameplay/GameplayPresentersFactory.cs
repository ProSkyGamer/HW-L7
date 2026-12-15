#region

using Runtime.Configs.Wallet;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Gameplay.Features.ToxicSplashFeature;
using Runtime.Gameplay.Features.TurretsFeature;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Gameplay.ResultPopups;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly DIContainer _container;
        private readonly GameplaySceneArgs _gameplaySceneArgs;

        public GameplayPresentersFactory(DIContainer container, GameplaySceneArgs gameplaySceneArgs)
        {
            _gameplaySceneArgs = gameplaySceneArgs;
            _container = container;
        }

        public GameplayScreenPresenter CreateGameplayScreenPresenter(GameplayScreenView view)
        {
            return new GameplayScreenPresenter(view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<GameplayPresentersFactory>(),
                _container.Resolve<WalletService>(),
                _container.Resolve<PreparationTriggerService>(),
                _container.Resolve<MinesPlacementSystem>(),
                _gameplaySceneArgs.LevelConfig.MinePlacementConfig,
                _container.Resolve<ToxicSplashPlacementSystem>(),
                _gameplaySceneArgs.LevelConfig.ToxicSplashPlacementConfig,
                _container.Resolve<TurretsPlacementSystem>(),
                _gameplaySceneArgs.LevelConfig.TurretPlacementConfig,
                _container.Resolve<ViewFactory>(),
                _container.Resolve<ConfigProviderService>().GetConfig<CurrencyIconConfig>());
        }

        public TotalWavesPresenter CreateTotalWavesPresenter(IconTextView view)
        {
            return new TotalWavesPresenter(view,
                _container.Resolve<StageProviderService>());
        }

        public CurrentGameplayStageStatusPresenter CreateCurrentGameplayStageStatusPresenter(DoubleIconTextView view)
        {
            return new CurrentGameplayStageStatusPresenter(view, _container.Resolve<StageProviderService>());
        }

        public DefeatPopupPresenter CreateDefeatPopupPresenter(DefeatPopupView view)
        {
            return new DefeatPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), view, _container.Resolve<SceneSwitcherService>());
        }

        public WinPopupPresenter CreateWinPopupPresenter(WinPopupView view)
        {
            return new WinPopupPresenter(_container.Resolve<ICoroutinesPerformer>(),
                view,
                _container.Resolve<SceneSwitcherService>(),
                _gameplaySceneArgs,
                _container.Resolve<ViewFactory>(),
                _container.Resolve<ProjectPresentersFactory>());
        }
    }
}