#region

using Runtime.Gameplay.EntitiesCore;
using Runtime.Utilities.Reactive;

#endregion

namespace Runtime.Gameplay.Features.Teams
{
    public class EntityTeam : IEntityComponent
    {
        public ReactiveVariable<Team> Value;
    }
}