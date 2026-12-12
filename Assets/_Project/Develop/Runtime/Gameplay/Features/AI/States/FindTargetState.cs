#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.TargetSelection;
using Runtime.Utilities.Reactive;
using Runtime.Utility.StateMachine;

#endregion

namespace Runtime.Gameplay.Features.AI.States
{
    public class FindTargetState : State, IUpdatableState
    {
        private readonly ITargetSelector _targetSelector;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        private readonly ReactiveVariable<Entity> _target;

        public FindTargetState(ITargetSelector targetSelector, EntitiesLiveContext entitiesLiveContext, Entity entity)
        {
            _targetSelector = targetSelector;
            _entitiesLiveContext = entitiesLiveContext;
            _target = entity.Target;
        }

        public void Update(float deltaTime)
        {
            if (_targetSelector.TrySelectTargetFrom(_entitiesLiveContext.Entities, out Entity target) == false)
                _target.Value = null;

            _target.Value = target;
        }
    }
}