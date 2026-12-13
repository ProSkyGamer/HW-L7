#region

using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Input;
using UnityEngine;
using UnityEngine.EventSystems;

#endregion

namespace Runtime.Gameplay.Features.MinesFeature
{
    public class MinesPlacementSystem
    {
        private readonly IInput _input;
        private readonly MinesFactory _minesFactory;

        private readonly MinePlacementConfig _minePlacementConfig;
        private readonly WalletService _walletService;

        private readonly ReactiveVariable<bool> _isInPlacementState = new();
        private readonly ReactiveVariable<bool> _canBeActivated = new();

        private readonly LayerMask _castingLayerMask;

        public IReadonlyVariable<bool> IsInPlacementState => _isInPlacementState;
        public IReadonlyVariable<bool> CanBeActivated => _canBeActivated;

        public MinesPlacementSystem(IInput input, MinesFactory minesFactory, MinePlacementConfig minePlacementConfig, WalletService walletService,
            LayerMask castingLayerMask)
        {
            _input = input;
            _minesFactory = minesFactory;
            _minePlacementConfig = minePlacementConfig;
            _walletService = walletService;
            _castingLayerMask = castingLayerMask;
        }

        public void SwitchCanBeActivated(bool value)
        {
            if (value == false && _isInPlacementState.Value)
                _isInPlacementState.Value = false;

            _canBeActivated.Value = value;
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
                CurrencyData mineCost = _minePlacementConfig.Currency;

                if (_walletService.IsEnough(mineCost.CurrencyType, mineCost.Amount))
                {
                    Ray ray = Camera.main.ScreenPointToRay(_input.InteractedPosition);

                    if (Physics.Raycast(ray, out RaycastHit hit, 100f, _castingLayerMask))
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