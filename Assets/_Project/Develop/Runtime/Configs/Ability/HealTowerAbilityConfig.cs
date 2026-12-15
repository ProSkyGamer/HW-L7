#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [CreateAssetMenu(fileName = "HealTowerAbilityConfig", menuName = "Configs/Gameplay/Abilities/HealTowerAbilityConfig", order = 0)]
    public class HealTowerAbilityConfig : LeveledAbilityConfig<HealTowerAbilityLevel>
    {
        protected override object[] GetDescriptionArguments(int level)
        {
            return new object[] { FormatPercent(GetLevelData(level).HealPercent) };
        }
    }
}
