#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.ToxicSplashFeature;
using Runtime.Gameplay.Features.TurretsFeature;

#endregion

namespace Runtime.Gameplay.Features.UtilityPlacement
{
    public class UtilityPlacementSystem : IDisposable
    {
        private readonly MinesPlacementSystem _minesPlacementSystem;
        private readonly ToxicSplashPlacementSystem _toxicSplashPlacementSystem;
        private readonly TurretsPlacementSystem _turretsPlacementSystem;

        private readonly List<IDisposable> _disposables = new();

        public UtilityPlacementSystem(MinesPlacementSystem minesPlacementSystem, ToxicSplashPlacementSystem toxicSplashPlacementSystem,
            TurretsPlacementSystem turretsPlacementSystem)
        {
            _minesPlacementSystem = minesPlacementSystem;
            _toxicSplashPlacementSystem = toxicSplashPlacementSystem;
            _turretsPlacementSystem = turretsPlacementSystem;

            IDisposable minesSubscription = _minesPlacementSystem.IsInPlacementState.Subscribe(MinesPlacementChanged);
            _disposables.Add(minesSubscription);

            IDisposable toxicSubscription = _toxicSplashPlacementSystem.IsInPlacementState.Subscribe(ToxicPlacementChanged);
            _disposables.Add(toxicSubscription);

            IDisposable turretSubscription = _turretsPlacementSystem.IsInPlacementState.Subscribe(TurretPlacementChanged);
            _disposables.Add(turretSubscription);
        }

        private void TurretPlacementChanged(bool arg1, bool isPlacing)
        {
            if (isPlacing)
            {
                _toxicSplashPlacementSystem.SwitchPlacementState(false);
                _minesPlacementSystem.SwitchPlacementState(false);
            }
        }

        private void ToxicPlacementChanged(bool arg1, bool isPlacing)
        {
            if (isPlacing)
            {
                _turretsPlacementSystem.SwitchPlacementState(false);
                _minesPlacementSystem.SwitchPlacementState(false);
            }
        }

        private void MinesPlacementChanged(bool arg1, bool isPlacing)
        {
            if (isPlacing)
            {
                _turretsPlacementSystem.SwitchPlacementState(false);
                _toxicSplashPlacementSystem.SwitchPlacementState(false);
            }
        }

        public void Update(float deltaTime)
        {
            if (_minesPlacementSystem.IsInPlacementState.Value)
                _minesPlacementSystem.Update(deltaTime);

            if (_toxicSplashPlacementSystem.IsInPlacementState.Value)
                _toxicSplashPlacementSystem.Update(deltaTime);

            if (_turretsPlacementSystem.IsInPlacementState.Value)
                _turretsPlacementSystem.Update(deltaTime);
        }

        public void SetAllAsActivatable()
        {
            _minesPlacementSystem.SwitchCanBeActivated(true);
            _toxicSplashPlacementSystem.SwitchCanBeActivated(true);
            _turretsPlacementSystem.SwitchCanBeActivated(true);
        }

        public void SetAllAsNotActivatable()
        {
            _minesPlacementSystem.SwitchCanBeActivated(false);
            _toxicSplashPlacementSystem.SwitchCanBeActivated(false);
            _turretsPlacementSystem.SwitchCanBeActivated(false);
        }

        public void Dispose()
        {
            foreach (IDisposable disposable in _disposables)
            {
                disposable.Dispose();
            }
        }
    }
}