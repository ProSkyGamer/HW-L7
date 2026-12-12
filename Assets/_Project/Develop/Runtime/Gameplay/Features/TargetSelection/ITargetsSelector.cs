#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public interface ITargetsSelector
    {
        public List<Entity> SelectTargetsFrom(IReadOnlyList<Entity> targets);
    }
}