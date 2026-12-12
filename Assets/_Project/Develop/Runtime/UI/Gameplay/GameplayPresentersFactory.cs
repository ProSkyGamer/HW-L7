#region

using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Gameplay.ResultPopups;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayPresentersFactory
    {
        private readonly DIContainer _container;

        public GameplayPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public GameplayScreenPresenter CreateGameplayScreenPresenter(GameplayScreenView view)
        {
            return new GameplayScreenPresenter(view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<GameplayPresentersFactory>(),
                _container.Resolve<WalletService>());
        }

        public TotalWavesPresenter CreateTotalWavesPresenter(IconTextView view)
        {
            return new TotalWavesPresenter(view,
                _container.Resolve<StageProviderService>());
        }

        public DefeatPopupPresenter CreateDefeatPopupPresenter(DefeatPopupView view)
        {
            return new DefeatPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), view, _container.Resolve<SceneSwitcherService>());
        }

        public WinPopupPresenter CreateWinPopupPresenter(WinPopupView view)
        {
            return new WinPopupPresenter(_container.Resolve<ICoroutinesPerformer>(), view, _container.Resolve<SceneSwitcherService>());
        }
    }
}