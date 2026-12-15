#region

using System.Collections.Generic;
using Runtime.Configs.Entities;
using Runtime.Configs.Stages;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Levels
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Configs/Levels/LevelConfig", order = 0)]
    public class LevelConfig : ScriptableObject
    {
        [field: SerializeField] public DefensiveBuildingConfig DefensiveBuildingConfig { get; private set; }
        [SerializeField] private List<StageConfig> _allStages;
        [SerializeField] private List<CurrencyData> _winCurrencyData;
        public IReadOnlyList<CurrencyData> WinCurrencyData => _winCurrencyData;
        [field: SerializeField] public ImmediateExplosionConfig ImmediateExplosionConfig { get; private set; }
        [field: SerializeField] public MinePlacementConfig MinePlacementConfig { get; private set; }
        [field: SerializeField] public TurretPlacementConfig TurretPlacementConfig { get; private set; }
        [field: SerializeField] public ToxicSplashPlacementConfig ToxicSplashPlacementConfig { get; private set; }

        public IReadOnlyList<StageConfig> AllStages => _allStages;
    }
}