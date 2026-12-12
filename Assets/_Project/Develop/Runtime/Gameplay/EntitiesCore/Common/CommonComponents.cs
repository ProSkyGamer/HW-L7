#region

using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Common
{
    public class TransformComponent : IEntityComponent
    {
        public Transform Value;
    }

    public class RigidbodyComponent : IEntityComponent
    {
        public Rigidbody Value;
    }

    public class CharacterControllerComponent : IEntityComponent
    {
        public CharacterController Value;
    }

    public class BodyColliderComponent : IEntityComponent
    {
        public CapsuleCollider Value;
    }
}