#region

using UnityEngine;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntity : MonoBehaviour
    {
        public void Link(Entity entity)
        {
            foreach (MonoEntityRegistrator entityRegistrator in GetComponents<MonoEntityRegistrator>())
            {
                entityRegistrator.Register(entity);
            }
        }

        public void Cleanup(Entity entity)
        {
        }
    }
}