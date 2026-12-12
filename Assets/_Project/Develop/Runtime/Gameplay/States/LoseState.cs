#region

using Runtime.Meta.Statistics;
using Runtime.UI.Gameplay;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves.DataProviders;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class LoseState : EndGameState, IUpdatableState
    {
        private readonly WinLossStatistics _winLossStatistics;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private readonly GameplayPopupService _gameplayPopupService;

        public LoseState(WinLossStatistics winLossStatistics, PlayerDataProvider playerDataProvider, ICoroutinesPerformer coroutinesPerformer,
            GameplayPopupService gameplayPopupService)
        {
            _winLossStatistics = winLossStatistics;
            _playerDataProvider = playerDataProvider;
            _coroutinesPerformer = coroutinesPerformer;
            _gameplayPopupService = gameplayPopupService;
        }

        public override void Enter()
        {
            base.Enter();

            _winLossStatistics.AddLoss();

            _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAsync());
            _gameplayPopupService.ShowDefeatPopup();
        }

        public void Update(float deltaTime)
        {
        }
    }
}