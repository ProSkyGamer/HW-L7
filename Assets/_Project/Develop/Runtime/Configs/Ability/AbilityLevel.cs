#region

using System;
using Runtime.Configs.Wallet;
using UnityEngine;

#endregion

namespace Runtime.Configs.Abilities
{
    [Serializable]
    public abstract class AbilityLevel
    {
        [field: SerializeField] public CurrencyData Cost { get; private set; }
    }
}
