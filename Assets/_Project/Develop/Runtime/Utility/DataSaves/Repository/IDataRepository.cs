#region

using System;
using System.Collections;

#endregion

namespace Runtime.Utility.DataSaves
{
    public interface IDataRepository
    {
        public IEnumerator Load(string key, Action<string> callback);
        public IEnumerator Save(string key, string data);
        public IEnumerator Remove(string key);
        public IEnumerator Exists(string key, Action<bool> callback);
    }
}