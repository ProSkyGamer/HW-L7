#region

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public class ConfigProviderService
    {
        private readonly List<IConfigsLoader> _configsLoaders;

        private readonly Dictionary<Type, object> _configs = new();

        public ConfigProviderService(params IConfigsLoader[] configsLoaders)
        {
            _configsLoaders = new List<IConfigsLoader>(configsLoaders);
        }

        public IEnumerator LoadAsync()
        {
            _configs.Clear();

            foreach (IConfigsLoader configsLoader in _configsLoaders)
            {
                yield return configsLoader.LoadAsync(loadedConfig => _configs.AddRange(loadedConfig));
            }
        }

        public T GetConfig<T>() where T : class
        {
            if (_configs.ContainsKey(typeof(T)) == false)
                throw new NullReferenceException($"Config of type {typeof(T)} not found");

            return (T)_configs[typeof(T)];
        }
    }
}