#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ProjectileMovement
{
    public class ProjectileMovementSystem : IInitializableSystem, IUpdatableSystem
    {
        private const float ArrivalSqrTolerance = 0.0001f;

        private Transform _transform;
        private ReactiveVariable<float> _speed;
        private ReactiveVariable<Vector3> _destination;
        private ReactiveVariable<bool> _isExplosionDelayTriggered;

        public void OnInitialize(Entity entity)
        {
            _transform = entity.Transform;
            _speed = entity.ProjectileSpeed;
            _destination = entity.ProjectileDestination;
            _isExplosionDelayTriggered = entity.IsExplosionDelayTriggered;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isExplosionDelayTriggered.Value)
                return;

            Vector3 current = _transform.position;
            Vector3 next = Vector3.MoveTowards(current, _destination.Value, _speed.Value * deltaTime);

            Vector3 direction = next - current;

            if (direction.sqrMagnitude > 0f)
                _transform.rotation = Quaternion.LookRotation(direction);

            _transform.position = next;

            if ((_destination.Value - next).sqrMagnitude <= ArrivalSqrTolerance)
                _isExplosionDelayTriggered.Value = true;
        }
    }
}