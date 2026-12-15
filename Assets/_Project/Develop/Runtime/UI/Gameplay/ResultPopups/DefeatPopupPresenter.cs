#region

using Runtime.UI.Core;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.UI.Gameplay.ResultPopups
{
    public class DefeatPopupPresenter : PopupPresenterBase
    {
        private const string Title = "You LOST!";

        private readonly DefeatPopupView _defeatPopupView;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        protected override PopupViewBase View => _defeatPopupView;

        public DefeatPopupPresenter(ICoroutinesPerformer coroutinesPerformer, DefeatPopupView defeatPopupView,
            SceneSwitcherService sceneSwitcherService) : base(coroutinesPerformer)
        {
            _coroutinesPerformer = coroutinesPerformer;
            _defeatPopupView = defeatPopupView;
            _sceneSwitcherService = sceneSwitcherService;
        }

        public override void Initialize()
        {
            base.Initialize();

            _defeatPopupView.SetTitle(Title);

            _defeatPopupView.ContinueClicked += OnContinueClicked;
        }

        private void OnContinueClicked()
        {
            _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu));
            OnCloseRequested();
        }

        public override void Dispose()
        {
            base.Dispose();

            _defeatPopupView.ContinueClicked -= OnContinueClicked;
        }
    }
}