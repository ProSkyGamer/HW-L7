#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public class TargetSelector : ITargetSelector
    {
        private readonly Entity _source;
        private readonly List<TargetSelectionCondition> _selectionConditions = new();
        private readonly TargetsComparisonCondition _comparisonCondition;

        public TargetSelector(Entity source, TargetsComparisonCondition comparisonCondition,
            params TargetSelectionCondition[] targetSelectionConditions)
        {
            _source = source;
            _comparisonCondition = comparisonCondition;
            _selectionConditions.AddRange(targetSelectionConditions);
        }

        public bool TrySelectTargetFrom(IReadOnlyList<Entity> targets, out Entity target)
        {
            target = null;
            List<Entity> selectedTargets = new();

            foreach (Entity entity in targets)
            {
                bool isSelected = true;

                foreach (TargetSelectionCondition selectionCondition in _selectionConditions)
                {
                    if (selectionCondition.Invoke(_source, entity) == false)
                    {
                        isSelected = false;

                        break;
                    }
                }

                if (isSelected == false)
                    continue;

                selectedTargets.Add(entity);
            }

            if (selectedTargets.Count == 1)
            {
                target = selectedTargets[0];
            }
            else if (selectedTargets.Count > 1)
            {
                target = _comparisonCondition.Invoke(_source, selectedTargets[0], selectedTargets[1]);

                for (int i = 2; i < selectedTargets.Count; i++)
                    target = _comparisonCondition.Invoke(_source, target, selectedTargets[i]);
            }

            return target != null;
        }
    }
}