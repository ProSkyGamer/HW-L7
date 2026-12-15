#region

using System;
using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utility.Input;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MinesFeature
{
    public class MinesPlacementSystem : IDisposable
    {
        private readonly IInput _input;
        private readonly MinesFactory _minesFactory;

        private readonly MinePlacementConfig _minePlacementConfig;
        private readonly WalletService _walletService;

<<<<<<< Updated upstream
        public MinesPlacementSystem(IInput input, MinesFactory minesFactory, MinePlacementConfig minePlacementConfig, WalletService walletService)
=======
        private readonly ReactiveVariable<bool> _isInPlacementState = new();
        private readonly ReactiveVariable<bool> _canBeActivated = new();

        private readonly LayerMask _castingLayerMask;

        private IDisposable _walletSubscription;

        public IReadonlyVariable<bool> IsInPlacementState => _isInPlacementState;
        public IReadonlyVariable<bool> CanBeActivated => _canBeActivated;

        public MinesPlacementSystem(IInput input, MinesFactory minesFactory, MinePlacementConfig minePlacementConfig, WalletService walletService,
            LayerMask castingLayerMask)
>>>>>>> Stashed changes
        {
            _input = input;
            _minesFactory = minesFactory;
            _minePlacementConfig = minePlacementConfig;
            _walletService = walletService;
<<<<<<< Updated upstream
=======
            _castingLayerMask = castingLayerMask;
        }

        public void SwitchCanBeActivated(bool value)
        {
            if (value == false && _isInPlacementState.Value)
                _isInPlacementState.Value = false;
            else if (_walletSubscription == null)
                _walletService.GetCurrency(_minePlacementConfig.Currency.CurrencyType).Subscribe(PlacementCurrencyChanged);

            _canBeActivated.Value = value;
        }

        private void PlacementCurrencyChanged(int arg1, int newValue)
        {
            if (_isInPlacementState.Value == false)
                return;

            CurrencyData minesCost = _minePlacementConfig.Currency;

            if (_walletService.IsEnough(minesCost.CurrencyType, minesCost.Amount) == false)
                _isInPlacementState.Value = false;
        }

        public void SwitchPlacementState(bool newState)
        {
            if (_canBeActivated.Value == false)
                return;

            _isInPlacementState.Value = newState;
>>>>>>> Stashed changes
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

        public void Dispose()
        {
            _walletSubscription?.Dispose();
        }
    }
}