#region

#region

#region

using UnityEngine;

#region

using System;
using System.Collections.Generic;

#endregion

#region

using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.ToxicSplashFeature;
using Runtime.Gameplay.Features.TurretsFeature;

#endregion

#region

using Runtime.Meta.Wallet;
using Runtime.UI.Core;
using Runtime.UI.Wallet;

#endregion

#endregion

#endregion

#endregion

namespace Runtime.UI.Gameplay
{
    public class GameplayScreenPresenter : IPresenter
    {
        private readonly GameplayScreenView _view;
        private readonly ViewFactory _viewFactory;
        private readonly ProjectPresentersFactory _projectPresentersFactory;
        private readonly GameplayPresentersFactory _gameplayPresentersFactory;

        private readonly WalletService _walletService;
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly MinesPlacementSystem _minesPlacementSystem;
        private readonly MinePlacementConfig _minePlacementConfig;
        private readonly ToxicSplashPlacementSystem _toxicSplashPlacementSystem;
        private readonly ToxicSplashPlacementConfig _toxicSplashPlacementConfig;
        private readonly TurretsPlacementSystem _turretsPlacementSystem;
        private readonly TurretPlacementConfig _turretPlacementConfig;
        private readonly CurrencyIconConfig _currencyIconConfig;

        private ButtonView _minePlacementButton;
        private ButtonView _turretPlacementButton;
        private ButtonView _toxicSplashPlacementButton;

        private readonly List<IPresenter> _presenters = new();

        private readonly List<IDisposable> _disposables = new();

        public GameplayScreenPresenter(GameplayScreenView view, ProjectPresentersFactory projectPresentersFactory,
            GameplayPresentersFactory gameplayPresentersFactory, WalletService walletService, PreparationTriggerService preparationTriggerService,
            MinesPlacementSystem minesPlacementSystem, MinePlacementConfig minePlacementConfig, ToxicSplashPlacementSystem toxicSplashPlacementSystem,
            ToxicSplashPlacementConfig toxicSplashPlacementConfig, TurretsPlacementSystem turretsPlacementSystem,
            TurretPlacementConfig turretPlacementConfig, ViewFactory viewFactory, CurrencyIconConfig currencyIconConfig)
        {
            _view = view;
            _projectPresentersFactory = projectPresentersFactory;
            _gameplayPresentersFactory = gameplayPresentersFactory;
            _walletService = walletService;
            _preparationTriggerService = preparationTriggerService;
            _minesPlacementSystem = minesPlacementSystem;
            _minePlacementConfig = minePlacementConfig;
            _toxicSplashPlacementSystem = toxicSplashPlacementSystem;
            _toxicSplashPlacementConfig = toxicSplashPlacementConfig;
            _turretsPlacementSystem = turretsPlacementSystem;
            _turretPlacementConfig = turretPlacementConfig;
            _viewFactory = viewFactory;
            _currencyIconConfig = currencyIconConfig;
        }

        public void Initialize()
        {
            CreateCurrentWavesView();
            CreateGoldCurrencyView();

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }

            _view.StartNextWaveButtonPressed += OnStartNextWaveButtonPressed;

            IDisposable isTriggeredSubscription = _preparationTriggerService.IsTriggered.Subscribe(OnIsTriggeredChanged);
            _view.ChangeNextWaveButtonVisibility(_preparationTriggerService.IsTriggered.Value);
            _disposables.Add(isTriggeredSubscription);

            // даже не спрашивай почему тут 3 огромных практически одинаковых метода
            // у меня нет сил думать как это сделать в один общий класс
            CreateMinesPlacementButton();
            CreateToxicSplashPlacementButton();
            CreateTurretsPlacementButton();
        }

