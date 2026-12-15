#region

<<<<<<< Updated upstream
=======
using Runtime.Configs.Wallet;
using Runtime.Gameplay.Features.AbilitiesFeature;
>>>>>>> Stashed changes
using Runtime.Meta.Statistics;
using Runtime.Meta.Wallet;
using Runtime.UI.Gameplay;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves.DataProviders;
using Runtime.Utility.SceneManagement;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.States
{
    public class WinState : EndGameState, IUpdatableState
    {
        private readonly WalletService _walletService;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private readonly GameplaySceneArgs _gameplaySceneArgs;
        private readonly WinLossStatistics _winLossStatistics;
        private readonly GameplayPopupService _gameplayPopupService;

        public WinState(PermanentAbilitiesRunner permanentAbilitiesRunner, WalletService walletService, PlayerDataProvider playerDataProvider,
            ICoroutinesPerformer coroutinesPerformer, GameplaySceneArgs gameplaySceneArgs, WinLossStatistics winLossStatistics,
            GameplayPopupService gameplayPopupService) : base(permanentAbilitiesRunner)
        {
            _walletService = walletService;
            _playerDataProvider = playerDataProvider;
            _coroutinesPerformer = coroutinesPerformer;
            _gameplaySceneArgs = gameplaySceneArgs;
            _winLossStatistics = winLossStatistics;
            _gameplayPopupService = gameplayPopupService;
        }

        public override void Enter()
        {
            base.Enter();

            _winLossStatistics.AddWin();

            _walletService.AddCurrency(_gameplaySceneArgs.LevelConfig.WinCurrencyData.CurrencyType,
                _gameplaySceneArgs.LevelConfig.WinCurrencyData.Amount);

            _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAsync());

            _gameplayPopupService.ShowWinPopup();
        }

        public void Update(float deltaTime)
        {
        }
    }
}