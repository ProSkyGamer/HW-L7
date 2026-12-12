#region

using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.TargetSelection
{
    public class TargetsSelector : ITargetsSelector
    {
        private readonly Entity _source;
        private readonly List<TargetSelectionCondition> _selectionConditions = new();

        public TargetsSelector(Entity source, params TargetSelectionCondition[] targetSelectionConditions)
        {
            _source = source;
            _selectionConditions.AddRange(targetSelectionConditions);
        }

        public List<Entity> SelectTargetsFrom(IReadOnlyList<Entity> targets)
        {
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

            return selectedTargets;
        }
    }
}