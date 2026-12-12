#region

using System;
using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "AllLevelsConfigs", menuName = "Configs/Levels/AllLevelsConfigs", order = 0)]
    public class AllLevelsConfigs : ScriptableObject
    {
        [SerializeField] private List<LevelConfig> _levelConfigs;

        public int TotalLevels => _levelConfigs.Count;

        public LevelConfig GetLevelConfigBy(int index)
        {
            if (index < 0 || index >= _levelConfigs.Count)
                throw new IndexOutOfRangeException($"Index {index} is out of range.");

            return _levelConfigs[index];
        }
    }
}