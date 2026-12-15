#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.MovementFeature
{
    public class WalkingView : EntityView
    {
        private readonly int IsMovingKey = Animator.StringToHash("IsRunning");

        [SerializeField] private Animator _animator;

        private IReadonlyVariable<bool> _isMoving;
        private IDisposable _isMovingSubscription;

        private void OnValidate()
        {
            _animator ??= GetComponent<Animator>();
        }

        protected override void OnEntityInitialized(Entity entity)
        {
            _isMoving = entity.IsMoving;

            _isMovingSubscription = _isMoving.Subscribe(OnIsMovingChanged);
            UpdateIsMoving(_isMoving.Value);
        }

        private void OnIsMovingChanged(bool oldValue, bool newValue)
        {
            UpdateIsMoving(newValue);
        }

        private void UpdateIsMoving(bool isMoving)
        {
            _animator.SetBool(IsMovingKey, isMoving);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isMovingSubscription?.Dispose();
        }
    }
}