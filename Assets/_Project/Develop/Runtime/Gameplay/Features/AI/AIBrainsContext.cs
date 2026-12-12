#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore;

#endregion

namespace Runtime.Gameplay.Features.AI
{
    public class AIBrainsContext : IDisposable
    {
        private class EntityToBrain
        {
            public readonly Entity Entity;
            public IBrain Brain;

            public EntityToBrain(Entity entity, IBrain brain)
            {
                Entity = entity;
                Brain = brain;
            }
        }

        private readonly List<EntityToBrain> _entityToBrains = new();

        public void SetFor(Entity entity, IBrain brain)
        {
            foreach (EntityToBrain entityToBrain in _entityToBrains)
            {
                if (entityToBrain.Entity == entity)
                {
                    entityToBrain.Brain.Disable();
                    entityToBrain.Brain.Dispose();
                    entityToBrain.Brain = brain;
                    entityToBrain.Brain.Enable();

                    return;
                }
            }

            _entityToBrains.Add(new EntityToBrain(entity, brain));
            brain.Enable();
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _entityToBrains.Count; i++)
            {
                if (_entityToBrains[i].Entity.IsInitialized == false)
                {
                    int lastIndex = _entityToBrains.Count - 1;

                    _entityToBrains[i].Entity.Dispose();

                    _entityToBrains[i] = _entityToBrains[lastIndex];
                    _entityToBrains.RemoveAt(lastIndex);
                    i--;

                    continue;
                }

                _entityToBrains[i].Brain.Update(deltaTime);
            }
        }

        public void Dispose()
        {
            foreach (EntityToBrain entityToBrain in _entityToBrains)
            {
                entityToBrain.Brain.Dispose();
            }
        }
    }
}