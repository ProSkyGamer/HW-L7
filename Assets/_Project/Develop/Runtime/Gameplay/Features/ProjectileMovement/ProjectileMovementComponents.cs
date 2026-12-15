#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ProjectileMovement
{
    public class ProjectileSpeed : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ProjectileDestination : IEntityComponent
    {
        public ReactiveVariable<Vector3> Value;
    }
}
