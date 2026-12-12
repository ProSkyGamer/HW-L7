#region

using System;
using System.Collections.Generic;
using System.Linq;
using Runtime.Meta.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Wallet
{
    [CreateAssetMenu(fileName = "CurrencyIconConfig", menuName = "Configs/Meta/Wallet/CurrencyIconConfig", order = 0)]
    public class CurrencyIconConfig : ScriptableObject
    {
        [Serializable]
        public class CurrencyIconConfigData
        {
            [field: SerializeField] public CurrencyTypes CurrencyType { get; private set; }
            [field: SerializeField] public Sprite Icon { get; private set; }
        }

        [SerializeField] private List<CurrencyIconConfigData> _currencyIconConfigs;

        public IReadOnlyList<CurrencyTypes> CurrencyIconConfigs => _currencyIconConfigs.Select(currency => currency.CurrencyType).ToList();

        public Sprite GetIcon(CurrencyTypes currencyType)
        {
            return _currencyIconConfigs.FirstOrDefault(currency => currency.CurrencyType == currencyType)?.Icon;
        }
    }
}