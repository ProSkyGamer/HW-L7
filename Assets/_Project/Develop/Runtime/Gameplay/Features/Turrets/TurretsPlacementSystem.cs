#region

using System;
using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Input;
using UnityEngine;
using UnityEngine.EventSystems;

#endregion

namespace Runtime.Gameplay.Features.TurretsFeature
{
    public class TurretsPlacementSystem : IDisposable
    {
        private readonly IInput _input;
        private readonly TurretsFactory _turretsFactory;

        private readonly TurretPlacementConfig _turretPlacementConfig;
        private readonly WalletService _walletService;

        private readonly ReactiveVariable<bool> _isInPlacementState = new();
        private readonly ReactiveVariable<bool> _canBeActivated = new();

        private readonly LayerMask _castingLayerMask;

        private IDisposable _walletSubscription;

        public IReadonlyVariable<bool> IsInPlacementState => _isInPlacementState;
        public IReadonlyVariable<bool> CanBeActivated => _canBeActivated;

        public TurretsPlacementSystem(IInput input, TurretsFactory turretsFactory, TurretPlacementConfig turretPlacementConfig,
            WalletService walletService,
            LayerMask castingLayerMask)
        {
            _input = input;
            _turretsFactory = turretsFactory;
            _turretPlacementConfig = turretPlacementConfig;
            _walletService = walletService;
            _castingLayerMask = castingLayerMask;
        }

        public void SwitchCanBeActivated(bool value)
        {
            if (value == false && _isInPlacementState.Value)
                _isInPlacementState.Value = false;
            else if (_walletSubscription == null)
                _walletService.GetCurrency(_turretPlacementConfig.Currency.CurrencyType).Subscribe(PlacementCurrencyChanged);

            _canBeActivated.Value = value;
        }

        private void PlacementCurrencyChanged(int arg1, int newValue)
        {
            if (_isInPlacementState.Value == false)
                return;

            CurrencyData turretCost = _turretPlacementConfig.Currency;

            if (_walletService.IsEnough(turretCost.CurrencyType, turretCost.Amount) == false)
                _isInPlacementState.Value = false;
        }

        public void SwitchPlacementState(bool newState)
        {
            if (_canBeActivated.Value == false)
                return;

            _isInPlacementState.Value = newState;
        }

        public void Update(float deltaTime)
        {
            if (_canBeActivated.Value == false || _isInPlacementState.Value == false)
                return;

            if (_input.IsInteracted && EventSystem.current.IsPointerOverGameObject() == false)
            {
                CurrencyData turretCost = _turretPlacementConfig.Currency;

                if (_walletService.IsEnough(turretCost.CurrencyType, turretCost.Amount))
                {
                    Ray ray = Camera.main.ScreenPointToRay(_input.InteractedPosition);

                    if (Physics.Raycast(ray, out RaycastHit hit, 100f, _castingLayerMask))
                    {
                        Vector3 worldPos = hit.point;
                        _turretsFactory.CreateTurretAt(worldPos, _turretPlacementConfig.TurretConfig);
                        _walletService.SpendCurrency(turretCost.CurrencyType, turretCost.Amount);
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