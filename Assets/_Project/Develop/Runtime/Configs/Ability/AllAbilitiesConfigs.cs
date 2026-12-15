#region

using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [CreateAssetMenu(fileName = "AllAbilitiesConfigs", menuName = "Configs/Abilities/AllAbilitiesConfigs", order = 0)]
    public class AllAbilitiesConfigs : ScriptableObject
    {
        [SerializeField] private List<AbilityConfig> _abilities;

        public IReadOnlyList<AbilityConfig> Abilities => _abilities;
    }
}
