#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.HealFeature
{
    public class HealRequested : IEntityComponent
    {
        public ReactiveEvent<float> Value;
    }
}