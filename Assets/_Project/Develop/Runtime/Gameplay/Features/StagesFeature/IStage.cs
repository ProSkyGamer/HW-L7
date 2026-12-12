#region

using System;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.StagesFeature
{
    public interface IStage : IDisposable
    {
        public IReadonlyEvent Completed { get; }

        public void Start();
        public void Update(float deltaTime);
        public void Cleanup();
    }
}