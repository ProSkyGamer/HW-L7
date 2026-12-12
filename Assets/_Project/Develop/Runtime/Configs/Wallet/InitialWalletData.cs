#region

using System.Collections.Generic;
using System.Linq;
using Runtime.Meta.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Wallet
{
    [CreateAssetMenu(fileName = "InitialWalletData", menuName = "Configs/Meta/Wallet/InitialWalletData", order = 0)]
    public class InitialWalletData : ScriptableObject
    {
        [SerializeField] private List<CurrencyData> _initialCurrencyData = new();

        public IReadOnlyList<CurrencyTypes> AvailableCurrencies => _initialCurrencyData.Select(data => data.CurrencyType).ToList();

        public int GetInitialAmountFor(CurrencyTypes type)
        {
            return _initialCurrencyData.First(data => data.CurrencyType == type).Amount;
        }
    }
}