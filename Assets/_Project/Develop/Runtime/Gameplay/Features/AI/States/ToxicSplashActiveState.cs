#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class ToxicSplashActiveState : State, IUpdatableState
    {
        private readonly ReactiveVariable<float> _tickInterval;
        private readonly ReactiveVariable<float> _tickCurrentTime;
        private readonly ReactiveEvent _aoeDamageRequest;

        public ToxicSplashActiveState(Entity entity)
        {
            _tickInterval = entity.ToxicSplashTickInterval;
            _tickCurrentTime = entity.ToxicSplashTickCurrentTime;
            _aoeDamageRequest = entity.AoEDamageRequest;
        }

        public override void Enter()
        {
            base.Enter();

            _tickCurrentTime.Value = _tickInterval.Value;
        }

        public void Update(float deltaTime)
        {
            _tickCurrentTime.Value += deltaTime;

            if (_tickCurrentTime.Value < _tickInterval.Value)
                return;

            _tickCurrentTime.Value = 0f;
            _aoeDamageRequest?.Invoke();
        }
    }
}