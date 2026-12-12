#region

using System;
using System.Collections.Generic;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class MapKeysProvider : IKeysProvider
    {
        private readonly Dictionary<Type, string> _keys = new()
        {
            { typeof(PlayerData), "PlayerData" }
        };

        public string GetKeyFor<TData>() where TData : ISaveData
        {
            return _keys[typeof(TData)];
        }
    }
}