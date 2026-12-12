#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.Teams;
using Runtime.Utilities.Reactive;
using Runtime.Utility.Conditions;

#endregion

namespace Runtime.Gameplay.Features.AwaitingExplosion
{
    public class ExplosionTriggerRadius : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ExplosionDelayInitialTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class ExplosionTriggerTeam : IEntityComponent
    {
        public ReactiveVariable<Team> Value;
    }

    public class ExplosionDamagingTeams : IEntityComponent
    {
        public ReactiveVariable<List<Team>> Value;
    }

    public class ExplosionDelayCurrentTime : IEntityComponent
    {
        public ReactiveVariable<float> Value;
    }

    public class IsExplosionDelayTriggered : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }

    public class MustExplode : IEntityComponent
    {
        public ICompositeCondition Value;
    }

    public class IsExplosionTriggered : IEntityComponent
    {
        public ReactiveVariable<bool> Value;
    }
}