#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Targeting
{
    public class Target : IEntityComponent
    {
        public ReactiveVariable<Entity> Value;
    }

    public class DistanceToTarget : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class HasTarget : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class TargetReached : IEntityComponent
    {
        public ReactiveEvent Value;
    }

    public class TargetReachDistance : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}