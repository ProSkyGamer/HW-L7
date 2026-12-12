#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Targeting
{
    public class UpdateTargetingDataSystem : IInitializableSystem, IUpdatableSystem
    {
        private Transform _transform;
        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<float> _distanceToTarget;
        private ReactiveVariable<bool> _hasTarget;
        private ReactiveEvent _targetReached;
        private ReactiveVariable<float> _targetReachDistance;

        public void OnInitialize(Entity entity)
        {
            _transform = entity.Transform;
            _target = entity.Target;
            _distanceToTarget = entity.DistanceToTarget;
            _hasTarget = entity.HasTarget;
            _targetReached = entity.TargetReached;
            _targetReachDistance = entity.TargetReachDistance;
        }

        public void OnUpdate(float deltaTime)
        {
            _hasTarget.Value = _target.Value != null;

            if (_hasTarget.Value == false)
            {
                _distanceToTarget.Value = -1f;

                return;
            }

            _distanceToTarget.Value = (_target.Value.Transform.position - _transform.position).magnitude;

            if (_hasTarget.Value && _distanceToTarget.Value <= _targetReachDistance.Value)
                _targetReached?.Invoke();
        }
    }
}