#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Systems;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Gameplay.Features.AwaitingExplosion
{
    public class AwaitingExplosionTriggerSystem : IInitializableSystem, IUpdatableSystem
    {
        private ICompositeCondition _mustExplode;
        private ReactiveEvent _aoeDamageRequest;
        private ReactiveVariable<bool> _isExplosionTriggered;

        public void OnInitialize(Entity entity)
        {
            _mustExplode = entity.MustExplode;
            _aoeDamageRequest = entity.AoEDamageRequest;
            _isExplosionTriggered = entity.IsExplosionTriggered;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_mustExplode.Evaluate() && _isExplosionTriggered.Value == false)
            {
                _aoeDamageRequest?.Invoke();
                _isExplosionTriggered.Value = true;
            }
        }
    }
}