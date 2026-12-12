#region

using System;
using System.Collections;
using Runtime.Infrastructure.DI;
using Runtime.Utility.LoadingScreen;
using Object = UnityEngine.Object;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public class SceneSwitcherService
    {
        private readonly SceneLoader _sceneLoader;
        private readonly ILoadingScreen _loadingScreen;
        private readonly DIContainer _projectContainer;
        private DIContainer _sceneContainer;

        public SceneSwitcherService(SceneLoader sceneLoader, ILoadingScreen loadingScreen, DIContainer projectContainer)
        {
            _sceneLoader = sceneLoader;
            _loadingScreen = loadingScreen;
            _projectContainer = projectContainer;
        }

        public IEnumerator ProcessSwitchTo(string sceneName, ISceneArgs sceneArgs = null)
        {
            _loadingScreen.Show();

            _sceneContainer?.Dispose();

            yield return _sceneLoader.LoadAsync(Scenes.Empty);
            yield return _sceneLoader.LoadAsync(sceneName);

            SceneBootstrap sceneBootstrap = Object.FindObjectOfType<SceneBootstrap>();

            if (sceneBootstrap == null)
                throw new NullReferenceException($"Scene {sceneName} doesnt has a bootstrap!");

            _sceneContainer = new DIContainer(_projectContainer);
            sceneBootstrap.ProcessRegistrations(_sceneContainer, sceneArgs);
            _sceneContainer.Initialize();

            yield return sceneBootstrap.Initialize();

            _loadingScreen.Hide();

            sceneBootstrap.Run();
        }
    }
}