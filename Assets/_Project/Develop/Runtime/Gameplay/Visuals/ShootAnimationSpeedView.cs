#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    [RequireComponent(typeof(Animator))]
    public class ShootAnimationSpeedView : EntityView
    {
        private readonly int _shootAnimationSpeedMultiplierKey = Animator.StringToHash("ShootAnimationSpeedMultiplier");

        [SerializeField] private AnimationClip _animationClip;
        [SerializeField] private Animator _animator;

        private ReactiveVariable<float> _shootProcessTime;

        private void OnValidate()
        {
            _animator ??= GetComponent<Animator>();
        }

        protected override void OnEntityInitialized(Entity entity)
        {
            _shootProcessTime = entity.ShootProcessInitialTime;

            if (_shootProcessTime.Value <= 0f)
                return;

            _animator.SetFloat(_shootAnimationSpeedMultiplierKey, _animationClip.length / _shootProcessTime.Value);
        }
    }
}