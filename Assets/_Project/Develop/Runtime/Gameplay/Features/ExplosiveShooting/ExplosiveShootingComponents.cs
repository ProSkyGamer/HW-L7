#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public class ShootCooldownInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ShootCooldownCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ShootProcessInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ShootProcessCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class InShootProcess : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class ShootRequest : IEntityComponent
    {
        public ReactiveEvent Value;
    }

    public class ShootPoint : IEntityComponent
    {
        public Transform Value;
    }
}