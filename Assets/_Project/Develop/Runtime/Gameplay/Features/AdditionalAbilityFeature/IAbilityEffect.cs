#region

using System;

#endregion

namespace Runtime.Gameplay.Features.AbilitiesFeature
{
    public interface IAbilityEffect : IDisposable
    {
        public void Activate();
    }
}
