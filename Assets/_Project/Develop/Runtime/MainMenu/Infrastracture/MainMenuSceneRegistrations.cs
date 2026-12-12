#region

using System;
using Runtime.Infrastructure.DI;
using Runtime.UI;
using Runtime.UI.Core;
using Runtime.UI.MainMenu;
using Runtime.Utility.AssetsLoader;
using UnityEngine;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.MainMenu.Infrastracture
{
    public class MainMenuSceneRegistrations
    {
        public static void HandleRegistrationsFor(DIContainer container)
        {
            container.RegisterAsSingle(CreateMainMenuUIRoot).NonLazy();
            container.RegisterAsSingle(CreateMainMenuPopupService);
            container.RegisterAsSingle(CreateMainMenuScreenView).NonLazy();
            container.RegisterAsSingle(CreateMainMenuPresentersFactory);
        }

        private static MainMenuUIRoot CreateMainMenuUIRoot(DIContainer c)
        {
            GameObject mainMenuUIRootPrefab = c.Resolve<ResourcesAssetsLoader>().Load<GameObject>("UI/MainMenu/MainMenuUIRoot");
            GameObject instance = Object.Instantiate(mainMenuUIRootPrefab);

            MainMenuUIRoot mainMenuUIRoot = instance.GetComponent<MainMenuUIRoot>();

            if (mainMenuUIRoot == null)
                throw new NullReferenceException($"Object doesnt has main menu UIRoot");

            return mainMenuUIRoot;
        }

        private static MainMenuPopupService CreateMainMenuPopupService(DIContainer c)
        {
            return new MainMenuPopupService(c.Resolve<ViewFactory>(), c.Resolve<ProjectPresentersFactory>(),
                c.Resolve<MainMenuUIRoot>());
        }

        private static MainMenuScreenView CreateMainMenuScreenView(DIContainer c)
        {
            GameObject mainMenuPrefab = c.Resolve<ResourcesAssetsLoader>().Load<GameObject>("UI/MainMenu/MainMenuScreenView");
            GameObject instance = Object.Instantiate(mainMenuPrefab, c.Resolve<MainMenuUIRoot>().HUDLayer);

            MainMenuScreenView mainMenuScreenView = instance.GetComponent<MainMenuScreenView>();
            MainMenuScreenPresenter presenter = c.Resolve<MainMenuPresentersFactory>().CreateMainMenuScreenPresenter(mainMenuScreenView);
            presenter.Initialize();

            if (mainMenuScreenView == null)
                throw new NullReferenceException($"Object doesnt has main menu screen view");

            return mainMenuScreenView;
        }

        private static MainMenuPresentersFactory CreateMainMenuPresentersFactory(DIContainer c)
        {
            return new MainMenuPresentersFactory(c);
        }
    }
}