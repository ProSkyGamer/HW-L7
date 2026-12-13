#region

using Runtime.Gameplay.Visuals;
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

            EntityView[] views = GetComponentsInChildren<EntityView>();

            if (views != null)
                foreach (EntityView view in views)
                {
                    view.Link(entity);
                }
        }

        public void Cleanup(Entity entity)
        {
            EntityView[] views = GetComponentsInChildren<EntityView>();

            if (views != null)
                foreach (EntityView view in views)
                {
                    view.Cleanup(entity);
                }
        }
    }
}