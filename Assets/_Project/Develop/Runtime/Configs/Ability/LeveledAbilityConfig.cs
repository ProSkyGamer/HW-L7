#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    public abstract class LeveledAbilityConfig<TLevel> : AbilityConfig where TLevel : AbilityLevel
    {
        [SerializeField] private List<TLevel> _levels;

        public IReadOnlyList<TLevel> Levels => _levels;

        public override int MaxLevel => _levels.Count;

        public override CurrencyData GetCostForLevel(int level)
        {
            return GetLevelData(level).Cost;
        }

        public TLevel GetLevelData(int level)
        {
            if (level < 1 || level > _levels.Count)
                throw new ArgumentOutOfRangeException(nameof(level), $"Level {level} is out of range 1..{_levels.Count}");

            return _levels[level - 1];
        }
    }
}
