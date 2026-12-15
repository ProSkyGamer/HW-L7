#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class TransformRotationSystem : IInitializableSystem, IUpdatableSystem
    {
        private ICompositeCondition _canRotate;
        private ReactiveVariable<Vector3> _direction;
        private ReactiveVariable<float> _speed;
        private Transform _transform;

        public void OnInitialize(Entity entity)
        {
            _canRotate = entity.CanRotate;
            _direction = entity.RotationDirection;
            _speed = entity.RotationSpeed;
            _transform = entity.Transform;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_canRotate.Evaluate() == false)
                return;

            if (_direction.Value == Vector3.zero)
                return;

            float step = deltaTime * _speed.Value;
            Quaternion lookRotation = Quaternion.LookRotation(_direction.Value);

            _transform.rotation = Quaternion.RotateTowards(_transform.rotation, lookRotation, step);
        }
    }
}