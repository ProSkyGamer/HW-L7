#region

using Runtime.Configs.Wallet;
using Runtime.Gameplay.Features.AbilitiesFeature;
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
            ICoroutinesPerformer coroutinesPerformer,
            WinLossStatistics winLossStatistics,
            GameplaySceneArgs gameplaySceneArgs,
            GameplayPopupService gameplayPopupService) : base(permanentAbilitiesRunner)
        {
            _walletService = walletService;
            _playerDataProvider = playerDataProvider;
            _coroutinesPerformer = coroutinesPerformer;
            _winLossStatistics = winLossStatistics;
            _gameplaySceneArgs = gameplaySceneArgs;
            _gameplayPopupService = gameplayPopupService;
        }

        public override void Enter()
        {
            base.Enter();

            _winLossStatistics.AddWin();

            foreach (CurrencyData currencyData in _gameplaySceneArgs.LevelConfig.WinCurrencyData)
            {
                _walletService.AddCurrency(currencyData.CurrencyType,
                    currencyData.Amount);
            }

            _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAsync());

            _gameplayPopupService.ShowWinPopup();
        }

        public void Update(float deltaTime)
        {
        }
    }
}