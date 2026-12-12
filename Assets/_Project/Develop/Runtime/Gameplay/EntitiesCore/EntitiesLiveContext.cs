#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public class EntitiesLiveContext : IDisposable
    {
        public event Action<Entity> Added;
        public event Action<Entity> Released;

        private readonly List<Entity> _entities = new();
        private readonly List<Entity> _removeRequests = new();

        public IReadOnlyList<Entity> Entities => _entities;

        public void RegisterEntity(Entity entity)
        {
            _entities.Add(entity);

            entity.Initialize();

            Added?.Invoke(entity);
        }

        public void ReleaseEntity(Entity entity)
        {
            _removeRequests.Add(entity);
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _entities.Count; i++)
                _entities[i].Update(deltaTime);

            foreach (Entity removeRequest in _removeRequests)
            {
                _entities.Remove(removeRequest);

                removeRequest.Dispose();

                Released?.Invoke(removeRequest);
            }

            _removeRequests.Clear();
        }

        public void Dispose()
        {
            foreach (Entity entity in _entities)
            {
                entity.Dispose();
            }

            _entities.Clear();
        }
    }
}