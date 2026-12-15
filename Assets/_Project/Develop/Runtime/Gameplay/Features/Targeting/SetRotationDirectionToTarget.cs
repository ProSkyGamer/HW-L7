#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MoveToTargetFeature
{
    public class SetRotationDirectionToTarget : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<Vector3> _rotationDirection;
        private Transform _transform;

        public void OnInitialize(Entity entity)
        {
            _transform = entity.Transform;
            _target = entity.Target;
            _rotationDirection = entity.RotationDirection;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_target.Value == null)
            {
                _rotationDirection.Value = Vector3.zero;

                return;
            }

            Vector3 direction = _target.Value.Transform.position - _transform.position;
            direction.y = 0f;

            _rotationDirection.Value = direction.normalized;
        }
    }
}