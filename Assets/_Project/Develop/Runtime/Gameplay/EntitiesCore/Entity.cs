#region

using System;
using System.Collections.Generic;
using Runtime.Gameplay.EntitiesCore.Systems;

#endregion

namespace Runtime.Gameplay.EntitiesCore
{
    public partial class Entity
    {
        public event Action<Entity> Initialized;

        private readonly Dictionary<Type, IEntityComponent> _components = new();
        private readonly List<IEntitySystem> _systems = new();

        private readonly List<IInitializableSystem> _initializableSystems = new();
        private readonly List<IUpdatableSystem> _updateableSystems = new();
        private readonly List<IDisposableSystem> _disposableSystems = new();

        public bool IsInitialized { get; private set; }

        public Entity AddComponent<TComponent>(IEntityComponent component) where TComponent : class, IEntityComponent
        {
            _components.Add(typeof(TComponent), component);

            return this;
        }

        public bool Has<TComponent>() where TComponent : class, IEntityComponent
        {
            return _components.ContainsKey(typeof(TComponent));
        }

        public bool TryGetComponent<TComponent>(out TComponent component) where TComponent : class, IEntityComponent
        {
            component = null;

            if (Has<TComponent>() == false)
                return false;

            component = _components[typeof(TComponent)] as TComponent;

            return component != null;
        }

        public TComponent GetComponent<TComponent>() where TComponent : class, IEntityComponent
        {
            return (TComponent)_components[typeof(TComponent)];
        }

        public Entity AddSystem(IEntitySystem system)
        {
            if (_systems.Contains(system))
                throw new Exception($"System already added: {system.GetType()}");

            _systems.Add(system);

            if (system is IInitializableSystem initializable)
                _initializableSystems.Add(initializable);

            if (system is IUpdatableSystem updateable)
                _updateableSystems.Add(updateable);

            if (system is IDisposableSystem disposable)
                _disposableSystems.Add(disposable);

            return this;
        }

        public void Initialize()
        {
            foreach (IInitializableSystem initializableSystem in _initializableSystems)
            {
                initializableSystem.OnInitialize(this);
            }

            IsInitialized = true;

            Initialized?.Invoke(this);
        }

        public void Update(float deltaTime)
        {
            foreach (IUpdatableSystem updateableSystem in _updateableSystems)
            {
                updateableSystem.OnUpdate(deltaTime);
            }
        }

        public void Dispose()
        {
            foreach (IDisposableSystem disposableSystem in _disposableSystems)
            {
                disposableSystem.OnDispose();
            }

            IsInitialized = false;
        }
    }
}