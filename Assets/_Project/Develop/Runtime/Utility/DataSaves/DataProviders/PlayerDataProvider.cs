#region

using System.Collections.Generic;
using Runtime.Configs.Wallet;
using Runtime.Meta.Wallet;
using Runtime.Utility.ConfigManagement;
using UnityEngine;

#endregion

namespace Runtime.Utility.DataSaves.DataProviders
{
    public class PlayerDataProvider : DataProvider<PlayerData>
    {
        private readonly ConfigProviderService _configProviderService;

        public PlayerDataProvider(ISaveLoadService saveLoadService, ConfigProviderService configProviderService) : base(saveLoadService)
        {
            _configProviderService = configProviderService;
        }

        protected override PlayerData GetResetData()
        {
            PlayerData resetData = new()
            {
                WalletData = GetInitialWalletData()
            };

            foreach (CurrencyTypes currencyTypes in resetData.WalletData.Keys)
            {
                Debug.Log($"{currencyTypes} {resetData.WalletData[currencyTypes]}");
            }

            return resetData;
        }

        private Dictionary<CurrencyTypes, int> GetInitialWalletData()
        {
            Dictionary<CurrencyTypes, int> initialWalletData = new();

            InitialWalletData initialWalletDataConfig = _configProviderService.GetConfig<InitialWalletData>();

            foreach (CurrencyTypes currency in initialWalletDataConfig.AvailableCurrencies)
            {
                initialWalletData.Add(currency, initialWalletDataConfig.GetInitialAmountFor(currency));
            }

            return initialWalletData;
        }
    }
}