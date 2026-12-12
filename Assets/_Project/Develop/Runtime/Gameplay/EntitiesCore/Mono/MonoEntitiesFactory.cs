#region

using System;
using System.Collections.Generic;
using Runtime.Infrastructure.DI;
using Runtime.Utility.AssetsLoader;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Gameplay.EntitiesCore.Mono
{
    public class MonoEntitiesFactory : IInitializable, IDisposable
    {
        private readonly ResourcesAssetsLoader _assetsLoader;
        private readonly EntitiesLiveContext _entitiesLiveContext;

        private readonly Dictionary<Entity, MonoEntity> _entities = new();

        public MonoEntitiesFactory(ResourcesAssetsLoader assetsLoader, EntitiesLiveContext entitiesLiveContext)
        {
            _assetsLoader = assetsLoader;
            _entitiesLiveContext = entitiesLiveContext;
        }

        public void Initialize()
        {
            _entitiesLiveContext.Released += OnEntityReleased;
        }

        private void OnEntityReleased(Entity entity)
        {
            CleanFor(entity);

            _entities.Remove(entity);
        }

        private void CleanFor(Entity entity)
        {
            if (_entities.TryGetValue(entity, out MonoEntity monoEntity) == false)
                return;

            monoEntity.Cleanup(entity);
            Object.Destroy(monoEntity.gameObject);
        }

        public MonoEntity Create(Entity entity, Vector3 position, string path)
        {
            MonoEntity prefab = _assetsLoader.Load<MonoEntity>(path);

            if (prefab == null)
                throw new ArgumentException($"No mono entity in path {path}");

            MonoEntity instance = Object.Instantiate(prefab, position, Quaternion.identity);
            instance.Link(entity);

            _entities.Add(entity, instance);

            return instance;
        }

        public void Dispose()
        {
            _entitiesLiveContext.Released -= OnEntityReleased;

            foreach (Entity entity in _entities.Keys)
            {
                CleanFor(entity);
            }

            _entities.Clear();
        }
    }
}