#region

using System;
using System.Collections;
using System.Collections.Generic;
using Runtime.Configs.Abilities;
using Runtime.Configs.Levels;
using Runtime.Configs.Wallet;
using Runtime.Utility.AssetsLoader;
using UnityEngine;

#endregion

namespace Runtime.Utility.ConfigManagement
{
    public class ResourcesConfigsLoader : IConfigsLoader
    {
        private readonly ResourcesAssetsLoader _resourcesAssetsLoader;

        private readonly Dictionary<Type, string> _configToString = new()
        {
            { typeof(InitialWalletData), "Configs/Meta/Wallet/InitialWalletData" },
            { typeof(AllLevelsConfigs), "Configs/Gameplay/Levels/AllLevelsConfigs" },
            { typeof(CurrencyIconConfig), "Configs/Meta/Wallet/CurrencyIconConfig" },
            { typeof(AllAbilitiesConfigs), "Configs/Gameplay/Abilities/AllAbilitiesConfigs" }
        };

        public ResourcesConfigsLoader(ResourcesAssetsLoader resourcesAssetsLoader)
        {
            _resourcesAssetsLoader = resourcesAssetsLoader;
        }

        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> callback)
        {
            Dictionary<Type, object> loaded = new();

            foreach (KeyValuePair<Type, string> configPath in _configToString)
            {
                ScriptableObject config = _resourcesAssetsLoader.Load<ScriptableObject>(configPath.Value);
                loaded.Add(configPath.Key, config);

                yield return null;
            }

            callback?.Invoke(loaded);
        }
    }
}