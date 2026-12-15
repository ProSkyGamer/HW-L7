#region

using System;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [Serializable]
    public class HealTowerAbilityLevel : AbilityLevel
    {
        [field: SerializeField]
        [field: Range(0f, 100f)]
        public float HealPercent { get; private set; }
    }
}