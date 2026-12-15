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

namespace Runtime.Gameplay.Features.ToxicSplashFeature
{
    public class ToxicSplashPlacementSystem : IDisposable
    {
        private readonly IInput _input;
        private readonly ToxicSplashFactory _toxicSplashFactory;

        private readonly ToxicSplashPlacementConfig _toxicSplashPlacementConfig;
        private readonly WalletService _walletService;

        private readonly ReactiveVariable<bool> _isInPlacementState = new();
        private readonly ReactiveVariable<bool> _canBeActivated = new();

        private readonly LayerMask _castingLayerMask;

        private IDisposable _walletSubscription;

        public IReadonlyVariable<bool> IsInPlacementState => _isInPlacementState;
        public IReadonlyVariable<bool> CanBeActivated => _canBeActivated;

        public ToxicSplashPlacementSystem(IInput input, ToxicSplashFactory toxicSplashFactory, ToxicSplashPlacementConfig toxicSplashPlacementConfig,
            WalletService walletService,
            LayerMask castingLayerMask)
        {
            _input = input;
            _toxicSplashFactory = toxicSplashFactory;
            _toxicSplashPlacementConfig = toxicSplashPlacementConfig;
            _walletService = walletService;
            _castingLayerMask = castingLayerMask;
        }

        public void SwitchCanBeActivated(bool value)
        {
            if (value == false && _isInPlacementState.Value)
                _isInPlacementState.Value = false;
            else if (_walletSubscription == null)
                _walletService.GetCurrency(_toxicSplashPlacementConfig.Currency.CurrencyType).Subscribe(PlacementCurrencyChanged);

            _canBeActivated.Value = value;
        }

        private void PlacementCurrencyChanged(int arg1, int newValue)
        {
            if (_isInPlacementState.Value == false)
                return;

            CurrencyData toxicSplashCost = _toxicSplashPlacementConfig.Currency;

            if (_walletService.IsEnough(toxicSplashCost.CurrencyType, toxicSplashCost.Amount) == false)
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
                CurrencyData toxicSplashCost = _toxicSplashPlacementConfig.Currency;

                if (_walletService.IsEnough(toxicSplashCost.CurrencyType, toxicSplashCost.Amount))
                {
                    Ray ray = Camera.main.ScreenPointToRay(_input.InteractedPosition);

                    if (Physics.Raycast(ray, out RaycastHit hit, 100f, _castingLayerMask))
                    {
                        Vector3 worldPos = hit.point;
                        _toxicSplashFactory.CreateToxicSplashAt(worldPos, _toxicSplashPlacementConfig.ToxicSplashConfig);
                        _walletService.SpendCurrency(toxicSplashCost.CurrencyType, toxicSplashCost.Amount);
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