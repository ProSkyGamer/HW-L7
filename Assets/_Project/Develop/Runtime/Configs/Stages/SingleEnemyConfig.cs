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
<<<<<<< Updated upstream
        [field: SerializeField] public EntityConfig EntityConfig { get; private set; }
=======
        [field: SerializeField] public EntityConfig EnemyConfig { get; private set; }
>>>>>>> Stashed changes
    }
}