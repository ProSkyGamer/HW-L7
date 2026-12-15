#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Levels;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Abilities;
using Runtime.Meta.Statistics;
using Runtime.Meta.Wallet;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.Utilities.Reactive;
using Runtime.Utility.AssetsLoader;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves;
using Runtime.Utility.DataSaves.DataProviders;
using Runtime.Utility.LoadingScreen;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Infrastructure.EntryPoint
{
    public class ProjectContextRegistration
    {
        public static void ProcessRegistrations(DIContainer container)
        {
            container.RegisterAsSingle(CreateResourcesAssetsLoader);
            container.RegisterAsSingle<ILoadingScreen>(CreateDefaultLoadingScreen);
            container.RegisterAsSingle<ICoroutinesPerformer>(CreateCoroutinesPerformer);
            container.RegisterAsSingle(CreateConfigProviderService);

            container.RegisterAsSingle(CreateSceneLoader);
            container.RegisterAsSingle(CreateSceneSwitchService);

            container.RegisterAsSingle<IKeysProvider>(CreateMapKeysProvider);
            container.RegisterAsSingle<IDataRepository>(CreateLocalFileDataRepository);
            container.RegisterAsSingle<IDataSerializer>(CreateJSONDataSerializer);
            container.RegisterAsSingle<ISaveLoadService>(CreateSaveLoadService);
            container.RegisterAsSingle(CreatePlayerDataProvider).NonLazy();

            container.RegisterAsSingle(CreateWalletService).NonLazy();
            container.RegisterAsSingle(CreateAbilitiesService).NonLazy();
            container.RegisterAsSingle(CreateWinLossStatistics).NonLazy();
            container.RegisterAsSingle(CreatePresentersFactory);
            container.RegisterAsSingle(CreateViewFactory);

            container.RegisterAsSingle(CreateLevelLoadingService);
        }

        private static ResourcesAssetsLoader CreateResourcesAssetsLoader(DIContainer c)
        {
            return new ResourcesAssetsLoader();
        }

        private static CoroutinesPerformer CreateCoroutinesPerformer(DIContainer c)
        {
            ResourcesAssetsLoader resourcesAssetsLoader = c.Resolve<ResourcesAssetsLoader>();
            GameObject coroutinePerformerPrefab = resourcesAssetsLoader.Load<GameObject>("Utility/CoroutinesPerformer");

            GameObject coroutinesPerformerObject = Object.Instantiate(coroutinePerformerPrefab);

            if (coroutinesPerformerObject.TryGetComponent(out CoroutinesPerformer coroutinesPerformer) == false)
                throw new NullReferenceException("CoroutinesPerformer doesn't exist on object!");

            return coroutinesPerformer;
        }

        private static DefaultLoadingScreen CreateDefaultLoadingScreen(DIContainer c)
        {
            GameObject loadingScreenPrefab = Resources.Load<GameObject>("Utility/DefaultLoadingScreen");
            GameObject loadingScreenObject = Object.Instantiate(loadingScreenPrefab);

            if (loadingScreenObject.TryGetComponent(out DefaultLoadingScreen loadingScreen) == false)
                throw new NullReferenceException("Default loadingScreen doesn't exist on object!");

            loadingScreen.Hide();

            return loadingScreen;
        }

        private static SceneSwitcherService CreateSceneSwitchService(DIContainer c)
        {
            return new SceneSwitcherService(c.Resolve<SceneLoader>(), c.Resolve<ILoadingScreen>(), c);
        }

        private static SceneLoader CreateSceneLoader(DIContainer c)
        {
            return new SceneLoader();
        }

        private static ResourcesConfigsLoader CreateResourcesConfigsLoader(DIContainer c)
        {
            return new ResourcesConfigsLoader(c.Resolve<ResourcesAssetsLoader>());
        }

        private static ConfigProviderService CreateConfigProviderService(DIContainer c)
        {
            return new ConfigProviderService(
                CreateResourcesConfigsLoader(c)
            );
        }

        private static MapKeysProvider CreateMapKeysProvider(DIContainer c)
        {
            return new MapKeysProvider();
        }

        private static JSONDataSerializer CreateJSONDataSerializer(DIContainer c)
        {
            return new JSONDataSerializer();
        }

        private static LocalFileDataRepository CreateLocalFileDataRepository(DIContainer c)
        {
            string saveFolderPath = Application.isEditor ? Application.dataPath : Application.persistentDataPath;

            LocalFileDataRepository localFileDataRepository = new(saveFolderPath, "json");

            return localFileDataRepository;
        }

        private static SaveLoadService CreateSaveLoadService(DIContainer c)
        {
            return new SaveLoadService(c.Resolve<IKeysProvider>(), c.Resolve<IDataSerializer>(), c.Resolve<IDataRepository>());
        }

        private static PlayerDataProvider CreatePlayerDataProvider(DIContainer c)
        {
            return new PlayerDataProvider(c.Resolve<ISaveLoadService>(), c.Resolve<ConfigProviderService>());
        }

        private static WalletService CreateWalletService(DIContainer c)
        {
            Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies = new();

            foreach (CurrencyTypes types in Enum.GetValues(typeof(CurrencyTypes)))
            {
                currencies.Add(types, new ReactiveVariable<int>());
            }

            return new WalletService(c.Resolve<PlayerDataProvider>(),
                currencies);
        }

        private static AbilitiesService CreateAbilitiesService(DIContainer c)
        {
            return new AbilitiesService(c.Resolve<ConfigProviderService>(),
                c.Resolve<WalletService>(),
                c.Resolve<PlayerDataProvider>(),
                c.Resolve<ICoroutinesPerformer>());
        }

        private static ProjectPresentersFactory CreatePresentersFactory(DIContainer c)
        {
            return new ProjectPresentersFactory(c);
        }

        private static ViewFactory CreateViewFactory(DIContainer c)
        {
            return new ViewFactory(c.Resolve<ResourcesAssetsLoader>());
        }

        private static WinLossStatistics CreateWinLossStatistics(DIContainer c)
        {
            return new WinLossStatistics(c.Resolve<PlayerDataProvider>());
        }

        private static LevelLoadingService CreateLevelLoadingService(DIContainer c)
        {
            return new LevelLoadingService(c.Resolve<ConfigProviderService>().GetConfig<AllLevelsConfigs>(),
                c.Resolve<SceneSwitcherService>(),
                c.Resolve<ICoroutinesPerformer>());
        }
    }
}