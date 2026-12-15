#region

using System;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [Serializable]
    public class DamageFirstEnemiesAbilityLevel : AbilityLevel
    {
        [field: SerializeField]
        [field: Range(0f, 100f)]
        public float DamagePercent { get; private set; }

        [field: SerializeField]
        [field: Min(1)]
        public int EnemiesCount { get; private set; }
    }
}