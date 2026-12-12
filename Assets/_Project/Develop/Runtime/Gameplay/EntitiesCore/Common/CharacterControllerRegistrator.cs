#region

using Runtime.Gameplay.EntitiesCore.Mono;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Common
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterControllerRegistrator : MonoEntityRegistrator
    {
        public override void Register(Entity entity)
        {
            entity.AddCharacterController(GetComponent<CharacterController>());
        }
    }
}