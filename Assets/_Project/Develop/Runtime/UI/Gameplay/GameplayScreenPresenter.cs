#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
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
        private readonly PreparationTriggerService _preparationTriggerService;
        private readonly MinesPlacementSystem _minesPlacementSystem;

        private readonly List<IPresenter> _presenters = new();

        private readonly List<IDisposable> _disposables = new();

        public GameplayScreenPresenter(GameplayScreenView view, ProjectPresentersFactory projectPresentersFactory,
            GameplayPresentersFactory gameplayPresentersFactory, WalletService walletService, PreparationTriggerService preparationTriggerService,
            MinesPlacementSystem minesPlacementSystem)
        {
            _view = view;
            _projectPresentersFactory = projectPresentersFactory;
            _gameplayPresentersFactory = gameplayPresentersFactory;
            _walletService = walletService;
            _preparationTriggerService = preparationTriggerService;
            _minesPlacementSystem = minesPlacementSystem;
        }

        public void Initialize()
        {
            CreateCurrentWavesView();
            CreateGoldCurrencyView();
            CreateGameplayStageStatusView();

            foreach (IPresenter presenter in _presenters)
            {
                presenter.Initialize();
            }

            _view.StartNextWaveButtonPressed += OnStartNextWaveButtonPressed;
            _view.PlacementMinesButtonPressed += OnPlacementMinesButtonPressed;

            IDisposable isTriggeredSubscription = _preparationTriggerService.IsTriggered.Subscribe(OnIsTriggeredChanged);
            _view.ChangeNextWaveButtonVisibility(_preparationTriggerService.IsTriggered.Value);
            _disposables.Add(isTriggeredSubscription);

            IDisposable placementStateSubscription = _minesPlacementSystem.IsInPlacementState.Subscribe(OnIsInPlacementStateChanged);
            _view.ChangePlacementMinesButtonState(_minesPlacementSystem.IsInPlacementState.Value);
            _disposables.Add(placementStateSubscription);

            IDisposable canPlacementStateBeActivatedSubscription =
                _minesPlacementSystem.CanBeActivated.Subscribe(OnCanPlacementStateCanBeActivatedChanged);

            if (_minesPlacementSystem.CanBeActivated.Value == false)
                _view.HidePlacementMinesButton();

            _disposables.Add(canPlacementStateBeActivatedSubscription);
        }

        private void OnCanPlacementStateCanBeActivatedChanged(bool arg1, bool canBeActivated)
        {
            if (canBeActivated == false)
                _view.HidePlacementMinesButton();
            else
                _view.ChangePlacementMinesButtonState(_minesPlacementSystem.IsInPlacementState.Value);
        }

        private void OnIsInPlacementStateChanged(bool arg1, bool newState)
        {
            _view.ChangePlacementMinesButtonState(newState);
        }

        private void OnPlacementMinesButtonPressed()
        {
            _minesPlacementSystem.SwitchPlacementState(!_minesPlacementSystem.IsInPlacementState.Value);
        }

        private void OnStartNextWaveButtonPressed()
        {
            _preparationTriggerService.AllowToContinue();
        }

        private void OnIsTriggeredChanged(bool arg1, bool isTriggered)
        {
            _view.ChangeNextWaveButtonVisibility(isTriggered);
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

        private void CreateGameplayStageStatusView()
        {
            CurrentGameplayStageStatusPresenter gameplayStageStratusPresenter =
                _gameplayPresentersFactory.CreateCurrentGameplayStageStatusPresenter(_view.GameplayStageStatus);

            _presenters.Add(gameplayStageStratusPresenter);
        }

        public void Dispose()
        {
            _view.StartNextWaveButtonPressed -= OnStartNextWaveButtonPressed;

            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }
        }
    }
}