#region

using Runtime.Configs.Abilities;
using Runtime.Configs.Wallet;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Abilities;
using Runtime.Meta.Statistics;
using Runtime.Meta.Wallet;
using Runtime.UI.AbilitiesShop;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Wallet;
using Runtime.UI.WinLossCount;
using Runtime.Utilities.Reactive;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.CoroutinesPerformer;

#endregion

namespace Runtime.UI
{
    public class ProjectPresentersFactory
    {
        private readonly DIContainer _container;

        public ProjectPresentersFactory(DIContainer container)
        {
            _container = container;
        }

        public CurrencyPresenter CreateCurrencyPresenter(IconTextView view, IReadonlyVariable<int> currency, CurrencyTypes currencyType)
        {
            return new CurrencyPresenter(view, currency, currencyType, _container.Resolve<ConfigProviderService>().GetConfig<CurrencyIconConfig>());
        }

        public WalletPresenter CreateWalletPresenter(IconTextListView view)
        {
            return new WalletPresenter(_container.Resolve<WalletService>(), this, _container.Resolve<ViewFactory>(), view);
        }

        public DoubleTextPresenter<T> CreateDoubleTextPresenter<T>(DoubleTextView view, IReadonlyVariable<T> variable, string name)
        {
            return new DoubleTextPresenter<T>(view, variable, name);
        }

        public WinLossPresenter CreateWinLossPresenter(DoubleTextListView view)
        {
            return new WinLossPresenter(view,
                _container.Resolve<ProjectPresentersFactory>(),
                _container.Resolve<WinLossStatistics>(),
                _container.Resolve<ViewFactory>());
        }

        public AbilitiesShopPopupPresenter CreateAbilitiesShopPopupPresenter(AbilitiesShopPopupView view)
        {
            return new AbilitiesShopPopupPresenter(view,
                _container.Resolve<AbilitiesService>(),
                this,
                _container.Resolve<ViewFactory>(),
                _container.Resolve<ICoroutinesPerformer>());
        }

        public AbilityShopItemPresenter CreateAbilityShopItemPresenter(AbilityShopItemView view, AbilityConfig config)
        {
            return new AbilityShopItemPresenter(view, config, _container.Resolve<AbilitiesService>(), this);
        }
    }
}