        private void CreateMinesPlacementButton()
        {
            _minePlacementButton = _viewFactory.CreateView<ButtonView>(ViewIDs.ButtonView, _view.PlacementButtonListView.transform);

            _minePlacementButton.SetupVisuals(_currencyIconConfig.GetIcon(_minePlacementConfig.Currency.CurrencyType),
                _minePlacementConfig.Currency.Amount.ToString(), _minePlacementConfig.Icon);

            _view.PlacementButtonListView.AddElement(_minePlacementButton);

            IDisposable placementStateSubscription = _minesPlacementSystem.IsInPlacementState.Subscribe(OnIsMinesInPlacementStateChanged);
            _disposables.Add(placementStateSubscription);
            _minePlacementButton.ChangeSelectedState(_minesPlacementSystem.IsInPlacementState.Value);

            IDisposable canPlacementStateBeActivatedSubscription =
                _minesPlacementSystem.CanBeActivated.Subscribe(OnMinesCanPlacementStateCanBeActivatedChanged);

            _disposables.Add(canPlacementStateBeActivatedSubscription);
            _minePlacementButton.ChangeVisualsDisplayState(_minesPlacementSystem.CanBeActivated.Value);

            IDisposable currencyChanged = _walletService.GetCurrency(_minePlacementConfig.Currency.CurrencyType).Subscribe(OnMinesCurrencyChanged);
            _disposables.Add(currencyChanged);

            _minePlacementButton.ChangeLockedState(_walletService.GetCurrency(_minePlacementConfig.Currency.CurrencyType).Value >=
                                                   _minePlacementConfig.Currency.Amount);

            _minePlacementButton.ButtonClicked += MinePlacementButtonOnButtonClicked;
        }

        private void MinePlacementButtonOnButtonClicked()
        {
            _minesPlacementSystem.SwitchPlacementState(!_minesPlacementSystem.IsInPlacementState.Value);
        }

        private void OnMinesCurrencyChanged(int arg1, int newValue)
        {
            _minePlacementButton.ChangeLockedState(newValue >= _minePlacementConfig.Currency.Amount);
        }

        private void CreateToxicSplashPlacementButton()
        {
            _toxicSplashPlacementButton = _viewFactory.CreateView<ButtonView>(ViewIDs.ButtonView, _view.PlacementButtonListView.transform);

            Debug.Log($"{_toxicSplashPlacementButton} {_currencyIconConfig} {_toxicSplashPlacementConfig.Currency.CurrencyType}");

            _toxicSplashPlacementButton.SetupVisuals(_currencyIconConfig.GetIcon(_toxicSplashPlacementConfig.Currency.CurrencyType),
                _toxicSplashPlacementConfig.Currency.Amount.ToString(), _toxicSplashPlacementConfig.Icon);

            _view.PlacementButtonListView.AddElement(_toxicSplashPlacementButton);

            IDisposable placementStateSubscription = _toxicSplashPlacementSystem.IsInPlacementState.Subscribe(OnIsToxicInPlacementStateChanged);
            _disposables.Add(placementStateSubscription);
            _toxicSplashPlacementButton.ChangeSelectedState(_toxicSplashPlacementSystem.IsInPlacementState.Value);

            IDisposable canPlacementStateBeActivatedSubscription =
                _toxicSplashPlacementSystem.CanBeActivated.Subscribe(OnToxicCanPlacementStateCanBeActivatedChanged);

            _disposables.Add(canPlacementStateBeActivatedSubscription);
            _toxicSplashPlacementButton.ChangeVisualsDisplayState(_toxicSplashPlacementSystem.CanBeActivated.Value);

            IDisposable currencyChanged =
                _walletService.GetCurrency(_toxicSplashPlacementConfig.Currency.CurrencyType).Subscribe(OnToxicCurrencyChanged);

            _disposables.Add(currencyChanged);

            _toxicSplashPlacementButton.ChangeLockedState(_walletService.GetCurrency(_toxicSplashPlacementConfig.Currency.CurrencyType).Value >=
                                                          _toxicSplashPlacementConfig.Currency.Amount);

            _toxicSplashPlacementButton.ButtonClicked += ToxicPlacementButtonOnButtonClicked;
        }

        private void ToxicPlacementButtonOnButtonClicked()
        {
            _toxicSplashPlacementSystem.SwitchPlacementState(!_toxicSplashPlacementSystem.IsInPlacementState.Value);
        }

        private void OnToxicCurrencyChanged(int arg1, int newValue)
        {
            _toxicSplashPlacementButton.ChangeLockedState(newValue >= _minePlacementConfig.Currency.Amount);
        }

