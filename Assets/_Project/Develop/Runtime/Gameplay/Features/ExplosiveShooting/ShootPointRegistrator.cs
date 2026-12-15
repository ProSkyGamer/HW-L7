#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.ExplosiveShooting
{
    public class ShootPointRegistrator : MonoEntityRegistrator
    {
        [SerializeField] private Transform _shootPointTransform;

        public override void Register(Entity entity)
        {
            entity.AddShootPoint(_shootPointTransform);
        }
    }
}
