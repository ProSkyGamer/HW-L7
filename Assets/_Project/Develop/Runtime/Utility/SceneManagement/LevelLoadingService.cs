#region

using Runtime.Configs.Levels;
using Runtime.Utility.CoroutinesPerformer;
using Random = UnityEngine.Random;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public class LevelLoadingService
    {
        private readonly AllLevelsConfigs _allLevelsConfigs;
        private readonly SceneSwitcherService _sceneSwitcherService;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        public LevelLoadingService(AllLevelsConfigs allLevelsConfigs, SceneSwitcherService sceneSwitcherService,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _allLevelsConfigs = allLevelsConfigs;
            _sceneSwitcherService = sceneSwitcherService;
            _coroutinesPerformer = coroutinesPerformer;
        }

        public void LoadRandom()
        {
            LevelConfig randomLevel = _allLevelsConfigs.GetLevelConfigBy(Random.Range(0, _allLevelsConfigs.TotalLevels));

            GameplaySceneArgs gameplaySceneArgs = new(randomLevel);

            _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.Gameplay, gameplaySceneArgs));
        }
    }
}