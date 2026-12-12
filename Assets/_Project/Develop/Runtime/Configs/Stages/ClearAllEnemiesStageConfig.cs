#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Configs.Stages
{
    [CreateAssetMenu(fileName = "ClearAllEnemiesStage", menuName = "Configs/Gameplay/Stages/ClearAllEnemiesStage", order = 0)]
    public class ClearAllEnemiesStageConfig : StageConfig
    {
        [SerializeField] private List<SingleEnemyConfig> _enemiesConfigs;
        [field: SerializeField] public float SpawnInterval { get; private set; }
        [field: SerializeField] public int SpawnBatchSize { get; private set; }

        public IReadOnlyList<SingleEnemyConfig> EnemiesConfigs => _enemiesConfigs;
    }
}