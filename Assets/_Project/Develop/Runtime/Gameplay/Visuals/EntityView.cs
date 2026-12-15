#region

using Runtime.Gameplay.EntitiesCore;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Visuals
{
    public abstract class EntityView : MonoBehaviour
    {
        public void Link(Entity entity)
        {
            entity.Initialized += OnEntityInitialized;
        }

        protected abstract void OnEntityInitialized(Entity entity);

        public virtual void Cleanup(Entity entity)
        {
            entity.Initialized -= OnEntityInitialized;
        }
    }
}