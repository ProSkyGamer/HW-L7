#region

using System;
using System.Collections;

#endregion

namespace Runtime.Utility.DataSaves
{
    public interface ISaveLoadService
    {
        public IEnumerator Load<TData>(Action<TData> callback) where TData : ISaveData;
        public IEnumerator Save<TData>(TData data) where TData : ISaveData;
        public IEnumerator Remove<TData>() where TData : ISaveData;
        public IEnumerator Exists<TData>(Action<bool> callback) where TData : ISaveData;
    }
}