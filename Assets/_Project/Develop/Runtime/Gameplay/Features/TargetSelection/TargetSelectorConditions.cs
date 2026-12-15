#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.Features.DamageRequesting;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.LifeCycle;
using Runtime.Gameplay.Features.Teams;
using Runtime.Utilities.Reactive;
using UnityEngine;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public delegate bool TargetSelectionCondition(Entity source, Entity target);

    public class TargetSelectorConditions
    {
        public static TargetSelectionCondition NotSource => (source, target) => source != target;

        public static TargetSelectionCondition CanTakeDamage => (source, target) => target.Has<DamageRequest>();

        public static TargetSelectionCondition BelongsToTeam(Team team)
        {
            return (source, target) => target.TryGetEntityTeam(out ReactiveVariable<Team> targetTeam) &&
                                       targetTeam.Value == team;
        }

        public static TargetSelectionCondition BelongsToAnyFollowingTeam(List<Team> teams)
        {
            return (source, target) => target.TryGetEntityTeam(out ReactiveVariable<Team> targetTeam) &&
                                       teams.Contains(targetTeam.Value);
        }

        public static TargetSelectionCondition HasHealth => (source, target) => target.Has<CurrentHealth>();

        public static TargetSelectionCondition NotOnTheSameTeam => (source, target) =>
            source.TryGetEntityTeam(out ReactiveVariable<Team> sourceTeam) && target.TryGetEntityTeam(out ReactiveVariable<Team> entityTeam) &&
            sourceTeam.Value != entityTeam.Value;

        public static TargetSelectionCondition NotDead =>
            (source, target) => target.TryGetIsDead(out ReactiveVariable<bool> isTargetDead) == false || isTargetDead.Value == false;

        public static TargetSelectionCondition WithinRange(float range)
        {
            float rangeSqr = range * range;

            return (source, target) =>
                (source.Transform.position - target.Transform.position).sqrMagnitude <= rangeSqr;
        }

        public static TargetSelectionCondition WithinRangeFromPoint(float range, Transform point)
        {
            float rangeSqr = range * range;

            return (source, target) => (point.position - target.Transform.position).sqrMagnitude <= rangeSqr;
        }

        public static TargetSelectionCondition WithinRangeFromPoint(float range, Vector3 point)
        {
            float rangeSqr = range * range;

            return (source, target) => (point - target.Transform.position).sqrMagnitude <= rangeSqr;
        }

        public static TargetSelectionCondition IsDefensiveBuilding => (source, target) => target.Has<IsDefensiveBuilding>();

        public static TargetSelectionCondition Has<TComponent>() where TComponent : class, IEntityComponent
        {
            return (source, target) => target.Has<TComponent>();
        }
    }
}