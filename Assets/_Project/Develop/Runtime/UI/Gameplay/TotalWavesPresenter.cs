#region

using System;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.UI.CommonView;
using Runtime.UI.Core;

#endregion

namespace Runtime.UI.Gameplay
{
    public class TotalWavesPresenter : IPresenter
    {
        private readonly IconTextView _view;
        private readonly StageProviderService _stageProviderService;

        private IDisposable _currentStageSubscription;

        public TotalWavesPresenter(IconTextView view, StageProviderService stageProviderService)
        {
            _view = view;
            _stageProviderService = stageProviderService;
        }

        public void Initialize()
        {
            SetCount(_stageProviderService.CurrentStageNumber.Value, _stageProviderService.StagesCount);
            _currentStageSubscription = _stageProviderService.CurrentStageNumber.Subscribe(OnCurrentStageChanged);
        }

        private void OnCurrentStageChanged(int arg1, int currentStage)
        {
            SetCount(currentStage, _stageProviderService.StagesCount);
        }

        private void SetCount(int currentStage, int totalStages)
        {
            _view.SetText($"{currentStage} / {totalStages}");
        }

        public void Dispose()
        {
            _currentStageSubscription?.Dispose();
        }
    }
}