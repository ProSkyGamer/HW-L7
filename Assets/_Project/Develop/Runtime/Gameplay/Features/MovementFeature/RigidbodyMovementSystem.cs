#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class RigidbodyMovementSystem : IInitializableSystem,
        IUpdatableSystem
    {
        private ICompositeCondition _canMove;
        private ReactiveVariable<Vector3> _direction;
        private ReactiveVariable<float> _speed;
        private Rigidbody _rigidbody;

        public void OnInitialize(Entity entity)
        {
            _canMove = entity.CanMove;
            _direction = entity.MovementDirection;
            _speed = entity.MovementSpeed;
            _rigidbody = entity.Rigidbody;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_canMove.Evaluate() == false)
                return;

            if (_direction.Value == Vector3.zero)
                return;

            Vector3 deltaPosition = _direction.Value * _speed.Value * deltaTime;
            _rigidbody.MovePosition(_rigidbody.position + deltaPosition);
        }
    }
}