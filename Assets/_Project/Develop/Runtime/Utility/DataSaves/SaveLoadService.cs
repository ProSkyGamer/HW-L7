#region

using System;
using System.Collections;

#endregion

namespace Runtime.Utility.DataSaves
{
    public class SaveLoadService : ISaveLoadService
    {
        private readonly IKeysProvider _keysProvider;
        private readonly IDataSerializer _serializer;
        private readonly IDataRepository _repository;

        public SaveLoadService(IKeysProvider keysProvider, IDataSerializer serializer, IDataRepository repository)
        {
            _keysProvider = keysProvider;
            _serializer = serializer;
            _repository = repository;
        }

        public IEnumerator Load<TData>(Action<TData> callback) where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();
            string serializedData = "";

            yield return _repository.Load(key, (data) => serializedData = data);

            TData data = _serializer.Deserialize<TData>(serializedData);

            callback?.Invoke(data);
        }

        public IEnumerator Save<TData>(TData data) where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();
            string serializedData = _serializer.Serialize(data);

            yield return _repository.Save(key, serializedData);
        }

        public IEnumerator Remove<TData>() where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();

            yield return _repository.Remove(key);
        }

        public IEnumerator Exists<TData>(Action<bool> callback) where TData : ISaveData
        {
            string key = _keysProvider.GetKeyFor<TData>();

            bool exists = false;

            yield return _repository.Exists(key, (result) => exists = result);

            callback?.Invoke(exists);
        }
    }
}