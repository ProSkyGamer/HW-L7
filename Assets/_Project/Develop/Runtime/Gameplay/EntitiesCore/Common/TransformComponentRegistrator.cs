#region

using Runtime.Gameplay.EntitiesCore.Mono;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Common
{
    public class TransformComponentRegistrator : MonoEntityRegistrator
    {
        public override void Register(Entity entity)
        {
            entity.AddTransform(transform);
        }
    }
}