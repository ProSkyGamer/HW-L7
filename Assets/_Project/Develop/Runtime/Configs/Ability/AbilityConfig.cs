#region

using System;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    public abstract class AbilityConfig : ScriptableObject
    {
        [SerializeField] private string _id;

        [field: SerializeField] public string DisplayName { get; private set; }

        [field: SerializeField]
        [field: TextArea]
        public string Description { get; private set; }

        [field: SerializeField] public Sprite Icon { get; private set; }

        public string Id => _id;

        public abstract int MaxLevel { get; }

        public abstract CurrencyData GetCostForLevel(int level);

        public string GetDescription(int level)
        {
            if (string.IsNullOrEmpty(Description) || level < 1 || level > MaxLevel)
                return Description ?? string.Empty;

            try
            {
                return string.Format(Description, GetDescriptionArguments(level));
            }
            catch (FormatException)
            {
                return Description;
            }
        }

        protected abstract object[] GetDescriptionArguments(int level);

        static protected string FormatPercent(float value)
        {
            return value.ToString("0.##") + "%";
        }

        protected virtual void OnValidate()
        {
            if (string.IsNullOrEmpty(_id))
                _id = name;
        }
    }
}