#region

using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public delegate Entity TargetsComparisonCondition(Entity source, Entity target1, Entity target2);

    public class TargetComparisonConditions
    {
        public static TargetsComparisonCondition WithLowestHealth =>
            (source, target1, target2) => target1.CurrentHealth.Value < target2.CurrentHealth.Value ? target1 : target2;

        public static TargetsComparisonCondition WithHighestHealth =>
            (source, target1, target2) => target1.CurrentHealth.Value > target2.CurrentHealth.Value ? target1 : target2;

        public static TargetsComparisonCondition ClosestToSource =>
            (source, target1, target2) =>
            {
                float distanceToTarget1 = (source.Transform.position - target1.Transform.position).magnitude;
                float distanceToTarget2 = (source.Transform.position - target2.Transform.position).magnitude;

                return distanceToTarget1 > distanceToTarget2 ? target2 : target1;
            };

        public static TargetsComparisonCondition FurthestToSource =>
            (source, target1, target2) =>
            {
                float distanceToTarget1 = (source.Transform.position - target1.Transform.position).magnitude;
                float distanceToTarget2 = (source.Transform.position - target2.Transform.position).magnitude;

                return distanceToTarget1 > distanceToTarget2 ? target1 : target2;
            };
    }
}