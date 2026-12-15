#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [CreateAssetMenu(fileName = "DamageFirstEnemiesAbilityConfig", menuName = "Configs/Gameplay/Abilities/DamageFirstEnemiesAbilityConfig", order = 0)]
    public class DamageFirstEnemiesAbilityConfig : LeveledAbilityConfig<DamageFirstEnemiesAbilityLevel>
    {
        protected override object[] GetDescriptionArguments(int level)
        {
            DamageFirstEnemiesAbilityLevel levelData = GetLevelData(level);

            return new object[] { FormatPercent(levelData.DamagePercent), levelData.EnemiesCount };
        }
    }
}
