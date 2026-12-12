#region

using Runtime.Configs.Levels;

#endregion

namespace Runtime.Utility.SceneManagement
{
    public class GameplaySceneArgs : ISceneArgs
    {
        public LevelConfig LevelConfig { get; private set; }

        public GameplaySceneArgs(LevelConfig levelConfig)
        {
            LevelConfig = levelConfig;
        }
    }
}