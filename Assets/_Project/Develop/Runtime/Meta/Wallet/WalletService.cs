#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Utilities.Reactive;
using Runtime.Utility.DataSaves;
using Runtime.Utility.DataSaves.DataProviders;

#endregion

namespace Runtime.Meta.Wallet
{
    public class WalletService : IDataWriter<PlayerData>, IDataReader<PlayerData>
    {
        private readonly Dictionary<CurrencyTypes, ReactiveVariable<int>> _currencies;

        public IReadOnlyList<CurrencyTypes> AvailableCurrencies => _currencies.Keys.ToList();

        public WalletService(PlayerDataProvider playerDataProvider, Dictionary<CurrencyTypes, ReactiveVariable<int>> currencies)
        {
            _currencies = new Dictionary<CurrencyTypes, ReactiveVariable<int>>(currencies);

            playerDataProvider.RegisterReader(this);
            playerDataProvider.RegisterWriter(this);
        }

        public IReadonlyVariable<int> GetCurrency(CurrencyTypes type)
        {
            if (_currencies.TryGetValue(type, out ReactiveVariable<int> currency) == false)
                throw new NullReferenceException($"Wallet doesn't have currency of type {type}");

            return currency;
        }

        public bool IsEnough(CurrencyTypes type, int amount)
        {
            if (_currencies.TryGetValue(type, out ReactiveVariable<int> currency) == false)
                throw new NullReferenceException($"Wallet doesn't have currency of type {type}");

            return currency.Value >= amount;
        }

        public void AddCurrency(CurrencyTypes type, int amount)
        {
            if (_currencies.TryGetValue(type, out ReactiveVariable<int> currency) == false)
                throw new NullReferenceException($"Wallet doesn't have currency of type {type}");

            currency.Value += amount;
        }

        public void SpendCurrency(CurrencyTypes type, int amount)
        {
            if (_currencies.TryGetValue(type, out ReactiveVariable<int> currency) == false)
                throw new NullReferenceException($"Wallet doesn't have currency of type {type}");

            currency.Value -= amount;
        }

        public void WriteTo(PlayerData data)
        {
            foreach (KeyValuePair<CurrencyTypes, ReactiveVariable<int>> currency in _currencies)
            {
                data.WalletData[currency.Key] = currency.Value.Value;
            }
        }

        public void ReadFrom(PlayerData data)
        {
            foreach (KeyValuePair<CurrencyTypes, int> currency in data.WalletData)
            {
                if (_currencies.TryGetValue(currency.Key, out ReactiveVariable<int> currencyVariable) == false)
                    _currencies.Add(currency.Key, new ReactiveVariable<int>(currency.Value));
                else
                    currencyVariable.Value = currency.Value;
            }
        }
    }
}