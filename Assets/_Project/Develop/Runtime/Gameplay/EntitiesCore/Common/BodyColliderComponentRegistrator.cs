#region

using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Common
{
    public class BodyColliderComponentRegistrator : MonoEntityRegistrator
    {
        [SerializeField] private CapsuleCollider _bodyCollider;

        public override void Register(Entity entity)
        {
            entity.AddBodyCollider(_bodyCollider);
        }
    }
}