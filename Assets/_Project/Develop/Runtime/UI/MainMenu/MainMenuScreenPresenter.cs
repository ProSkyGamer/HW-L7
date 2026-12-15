#region

using System.Collections.Generic;
using Runtime.UI.Core;
using Runtime.UI.Wallet;
using Runtime.UI.WinLossCount;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.UI.MainMenu
{
    public class MainMenuScreenPresenter : IPresenter
    {
        private readonly MainMenuScreenView _view;
        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly LevelLoadingService _levelLoadingService;
        private readonly MainMenuPopupService _mainMenuPopupService;

        private readonly List<IPresenter> _presenters = new();

        public MainMenuScreenPresenter(MainMenuScreenView view, ProjectPresentersFactory projectPresentersFactory,
            LevelLoadingService levelLoadingService, MainMenuPopupService mainMenuPopupService)
        {
            _view = view;
            _projectPresentersFactory = projectPresentersFactory;
            _levelLoadingService = levelLoadingService;
            _mainMenuPopupService = mainMenuPopupService;
        }

        public void Initialize()
        {
            CreateWallet();
            CreateWinLoss();

            _view.PlayButtonPressed += OnPlayButtonPressed;
            _view.ShopButtonPressed += OnShopButtonPressed;

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }
        }

        private void OnShopButtonPressed()
        {
            _mainMenuPopupService.OpenAbilitiesShop();
        }

        private void OnPlayButtonPressed()
        {
            _levelLoadingService.LoadRandom();
        }

        private void CreateWallet()
        {
            WalletPresenter walletPresenter = _projectPresentersFactory.CreateWalletPresenter(_view.WalletView);
            _presenters.Add(walletPresenter);
        }

        private void CreateWinLoss()
        {
            WinLossPresenter winLossPresenter = _projectPresentersFactory.CreateWinLossPresenter(_view.WinLossView);
            _presenters.Add(winLossPresenter);
        }

        public void Dispose()
        {
            _view.PlayButtonPressed -= OnPlayButtonPressed;
            _view.ShopButtonPressed -= OnShopButtonPressed;

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Dispose();
            }
        }
    }
}