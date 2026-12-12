#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using Runtime.Utility;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.Sensors
{
    public class CircleDetectionCollidersBuffer : IEntityComponent
    {
        public Buffer<Collider> Value;
    }

    public class CircleDetectionEntitiesBuffer : IEntityComponent
    {
        public Buffer<Entity> Value;
    }

    public class CircleDetectionRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class CircleDetectionPoint : IEntityComponent
    {
        public ReactiveVariable<Transform> Value;
    }
}