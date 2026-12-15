#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class ExplosionDelayState : State, IUpdatableState
    {
        private readonly ReactiveVariable<float> _delayInitialTime;
        private readonly ReactiveVariable<float> _delayCurrentTime;

        public ExplosionDelayState(Entity entity)
        {
            _delayInitialTime = entity.ExplosionDelayInitialTime;
            _delayCurrentTime = entity.ExplosionDelayCurrentTime;
        }

        public override void Enter()
        {
            base.Enter();

            _delayCurrentTime.Value = 0f;
        }

        public void Update(float deltaTime)
        {
            if (_delayCurrentTime.Value >= _delayInitialTime.Value)
                return;

            _delayCurrentTime.Value += deltaTime;
        }
    }
}