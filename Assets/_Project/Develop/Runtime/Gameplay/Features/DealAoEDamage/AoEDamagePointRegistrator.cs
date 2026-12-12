#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.DealAoEDamage
{
    public class AoEDamagePointRegistrator : MonoEntityRegistrator
    {
        [SerializeField] private Transform _aoeDamagePointTransform;

        public override void Register(Entity entity)
        {
            entity.AddAoEDamagePoint(_aoeDamagePointTransform);
        }
    }
}