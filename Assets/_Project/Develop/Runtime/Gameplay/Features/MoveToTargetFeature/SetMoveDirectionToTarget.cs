#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MoveToTargetFeature
{
    public class SetMoveDirectionToTarget : IInitializableSystem, IUpdatableSystem
    {
        private ReactiveVariable<Entity> _target;
        private ReactiveVariable<Vector3> _movementDirection;
        private ReactiveVariable<Vector3> _rotationDirection;
        private Transform _transform;

        public void OnInitialize(Entity entity)
        {
            _transform = entity.Transform;
            _target = entity.Target;
            _movementDirection = entity.MovementDirection;
            _rotationDirection = entity.RotationDirection;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_target.Value == null)
            {
                _movementDirection.Value = Vector3.zero;

                return;
            }

            _movementDirection.Value = (_target.Value.Transform.position - _transform.position).normalized;
            _rotationDirection.Value = (_target.Value.Transform.position - _transform.position).normalized;
        }
    }
}