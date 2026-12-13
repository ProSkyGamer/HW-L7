#region

using Runtime.Configs.Wallet;
using Runtime.UI.CommonView;
using Runtime.UI.Core;
using Runtime.UI.Wallet;
using Runtime.Utilities.Reactive;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.UI.Gameplay.ResultPopups
{
    public class WinPopupPresenter : PopupPresenterBase
    {
        private const string Title = "You win!";

        private readonly WinPopupView _winPopupView;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private readonly GameplaySceneArgs _gameplaySceneArgs;
        private readonly ViewFactory _viewFactory;
        private readonly ProjectPresentersFactory _projectPresentersFactory;

        protected override PopupViewBase View => _winPopupView;

        public WinPopupPresenter(ICoroutinesPerformer coroutinesPerformer, WinPopupView winPopupView, SceneSwitcherService sceneSwitcherService,
            GameplaySceneArgs gameplaySceneArgs, ViewFactory viewFactory,
            ProjectPresentersFactory projectPresentersFactory) : base(coroutinesPerformer)
        {
            _winPopupView = winPopupView;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
            _gameplaySceneArgs = gameplaySceneArgs;
            _viewFactory = viewFactory;
            _projectPresentersFactory = projectPresentersFactory;
        }

        public override void Initialize()
        {
            base.Initialize();

            _winPopupView.SetTitle(Title);

            foreach (CurrencyData currencyData in _gameplaySceneArgs.LevelConfig.WinCurrencyData)
            {
                IconTextView currencyView = _viewFactory.CreateView<IconTextView>(ViewIDs.CurrencyView);

                CurrencyPresenter currencyPresenter = _projectPresentersFactory.CreateCurrencyPresenter(currencyView,
                    new ReactiveVariable<int>(currencyData.Amount),
                    currencyData.CurrencyType);

                _winPopupView.GainedCurrencyList.AddElement(currencyView);

                currencyPresenter.Initialize();
            }

            _winPopupView.ContinueClicked += OnContinueClicked;
        }

        private void OnContinueClicked()
        {
            _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
            OnCloseRequested();
        }

        public override void Dispose()
        {
            base.Dispose();

            _winPopupView.ContinueClicked -= OnContinueClicked;
        }
    }
}