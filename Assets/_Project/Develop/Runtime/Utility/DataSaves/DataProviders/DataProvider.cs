#region

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#endregion

namespace Runtime.Utility.DataSaves.DataProviders
{
    public abstract class DataProvider<TData> where TData : ISaveData
    {
        private readonly ISaveLoadService _saveLoadService;
        private TData _data;

        private readonly List<IDataReader<TData>> _readers = new();
        private readonly List<IDataWriter<TData>> _writers = new();

        public DataProvider(ISaveLoadService saveLoadService)
        {
            _saveLoadService = saveLoadService;
        }

        public void RegisterWriter(IDataWriter<TData> writer)
        {
            if (_writers.Contains(writer))
                throw new ArgumentException($"Writer already registered: {typeof(TData)}");

            _writers.Add(writer);
        }

        public void RegisterReader(IDataReader<TData> reader)
        {
            if (_readers.Contains(reader))
                throw new ArgumentException($"Reader already registered: {typeof(TData)}");

            _readers.Add(reader);
        }

        private void SendDataToReaders()
        {
            foreach (IDataReader<TData> reader in _readers)
            {
                reader.ReadFrom(_data);
            }
        }

        private void ReceiveDataFromWriters()
        {
            foreach (IDataWriter<TData> writer in _writers)
            {
                writer.WriteTo(_data);
            }
        }

        public IEnumerator LoadAsync()
        {
            yield return _saveLoadService.Load<TData>(loaded => _data = loaded);

            SendDataToReaders();
        }

        public IEnumerator SaveAsync()
        {
            ReceiveDataFromWriters();

            yield return _saveLoadService.Save<TData>(_data);
        }

        public IEnumerator ExistsAsync(Action<bool> callback)
        {
            yield return _saveLoadService.Exists<TData>(callback);
        }

        public void Reset()
        {
            Debug.Log("u ever reset");

            _data = GetResetData();

            SendDataToReaders();
        }

        protected abstract TData GetResetData();
    }
}