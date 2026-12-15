#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.ToxicSplashFeature
{
    public class ToxicSplashTickInterval : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ToxicSplashTickCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class WavesLifetimeInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class WavesLifetimeCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }
}