#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.DealAoEDamage
{
    public class AoEDamageValue : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AoEDamageRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class AoEDamagePoint : IEntityComponent
    {
        public Transform Value;
    }

    public class AoEDamageRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }
}