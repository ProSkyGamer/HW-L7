#region

using System.Collections.Generic;
using Runtime.Meta.Wallet;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class PlayerData : ISaveData
    {
        public Dictionary<CurrencyTypes, int> WalletData;
        public int WinCount;
        public int LossCount;
        public Dictionary<string, int> AbilitiesLevels = new();
    }
}