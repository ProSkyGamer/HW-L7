#region

using System;
using Runtime.Configs.Levels;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.StagesFeature
{
    public class StageProviderService : IDisposable
    {
        private readonly ReactiveVariable<int> _currentStageNumber = new();

        private readonly LevelConfig _levelConfig;
        private readonly StagesFactory _stagesFactory;
        private readonly ReactiveVariable<StageResult> _currentStageResult = new();

        private IStage _currentStage;
        private IDisposable _stageEnteredSubscription;

        public IReadonlyVariable<int> CurrentStageNumber => _currentStageNumber;

        public IReadonlyVariable<StageResult> CurrentStageResult => _currentStageResult;
        public int StagesCount => _levelConfig.AllStages.Count;

        public StageProviderService(LevelConfig levelConfig, StagesFactory stagesFactory)
        {
            _levelConfig = levelConfig;
            _stagesFactory = stagesFactory;
        }

        public void StartCurrent()
        {
            _stageEnteredSubscription = _currentStage.Completed.Subscribe(OnStageCompleted);

            _currentStage.Start();
        }

        private void OnStageCompleted()
        {
            _currentStageResult.Value = StageResult.Completed;
        }

        public void SwitchToNext()
        {
            if (HasNextStage() == false)
                throw new InvalidOperationException("No more stage available");

            if (_currentStage != null)
                CleanupCurrent();

            _currentStageNumber.Value++;

            _currentStage = _stagesFactory.CreateStage(_levelConfig.AllStages[_currentStageNumber.Value - 1]);

            _currentStageResult.Value = StageResult.Uncompleted;
        }

        public void UpdateCurrent(float deltaTime)
        {
            _currentStage.Update(deltaTime);
        }

        public void CleanupCurrent()
        {
            _currentStage.Cleanup();
        }

        public bool HasNextStage()
        {
            return _currentStageNumber.Value < StagesCount;
        }

        public void Dispose()
        {
            _currentStage?.Dispose();
            _stageEnteredSubscription?.Dispose();
        }
    }
}