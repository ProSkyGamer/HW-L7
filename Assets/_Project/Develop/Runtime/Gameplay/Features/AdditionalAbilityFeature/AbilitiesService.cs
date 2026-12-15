#region

using System;
using System.Collections.Generic;
using Runtime.Configs.Abilities;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utilities.Reactive;
using Runtime.Utility.ConfigManagement;
using Runtime.Utility.CoroutinesPerformer;
using Runtime.Utility.DataSaves;
using Runtime.Utility.DataSaves.DataProviders;
using UnityEngine;

#endregion

namespace Runtime.Meta.Abilities
{
    public class AbilitiesService : IDataReader<PlayerData>, IDataWriter<PlayerData>
    {
        private readonly ConfigProviderService _configProviderService;
        private readonly WalletService _walletService;
        private readonly PlayerDataProvider _playerDataProvider;
        private readonly ICoroutinesPerformer _coroutinesPerformer;

        private readonly Dictionary<string, ReactiveVariable<int>> _levels = new();
        private readonly ReactiveEvent _upgraded = new();

        private Dictionary<string, int> _savedLevels = new();
        private bool _isDataRead;
        private bool _isInitialized;

        public IReadonlyEvent Upgraded => _upgraded;

        public IReadOnlyList<AbilityConfig> AllAbilities => _configProviderService.GetConfig<AllAbilitiesConfigs>().Abilities;

        public AbilitiesService(ConfigProviderService configProviderService, WalletService walletService, PlayerDataProvider playerDataProvider,
            ICoroutinesPerformer coroutinesPerformer)
        {
            _configProviderService = configProviderService;
            _walletService = walletService;
            _playerDataProvider = playerDataProvider;
            _coroutinesPerformer = coroutinesPerformer;

            _playerDataProvider.RegisterReader(this);
            _playerDataProvider.RegisterWriter(this);
        }

        public void ReadFrom(PlayerData data)
        {
            _savedLevels = data.AbilitiesLevels != null ? new Dictionary<string, int>(data.AbilitiesLevels) : new Dictionary<string, int>();
            _isDataRead = true;

            if (_isInitialized)
                ApplySavedLevels();
        }

        public void WriteTo(PlayerData data)
        {
            if (_isDataRead == false)
                return;

            Dictionary<string, int> levels = new(_savedLevels);

            if (_isInitialized)
            {
                foreach (KeyValuePair<string, ReactiveVariable<int>> pair in _levels)
                {
                    levels[pair.Key] = pair.Value.Value;
                }
            }

            data.AbilitiesLevels = levels;
        }

        public IReadonlyVariable<int> GetLevel(AbilityConfig ability)
        {
            return GetLevelVariable(ability);
        }

        public bool IsOwned(AbilityConfig ability)
        {
            return GetLevelVariable(ability).Value > 0;
        }

        public bool IsMaxLevel(AbilityConfig ability)
        {
            return GetLevelVariable(ability).Value >= ability.MaxLevel;
        }

        public CurrencyData GetNextLevelCost(AbilityConfig ability)
        {
            if (IsMaxLevel(ability))
                throw new InvalidOperationException($"{ability.Id} is already at max level");

            return ability.GetCostForLevel(GetLevelVariable(ability).Value + 1);
        }

        public bool CanUpgrade(AbilityConfig ability)
        {
            if (IsMaxLevel(ability))
                return false;

            CurrencyData cost = GetNextLevelCost(ability);

            return _walletService.IsEnough(cost.CurrencyType, cost.Amount);
        }

        public bool TryUpgrade(AbilityConfig ability)
        {
            if (CanUpgrade(ability) == false)
                return false;

            CurrencyData cost = GetNextLevelCost(ability);

            _walletService.SpendCurrency(cost.CurrencyType, cost.Amount);
            GetLevelVariable(ability).Value++;

            _coroutinesPerformer.StartPerform(_playerDataProvider.SaveAsync());
            _upgraded.Invoke();

            return true;
        }

        private ReactiveVariable<int> GetLevelVariable(AbilityConfig ability)
        {
            EnsureInitialized();

            if (_levels.TryGetValue(ability.Id, out ReactiveVariable<int> level) == false)
                throw new ArgumentException($"Ability {ability.Id} is not listed in AllAbilitiesConfigs");

            return level;
        }

        private void EnsureInitialized()
        {
            if (_isInitialized)
                return;

            foreach (AbilityConfig ability in AllAbilities)
            {
                if (_levels.ContainsKey(ability.Id))
                    throw new InvalidOperationException($"Duplicate ability id: {ability.Id}");

                _levels.Add(ability.Id, new ReactiveVariable<int>());
            }

            _isInitialized = true;

            ApplySavedLevels();
        }

        private void ApplySavedLevels()
        {
            foreach (AbilityConfig ability in AllAbilities)
            {
                _savedLevels.TryGetValue(ability.Id, out int savedLevel);

                _levels[ability.Id].Value = Mathf.Clamp(savedLevel, 0, ability.MaxLevel);
            }
        }
    }
}