        private void CreateTurretsPlacementButton()
        {
            _turretPlacementButton = _viewFactory.CreateView<ButtonView>(ViewIDs.ButtonView, _view.PlacementButtonListView.transform);

            _turretPlacementButton.SetupVisuals(_currencyIconConfig.GetIcon(_turretPlacementConfig.Currency.CurrencyType),
                _turretPlacementConfig.Currency.Amount.ToString(), _turretPlacementConfig.Icon);

            _view.PlacementButtonListView.AddElement(_turretPlacementButton);

            IDisposable placementStateSubscription = _turretsPlacementSystem.IsInPlacementState.Subscribe(OnIsTurretsInPlacementStateChanged);
            _disposables.Add(placementStateSubscription);
            _turretPlacementButton.ChangeSelectedState(_turretsPlacementSystem.IsInPlacementState.Value);

            IDisposable canPlacementStateBeActivatedSubscription =
                _turretsPlacementSystem.CanBeActivated.Subscribe(OnTurretsCanPlacementStateCanBeActivatedChanged);

            _disposables.Add(canPlacementStateBeActivatedSubscription);
            _turretPlacementButton.ChangeVisualsDisplayState(_turretsPlacementSystem.CanBeActivated.Value);

            IDisposable currencyChanged = _walletService.GetCurrency(_turretPlacementConfig.Currency.CurrencyType).Subscribe(OnTurretCurrencyChanged);
            _disposables.Add(currencyChanged);

            _turretPlacementButton.ChangeLockedState(_walletService.GetCurrency(_turretPlacementConfig.Currency.CurrencyType).Value >=
                                                     _turretPlacementConfig.Currency.Amount);

            _turretPlacementButton.ButtonClicked += TurretPlacementButtonOnButtonClicked;
        }

        private void TurretPlacementButtonOnButtonClicked()
        {
            _turretsPlacementSystem.SwitchPlacementState(!_turretsPlacementSystem.IsInPlacementState.Value);
        }

        private void OnTurretCurrencyChanged(int arg1, int newValue)
        {
            _turretPlacementButton.ChangeLockedState(newValue >= _minePlacementConfig.Currency.Amount);
        }

        private void OnTurretsCanPlacementStateCanBeActivatedChanged(bool arg1, bool canBeActivated)
        {
            _turretPlacementButton.ChangeVisualsDisplayState(canBeActivated);
        }

        private void OnIsTurretsInPlacementStateChanged(bool arg1, bool newState)
        {
            _turretPlacementButton.ChangeSelectedState(newState);
        }

        private void OnToxicCanPlacementStateCanBeActivatedChanged(bool arg1, bool canBeActivated)
        {
            _toxicSplashPlacementButton.ChangeVisualsDisplayState(canBeActivated);
        }

        private void OnIsToxicInPlacementStateChanged(bool arg1, bool newState)
        {
            _toxicSplashPlacementButton.ChangeSelectedState(newState);
        }

        private void OnMinesCanPlacementStateCanBeActivatedChanged(bool arg1, bool canBeActivated)
        {
            _minePlacementButton.ChangeVisualsDisplayState(canBeActivated);
        }

        private void OnIsMinesInPlacementStateChanged(bool arg1, bool newState)
        {
            _minePlacementButton.ChangeSelectedState(newState);
        }

        private void OnStartNextWaveButtonPressed()
        {
            _preparationTriggerService.AllowToContinue();
        }

        private void OnIsTriggeredChanged(bool arg1, bool isTriggered)
        {
            _view.ChangeNextWaveButtonVisibility(isTriggered);
        }

        private void CreateGameplayStageStatusView()
        {
            CurrentGameplayStageStatusPresenter gameplayStageStratusPresenter =
                _gameplayPresentersFactory.CreateCurrentGameplayStageStatusPresenter(_view.GameplayStageStatus);

            _presenters.Add(gameplayStageStratusPresenter);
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
            _view.StartNextWaveButtonPressed -= OnStartNextWaveButtonPressed;

            _minePlacementButton.ButtonClicked -= MinePlacementButtonOnButtonClicked;
            _toxicSplashPlacementButton.ButtonClicked -= ToxicPlacementButtonOnButtonClicked;
            _turretPlacementButton.ButtonClicked -= TurretPlacementButtonOnButtonClicked;

            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }
        }
    }
}