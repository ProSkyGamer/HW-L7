#region

using System;
using Runtime.Meta.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Wallet
{
    [Serializable]
    public class CurrencyData
    {
        [field: SerializeField] public CurrencyTypes CurrencyType { get; private set; }
        [field: SerializeField] public int Amount { get; private set; }
    }
}