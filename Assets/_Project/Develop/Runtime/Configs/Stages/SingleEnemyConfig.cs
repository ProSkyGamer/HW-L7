#region

using System;
using Runtime.Configs.Entities;
using UnityEngine;

#endregion

namespace Runtime.Configs.Stages
{
    [Serializable]
    public class SingleEnemyConfig
    {
        [field: SerializeField] public float DistanceFromDefensiveBuilding { get; private set; }
        [field: SerializeField] public EnemyConfig EnemyConfig { get; private set; }
    }
}