#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Gameplay.Features.DamageRequesting
{
    public class DamageRequest : IEntityComponent
    {
        public ReactiveEvent<float> Value;
    }

    public class CanTakeDamage : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class DamagedEvent : IEntityComponent
    {
        public ReactiveEvent<float> Value;
    }
}