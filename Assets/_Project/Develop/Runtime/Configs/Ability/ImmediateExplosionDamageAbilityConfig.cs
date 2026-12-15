#region

using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [CreateAssetMenu(fileName = "ImmediateExplosionDamageAbilityConfig", menuName = "Configs/Gameplay/Abilities/ImmediateExplosionDamageAbilityConfig", order = 0)]
    public class ImmediateExplosionDamageAbilityConfig : LeveledAbilityConfig<ImmediateExplosionDamageAbilityLevel>
    {
        protected override object[] GetDescriptionArguments(int level)
        {
            return new object[] { FormatPercent(GetLevelData(level).DamageBonusPercent) };
        }
    }
}
