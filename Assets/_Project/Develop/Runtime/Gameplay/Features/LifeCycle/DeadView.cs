#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.LifeCycle
{
    public class DeadView : EntityView
    {
        private readonly int IsDeadKey = Animator.StringToHash("IsDead");

        [SerializeField] private Animator _animator;

        private IReadonlyVariable<bool> _isDead;

        private IDisposable _isDeadSubscription;

        private void OnValidate()
        {
            _animator ??= GetComponent<Animator>();
        }

        protected override void OnEntityInitialized(Entity entity)
        {
            _isDead = entity.IsDead;

            _isDeadSubscription = _isDead.Subscribe(OnIsDeadChanged);
            UpdateIsDead(_isDead.Value);
        }

        private void OnIsDeadChanged(bool arg1, bool isDead)
        {
            UpdateIsDead(isDead);
        }

        private void UpdateIsDead(bool value)
        {
            _animator.SetBool(IsDeadKey, value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _isDeadSubscription?.Dispose();
        }
    }
}