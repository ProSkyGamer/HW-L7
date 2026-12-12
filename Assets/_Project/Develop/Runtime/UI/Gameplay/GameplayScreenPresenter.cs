#region

using System.Collections.Generic;
using Runtime.Meta.Wallet;
using Runtime.UI.Core;
using Runtime.UI.Wallet;

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _view;
        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;
        private readonly WalletService _walletService;

        private readonly List<IPresenter> _presenters = new();

        public GameplayScreenPresenter(GameplayScreenView view, ProjectPresentersFactory projectPresentersFactory,
            GameplayPresentersFactory gameplayPresentersFactory, WalletService walletService)
        {
            _view = view;
            _projectPresentersFactory = projectPresentersFactory;
            _gameplayPresentersFactory = gameplayPresentersFactory;
            _walletService = walletService;
        }

        public void Initialize()
        {
            CreateCurrentWavesView();
            CreateGoldCurrencyView();

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }
        }

        private void CreateCurrentWavesView()
        {
            TotalWavesPresenter currentWavesPresenter = _gameplayPresentersFactory.CreateTotalWavesPresenter(_view.WavesCountView);
            _presenters.Add(currentWavesPresenter);
        }

        private void CreateGoldCurrencyView()
        {
            CurrencyPresenter currencyPresenter = _projectPresentersFactory.CreateCurrencyPresenter(_view.GoldCountView,
                _walletService.GetCurrency(CurrencyTypes.Gold), CurrencyTypes.Gold);

            _presenters.Add(currencyPresenter);
        }

        public void Dispose()
        {
        }
    }
}