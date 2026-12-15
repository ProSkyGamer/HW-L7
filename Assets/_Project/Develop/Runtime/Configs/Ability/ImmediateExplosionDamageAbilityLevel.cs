#region

using System;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [Serializable]
    public class ImmediateExplosionDamageAbilityLevel : AbilityLevel
    {
        [field: SerializeField]
        [field: Min(0f)]
        public float DamageBonusPercent { get; private set; }
    }
}