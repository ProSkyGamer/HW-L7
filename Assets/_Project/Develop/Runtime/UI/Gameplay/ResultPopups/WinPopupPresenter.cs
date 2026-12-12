#region

using Runtime.UI.Core;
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

        protected override PopupViewBase View => _winPopupView;

        public WinPopupPresenter(ICoroutinesPerformer coroutinesPerformer, WinPopupView winPopupView, SceneSwitcherService sceneSwitcherService)
        {
            _coroutinesPerformer = coroutinesPerformer;
            _winPopupView = winPopupView;
            _sceneSwitcherService = sceneSwitcherService;
        }

        public override void Initialize()
        {
            base.Initialize();

            _winPopupView.SetTitle(Title);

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