#region

using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utility.Input;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MinesFeature
{
    public class MinesPlacementSystem
    {
        private readonly IInput _input;
        private readonly MinesFactory _minesFactory;

        private readonly MinePlacementConfig _minePlacementConfig;
        private readonly WalletService _walletService;

        public MinesPlacementSystem(IInput input, MinesFactory minesFactory, MinePlacementConfig minePlacementConfig, WalletService walletService)
        {
            _input = input;
            _minesFactory = minesFactory;
            _minePlacementConfig = minePlacementConfig;
            _walletService = walletService;
        }

        public void Update(float deltaTime)
        {
            if (_input.IsInteracted)
            {
                CurrencyData mineCost = _minePlacementConfig.Currency;

                if (_walletService.IsEnough(mineCost.CurrencyType, mineCost.Amount))
                {
                    Ray ray = Camera.main.ScreenPointToRay(_input.InteractedPosition);

                    if (Physics.Raycast(ray, out RaycastHit hit))
                    {
                        Vector3 worldPos = hit.point;
                        _minesFactory.CreateMineAt(worldPos, _minePlacementConfig.MineConfig);
                        _walletService.SpendCurrency(mineCost.CurrencyType, mineCost.Amount);
                    }
                }
            }
        }
    }
}