#region

using System;
using Runtime.Configs.Abilities;
using Runtime.Configs.Wallet;
using Runtime.Meta.Abilities;
using Runtime.UI.Core;
using Runtime.UI.Wallet;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.UI.AbilitiesShop
{
    public class AbilityShopItemPresenter : IPresenter
    {
        private readonly AbilityShopItemView _view;
        private readonly AbilityConfig _config;
        private readonly AbilitiesService _abilitiesService;
        private readonly ProjectPresentersFactory _presentersFactory;

        private CurrencyPresenter _costPresenter;

        private IDisposable _levelSubscription;
        private IDisposable _upgradedSubscription;

        public AbilityShopItemPresenter(AbilityShopItemView view, AbilityConfig config, AbilitiesService abilitiesService,
            ProjectPresentersFactory presentersFactory)
        {
            _view = view;
            _config = config;
            _abilitiesService = abilitiesService;
            _presentersFactory = presentersFactory;
        }

        public void Initialize()
        {
            _view.UpgradeClicked += OnUpgradeClicked;

            _levelSubscription = _abilitiesService.GetLevel(_config).Subscribe(OnLevelChanged);
            _upgradedSubscription = _abilitiesService.Upgraded.Subscribe(Refresh);

            Refresh();
        }

        private void OnLevelChanged(int oldValue, int newValue)
        {
            Refresh();
        }

        private void OnUpgradeClicked()
        {
            _abilitiesService.TryUpgrade(_config);
        }

        private void Refresh()
        {
            int level = _abilitiesService.GetLevel(_config).Value;
            bool isMaxLevel = _abilitiesService.IsMaxLevel(_config);

            _view.SetIcon(_config.Icon);
            _view.SetLevelText($"Lv. {level}/{_config.MaxLevel}");
            _view.SetDescription(_config.GetDescription(isMaxLevel ? level : level + 1));

            if (isMaxLevel)
            {
                DisposeCostPresenter();
                _view.ShowMaxLevel();

                return;
            }

            UpdateCost(_abilitiesService.GetNextLevelCost(_config));

            _view.SetUpgradeButtonText(level == 0 ? "Buy" : "Upgrade");
            _view.SetUpgradeInteractable(_abilitiesService.CanUpgrade(_config));
            _view.ShowUpgrade();
        }

        private void UpdateCost(CurrencyData cost)
        {
            DisposeCostPresenter();

            _costPresenter = _presentersFactory.CreateCurrencyPresenter(_view.CostView, new ReactiveVariable<int>(cost.Amount), cost.CurrencyType);
            _costPresenter.Initialize();
        }

        private void DisposeCostPresenter()
        {
            _costPresenter?.Dispose();
            _costPresenter = null;
        }

        public void Dispose()
        {
            _view.UpgradeClicked -= OnUpgradeClicked;

            _levelSubscription?.Dispose();
            _upgradedSubscription?.Dispose();

            DisposeCostPresenter();
        }
    }
}
