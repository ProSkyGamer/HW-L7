#region

using System.Collections;
using Runtime.Infrastructure.DI;
using Runtime.Utility.SceneManagement;

#endregion

namespace Runtime.MainMenu.Infrastracture
{
    public class MainMenuBootstrap : SceneBootstrap
    {
        private DIContainer _container;

        public override void ProcessRegistrations(DIContainer c, ISceneArgs args = null)
        {
            _container = c;

            MainMenuSceneRegistrations.HandleRegistrationsFor(_container);
        }

        public override IEnumerator Initialize()
        {
            yield break;
        }

        public override void Run()
        {
        }
    }
}