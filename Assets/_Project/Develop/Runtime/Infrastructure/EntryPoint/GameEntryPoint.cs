#region

using System.Collections;
using Runtime.Infrastructure.DI;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves.DataProviders;
using Runtime.Utility.LoadingScreen;
using Runtime.Utility.SceneManagement;
using UnityEngine;

#endregion

namespace Runtime.Infrastructure.EntryPoint
{
    public class GameEntryPoint : MonoBehaviour
    {
        private void Awake()
        {
            SetupAppSettings();

            DIContainer projectContainer = new();
            ProjectContextRegistration.ProcessRegistrations(projectContainer);
            projectContainer.Initialize();

            ICoroutinesPerformer coroutinesPerformer = projectContainer.Resolve<ICoroutinesPerformer>();
            coroutinesPerformer.StartPerform(Initialize(projectContainer));
        }

        private void SetupAppSettings()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 60;
        }

        private IEnumerator Initialize(DIContainer container)
        {
            ILoadingScreen loadingScreen = container.Resolve<ILoadingScreen>();
            SceneSwitcherService sceneSwitcherService = container.Resolve<SceneSwitcherService>();
            ConfigProviderService configsProviderService = container.Resolve<ConfigProviderService>();
            PlayerDataProvider playerDataProvider = container.Resolve<PlayerDataProvider>();

            loadingScreen.Show();

            yield return configsProviderService.LoadAsync();

            bool isPlayerDataSaveExists = false;

            yield return playerDataProvider.ExistsAsync((result) => isPlayerDataSaveExists = result);

            if (isPlayerDataSaveExists)
                yield return playerDataProvider.LoadAsync();
            else
                playerDataProvider.Reset();

            loadingScreen.Hide();

            yield return sceneSwitcherService.ProcessSwitchTo(Scenes.MainMenu);
        }
    }
}