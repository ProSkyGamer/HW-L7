#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.UI.CommonView;
using Runtime.UI.Core;

#endregion

namespace Runtime.UI.Gameplay
{
    public class CurrentGameplayStageStatusPresenter : IPresenter
    {
        private readonly DoubleIconTextView _view;
        private readonly StageProviderService _stageProviderService;

        private readonly Dictionary<StageResult, string> _stageResults = new()
        {
            { StageResult.Uncompleted, "Attack in progress!" },
            { StageResult.Completed, "Prepare for the attack" }
        };

        private IDisposable _currentStageSubscription;

        public CurrentGameplayStageStatusPresenter(DoubleIconTextView view, StageProviderService stageProviderService)
        {
            _view = view;
            _stageProviderService = stageProviderService;
        }

        public void Initialize()
        {
            _currentStageSubscription = _stageProviderService.CurrentStageResult.Subscribe(OnCurrentStageChanged);

            SetStageStatus(_stageProviderService.CurrentStageResult.Value);
        }

        private void OnCurrentStageChanged(StageResult arg1, StageResult newStageState)
        {
            SetStageStatus(newStageState);
        }

        private void SetStageStatus(StageResult stageResult)
        {
            _view.SetText(_stageResults[stageResult]);

            _view.HideBothIcons();

            switch (stageResult)
            {
                case StageResult.Uncompleted:
                    _view.ShowFirstIcon();

                    break;

                case StageResult.Completed:
                    _view.ShowSecondIcon();

                    break;
            }
        }

        public void Dispose()
        {
            _currentStageSubscription?.Dispose();
        }
    }
}