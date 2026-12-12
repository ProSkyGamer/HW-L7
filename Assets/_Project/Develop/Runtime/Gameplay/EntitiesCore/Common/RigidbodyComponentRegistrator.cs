#region

using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Common
{
    [RequireComponent(typeof(Rigidbody))]
    public class RigidbodyComponentRegistrator : MonoEntityRegistrator
    {
        public override void Register(Entity entity)
        {
            entity.AddRigidbody(GetComponent<Rigidbody>());
        }
    }
}