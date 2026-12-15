#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Visuals;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public class ShootAnimationView : EntityView
    {
        private readonly int _inShootProcessKey = Animator.StringToHash("InShootProcess");

        [SerializeField] private Animator _animator;

        private IReadonlyVariable<bool> _inShootProcess;

        private IDisposable _inShootProcessSubscription;

        private void OnValidate()
        {
            _animator ??= GetComponent<Animator>();
        }

        protected override void OnEntityInitialized(Entity entity)
        {
            Debug.Log($"shoot");
            _inShootProcess = entity.InShootProcess;

            _inShootProcessSubscription = _inShootProcess.Subscribe(OnInShootProcessChanged);
            UpdateInShootProcess(_inShootProcess.Value);
        }

        private void OnInShootProcessChanged(bool oldValue, bool inShootProcess)
        {
            UpdateInShootProcess(inShootProcess);
        }

        private void UpdateInShootProcess(bool value)
        {
            _animator.SetBool(_inShootProcessKey, value);
        }

        public override void Cleanup(Entity entity)
        {
            base.Cleanup(entity);

            _inShootProcessSubscription?.Dispose();
        }
    }
}