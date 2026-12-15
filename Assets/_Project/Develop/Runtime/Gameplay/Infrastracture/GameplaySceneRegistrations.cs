#region

using System;
using Runtime.Gameplay.EntitiesCore;
using Runtime.Gameplay.EntitiesCore.Mono;
using Runtime.Gameplay.Features.AbilitiesFeature;
using Runtime.Gameplay.Features.AI;
using Runtime.Gameplay.Features.DefensiveBuilding;
using Runtime.Gameplay.Features.Enemy;
using Runtime.Gameplay.Features.ImmediateExplosionFeature;
using Runtime.Gameplay.Features.MinesFeature;
using Runtime.Gameplay.Features.PreparationState;
using Runtime.Gameplay.Features.StagesFeature;
using Runtime.Gameplay.Features.ToxicSplashFeature;
using Runtime.Gameplay.Features.TurretsFeature;
using Runtime.Gameplay.Features.UtilityPlacement;
using Runtime.Gameplay.States;
using Runtime.Infrastructure.DI;
using Runtime.Meta.Abilities;
using Runtime.Meta.Wallet;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.UI.Gameplay;
using Runtime.Utility.AssetsLoader;
using Runtime.Utility.Input;
using Runtime.Utility.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Gameplay.Infrastracture
{
    public class GameplaySceneRegistrations
    {
        private static GameplaySceneArgs _gameplaySceneArgs;

        public static void HandleRegistrationsFor(DIContainer container, GameplaySceneArgs gameplaySceneArgs)
        {
            _gameplaySceneArgs = gameplaySceneArgs;

            container.RegisterAsSingle(CreateEntitiesFactory);
            container.RegisterAsSingle(CreateMonoEntitiesFactory).NonLazy();
            container.RegisterAsSingle(CreateEntitiesLiveContext);
            container.RegisterAsSingle(CreateDefensiveBuildingFactory);
            container.RegisterAsSingle(CreateAIBrainsContext);
            container.RegisterAsSingle(CreateBrainsFactory);
            container.RegisterAsSingle(CreateEnemiesFactory);

            container.RegisterAsSingle(CreateGameplayStatesContext);
            container.RegisterAsSingle(CreateGameplayStatesFactory);
            container.RegisterAsSingle(CreatePreparationTiggerService);
            container.RegisterAsSingle(CreateStageProviderService);
            container.RegisterAsSingle(CreateStagesFactory);

            container.RegisterAsSingle(CreateImmediateExplosionsFactory);
            container.RegisterAsSingle(CreateMinesFactory);
            container.RegisterAsSingle(CreateToxicSplashFactory);
            container.RegisterAsSingle(CreateTurretsFactory);
            container.RegisterAsSingle(CreateImmediateExplosionSystem);
            container.RegisterAsSingle(CreateMinesPlacementSystem);
            container.RegisterAsSingle(CreateToxicSplashPlacementSystem);
            container.RegisterAsSingle(CreateTurretsPlacementSystem);
            container.RegisterAsSingle(CreateUtilityPlacementSystem);
            container.RegisterAsSingle<IInput>(CreateKeyboardMouseInput);

            container.RegisterAsSingle(CreateDefensiveBuildingHolder).NonLazy();

            container.RegisterAsSingle(CreateGameplayPopupService);
            container.RegisterAsSingle(CreateGameplayUIRoot).NonLazy();
            container.RegisterAsSingle(CreateGameplayScreenView).NonLazy();
            container.RegisterAsSingle(CreateGameplayPresentersFactory);

            container.RegisterAsSingle(CreateAbilityEffectsFactory);
            container.RegisterAsSingle(CreatePermanentAbilitiesRunner);
        }

        private static EntitiesFactory CreateEntitiesFactory(DIContainer c)
        {
            return new EntitiesFactory(c);
        }

        private static MonoEntitiesFactory CreateMonoEntitiesFactory(DIContainer c)
        {
            return new MonoEntitiesFactory(c.Resolve<ResourcesAssetsLoader>(), c.Resolve<EntitiesLiveContext>());
        }

        private static EntitiesLiveContext CreateEntitiesLiveContext(DIContainer c)
        {
            return new EntitiesLiveContext();
        }

        private static DefensiveBuildingFactory CreateDefensiveBuildingFactory(DIContainer c)
        {
            return new DefensiveBuildingFactory(c);
        }

        private static DefensiveBuildingHolder CreateDefensiveBuildingHolder(DIContainer c)
        {
            return new DefensiveBuildingHolder(c.Resolve<EntitiesLiveContext>());
        }

        private static AIBrainsContext CreateAIBrainsContext(DIContainer c)
        {
            return new AIBrainsContext();
        }

        private static BrainsFactory CreateBrainsFactory(DIContainer c)
        {
            return new BrainsFactory(c);
        }

        private static EnemiesFactory CreateEnemiesFactory(DIContainer c)
        {
            return new EnemiesFactory(c);
        }

        private static GameplayStatesContext CreateGameplayStatesContext(DIContainer c)
        {
            return new GameplayStatesContext(c.Resolve<GameplayStatesFactory>().CreateGameplayStateMachine());
        }

        private static GameplayStatesFactory CreateGameplayStatesFactory(DIContainer c)
        {
            return new GameplayStatesFactory(c, _gameplaySceneArgs);
        }

        private static PreparationTriggerService CreatePreparationTiggerService(DIContainer c)
        {
            return new PreparationTriggerService();
        }

        private static StageProviderService CreateStageProviderService(DIContainer c)
        {
            return new StageProviderService(_gameplaySceneArgs.LevelConfig,
                c.Resolve<StagesFactory>());
        }

        private static StagesFactory CreateStagesFactory(DIContainer c)
        {
            return new StagesFactory(c);
        }

        private static ImmediateExplosionsFactory CreateImmediateExplosionsFactory(DIContainer c)
        {
            return new ImmediateExplosionsFactory(c, _gameplaySceneArgs.LevelConfig.ImmediateExplosionConfig);
        }

        private static ImmediateExplosionSystem CreateImmediateExplosionSystem(DIContainer c)
        {
            return new ImmediateExplosionSystem(c.Resolve<IInput>(), c.Resolve<ImmediateExplosionsFactory>());
        }

        private static KeyboardMouseInput CreateKeyboardMouseInput(DIContainer c)
        {
            return new KeyboardMouseInput();
        }

        private static MinesFactory CreateMinesFactory(DIContainer c)
        {
            return new MinesFactory(c);
        }

        private static MinesPlacementSystem CreateMinesPlacementSystem(DIContainer c)
        {
            return new MinesPlacementSystem(c.Resolve<IInput>(), c.Resolve<MinesFactory>(), _gameplaySceneArgs.LevelConfig.MinePlacementConfig,
                c.Resolve<WalletService>(), Layers.GroundLayerMask);
        }

        private static GameplayPopupService CreateGameplayPopupService(DIContainer c)
        {
            return new GameplayPopupService(c.Resolve<ViewFactory>(),
                c.Resolve<ProjectPresentersFactory>(),
                c.Resolve<GameplayUIRoot>(),
                c.Resolve<GameplayPresentersFactory>());
        }

        private static GameplayUIRoot CreateGameplayUIRoot(DIContainer c)
        {
            GameObject gameplayUIRootPrefab = c.Resolve<ResourcesAssetsLoader>().Load<GameObject>("UI/Gameplay/GameplayUIRoot");
            GameObject instance = Object.Instantiate(gameplayUIRootPrefab);

            GameplayUIRoot gameplayUIRoot = instance.GetComponent<GameplayUIRoot>();

            if (gameplayUIRoot == null)
                throw new NullReferenceException($"Object doesnt has main menu UIRoot");

            return gameplayUIRoot;
        }

        private static GameplayScreenView CreateGameplayScreenView(DIContainer c)
        {
            GameObject gameplayViewPrefab = c.Resolve<ResourcesAssetsLoader>().Load<GameObject>("UI/Gameplay/GameplayScreenView");
            GameObject instance = Object.Instantiate(gameplayViewPrefab, c.Resolve<GameplayUIRoot>().HUDLayer);

            GameplayScreenView gameplayScreenView = instance.GetComponent<GameplayScreenView>();
            GameplayScreenPresenter presenter = c.Resolve<GameplayPresentersFactory>().CreateGameplayScreenPresenter(gameplayScreenView);
            presenter.Initialize();

            if (gameplayScreenView == null)
                throw new NullReferenceException($"Object doesnt has gameplay screen view");

            return gameplayScreenView;
        }

        private static GameplayPresentersFactory CreateGameplayPresentersFactory(DIContainer c)
        {
            return new GameplayPresentersFactory(c, _gameplaySceneArgs);
        }

        private static ToxicSplashPlacementSystem CreateToxicSplashPlacementSystem(DIContainer c)
        {
            return new ToxicSplashPlacementSystem(c.Resolve<IInput>(), c.Resolve<ToxicSplashFactory>(),
                _gameplaySceneArgs.LevelConfig.ToxicSplashPlacementConfig,
                c.Resolve<WalletService>(), Layers.GroundLayerMask);
        }

        private static ToxicSplashFactory CreateToxicSplashFactory(DIContainer c)
        {
            return new ToxicSplashFactory(c);
        }

        private static TurretsFactory CreateTurretsFactory(DIContainer c)
        {
            return new TurretsFactory(c);
        }

        private static TurretsPlacementSystem CreateTurretsPlacementSystem(DIContainer c)
        {
            return new TurretsPlacementSystem(c.Resolve<IInput>(), c.Resolve<TurretsFactory>(),
                _gameplaySceneArgs.LevelConfig.TurretPlacementConfig,
                c.Resolve<WalletService>(), Layers.GroundLayerMask);
        }

        private static UtilityPlacementSystem CreateUtilityPlacementSystem(DIContainer c)
        {
            return new UtilityPlacementSystem(c.Resolve<MinesPlacementSystem>(),
                c.Resolve<ToxicSplashPlacementSystem>(),
                c.Resolve<TurretsPlacementSystem>());
        }

        private static AbilityEffectsFactory CreateAbilityEffectsFactory(DIContainer c)
        {
            return new AbilityEffectsFactory(c);
        }

        private static PermanentAbilitiesRunner CreatePermanentAbilitiesRunner(DIContainer c)
        {
            return new PermanentAbilitiesRunner(c.Resolve<AbilitiesService>(), c.Resolve<AbilityEffectsFactory>());
        }
    }
}