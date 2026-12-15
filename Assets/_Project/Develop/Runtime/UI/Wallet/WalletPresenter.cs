#region

using System.Collections.Generic;
using Runtime.Meta.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Core;

#endregion

namespace Runtime.UI.Wallet
{
    public class WalletPresenter : IPresenter
    {
        private readonly WalletService _walletService;
        private readonly ProjectPresentersFactory _projectsPresentersFactory;
        private readonly ViewFactory _viewFactory;

        private readonly IconTextListView _listView;

        private readonly List<CurrencyPresenter> _currencyPresenters = new();

        public WalletPresenter(WalletService walletService, ProjectPresentersFactory projectsPresentersFactory, ViewFactory viewFactory,
            IconTextListView listView)
        {
            _walletService = walletService;
            _projectsPresentersFactory = projectsPresentersFactory;
            _viewFactory = viewFactory;
            _listView = listView;
        }

        public void Initialize()
        {
            foreach (CurrencyTypes availableCurrency in _walletService.AvailableCurrencies)
            {
                IconTextView currencyView = _viewFactory.CreateView<IconTextView>(ViewIDs.CurrencyView, _listView.transform);

                _listView.AddElement(currencyView);

                CurrencyPresenter currencyPresenter =
                    _projectsPresentersFactory.CreateCurrencyPresenter(currencyView, _walletService.GetCurrency(availableCurrency),
                        availableCurrency);

                _currencyPresenters.Add(currencyPresenter);

                currencyPresenter.Initialize();
            }
        }

        public void Dispose()
        {
            foreach (CurrencyPresenter currencyPresenter in _currencyPresenters)
            {
                _listView.RemoveElement(currencyPresenter.View);
                _viewFactory.ReleaseView(currencyPresenter.View);
                currencyPresenter.Dispose();
            }

            _currencyPresenters.Clear();
        }
    }
}